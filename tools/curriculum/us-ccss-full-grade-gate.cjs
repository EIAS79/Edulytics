'use strict';
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const {spawnSync} = require('node:child_process');
const ROOT = path.resolve(__dirname,'../..');
const PLAN = 'EDULYTICS-GRADE-FIRST-FULL-GRADE-V2';
const HISTORIC_SHA = '2c7c43a8f3af7151d422acc6e8e9e8fa5348833c';
const MANIFEST = 'artifacts/curriculum-delivery/US-CCSS-MATH/G1/grade-manifest.json';
const LEDGER = 'artifacts/curriculum-delivery/US-CCSS-MATH/G1/full-grade-progress.json';
const CANDIDATE_FAMILY_MAP = 'artifacts/curriculum-delivery/US-CCSS-MATH/G1/full-grade-practice-candidate-map.json';
const isSha = s => typeof s === 'string' && /^[0-9a-f]{40}$/i.test(s);
const isHash = s => typeof s === 'string' && /^[0-9a-f]{64}$/i.test(s);
// An immutable, unchanged Git file is valid V1 source/test evidence;
// do not mandate duplicating every proof into a separate per-lesson JSON.
const isSafeGitFile = p => typeof p==='string' && p.length>0 &&
  !p.startsWith('/') && !p.includes('\\') &&
  !p.split('/').some(x=>x==='.'||x==='..'||x==='') &&
  /^(docs\/curriculum\/|artifacts\/curriculum-delivery\/|tests\/|src\/|tools\/)/.test(p) &&
  /\.(?:md|json|cs|cjs|js|py|html|yml|yaml|trx)$/.test(p);
function validGitEvidenceReference(ref,releaseSha) {
  if(!ref||ref.kind!=='GIT_FILE'||!isSha(ref.commitSha)||
     !isSafeGitFile(ref.path)||!isHash(ref.sha256)||!isSha(releaseSha))return false;
  if(spawnSync('git',['merge-base','--is-ancestor',ref.commitSha,releaseSha],{cwd:ROOT}).status!==0)
    return false;
  if(spawnSync('git',['diff','--quiet',ref.commitSha,releaseSha,'--',ref.path],{cwd:ROOT}).status!==0)
    return false;
  const original=spawnSync('git',['show',ref.commitSha+':'+ref.path],
    {cwd:ROOT,maxBuffer:8*1024*1024});
  return original.status===0 &&
    crypto.createHash('sha256').update(original.stdout).digest('hex').toLowerCase()===
      ref.sha256.toLowerCase();
}
function validProof(file,hash,ref,sha,checkFile=validEvidenceFile) {
  return checkFile(file,hash) || validGitEvidenceReference(ref,sha);
}
function sourceGroundedFamilies(candidate) {
  // No arbitrary one-family limit: old V1 G1-010 used two per lesson.
  // Every allowed family must first appear in the source-reviewed mapping.
  const families=Array.isArray(candidate?.candidateFamilies)
    ?candidate.candidateFamilies
    :(candidate?.candidateFamily==null?[]:[candidate.candidateFamily]);
  if(families.some(x=>typeof x!=='string'||!x.trim()) ||
     new Set(families).size!==families.length)return null;
  return families;
}
const load = p => JSON.parse(fs.readFileSync(path.resolve(ROOT,p),'utf8'));

function initial(manifest) {
  if (!Array.isArray(manifest?.lessons) || manifest.lessons.length !== 146 ||
    manifest.lessons.some((x,i)=>x.gradeOrdinal!==i+1) ||
    new Set(manifest.lessons.map(x=>x.lessonCode)).size!==146)
    throw new Error('Grade 1 canonical inventory not 146 unique ordered lessons');
  return {
    schemaVersion:1, planId:PLAN, programme:'US-CCSS-MATH', grade:'G1',
    gradeCount:146,
    historical:{first:1,last:50,count:50,status:'HISTORICALLY_RELEASED_NO_RETEST',
      lastBatch:'US-CCSS-G1-010',mainSha:HISTORIC_SHA,
      sourceEvidence:'https://github.com/EIAS79/Edulytics/pull/566#issuecomment-6253349510',
      note:'Evidence is historical; do not redo academic approval of ordinals 1-50.'},
    newScope:{first:51,last:146,count:96},
    nextOrdinal:51,
    release:'NO_GO',
    ownerUat:'PENDING',
    newLessons:manifest.lessons.slice(50).map(x=>({
      ordinal:x.gradeOrdinal,lessonCode:x.lessonCode,
      unit:x.unitNumber,lessonNumber:x.lessonNumber,
      title:x.title,sourceTeacherUrl:x.sourceTeacherUrl,
      outcomeCodes:x.officialOutcomeCodes,status:'NOT_STARTED',evidence:null
    }))
  };
}
function validEvidenceFile(rel, hash) {
  if (typeof rel!=='string'||!rel||path.isAbsolute(rel)||!isHash(hash)) return false;
  const abs=path.resolve(ROOT,rel);
  if (!abs.startsWith(ROOT+path.sep)||!fs.existsSync(abs)||!fs.statSync(abs).isFile()) return false;
  const actual=crypto.createHash('sha256').update(fs.readFileSync(abs)).digest('hex');
  return actual.toLowerCase()===hash.toLowerCase();
}
function sourceUnchangedSinceProof(proofSha,releaseSha,affectedPaths) {
  if(!isSha(proofSha)||!isSha(releaseSha))return false;
  // Evidence rows cannot embed their own future commit SHA: commit hashes
  // change whenever the signed/attested ledger is committed. Verify that
  // the independently TESTED source revision is an ancestor and that its
  // academic/runtime code is byte-for-byte unchanged at release.
  const ancestor=spawnSync('git',['merge-base','--is-ancestor',proofSha,releaseSha],{cwd:ROOT});
  if(ancestor.status!==0)return false;
  // V1 changes invalidate only the affected lesson/capability proof.
  // No supplied scope retains the conservative old all-shared-code check.
  const scope=affectedPaths===undefined
    ?['src/Edulytics.Core','src/Edulytics.Services','src/Edulytics.Data',
      'src/Edulytics.Web','tests/Edulytics.Tests','tools/phase29']
    :affectedPaths;
  if(!Array.isArray(scope)||scope.length===0||new Set(scope).size!==scope.length||
     (affectedPaths!==undefined && scope.some(p=>!isSafeGitFile(p) ||
       !/^(src\/|tests\/|tools\/)/.test(p))))return false;
  // Narrow lesson scope never waives revalidation when the shared math,
  // lesson-contract or authenticated grading path changed after the proof.
  const sharedCritical=[
    'src/Edulytics.Services/Mathematics/ExactSkillContractQuestionEngine.cs',
    'src/Edulytics.Core/Mathematics/Practice/LessonPracticeContracts.cs',
    'src/Edulytics.Web/Presentation/PracticeMathVisualRenderer.cs',
    'tools/phase29/b001_practice_attempt_probe.py',
    'tools/phase29/acceptance_two_school_https.py'
  ];
  const verifiedScope=[...new Set([...scope,...sharedCritical])];
  const diff=spawnSync('git',['diff','--quiet',proofSha,releaseSha,'--',...verifiedScope],{cwd:ROOT});
  if(diff.status===0)return true;
  if(diff.status!==1)return false;
  // Historical Grade 1 proofs are not automatically carried to new code.
  // Independent source-scope audit from the exact G1 evidence commit e702b363:
  // 124 G1-affected paths; EXACTLY 8 pinned changed paths after Grade 5 and the additive Grade 7 integration. The three Grade 3
  // source-seeded deltas were already audited. Four Grade 4 source/solver/
  // renderer deltas were reviewed and fingerprinted at Grade 4 publication.
  // Grade 5 adds exact-pinned G5-only Practice contracts/solver/renderer
  // routing and a diagnostic-only failure-message probe. The G1 families,
  // lesson IDs and original G1 source files must remain untouched; paired
  // current-SHA G1 math/runtime tests and authenticated CI remain mandatory.
  // All original and current Git blobs are immutable evidence, NOT fresh
  // academic certification of the 96 G1 original-source activities.
  // UAE G5 2026-11-14: exact 30-line G5-only engine additions preserve every
  // prior G1/G11 line, plus exactly one wrong-answer-profile probe opt-in.
  // Both immutable approved Git blobs are enforced by this eight-file check
  // and tests/us-ccss-g1-g11-additive-engine-compatibility.test.cjs.
  // No re-certification of original Grade1 source pedagogy is claimed.
  // This technical compatibility check must be paired with CURRENT-HEAD
  // G1 source-math regression AND authenticated two-school CI; it is NOT an
  // academic reapproval, replacement for those tests, or blanket SHA reset.
  // Three shared blobs gained Grade 7-only routes and retain byte-identical G1-specific
  // dispatch lines (verified by the G1-G7 shared compatibility test).
  // Current-branch 2026-11-06 G11 technical re-pin: the same eight
  // G1-affected shared paths are still all independently Git-blob pinned.
  // Exact historical G1 proof remains e702b363; G1-only files are untouched.
  // Additional G8/G9/G10 routes on main and eight G11-only families on PR #624
  // have been checked by the existing 96-lesson G1 maths job and 13,598
  // cross-grade .NET tests; the G11 engine diff from main is exactly
  // 210 additions / zero deletions (see exact compatibility test).
  // UAE Grade2 Stage D 2026-11-09 (owner approved, independently tested):
  // only the exact approved first-party G2 engine and numeric HTTP probe
  // additive revisions above are re-pinned. US G1 source, solver dispatch,
  // original 96 lesson evidence and 124 affected paths remain unchanged.
  // Fresh candidate G1 cross-grade math and authenticated acceptance gates
  // remain mandatory; this historical compatibility check is not source-parity
  // certification or retroactive classroom UAT.
  // 2026-11-10 UAE Grade 3 main release, CI #42852230783: the three
  // exact post-Grade2 engine/contract/B001 probe blobs above are pinned
  // to the immutable approved G3 build. An independent US G1/G11 negative
  // control enforces G3-only changes: 300/0 engine, 623/0 contracts,
  // exactly one G3 opt-in probe change. This is runtime compatibility
  // evidence, not retroactive G1 academic approval or a source parity claim.
  // 2026-11-15 UAE G6: two shared C# blobs and the single scoped B001
  // wrong-answer fixture profile ("uae-g6") are re-pinned; the earlier
  // G1/G2/G3/G4/G5 branches and grading semantics remain guarded.
  // The exact new B001 blob is b8c4bf67034bb52c15d5968a414c073af6bab5de.
  // These source-hash declarations do not waive current two-school CI.
  // 2026-11-15 UAE G6: two shared C# blobs are re-pinned to the exact
  // first-party 128-lesson candidate after dedicated G6 math and cross-grade
  // G1 tests. The additive-compatibility negative control verifies that
  // pre-G5/G1 engine and contract source lines still survive unchanged.
  // This is SHA-scoped technical preservation, not reapproval of G1 teaching.
  // A ninth path or unexpected future blob still FAILS CLOSED. This audit
  // is runtime compatibility only, NEVER a new G1 academic approval.
  // Live G1 practice and two-school HTTPS gates remain mandatory.
  // 2026-11-07 Grade12 Stage D audited re-pin: the G11 210-addition
  // historical engine snapshot remains independently asserted; subsequent
  // 232 insertions / 1 trigonometric scale-bound replacement contain NO
  // UsCcssG1 or usccss.g1. dispatch changes. See the independent
  // G1/G11 additive compatibility test and full 13,485 G1 math regressions.
  // A third shared SHA change still fails closed; this is not source review.
  // 2026-11-16 Grade7 exact-head technical re-pin, reviewed against the
  // original e702b363 G1 source proof and prior approved G6 blobs:
  // exactly eight G1-affected paths differ in total, six immutable current
  // blobs remain identical to the previous explicit audit. Only the C#
  // Practice contract blob changes (+650/-8): additions are scoped to UAE G7
  // with the sole deletion being the exact retired English G7 contract; no
  // usccss.g1. or UsCcssG1 lines are changed. The Python B001 probe blob
  // changes (+93/-1): first-party UAE G7 wrong-answer fixture categories
  // and an opt-in "uae-g7" branch while the original G2-G6 and US/default
  // branches remain explicit. The independent G1/G11 additive compatibility
  // test preserves original G1 engine/contract lines; current-head G1
  // source-math and authenticated two-school CI are STILL mandatory.
  // These two SHA pins do not overwrite the e702 historical educational
  // approval, waive a changed ninth path, or claim publisher parity.
  // 2026-11-17 UAE G8 General: exact owner-approved 77->76 Arabic runtime
  // delta isolated to 76 byLesson GENERAL assignments in the C# contract
  // and G8-only numeric/categorical negative probe helpers. Both CURRENT
  // C# and Python Git blobs are pinned above, including unchanged US G1
  // semantic lines. Historical grade1 signed source approval and the
  // mandatory fresh US G1 math/authenticated CI are NOT waived.
  // Also pin the exact G9-only `uae-g9` wrong-answer profile addition in
  // the existing Grade8 negative probe helper. The diff from main changes
  // precisely one `elif wrong_answer_profile == "uae-g8"` into
  // `elif wrong_answer_profile in ("uae-g8", "uae-g9")`;
  // US/G1, UAE G2-G8, and default negative responses remain unchanged.
  // The original 124-path G1 scope intersects this PR in ONLY three known
  // shared files, not a ninth path. Current cross-grade CI remains mandatory.
  // G9 General first-party 2026-11-21: exact technical-only re-pin of the
  // two shared mathematics blobs after independent pre-G5/G1 comparisons
  // preserved 9,717 original engine lines and 8,649 non-retired contract
  // lines, with exactly THREE G9/G1 audited replacements in the engine:
  // partial class declaration, G9-only Eastern-digit normalization branch,
  // and the previously approved G1 19+1 bound. Precisely 80 G9 direct
  // digital contracts were added without deleting older-grade contracts.
  // This DOES NOT reapprove historical G1 source pedagogy or waive current
  // branch G1 maths and authenticated two-school checks. Any further SHA
  // change, ninth path, or source deletion fails closed as before.
  const auditedG1UnaffectedDeltas=new Map([
    ['src/Edulytics.Data/Seeding/CanonicalLessonContentMaterializer.cs',
      ['c0910a9bc06193e98cc8bf07d6b76234c7ea9381','cbf481746db2296b0e83e1ca199ee261fe0d7128']],
    ['src/Edulytics.Data/Seeding/CommonCoreB001SourceGoalMismatchCorrections.cs',
      ['6e2db0313e70b27c8e9c37282cd560c0c34b23e5','daad94a29ed0a4286891066b02add9f1389251cc']],
    ['tools/phase29/acceptance_two_school_https.py',
      ['def074f7fb0360f1b8dd30317f0d7485452e80b3','df8042aa4ed69a353fcfd7168df964e21e30f504']],
    ['src/Edulytics.Services/Mathematics/ExactSkillContractQuestionEngine.cs',
      ['e24c62e02c7474cbd7badf0b3c36951faec4b60d','fa4d40a57669f766e4cf2ce69ed6d573c6736d24']],
    ['src/Edulytics.Core/Mathematics/Practice/LessonPracticeContracts.cs',
      ['5bb7e5e356c5422144d20d5ac0b6d632a18feedc','e49b17d57f38027e148e68b63268997de65792bb']],
    ['src/Edulytics.Web/Presentation/PracticeMathVisualRenderer.cs',
      ['323eea9d5d69e5ee22995293f58b87b9ec7a9524','7fed805bc6cc4cb195cebbc33f03b56b4d68ba7b']],
    ['src/Edulytics.Data/Seeding/CommonCoreSourceBoundHtmlEntityCorrections.cs',
      ['7d149bfa5347e367dbbde5eba085cd006840f10d','30a2f26ab62ac9b4c553acb4afc9f8ab15777372']],
    ['tools/phase29/b001_practice_attempt_probe.py',
      ['aea34e8bf12c74e823ab16564451c36a7a4c9c86','aad8812d88c670218bb4f6e6c8a957db50d8099c']]
  ]);
  // UAE G10 candidate cbb1e1cb: compared these three immutable blobs to
  // main 83c31a13, whose blobs are the existing audited pins above.
  // Engine: 1467 inserted lines, zero removed, G10 dispatch plus eight
  // Arabic numeric normalization families; none overlaps the 96 original
  // G1 candidate family IDs. Contracts: 9 inserted lines, only UAE L10
  // keys removed/replaced in the registry. Renderer: one G10-only branch.
  // G1 source/math job 140633064075 passed 779/779; authenticated G1
  // acceptance remains independently required on the current candidate.
  // This is a technical compatibility pin, not new academic approval.
  const auditedG10Compatibility=new Map([
    ['src/Edulytics.Services/Mathematics/ExactSkillContractQuestionEngine.cs',
      '5e3291a7924a80a9c365e12b3343cdca3d84d046'],
    ['src/Edulytics.Core/Mathematics/Practice/LessonPracticeContracts.cs',
      '8dd85b770eddae78580d7ad7e3cf48cb8f091ebf'],
    ['src/Edulytics.Web/Presentation/PracticeMathVisualRenderer.cs',
      'acc0dfc41471d8f85a9b7191f228d54888729f44']
  ]);
  // UAE G11 Unified: exact technical compatibility pins after comparing the
  // four changed blobs against previously accepted main 1c3db842. The original
  // 96 G1 candidate family IDs remain disjoint from G11-only routing.
  // This is NOT a fresh academic or runtime acceptance. Current candidate
  // G1 mathematics and authenticated acceptance checks remain mandatory.
  const auditedG11Compatibility=new Map([
    ["src/Edulytics.Services/Mathematics/ExactSkillContractQuestionEngine.cs", "f1f37a2d2b240e931ddfa70c16fbd4eb9d7979db"],
    ["src/Edulytics.Core/Mathematics/Practice/LessonPracticeContracts.cs", "38958f4e3a9bce4da5f8d2cffe838ac14883bf20"],
    ["src/Edulytics.Web/Presentation/PracticeMathVisualRenderer.cs", "18958f79a05cadd4c6666c13d77d9d788770e6f3"],
    ["tools/phase29/b001_practice_attempt_probe.py", "1713ad6d9c8a6e3060f2658afaba8ebae58f4466"]
  ]);
  const names=spawnSync('git',['diff','--name-only',proofSha,releaseSha,'--',...verifiedScope],{cwd:ROOT,encoding:'utf8'});
  if(names.status!==0)return false;
  const changed=names.stdout.trim().split(/\r?\n/).filter(Boolean);
  if(changed.length===0 || changed.some(p=>!auditedG1UnaffectedDeltas.has(p)))return false;
  return changed.every(p=>{
    const hashes=auditedG1UnaffectedDeltas.get(p);
    const oldFile=spawnSync('git',['rev-parse',proofSha+':'+p],{cwd:ROOT,encoding:'utf8'});
    const newFile=spawnSync('git',['rev-parse',releaseSha+':'+p],{cwd:ROOT,encoding:'utf8'});
    return oldFile.status===0 && newFile.status===0 &&
      oldFile.stdout.trim()===hashes[0] && (newFile.stdout.trim()===hashes[1] ||
      newFile.stdout.trim()===auditedG10Compatibility.get(p) ||
      newFile.stdout.trim()===auditedG11Compatibility.get(p) ||
      // Owner-retired UAE G11: exact G10-pinned contract blob minus precisely
      // the two UAE L11 General/Advanced unit-rate declarations (16 lines).
      // Verified all other source lines identical; no new G1 academic proof.
      (p==='src/Edulytics.Core/Mathematics/Practice/LessonPracticeContracts.cs' &&
       auditedG10Compatibility.get(p)==='8dd85b770eddae78580d7ad7e3cf48cb8f091ebf' &&
       newFile.stdout.trim()==='602ca84ab52550579fc4e958566e0a4323f1aa4d') ||
      // UAE G10 only: exact additive engine blob, independently compared
      // against pinned base 83c31a13. All 11,098 baseline lines (including
      // trailing split line) remain in order; 1,309 original G10 additions; the second exact blob also normalizes Arabic digits in eight reused numerical families (ten observed failures).
      // No waiver of current-SHA G1 math or authenticated runtime checks.
      (p==='src/Edulytics.Services/Mathematics/ExactSkillContractQuestionEngine.cs' &&
       hashes[1]==='fa4d40a57669f766e4cf2ce69ed6d573c6736d24' &&
       ['05a9ad87b9674a60aa3063318aaf79d8ce64b4c6','bba658ea67ad9acaf7889b082d7ea359ae7776b4'].includes(newFile.stdout.trim())));
  });
}
// Source-specific criteria are independent minimums from the already-reviewed
// first-party task rubrics. Authorship selection still comes from the candidate
// map; a generic "Authorship + Math accuracy" rubric cannot silently erase the
// four-collection gallery, shape-construction or two-question requirements.
const REQUIRED_SOURCE_RUBRIC_CRITERIA=Object.freeze({
  65:['Authorship','Sufficient data','Math accuracy'],
  74:['Authorship','Math accuracy','Different representations','Original four-collection gallery'],
  119:['Authorship','Math accuracy','Representation','Peer work'],
  123:['Authorship','Math accuracy','Source task specificity'],
  124:['Authorship','Math accuracy','Three source nonexamples'],
  125:['Authorship','Math accuracy','Five source squares and three source non-squares'],
  126:['Authorship','Math accuracy','Same-outline alternate construction'],
  135:['Authorship','Math accuracy','Schedule consistency'],
  142:['Two original questions','Grounded values','Math and answer'],
  144:['Authorship','Math accuracy','Three distinct expressions'],
  146:['Authorship','Valid clues','Solution and consistency']
});
function validSourceAuthorshipRubric(ordinal,candidate,rubric) {
  const minimum=REQUIRED_SOURCE_RUBRIC_CRITERIA[ordinal];
  if(!minimum||!candidate||!rubric||
     rubric.lessonOrdinal!==ordinal||rubric.lessonCode!==candidate.lessonCode||
     rubric.status!==(ordinal===142
       ?'FIRST_PARTY_TEACHER_REVIEW_RUBRIC_PREPARED_NOT_CERTIFIED'
       :'TEACHER_REVIEW_REQUIRED_NOT_CERTIFIED')||
     rubric.academicAcceptance==='INTERNALLY_ACCEPTED'||
     rubric.gradeRelease==='GO'||
     !Array.isArray(rubric.teacherRubric)||rubric.teacherRubric.length<minimum.length)
    return false;
  const criteria=new Map();
  for(const entry of rubric.teacherRubric) {
    if(typeof entry?.criterion!=='string'||!entry.criterion.trim()||
       typeof entry.required!=='string'||entry.required.trim().length<25||
       criteria.has(entry.criterion))return false;
    criteria.set(entry.criterion,entry.required);
  }
  return minimum.every(name=>criteria.has(name));
}

// V1 accepts source-grounded lesson readiness, not synthetic human activity.
function validLessonAssessment(ordinal,e,checkFile=validEvidenceFile,releaseSha) {
  if(!Array.isArray(e.allowedFamilies)||!Number.isInteger(ordinal)||
     ordinal<51||ordinal>146)return false;
  // The original five-lesson V1 requires lesson-specific Practice selected
  // from ORIGINAL source goals. Merely naming any gradeable family is NOT
  // evidence that the learner's actual lesson task was assessed.
  // The map itself is separately cross-checked against the real registered
  // C# lesson contract and authenticated HTTPS family in this PR.
  const mapping=load(CANDIDATE_FAMILY_MAP);
  const candidate=mapping.records?.[ordinal-51];
  if(mapping.academicAcceptance!=='NOT_CLAIMED'||!candidate||
      candidate.ordinal!==ordinal || typeof candidate.lessonCode!=='string')
      return false;
  const expected=sourceGroundedFamilies(candidate);
  if(!expected||e.allowedFamilies.length!==expected.length||
      e.allowedFamilies.some((family,i)=>family!==expected[i]))
      return false;
  const assessmentMode=candidate.assessmentMode;
  if(!['DIGITAL_PRACTICE','DIGITAL_AND_SOURCE_AUTHORED_TASK',
       'SOURCE_AUTHORED_TASK'].includes(assessmentMode))return false;
  const needsDigital=assessmentMode!=='SOURCE_AUTHORED_TASK';
  const needsAuthorship=assessmentMode!=='DIGITAL_PRACTICE';
  if(!needsAuthorship && candidate.teacherOnlyRubric!=null)return false;
  if(needsDigital && (e.allowedFamilies.length===0 ||
      e.realPracticeGradingPersisted!==true ||
      e.independentCorrectAndWrongAnswersVerified!==true ||
      !validProof(e.independentGradingProofPath,e.independentGradingProofSha256,
        e.independentGradingProofReference,releaseSha,checkFile) ||
      !validProof(e.runtimePracticeProofPath,e.runtimePracticeProofSha256,
        e.runtimePracticeProofReference,releaseSha,checkFile)))return false;
  if(!needsDigital && e.allowedFamilies.length!==0)return false;
  if(needsAuthorship) {
    if(e.originalAuthorshipTaskReviewed!==true ||
       e.learnerAuthoredTaskRendered!==true ||
       e.teacherReviewRubricAvailable!==true ||
       e.actualTeacherObservationNotClaimed!==true)return false;
    // The original source task, not a maintenance list of lesson numbers,
    // decides whether real learner-authored instructions and a first-party
    // teacher rubric are mandatory for this lesson.
    const name=candidate.teacherOnlyRubric;
    if(typeof name!=='string' ||
       !/^lesson-\d+-[a-z0-9-]+-rubric\.json$/.test(name) ||
       !name.startsWith('lesson-'+ordinal+'-'))return false;
    let rubric;
    try {
      rubric=load('artifacts/curriculum-delivery/US-CCSS-MATH/G1/'+name);
    } catch {
      return false; // Missing or invalid rubric is a denial, not an approval.
    }
    if(!validSourceAuthorshipRubric(ordinal,candidate,rubric))return false;
  }
  return true;
}

function evaluate(manifest,ledger,candidateSha) {
  const issues=[],missing=[];
  if(!Array.isArray(manifest?.lessons)) return {outcome:'NO_GO',issues:['No valid grade manifest']};
  const source=manifest.lessons,rows=ledger?.newLessons||[];
  if(source.length!==146 || source.some((x,i)=>x.gradeOrdinal!==i+1) ||
     new Set(source.map(x=>x.lessonCode)).size!==146) issues.push('Canonical inventory is not unique/ordered 146');
  if(ledger?.schemaVersion!==1||ledger?.planId!==PLAN||ledger?.programme!=='US-CCSS-MATH'||ledger?.grade!=='G1'||ledger?.gradeCount!==146)
    issues.push('Incorrect plan, grade or grade count');
  const h=ledger?.historical;
  if(h?.first!==1||h?.last!==50||h?.count!==50||h?.status!=='HISTORICALLY_RELEASED_NO_RETEST'||
     h?.lastBatch!=='US-CCSS-G1-010'||h?.mainSha!==HISTORIC_SHA||
     h?.sourceEvidence!=='https://github.com/EIAS79/Edulytics/pull/566#issuecomment-6253349510')
    issues.push('Historical 50-lesson snapshot tampered/missing');
  if(ledger?.newScope?.first!==51||ledger?.newScope?.last!==146||ledger?.newScope?.count!==96||rows.length!==96)
    issues.push('New lesson scope must be exactly 51-146');
  if(candidateSha!==undefined && !isSha(candidateSha)) issues.push('Candidate SHA must be exact 40 hex');
  let accepted=0, firstUnfinished=147;
  const unverifiedDeclaredAcceptances=[];
  const stableProofCache=new Map();
  const verifiedProof=(sha,paths)=>{
    if(candidateSha===undefined)return true;
    const key=sha+':'+JSON.stringify(paths);
    if(!stableProofCache.has(key))
      stableProofCache.set(key,sourceUnchangedSinceProof(sha,candidateSha,paths));
    return stableProofCache.get(key);
  };
  for(let i=0;i<96;i++){
    const ord=i+51,original=source[i+50],r=rows[i];
    if(!r||!original){missing.push({ordinal:ord,reason:'Missing canonical/new lesson'});firstUnfinished=Math.min(ord,firstUnfinished);continue;}
    if(r.ordinal!==ord||r.lessonCode!==original.lessonCode||
       r.unit!==original.unitNumber||r.lessonNumber!==original.lessonNumber||
       r.title!==original.title||r.sourceTeacherUrl!==original.sourceTeacherUrl||
       JSON.stringify(r.outcomeCodes)!==JSON.stringify(original.officialOutcomeCodes)) {
       issues.push('Lesson identity mismatch at '+ord);firstUnfinished=Math.min(ord,firstUnfinished);continue;
    }
    if(r.status!=='INTERNALLY_ACCEPTED'){missing.push({ordinal:ord,reason:'Not accepted: '+r.status});firstUnfinished=Math.min(ord,firstUnfinished);continue;}
    const e=r.evidence||{};
    const valid = (e.reviewedOriginalTeacherSource===true && e.reviewedOriginalStudentTask===true &&
      e.licenseVerified===true && e.actualLearnerRenderingVerified===true &&
      validLessonAssessment(ord,e,validEvidenceFile,candidateSha) &&
      Array.isArray(e.forbiddenFamilies)&&
      Array.isArray(e.sourceObjectives)&&e.sourceObjectives.length>0 &&
      isHash(e.sourceSha256)&&isHash(e.effectiveStudentBodySha256)&&
      e.sourceSha256===original.teacherPreparationSha256 &&
      isSha(e.testedCodeSha) && verifiedProof(e.testedCodeSha,e.affectedCodePaths) &&
      validProof(e.sourceReviewPath,e.sourceReviewFileSha256,
        e.sourceReviewReference,candidateSha) &&
      Array.isArray(e.tests)&&e.tests.length>0 &&
      e.tests.every(x=>validProof(x.path,x.sha256,x.reference,candidateSha)));
    if(!valid){missing.push({ordinal:ord,reason:'Invalid/missing verifiable source, grading, runtime, tests or exact-candidate evidence'});unverifiedDeclaredAcceptances.push(ord);firstUnfinished=Math.min(ord,firstUnfinished);continue;}
    accepted++;
  }
  if(ledger?.nextOrdinal!==firstUnfinished) issues.push('Progress nextOrdinal disagrees with verified acceptance; expected '+firstUnfinished);
  const ready=issues.length===0 && missing.length===0 && accepted===96;
  return {planId:PLAN,grade:'G1',historicReleasedCount:50,historicRetestedCount:0,
    newRequired:96,newAccepted:accepted,newNotAccepted:96-accepted,
    // Distinguish historical ledger labels from CURRENT exact-SHA acceptance.
    // Never promote an old label, invalidate its history or relax NO_GO.
    declaredNewAccepted:rows.filter(x=>x?.status==='INTERNALLY_ACCEPTED').length,
    unverifiedDeclaredAcceptances,
    firstVerifiedUnfinishedOrdinal:firstUnfinished,
    gradeCoverageOnSuccess:ready?146:null,
    outcome:ready?'GRADE_READY_FOR_REQUIRED_CI_AND_RELEASE':'NO_GO',
    productionLive:false,ownerUat:'PENDING',
    issues,missing};
}
function main(args){
  const manifest=load(MANIFEST),ledger=load(LEDGER);
  const shaArg=args.find(x=>x.startsWith('--sha='));
  const sha=shaArg?.slice(6);
  if(args.includes('--release')&&!sha) throw new Error('Use --release --sha=<exact-commit-sha>');
  if(args.includes('--release')){
    const actual=spawnSync('git',['rev-parse','HEAD'],{cwd:ROOT,encoding:'utf8'});
    if(actual.status!==0||actual.stdout.trim()!==sha)
      throw new Error('Refusing academic decision on a different code SHA than the checked-out candidate');
  }
  const report=evaluate(manifest,ledger,args.includes('--release')?sha:undefined);
  if(args.includes('--inspect')) report.missing=report.missing.slice(0,5);
  console.log(JSON.stringify(report,null,2));
  if(report.issues.length || (args.includes('--release') && report.outcome==='NO_GO'))process.exitCode=1;
}
if(require.main===module){try{main(process.argv.slice(2));}catch(e){console.error(e.stack);process.exitCode=2;}}
module.exports={initial,validLessonAssessment,evaluate,validEvidenceFile,
  validGitEvidenceReference,sourceGroundedFamilies,sourceUnchangedSinceProof,
  validSourceAuthorshipRubric};
