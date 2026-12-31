# G12-001 — Source-action reconciliation

**Date:** 2026-12-31  
**Index:** G12-U01-L01 — مفهوم الدالة والمجال والمدى  
**Source snapshot:** G12-20261222-OWNER-LOCAL-INITIAL  
**Input ledger:** lesson-001-source-elements.json  
**Related visual audit:** lesson-001-direct-visual-source-audit.md

## Count reconciliation

The existing JSON contains **218 source-action records**. The earlier summary fields state 110 numbered items and 167 numbered/subpart action candidates. The category counts reconcile as follows:

| Category | Records | Treatment |
|---|---:|---|
| Objectives | 2 | Instructional source elements |
| Concepts | 11 | Instructional source elements |
| Context framing | 1 | Instructional source element |
| Worked examples | 18 | Instructional source elements |
| Guided checks | 19 | Instructional source elements |
| **Non-numbered instructional elements** | **51** | Must map to original explanation/example/visual/cool-down or an explicit gap |
| Practice | 102 | Includes numbered lesson tasks and subparts, plus cumulative-review entries |
| Visual practice | 8 | Requires actual graph/visual interaction or teacher-review alternative |
| Contextual practice | 13 | Preserve context and interpretation, not just numerical answer |
| Modeling | 9 | Preserve model construction/assumptions/domain/interpretation |
| Investigation | 4 | Open exploration; teacher rubric required where not digitally verifiable |
| Error analysis | 1 | Must assess diagnosis and correction, not just final value |
| Written reasoning | 10 | Requires written justification/teacher review where appropriate |
| Challenge | 1 | Extended reasoning task |
| Cumulative review | 19 | Separate comprehensive review items 92–110; do not include in current lesson mastery denominator |
| **Numbered/subpart task candidates (all task categories)** | **167** | Existing ledger count; includes the 19 cumulative-review records |
| **Current lesson task candidates after excluding cumulative review** | **148** | 167 − 19; provisional until atomic/subpart validation |
| **Total records** | **218** | 51 instructional elements + 167 task candidates |

## Important interpretation

- The number **167 is not 167 separate numbered parent questions**. It is the ledger's count of task/action candidates after decomposing numbered prompts/subparts and including the 19 comprehensive-review entries.
- The current lesson's provisional task-action count is **148**, after separating cumulative review items 92–110. The numbered lesson section itself is visually bounded as exercises 1–91 on printed pages 9–11; comprehensive review starts separately on printed page 12.
- The source ledger currently has **218 records**, but its own counts are candidate counts. They do not prove that every subpart, diagram action, graph-reading requirement, input/output interpretation, or open response is atomically and non-overlappingly represented.
- Repeated expectedMathematics labels across questions are skill-family summaries, not evidence that the underlying questions are duplicates. Every source item and subpart must retain a unique source ID and be mapped separately.
- A digital question family may serve multiple items only after confirming equivalent mathematical demand, response type, representation, boundary cases and grading logic. Contextual, visual, investigation, error-analysis and written-reasoning items must not be collapsed into ordinary numeric questions.

## Next A-stage work

1. Validate all 167 task candidates against the rendered numbered pages and their visible subparts, including the parent-to-subpart relationships.
2. Validate the 51 non-numbered instructional records against pages 4–8, including diagrams and terminology; add any omitted visual/teacher affordance as a new source element only with direct page evidence.
3. Reconcile the 19 cumulative-review entries as a separate review set, preserving them in the source inventory while excluding them from this lesson's mastery assessment denominator.
4. Link each of the 218 records to a unique Edulytics artifact or a precise explicit gap; no record is accepted as covered merely because a broad lesson explanation mentions the topic.

## Status

**RECONCILIATION_PARTIAL — DENOMINATOR_NOT_VERIFIED.** This report clarifies the arithmetic and scope separation; it does not certify 1:1 semantic parity, close Stage A, complete B/C, or authorize G12-002.