from pathlib import Path
import json, hashlib, subprocess
b=Path('artifacts/curriculum-delivery/UAE-MOE-MATH/G11')
base='77c41517272078add93bb1a2b3cea96fcf64e0e1'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
old=lambda p:json.loads(subprocess.check_output(['git','show',base+':'+p.as_posix()],encoding='utf-8'))
d=read(b/'lesson-128-content-draft.json')
s=read(b/'lesson-128-source-elements.json')
r=read(b/'lesson-128-teacher-rubric.json')
c=read(b/'lesson-128-stage-c-exact-contract.json')
k=read(b/'lesson-128-stage-a-c-checkpoint.json')
np=Path(d['nativeRichV2Path'].replace('\\','/'))
n=read(np)
prev=old(np)
ex=n['Lessons'][0]['WorkedExamples']
g=d['equivalentGroups'][121]
e=ex[121]
assert g['id']=='Q84' and e['Title'].startswith('Q84 ')
assert e['Question']==g['prompt'] and e['Answer']==g['answer']=='12' and e['Steps']==g['steps']
assert '3x\u00b2' in e['Question'] and '(2,12)' in e['Question'] and 3*2**2==12 and 6*2==12
assert g['scope']=='CUMULATIVE_REVIEW' and g['families']==['supporting.calculus.derivative_value']
assert len(ex)==127 and ex[:121]+ex[122:]==prev['Lessons'][0]['WorkedExamples']
assert n['Lessons'][0]['Visuals']==prev['Lessons'][0]['Visuals']
assert read(b/'lesson-128-native-rich-v2-candidate.json')==n
pack=Path('src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g11-unified-ar-v2.lesson-content-pack.json')
p=read(pack);before=old(pack);assert p['Status']==before['Status']=='Draft'
assert all(p[x]==before[x] for x in p if x!='Lessons')
assert all(x==y for i,(x,y) in enumerate(zip(p['Lessons'],before['Lessons']),1) if i!=128)
l=p['Lessons'][127];t=l['Translations'][0];oldl=before['Lessons'][127]
assert all(l[x]==oldl[x] for x in l if x not in ('CanonicalBodySha256','Translations'))
for field,block in [('WorkedExamples','\n'.join([e['Title'],e['Question'],e['Answer']])),('StepByStepSolutions','\n'.join([e['Title']]+e['Steps']))]:
 assert t[field].count('\n\n'+block)==1
 assert t[field].replace('\n\n'+block,'',1)==oldl['Translations'][0][field]
assert all(t[x]==oldl['Translations'][0][x] for x in t if x not in ('WorkedExamples','StepByStepSolutions'))
assert hashlib.sha256(np.read_bytes()).hexdigest()==l['CanonicalBodySha256']==d['canonicalBodySha256']==k['authoringEvidence']['canonicalBodySha256']
sid='G11-128-M3-214-Q84'
se=next(x for x in s['sourceElements'] if x['sourceElementId']==sid)
sa=next(x for x in s['sourceLearningActions'] if x['parentSourceElementId']==sid)
assert se['sourceLocation']['physicalPage']==214 and se['sourceLocation']['printedPage']==818
assert se['sourceLocation']['sourcePdfSha256']=='b62abc8efb2cc00309e29b92ce4600aa8910f2ba6b7eee6dc89d6d0a536aa717'
assert sa['assessmentRoute']=='CUMULATIVE_REVIEW_OUTSIDE_MASTERY'
assert se['scope']==sa['scope']==g['scope']
assert sa['sourceElementId'] in next(x for x in c['reusedFamilySourceActions'] if x['family']==g['families'][0])['sourceActionIds']
assert c['allowedQuestionFamilies']==old(b/'lesson-128-stage-c-exact-contract.json')['allowedQuestionFamilies']
assert len(s['sourceElements'])==len(s['sourceLearningActions'])==124
assert len(d['equivalentGroups'])==len(r['items'])==len(ex)==127
for i,(x,y,z) in enumerate(zip(d['equivalentGroups'],ex,r['items'])):
 assert (x['prompt'],x['answer'],x['steps'])==(y['Question'],y['Answer'],y['Steps'])
 assert z['artifact'].endswith('/WorkedExamples/'+str(i)) and z['groupId']==x['id'] and z['expected']==x['answer']
for a in s['sourceLearningActions']:
 j=int(a['edulyticsArtifact'].rsplit('/',1)[1]);assert d['equivalentGroups'][j]['id']==a['originalEquivalentGroup']
assert not s['sourceElementDenominatorVerified'] and not k['sourceElementDenominatorVerified']
print('G11_D4_Q84_PASS: one added original worked action; all other 129 canonical lessons unchanged; no release acceptance')
