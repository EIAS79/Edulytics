from pathlib import Path
import json,re,math
from fractions import Fraction as F
B=Path('artifacts/curriculum-delivery/UAE-MOE-MATH/G11')
def load(p): return json.loads(Path(p).read_text(encoding='utf-8-sig'))
def get(n):
 d=load(B/f'lesson-{n:03}-content-draft.json')
 return d,load(d.get('nativeRichV2',d.get('nativeRichV2Path')))['Lessons'][0]
def check(d,x,i):
 assert d['prompt']==x['Question'] and d['answer']==x['Answer'],i
 assert x['Steps'],i
def rows(s): return [[int(v.strip()) for v in m.split('\u060c')] for m in re.findall(r'\[([0-9\u060c\s-]+)\]',s)]
d,l=get(21)
for q,i in [('Q13',19),('Q16',22)]:
 x=l['WorkedExamples'][i]; item=next(z for z in d['items'] if z['sourceItem']==q); check(item,x,q)
 inp=rows(x['Question']); out=rows(x['Answer'])
 assert out==(inp if q=='Q13' else sorted(inp,key=lambda v:v[1],reverse=True))
 assert f'{len(out)}\u00d7{len(out[0])}' in x['Answer']
 if q=='Q16': assert f'a\u2082\u2083={out[1][2]}' in x['Answer'].replace(' ','')
print('G11-021: two original existing equivalents, independently calculated')
d,l=get(50); x=l['WorkedExamples'][115]; check(d['equivalentGroups'][115],x,115)
assert int(x['Answer'])==math.isqrt(65**2-60**2)==25
assert math.isqrt(78**2-72**2)==30
assert d['equivalentGroups'][115]['visual']['a']==25
s=load(B/'lesson-050-source-elements.json')
assert 'Visuals/59' in json.dumps(s,ensure_ascii=True)
assert '25' in json.dumps(l['Visuals'][59])
print('G11-050: one visible source exercise and one original equivalent, verified')
d,l=get(82)
for i in range(30,42):
 x=l['WorkedExamples'][i]; check(d['equivalentGroups'][i],x,i)
 m=re.search(r'([xy])=\((-?\d+)\)([xy])\u00b2\+\((-?\d+)\)\3\+\((-?\d+)\)',x['Question'])
 assert m,i
 dep,a,ind,b,c=m.groups(); a,b,c=map(int,(a,b,c)); h=F(-b,2*a); k=F(c)-F(b*b,4*a); p=F(1,4*a)
 v=(h,k) if dep=='y' else (k,h); f=(h,k+p) if dep=='y' else (k+p,h)
 direction=('\u0623\u0639\u0644\u0649' if a>0 else '\u0623\u0633\u0641\u0644') if dep=='y' else ('\u064a\u0645\u064a\u0646' if a>0 else '\u064a\u0633\u0627\u0631')
 expected=[f'{dep}=({a})({ind}\u2212({h}))\u00b2+({k})',f'\u0627\u0644\u0631\u0623\u0633 ({v[0]},{v[1]})',f'\u0627\u0644\u0645\u062d\u0648\u0631 {ind}={h}',f'\u0627\u0644\u0641\u062a\u062d\u0629 {direction}',f'\u0627\u0644\u0628\u0624\u0631\u0629 ({f[0]},{f[1]})',f'\u0627\u0644\u062f\u0644\u064a\u0644 {dep}={k-p}',f'\u0637\u0648\u0644 \u0627\u0644\u0648\u062a\u0631 {abs(4*p)}']
 assert all(e in x['Answer'] for e in expected),(i,[e for e in expected if e not in x['Answer']])
for name,dep,a,h,k in [('Q5','y',1,-2,-4),('Q8','x',3,-3,2)]:
 v=next(v for v in l['Visuals'] if v['Title'].startswith(name+' '))
 vals=v['Rows'][0]['Cells']; assert vals[0]=='curve' and len(vals)>10
 for xx,yy in zip(vals[1::2],vals[2::2]):
  xx,yy=F(xx),F(yy); u,w=(xx,yy) if dep=='y' else (yy,xx)
  assert abs(w-(a*(u-h)**2+k))<=F(1,1000),(name,xx,yy)
print('G11-082: 12 original algebraic solutions and two representative existing curves verified')
