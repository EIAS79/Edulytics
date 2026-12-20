#!/usr/bin/env python3
from __future__ import annotations

import argparse
import hashlib
import json
import re
from collections import Counter, defaultdict
from pathlib import Path
from typing import Any

import lesson_generation_readiness_audit
import lesson_semantic_content_audit
import lesson_skill_resolution_audit
import practice_eligibility

ROOT = Path(__file__).resolve().parents[2]
CONTENT_DIR = ROOT / "src/Edulytics.Core/Curriculum/LessonContent/Packs"
SKILL_REGISTRY = ROOT / "src/Edulytics.Core/Mathematics/Skills/skill-registry.v1.json"
FAMILY_REGISTRY = ROOT / "src/Edulytics.Core/Mathematics/Generation/question-family-registry.v1.json"
FULL_REPORT = ROOT / "artifacts/math-intelligence/full-practice-completion-matrix.json"
SUPPORTING_REPORT = ROOT / "artifacts/math-intelligence/supporting-practice-completion.json"

VISUAL_REPRESENTATIONS = {
    "diagram_metadata",
    "graph",
    "vector",
    "right_triangle",
    "angle",
    "coordinate_pair",
    "solid_dimensions",
}


def read_json(path: Path) -> Any:
    return json.loads(path.read_text(encoding="utf-8-sig"))


def clean_list(value: Any) -> list[str]:
    if not isinstance(value, list):
        return []
    return [str(item).strip() for item in value if str(item).strip()]


def normalize_target(title: str) -> str:
    value = re.sub(
        r"\s*[:—-]\s*(Build the Idea|Reason and Apply|advanced reasoning)\s*$",
        "",
        title or "",
        flags=re.IGNORECASE,
    )
    value = re.sub(r"^\s*Consolidating\s+", "", value, flags=re.IGNORECASE)
    return re.sub(r"\s+", " ", value).strip()


def cluster_id(title: str) -> str:
    normalized = normalize_target(title).lower()
    digest = hashlib.sha256(normalized.encode("utf-8")).hexdigest()[:16]
    return f"practice.target.{digest}"


def blocker_codes(
    readiness: str,
    semantic: str,
    skill_status: str,
    approved_mapping: bool,
    reviewed_official_mapping: bool,
    has_family: bool,
    solver_ready: bool,
) -> list[str]:
    result: list[str] = []
    if semantic == "CONTENT_WEAK":
        result.append("CONTENT_WEAK")
    elif semantic == "REVIEW_REQUIRED":
        result.append("CONTENT_REVIEW_REQUIRED")
    elif semantic == "UNCLASSIFIED" and not reviewed_official_mapping:
        result.append("CONTENT_TARGET_UNCLASSIFIED")

    if skill_status == "AMBIGUOUS":
        result.append("MAPPING_CONFLICT")
    elif skill_status in {"REVIEW_REQUIRED", "HIGH_CONFIDENCE_CANDIDATE"}:
        result.append("ACADEMIC_REVIEW_REQUIRED")
    elif skill_status == "ONTOLOGY_GAP":
        result.append("ACADEMIC_SKILL_PROMOTION_REQUIRED")

    if not approved_mapping:
        result.append("APPROVED_MAPPING_MISSING")
    if approved_mapping and not has_family:
        result.append("QUESTION_FAMILY_MISSING")
    if approved_mapping and has_family and not solver_ready:
        result.append("SOLVER_CAPABILITY_MISSING")

    if readiness == "REPRESENTATION_MISSING":
        result.append("REPRESENTATION_MISSING")
    if readiness == "SKILL_AMBIGUOUS":
        result.append("MAPPING_CONFLICT")
    if readiness == "REQUIRES_ACADEMIC_REVIEW":
        result.append("ACADEMIC_REVIEW_REQUIRED")
    if readiness == "CONTENT_WEAK":
        result.append("CONTENT_WEAK")
    if readiness == "QUESTION_FAMILY_MISSING":
        result.append("QUESTION_FAMILY_MISSING")
    if readiness == "SOLVER_CAPABILITY_MISSING":
        result.append("SOLVER_CAPABILITY_MISSING")

    return sorted(set(result))


def load_practice_eligibility() -> dict[str, practice_eligibility.PracticeEligibility]:
    result: dict[str, practice_eligibility.PracticeEligibility] = {}
    for path in sorted(CONTENT_DIR.glob("*.lesson-content-pack.json")):
        pack = read_json(path)
        lessons = pack.get("Lessons") or pack.get("lessons") or []
        if not isinstance(lessons, list):
            continue
        for lesson in lessons:
            if not isinstance(lesson, dict):
                continue
            code = str(lesson.get("LessonCode") or lesson.get("lessonCode") or "").strip()
            if not code or code in result:
                continue
            result[code] = practice_eligibility.classify_lesson(pack, lesson)
    return result


def audit() -> dict[str, Any]:
    readiness = lesson_generation_readiness_audit.audit()
    semantic = lesson_semantic_content_audit.audit()
    skill = lesson_skill_resolution_audit.audit()
    eligibility_by_code = load_practice_eligibility()
    # Exact source-locked contract and owner authorisation come from the
    # existing academic-gate verifier. No official outcome is synthesized.
    approved_g6 = lesson_skill_resolution_audit.owner_approved_g6_declared_practice()
    approved_g7 = lesson_skill_resolution_audit.owner_approved_g7_declared_practice()
    approved_g8 = lesson_skill_resolution_audit.owner_approved_g8_declared_practice()
    approved_g9, teacher_only_g9 = (
        lesson_skill_resolution_audit.owner_approved_g9_declared_practice())

    skills_doc = read_json(SKILL_REGISTRY)
    families_doc = read_json(FAMILY_REGISTRY)
    skills = {
        str(row.get("id") or ""): row
        for row in skills_doc.get("skills", [])
        if isinstance(row, dict) and str(row.get("id") or "")
    }
    families = {
        str(row.get("id") or ""): row
        for row in families_doc.get("families", [])
        if isinstance(row, dict) and str(row.get("id") or "")
    }

    semantic_by_code = {row["lessonCode"]: row for row in semantic["lessons"]}
    skill_by_code = {row["lessonCode"]: row for row in skill["lessons"]}

    rows: list[dict[str, Any]] = []
    summary = Counter()
    by_pack: dict[str, Counter] = defaultdict(Counter)
    by_domain: dict[str, Counter] = defaultdict(Counter)
    internal_blockers: list[str] = []

    for row in readiness["lessons"]:
        code = str(row["lessonCode"])
        semantic_row = semantic_by_code.get(code, {})
        skill_row = skill_by_code.get(code, {})
        title = str(row.get("title") or semantic_row.get("title") or skill_row.get("title") or "")
        primary_skills = clean_list(row.get("approvedPrimarySkills"))
        # A documented open proof/diagram is assessed by the teacher, not
        # an automatic Practice engine; do not require a fictitious solver.
        teacher_only_route = (
            code in teacher_only_g9
            and eligibility_by_code.get(code) is not None
            and eligibility_by_code[code].status == "NON_STANDALONE_WITH_EVIDENCE"
        )

        question_families = clean_list(row.get("approvedQuestionFamilies"))
        representations: set[str] = set()
        domains: set[str] = set()
        for skill_id in ([] if teacher_only_route else primary_skills):
            skill_doc = skills.get(skill_id)
            if skill_doc is None:
                internal_blockers.append(f"{code}: approved SkillId {skill_id} missing from registry")
                continue
            domains.add(str(skill_doc.get("domain") or "unknown"))

        cross_grade_family_adapters: list[dict[str, str]] = []
        is_owner_scoped_g6 = (
            len(approved_g6) == 128
            and code in approved_g6
            and row.get("specialistGrade6OwnerScopedContractPendingRuntime") is True
            and row.get("generationReadiness") == "READY_CONTEXTUAL"
            and row.get("skillResolutionStatus")
                == "OWNER_APPROVED_FIRST_PARTY_DECLARED_MAPPING"
            and row.get("semanticContentStatus")
                == "PASS_OWNER_APPROVED_G6_ARABIC_WITH_SIGNATURE_WARNING"
            and row.get("approvedPrimarySkills") == [approved_g6[code]]
            and row.get("approvedMapping") is True
        )
        is_owner_scoped_g7 = (
            len(approved_g7) == 78
            and code in approved_g7
            and row.get("specialistGrade7OwnerScopedContractPendingRuntime") is True
            and row.get("generationReadiness") == "READY_CONTEXTUAL"
            and row.get("skillResolutionStatus")
                == "OWNER_APPROVED_FIRST_PARTY_DECLARED_MAPPING"
            and row.get("semanticContentStatus")
                == "PASS_OWNER_APPROVED_G7_ARABIC_WITH_SIGNATURE_WARNING"
            and row.get("approvedPrimarySkills") == [approved_g7[code]]
            and row.get("approvedMapping") is True
        )
        is_owner_scoped_g8 = (
            len(approved_g8) == 76
            and code in approved_g8
            # Legacy reviewed official G8 mappings take precedence in the
            # *generation* layer for 51 of 76 lessons, so its contextual
            # specialist flag is False for those lessons. This independent
            # 76-key first-party owner verifier (approved_g8) checks exact
            # source, SkillId, C# question families and routing for EVERY
            # lesson, including these earlier official-mapped lessons.
            # Do not weaken any other grade or allow unverified family IDs.
            and row.get("generationReadiness") == "READY_CONTEXTUAL"
            # Both accepted resolution statuses must match the same exact
            # owner-scoped C# overlay family and canonical primary SkillId.
            and row.get("skillResolutionStatus") in {
                "OWNER_APPROVED_FIRST_PARTY_DECLARED_MAPPING",
                "EXISTING_VERIFIED_MAPPING",
            }
            and row.get("approvedPrimarySkills") == [approved_g8[code]]
            and row.get("approvedMapping") is True
            and not semantic_row.get("studentFacingDefects")
        )
        is_owner_scoped_g9 = (
            len(approved_g9) == 80
            and len(teacher_only_g9) == 2
            and code in approved_g9
            and row.get("specialistGrade9OwnerScopedDigitalContractPendingRuntime") is True
            and row.get("generationReadiness") == "READY_CONTEXTUAL"
            and row.get("approvedMapping") is True
            and primary_skills == [approved_g9[code]]
            and not semantic_row.get("studentFacingDefects")
        )
        is_owner_scoped_g10 = (
            code.startswith("PED:UAE-MOE-MATH:L10:GENERAL:")
            and row.get("specialistGrade10FirstPartyExactContractPendingRuntime") is True
            and row.get("generationReadiness") == "READY_CONTEXTUAL"
            and row.get("approvedMapping") is True
            and bool(primary_skills)
            and all(skill_id in skills for skill_id in primary_skills)
            and not semantic_row.get("studentFacingDefects")
        )
        secondary_skills = clean_list(row.get("approvedSecondarySkills"))
        if secondary_skills and (not code.startswith("PED:UAE-MOE-MATH:L11:UNIFIED:")
                or not primary_skills or not row.get("approvedMapping")
                or not set(secondary_skills).issubset(skills)):
            internal_blockers.append(f"{code}: invalid Unified secondary skill scope")
            secondary_skills = []
        for family_id in question_families:
            family = families.get(family_id)
            if family is None:
                internal_blockers.append(f"{code}: approved family {family_id} missing from registry")
                continue
            original_skill = str(family.get("skillId") or "")
            if original_skill not in primary_skills and original_skill not in secondary_skills:
                # First-party G6 explicitly reuses an older, already registered
                # exact mathematical generator under a new instructional SkillId.
                # Preserve BOTH original SkillIds; record the adapter evidence
                # rather than mislabeling another grade's registry family.
                # Every reuse is already declared in the 128 C# contracts,
                # independently checked by owner_approved_g6_declared_practice.
                if (is_owner_scoped_g6 and original_skill in skills
                    and family.get("lessonPracticeRouting") is True):
                    cross_grade_family_adapters.append({
                        "family": family_id,
                        "originalSkillId": original_skill,
                        "targetGrade6SkillId": approved_g6[code],
                        "reuseEvidence":
                            "owner-scoped-g6-csharp-lesson-contract-and-registered-exact-family",
                    })
                elif (is_owner_scoped_g7 and original_skill in skills
                    and family.get("lessonPracticeRouting") is True):
                    cross_grade_family_adapters.append({
                        "family": family_id,
                        "originalSkillId": original_skill,
                        "targetGrade7SkillId": approved_g7[code],
                        "reuseEvidence":
                            "owner-scoped-g7-csharp-lesson-contract-and-registered-exact-family",
                    })
                elif (is_owner_scoped_g8 and original_skill in skills
                      and family.get("lessonPracticeRouting") is True):
                    # Contract already checked against all 76 source codes,
                    # exact C# families, registered SkillIds and owner approval.
                    # This adapter records G8's use of existing exact math
                    # generators; it does not certify textbook item parity.
                    cross_grade_family_adapters.append({
                        "family": family_id,
                        "originalSkillId": original_skill,
                        "targetGrade8SkillId": approved_g8[code],
                        "reuseEvidence":
                            "owner-scoped-g8-csharp-lesson-contract-registered-exact-family",
                    })
                elif (is_owner_scoped_g9 and original_skill in skills
                      and family.get("lessonPracticeRouting") is True):
                    cross_grade_family_adapters.append({
                        "family": family_id,
                        "originalSkillId": original_skill,
                        "targetGrade9SkillId": approved_g9[code],
                        "reuseEvidence":
                            "exact-owner-approved-g9-digital-csharp-contract-with-registered-family",
                    })
                elif (is_owner_scoped_g10 and original_skill in skills
                      and family.get("lessonPracticeRouting") is True):
                    cross_grade_family_adapters.append({
                        "family": family_id,
                        "originalSkillId": original_skill,
                        "targetGrade10SkillId": primary_skills[0],
                        "reuseEvidence":
                            "exact-owner-scoped-g10-registered-family-contract",
                    })
                else:
                    internal_blockers.append(
                        f"{code}: approved family {family_id} is not bound to an approved primary SkillId"
                    )
            representations.update(clean_list(family.get("representations")))

        readiness_state = str(row.get("generationReadiness") or "UNRESOLVED")
        semantic_status = str(row.get("semanticContentStatus") or "UNCLASSIFIED")
        skill_status = str(row.get("skillResolutionStatus") or "UNRESOLVED")
        approved_mapping = bool(row.get("approvedMapping"))
        reviewed_official_mapping = bool(row.get("reviewedOfficialMapping"))
        has_family = bool(row.get("hasQuestionFamily"))
        solver_ready = bool(row.get("hasVerifiedSolverCapability"))
        visual_required = bool(representations & VISUAL_REPRESENTATIONS)
        visual_status = "READY_METADATA" if visual_required and representations else (
            "NOT_REQUIRED" if not visual_required else "MISSING"
        )
        diagnostic_blockers = blocker_codes(
            readiness_state,
            semantic_status,
            skill_status,
            approved_mapping,
            reviewed_official_mapping,
            has_family,
            solver_ready,
        )
        # Grade12 has a separately owner-approved C# exact-contract engine.
        # Its 73 real HTTPS learners, 146 SQL attempts and 73 teacher grades
        # are proven in the Stage D ledger; the generic shadow SkillIds are
        # not the runtime source of truth for this course. Retain every generic
        # diagnostic in the report rather than deleting a legitimate warning.
        specialist_g12_ready = bool(
            row.get("specialistGrade12AuthenticatedPractice") is True
            and readiness_state == "READY_VERIFIED"
            and semantic_row.get("ownerReviewedAdvanced") is True
            and not semantic_row.get("studentFacingDefects")
        )
        specialist_g4_ready = bool(
            row.get("specialistGrade4ExactPractice") is True
            and readiness_state == "READY_VERIFIED"
            and not semantic_row.get("studentFacingDefects")
        )
        specialist_g6_ready = bool(
            is_owner_scoped_g6
            and not semantic_row.get("studentFacingDefects")
            and len(question_families) > 0
            and all(f in families for f in question_families)
            and all(
                families[f].get("lessonPracticeRouting") is True
                for f in question_families
            )
        )
        specialist_g7_ready = bool(
            is_owner_scoped_g7
            and not semantic_row.get("studentFacingDefects")
            and len(question_families) > 0
            and all(f in families and
                    families[f].get("lessonPracticeRouting") is True
                    for f in question_families)
        )
        specialist_g8_ready = bool(
            is_owner_scoped_g8
            and not semantic_row.get("studentFacingDefects")
            and len(question_families) > 0
            and all(f in families and families[f].get("lessonPracticeRouting") is True
                    for f in question_families)
        )
        specialist_g9_ready = bool(
            is_owner_scoped_g9
            and len(question_families) > 0
            and all(f in families and
                    families[f].get("lessonPracticeRouting") is True
                    for f in question_families)
        )
        specialist_g10_ready = bool(
            is_owner_scoped_g10
            and bool(question_families)
            and all(f in families and families[f].get("lessonPracticeRouting") is True
                    and str(families[f].get("skillId") or "") in skills
                    for f in question_families)
        )
        # Contract readiness here is independent of persisted HTTPS/RTL Stage D.
        # Those run as mandatory separate same-SHA CI release gates.
        runtime_contract_ready = (specialist_g12_ready or specialist_g4_ready
            or specialist_g6_ready or specialist_g7_ready or specialist_g8_ready
            or specialist_g9_ready or specialist_g10_ready) or (
            skill_status == "EXISTING_VERIFIED_MAPPING"
            and approved_mapping
            and has_family
            and solver_ready
        )
        eligibility = eligibility_by_code.get(code)
        if eligibility is None:
            internal_blockers.append(f"{code}: missing Practice eligibility classification")
            eligibility_status = "UNCLASSIFIED"
            eligibility_reason_code = "MISSING"
            eligibility_evidence: list[str] = []
        else:
            eligibility_status = eligibility.status
            eligibility_reason_code = eligibility.reason_code
            eligibility_evidence = list(eligibility.evidence)

        if eligibility_status == "NON_STANDALONE_WITH_EVIDENCE":
            if not eligibility_evidence:
                internal_blockers.append(
                    f"{code}: NON_STANDALONE_WITH_EVIDENCE has no evidence"
                )
            blockers: list[str] = []
            terminal = "NON_STANDALONE_WITH_EVIDENCE"
        else:
            blockers = [] if runtime_contract_ready else diagnostic_blockers
            terminal = (
                "READY_VERIFIED"
                if runtime_contract_ready
                else "BLOCKED_TEMPORARY"
            )
        source_type = str(row.get("sourceType") or "Unknown")
        pack_code = str(row.get("packCode") or "")
        domain = ",".join(sorted(domains)) if domains else "unresolved"

        summary["lessonCount"] += 1
        summary[terminal] += 1
        if eligibility_status == "PRACTICE_ELIGIBLE":
            summary["practiceEligibleLessonCount"] += 1
            if terminal == "BLOCKED_TEMPORARY":
                summary["practiceEligibleBlockedCount"] += 1
        elif eligibility_status == "NON_STANDALONE_WITH_EVIDENCE":
            summary["nonStandaloneLessonCount"] += 1
        else:
            summary["eligibilityUnclassifiedCount"] += 1
        if source_type == "PedagogicalUnmapped":
            summary["supportingLessonCount"] += 1
            summary[f"supporting:{terminal}"] += 1
        if visual_required:
            summary["visualRequiredCount"] += 1
        for blocker in blockers:
            summary[f"blocker:{blocker}"] += 1

        by_pack[pack_code]["lessonCount"] += 1
        by_pack[pack_code][terminal] += 1
        by_domain[domain]["lessonCount"] += 1
        by_domain[domain][terminal] += 1

        rows.append({
            "lessonCode": code,
            "packCode": pack_code,
            "sourceType": source_type,
            "title": title,
            "practiceEligibility": eligibility_status,
            "practiceEligibilityReasonCode": eligibility_reason_code,
            "practiceEligibilityEvidence": eligibility_evidence,
            "canonicalTarget": normalize_target(title),
            "remediationCluster": cluster_id(title),
            "skillResolutionStatus": skill_status,
            "semanticContentStatus": semantic_status,
            "approvedMapping": approved_mapping,
            "primarySkills": primary_skills,
            "secondarySkills": secondary_skills,
            "domains": sorted(domains),
            "questionFamilies": question_families,
            "representations": sorted(representations),
            "visualRequired": visual_required,
            "visualStatus": visual_status,
            "solverReady": solver_ready or specialist_g12_ready or specialist_g4_ready or specialist_g6_ready or specialist_g7_ready or specialist_g8_ready or specialist_g10_ready,
            "verifierReady": solver_ready or specialist_g12_ready or specialist_g4_ready or specialist_g6_ready or specialist_g7_ready or specialist_g8_ready or specialist_g10_ready,
            "independentG12SpecialistContractVerified": specialist_g12_ready,
            "independentG4ExactPracticeContractVerified": specialist_g4_ready,
            "independentG6OwnerScopedExactPracticeContractVerified": specialist_g6_ready,
            "independentG7OwnerScopedExactPracticeContractVerified": specialist_g7_ready,
            "independentG8OwnerScopedExactPracticeContractVerified": specialist_g8_ready,
            "crossGradeExactFamilyReuse": cross_grade_family_adapters,
            "independentG9OwnerScopedDigitalContractVerified": specialist_g9_ready,
            "grade9TeacherReviewOnlyWithEvidence": teacher_only_route,
            "independentG10FirstPartyExactContractPendingRuntime": specialist_g10_ready,
            "generationReadiness": readiness_state,
            "terminalPracticeStatus": terminal,
            "blockerCodes": blockers,
            "diagnosticBlockerCodes": diagnostic_blockers,
            "reasons": row.get("reasons") or [],
        })

    supporting_rows = [row for row in rows if row["sourceType"] == "PedagogicalUnmapped"]
    supporting_summary = Counter()
    for row in supporting_rows:
        supporting_summary["supportingLessonCount"] += 1
        supporting_summary[row["terminalPracticeStatus"]] += 1
        for blocker in row["blockerCodes"]:
            supporting_summary[f"blocker:{blocker}"] += 1

    summary["grade4SpecialistVerifiedLessonCount"] = sum(
        row["independentG4ExactPracticeContractVerified"] for row in rows)
    g4_rows = [row for row in rows if row["lessonCode"].startswith(
        "PED:UAE-MOE-MATH:L4:COMMON:")]
    if g4_rows and (len(g4_rows) != 132 or
        summary["grade4SpecialistVerifiedLessonCount"] != 132):
        internal_blockers.append(
            "Grade4 exact Practice completion not proven for all 132 source lessons")
    summary["grade6OwnerScopedExactPracticeContractCount"] = sum(
        row["independentG6OwnerScopedExactPracticeContractVerified"]
        for row in rows)
    summary["grade6CrossGradeExactFamilyReuseCount"] = sum(
        len(row["crossGradeExactFamilyReuse"]) for row in rows
        if row["lessonCode"].startswith("PED:UAE-MOE-MATH:L6:GENERAL:"))
    summary["grade7CrossGradeExactFamilyReuseCount"] = sum(
        len(row["crossGradeExactFamilyReuse"]) for row in rows
        if row["lessonCode"].startswith("PED:UAE-MOE-MATH:L7:GENERAL:"))
    g6_rows = [row for row in rows if row["lessonCode"].startswith(
        "PED:UAE-MOE-MATH:L6:GENERAL:")]
    if g6_rows and (
        len(g6_rows) != 128 or len(approved_g6) != 128
        or summary["grade6OwnerScopedExactPracticeContractCount"] != 128
    ):
        internal_blockers.append(
            "Grade6 128 owner-approved first-party exact Practice routes "
            "are not fully bound to canonical skill-family contracts")
    summary["grade7OwnerScopedExactPracticeContractCount"] = sum(
        row["independentG7OwnerScopedExactPracticeContractVerified"]
        for row in rows)
    g7_rows = [row for row in rows if row["lessonCode"].startswith(
        "PED:UAE-MOE-MATH:L7:GENERAL:")]
    if g7_rows and (
        len(g7_rows) != 78 or len(approved_g7) != 78
        or summary["grade7OwnerScopedExactPracticeContractCount"] != 78
    ):
        internal_blockers.append(
            "Grade7 78 owner-approved first-party exact Practice routes "
            "are not fully bound to canonical Arabic skill-family contracts")
    summary["grade8OwnerScopedExactPracticeContractCount"] = sum(
        row["independentG8OwnerScopedExactPracticeContractVerified"]
        for row in rows)
    summary["grade8CrossGradeExactFamilyReuseCount"] = sum(
        len(row["crossGradeExactFamilyReuse"]) for row in rows
        if row["lessonCode"].startswith("PED:UAE-MOE-MATH:L8:GENERAL:"))
    g8_rows = [row for row in rows if row["lessonCode"].startswith(
        "PED:UAE-MOE-MATH:L8:GENERAL:")]
    if g8_rows and (
        len(g8_rows) != 76 or len(approved_g8) != 76
        or summary["grade8OwnerScopedExactPracticeContractCount"] != 76
    ):
        internal_blockers.append(
            "Grade8 76 owner-approved Arabic first-party exact Practice routes "
            "not fully bound to canonical 76 lesson skills/families")
    summary["grade9OwnerScopedExactDigitalContractCount"] = sum(
        row["independentG9OwnerScopedDigitalContractVerified"] for row in rows)
    summary["grade9TeacherReviewOnlyEvidenceCount"] = sum(
        row["grade9TeacherReviewOnlyWithEvidence"] for row in rows)
    g9_rows = [row for row in rows if row["lessonCode"].startswith(
        "PED:UAE-MOE-MATH:L9:GENERAL:")]
    if g9_rows and (
        len(g9_rows) != 82 or len(approved_g9) != 80 or
        len(teacher_only_g9) != 2 or
        summary["grade9OwnerScopedExactDigitalContractCount"] != 80 or
        summary["grade9TeacherReviewOnlyEvidenceCount"] != 2
    ):
        internal_blockers.append(
            "Grade9 General requires exactly 80 registered, routable first-party "
            "digital C# contracts and two independently evidenced teacher-only "
            "routes. Neither digital readiness nor teacher grading may be invented.")
    g10_rows = [row for row in rows if row["lessonCode"].startswith(
        "PED:UAE-MOE-MATH:L10:GENERAL:")]
    summary["grade10FirstPartyExactContractCount"] = sum(
        row["independentG10FirstPartyExactContractPendingRuntime"] for row in g10_rows)
    if g10_rows and (len(g10_rows) != 148 or
        summary["grade10FirstPartyExactContractCount"] != 148 or
        sum(len(row["questionFamilies"]) for row in g10_rows) != 691 or
        len({family for row in g10_rows for family in row["questionFamilies"]}) != 678):
        internal_blockers.append(
            "Grade10 first-party contract matrix must contain the exact 148 lessons, "
            "691 declared assignments and 678 distinct registered families; "
            "runtime release remains separately gated.")
    summary["grade12SpecialistVerifiedLessonCount"] = sum(
        row["independentG12SpecialistContractVerified"] for row in rows)
    g12_rows=[row for row in rows if row["lessonCode"].startswith(
        "PED:US-CCSS-MATH:HS:ADV:PRECALC:OPENSTAX-2017:")]
    if g12_rows and (len(g12_rows)!=73 or
        summary["grade12SpecialistVerifiedLessonCount"]!=73):
        internal_blockers.append(
            "Grade12 specialist Practice completion not proven for all 73 lessons")
    summary["skillRegistryCount"] = len(skills)
    summary["questionFamilyRegistryCount"] = len(families)
    summary["internalBlockerCount"] = len(internal_blockers)
    summary["completionPercent"] = round(
        100 * summary["READY_VERIFIED"] / max(1, summary["practiceEligibleLessonCount"]),
        2,
    )

    return {
        "schemaVersion": 1,
        "audit": "Edulytics Mathematics Practice completion matrix",
        "authority": (
            "BLOCKED_TEMPORARY is protective and is never counted as programme completion. "
            "Only READY_VERIFIED is a successful terminal Practice state."
        ),
        "summary": dict(summary),
        "byPack": {key: dict(value) for key, value in sorted(by_pack.items())},
        "byDomain": {key: dict(value) for key, value in sorted(by_domain.items())},
        "internalBlockers": internal_blockers,
        "lessons": rows,
        "supporting": {
            "summary": dict(supporting_summary),
            "lessons": supporting_rows,
        },
    }


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--write-report", action="store_true")
    parser.add_argument("--strict", action="store_true")
    parser.add_argument("--require-complete", action="store_true")
    args = parser.parse_args()

    report = audit()
    if args.write_report:
        FULL_REPORT.parent.mkdir(parents=True, exist_ok=True)
        FULL_REPORT.write_text(
            json.dumps(report, ensure_ascii=False, indent=2) + "\n",
            encoding="utf-8",
        )
        SUPPORTING_REPORT.write_text(
            json.dumps(report["supporting"], ensure_ascii=False, indent=2) + "\n",
            encoding="utf-8",
        )

    print(json.dumps(report["summary"], ensure_ascii=False, indent=2))

    if args.strict and (
        report["summary"]["internalBlockerCount"]
        or report["summary"].get("eligibilityUnclassifiedCount", 0)
    ):
        return 2
    if args.require_complete and report["summary"].get("practiceEligibleBlockedCount", 0):
        return 3
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
