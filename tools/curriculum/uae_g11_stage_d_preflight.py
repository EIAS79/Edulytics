import json, pathlib, re, collections, os, sys
root=pathlib.Path('.')
b=root/'artifacts/curriculum-delivery/UAE-MOE-MATH/G11/'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
idx=read(b/'source-index.json'); progress=read(b/'full-grade-progress.json')
bp=read(root/'src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g11-unified-ar-v2.lesson-blueprint.json')
cp=read(root/'src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g11-unified-ar-v2.lesson-content-pack.json')
inv=read(b/'source-inventory.json'); rich=root/'src/Edulytics.Core/Curriculum/LessonContent/RichV2'
errors=[]; gaps=[]; notices=[]; rows=[]
def check(ok,msg):
 if not ok: errors.append(msg)
source=idx['lessons']; ps=progress['lessons']; expected=[x['lessonCode'] for x in source]
check(len(expected)==len(set(expected))==130,'index identities')
check([x['ordinal'] for x in source]==list(range(1,131)),'ordinal sequence')
check(len(bp['Units'])==19,'unit count')
check([x['LessonCode'] for x in bp['Lessons']]==expected,'blueprint order/identity')
check(len(cp['Lessons'])==130 and len({x['LessonCode'] for x in cp['Lessons']})==130,'canonical identities')
check(bp['Pathway']=='Unified' and bp['LogicalLevel']==11 and cp['PackCode']=='UAE-MOE-MATH' and cp['AcademicLanguage']=='ar','grade/pathway/language')
check([x['lessonCode'] for x in ps]==expected,'progress identities')
by={x['LessonCode']:x for x in cp['Lessons']}; pb={x['lessonCode']:x for x in ps}; bb={x['LessonCode']:x for x in bp['Lessons']}
for x in source:
 n=x['ordinal']; code=x['lessonCode']; prefix=x['indexCode']; c=by.get(code,{}); pr=pb.get(code,{}); q=bb.get(code,{})
 check(q.get('Title')==x['titleAr'],prefix+' blueprint title')
 ar=[t for t in c.get('Translations',[]) if t.get('CultureCode')=='ar']
 check(len(ar)==1 and ar[0].get('Title')==x['titleAr'] and bool(re.search(r'[\u0600-\u06ff]',ar[0].get('Explanation',''))),prefix+' canonical Arabic title/body')
 check(not any(t.get('CultureCode')!='ar' for t in c.get('Translations',[])),prefix+' foreign canonical translation')
 check(pr.get('status')=='READY_FOR_STAGE_D',prefix+' A-C registration')
 k=b/f'lesson-{n:03}-stage-a-c-checkpoint.json'
 try:
  ck=read(k);check(ck.get('status')=='READY_FOR_STAGE_D',prefix+' checkpoint status');check(ck.get('lessonCode',code)==code,prefix+' checkpoint code')
 except (OSError,ValueError) as e: errors.append(prefix+' checkpoint missing/invalid');ck={}
 loc=rich/f"uae-g11-unified-u{x['unitOrdinal']:02}-l{x['lessonOrdinalWithinUnit']:02}-ar.rich-lesson-v2.json"
 try:
  rr=read(loc); ls=rr['Lessons']; check(len(ls)==1 and ls[0].get('LessonCode')==code and ls[0].get('CultureCode')=='ar' and ls[0].get('Title')==x['titleAr'] and bool(ls[0].get('ExplanationParagraphs')),prefix+' native Rich V2 identity/body')
  examples=ls[0].get('WorkedExamples',[]) if ls else []
  check(bool(examples) and all(isinstance(item.get('Steps'),list) and
        len([step for step in item['Steps'] if isinstance(step,str) and step.strip()])>=3
        for item in examples),prefix+' missing worked example or fewer than three explicit steps')
 except (OSError,ValueError,KeyError) as e: errors.append(prefix+' missing/invalid native Rich V2')
 if pr.get('sourceDenominatorVerified') is not True: gaps.append(prefix+' DENOMINATOR_INCOMPLETE')
 # Owner decision PR #657 comment 7717106119: edition year is provenance, not a standalone gate.
 if not c.get('SourceEdition') or 'UNKNOWN' in c['SourceEdition'].upper(): notices.append(prefix+' SOURCE_EDITION_YEAR_UNCONFIRMED')
 if c.get('SourceSha256') not in {y.get('sha256') for y in inv['books']}: gaps.append(prefix+' SOURCE_HASH_NOT_IN_INVENTORY')
 rows.append({'lesson':prefix,'code':code,'sourceDenominatorRecordedVerified':pr.get('sourceDenominatorVerified',False),'semanticParity':'UNKNOWN','runtime':'NOT_RUN'})
report={'candidateSha':os.environ.get('GITHUB_SHA'),'scope':{'lessons':len(source),'units':len(bp['Units'])},'structuralErrors':errors,'sourceGaps':gaps,'sourceProvenanceNotices':notices,'semanticParity':'UNKNOWN','runtimeVerified':False,'rows':rows}
out=root/'artifacts/g11-stage-d-ci';out.mkdir(parents=True,exist_ok=True);(out/'preflight.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k!='rows'},ensure_ascii=False,indent=2))
if errors: sys.exit(1)
if '--require-source-gate' in sys.argv and gaps: sys.exit(2)
if '--owner-first-party-source-gate' in sys.argv:
 approval=read(b/'grade11-stage-d-owner-academic-approval.json')
 owner_approved=(approval.get('status')=='OWNER_ACADEMIC_APPROVAL_DECLARED'
                 and 'Grade 11 unified Arabic original mathematics content' in approval.get('scope','')
                 and 'approves academic adoption and publication' in approval.get('statement',''))
 # First-party authorization does not certify third-party source-element parity.
 # Only already-recorded denominator gaps may remain under this scoped decision.
 unexpected=[g for g in gaps if not g.endswith(' DENOMINATOR_INCOMPLETE')]
 report['sourceApprovalBasis']='OWNER_APPROVED_FIRST_PARTY_WITH_DISCLOSED_SOURCE_LIMITATIONS' if owner_approved else 'NOT_APPROVED'
 report['sourceParityCertified']=False
 report['sourceGateMode']='FIRST_PARTY_LIMITED_SCOPE_NOT_SOURCE_100'
 report['unexpectedSourceGaps']=unexpected
 (out/'preflight.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
 print(json.dumps({'ownerApproved':owner_approved,'sourceParity':'UNKNOWN','denominatorGaps':len(gaps),'unexpectedSourceGaps':unexpected,'limitedSourceGatePass':owner_approved and not unexpected and not errors},ensure_ascii=False))
 if not owner_approved or unexpected: sys.exit(3)
