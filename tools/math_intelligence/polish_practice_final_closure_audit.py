#!/usr/bin/env python3
from __future__ import annotations

import argparse
import json
import os
from pathlib import Path
from typing import Any

import full_practice_completion_matrix
from polish_practice_map import load_polish_outcome_mappings

ROOT = Path(__file__).resolve().parents[2]
CURRICULUM_DIR = ROOT / "src/Edulytics.Core/Curriculum/LessonContent/Packs"
SOURCE_EVIDENCE = (
    ROOT
    / "src/Edulytics.Core/Mathematics/Curriculum"
    / "polish-outcome-source-evidence.v1.json"
)
REPORT = ROOT / "artifacts/math-intelligence/pl-1569-final-closure-audit.json"


def read_json(path: Path) -> Any:
    return json.loads(path.read_text(encoding="utf-8-sig"))


def commit_sha() -> str:
    return os.environ.get("GITHUB_SHA", "").strip() or "local-uncommitted"


def polish_lessons() -> list[dict[str, Any]]:
    result: list[dict[str, Any]] = []
    for path in sorted(CURRICULUM_DIR.glob("*.lesson-content-pack.json")):
        doc = read_json(path)
        if str(doc.get("PackCode") or "") != "PL-NATIONAL-MATH":
            continue
        lessons = doc.get("Lessons") or []
        if not isinstance(lessons, list):
            continue
        for row in lessons:
            if isinstance(row, dict):
                result.append(row)
    return result


def audit() -> dict[str, Any]:
    blockers: list[str] = []

    mappings, mapping_errors = load_polish_outcome_mappings()
    blockers.extend(f"mapping: {message}" for message in mapping_errors)

    evidence_doc = read_json(SOURCE_EVIDENCE)
    evidence_rows = evidence_doc.get("entries") or []
    evidence_by_code = {
        str(row.get("outcomeCode") or ""): row
        for row in evidence_rows
        if isinstance(row, dict) and str(row.get("outcomeCode") or "").strip()
    }

    if int(evidence_doc.get("outcomeCount") or 0) != 306:
        blockers.append(
            "source evidence declared outcomeCount must equal 306"
        )
    if len(evidence_by_code) != 306:
        blockers.append(
            f"source evidence must contain 306 unique outcomes; got {len(evidence_by_code)}"
        )
    if set(mappings) != set(evidence_by_code):
        missing_map = sorted(set(evidence_by_code) - set(mappings))
        missing_evidence = sorted(set(mappings) - set(evidence_by_code))
        if missing_map:
            blockers.append(
                "official outcomes missing Practice mapping: " + ", ".join(missing_map)
            )
        if missing_evidence:
            blockers.append(
                "Practice mappings missing official evidence: " + ", ".join(missing_evidence)
            )

    lessons = polish_lessons()
    if len(lessons) != 1569:
        blockers.append(
            f"Polish learner lesson count must equal 1569; got {len(lessons)}"
        )

    lesson_codes: set[str] = set()
    for lesson in lessons:
        code = str(lesson.get("LessonCode") or "").strip()
        if not code:
            blockers.append("Polish lesson has blank LessonCode")
            continue
        if code in lesson_codes:
            blockers.append(f"duplicate Polish LessonCode: {code}")
        lesson_codes.add(code)

        if bool(lesson.get("IsSupporting")):
            blockers.append(f"{code}: Polish remediation target must not be Supporting")

        outcomes = [
            str(value).strip()
            for value in (lesson.get("OutcomeCodes") or [])
            if str(value).strip()
        ]
        if len(outcomes) != 1:
            blockers.append(
                f"{code}: expected exactly one official OutcomeCode, got {len(outcomes)}"
            )
            continue

        outcome = outcomes[0]
        if outcome not in mappings:
            blockers.append(f"{code}: exact Practice mapping missing for {outcome}")
        if outcome not in evidence_by_code:
            blockers.append(f"{code}: official source evidence missing for {outcome}")

    matrix = full_practice_completion_matrix.audit()
    rows = list(matrix.get("lessons") or [])
    polish_rows = [
        row for row in rows
        if str(row.get("packCode") or "") == "PL-NATIONAL-MATH"
    ]
    if len(polish_rows) != 1569:
        blockers.append(
            f"completion matrix must contain 1569 Polish rows; got {len(polish_rows)}"
        )

    for row in polish_rows:
        code = str(row.get("lessonCode") or "")
        if row.get("practiceEligibility") != "PRACTICE_ELIGIBLE":
            blockers.append(
                f"{code}: practiceEligibility={row.get('practiceEligibility')}"
            )
        if row.get("practiceEligibilityReasonCode") != "POLISH_EXACT_OUTCOME_MAP":
            blockers.append(
                f"{code}: eligibility reason is not POLISH_EXACT_OUTCOME_MAP"
            )
        if row.get("terminalPracticeStatus") != "READY_VERIFIED":
            blockers.append(
                f"{code}: terminalPracticeStatus={row.get('terminalPracticeStatus')}"
            )
        if not bool(row.get("approvedMapping")):
            blockers.append(f"{code}: approved mapping missing")
        if not list(row.get("primarySkills") or []):
            blockers.append(f"{code}: primary skills missing")
        if not list(row.get("questionFamilies") or []):
            blockers.append(f"{code}: question families missing")
        if not bool(row.get("solverReady")):
            blockers.append(f"{code}: solver not ready")
        if not bool(row.get("verifierReady")):
            blockers.append(f"{code}: verifier not ready")
        if list(row.get("blockerCodes") or []):
            blockers.append(
                f"{code}: blockers={','.join(str(x) for x in row.get('blockerCodes') or [])}"
            )

    summary = matrix.get("summary") or {}
    # The existing full catalogue has 5,110 lessons. Grade 12 contributes
    # exactly 73 additional canonical OpenStax Precalculus lessons when present.
    # Preserve the legacy denominator when this check runs on main without G12,
    # and fail closed for partial or unexpected Grade 12 introductions.
    grade12_prefix = "PED:US-CCSS-MATH:HS:ADV:PRECALC:OPENSTAX-2017:"
    grade12_count = sum(
        str(row.get("lessonCode") or "").startswith(grade12_prefix)
        for row in rows
    )
    if grade12_count not in (0, 73):
        blockers.append(
            f"Grade 12 candidate must contain exactly 73 lessons, got {grade12_count}"
        )
    # The source-selected UAE G4 owner-authored replacement changes exactly
    # 93 existing lesson identities to 132, adding 39 to the canonical total.
    # Preserve the 5,110 historical baseline on older/reusable snapshots,
    # reject any partially installed or silently drifting G4 catalogue.
    grade4_prefix = "PED:UAE-MOE-MATH:L4:COMMON:"
    grade4_count = sum(
        str(row.get("lessonCode") or "").startswith(grade4_prefix)
        for row in rows
    )
    if grade4_count not in (93, 132):
        blockers.append(
            f"UAE Grade4 must retain 93 legacy or exactly 132 owner-approved replacement lessons; got {grade4_count}"
        )
    # The historical 5,110 catalogue includes 59 English UAE Grade6
    # General lesson slots. The owner-authorised 128 Arabic replacements
    # contribute exactly +69, without changing any Polish mapped outcome.
    # Accept only either complete historical identity set (59) or complete
    # Arabic set (128); a partial migration is a genuine release blocker.
    grade6_prefix = "PED:UAE-MOE-MATH:L6:GENERAL:"
    grade6_count = sum(
        str(row.get("lessonCode") or "").startswith(grade6_prefix)
        for row in rows
    )
    if grade6_count not in (59, 128):
        blockers.append(
            f"UAE Grade6 must retain 59 legacy or exactly 128 owner-approved Arabic lessons; got {grade6_count}"
        )
    # Owner-approved UAE G7 General Arabic replacement has exactly 78
    # first-party lesson identities instead of 62 obsolete English ones.
    # Preserve Polish's independent 1,569/306 outcome invariants, while
    # rejecting partial or silently drifted cross-curriculum totals.
    grade7_prefix = "PED:UAE-MOE-MATH:L7:GENERAL:"
    grade7_count = sum(
        str(row.get("lessonCode") or "").startswith(grade7_prefix)
        for row in rows
    )
    if grade7_count not in (62, 78):
        blockers.append(
            "UAE Grade7 General must be exactly 62 old or 78 approved "
            f"Arabic lessons, got {grade7_count}"
        )
    # Grade8 General uses exactly 77 historical English lesson identities
    # or the owner's approved 76 Arabic lessons. No other G8 pathway, G7
    # lesson, Polish outcome, or curriculum identity may change here.
    grade8_general_prefix = "PED:UAE-MOE-MATH:L8:GENERAL:"
    grade8_general_count = sum(
        str(row.get("lessonCode") or "").startswith(grade8_general_prefix)
        for row in rows
    )
    if grade8_general_count not in (77, 76):
        blockers.append(
            "UAE Grade8 General must be exactly 77 old or 76 approved "
            f"Arabic lessons, got {grade8_general_count}"
        )
    # Grade8 Advanced was owner-retired as an exact 77-lesson cohort.
    # Historical and retired inventories remain distinct, never arbitrary.
    grade8_advanced_count = sum(
        str(row.get("lessonCode") or "").startswith(
            "PED:UAE-MOE-MATH:L8:ADVANCED:")
        for row in rows
    )
    if grade8_advanced_count not in (0, 77):
        blockers.append(
            f"UAE Grade8 Advanced expected retired 0 or historical 77; got {grade8_advanced_count}"
        )
    # The 220 historical Grade 9 lessons were permanently retired. Their
    # return must fail, but the NEW owner-authored Grade 9 General Arabic
    # candidate is an exact, different 82-lesson identity set (80 independently
    # verified digital contracts and 2 separately evidenced teacher-only tasks).
    # This remains a catalogue/Practice check, not textbook literal parity.
    g9_prefix = "PED:UAE-MOE-MATH:L9:GENERAL:"
    grade9_general_rows = [
        row for row in rows
        if str(row.get("lessonCode") or "").startswith(g9_prefix)
    ]
    grade9_general_count = len(grade9_general_rows)
    legacy_grade9_rows = [
        str(row.get("lessonCode") or "")
        for row in rows
        if str(row.get("lessonCode") or "").startswith("PED:UAE:G9:")
        or (str(row.get("lessonCode") or "").startswith("PED:UAE-MOE-MATH:L9:")
            and not str(row.get("lessonCode") or "").startswith(g9_prefix))
    ]
    if legacy_grade9_rows:
        blockers.append(
            f"Retired UAE Grade9 legacy/Advanced lesson identities returned: "
            f"{len(legacy_grade9_rows)}"
        )
    if grade9_general_count not in (0, 82):
        blockers.append(
            "New Grade9 General Arabic catalogue must contain exactly 0 "
            f"or 82 complete lessons, got {grade9_general_count}"
        )

    approved_teacher_only_codes = {
        "PED:UAE-MOE-MATH:L9:GENERAL:13:07:CONGRUENCE-TRANSFORMATIONS",
        "PED:UAE-MOE-MATH:L9:GENERAL:13:08:TRIANGLES-AND-COORDINATE-PROOF",
    }
    non_standalone_rows = [
        row for row in rows
        if row.get("terminalPracticeStatus") == "NON_STANDALONE_WITH_EVIDENCE"
    ]
    expected_teacher_only_codes = (
        approved_teacher_only_codes if grade9_general_count == 82 else set()
    )
    actual_teacher_only_codes = {
        str(row.get("lessonCode") or "") for row in non_standalone_rows
    }
    if actual_teacher_only_codes != expected_teacher_only_codes:
        blockers.append(
            "Non-standalone exceptions differ from the two exact Grade9 "
            "teacher-only source-based lesson identities"
        )

    if grade9_general_count == 82:
        digital_rows = [
            row for row in grade9_general_rows
            if row.get("terminalPracticeStatus") == "READY_VERIFIED"
            and row.get("independentG9OwnerScopedDigitalContractVerified") is True
        ]
        teacher_rows = [
            row for row in grade9_general_rows
            if str(row.get("lessonCode") or "") in approved_teacher_only_codes
            and row.get("grade9TeacherReviewOnlyWithEvidence") is True
            and row.get("practiceEligibility") == "NON_STANDALONE_WITH_EVIDENCE"
            and row.get("terminalPracticeStatus") == "NON_STANDALONE_WITH_EVIDENCE"
        ]
        if len(digital_rows) != 80 or len(teacher_rows) != 2:
            blockers.append(
                "Grade9 General must have exactly 80 genuinely verified "
                "digital contracts and 2 evidenced teacher-only lessons; "
                f"found {len(digital_rows)} digital / {len(teacher_rows)} teacher"
            )
    # UAE Grade10 replaces exactly 48 General + 52 Advanced legacy rows
    # with 148 owner-approved General identities. Use the independent
    # blueprint and legacy-scope manifests, not the observed global total.
    # This accounts for a +48 catalogue delta without weakening the Polish
    # 1,569 lesson / 306 Outcome invariants or permitting partial migrations.
    g10_prefix = "PED:UAE-MOE-MATH:L10:"
    g10_rows = [
        row for row in rows
        if str(row.get("lessonCode") or "").startswith(g10_prefix)
    ]
    g10_codes = {str(row.get("lessonCode") or "") for row in g10_rows}
    g10_legacy = read_json(
        ROOT / "src/Edulytics.Data/Seeding/Grade10/legacy-scope.json"
    )
    g10_blueprint = read_json(
        ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs"
        / "uae-g10-general-t1-ogl-v1.lesson-blueprint.json"
    )
    g10_legacy_codes = {row["code"] for row in g10_legacy["legacyLessons"]}
    g10_candidate_codes = {row["LessonCode"] for row in g10_blueprint["Lessons"]}
    g10_delta = 0
    if (
        len(g10_legacy["legacyLessons"]) != 100
        or len(g10_legacy_codes) != 100
        or sum(code.startswith(g10_prefix + "GENERAL:") for code in g10_legacy_codes) != 48
        or sum(code.startswith(g10_prefix + "ADVANCED:") for code in g10_legacy_codes) != 52
    ):
        blockers.append("Grade10 legacy scope must contain the exact 48 General + 52 Advanced identities")
    if len(g10_rows) == 100 and g10_codes == g10_legacy_codes:
        pass
    elif (
        len(g10_blueprint["Lessons"]) == 148
        and len(g10_candidate_codes) == 148
        and all(code.startswith(g10_prefix + "GENERAL:") for code in g10_candidate_codes)
        and len(g10_candidate_codes & g10_legacy_codes) == 48
        and len(g10_rows) == 148
        and g10_codes == g10_candidate_codes
        and all(
            row.get("independentG10FirstPartyExactContractPendingRuntime") is True
            and row.get("practiceEligibility") == "PRACTICE_ELIGIBLE"
            and row.get("terminalPracticeStatus") == "READY_VERIFIED"
            for row in g10_rows
        )
    ):
        g10_delta = 148 - 100
    else:
        blockers.append("Grade10 catalogue must match either the exact legacy identities or all 148 owner-scoped General contracts")

    g11_blueprint = read_json(
        ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs"
        / "uae-g11-unified-ar-v2.lesson-blueprint.json"
    )
    g11_expected = {lesson["LessonCode"] for lesson in g11_blueprint["Lessons"]}
    g11_actual = [row["lessonCode"] for row in rows
                  if str(row.get("lessonCode") or "").startswith("PED:UAE-MOE-MATH:L11:")]
    if (len(g11_expected) != 130 or len(g11_actual) != 130
            or set(g11_actual) != g11_expected
            or not all(code.startswith("PED:UAE-MOE-MATH:L11:UNIFIED:") for code in g11_actual)):
        blockers.append("UAE Grade11 must contain exactly the 130 Unified identities and no retired routes")
    expected_catalogue_count = (
        5110 - 93 + grade4_count + grade12_count + g10_delta - 123 + 130
        - 59 + grade6_count - 62 + grade7_count
        - 77 + grade8_general_count - (77 - grade8_advanced_count)
        - 220 + grade9_general_count
    )
    expected_teacher_only_count = (
        2 if grade9_general_count == 82 else 0
    )
    expected_eligible_count = expected_catalogue_count - expected_teacher_only_count
    required_global = {
        "lessonCount": expected_catalogue_count,
        "practiceEligibleLessonCount": expected_eligible_count,
        "READY_VERIFIED": expected_eligible_count,
        "internalBlockerCount": 0,
    }
    for key, expected in required_global.items():
        actual = int(summary.get(key, 0))
        if actual != expected:
            blockers.append(
                f"global matrix {key} expected {expected}, got {actual}"
            )

    if int(summary.get("nonStandaloneLessonCount", 0)) != expected_teacher_only_count:
        blockers.append(
            "Only the two exact source-evidenced Grade9 teacher-reviewed "
            f"lessons may be non-standalone; expected {expected_teacher_only_count}, "
            f"got {summary.get('nonStandaloneLessonCount', 0)}"
        )
    if int(summary.get("practiceEligibleBlockedCount", 0)) != 0:
        blockers.append(
            "full catalogue must have zero Practice-eligible blocked lessons"
        )

    return {
        "schemaVersion": 1,
        "audit": "Polish National Mathematics 1,569 lesson final Practice closure",
        "commitSha": commit_sha(),
        "officialOutcomeCount": len(evidence_by_code),
        "mappedOutcomeCount": len(mappings),
        "polishLearnerLessonCount": len(lessons),
        "polishMatrixLessonCount": len(polish_rows),
        "polishReadyVerifiedCount": sum(
            row.get("terminalPracticeStatus") == "READY_VERIFIED"
            for row in polish_rows
        ),
        "catalogueLessonCount": int(summary.get("lessonCount", 0)),
        "cataloguePracticeEligibleCount": int(
            summary.get("practiceEligibleLessonCount", 0)
        ),
        "catalogueReadyVerifiedCount": int(summary.get("READY_VERIFIED", 0)),
        "nonStandaloneLessonCount": int(
            summary.get("nonStandaloneLessonCount", 0)
        ),
        "practiceEligibleBlockedCount": int(
            summary.get("practiceEligibleBlockedCount", 0)
        ),
        "blockerCount": len(blockers),
        "blockers": sorted(set(blockers)),
    }


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--strict", action="store_true")
    parser.add_argument("--write-report", action="store_true")
    args = parser.parse_args()

    report = audit()
    if args.write_report:
        REPORT.parent.mkdir(parents=True, exist_ok=True)
        REPORT.write_text(
            json.dumps(report, ensure_ascii=False, indent=2) + "\n",
            encoding="utf-8",
        )

    print(json.dumps(report, ensure_ascii=False, indent=2))
    if args.strict and report["blockerCount"]:
        return 2
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
