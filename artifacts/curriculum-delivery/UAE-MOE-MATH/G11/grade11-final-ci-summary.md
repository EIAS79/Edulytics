# Grade 11 Unified Arabic Stage D — exact candidate Final CI

- Candidate: `45c1526e2b15290e91381e7aaae6afd5a9daf56c`
- Tested PR merge ref: `1693c445420ae3b0452ebb44074b3d8c2be8aa2d`
- Merged main: `2995204967c5fb42f07a08842446095b8c0ab76c`
- Scope: 130 lessons / 19 units; Arabic Unified; `g11-unified-ar-v2-020-authored`.
- [Grade 11 Final CI](https://github.com/EIAS79/Edulytics/actions/runs/50659671708): three successful jobs (structural, owner first-party source gate, compiled math plus isolated actual-candidate runtime). All 3,821 Grade 11 and 17,048 related regression tests passed (zero failures/skips).
- [Compiled and runtime job](https://github.com/EIAS79/Edulytics/actions/runs/50659671708/job/156319414568): direct log reconciliation of all 130 ordinals at widths 390 and 1280, both PASS for each (260 passes); each ordinal has the PASS marker for persisted correct, well-formed wrong and malformed Practice answers (390 attempts). Synthetic assessment draft, exact-skill generation, teacher review/publication and student submission/grade persistence evidenced.
- Artifacts: [static preflight](https://github.com/EIAS79/Edulytics/actions/runs/50659671708/artifacts/17380235157), [compiled results](https://github.com/EIAS79/Edulytics/actions/runs/50659671708/artifacts/17379583562), [runtime diagnostic](https://github.com/EIAS79/Edulytics/actions/runs/50659671708/artifacts/17379768709), [owner source gate](https://github.com/EIAS79/Edulytics/actions/runs/50659671708/artifacts/17378474902).
- Candidate PR-event workflows: 38 success and two skipped (not used as success substitutions). Candidate branch-event targeted repair [50659664018](https://github.com/EIAS79/Edulytics/actions/runs/50659664018) and disposable rehearsal [50659664123](https://github.com/EIAS79/Edulytics/actions/runs/50659664123) both successful; the latter is D.4, not a second final D.3.
- Merged main push-event workflows: 14 successful, including [full grade gate](https://github.com/EIAS79/Edulytics/actions/runs/50662181242) and [Evaluation Production Gate](https://github.com/EIAS79/Edulytics/actions/runs/50662181258).
- [PR #658](https://github.com/EIAS79/Edulytics/pull/658) is already merged. [Production postflight](https://github.com/EIAS79/Edulytics/pull/658#issuecomment-7909499798) on Render live and Neon recorded 130 published Arabic lessons / 19 units and exact identity/title/order matches. Do not equate synthetic D.3 and live production learner UI.

## Disposition

Owner-approved first-party Arabic content; 49 verified source denominators, 81 unverified, overall literal source parity UNKNOWN. Independent teacher review and third-party publisher parity are not certified here. See `grade11-release-validation.json` for current per-lesson technical proof and outstanding authenticated-production gate. No production-data writes, repeat import or redeployment were initiated for this evidence record.

