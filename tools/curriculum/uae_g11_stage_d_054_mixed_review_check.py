from pathlib import Path
import json,subprocess,hashlib,math
from fractions import Fraction as F
b=Path('artifacts/curriculum-delivery/UAE-MOE-MATH/G11')
base='4972244bb9c8845de76ac8bc6e967ded541b07c0'
load=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
old=lambda p:json.loads(subprocess.check_output(['git','show',base+':'+p.as_posix()],encoding='utf-8'))
digest=lambda v:hashlib.sha256(json.dumps(v,ensure_ascii=False,separators=(',',':')).encode()).hexdigest()
sp=b/'lesson-054-source-elements.json';dp=b/'lesson-054-content-draft.json';rp=b/'lesson-054-teacher-rubric.json';kp=b/'lesson-054-stage-a-c-checkpoint.json';cp=b/'lesson-054-stage-c-exact-contract.json'
s,d,r,k,c=map(load,[sp,dp,rp,kp,cp]);before=old(sp);ev=load(b/'grade11-stage-d-d1-mixed-review-reconciliation.json');np=Path(d['nativeRichV2Path']);n=load(np);on=old(np);ex=n['Lessons'][0]['WorkedExamples']
assert len(ex)==85 and ex[:77]==on['Lessons'][0]['WorkedExamples']
assert all(n['Lessons'][0][k]==on['Lessons'][0][k] for k in n['Lessons'][0] if k!='WorkedExamples')
assert load(b/'lesson-054-native-rich-v2-candidate.json')==n
pp=Path('src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g11-unified-ar-v2.lesson-content-pack.json');p=load(pp);op=old(pp)
assert p['Status']==op['Status']=='Draft' and all(p[x]==op[x] for x in p if x!='Lessons')
assert all(x==y for i,(x,y) in enumerate(zip(p['Lessons'],op['Lessons']),1) if i!=54)
l=p['Lessons'][53];ol=op['Lessons'][53];t=l['Translations'][0];ot=ol['Translations'][0]
assert all(l[x]==ol[x] for x in l if x not in ('Translations','CanonicalBodySha256'))
assert all(t[x]==ot[x] for x in t if x not in ('WorkedExamples','StepByStepSolutions'))
assert t['WorkedExamples']==ot['WorkedExamples']+''.join('\n\n'+'\n'.join([x['Title'],x['Question'],x['Answer']]) for x in ex[77:])
assert t['StepByStepSolutions']==ot['StepByStepSolutions']+''.join('\n\n'+'\n'.join([x['Title']]+x['Steps']) for x in ex[77:])
assert digest(t)==l['CanonicalBodySha256']==d['canonicalBodySha256']==k['authoringEvidence']['canonicalBodySha256']==ev['newCanonicalDigest']
assert len(s['sourceElements'])==184 and len(s['sourceLearningActions'])==191
assert s['sourceElements'][:148]==before['sourceElements'] and s['sourceLearningActions'][:154]==before['sourceLearningActions']
parents={a['sourceElementId']:a for a in s['sourceElements']};actions={a['sourceElementId']:a for a in s['sourceLearningActions']}
assert len(parents)==184 and len(actions)==191
assert len(ev['sourceRows'])==36 and len({a['sourceElementId'] for a in ev['sourceRows']})==36
assert len({a['groupId'] for a in ev['sourceRows']})==22 and sum(len(a['actionIds']) for a in ev['sourceRows'])==37
assert sum(a['kind']=='REUSED_EXISTING_ORIGINAL_EQUIVALENT' for a in ev['sourceRows'])==22
assert len(s['externalEquivalentGroups'])==14 and s['externalEquivalentGroups']==d['externalEquivalentGroups']==r['externalEquivalentGroups']
assert c['allowedQuestionFamilies']==old(cp)['allowedQuestionFamilies']
assert c['reusedFamilySourceActions']==old(cp)['reusedFamilySourceActions']
mp=Path('src/Edulytics.Core/Mathematics/Curriculum/lesson-skill-mappings.v1.json');assert load(mp)==old(mp)
m={x['lessonCode']:x for x in load(mp)['mappings']}
idx=load(b/'full-grade-progress.json');oi=old(b/'full-grade-progress.json')
assert [(x['ordinal'],x['sourceDenominatorVerified']) for x in idx['lessons']]==[(x['ordinal'],x['sourceDenominatorVerified']) for x in oi['lessons']]
assert all(x==y for i,(x,y) in enumerate(zip(idx['lessons'],oi['lessons']),1) if i!=54)
assert not s['sourceElementDenominatorVerified'] and not k['sourceElementDenominatorVerified'] and not ev['wholeGradeDenominatorVerified']
expected={'Q49':'\u22121','Q50':'m','Q51':'\u0627\u0644\u062e\u0627\u0631\u062c x^2+x\u22126\u061b \u0627\u0644\u062a\u062d\u0644\u064a\u0644 (x\u22124)(x\u22122)(x+3).','Q52':'21000 \u062f\u0631\u0647\u0645','Q53':'\u22121/2','Q54':'\u2212\u221a2/2','Q55':'\u221a3/3','G3-Q59':'I(x)=480+0.08x\u061b x=9000 \u062f\u0631\u0647\u0645','G3-Q60':'\u0644\u0627 \u062d\u0644\u061b \u0639\u0646\u062f \u0627\u0644\u062a\u0631\u0628\u064a\u0639 10=16+8\u221ax \u0648\u0647\u0648 \u0645\u0633\u062a\u062d\u064a\u0644.','G3-Q61':'x=13/4','G3-Q62':'t=\u2212121/5','G5-Q59':'15 m','G5-Q60':'720','G5-Q61':'\u0645\u062a\u0628\u0627\u0639\u062f\u0629\u061b \u0644\u0627 \u064a\u0648\u062c\u062f \u0645\u062c\u0645\u0648\u0639 \u0645\u0646\u062a\u0647\u064d','G5-Q62':'\u0645\u062a\u0628\u0627\u0639\u062f\u0629\u061b \u0644\u0627 \u064a\u0648\u062c\u062f \u0645\u062c\u0645\u0648\u0639 \u0645\u0646\u062a\u0647\u064d','Q63':'(x\u2212(0))\u00b2/(36)+(y\u2212(0))\u00b2/(32)=1','Q64':'|x+7|','Q65':'1(x+12)^2','Q66':'3(x+5)^2','Q67':'1','Q68':'97/4','Q69':'\u221217'}
def resolve(ptr):
 path,fragment=ptr.split('#')
 obj=load(Path(path))
 for v in fragment.strip('/').split('/'):obj=obj[int(v)] if isinstance(obj,list) else obj[v]
 return obj
for row in ev['sourceRows']:
 par=parents[row['sourceElementId']];gid=row['groupId'];key=gid.removeprefix('CUM-054-')
 assert par['sourceLocation']==row['sourceLocation'] and par['learningActionIds']==row['actionIds'] and par['equivalentGroupIds']==[gid]
 assert par['artifactPaths']==[row['artifact']]+row['supportingVisualArtifacts']
 assert set(row['families'])<=set(m[row['digitalDeliveryLessonCode']]['allowedQuestionFamilies'])
 assert par['assessmentScope']=='CUMULATIVE_CROSS_LESSON_REVIEW'
 item=resolve(row['artifact']);assert digest(item)==row['originalArtifactSha256'] and item['Answer']==row['expected']==expected[key]
 for v in row['supportingVisualArtifacts']:assert resolve(v)['Kind']=='CoordinatePlane'
 for aid in row['actionIds']:
  a=actions[aid]
  assert a['parentSourceElementId']==row['sourceElementId'] and a['sourceLocation']==par['sourceLocation']
  assert a['originalEquivalentGroup']==gid and a['edulyticsArtifact']==row['artifact'] and a['digitalCompanionFamilies']==row['families']
  assert a['digitalDeliveryLessonCode']==row['digitalDeliveryLessonCode'] and a['assessmentScope']=='CUMULATIVE_CROSS_LESSON_REVIEW'
  assert a['humanReviewRequired'] and Path(a['teacherRubric'].split('#')[0]).exists()
 if row['kind']=='REUSED_EXISTING_ORIGINAL_EQUIVALENT':
  ext=s['externalEquivalentGroups'][gid];assert ext['artifact']==row['artifact'] and ext['expected']==item['Answer'] and ext['sourceSpecificCriteriaAr']
  owner=load(b/f"lesson-{row['ownerLessonOrdinal']:03}-source-elements.json")
  sr={x['sourceElementId']:x for x in (owner.get('sourceLearningActions') or owner['sourceElements'])}
  assert row['ownerSourceActionIds']
  for aid in row['ownerSourceActionIds']:
   v=sr[aid];assert row['artifact'] in v.get('artifactPaths',[]) or row['artifact'] in (v.get('edulyticsArtifact'),v.get('nativeArtifact'))
 else:
  j=int(row['artifact'].rsplit('/',1)[1]);g=d['equivalentGroups'][j];rub=r['items'][j]
  assert g['id']==rub['groupId']==gid and g['prompt']==item['Question'] and g['answer']==rub['expected']==item['Answer']
  assert item['Steps'][:-1]==g['steps']==rub['steps'] and len(g['steps'])==3
# Distinct source content for Q59\u201362, same source task for other shared labels.
for q in range(49,70):
 matches=[x for x in ev['sourceRows'] if x['question']==q]
 if 56<=q<=58:assert not matches
 else:
  assert len(matches)==2 and {x['sourceLocation']['book'] for x in matches}=={'G3','G5'}
  assert (matches[0]['groupId']!=matches[1]['groupId'])==(59<=q<=62)
old56=old(b/'lesson-056-source-elements.json')
assert load(b/'lesson-056-source-elements.json')==old56
assert len(ev['alreadyMappedQ56To58'])==6
for v in ev['alreadyMappedQ56To58']:
 a=next(x for x in old56['sourceElements'] if x['sourceElementId']==v['sourceElementId'])
 assert a['sourceLocation']==v['sourceLocation'] and a['artifactPaths']==v['artifactPaths']
# Independent math checks, including explicit boundaries.
assert sum(range(1,18,2))==81 and list(range(1,18,2))[4]==9
assert 36000*F(7,12)==21000
assert 15*32+F(8,100)*9000==1200
assert 5*F(-121,5)-4==-125 and -5+4==-1
assert all(math.sqrt((x+7)**2)==abs(x+7) for x in (-20,-7,0,9))
w,x,y,z=-3,2,-2,F(3,2)
assert (w*w+y*y-4*x*z,x*x+z*z+3*w*y,w*x+y*z-2*x*x)==(1,F(97,4),-17)
assert [(-4)*(-2)*3,(-2)*3+(-4)*3+(-4)*(-2),-4-2+3]==[24,-10,-3]
assert abs(math.sin(math.radians(210))+.5)<1e-12
assert abs(math.cos(5*math.pi/4)+math.sqrt(2)/2)<1e-12
assert abs(math.cos(math.radians(240))/math.sin(math.radians(240))-math.sqrt(3)/3)<1e-12
assert 10<16 and 4*F(13,4)-5==8
assert F(3)/(1-F(4,5))==15 and F(360)/(1-F(1,2))==720
assert F(3,5)/F(2,5)>1 and 4>1
assert (4+8)//2==6 and (8-4)//2==2 and 6**2-2**2==32
assert all(math.sqrt((v+12)**4)==(v+12)**2 for v in (-15,-12,1,7))
assert all((3*(v+5)**2)**3==27*(v+5)**6 for v in (-8,-5,1,9))
graph=resolve(next(x for x in ev['sourceRows'] if x['groupId']=='CUM-054-Q49')['supportingVisualArtifacts'][0])
frow,grow=graph['Rows'][:2];fp=dict(zip(map(float,frow['Cells'][1::2]),map(float,frow['Cells'][2::2])));gp=dict(zip(map(float,grow['Cells'][1::2]),map(float,grow['Cells'][2::2])))
assert gp[-4]==-3 and (fp[-4]+fp[-2])/2==-1
print('D1_G11_054_MIXED_REVIEW_SCOPED_PASS 42 page-question locations; 36 added, 6 preserved; 22 distinct groups; 8 authored, 14 reused; no source denominator promotion')
