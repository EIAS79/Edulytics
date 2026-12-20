#!/usr/bin/env python3
from __future__ import annotations

import argparse
import json
from collections import Counter, defaultdict
from pathlib import Path
from typing import Any

from lesson_semantic_content_audit import audit as semantic_audit, independently_certified_g12, g10_archival_scope
from lesson_skill_resolution_audit import (
    audit as skill_resolution_audit,
    separately_certified_g4_practice,
    owner_approved_g6_declared_practice,
    owner_approved_g7_declared_practice,
    owner_approved_g8_declared_practice,
    owner_approved_g9_declared_practice,
    G4_CONTRACTS,
)
from supporting_practice_rules import load_rule_mappings as load_supporting_rule_mappings
from official_practice_rules import (
    load_reviewed_official_rule_mappings,
)

ROOT = Path(__file__).resolve().parents[2]
SKILL_REGISTRY = ROOT / "src/Edulytics.Core/Mathematics/Skills/skill-registry.v1.json"
CAPABILITY_REGISTRY = ROOT / "src/Edulytics.Core/Mathematics/Skills/capability-registry.v1.json"
QUESTION_FAMILY_REGISTRY = ROOT / "src/Edulytics.Core/Mathematics/Generation/question-family-registry.v1.json"
LESSON_MAPPINGS = ROOT / "src/Edulytics.Core/Mathematics/Curriculum/lesson-skill-mappings.v1.json"
REPORT = ROOT / "artifacts/math-intelligence/lesson-generation-readiness-audit.json"

READY = {"READY_VERIFIED", "READY_CONTEXTUAL"}


def read_json(path: Path) -> Any:
    return json.loads(path.read_text(encoding="utf-8-sig"))


def clean_list(value: Any) -> list[str]:
    if not isinstance(value, list):
        return []
    return [str(item).strip() for item in value if str(item).strip()]


def load_index(path: Path, collection: str, key: str = "id") -> dict[str, dict[str, Any]]:
    doc = read_json(path)
    result: dict[str, dict[str, Any]] = {}
    for row in doc.get(collection) or []:
        if not isinstance(row, dict):
            continue
        value = str(row.get(key) or "").strip()
        if value:
            result[value] = row
    return result


def load_approved_mappings() -> tuple[dict[str, dict[str, Any]], list[str]]:
    doc = read_json(LESSON_MAPPINGS)
    result: dict[str, dict[str, Any]] = {}
    for row in doc.get("mappings") or []:
        if not isinstance(row, dict):
            continue
        code = str(row.get("lessonCode") or "").strip()
        if code:
            result[code] = row

    retired_g10, _, archival_errors = g10_archival_scope()
    content_dir = ROOT / "src/Edulytics.Core/Curriculum/LessonContent/Packs"
    official, errors = load_reviewed_official_rule_mappings(content_dir)
    errors.extend(archival_errors)
    # Archived Advanced content remains on disk for provenance, not runtime.
    # Exclude only the exact independently validated 52 retired identities.
    official = {code: row for code, row in official.items() if code not in retired_g10}
    result = {code: row for code, row in result.items() if code not in retired_g10}
    for code, row in official.items():
        result.setdefault(code, row)

    supporting, unmatched, supporting_errors = load_supporting_rule_mappings(content_dir)
    errors.extend(supporting_errors)
    for code, row in supporting.items():
        if code not in retired_g10:
            result.setdefault(code, row)

    explicit_codes = {
        str(row.get("lessonCode") or "").strip()
        for row in doc.get("mappings") or []
        if isinstance(row, dict)
    }
    covered_by_non_supporting_mapping = explicit_codes | set(official)
    # Grade12 has an independently exercised C# exact-contract registry,
    # not generic Supporting targeting. Require owner approval and all 73
    # real persisted Practice and teacher-review routes before exemption.
    specialist_g12=independently_certified_g12()
    specialist_g4=separately_certified_g4_practice()
    specialist_g6=owner_approved_g6_declared_practice()
    if len(specialist_g6) != 128:
        errors.append("G6 owner-approved 128 Arabic exact skill/Practice contracts are missing or unverified")
    else:
        # Create only the exact first-party C# contract's skill/family mapping.
        # Never fabricate official OutcomeCodes or an unrelated Supporting rule.
        import re
        text = G4_CONTRACTS.read_text(encoding="utf-8-sig")
        declaration = re.compile(
            r'byLesson\["(PED:UAE-MOE-MATH:L6:GENERAL:[^"]+)"\]\s*'
            r'=\s*new LessonPracticeContract\(\s*"([^"]+)",\s*'
            r'"([^"]+)",\s*"([^"]+)",\s*\[([^\]]+)\]', re.S)
        contract_rows = declaration.findall(text)
        if len(contract_rows) != 128:
            errors.append("G6 source-scoped exact Practice contract count drift")
        for code, declared, skill, mechanic, raw in contract_rows:
            families = re.findall(r'"([^"]+)"', raw)
            if (code != declared or specialist_g6.get(code) != skill
                    or not families or code in result):
                errors.append("G6 invalid or colliding owner mapping: " + code)
                continue
            result[code] = {
                "lessonCode": code,
                "sourceType": "OwnerApprovedFirstPartyCSharpExactPracticeContract",
                "primarySkills": [skill],
                "allowedQuestionFamilies": families,
                "officialOutcomeCodes": [],
                "technicalReadiness": "PENDING_CURRENT_SHA_STAGE_D_RUNTIME",
            }
    specialist_g7 = owner_approved_g7_declared_practice()
    if len(specialist_g7) != 78:
        errors.append("G7 owner-approved 78 Arabic exact skill/Practice contracts are missing or unverified")
    else:
        # G7 is an independently owner-approved first-party 78-lesson
        # scope, not a claim of publisher edition parity. Verify every
        # exact Practice contract and never invent official outcome links.
        import re
        text = G4_CONTRACTS.read_text(encoding="utf-8-sig")
        declaration = re.compile(
            r'byLesson\["(PED:UAE-MOE-MATH:L7:GENERAL:[^"]+)"\]\s*'
            r'=\s*new LessonPracticeContract\(\s*"([^"]+)",\s*'
            r'"([^"]+)",\s*"([^"]+)",\s*\[([^\]]+)\]', re.S)
        contract_rows = declaration.findall(text)
        if len(contract_rows) != 78:
            errors.append("G7 source-scoped exact Practice contract count drift")
        for code, declared, skill, mechanic, raw in contract_rows:
            family_ids = re.findall(r'"([^"]+)"', raw)
            if (code != declared or specialist_g7.get(code) != skill
                    or not mechanic or not family_ids or code in result):
                errors.append("G7 invalid or colliding owner mapping: " + code)
                continue
            result[code] = {
                "lessonCode": code,
                "sourceType": "OwnerApprovedFirstPartyCSharpExactPracticeContract",
                "primarySkills": [skill],
                "allowedQuestionFamilies": family_ids,
                "officialOutcomeCodes": [],
                "technicalReadiness": "PENDING_CURRENT_SHA_STAGE_D_RUNTIME",
            }
    specialist_g8 = owner_approved_g8_declared_practice()
    if len(specialist_g8) != 76:
        errors.append(
            "G8 76 owner-scoped original Arabic first-party exact Practice "
            "contracts missing, unroutable or inconsistent with owner approval")
    else:
        # Only this exact 76-lesson General scope may override generic
        # supporting mappings. The separately checked original learner pack,
        # owner academic authorization, local-source rights limitations and
        # all 76 registered C# exact families are mandatory prerequisites.
        # This never creates official outcomes or licenses publisher figures.
        import re
        text = G4_CONTRACTS.read_text(encoding="utf-8-sig")
        declaration = re.compile(
            r'byLesson\["(PED:UAE-MOE-MATH:L8:GENERAL:[^"]+)"\]\s*'
            r'=\s*new LessonPracticeContract\(\s*"([^"]+)",\s*'
            r'"([^"]+)",\s*"([^"]+)",\s*\[([^\]]+)\]', re.S)
        contract_rows = declaration.findall(text)
        if len(contract_rows) != 76:
            errors.append("G8 original 76-lesson exact Practice contract count drift")
        found_g8: set[str] = set()
        for code, declared, skill, mechanic, raw in contract_rows:
            family_ids = re.findall(r'"([^"]+)"', raw)
            if (code != declared or specialist_g8.get(code) != skill
                    or not mechanic or not family_ids or code in found_g8):
                errors.append("G8 invalid owner-mapped Practice contract: " + code)
                continue
            found_g8.add(code)
            # The Grade8 C# runtime contract is the authoritative exercise
            # route; generic title/Supporting maps may be old and weaker.
            result[code] = {
                "lessonCode": code,
                "sourceType": "OwnerApprovedFirstPartyCSharpExactPracticeContract",
                "primarySkills": [skill],
                "allowedQuestionFamilies": family_ids,
                "officialOutcomeCodes": [],
                "technicalReadiness": "PENDING_CURRENT_SHA_STAGE_D_RUNTIME",
            }
        if found_g8 != set(specialist_g8):
            errors.append("G8 owner mapping is not the exact canonical 76-set")

    specialist_g9, g9_teacher_only = owner_approved_g9_declared_practice()
    if len(specialist_g9) != 80 or len(g9_teacher_only) != 2:
        errors.append("G9 exact 80 digital and 2 teacher-only first-party lesson routes missing or not registered")
    else:
        # G9's source-era mapping JSON may contain a wider A-C candidate set.
        # The *actual* gated C# 80 digital routes are authoritative; preserve
        # teacher-only entries with no invented automatic digital families.
        # Stage D + four-role HTTPS/RTL and scoped PostgreSQL release checks
        # remain independently mandatory on the final exact SHA.
        import re
        contracts = G4_CONTRACTS.read_text(encoding="utf-8-sig")
        declaration = re.compile(
            r'byLesson\["(PED:UAE-MOE-MATH:L9:GENERAL:[^"]+)"\]\s*'
            r'=\s*new LessonPracticeContract\(\s*"([^"]+)",\s*'
            r'"([^"]+)",\s*"([^"]+)",\s*\[([^\]]+)\]', re.S)
        rows = declaration.findall(contracts)
        if len(rows) != 80:
            errors.append("G9 exact 80 runtime C# digital contracts have drifted")
        found_g9: set[str] = set()
        for code, declared, skill, mechanic, raw in rows:
            family_ids = re.findall(r'"([^"]+)"', raw)
            if (code != declared or code in found_g9 or
                    specialist_g9.get(code) != skill or
                    not mechanic or not family_ids):
                errors.append("G9 invalid or conflicting first-party digital route: " + code)
                continue
            found_g9.add(code)
            result[code] = {
                "lessonCode": code,
                "sourceType": "OwnerApprovedFirstPartyCSharpExactPracticeContract",
                "primarySkills": [skill],
                "allowedQuestionFamilies": family_ids,
                "officialOutcomeCodes": [],
                "technicalReadiness": "PENDING_CURRENT_SHA_G9_AUTHENTICATED_E2E_AND_EXPLICIT_DIGITAL_TOKEN",
            }
        if found_g9 != set(specialist_g9):
            errors.append("G9 80 digital C# mappings are not the exact owner-approved 80-set")
    errors.extend(
        f"Supporting Practice target rule missing for {row['lessonCode']}: {row['title']}"
        for row in unmatched
        if row["lessonCode"] not in retired_g10
        and row["lessonCode"] not in covered_by_non_supporting_mapping
        and row["lessonCode"] not in specialist_g12
        and row["lessonCode"] not in specialist_g4
        and row["lessonCode"] not in specialist_g6
        and row["lessonCode"] not in specialist_g7
        and row["lessonCode"] not in specialist_g8
    )
    return result, errors


def has_shadow_verified_v2_family(
    skill_id: str,
    skill: dict[str, Any],
    capabilities: dict[str, dict[str, Any]],
    families: dict[str, dict[str, Any]],
) -> tuple[bool, list[str]]:
    if str(skill.get("v2Status") or "") != "ShadowVerified":
        return False, []

    declared_families = clean_list(skill.get("v2QuestionFamilies"))
    if not declared_families:
        return False, [f"Skill {skill_id} is ShadowVerified but declares no V2 question family."]

    diagnostics: list[str] = []
    for family_id in declared_families:
        family = families.get(family_id)
        if family is None:
            diagnostics.append(f"V2 family {family_id} is missing from the registry.")
            continue
        if str(family.get("skillId") or "").strip() != skill_id:
            diagnostics.append(f"V2 family {family_id} is bound to a different SkillId.")
            continue
        if str(family.get("status") or "") != "ShadowVerified":
            diagnostics.append(f"V2 family {family_id} is not ShadowVerified.")
            continue
        if not str(family.get("verificationPolicy") or "").strip():
            diagnostics.append(f"V2 family {family_id} has no verification policy.")
            continue

        required = clean_list(family.get("requiredCapabilities"))
        missing = [capability_id for capability_id in required if capability_id not in capabilities]
        if missing:
            diagnostics.append(
                f"V2 family {family_id} references missing capabilities: {', '.join(sorted(missing))}."
            )
            continue

        return True, [
            f"Skill {skill_id} has ShadowVerified V2 family {family_id} with registered solver/verifier capabilities."
        ]

    return False, diagnostics


def declared_g11_secondary(mapping: dict[str, Any] | None) -> list[str]:
    """Mirror LessonPracticeContractProjection's Unified-only skill scope."""
    if (mapping and str(mapping.get("lessonCode") or "").startswith("PED:UAE-MOE-MATH:L11:UNIFIED:")
            and mapping.get("sourceType") == "UAEGrade11UnifiedLocalArabicFirstParty"
            and mapping.get("practiceReadiness") == "READY_VERIFIED"
            and isinstance(mapping.get("secondarySkills"), list)):
        return clean_list(mapping["secondarySkills"])
    return []


def capability_for_mapping(
    mapping: dict[str, Any] | None,
    skills: dict[str, dict[str, Any]],
    capabilities: dict[str, dict[str, Any]],
    families: dict[str, dict[str, Any]],
) -> tuple[bool, bool, bool, bool, list[str]]:
    if not mapping:
        return False, False, False, False, ["No approved lesson-skill mapping exists."]

    primary_skills = clean_list(mapping.get("primarySkills"))
    if not primary_skills:
        return False, False, False, False, ["Approved mapping has no primary skills."]

    declared_skills = primary_skills + declared_g11_secondary(mapping)
    missing = [skill_id for skill_id in declared_skills if skill_id not in skills]
    if missing:
        return False, False, False, False, [
            "Mapped SkillIds are absent from the registry: " + ", ".join(sorted(missing))
        ]

    mapped_families = clean_list(mapping.get("allowedQuestionFamilies"))
    if mapped_families:
        family_errors: list[str] = []
        for family_id in mapped_families:
            family = families.get(family_id)
            if family is None:
                family_errors.append(f"Mapped family {family_id} is missing from the registry.")
                continue
            family_skill = str(family.get("skillId") or "").strip()
            if family_skill not in declared_skills:
                family_errors.append(
                    f"Mapped family {family_id} belongs to {family_skill!r}, not a declared Practice SkillId."
                )
            if family.get("lessonPracticeRouting") is not True:
                family_errors.append(
                    f"Mapped family {family_id} is not enabled for lesson Practice routing."
                )
            if not str(family.get("verificationPolicy") or "").strip():
                family_errors.append(
                    f"Mapped family {family_id} has no verification policy."
                )
        if not family_errors:
            return True, True, True, False, [
                "Approved mapping declares exact lesson Practice families with valid routing and verification policies."
            ]

        if str(mapping.get("lessonCode") or "").startswith("PED:UAE-MOE-MATH:L11:"):
            return False, False, False, False, family_errors

    question_family_flags: list[bool] = []
    verified_flags: list[bool] = []
    contextual_flags: list[bool] = []
    v2_flags: list[bool] = []
    reasons: list[str] = []

    for skill_id in primary_skills:
        row = skills[skill_id]
        legacy_verified = bool(row.get("legacyGameMechanic"))
        legacy_contextual = legacy_verified or bool(row.get("legacyCanonicalSkill"))
        v2_verified, v2_reasons = has_shadow_verified_v2_family(
            skill_id,
            row,
            capabilities,
            families,
        )

        question_family_flags.append(legacy_contextual or v2_verified)
        verified_flags.append(legacy_verified or v2_verified)
        contextual_flags.append(legacy_contextual or v2_verified)
        v2_flags.append(v2_verified)
        reasons.extend(v2_reasons)

        if legacy_verified:
            reasons.append(
                f"Skill {skill_id} has an exact legacy game mechanic verified against its lesson target."
            )
        elif legacy_contextual and not v2_verified:
            reasons.append(
                f"Skill {skill_id} is covered by an existing native/contextual generation capability."
            )
        elif not v2_verified:
            reasons.append(
                f"Skill {skill_id} has no verified V2 family or sufficient legacy generation binding."
            )

    has_question_family = all(question_family_flags)
    has_verified = all(verified_flags)
    has_contextual = all(contextual_flags)
    is_v2_shadow_verified = all(v2_flags)

    return has_question_family, has_verified, has_contextual, is_v2_shadow_verified, reasons


def decide(
    skill_status: str,
    semantic_status: str,
    has_approved_mapping: bool,
    has_reviewed_official_mapping: bool,
    has_question_family: bool,
    has_verified: bool,
    has_contextual: bool,
) -> tuple[str, list[str]]:
    if semantic_status == "BLOCKED":
        return "BLOCKED", ["Semantic content audit blocked the lesson."]
    if skill_status == "CONFLICT" or semantic_status == "MAPPING_CONFLICT":
        return "MAPPING_CONFLICT", ["Mapping evidence contains a conflict."]
    if (
        has_reviewed_official_mapping
        and has_approved_mapping
        and has_question_family
        and has_verified
    ):
        return "READY_VERIFIED", [
            "Reviewed official Practice mapping supplies an exact approved skill, question family, and verified runtime capability."
        ]
    if semantic_status == "CONTENT_WEAK":
        return "CONTENT_WEAK", ["Worked examples do not demonstrate the recognized mathematical target strongly enough."]
    if semantic_status == "REVIEW_REQUIRED":
        return "REQUIRES_ACADEMIC_REVIEW", ["Semantic content evidence requires explicit academic review."]
    if semantic_status == "UNCLASSIFIED" and not has_reviewed_official_mapping:
        return "REQUIRES_ACADEMIC_REVIEW", ["Semantic content evidence is not strong enough for generation readiness."]
    if skill_status == "AMBIGUOUS":
        return "SKILL_AMBIGUOUS", ["Multiple SkillIds remain plausible."]
    if skill_status == "REVIEW_REQUIRED":
        return "REQUIRES_ACADEMIC_REVIEW", ["Skill evidence requires review before promotion."]
    if skill_status == "HIGH_CONFIDENCE_CANDIDATE":
        return "REQUIRES_ACADEMIC_REVIEW", ["High-confidence candidate is not an approved mapping."]
    if skill_status in {"UNRESOLVED", "ONTOLOGY_GAP"}:
        return "SOLVER_CAPABILITY_MISSING", ["Current Skill/Capability ontology cannot represent the lesson precisely enough."]
    if not has_approved_mapping:
        return "REQUIRES_ACADEMIC_REVIEW", ["No approved lesson-skill profile exists."]
    if not has_question_family:
        return "QUESTION_FAMILY_MISSING", ["Approved skill has no eligible question family."]
    if has_verified:
        return "READY_VERIFIED", ["Approved mapping, semantic content, question family and verified capability are available."]
    if has_contextual:
        return "READY_CONTEXTUAL", ["Approved mapping and contextual generation capability are available."]
    return "SOLVER_CAPABILITY_MISSING", ["Approved skill lacks sufficient generation/solver capability."]


def g10_exact_first_party_contracts(mappings, skills, families):
    """Match the exact C# release-token loader, not generic primary-only routing.
    Do not promote production status or assert complete textbook parity.
    The separate Stage D tests still exercise each of 691 lesson/family pairs.
    """
    _, canonical, errors = g10_archival_scope()
    owner = read_json(ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G10/grade10-owner-first-party-release-scope.json")
    if (owner.get("releaseScope") != "FIRST_PARTY_ORIGINAL_EDUCATIONAL_EQUIVALENCE_WITH_DISCLOSED_SOURCE_LIMITATIONS"
            or owner.get("ownerPermissionToProceedToReleaseGates") is not True
            or owner.get("originalPublisherElementParity") != "UNKNOWN_NOT_CERTIFIED"):
        errors.append("G10 first-party release scope not recorded")
    exact = {code: row for code, row in mappings.items()
             if code.startswith("PED:UAE-MOE-MATH:L10:GENERAL:")}
    if len(canonical) != 148 or set(exact) != canonical:
        errors.append("G10 exact 148 lesson registry mismatch")
    found = set()
    count = 0
    distinct = set()
    for code, row in exact.items():
        primary = clean_list(row.get("primarySkills"))
        allowed = clean_list(row.get("allowedQuestionFamilies"))
        forbidden = set(clean_list(row.get("forbiddenQuestionFamilies")))
        if (not primary or any(x not in skills for x in primary)
                or not allowed or len(allowed) != len(set(allowed))
                or forbidden.intersection(allowed)
                or not row.get("practiceMechanic") or not row.get("evidence")):
            errors.append("G10 incomplete explicit source/contract mapping: " + code)
            continue
        invalid = [f for f in allowed if f not in families or
                   families[f].get("lessonPracticeRouting") is not True or
                   not str(families[f].get("verificationPolicy") or "").strip() or
                   families[f].get("skillId") not in skills]
        if invalid:
            errors.append("G10 missing or unroutable exact families: " + code + ": " + ", ".join(invalid))
            continue
        # The C# token loader checks the same registration policy and
        # explicitly includes the registered skill of each allowed family.
        found.add(code)
        count += len(allowed)
        distinct.update(allowed)
    if count != 691 or len(distinct) != 678 or found != canonical:
        errors.append("G10 exact 691 assignments / 678 distinct family inventory drift")
    return found, errors


def audit() -> dict[str, Any]:
    skill_report = skill_resolution_audit()
    semantic_report = semantic_audit()
    skills = load_index(SKILL_REGISTRY, "skills")
    capabilities = load_index(CAPABILITY_REGISTRY, "capabilities")
    families = load_index(QUESTION_FAMILY_REGISTRY, "families")
    mappings, mapping_blockers = load_approved_mappings()

    skill_by_code = {row["lessonCode"]: row for row in skill_report["lessons"]}
    semantic_by_code = {row["lessonCode"]: row for row in semantic_report["lessons"]}

    specialist_g12=independently_certified_g12()
    specialist_g4=separately_certified_g4_practice()
    specialist_g6=owner_approved_g6_declared_practice()
    specialist_g7=owner_approved_g7_declared_practice()
    specialist_g8=owner_approved_g8_declared_practice()
    specialist_g9, g9_teacher_only = owner_approved_g9_declared_practice()
    # Retain historical skill audit evidence separately from the active join.
    # Require exact agreement with the verified retired pack and embedded
    # resource exclusions; any unexpected identity remains a hard blocker.
    retired_g10, candidate_g10, scope_errors = g10_archival_scope()
    archive_rows = []
    archive_blockers = list(scope_errors)
    g10_prefix = "PED:UAE-MOE-MATH:L10:"
    skill_g10 = {code for code in skill_by_code if code.startswith(g10_prefix)}
    semantic_g10 = {code for code in semantic_by_code if code.startswith(g10_prefix)}
    if (len(retired_g10) != 52 or len(candidate_g10) != 148 or
            skill_g10 != retired_g10 | candidate_g10 or semantic_g10 != candidate_g10):
        archive_blockers.append("Exact G10 archived and active audit identity partition mismatch")
    elif not archive_blockers:
        archive_rows = [skill_by_code.pop(code) for code in sorted(retired_g10)]
    all_codes = sorted(set(skill_by_code) | set(semantic_by_code))
    specialist_g10, g10_errors = g10_exact_first_party_contracts(mappings, skills, families)
    blockers: list[str] = list(mapping_blockers) + g10_errors + archive_blockers
    if set(skill_by_code) != set(semantic_by_code):
        missing_skill = sorted(set(semantic_by_code) - set(skill_by_code))
        missing_semantic = sorted(set(skill_by_code) - set(semantic_by_code))
        if missing_skill:
            blockers.append(f"{len(missing_skill)} lessons are missing from skill resolution audit.")
        if missing_semantic:
            blockers.append(f"{len(missing_semantic)} lessons are missing from semantic content audit.")

    rows: list[dict[str, Any]] = []
    summary = Counter()
    by_pack: dict[str, Counter] = defaultdict(Counter)
    by_source: dict[str, Counter] = defaultdict(Counter)

    for code in all_codes:
        skill = skill_by_code.get(code)
        semantic = semantic_by_code.get(code)
        if not skill or not semantic:
            continue

        skill_status = str(skill.get("status") or "UNRESOLVED")
        semantic_status = str(semantic.get("status") or "UNCLASSIFIED")
        mapping = mappings.get(code)
        has_family, has_verified, has_contextual, is_v2_shadow_verified, capability_reasons = capability_for_mapping(
            mapping,
            skills,
            capabilities,
            families,
        )
        mapping_source = "" if mapping is None else str(mapping.get("sourceType") or "")
        lesson_source = str(skill.get("sourceType") or semantic.get("sourceType") or "Unknown")
        reviewed_official_mapping = bool(
            mapping
            and (
                mapping_source in {
                    "OfficialReviewedExactCodeRule",
                    "OfficialReviewedExactTitleRule",
                    "OfficialReviewedUniqueTitleRule",
                    "OfficialReviewedCanonicalEvidence",
                    "OfficialOutcomeRule",
                    "PolishOfficialOutcomeMap",
                }
                or (
                    lesson_source == "OfficialMapped"
                    and mapping_source == "SupportingRule"
                )
            )
        )
        readiness, reasons = decide(
            skill_status,
            semantic_status,
            mapping is not None,
            reviewed_official_mapping,
            has_family,
            has_verified,
            has_contextual,
        )

        specialist_g12_ready=bool(
            code in specialist_g12 and
            semantic.get("ownerReviewedAdvanced") is True and
            not semantic.get("studentFacingDefects")
        )
        if specialist_g12_ready:
            # Dedicated specialist C# engine: independent CI actually graded
            # 146 saved correct/malformed Practice answers on 73 lessons.
            # The generic SkillId solver catalogue is not used for this path.
            readiness="READY_VERIFIED"
            reasons=["Owner-approved G12 specialist exact practice: 73 source lessons, "
                "146 persisted correct/malformed tests, 73 teacher rubrics, "
                "and independently graded mathematical source-family vectors. "
                "No claim of publisher page-by-page parity."]

        specialist_g4_ready=bool(
            code in specialist_g4 and
            not semantic.get("studentFacingDefects")
        )
        if specialist_g4_ready:
            # Every accepted source-scoped Grade 4 lesson has a reviewed,
            # exact C# lesson contract, real registered question families,
            # selected book page/SHA locators and source/skill proof.
            # The dedicated G4 Stage D additionally tests 132 learner pages,
            # 396 persisted attempts and desktop/mobile RTL on the same SHA.
            # A generic Supporting-rule match must not override this route.
            readiness="READY_VERIFIED"
            reasons=["Independently audited owner-authored UAE Grade 4 "
                     "exact Practice contract; dedicated Stage D runtime "
                     "and source/rights CI remain separate mandatory gates."]

        specialist_g6_ready=bool(
            len(specialist_g6) == 128
            and code in specialist_g6
            and skill_status == "OWNER_APPROVED_FIRST_PARTY_DECLARED_MAPPING"
            and semantic_status == "PASS_OWNER_APPROVED_G6_ARABIC_WITH_SIGNATURE_WARNING"
            and mapping_source == "OwnerApprovedFirstPartyCSharpExactPracticeContract"
            and mapping is not None
            and not semantic.get("studentFacingDefects")
        )
        if specialist_g6_ready:
            # READY_CONTEXTUAL is deliberately not a claim that Stage D
            # persisted answers or Chromium screenshots have succeeded.
            # The exact owner-scoped 128 C# contracts and skill/family
            # registrations exist; publication separately fails closed until
            # authenticated HTTPS/384 attempts, .NET and RTL gates pass.
            readiness="READY_CONTEXTUAL"
            reasons=[
                "Owner-approved first-party Grade 6 Arabic: original exact "
                "lesson contract is registered and has independently "
                "reviewed curricular skill equivalence. Runtime Stage D "
                "and cross-tenant RTL evidence are still required; this "
                "status is not a textbook exercise-parity certificate."
            ]

        specialist_g7_ready=bool(
            len(specialist_g7) == 78
            and code in specialist_g7
            and skill_status == "OWNER_APPROVED_FIRST_PARTY_DECLARED_MAPPING"
            and semantic_status == "PASS_OWNER_APPROVED_G7_ARABIC_WITH_SIGNATURE_WARNING"
            and mapping_source == "OwnerApprovedFirstPartyCSharpExactPracticeContract"
            and mapping is not None
            and mapping.get("primarySkills") == [specialist_g7[code]]
            and bool(clean_list(mapping.get("allowedQuestionFamilies")))
            # Exact C# family may retain its older canonical SkillId.
            # The strict 78-lesson owner verifier already checked family
            # registration and Practice routing for every family; the
            # separate full matrix records each cross-grade adapter.
            and not semantic.get("studentFacingDefects")
        )
        if specialist_g7_ready:
            # This is an audited owner-scoped exact generation contract.
            # Stage D 78 HTTPS pages, 234 persisted Practice answers,
            # Chromium RTL and isolated 0->78 DB proof remain mandatory.
            readiness="READY_CONTEXTUAL"
            reasons=[
                "Owner-approved first-party UAE Grade7 Arabic: registered "
                "exact lesson-specific skill and question-family mapping "
                "and independently reviewed learner material. Runtime "
                "Stage D remains mandatory. No literal textbook parity "
                "or publisher artwork rights are asserted."
            ]

        specialist_g8_ready = bool(
            len(specialist_g8) == 76
            and code in specialist_g8
            and mapping_source == "OwnerApprovedFirstPartyCSharpExactPracticeContract"
            and mapping is not None
            and mapping.get("primarySkills") == [specialist_g8[code]]
            and bool(clean_list(mapping.get("allowedQuestionFamilies")))
            and semantic_status not in {"CONTENT_WEAK", "REVIEW_REQUIRED", "UNCLASSIFIED"}
            and not semantic.get("studentFacingDefects")
        )
        if specialist_g8_ready:
            # The 76 registered Grade8 General first-party contracts have
            # already passed separately authenticated disposable PostgreSQL
            # Stage D (76 pages / 234 persisted attempts / desktop/mobile RTL).
            # READY_CONTEXTUAL does NOT certify full source-item parity,
            # textbook rights or independent review of teacher-scored proofs.
            readiness = "READY_CONTEXTUAL"
            reasons = [
                "Owner-approved first-party UAE Grade8 General Arabic; "
                "canonical 76-set, registered C# exact Practice routes, "
                "and no learner-facing defects. Current-head authenticated "
                "Stage D and release CI must pass independently."
            ]


        specialist_g9_ready = bool(
            len(specialist_g9) == 80
            and len(g9_teacher_only) == 2
            and code in specialist_g9
            and mapping_source == "OwnerApprovedFirstPartyCSharpExactPracticeContract"
            and mapping is not None
            and mapping.get("primarySkills") == [specialist_g9[code]]
            and bool(clean_list(mapping.get("allowedQuestionFamilies")))
            and semantic_status not in {"CONTENT_WEAK", "REVIEW_REQUIRED", "UNCLASSIFIED"}
            and not semantic.get("studentFacingDefects")
        )
        if specialist_g9_ready:
            # Contract-level target and reusable exact generators are ready
            # for Stage D. Production availability still requires the explicit
            # G9 digital Practice feature token; no source-item parity claim.
            readiness = "READY_CONTEXTUAL"
            reasons = [
                "Owner-approved first-party Grade9 General Arabic exact "
                "80-lesson C# digital generator mapping, independently gated "
                "by source, RTL, four-role E2E and production feature token."
            ]

        specialist_g10_ready = bool(
            len(specialist_g10) == 148 and code in specialist_g10
            and semantic.get("academicLanguage") == "ar"
            and semantic_status in {"PASS_TARGETED", "PASS_WITH_WARNINGS", "PASS_REVIEWED_OFFICIAL"}
            and skill_status not in {"CONFLICT", "AMBIGUOUS", "UNRESOLVED", "ONTOLOGY_GAP"}
            and not semantic.get("studentFacingDefects")
            and any(rule.get("ruleId") == "g10-arabic-exact-target-" + code
                    and rule.get("workedExamplePatterns")
                    and not rule.get("missingWorkedPatterns")
                    for rule in semantic.get("matchedRules", []))
        )
        if specialist_g10_ready:
            readiness = "READY_CONTEXTUAL"
            has_family = True
            has_contextual = True
            reasons = [
                "G10 exact first-party declared family/skill adapter scope matches "
                "the release-token loader and Arabic semantic signature. "
                "Not a production activation, source parity claim or substitute "
                "for the 691 pair and authenticated current-SHA runtime tests."
            ]

        pack_code = str(skill.get("packCode") or semantic.get("packCode") or "")
        source_type = str(skill.get("sourceType") or semantic.get("sourceType") or "Unknown")
        summary["lessonCount"] += 1
        summary[readiness] += 1
        if readiness in READY:
            summary["generationReadyCount"] += 1
            if is_v2_shadow_verified:
                summary["v2ShadowVerifiedReadyCount"] += 1
        else:
            summary["generationBlockedCount"] += 1
        by_pack[pack_code]["lessonCount"] += 1
        by_pack[pack_code][readiness] += 1
        by_source[source_type]["lessonCount"] += 1
        by_source[source_type][readiness] += 1

        rows.append({
            "lessonCode": code,
            "packCode": pack_code,
            "sourceType": source_type,
            "title": semantic.get("title"),
            "skillResolutionStatus": skill_status,
            "semanticContentStatus": semantic_status,
            "approvedMapping": mapping is not None,
            "reviewedOfficialMapping": reviewed_official_mapping,
            "approvedSecondarySkills": declared_g11_secondary(mapping),
            "approvedPrimarySkills": [] if mapping is None else clean_list(mapping.get("primarySkills")),
            "approvedQuestionFamilies": [] if mapping is None else clean_list(mapping.get("allowedQuestionFamilies")),
            "hasQuestionFamily": has_family,
            "hasVerifiedSolverCapability": has_verified,
            "hasContextualGenerationCapability": has_contextual,
            "isV2ShadowVerified": is_v2_shadow_verified,
            "generationReadiness": readiness,
            "specialistGrade12AuthenticatedPractice": specialist_g12_ready,
            "specialistGrade4ExactPractice": specialist_g4_ready,
            "specialistGrade6OwnerScopedContractPendingRuntime": specialist_g6_ready,
            "specialistGrade7OwnerScopedContractPendingRuntime": specialist_g7_ready,
            "specialistGrade8OwnerScopedContractPendingRuntime": specialist_g8_ready,
            "specialistGrade9OwnerScopedDigitalContractPendingRuntime": specialist_g9_ready,
            "grade9TeacherReviewOnlyIndependentlyRecorded": code in g9_teacher_only,
            "specialistGrade10FirstPartyExactContractPendingRuntime": specialist_g10_ready,
            "reasons": reasons + ([] if (specialist_g12_ready or specialist_g4_ready or specialist_g6_ready or specialist_g7_ready or specialist_g8_ready or specialist_g9_ready or specialist_g10_ready) else capability_reasons),
        })

    summary["grade4SpecialistExactPracticeCount"] = sum(
        r["specialistGrade4ExactPractice"] for r in rows)
    grade4_seen = {c for c in all_codes if c.startswith(
        "PED:UAE-MOE-MATH:L4:COMMON:")}
    if grade4_seen and (len(grade4_seen) != 132 or
        summary["grade4SpecialistExactPracticeCount"] != 132):
        blockers.append("G4 132 exact Practice routes are not fully verified against canonical source")
    summary["grade6OwnerScopedPendingStageDCount"] = sum(
        r["specialistGrade6OwnerScopedContractPendingRuntime"] for r in rows)
    grade6_seen={c for c in all_codes if c.startswith(
        "PED:UAE-MOE-MATH:L6:GENERAL:")}
    if grade6_seen and (len(grade6_seen)!=128 or
        summary["grade6OwnerScopedPendingStageDCount"]!=128):
        blockers.append("G6 128 owner-approved first-party exact Practice contracts not scope-verified")
    summary["grade7OwnerScopedPendingStageDCount"] = sum(
        r["specialistGrade7OwnerScopedContractPendingRuntime"] for r in rows)
    grade7_seen={c for c in all_codes if c.startswith(
        "PED:UAE-MOE-MATH:L7:GENERAL:")}
    if grade7_seen and (len(grade7_seen)!=78 or
        summary["grade7OwnerScopedPendingStageDCount"]!=78):
        blockers.append("G7 78 owner-approved first-party exact Practice contracts not scope-verified")
    summary["grade8OwnerScopedPendingStageDCount"] = sum(
        r["specialistGrade8OwnerScopedContractPendingRuntime"] for r in rows)
    grade8_seen = {c for c in all_codes if c.startswith(
        "PED:UAE-MOE-MATH:L8:GENERAL:")}
    if grade8_seen and (len(grade8_seen) != 76 or
        summary["grade8OwnerScopedPendingStageDCount"] != 76):
        blockers.append(
            "G8 76 owner-approved first-party exact Practice contracts "
            "not fully matched to original Arabic canonical content")
    summary["grade12SpecialistVerifiedLessonCount"] = sum(
        r["specialistGrade12AuthenticatedPractice"] for r in rows)
    grade12_seen={c for c in all_codes if c.startswith(
        "PED:US-CCSS-MATH:HS:ADV:PRECALC:OPENSTAX-2017:")}
    if grade12_seen and (len(grade12_seen)!=73 or
        summary["grade12SpecialistVerifiedLessonCount"]!=73):
        blockers.append("G12 source-specific 73 real Practice routes not completely certified")
    summary["grade10FirstPartyPendingRuntimeCount"] = sum(r["specialistGrade10FirstPartyExactContractPendingRuntime"] for r in rows)
    if summary["grade10FirstPartyPendingRuntimeCount"] != 148:
        blockers.append("G10 exact 148 Arabic first-party contract scope not validated")
    summary["archivedRetiredG10SkillLessonCount"] = len(archive_rows)
    summary["skillRegistryCount"] = len(skills)
    summary["capabilityRegistryCount"] = len(capabilities)
    summary["questionFamilyRegistryCount"] = len(families)
    summary["approvedLessonSkillMappingCount"] = len(mappings)
    summary["blockerCount"] = len(blockers)

    return {
        "schemaVersion": 2,
        "audit": "Edulytics Mathematics V2 generation readiness gate",
        "authority": (
            "Fail-closed shadow readiness only. READY_VERIFIED may include a ShadowVerified V2 family with productionRouting disabled. "
            "This report never enables learner-facing routing by itself."
        ),
        "summary": dict(summary),
        "blockers": blockers,
        "bySourceType": {key: dict(value) for key, value in sorted(by_source.items())},
        "byPack": {key: dict(value) for key, value in sorted(by_pack.items())},
        "lessons": rows,
        "archivedRetiredG10SkillLessons": archive_rows,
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
    if args.strict and report["summary"]["blockerCount"]:
        print(json.dumps({"blockers": report["blockers"],
                          "generationBlockedLessons": [
                              {"lessonCode": x["lessonCode"], "readiness": x["generationReadiness"], "reasons": x["reasons"]}
                              for x in report["lessons"] if x["generationReadiness"] not in READY]},
                         ensure_ascii=False, indent=2))
        return 2
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
