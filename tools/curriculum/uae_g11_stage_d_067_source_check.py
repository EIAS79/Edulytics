from pathlib import Path
import json,subprocess,hashlib,math
b=Path('artifacts/curriculum-delivery/UAE-MOE-MATH/G11')
base='da14e28e515b0471b52a88e66459fae58743b511'
load=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
old=lambda p:json.loads(subprocess.check_output(['git','show',base+':'+p.as_posix()],encoding='utf-8'))
digest=lambda v:hashlib.sha256(json.dumps(v,ensure_ascii=False,separators=(',',':')).encode()).hexdigest()
s=load(b/'lesson-067-source-elements.json');d=load(b/'lesson-067-content-draft.json');r=load(b/'lesson-067-teacher-rubric.json');k=load(b/'lesson-067-stage-a-c-checkpoint.json')
np=Path(d['nativeRichV2Path']);n=load(np);before=old(np);ex=n['Lessons'][0]['WorkedExamples'];assert len(ex)==236 and ex[:234]==before['Lessons'][0]['WorkedExamples']
assert n['Lessons'][0]['Visuals']==before['Lessons'][0]['Visuals']
assert load(b/'lesson-067-native-rich-v2-candidate.json')==n
p=Path('src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g11-unified-ar-v2.lesson-content-pack.json');pack=load(p);prev=old(p)
assert pack['Status']==prev['Status']=='Draft' and all(pack[x]==prev[x] for x in pack if x!='Lessons')
assert all(x==y for i,(x,y) in enumerate(zip(pack['Lessons'],prev['Lessons']),1) if i!=67)
l=pack['Lessons'][66];t=l['Translations'][0];oldl=prev['Lessons'][66];ot=oldl['Translations'][0]
assert all(l[x]==oldl[x] for x in l if x not in ('Translations','CanonicalBodySha256'))
assert all(t[x]==ot[x] for x in t if x not in ('WorkedExamples','StepByStepSolutions'))
assert t['WorkedExamples']==ot['WorkedExamples']+''.join('\n\n'+'\n'.join([x['Title'],x['Question'],x['Answer']]) for x in ex[234:])
assert t['StepByStepSolutions']==ot['StepByStepSolutions']+''.join('\n\n'+'\n'.join([x['Title']]+x['Steps']) for x in ex[234:])
assert digest(t)==l['CanonicalBodySha256']==d['canonicalBodySha256']==k['authoringEvidence']['canonicalBodySha256']
for j,alias,roots,mult,f in [(234,'Q5-REPEAT',[120,240],1,math.cos),(235,'Q6-REPEAT',[105,165,285,345],2,math.sin)]:
 x=ex[j];g=d['equivalentGroups'][j];rubric=r['items'][j];assert x['Title'].startswith(g['id']+' ') and x['Question']==g['prompt'] and x['Answer']==g['answer']==rubric['expected'] and x['Steps']==g['steps']+[x['Steps'][-1]]
 assert [a for a in range(361) if abs(f(math.radians(mult*a))+.5)<1e-10]==roots
 assert x['Answer']=='\u060c '.join(str(v)+'\u00b0' for v in roots)
 parent=next(a for a in s['sourceElements'] if a['sourceLocation']['book']=='G6' and a['sourceItem']==alias)
 assert parent['sourceLocation']['physicalPage']==35 and parent['sourceLocation']['printedPage']==812
 assert parent['equivalentGroupIds']==[g['id']] and parent['artifactPaths']==[np.as_posix()+'#Lessons/0/WorkedExamples/'+str(j)]
 assert parent['printedSourceOccurrence']==2
 assert any(a['parentSourceElementId']==parent['sourceElementId'] and a['originalEquivalentGroup']==g['id'] and a['edulyticsArtifact']==parent['artifactPaths'][0] for a in s['sourceLearningActions'])
# Verify observed physical/printed offsets for each actual source row.
for row in s['sourceElements']:
 loc=row['sourceLocation'];label=row['sourceItem'];bk=loc['book'];pg=loc['physicalPage']
 if bk=='G6' and 32<=pg<=37:
  if label in ('E1','G1'):assert pg==32
  elif label in ('E2','G2A','G2B','E3','G3'):assert pg==33
  elif label in ('E4A','E4B','G4A','G4B'):assert pg==34
  elif label in ('E5','G5A','G5B','Q5-REPEAT','Q6-REPEAT'):assert pg==35
  elif label.startswith('Q') and label[1:].isdigit():
   number=int(label[1:]);assert pg==(35 if number<=21 else 36 if number<=53 else 37)
  assert loc['printedPage']==pg+777
 if bk=='G3' and 205<=pg<=210:assert loc['printedPage']==pg+557
old_s=old(b/'lesson-067-source-elements.json');assert len(s['sourceElements'])==len(old_s['sourceElements'])==444 and len(s['sourceLearningActions'])==len(old_s['sourceLearningActions'])==486
parents={a['sourceElementId']:a for a in s['sourceElements']};assert len(parents)==444
for a in s['sourceLearningActions']:
 assert a['parentSourceElementId'] in parents and a['sourceElementId'] in parents[a['parentSourceElementId']]['learningActionIds']
 assert a['sourceLocation']==parents[a['parentSourceElementId']]['sourceLocation']
 if a['edulyticsArtifact'].startswith(np.as_posix()+'#Lessons/0/WorkedExamples/'):
  assert d['equivalentGroups'][int(a['edulyticsArtifact'].rsplit('/',1)[1])]['id']==a['originalEquivalentGroup']
assert not s['sourceElementDenominatorVerified'] and not k['sourceElementDenominatorVerified']
pr=load(b/'full-grade-progress.json');op=old(b/'full-grade-progress.json')
assert [(a['ordinal'],a['sourceDenominatorVerified']) for a in pr['lessons']]==[(a['ordinal'],a['sourceDenominatorVerified']) for a in op['lessons']]
assert load(b/'lesson-067-stage-c-exact-contract.json')['allowedQuestionFamilies']==old(b/'lesson-067-stage-c-exact-contract.json')['allowedQuestionFamilies']
print('D1_G11_067_SCOPED_PASS 2 original root sets; corrected source locations; remaining source scope not certified')
