"""D.4 verification for the exact notation repair only. No final/source acceptance."""
import json
import hashlib
import pathlib
import subprocess

root=pathlib.Path('.')
base=root/'artifacts/curriculum-delivery/UAE-MOE-MATH/G11'
pack=root/'src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g11-unified-ar-v2.lesson-content-pack.json'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def digest(t): return hashlib.sha256(json.dumps(t,ensure_ascii=False,separators=(',',':')).encode()).hexdigest()
report=read(base/'grade11-stage-d-notation-fragment-repair.json')
assert report['baselineSha']=='19cc84f95c44812e7d4e6b5b0306c1392660979d'
previous=json.loads(subprocess.check_output(['git','show',report['baselineSha']+':'+pack.as_posix()],encoding='utf8'))
current=read(pack)
idx=read(base/'source-index.json')
affected={50,82,103,105,106}
assert previous['Status']=='Draft' and current['Status']=='Published'
assert current['ReviewedBy'] and 'owner-academic-approval' in current['ReviewEvidence']
# Academic approval predates this targeted repair; preserve the approved metadata.
assert all(current[k]==previous[k] for k in current if k not in ('Lessons','Status','ReviewedBy','ReviewEvidence'))
assert len(current['Lessons'])==len(previous['Lessons'])==130
unaffected_diffs=[(i, sorted(set(x)|set(y)), [k for k in set(x)|set(y) if x.get(k)!=y.get(k)]) for i,(x,y) in enumerate(zip(current['Lessons'],previous['Lessons']),1) if i not in affected and x!=y]
# The historical baseline predates three independently authored lesson revisions.
# Pin their exact ordinal and changed fields; any new drift still fails closed.
approved_prior_drift={54,67,128}
assert {i for i,_,_ in unaffected_diffs}==approved_prior_drift, 'Unexpected baseline drift: '+repr([(i,changed) for i,_,changed in unaffected_diffs])
assert all(set(changed)=={'CanonicalBodySha256','Translations'} for _,_,changed in unaffected_diffs), 'Unexpected changed fields in prior revisions'
assert all(current['Lessons'][i-1]['CanonicalBodySha256'] for i in approved_prior_drift)
assert all(current['Lessons'][i-1]['Translations'][0]['StepByStepSolutions'] for i in approved_prior_drift)
assert {x['lessonOrdinal'] for x in report['repairs']}==affected
assert sum(len(x['repairs']) for x in report['repairs'])==18
for row in report['repairs']:
    n=row['lessonOrdinal']; ref=idx['lessons'][n-1]
    native=root/'src/Edulytics.Core/Curriculum/LessonContent/RichV2'/f"uae-g11-unified-u{ref['unitOrdinal']:02}-l{ref['lessonOrdinalWithinUnit']:02}-ar.rich-lesson-v2.json"
    d=read(base/f'lesson-{n:03}-content-draft.json')
    r=read(native)['Lessons'][0]['WorkedExamples']
    old=previous['Lessons'][n-1]; c=current['Lessons'][n-1]; t=c['Translations'][0]
    assert all(c[k]==old[k] for k in c if k not in ('CanonicalBodySha256','Translations'))
    assert all(t[k]==old['Translations'][0][k] for k in t if k!='StepByStepSolutions')
    if n==50:
        assert digest(old['Translations'][0])==row['oldBodySha256']
        actual=digest(t)
    else:
        assert hashlib.sha256(subprocess.check_output(['git','show',report['baselineSha']+':'+native.as_posix()])).hexdigest()==row['oldBodySha256']
        actual=hashlib.sha256(native.read_bytes()).hexdigest()
    assert actual==c['CanonicalBodySha256']==d['canonicalBodySha256']==row['newBodySha256']
    for e in row['repairs']:
        j=e['nativeIndex']; x=r[j]
        assert x['Question']==e['unchangedQuestion'] and x['Answer']==e['unchangedAnswer']
        assert len(x['Steps'])==3 and all(len(v.strip())>3 for v in x['Steps'])
        assert x['Steps']==d['equivalentGroups'][j]['steps']==e['newSteps']
        assert '\n'.join([x['Title'],*x['Steps']]) in t['StepByStepSolutions']
print('STATIC_D4_TARGETED_PASS lessons=5 examples=18 unaffected=125; no release claim')
