from pathlib import Path
import json
from fractions import Fraction
import collections
root=Path(__file__).resolve().parents[2]
b=root/'artifacts/curriculum-delivery/UAE-MOE-MATH/G11'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
m={x['lessonCode']:x for x in read(root/'src/Edulytics.Core/Mathematics/Curriculum/lesson-skill-mappings.v1.json')['mappings']}
f={x['id']:x for x in read(root/'src/Edulytics.Core/Mathematics/Generation/question-family-registry.v1.json')['families']}
names=['uae.g10.general.u03.l09.rref_solution_x','uae.g10.general.u03.l09.rref_solution_y']
old='uae.g11.unified.u03.l01.system_solution'
core={'M12-Q1','M12-Q2','M12-Q3','M12-Q4','M12-Q22','M12-Q23','M12-Q24','M12-Q25','M12-Q49'}
code='PED:UAE-MOE-MATH:L11:UNIFIED:03:04'
assert all(f[n]['skillId']=='algebra.matrices.augmented_row_reduce' and f[n]['lessonPracticeRouting'] for n in names)
assert set(names)<=set(m[code]['allowedQuestionFamilies'])
assert old not in m[code]['allowedQuestionFamilies']
draft=read(b/'lesson-020-content-draft.json')
s=read(b/'lesson-020-source-elements.json')
rubrics=read(b/'lesson-020-teacher-rubric.json')
c=read(b/'lesson-020-stage-c-exact-contract.json')
assert set(c['allowedQuestionFamilies'])==set(m[code]['allowedQuestionFamilies'])
assert {x['sourceItem'] for x in draft['items'] if x.get('sourceItem') in core}==core
for x in draft['items']:
 if x.get('sourceItem') not in core:continue
 assert set(names)<=set(x['digitalCompanionFamilies'])
 assert x['assessmentRoute']=='EXACT_COMPANION_AND_TEACHER_REVIEW'
 if x['sourceItem']=='M12-Q49':
  assert '12' in x['prompt'] and all(z in x['prompt'] for z in ('20%','50%','30%'))
  assert x['answer'].startswith('8 ') and '4 ' in x['answer']
  assert 8+4==12 and Fraction(1,5)*8+Fraction(1,2)*4==Fraction(3,10)*12
 else:
  (a,z,r),(c,d,t)=x['matrixInput']
  det=a*d-z*c
  assert det
  p,q=[Fraction(v.strip()) for v in x['answer'].strip('()').split('\u060c')]
  assert a*p+z*q==r and c*p+d*q==t
  assert p==Fraction(r*d-z*t,det) and q==Fraction(a*t-c*r,det)
for x in rubrics['digitalCompanionRouting']:
 if x.get('sourceItem') in core:
  assert x['scope']=='CORE' and set(names)<=set(x['families'])
  assert x['assessmentRoute']=='EXACT_COMPANION_AND_TEACHER_REVIEW'
for x in s['sourceElements']+s['printedMultipartSubItems']:
 if x.get('sourceItem') in core:
  assert set(names)<=set(x['digitalCompanionFamilies'])
total=0; outside=[]
for ordinal in range(1,131):
 source=read(b/f'lesson-{ordinal:03}-source-elements.json')
 allowed=set(m[source['lessonCode']]['allowedQuestionFamilies'])
 rows=source.get('sourceLearningActions') or source.get('sourceElements') or []
 for x in rows:
  total+=1
  families=x.get('digitalCompanionFamilies') or ([x['digitalFamily']] if x.get('digitalFamily') else [])
  absent=set(families)-allowed
  if not absent:continue
  scope=x.get('assessmentScope',x.get('assessmentRoute',''))
  assert any(z in scope for z in ('CUMULATIVE','PREREQUISITE','STANDARDIZED_TRANSFER')),(ordinal,x.get('sourceElementId'),scope,absent)
  outside.append((ordinal,x.get('sourceElementId'),scope))
assert total==35555 and len(outside)==60
print('G11_D4_COMPANION_SCOPE_PASS', 'actions=',total, 'review_outside_mastery=',len(outside), 'independently_calculated_groups=',len(core), 'not_source_or_release_acceptance')
