from pathlib import Path
import json,subprocess,hashlib,math
b=Path('artifacts/curriculum-delivery/UAE-MOE-MATH/G11')
base='dd7b94e30309959da1fdcb9acaad9a17796364f4'
load=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
old=lambda p:json.loads(subprocess.check_output(['git','show',base+':'+p.as_posix()],encoding='utf-8'))
digest=lambda v:hashlib.sha256(json.dumps(v,ensure_ascii=False,separators=(',',':')).encode()).hexdigest()
s=load(b/'lesson-067-source-elements.json');d=load(b/'lesson-067-content-draft.json');r=load(b/'lesson-067-teacher-rubric.json');k=load(b/'lesson-067-stage-a-c-checkpoint.json')
np=Path(d['nativeRichV2Path']);n=load(np);before=old(np);ex=n['Lessons'][0]['WorkedExamples'];vs=n['Lessons'][0]['Visuals']
assert len(ex)==244 and ex[:236]==before['Lessons'][0]['WorkedExamples']
assert len(vs)==23 and vs[:15]==before['Lessons'][0]['Visuals']
assert load(b/'lesson-067-native-rich-v2-candidate.json')==n
p=Path('src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g11-unified-ar-v2.lesson-content-pack.json');pack=load(p);prev=old(p)
assert pack['Status']==prev['Status']=='Draft' and all(pack[x]==prev[x] for x in pack if x!='Lessons')
assert all(x==y for i,(x,y) in enumerate(zip(pack['Lessons'],prev['Lessons']),1) if i!=67)
l=pack['Lessons'][66];t=l['Translations'][0];ol=prev['Lessons'][66];ot=ol['Translations'][0]
assert all(l[x]==ol[x] for x in l if x not in ('Translations','CanonicalBodySha256'))
assert all(t[x]==ot[x] for x in t if x not in ('WorkedExamples','StepByStepSolutions'))
assert t['WorkedExamples']==ot['WorkedExamples']+''.join('\n\n'+'\n'.join([x['Title'],x['Question'],x['Answer']]) for x in ex[236:])
assert t['StepByStepSolutions']==ot['StepByStepSolutions']+''.join('\n\n'+'\n'.join([x['Title']]+x['Steps']) for x in ex[236:])
assert digest(t)==l['CanonicalBodySha256']==d['canonicalBodySha256']==k['authoringEvidence']['canonicalBodySha256']
os=old(b/'lesson-067-source-elements.json')
assert len(s['sourceElements'])==460 and len(s['sourceLearningActions'])==506
parents={a['sourceElementId']:a for a in s['sourceElements']};actions={a['sourceElementId']:a for a in s['sourceLearningActions']}
assert len(parents)==460 and len(actions)==506
for a in os['sourceElements']:assert parents[a['sourceElementId']]==a
for a in os['sourceLearningActions']:assert actions[a['sourceElementId']]==a
e=load(b/'grade11-stage-d-d1-graph-lab-repair.json')
assert e['parentRowsAdded']==16 and e['sourceActionsAdded']==20 and len(e['sourceRows'])==16
for row in e['sourceRows']:
 par=parents[row['sourceElementId']]
 assert par['sourceLocation']==row['sourceLocation'] and par['equivalentGroupIds']==[row['group']]
 assert row['artifact'] in par['artifactPaths'] and row['visual'] in par['artifactPaths']
 assert par['learningActionIds']==row['actionIds']
 for aid in row['actionIds']:
  a=actions[aid]
  assert a['parentSourceElementId']==row['sourceElementId'] and a['edulyticsArtifact']==row['artifact'] and a['originalEquivalentGroup']==row['group']
for i in range(236,244):
 x=ex[i];g=d['equivalentGroups'][i];rr=r['items'][i];v=vs[i-221]
 assert x['Question']==g['prompt'] and x['Answer']==g['answer']==rr['expected']
 assert v['Kind']=='CoordinatePlane' and v['Rows']
 assert all(math.isfinite(float(z)) for row in v['Rows'] for z in row['Cells'][1:])
assert not s['sourceElementDenominatorVerified'] and not k['sourceElementDenominatorVerified']
pr=load(b/'full-grade-progress.json');op=old(b/'full-grade-progress.json')
assert [(a['ordinal'],a['sourceDenominatorVerified']) for a in pr['lessons']]==[(a['ordinal'],a['sourceDenominatorVerified']) for a in op['lessons']]
assert load(b/'lesson-067-stage-c-exact-contract.json')==old(b/'lesson-067-stage-c-exact-contract.json')
print('D1_G11_067_GRAPH_LAB_SCOPED_PASS 8 original tasks, 8 graphics, 16 parents, 20 actions; no denominator promotion')
