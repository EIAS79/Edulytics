#!/usr/bin/env python3
from __future__ import annotations

import argparse
import hashlib
import json
import re
from collections import Counter, defaultdict
from dataclasses import dataclass
from pathlib import Path

from polish_practice_map import load_polish_outcome_mappings
from g10_arabic_semantic_signatures import arabic_translation, load_g10_rules, match_g10_rule
from typing import Any

from supporting_practice_rules import (
    load_rules as load_supporting_rules,
    match_rule as match_supporting_rule,
    validate_rules as validate_supporting_rules,
)

ROOT = Path(__file__).resolve().parents[2]
CONTENT_DIR = ROOT / "src/Edulytics.Core/Curriculum/LessonContent/Packs"
SIGNATURES = ROOT / "src/Edulytics.Core/Mathematics/Curriculum/semantic-content-signatures.v1.json"
REPORT = ROOT / "artifacts/math-intelligence/lesson-semantic-content-audit.json"
EFFECTIVE_SNAPSHOT = ROOT / "artifacts/math-intelligence/effective-lesson-content-snapshot.json"
G10_PREFIX = "PED:UAE-MOE-MATH:L10:"
G10_GENERAL = G10_PREFIX + "GENERAL:"
G10_ADVANCED = G10_PREFIX + "ADVANCED:"
G10_LEGACY_SCOPE = ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G10/grade10-legacy-rehearsal-scope.json"
G10_BLUEPRINT = ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g10-general-t1-ogl-v1.lesson-blueprint.json"
G10_RETIRED_CONTENT = CONTENT_DIR / "uae-g10-advanced-t1-ogl-v1.lesson-content-pack.json"
G10_CORE_PROJECT = ROOT / "src/Edulytics.Core/Edulytics.Core.csproj"
G12_CODE_PREFIX="PED:US-CCSS-MATH:HS:ADV:PRECALC:OPENSTAX-2017:"
G12_LEDGER=ROOT / "artifacts/curriculum-delivery/US-CCSS-MATH/G12/grade12-stage-d-execution-ledger.json"
G12_APPROVAL=ROOT / "artifacts/curriculum-delivery/US-CCSS-MATH/G12/grade12-owner-academic-release-authorization-20261107.md"
G12_TEACHER_BANK=ROOT / "src/Edulytics.Web/Curriculum/G12/grade12-firstparty-teacher-tasks.json"


def independently_certified_g12() -> set[str]:
    # Preserve source semantic flags; a regex signature need not classify
    # polar/conic topics. No inferred 1:1 source equivalence is claimed.
    if not all(p.exists() for p in (G12_LEDGER,G12_APPROVAL,G12_TEACHER_BANK)):
        return set()
    ledger=read_json(G12_LEDGER)
    bank=read_json(G12_TEACHER_BANK).get("Lessons") or []
    rows=ledger.get("lessonResults") or []
    if not all(ledger.get(k)==73 for k in (
        "academicApprovedCount","dVerifiedCount", "practiceVerifiedLessonCount",
        "teacherGradebookVerifiedLessonCount","authenticatedE2EVerifiedLessonCount")):
        return set()
    approved={r.get("lessonCode") for r in rows if
        r.get("dStatus")=="D_VERIFIED" and r.get("academicStatus")=="APPROVED" and
        r.get("unitTests")=="PASS" and r.get("integrationTests")=="PASS" and
        r.get("authenticatedE2E")=="PASS" and
        str(r.get("lessonCode") or "").startswith(G12_CODE_PREFIX)}
    bank_codes={b.get("LessonCode") for b in bank if isinstance(b,dict) and b.get("Tasks")}
    return approved if (len(rows)==73 and len(approved)==73 and len(bank)==72 and
        bank_codes==approved-{G12_CODE_PREFIX+"U01:L01"}) else set()



@dataclass(frozen=True)
class SemanticRule:
    rule_id: str
    title_patterns: tuple[re.Pattern[str], ...]
    negative_title_patterns: tuple[re.Pattern[str], ...]
    worked_patterns: tuple[re.Pattern[str], ...]


STUDENT_FACING_DEFECT_PATTERNS: tuple[tuple[str, re.Pattern[str]], ...] = (
    (
        "TEACHER_AUTHORING_LANGUAGE",
        re.compile(
            r"\b(?:always state what each number, unit, operation or geometric property represents before calculating|"
            r"explain each step and name the mathematical relationship being used|"
            r"compare two possible approaches and choose the clearer one)\b",
            re.IGNORECASE | re.DOTALL,
        ),
    ),
    (
        "GENERIC_TEMPLATE",
        re.compile(
            r"\b(?:read the problem and identify the quantities or properties|"
            r"represent the situation with numbers, a diagram, a number line, an equation or a labelled shape|"
            r"apply the relevant rule while preserving place value, units and relationships|"
            r"calculate carefully and write the result with its meaning|"
            r"check using an inverse operation, estimation, an alternative representation or the stated geometric properties)\b",
            re.IGNORECASE | re.DOTALL,
        ),
    ),
)


def read_json(path: Path) -> Any:
    return json.loads(path.read_text(encoding="utf-8-sig"))


def get_case(row: dict[str, Any], *names: str, default: Any = None) -> Any:
    for name in names:
        if name in row:
            return row[name]
    return default


def clean_list(value: Any) -> list[str]:
    if not isinstance(value, list):
        return []
    return [str(item).strip() for item in value if str(item).strip()]


def normalize_space(value: Any) -> str:
    return re.sub(r"\s+", " ", str(value or "")).strip()


def choose_translation(lesson: dict[str, Any]) -> dict[str, Any]:
    translations = get_case(lesson, "Translations", "translations", default=[])
    if not isinstance(translations, list):
        return {}
    rows = [row for row in translations if isinstance(row, dict)]
    if not rows:
        return {}
    for row in rows:
        culture = str(get_case(row, "CultureCode", "cultureCode", default="") or "").lower()
        if culture.startswith("en"):
            return row
    return rows[0]


def strip_sequence_suffix(title: str) -> str:
    title = re.sub(r"\s*[—-]\s*advanced reasoning\s*$", "", title, flags=re.IGNORECASE)
    title = re.sub(r":\s*(?:build the idea|reason and apply)\s*$", "", title, flags=re.IGNORECASE)
    title = re.sub(r"^consolidating\s+", "", title, flags=re.IGNORECASE)
    return normalize_space(title)


def compile_patterns(values: Any, context: str, errors: list[str]) -> tuple[re.Pattern[str], ...]:
    patterns: list[re.Pattern[str]] = []
    for raw in clean_list(values):
        try:
            patterns.append(re.compile(raw, re.IGNORECASE | re.DOTALL))
        except re.error as ex:
            errors.append(f"Invalid regex in {context}: {raw!r}: {ex}")
    return tuple(patterns)


def load_rules() -> tuple[list[SemanticRule], list[str]]:
    doc = read_json(SIGNATURES)
    errors: list[str] = []
    rules: list[SemanticRule] = []
    seen: set[str] = set()
    for row in doc.get("rules") or []:
        if not isinstance(row, dict):
            continue
        rule_id = str(row.get("id") or "").strip()
        if not rule_id:
            errors.append("A semantic-content signature has no id.")
            continue
        if rule_id in seen:
            errors.append(f"Duplicate semantic-content signature id: {rule_id}")
            continue
        seen.add(rule_id)
        title_patterns = compile_patterns(row.get("titlePatterns"), f"{rule_id}.titlePatterns", errors)
        negative_title_patterns = compile_patterns(
            row.get("negativeTitlePatterns"),
            f"{rule_id}.negativeTitlePatterns",
            errors,
        )
        worked_patterns = compile_patterns(row.get("workedExamplePatterns"), f"{rule_id}.workedExamplePatterns", errors)
        if not title_patterns:
            errors.append(f"Semantic-content signature {rule_id} has no title patterns.")
        if not worked_patterns:
            errors.append(f"Semantic-content signature {rule_id} has no worked-example patterns.")
        rules.append(SemanticRule(rule_id, title_patterns, negative_title_patterns, worked_patterns))
    return rules, errors


def pattern_hits(patterns: tuple[re.Pattern[str], ...], text: str) -> list[str]:
    return [pattern.pattern for pattern in patterns if pattern.search(text)]


def normalize_template(text: str) -> str:
    value = normalize_space(text).lower()
    value = re.sub(r"\bworked example\s*\d*\s*:\s*", "worked example: ", value)
    return value


def template_hash(text: str) -> str:
    normalized = normalize_template(text)
    if not normalized:
        return ""
    return hashlib.sha256(normalized.encode("utf-8")).hexdigest()


def short(text: str, limit: int = 260) -> str:
    text = normalize_space(text)
    return text if len(text) <= limit else text[: limit - 1].rstrip() + "…"


def g10_archival_scope() -> tuple[set[str], set[str], list[str]]:
    """Distinguish retained audit files from embedded learner-facing content."""
    import xml.etree.ElementTree as ET
    try:
        scope = read_json(G10_LEGACY_SCOPE)
        legacy_rows = scope["legacyLessons"]
        legacy_codes = {row["code"] for row in legacy_rows}
        retired = {code for code in legacy_codes if code.startswith(G10_ADVANCED)}
        old_general = {code for code in legacy_codes if code.startswith(G10_GENERAL)}
        archival_rows = read_json(G10_RETIRED_CONTENT)["Lessons"]
        archival = {row["LessonCode"] for row in archival_rows}
        blueprint = read_json(G10_BLUEPRINT)
        rows = blueprint["Lessons"]
        candidate = {row["LessonCode"] for row in rows}
        removed = {element.get("Remove") for element in
                   ET.parse(G10_CORE_PROJECT).iter("EmbeddedResource")}
        if (scope.get("replacementPolicy") != "DELETE_ALL_LEGACY_THEN_INSERT_APPROVED_CANDIDATE"
                or len(legacy_rows) != 100 or len(legacy_codes) != 100
                or len(retired) != 52 or len(old_general) != 48
                or len(archival_rows) != 52 or retired != archival
                or len(rows) != 148 or len(candidate) != 148 or len(blueprint["Units"]) != 18
                or not all(code.startswith(G10_GENERAL) for code in candidate)
                or retired & candidate
                or not {"Curriculum/LessonContent/Packs/uae-g10-advanced-t1-ogl-v1.lesson-content-pack.json",
                        "Curriculum/LessonBlueprints/Packs/uae-g10-advanced-t1-ogl-v1.lesson-blueprint.json"} <= removed):
            return set(), set(), ["G10 archival scope does not match the exact 100-to-148 replacement and project resource exclusions."]
        return retired, candidate, []
    except (OSError, KeyError, ValueError, TypeError, ET.ParseError) as exc:
        return set(), set(), [f"G10 archival scope could not be verified: {exc}"]


def load_effective_snapshot() -> tuple[dict[str, dict[str, Any]], list[str]]:
    if not EFFECTIVE_SNAPSHOT.exists():
        return {}, [
            "Effective learner-content snapshot is missing. "
            "Run EffectiveLessonContentSnapshotTests before semantic audit."
        ]

    doc = read_json(EFFECTIVE_SNAPSHOT)
    if doc.get("authority") != "CanonicalLessonContentMaterializer":
        return {}, ["Effective learner-content snapshot has an unexpected authority."]

    rows = doc.get("lessons") or []
    by_code: dict[str, dict[str, Any]] = {}
    errors: list[str] = []
    for row in rows:
        if not isinstance(row, dict):
            continue
        lesson_code = normalize_space(row.get("lessonCode"))
        if not lesson_code:
            errors.append("Effective learner-content snapshot contains a row without LessonCode.")
            continue
        if lesson_code in by_code:
            errors.append(f"Duplicate LessonCode in effective learner-content snapshot: {lesson_code}")
            continue
        by_code[lesson_code] = row

    # Guard every approved replacement independently. Old approved snapshot:
    # G4 93->132 (+39), G6 59->128 (+69), G12 independently certified 73.
    # G7 General English 62->Arabic 78 (+16), then G8 General English
    # 77->Arabic 76 (-1) replaces that exact scope. New total: 5,306.
    grade12 = "PED:US-CCSS-MATH:HS:ADV:PRECALC:OPENSTAX-2017:"
    grade4 = "PED:UAE-MOE-MATH:L4:COMMON:"
    grade6 = "PED:UAE-MOE-MATH:L6:GENERAL:"
    grade7 = "PED:UAE-MOE-MATH:L7:GENERAL:"
    grade8 = "PED:UAE-MOE-MATH:L8:GENERAL:"
    grade9 = "PED:UAE-MOE-MATH:L9:GENERAL:"
    supplemental = {code for code in by_code if code.startswith(grade12)}
    grade4_replacement = {code for code in by_code if code.startswith(grade4)}
    grade6_replacement = {code for code in by_code if code.startswith(grade6)}
    grade7_replacement = {code for code in by_code if code.startswith(grade7)}
    grade8_replacement = {code for code in by_code if code.startswith(grade8)}
    grade9_first_party = {code for code in by_code if code.startswith(grade9)}
    retired_g10, candidate_g10, g10_errors = g10_archival_scope()
    errors.extend(g10_errors)
    actual_g10 = {code for code in by_code if code.startswith(G10_PREFIX)}
    if actual_g10 != candidate_g10 or retired_g10 & set(by_code):
        errors.append("Effective learner snapshot G10 identities differ from the approved 148 General blueprint or contain retired identities.")
    grade11_prefix = "PED:UAE-MOE-MATH:L11:"
    grade11_unit_counts = (6, 10, 9, 7, 5, 4, 7, 7, 7, 5, 6, 8, 8, 6, 5, 9, 7, 6, 8)
    expected_g11 = {f"{grade11_prefix}UNIFIED:{u:02}:{n:02}"
                    for u, count in enumerate(grade11_unit_counts, 1)
                    for n in range(1, count + 1)}
    actual_g11 = {code for code in by_code if code.startswith(grade11_prefix)}
    if actual_g11 != expected_g11:
        errors.append("Effective snapshot G11 does not match the exact 130-lesson Unified Arabic index or contains retired IDs.")
    for code in actual_g11:
        row = by_code[code]
        if (row.get("packCode") != "UAE-MOE-MATH" or row.get("academicLanguage") != "ar"
                or [t.get("cultureCode") for t in (row.get("translations") or [])] != ["ar"]
                or row.get("outcomeCodes") or row.get("officialReferenceCode")):
            errors.append(f"Unexpected G11 language or formal source mapping: {code}")
    untouched_base = (set(by_code) - supplemental -
                      grade4_replacement - grade6_replacement -
                      grade7_replacement - grade8_replacement -
                      grade9_first_party - actual_g10 - actual_g11)
    # Preserve the 5,009 pre-G9 embedded identities and make the new G9
    # owner-authored 82 an explicit independent scope. Do not treat these as
    # 82 additional old-programme lessons or certify third-party item parity.
    # The Grade9 source/structural, 80-digital/2-teacher and authenticated
    # release gates remain separate and mandatory.
    if (len(by_code) != 5146 or len(by_code) - len(actual_g11) != 5016
            or len(actual_g11) != 130 or len(supplemental) != 73 or
        len(grade4_replacement) != 132 or
        len(grade6_replacement) != 128 or
        len(grade7_replacement) != 78 or
        len(grade8_replacement) != 76 or
        len(grade9_first_party) != 82 or len(untouched_base) != 4299 or len(actual_g10) != 148):
        errors.append(
            "Effective learner snapshot requires 4,299 unaffected lessons, "
            "132 approved UAE G4, 128 Arabic G6, 78 Arabic G7 General, "
            "76 Arabic G8 General, 73 independently certified G12, "
            "82 owner-authored Grade9 General Arabic lessons and 148 G10 General Arabic candidates, "
            "plus 130 UAE G11 Unified Arabic candidates, totaling exactly 5,146 (5,016 pre-G11); "
            f"got {len(untouched_base)} unaffected, "
            f"{len(grade4_replacement)} G4, "
            f"{len(grade6_replacement)} G6, "
            f"{len(grade7_replacement)} G7, "
            f"{len(grade8_replacement)} G8, "
            f"{len(grade9_first_party)} G9, {len(actual_g10)} G10, "
            f"{len(actual_g11)} G11, {len(supplemental)} G12, {len(by_code)} total."
        )

    return by_code, errors


def audit() -> dict[str, Any]:
    rules, blockers = load_rules()
    polish_mappings, polish_mapping_errors = load_polish_outcome_mappings()
    blockers.extend(polish_mapping_errors)
    supporting_rules, supporting_rule_errors = load_supporting_rules()
    blockers.extend(supporting_rule_errors)
    blockers.extend(validate_supporting_rules(supporting_rules))
    effective_by_code, effective_errors = load_effective_snapshot()
    retired_g10, _, archival_errors = g10_archival_scope()
    blockers.extend(archival_errors)
    certified_g12=independently_certified_g12()
    try:
        g10_rules = load_g10_rules()
    except (OSError, KeyError, ValueError, TypeError, re.error) as exc:
        blockers.append(f"G10 Arabic semantic rules are invalid: {exc}")
        g10_rules = {}
    # The exact owner acceptance is separately checked against 128 canonical
    # lessons, contract families, source/blueprint JSON fingerprints, and the
    # 2026-11-15 approval manifest. Do not re-label it "official source parity".
    from lesson_skill_resolution_audit import (
        owner_approved_g6_declared_practice,
        owner_approved_g7_declared_practice,
        owner_approved_g8_declared_practice,
        owner_approved_g11_declared_practice,
    )
    approved_g6 = owner_approved_g6_declared_practice()
    approved_g7 = owner_approved_g7_declared_practice()
    approved_g8 = owner_approved_g8_declared_practice()
    approved_g11 = owner_approved_g11_declared_practice()
    if len(approved_g11) != 130:
        blockers.append("G11 owner-approved exact Unified Arabic source and Practice scope not fully bound")
    if len(approved_g6) != 128:
        blockers.append("G6 owner approved semantic source/skill evidence does not cover 128 verified Arabic lessons")
    if len(approved_g7) != 78:
        blockers.append("G7 owner approved semantic source/skill evidence does not cover 78 verified Arabic lessons")
    if len(approved_g8) != 76:
        blockers.append("G8 owner-approved 76 exact first-party Arabic Practice contracts not fully registered")
    blockers.extend(effective_errors)
    lessons: list[dict[str, Any]] = []
    worked_groups: dict[str, list[int]] = defaultdict(list)
    solution_groups: dict[str, list[int]] = defaultdict(list)

    for path in sorted(CONTENT_DIR.glob("*.lesson-content-pack.json")):
        # Only the exact resource excluded from the compiled catalogue may be
        # omitted. An unexpected missing active lesson is still a blocker.
        if path == G10_RETIRED_CONTENT and len(retired_g10) == 52:
            continue
        doc = read_json(path)
        pack_code = str(get_case(doc, "PackCode", "packCode", default="") or "").strip()
        content_version = str(get_case(doc, "ContentVersion", "contentVersion", default="") or "").strip()
        academic_language = str(
            get_case(doc, "AcademicLanguage", "academicLanguage", default="") or ""
        ).strip()
        pack_lessons = get_case(doc, "Lessons", "lessons", default=[])
        if not isinstance(pack_lessons, list):
            continue

        for lesson in pack_lessons:
            if not isinstance(lesson, dict):
                continue
            lesson_code = str(get_case(lesson, "LessonCode", "lessonCode", default="") or "").strip()
            if not lesson_code:
                continue
            is_g10 = lesson_code.startswith(G10_GENERAL)
            source_translation = arabic_translation(lesson) if is_g10 else choose_translation(lesson)
            effective_row = effective_by_code.get(lesson_code)
            if effective_row is None:
                blockers.append(
                    f"Effective learner-content snapshot is missing LessonCode: {lesson_code}"
                )
                translation = source_translation
                effective_content_version = content_version
                effective_fingerprint = ""
            else:
                effective_translations = effective_row.get("translations") or []
                effective_lesson = {"translations": effective_translations}
                translation = arabic_translation(effective_lesson) if is_g10 else choose_translation(effective_lesson)
                effective_content_version = normalize_space(
                    effective_row.get("contentVersion")
                )
                effective_fingerprint = normalize_space(
                    effective_row.get("fingerprint")
                )

            title = normalize_space(
                get_case(translation, "Title", "title", default="")
                or get_case(lesson, "Title", "title", default="")
            )
            base_title = strip_sequence_suffix(title)
            worked = normalize_space(get_case(translation, "WorkedExamples", "workedExamples", default=""))
            solutions = normalize_space(get_case(
                translation,
                "StepByStepSolutions",
                "stepByStepSolutions",
                default="",
            ))
            explanation = normalize_space(get_case(translation, "Explanation", "explanation", default=""))
            key_concepts = normalize_space(get_case(
                translation,
                "KeyConceptsAndRules",
                "keyConceptsAndRules",
                default="",
            ))
            outcomes = clean_list(
                effective_row.get("outcomeCodes")
                if effective_row is not None
                else get_case(lesson, "OutcomeCodes", "outcomeCodes", default=[])
            )
            official_reference = normalize_space(
                effective_row.get("officialReferenceCode")
                if effective_row is not None
                else get_case(
                    lesson,
                    "OfficialReferenceCode",
                    "officialReferenceCode",
                    default="",
                )
            )
            source_type = (
                "OfficialMapped"
                if outcomes or official_reference
                else "PedagogicalUnmapped"
            )
            supporting_rule = (
                match_supporting_rule(lesson_code, title, supporting_rules)
                if not outcomes or effective_content_version == "supporting-practice-remediation-v1"
                else None
            )
            translations = (
                effective_row.get("translations")
                if effective_row is not None
                else get_case(lesson, "Translations", "translations", default=[])
            )
            has_english_translation = any(
                isinstance(row, dict) and
                str(get_case(row, "CultureCode", "cultureCode", default="") or "").lower().startswith("en")
                for row in (translations if isinstance(translations, list) else [])
            )

            # Effective learner content comes from the C# materializer snapshot.
            # Python only evaluates the materialized body; it does not reimplement
            # or mutate any reviewed correction rule.
            matched_rules: list[dict[str, Any]] = []
            for rule in rules:
                title_hits = pattern_hits(rule.title_patterns, base_title)
                if not title_hits:
                    continue
                negative_title_hits = pattern_hits(rule.negative_title_patterns, base_title)
                if negative_title_hits:
                    continue
                worked_hits = pattern_hits(rule.worked_patterns, worked)
                explanation_hits = pattern_hits(rule.worked_patterns, explanation)
                key_hits = pattern_hits(rule.worked_patterns, key_concepts)
                matched_rules.append({
                    "ruleId": rule.rule_id,
                    "titlePatterns": title_hits,
                    "workedExamplePatterns": worked_hits,
                    "explanationEvidencePatterns": explanation_hits,
                    "keyConceptEvidencePatterns": key_hits,
                })

            if is_g10:
                rule = g10_rules.get(lesson_code)
                if rule is None or not source_translation or not translation or academic_language != "ar":
                    blockers.append(f"G10 exact Arabic materialized semantic scope missing: {lesson_code}")
                else:
                    passed, missing = match_g10_rule(rule, title, worked)
                    if not passed:
                        blockers.append(f"G10 Arabic semantic target missing: {lesson_code}; titleMatch={title == rule[0]}; missing={missing}")
                    matched_rules.append({
                        "ruleId": "g10-arabic-exact-target-" + lesson_code,
                        "titlePatterns": [rule[0]] if title == rule[0] else [],
                        "workedExamplePatterns": [p.pattern for p in rule[1]] if passed else [],
                        "missingWorkedPatterns": missing,
                        "explanationEvidencePatterns": [],
                        "keyConceptEvidencePatterns": [],
                    })

            reviewed_official_disposition = bool(
                source_type == "OfficialMapped"
                and effective_row is not None
                and normalize_space(effective_row.get("documentStatus")) == "Published"
                and normalize_space(effective_row.get("reviewedBy"))
                and normalize_space(effective_row.get("reviewEvidence"))
                and normalize_space(effective_row.get("reviewMethod"))
            )

            if not matched_rules:
                if reviewed_official_disposition:
                    status = "PASS_REVIEWED_OFFICIAL"
                    findings = [
                        "No hand-authored semantic signature applies, but the lesson is an officially mapped "
                        "Published canonical learner body with explicit review provenance from the C# materializer."
                    ]
                else:
                    status = "UNCLASSIFIED"
                    findings = ["No semantic target signature or reviewed official disposition classifies this lesson."]
            else:
                with_worked = [row for row in matched_rules if row["workedExamplePatterns"]]
                missing_worked = [
                    row for row in matched_rules
                    if not row["workedExamplePatterns"]
                ]
                missing_with_body_evidence = [
                    row for row in missing_worked
                    if row["explanationEvidencePatterns"]
                    or row["keyConceptEvidencePatterns"]
                ]

                if len(with_worked) == len(matched_rules):
                    status = "PASS_TARGETED"
                    findings = ["Worked examples contain target evidence for every matched semantic signature."]
                elif (
                    source_type == "OfficialMapped"
                    and missing_worked
                    and len(missing_with_body_evidence) == len(missing_worked)
                ):
                    status = "PASS_WITH_WARNINGS"
                    findings = [
                        "Official source-faithful lesson has target evidence in explanation/key concepts for every signature not repeated literally in the activity-style worked examples."
                    ]
                elif with_worked:
                    status = "REVIEW_REQUIRED"
                    missing = [row["ruleId"] for row in missing_worked]
                    findings = [
                        "Worked examples cover only part of the lesson target; missing evidence for: "
                        + ", ".join(missing)
                    ]
                else:
                    status = "CONTENT_WEAK"
                    findings = [
                        "Lesson title matches a known mathematical target, but worked examples, explanation and key concepts contain no sufficient target-specific evidence."
                    ]

            original_signature_status=status
            advanced_reviewed=bool(
                lesson_code in certified_g12 and effective_row is not None and
                has_english_translation and worked and explanation and
                key_concepts and solutions and
                normalize_space(effective_row.get("documentStatus"))=="Published" and
                normalize_space(effective_row.get("reviewedBy")) and
                normalize_space(effective_row.get("reviewEvidence")) and
                normalize_space(effective_row.get("reviewMethod"))
            )
            if advanced_reviewed and status in {"UNCLASSIFIED","CONTENT_WEAK","REVIEW_REQUIRED"}:
                status="PASS_OWNER_REVIEWED_ADVANCED_WITH_SIGNATURE_WARNING"
                findings.append("Generic semantic signature diagnosed " + original_signature_status +
                    "; owner-approved exact G12 course has separate 73-lesson "
                    "reviewed learner/Practice/teacher runtime. This is not "
                    "third-party source-item mathematical parity proof.")

            g6_owner_reviewed = bool(
                lesson_code in approved_g6
                and academic_language == "ar"
                and effective_row is not None
                and not has_english_translation
                and worked and explanation and key_concepts and solutions
                and normalize_space(effective_row.get("documentStatus")) == "Published"
                and normalize_space(effective_row.get("reviewedBy"))
                and normalize_space(effective_row.get("reviewEvidence"))
                and normalize_space(effective_row.get("reviewMethod"))
            )
            if g6_owner_reviewed and status in {"UNCLASSIFIED","CONTENT_WEAK","REVIEW_REQUIRED"}:
                status = "PASS_OWNER_APPROVED_G6_ARABIC_WITH_SIGNATURE_WARNING"
                findings.append(
                    "Owner-approved first-party Arabic teaching body and exact "
                    "Practice contract are independently fingerprinted. Generic "
                    "semantic signature did not classify this Arabic text; "
                    "this is NOT proof of verbatim official book-item parity."
                )

            # Arabic G7 has its own 78-contract first-party evidence, actual
            # Published materializer metadata, worked examples and solutions.
            # An English-only generic signature is not a licence to downgrade
            # all Arabic lessons to UNCLASSIFIED. Preserve the warning that
            # publisher exercise-by-exercise parity remains unverified.
            g7_owner_reviewed = bool(
                lesson_code in approved_g7
                and academic_language == "ar"
                and effective_row is not None
                and not has_english_translation
                and worked and explanation and key_concepts and solutions
                and normalize_space(effective_row.get("documentStatus")) == "Published"
                and normalize_space(effective_row.get("reviewedBy"))
                and normalize_space(effective_row.get("reviewEvidence"))
                and normalize_space(effective_row.get("reviewMethod"))
            )
            if g7_owner_reviewed and status in {"UNCLASSIFIED","CONTENT_WEAK","REVIEW_REQUIRED"}:
                status = "PASS_OWNER_APPROVED_G7_ARABIC_WITH_SIGNATURE_WARNING"
                findings.append(
                    "Owner-approved first-party Arabic Grade7 teaching body, "
                    "complete reviewed learner content and exact 78 Practice "
                    "contracts verified; the generic English signature does not "
                    "classify the Arabic text. This is NOT independent textbook "
                    "edition or third-party publisher item-parity certification."
                )

            # Apply the same source-scoped first-party disposition as G7 to
            # the exact G11 Unified Arabic catalogue. Preserve the underlying
            # semantic-signature finding and all independent content defects.
            g11_owner_reviewed = bool(
                lesson_code in approved_g11
                and academic_language == "ar"
                and effective_row is not None
                and not has_english_translation
                and worked and explanation and key_concepts and solutions
                and normalize_space(effective_row.get("documentStatus")) == "Published"
                and normalize_space(effective_row.get("reviewedBy"))
                and normalize_space(effective_row.get("reviewEvidence"))
                and normalize_space(effective_row.get("reviewMethod"))
            )
            if g11_owner_reviewed and status == "UNCLASSIFIED":
                status = "PASS_OWNER_APPROVED_G11_ARABIC_WITH_SIGNATURE_WARNING"
                findings.append(
                    "Exact owner-approved first-party Arabic Grade11 scope and "
                    "130 registered multi-skill Practice mappings checked; "
                    "generic semantic signature does not classify Arabic text. "
                    "Not independent textbook element-parity, runtime or release certification."
                )

            reviewed_correction_target = bool(
                supporting_rule is not None
                or (
                    pack_code == "PL-NATIONAL-MATH"
                    and outcomes
                    and all(code in polish_mappings for code in outcomes)
                )
                or (
                    source_type == "OfficialMapped"
                    and lesson_code.startswith("PED:UAE:G9:ADV:T1:L6-")
                )
            )
            if reviewed_correction_target:
                if effective_row is None:
                    findings.append(
                        "Reviewed correction target is missing from the C# materializer snapshot."
                    )
                else:
                    findings.append(
                        "Effective learner body is supplied by CanonicalLessonContentMaterializer "
                        f"({effective_content_version}, {effective_fingerprint[:12]}…)."
                    )
                    if supporting_rule is not None and has_english_translation:
                        status = "PASS_TARGETED"
                        findings.append(
                            "Reviewed Supporting Practice rule and effective learner body resolve the same target."
                        )
                    elif (
                        pack_code == "PL-NATIONAL-MATH"
                        and outcomes
                        and all(code in polish_mappings for code in outcomes)
                        and effective_content_version == "polish-outcome-practice-remediation-v1"
                    ):
                        status = "PASS_TARGETED"
                        findings.append(
                            "Polish learner body is the exact C# materialized OutcomeCode remediation."
                        )
                    elif (
                        source_type == "OfficialMapped"
                        and lesson_code.startswith("PED:UAE:G9:ADV:T1:L6-")
                        and effective_content_version == "official-practice-alignment-v1"
                    ):
                        status = "PASS_TARGETED"
                        findings.append(
                            "UAE L6 learner body is the reviewed C# materialized official-Practice alignment."
                        )

            effective_body = normalize_space(
                " ".join(
                    [
                        explanation,
                        key_concepts,
                        worked,
                        solutions,
                    ]
                )
            )
            student_facing_defects = [
                defect_code
                for defect_code, pattern in STUDENT_FACING_DEFECT_PATTERNS
                if pattern.search(effective_body)
            ]
            if student_facing_defects:
                findings.append(
                    "Student-facing content contains blocked authoring/generic-template language: "
                    + ", ".join(student_facing_defects)
                )

            index = len(lessons)
            worked_hash = template_hash(worked)
            solution_hash = template_hash(solutions)
            if worked_hash:
                worked_groups[worked_hash].append(index)
            if solution_hash:
                solution_groups[solution_hash].append(index)

            lessons.append({
                "lessonCode": lesson_code,
                "packCode": pack_code,
                "contentVersion": effective_content_version,
                "sourceContentVersion": content_version,
                "effectiveContentFingerprint": effective_fingerprint,
                "sourceType": source_type,
                "title": title,
                "baseTitle": base_title,
                "status": status,
                "originalSemanticSignatureStatus": original_signature_status,
                "ownerReviewedAdvanced": advanced_reviewed,
                "findings": findings,
                "studentFacingDefects": student_facing_defects,
                "matchedRules": matched_rules,
                "supportingPracticeRuleId": None if supporting_rule is None else supporting_rule.rule_id,
                "contentRemediated": bool(
                    effective_row is not None
                    and effective_content_version != content_version
                ),
                "reviewedCorrectionTarget": reviewed_correction_target,
                "reviewedOfficialDisposition": reviewed_official_disposition,
                "effectiveContentAuthority": "CanonicalLessonContentMaterializer",
                "academicLanguage": academic_language,
                "workedExamplePreview": short(worked),
                "workedTemplateHash": worked_hash,
                "solutionTemplateHash": solution_hash,
            })

    duplicate_worked_clusters: list[dict[str, Any]] = []
    for digest, indices in worked_groups.items():
        target_titles = sorted({lessons[i]["baseTitle"] for i in indices})
        if len(target_titles) < 3:
            continue
        cluster = {
            "hash": digest,
            "lessonCount": len(indices),
            "distinctTargetCount": len(target_titles),
            "targetSamples": target_titles[:20],
            "lessonCodeSamples": [lessons[i]["lessonCode"] for i in indices[:20]],
            "workedExamplePreview": lessons[indices[0]]["workedExamplePreview"],
        }
        duplicate_worked_clusters.append(cluster)
        for i in indices:
            lessons[i]["findings"].append(
                f"Worked-example template is reused across {len(target_titles)} distinct lesson targets."
            )
            if lessons[i]["status"] == "PASS_TARGETED":
                lessons[i]["status"] = "PASS_WITH_WARNINGS"

    duplicate_solution_clusters: list[dict[str, Any]] = []
    for digest, indices in solution_groups.items():
        target_titles = sorted({lessons[i]["baseTitle"] for i in indices})
        if len(target_titles) < 5:
            continue
        duplicate_solution_clusters.append({
            "hash": digest,
            "lessonCount": len(indices),
            "distinctTargetCount": len(target_titles),
            "targetSamples": target_titles[:20],
            "lessonCodeSamples": [lessons[i]["lessonCode"] for i in indices[:20]],
        })
        for i in indices:
            lessons[i]["findings"].append(
                f"Step-by-step solution template is reused across {len(target_titles)} distinct lesson targets."
            )
            if lessons[i]["status"] == "PASS_TARGETED":
                lessons[i]["status"] = "PASS_WITH_WARNINGS"

    summary = Counter()
    by_pack: dict[str, Counter] = defaultdict(Counter)
    by_source: dict[str, Counter] = defaultdict(Counter)
    weak_targets: Counter[str] = Counter()
    for lesson in lessons:
        summary["lessonCount"] += 1
        summary[lesson["status"]] += 1
        by_pack[lesson["packCode"]][lesson["status"]] += 1
        by_pack[lesson["packCode"]]["lessonCount"] += 1
        by_source[lesson["sourceType"]][lesson["status"]] += 1
        by_source[lesson["sourceType"]]["lessonCount"] += 1
        if lesson["sourceType"] == "PedagogicalUnmapped" and lesson["status"] in {
            "CONTENT_WEAK",
            "REVIEW_REQUIRED",
        }:
            weak_targets[lesson["baseTitle"]] += 1

    summary["archivedRetiredG10LessonCount"] = len(retired_g10)
    summary["activeG10LessonCount"] = sum(row["lessonCode"].startswith(G10_GENERAL) for row in lessons)
    if len(lessons) != len(effective_by_code) or {row["lessonCode"] for row in lessons} != set(effective_by_code):
        blockers.append("Semantic audit active identity set differs from effective learner snapshot.")
    summary["ownerReviewedAdvancedLessonCount"] = sum(
        bool(row["ownerReviewedAdvanced"]) for row in lessons)
    if certified_g12 and summary["ownerReviewedAdvancedLessonCount"]!=73:
        blockers.append("Owner-approved G12 source-review disposition does not cover 73 effective student lessons")
    summary["blockerCount"] = len(blockers)
    summary["signatureRuleCount"] = len(rules)
    summary["blockerCount"] = len(blockers)
    summary["duplicateWorkedExampleClusterCount"] = len(duplicate_worked_clusters)
    summary["duplicateSolutionTemplateClusterCount"] = len(duplicate_solution_clusters)
    summary["pedagogicalWeakOrReviewCount"] = sum(
        1
        for lesson in lessons
        if lesson["sourceType"] == "PedagogicalUnmapped"
        and lesson["status"] in {"CONTENT_WEAK", "REVIEW_REQUIRED"}
    )
    summary["studentFacingBlockerCount"] = sum(
        1 for lesson in lessons if lesson["studentFacingDefects"]
    )
    summary["teacherAuthoringLanguageCount"] = sum(
        1
        for lesson in lessons
        if "TEACHER_AUTHORING_LANGUAGE" in lesson["studentFacingDefects"]
    )
    summary["genericTemplateCount"] = sum(
        1
        for lesson in lessons
        if "GENERIC_TEMPLATE" in lesson["studentFacingDefects"]
    )
    summary["unclassifiedCount"] = sum(
        1 for lesson in lessons if lesson["status"] == "UNCLASSIFIED"
    )
    summary["reviewedOfficialDispositionCount"] = sum(
        1
        for lesson in lessons
        if lesson["status"] == "PASS_REVIEWED_OFFICIAL"
    )

    duplicate_worked_clusters.sort(
        key=lambda row: (-int(row["distinctTargetCount"]), -int(row["lessonCount"]), str(row["hash"]))
    )
    duplicate_solution_clusters.sort(
        key=lambda row: (-int(row["distinctTargetCount"]), -int(row["lessonCount"]), str(row["hash"]))
    )

    return {
        "schemaVersion": 1,
        "audit": "Edulytics deterministic lesson semantic-content audit",
        "scope": (
            "Audit evidence plus the reviewed Supporting Practice target-rule authority. English Supporting rules use the "
            "same target-specific content recipe applied by runtime seeding. Localized non-English content is retained and "
            "genuine CONTENT_WEAK or REVIEW_REQUIRED findings remain fail-closed."
        ),
        "summary": dict(summary),
        "blockers": blockers,
        "bySourceType": {key: dict(value) for key, value in sorted(by_source.items())},
        "byPack": {key: dict(value) for key, value in sorted(by_pack.items())},
        "topPedagogicalWeakTargets": [
            {"target": target, "count": count}
            for target, count in weak_targets.most_common(100)
        ],
        "studentFacingBlockers": [
            {
                "lessonCode": lesson["lessonCode"],
                "packCode": lesson["packCode"],
                "title": lesson["title"],
                "defects": lesson["studentFacingDefects"],
                "findings": lesson["findings"],
            }
            for lesson in lessons
            if lesson["studentFacingDefects"]
        ][:500],
        "duplicateWorkedExampleClusters": duplicate_worked_clusters[:100],
        "duplicateSolutionTemplateClusters": duplicate_solution_clusters[:100],
        "lessons": lessons,
    }


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--write-report", action="store_true")
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()

    report = audit()
    if args.write_report:
        REPORT.parent.mkdir(parents=True, exist_ok=True)
        REPORT.write_text(
            json.dumps(report, ensure_ascii=False, indent=2) + "\n",
            encoding="utf-8",
        )

    print(json.dumps(report["summary"], ensure_ascii=False, indent=2))
    if report["summary"].get("studentFacingBlockerCount", 0):
        print(
            json.dumps(
                {
                    "studentFacingBlockers":
                        report["studentFacingBlockers"][:50]
                },
                ensure_ascii=False,
                indent=2,
            )
        )
    if args.strict and report["summary"]["blockerCount"]:
        print(json.dumps({"semanticAuditBlockers": report["blockers"][:40]},
                         ensure_ascii=False, indent=2))
    if args.strict and (
        report["summary"]["blockerCount"]
        or report["summary"]["studentFacingBlockerCount"]
        or report["summary"]["pedagogicalWeakOrReviewCount"]
        or report["summary"]["unclassifiedCount"]
    ):
        return 2
    return 0


if __name__ == "__main__":
    raise SystemExit(main())