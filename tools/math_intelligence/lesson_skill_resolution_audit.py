#!/usr/bin/env python3
from __future__ import annotations

import argparse
import json
import hashlib
import re
from collections import Counter, defaultdict
from dataclasses import dataclass
from pathlib import Path
from typing import Any, Iterable

from supporting_practice_rules import (
    load_rule_mappings as load_supporting_rule_mappings,
)
from official_practice_rules import (
    load_reviewed_official_rule_mappings,
)

ROOT = Path(__file__).resolve().parents[2]
CONTENT_DIR = ROOT / "src/Edulytics.Core/Curriculum/LessonContent/Packs"
SKILL_REGISTRY = ROOT / "src/Edulytics.Core/Mathematics/Skills/skill-registry.v1.json"
LESSON_MAPPINGS = ROOT / "src/Edulytics.Core/Mathematics/Curriculum/lesson-skill-mappings.v1.json"
RULES_FILE = ROOT / "src/Edulytics.Core/Mathematics/Curriculum/skill-resolution-rules.v1.json"
REPORT = ROOT / "artifacts/math-intelligence/lesson-skill-resolution-audit.json"
G12_STAGE_D_LEDGER = ROOT / "artifacts/curriculum-delivery/US-CCSS-MATH/G12/grade12-stage-d-execution-ledger.json"
G12_ADVANCED_PREFIX = "PED:US-CCSS-MATH:HS:ADV:PRECALC:OPENSTAX-2017:"
G4_PREFIX = "PED:UAE-MOE-MATH:L4:COMMON:"
G4_CONTENT = ROOT / "src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g4-common-t1-ogl-v1.lesson-content-pack.json"
G4_CONTRACTS = ROOT / "src/Edulytics.Core/Mathematics/Practice/LessonPracticeContracts.cs"
G4_BLUEPRINT = ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g4-common-t1-ogl-v1.lesson-blueprint.json"
G4_SOURCE_HANDOFF = ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G4/grade4-a-c-source-handoff.json"
G4_REVIEWED_SUPPORT = ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G4/grade4-reviewed-supporting-skill-reuse.json"
G4_FAMILIES = ROOT / "src/Edulytics.Core/Mathematics/Generation/question-family-registry.v1.json"
G4_SKILLS = ROOT / "src/Edulytics.Core/Mathematics/Skills/skill-registry.v1.json"
G6_PREFIX = "PED:UAE-MOE-MATH:L6:GENERAL:"
G6_CONTENT = CONTENT_DIR / "uae-g6-general-ar128-student-local-v1.lesson-content-pack.json"
G6_BLUEPRINT = ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g6-general-ar128-student-local-v1.lesson-blueprint.json"
G6_SOURCE_INDEX = ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G6/source-index.json"
G6_APPROVAL = ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G6/grade6-owner-academic-approval.json"
G7_PREFIX = "PED:UAE-MOE-MATH:L7:GENERAL:"
G7_CONTENT = CONTENT_DIR / "uae-g7-general-ar73-student-local-v1.lesson-content-pack.json"
G7_BLUEPRINT = ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g7-general-ar73-student-local-v1.lesson-blueprint.json"
G7_SOURCE_INDEX = ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G7/source-index.json"
G7_APPROVAL = ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G7/grade7-owner-academic-approval.json"

G8_PREFIX = "PED:UAE-MOE-MATH:L8:GENERAL:"
G8_CONTENT = CONTENT_DIR / "uae-g8-general-t1-ogl-v1.lesson-content-pack.json"
G8_BLUEPRINT = ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g8-general-t1-ogl-v1.lesson-blueprint.json"
G8_APPROVAL = ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G8/grade8-owner-academic-approval.json"
G8_CONTRACTS = ROOT / "src/Edulytics.Core/Mathematics/Practice/LessonPracticeContracts.cs"

G9_PREFIX = "PED:UAE-MOE-MATH:L9:GENERAL:"
G9_CONTENT = CONTENT_DIR / "uae-g9-general-ar-2025-student-u01l01.lesson-content-pack.json"
G9_BLUEPRINT = ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g9-general-ar82-owner-first-party-v1.lesson-blueprint.json"
G9_APPROVAL = ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G9/grade9-owner-first-party-release-scope.json"
G9_CHECKPOINT_DIR = ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G9"






def g4_audit_failure(reason: str) -> set[str]:
    import sys
    print("G4_INDEPENDENT_PRACTICE_PROOF_BLOCKED: " + reason, file=sys.stderr)
    return set()


def separately_certified_g4_practice() -> set[str]:
    """Prove all selected G4 lessons have exact source-scoped C# Practice contracts.

    The generic Supporting-rule engine cannot override the separately audited
    grade-specific contracts, just as with the prior 73-lesson G12 course.
    Never exempt a lesson merely because its code begins with the G4 prefix.
    """
    if not all(path.is_file() for path in (
        G4_CONTENT, G4_CONTRACTS, G4_BLUEPRINT, G4_SOURCE_HANDOFF,
        G4_REVIEWED_SUPPORT, G4_FAMILIES, G4_SKILLS)):
        return g4_audit_failure("missing required G4 audit input file")
    try:
        content = read_json(G4_CONTENT)
        blueprint = read_json(G4_BLUEPRINT)
        handoff = read_json(G4_SOURCE_HANDOFF)
        support = read_json(G4_REVIEWED_SUPPORT)
        skills = {row["id"] for row in read_json(G4_SKILLS)["skills"]}
        families = {row["id"]: row for row in read_json(G4_FAMILIES)["families"]}
        source = G4_CONTRACTS.read_text(encoding="utf-8-sig")
    except (OSError, KeyError, ValueError, TypeError):
        return g4_audit_failure("invalid G4 audit input JSON")
    content_codes = [x.get("LessonCode") for x in content.get("Lessons", [])]
    blueprint_codes = [x.get("LessonCode") for x in blueprint.get("Lessons", [])]
    mappings = handoff.get("lessonMappings", [])
    source_codes = [x.get("code") for x in mappings]
    if (len(content_codes) != 132 or len(set(content_codes)) != 132 or
        blueprint_codes != content_codes or source_codes != content_codes or
        any(x.get("ordinal") != i or x.get("stageABC") != "READY_FOR_STAGE_D"
            or not x.get("sourceLocator") or
            x.get("sourcePdfSha256") != handoff.get("studentBooks", {}).get(x.get("sourcePdf"))
            for i, x in enumerate(mappings, 1))):
        return g4_audit_failure("G4 catalogue, handoff mapping or source hashes mismatch")
    pattern = re.compile(
        r'byLesson\["(PED:UAE-MOE-MATH:L4:COMMON:\d{2}:\d{2})"\]\s*'
        r'=\s*new LessonPracticeContract\(\s*"([^"]+)",\s*'
        r'"([^"]+)",\s*"([^"]+)",\s*\[([^\]]+)\],', re.S)
    rows = pattern.findall(source)
    if len(rows) != 132 or {r[0] for r in rows} != set(content_codes):
        return g4_audit_failure("G4 Practice contracts count/code mismatch")
    reviewed = {r["lessonCode"]: r for r in support.get("lessons", [])}
    for code, declared_code, skill, mechanic, raw_families in rows:
        if code != declared_code or not code.startswith(G4_PREFIX) or skill not in skills or not mechanic:
            return g4_audit_failure("G4 Practice code, skill or mechanic mismatch")
        family_ids = re.findall(r'"([^"]+)"', raw_families)
        if not family_ids:
            return g4_audit_failure("G4 Practice family list empty")
        declaration_start = source.find('byLesson["' + code + '"]')
        declaration_end = source.find(';', declaration_start)
        declaration = source[declaration_start:declaration_end + 1]
        extra = re.search(r'SkillIds\s*=\s*\[([^\]]+)\]', declaration)
        declared_skills = {skill}
        if extra:
            declared_skills.update(re.findall(r'"([^"]+)"', extra.group(1)))
        if not declared_skills <= skills:
            return g4_audit_failure("G4 referenced extra skill absent from registry")
        for family_id in family_ids:
            family = families.get(family_id)
            if family is None or family.get("lessonPracticeRouting") is not True:
                return g4_audit_failure("G4 family missing or route flag disabled")
            family_skill = family.get("skillId")
            if family_skill not in declared_skills:
                return g4_audit_failure("G4 family skill not declared on exact contract")
            if family_skill != skill:
                review = reviewed.get(code)
                if not (review and review.get("primarySkillId") == skill and
                        family_id in review.get("supportedFamilyIds", []) and
                        family_skill in review.get("declaredSkills", []) and
                        review.get("sourceLocator") and review.get("mathematicalRationale")):
                    return g4_audit_failure("G4 cross-skill family reuse missing reviewed evidence")
    return set(content_codes)



def owner_approved_g6_declared_practice() -> dict[str, str]:
    """Validate a scope-locked first-party mapping, NOT textbook-source parity.

    This establishes 128 owner-approved academic skill targets with a registered
    generator/verifier contract. Independent HTTPS/Practice/RTL gates must
    still pass before the final release can be certified.
    """
    inputs = (G6_CONTENT, G6_BLUEPRINT, G6_SOURCE_INDEX, G6_APPROVAL,
              G4_CONTRACTS, G4_FAMILIES, G4_SKILLS)
    if not all(p.exists() for p in inputs):
        return {}
    try:
        def canon(p: Path) -> str:
            doc = read_json(p)
            return hashlib.sha256(json.dumps(
                doc, ensure_ascii=False, sort_keys=True,
                separators=(",", ":")).encode("utf-8")).hexdigest()

        a = read_json(G6_APPROVAL)
        content = read_json(G6_CONTENT)
        blueprint = read_json(G6_BLUEPRINT)
        index = read_json(G6_SOURCE_INDEX)
        skills = {x["id"] for x in read_json(G4_SKILLS)["skills"]}
        families = {x["id"]: x for x in read_json(G4_FAMILIES)["families"]}
        contracts = G4_CONTRACTS.read_text(encoding="utf-8-sig")
        ccodes = [x["LessonCode"] for x in content["Lessons"]]
        bcodes = [x["LessonCode"] for x in blueprint["Lessons"]]
        if not (len(ccodes) == len(bcodes) == 128
                and len(set(ccodes)) == 128
                and ccodes == bcodes
                and all(x.startswith(G6_PREFIX) for x in ccodes)
                and a.get("academicApprovalAuthority") == "PLATFORM_OWNER"
                and a.get("productionApproval") is True
                and a.get("legacyEnglish59RetirementOwnerApproved") is True
                and a.get("grade") == 6
                and a.get("scopeIndexedLessons") == 128
                and a.get("sourceEditionIdentityClaim") == "NONE"
                and a.get("contentPackSha256") == canon(G6_CONTENT)
                and a.get("blueprintSha256") == canon(G6_BLUEPRINT)
                and a.get("sourceIndexSha256") == canon(G6_SOURCE_INDEX)
                and content.get("AcademicLanguage") == "ar"
                and content.get("Status") == "Published"
                and blueprint.get("LogicalLevel") == 6
                and blueprint.get("Pathway") == "General"
                and len(index["sourceTocLessons"]) == 128
                and all(not x.get("OutcomeCodes") and
                        not x.get("OfficialReferenceCode")
                        for x in content["Lessons"])):
            return {}
        declaration = re.compile(
            r'byLesson\["(PED:UAE-MOE-MATH:L6:GENERAL:[^"]+)"\]\s*'
            r'=\s*new LessonPracticeContract\(\s*"([^"]+)",\s*'
            r'"([^"]+)",\s*"([^"]+)",\s*\[([^\]]+)\]', re.S)
        rows = declaration.findall(contracts)
        if len(rows) != 128:
            return {}
        mapped: dict[str, str] = {}
        for code, declared, skill, mechanic, family_list in rows:
            family_ids = re.findall(r'"([^"]+)"', family_list)
            if (code != declared or code not in ccodes or
                    code in mapped or skill not in skills or
                    not mechanic or not family_ids or
                    any(family not in families or
                        families[family].get("lessonPracticeRouting") is not True
                        for family in family_ids)):
                return {}
            mapped[code] = skill
        return mapped if set(mapped) == set(ccodes) else {}
    except (OSError, TypeError, ValueError, KeyError, json.JSONDecodeError):
        return {}


def owner_approved_g7_declared_practice() -> dict[str, str]:
    """Verify 78 owner-approved Arabic G7 contracts against *actual* skills,
    registered lesson-routable families and first-party source-scope metadata.

    Like G6, this is NOT certification of a 2026-2027 source-book edition or
    exercise-by-exercise equivalence. Never suppress an unrelated mapping gap.
    """
    inputs = (G7_CONTENT, G7_BLUEPRINT, G7_SOURCE_INDEX, G7_APPROVAL,
              G4_CONTRACTS, G4_FAMILIES, G4_SKILLS)
    if not all(p.is_file() for p in inputs):
        return {}
    try:
        content = read_json(G7_CONTENT)
        blueprint = read_json(G7_BLUEPRINT)
        index = read_json(G7_SOURCE_INDEX)
        approval = read_json(G7_APPROVAL)
        skills = {row["id"] for row in read_json(G4_SKILLS)["skills"]}
        families = {row["id"]: row for row in read_json(G4_FAMILIES)["families"]}
        contracts = G4_CONTRACTS.read_text(encoding="utf-8-sig")
        ccodes = [row["LessonCode"] for row in content["Lessons"]]
        bcodes = [row["LessonCode"] for row in blueprint["Lessons"]]
        source_lessons = [
            lesson for unit in index["units"] for lesson in unit["lessons"]
        ]
        snapshot = index.get("SourceSnapshotId")
        if not (
            len(ccodes) == len(bcodes) == len(source_lessons) == 78
            and len(set(ccodes)) == 78
            and ccodes == bcodes
            and all(code.startswith(G7_PREFIX) for code in ccodes)
            and content.get("PackCode") == "UAE-MOE-MATH"
            and content.get("AcademicLanguage") == "ar"
            and content.get("Status") == "Published"
            and blueprint.get("LogicalLevel") == 7
            and blueprint.get("Pathway") == "General"
            and len(index["units"]) == 11
            and index.get("sourceLessonCount") == 78
            and index.get("originalAnnualTocLessonCount") == 73
            and index.get("supplementalEditionLessonCount") == 5
            and isinstance(snapshot, str) and bool(snapshot)
            and content.get("SourceSnapshotId") == snapshot
            and blueprint.get("SourceSnapshotId") == snapshot
            and all(
                row.get("stageABCStatus") == "READY_FOR_STAGE_D" and
                isinstance(row.get("sourceStudentBookSha256"), str) and
                len(row["sourceStudentBookSha256"]) == 64
                for row in source_lessons
            )
            and approval.get("ownerAcademicApproval") is True
            and approval.get("ownerPermissionToProceedToReleaseGates") is True
            and approval.get("ownerFirstPartyAuthorshipRepresentation") is True
            and approval.get("grade") == 7
            and approval.get("pathway") == "General"
            and approval.get("sourceEditionIdentityClaim") == "NONE"
            and approval.get("originalPublisherElementParity") == "NOT_INDEPENDENTLY_VERIFIED"
            and approval.get("publisherArtworkOrVerbatimTextReuseLicensed") is False
            and all(not row.get("OutcomeCodes") and
                    not row.get("OfficialReferenceCode")
                    for row in content["Lessons"])
        ):
            return {}

        declaration = re.compile(
            r'byLesson\["(PED:UAE-MOE-MATH:L7:GENERAL:[^"]+)"\]\s*'
            r'=\s*new LessonPracticeContract\(\s*"([^"]+)",\s*'
            r'"([^"]+)",\s*"([^"]+)",\s*\[([^\]]+)\]', re.S)
        rows = declaration.findall(contracts)
        if len(rows) != 78:
            return {}
        mapped: dict[str, str] = {}
        for code, declared, skill, mechanic, families_text in rows:
            ids = re.findall(r'"([^"]+)"', families_text)
            if (code != declared or code not in ccodes or
                code in mapped or skill not in skills or
                not mechanic or not ids or
                any(fid not in families or
                    families[fid].get("lessonPracticeRouting") is not True
                    for fid in ids)):
                return {}
            mapped[code] = skill
        return mapped if set(mapped) == set(ccodes) else {}
    except (OSError, TypeError, ValueError, KeyError, json.JSONDecodeError):
        return {}



def owner_approved_g11_declared_practice() -> dict[str, str]:
    """Exact 130-lesson Unified Arabic first-party scope, not publisher parity.

    Like G7, verify real source provenance, owner permission and each exact
    Practice declaration. G11 uses the multi-skill JSON projection rather
    than G7's hand-written C# contracts; mirror its actual fail-closed checks.
    """
    folder = ROOT / "artifacts/curriculum-delivery/UAE-MOE-MATH/G11"
    prefix = "PED:UAE-MOE-MATH:L11:UNIFIED:"
    try:
        index = read_json(folder / "source-index.json")
        progress = read_json(folder / "full-grade-progress.json")
        inventory = read_json(folder / "source-inventory.json")
        approval = read_json(folder / "grade11-owner-academic-approval.json")
        content = read_json(CONTENT_DIR / "uae-g11-unified-ar-v2.lesson-content-pack.json")
        blueprint = read_json(ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g11-unified-ar-v2.lesson-blueprint.json")
        registry = read_json(G4_FAMILIES)["families"]
        families = {row["id"]: row for row in registry}
        skills = {row["id"] for row in read_json(SKILL_REGISTRY)["skills"]}
        all_mappings = read_json(LESSON_MAPPINGS)["mappings"]
        mappings = [row for row in all_mappings if row.get("lessonCode", "").startswith("PED:UAE-MOE-MATH:L11:")]
        sources = index["lessons"]
        progress_rows = progress["lessons"]
        lessons = content["Lessons"]
        blue = blueprint["Lessons"]
        expected = [row["lessonCode"] for row in sources]
        snapshot = index["sourceSnapshotId"]
        source_hashes = {b["sha256"].lower() for b in inventory["books"]
                         if b.get("language") == "ar" and re.fullmatch(r"[a-fA-F0-9]{64}", b["sha256"])}
        unit_sizes = [6,10,9,7,5,4,7,7,7,5,6,8,8,6,5,9,7,6,8]
        expected_ids = [f"{prefix}{unit:02}:{lesson:02}"
                        for unit, count in enumerate(unit_sizes, 1)
                        for lesson in range(1, count+1)]
        if not (
            expected == expected_ids
            and [row["ordinal"] for row in sources] == list(range(1,131))
            and index["canonicalLessons"] == progress["canonicalLessons"] == 130
            and index["canonicalUnits"] == progress["canonicalUnits"] == len(blueprint["Units"]) == 19
            and progress["readyForStageD"] == 130
            and isinstance(snapshot, str) and bool(snapshot)
            and snapshot == progress["sourceSnapshotId"] == inventory["sourceSnapshotId"]
            and len(source_hashes) == 13
            and [row["lessonCode"] for row in progress_rows] == expected
            and [row["LessonCode"] for row in blue] == expected
            and [row["LessonCode"] for row in lessons] == expected
            and len(mappings) == 130
            and {row["lessonCode"] for row in mappings} == set(expected)
            and content.get("PackCode") == blueprint.get("PackCode") == "UAE-MOE-MATH"
            and content.get("AcademicLanguage") == "ar"
            and content.get("Status") == "Published"
            and content.get("VersionCode") == blueprint.get("VersionCode")
            and blueprint.get("LogicalLevel") == 11 and blueprint.get("Pathway") == "Unified"
            and approval.get("grade") == 11 and approval.get("pathway") == "Unified"
            and approval.get("academicLanguage") == "ar"
            and approval.get("ownerAcademicApproval") is True
            and approval.get("ownerPermissionToProceedToReleaseGates") is True
            and approval.get("ownerFirstPartyAuthorshipRepresentation") is True
            and approval.get("contentPublicationMetadataApproved") is True
            and approval.get("sourceEditionIdentityClaim") == "NONE"
            and approval.get("originalPublisherElementParity") == "NOT_INDEPENDENTLY_VERIFIED"
            and approval.get("publisherArtworkOrVerbatimTextReuseLicensed") is False
            and approval.get("publisherBookReferenceOnly") is True
            and approval.get("internalSourceProvenanceRetained") is True
        ):
            return {}
        for source, status, row, lesson in zip(sources, progress_rows, blue, lessons):
            checkpoint = read_json(folder / f"lesson-{source['ordinal']:03}-stage-a-c-checkpoint.json")
            translations = lesson["Translations"]
            if not (
                status.get("status") == checkpoint.get("status") == "READY_FOR_STAGE_D"
                and checkpoint.get("lessonCode") == source["lessonCode"]
                and row.get("Title") == source["titleAr"]
                and len(translations) == 1 and translations[0].get("CultureCode") == "ar"
                and translations[0].get("Title") == source["titleAr"]
                and lesson.get("SourceSha256", "").lower() in source_hashes
                and lesson.get("SourceLocator")
                and not lesson.get("OutcomeCodes") and not lesson.get("OfficialReferenceCode")
                and not row.get("OutcomeCodes") and not row.get("OfficialReferenceCode")
            ):
                return {}
        mapped: dict[str, str] = {}
        for row in mappings:
            code = row["lessonCode"]
            primary = row["primarySkills"]
            declared = set(primary) | set(row.get("secondarySkills", []))
            allowed = row["allowedQuestionFamilies"]
            if not (
                code not in mapped
                and row.get("sourceType") == "UAEGrade11UnifiedLocalArabicFirstParty"
                and row.get("practiceReadiness") == "READY_VERIFIED"
                and primary and declared <= skills
                and allowed and len(allowed) == len(set(allowed))
                and not row.get("officialOutcomeMapped") and not row.get("officialOutcomeCodes")
                and row.get("evidence")
                and all(fid in families and families[fid].get("lessonPracticeRouting") is True
                        and families[fid].get("verificationPolicy")
                        and families[fid].get("skillId") in declared for fid in allowed)
            ):
                return {}
            mapped[code] = primary[0]
        return mapped if set(mapped) == set(expected) else {}
    except (OSError, KeyError, TypeError, ValueError, AttributeError):
        return {}


def owner_approved_g8_declared_practice() -> dict[str, str]:
    """Check all G8 General owner-approved first-party C# Practice declarations.

    Only exact 76 lesson codes and 76 registered, routable generation-family
    sets may bypass generic Supporting-rule discovery. This is NOT evidence
    of textbook exercise parity; the real runtime/HTTPS tests remain mandatory.
    """
    inputs = (G8_CONTENT, G8_BLUEPRINT, G8_APPROVAL, G8_CONTRACTS,
              G4_FAMILIES, G4_SKILLS)
    if not all(p.is_file() for p in inputs):
        return {}
    try:
        content, blueprint, approval = (read_json(p) for p in (
            G8_CONTENT, G8_BLUEPRINT, G8_APPROVAL))
        skills = {row["id"] for row in read_json(G4_SKILLS)["skills"]}
        families = {row["id"]: row for row in read_json(G4_FAMILIES)["families"]}
        declared = G8_CONTRACTS.read_text(encoding="utf-8-sig")
        ccodes = [row["LessonCode"] for row in content["Lessons"]]
        bcodes = [row["LessonCode"] for row in blueprint["Lessons"]]
        if not (
            ccodes == bcodes and len(ccodes) == len(set(ccodes)) == 76
            and all(code.startswith(G8_PREFIX) for code in ccodes)
            and not any(":12:05:" in code for code in ccodes)
            and len(blueprint["Units"]) == 12
            and content.get("PackCode") == blueprint.get("PackCode") == "UAE-MOE-MATH"
            and content.get("VersionCode") == blueprint.get("VersionCode") == "MOE-2026-2027-T1"
            and content.get("AcademicLanguage") == "ar"
            and content.get("Status") == "Published"
            and blueprint.get("LogicalLevel") == approval.get("grade") == 8
            and blueprint.get("Pathway") == approval.get("pathway") == "General"
            and approval.get("ownerAcademicApproval") is True
            and approval.get("ownerPermissionToProceedToReleaseGates") is True
            and approval.get("ownerFirstPartyAuthorshipRepresentation") is True
            and approval.get("sourceEditionIdentityClaim") == "NONE"
            and approval.get("originalPublisherElementParity") == "NOT_INDEPENDENTLY_VERIFIED"
            and approval.get("publisherArtworkOrVerbatimTextReuseLicensed") is False
        ):
            return {}
        declaration = re.compile(
            r'byLesson\["(PED:UAE-MOE-MATH:L8:GENERAL:[^"]+)"\]\s*'
            r'=\s*new LessonPracticeContract\(\s*"([^"]+)",\s*'
            r'"([^"]+)",\s*"([^"]+)",\s*\[([^\]]+)\]', re.S)
        rows = declaration.findall(declared)
        if len(rows) != 76:
            return {}
        mapped: dict[str, str] = {}
        for code, declared_code, skill, mechanic, family_text in rows:
            family_ids = re.findall(r'"([^"]+)"', family_text)
            if (code != declared_code or code not in ccodes or
                code in mapped or not mechanic or
                skill not in skills or not family_ids or
                any(f not in families or
                    families[f].get("lessonPracticeRouting") is not True
                    for f in family_ids)):
                return {}
            mapped[code] = skill
        return mapped if set(mapped) == set(ccodes) else {}
    except (KeyError, TypeError, OSError, ValueError, json.JSONDecodeError):
        return {}




def owner_approved_g9_declared_practice() -> tuple[dict[str, str], set[str]]:
    """Validate the *exact* first-party G9 General 80-digital/2-teacher scope.

    Only C# lesson contracts with registered mathematical skills and routable
    registered families qualify. This is not official textbook literal parity
    or proof that a token-gated contract is already enabled in production.
    The same-SHA four-role authenticated G9 CI and scoped 0-to-82 PostgreSQL
    release rehearsal remain independent mandatory publication gates.
    """
    inputs = (G9_CONTENT, G9_BLUEPRINT, G9_APPROVAL,
              G4_CONTRACTS, G4_FAMILIES, G4_SKILLS)
    if not all(p.is_file() for p in inputs):
        return {}, set()
    try:
        content, blueprint, approval = (
            read_json(p) for p in (G9_CONTENT, G9_BLUEPRINT, G9_APPROVAL))
        skills = {row["id"] for row in read_json(G4_SKILLS)["skills"]}
        families = {
            row["id"]: row for row in read_json(G4_FAMILIES)["families"]
        }
        source = G4_CONTRACTS.read_text(encoding="utf-8-sig")
        content_codes = [row["LessonCode"] for row in content["Lessons"]]
        blueprint_codes = [row["LessonCode"] for row in blueprint["Lessons"]]
        if not (
            content_codes == blueprint_codes
            and len(content_codes) == len(set(content_codes)) == 82
            and all(code.startswith(G9_PREFIX) for code in content_codes)
            and content.get("PackCode") == blueprint.get("PackCode") == "UAE-MOE-MATH"
            and content.get("VersionCode") == blueprint.get("VersionCode") == "MOE-2026-2027-T1"
            and content.get("AcademicLanguage") == "ar"
            and content.get("Status") == "Published"
            and blueprint.get("LogicalLevel") == approval.get("grade") == 9
            and blueprint.get("Pathway") == approval.get("pathway") == "General"
            and len(blueprint.get("Units", [])) == 13
            and approval.get("ownerApprovedLessons") == 82
            and approval.get("ownerAcademicApprovalRecorded") is True
            and approval.get("ownerPermissionToProceedToReleaseGates") is True
            and approval.get("academicFirstPartyScopeApproved") is True
            and approval.get("originalPublisherElementParity") == "NOT_INDEPENDENTLY_VERIFIED"
            and approval.get("sourceLiteralParityClaim") == "UNKNOWN"
            and approval.get("publisherArtworkOrVerbatimTextReuseLicensed") is False
        ):
            return {}, set()

        declaration = re.compile(
            r'byLesson\["(PED:UAE-MOE-MATH:L9:GENERAL:[^"]+)"\]\s*'
            r'=\s*new LessonPracticeContract\(\s*"([^"]+)",\s*'
            r'"([^"]+)",\s*"([^"]+)",\s*\[([^\]]+)\]', re.S)
        rows = declaration.findall(source)
        mapped: dict[str, str] = {}
        if len(rows) != 80:
            return {}, set()
        for code, declared_code, skill, mechanic, family_text in rows:
            family_ids = re.findall(r'"([^"]+)"', family_text)
            if (code != declared_code or code not in content_codes
                    or code in mapped or skill not in skills or
                    not mechanic or not family_ids or
                    len(family_ids) != len(set(family_ids)) or
                    any(f not in families or
                        families[f].get("lessonPracticeRouting") is not True
                        for f in family_ids)):
                return {}, set()
            mapped[code] = skill

        teacher_only: set[str] = set()
        for ordinal in (80, 81):
            checkpoint = read_json(
                G9_CHECKPOINT_DIR / f"lesson-{ordinal}-stage-a-c-checkpoint.json")
            stage_c = checkpoint.get("stageC") or {}
            stage_b = checkpoint.get("stageB") or {}
            code = checkpoint.get("lessonCode")
            if (code != content_codes[ordinal - 1]
                    or checkpoint.get("closed") is not True
                    or code in mapped
                    or stage_c.get("practiceFamilies") != []
                    or "TEACHER_REVIEW_ONLY" not in str(stage_c.get("status") or "")
                    or not stage_c.get("teacherReviewRequiredFor")
                    or stage_b.get("coolDownQuestions", 0) < 1
                    or stage_b.get("coolDownGraded") is not False):
                return {}, set()
            teacher_only.add(code)

        if set(mapped) | teacher_only != set(content_codes) or len(teacher_only) != 2:
            return {}, set()
        return mapped, teacher_only
    except (KeyError, TypeError, OSError, ValueError, json.JSONDecodeError):
        return {}, set()


def separately_certified_g12_practice() -> set[str]:
    """The owner-authored advanced 73-lesson course uses a dedicated C#
    LessonPracticeContractRegistry, real authenticated HTTP practice tests,
    and instructor-scored evidence, NOT the generic Supporting exact rule
    catalogue. Keep the zero-blind-spot rule for every other curriculum.
    """
    if not G12_STAGE_D_LEDGER.exists():
        return set()
    ledger = read_json(G12_STAGE_D_LEDGER)
    if (ledger.get("dVerifiedCount") != 73 or
        ledger.get("practiceVerifiedLessonCount") != 73 or
        ledger.get("teacherGradebookVerifiedLessonCount") != 73 or
        ledger.get("lastAuthenticatedE2EStatus") != "PASS_ALL_73"):
        return set()
    lessons = ledger.get("lessonResults") or []
    if len(lessons) != 73:
        return set()
    codes = {row.get("lessonCode") for row in lessons if
             row.get("dStatus") == "D_VERIFIED" and
             str(row.get("lessonCode") or "").startswith(G12_ADVANCED_PREFIX) and
             row.get("authenticatedE2E") == "PASS" and
             row.get("integrationTests") == "PASS" and
             row.get("unitTests") == "PASS"}
    return codes if len(codes) == 73 else set()


STOPWORDS = {
    "a", "an", "and", "apply", "build", "by", "for", "from", "idea", "in",
    "of", "on", "reason", "the", "to", "using", "with", "within", "work",
}

FIELD_WEIGHTS = {
    "title": "titlePattern",
    "keyConcepts": "keyConceptPattern",
    "explanation": "explanationPattern",
    "workedExamples": "workedExamplePattern",
    "solutions": "solutionPattern",
    "summary": "summaryPattern",
}


@dataclass(frozen=True)
class CompiledRule:
    rule_id: str
    skill_id: str
    requires_title: bool
    title_patterns: tuple[re.Pattern[str], ...]
    content_patterns: tuple[re.Pattern[str], ...]
    negative_patterns: tuple[re.Pattern[str], ...]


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


def load_skill_ids() -> set[str]:
    doc = read_json(SKILL_REGISTRY)
    return {
        str(row.get("id") or "").strip()
        for row in doc.get("skills") or []
        if isinstance(row, dict) and str(row.get("id") or "").strip()
    }


def load_existing_mappings() -> dict[str, dict[str, Any]]:
    doc = read_json(LESSON_MAPPINGS)
    result: dict[str, dict[str, Any]] = {}
    for row in doc.get("mappings") or []:
        if not isinstance(row, dict):
            continue
        code = str(row.get("lessonCode") or "").strip()
        if code:
            result[code] = row
    return result


def compile_patterns(values: Any, context: str, errors: list[str]) -> tuple[re.Pattern[str], ...]:
    result: list[re.Pattern[str]] = []
    for raw in clean_list(values):
        try:
            result.append(re.compile(raw, re.IGNORECASE | re.DOTALL))
        except re.error as ex:
            errors.append(f"Invalid regex in {context}: {raw!r}: {ex}")
    return tuple(result)


def load_rules(skill_ids: set[str]) -> tuple[list[CompiledRule], dict[str, int], list[str]]:
    doc = read_json(RULES_FILE)
    errors: list[str] = []
    scoring = doc.get("scoring") or {}
    required_scores = {
        "titlePattern": 8,
        "keyConceptPattern": 4,
        "explanationPattern": 3,
        "workedExamplePattern": 3,
        "solutionPattern": 2,
        "summaryPattern": 2,
        "negativePattern": -8,
        "highConfidenceMinimum": 10,
        "reviewMinimum": 6,
        "minimumWinnerGap": 3,
    }
    scores: dict[str, int] = {}
    for key, fallback in required_scores.items():
        try:
            scores[key] = int(scoring.get(key, fallback))
        except (TypeError, ValueError):
            errors.append(f"Invalid scoring value for {key}.")
            scores[key] = fallback

    seen_rule_ids: set[str] = set()
    compiled: list[CompiledRule] = []
    for row in doc.get("rules") or []:
        if not isinstance(row, dict):
            continue
        rule_id = str(row.get("id") or "").strip()
        skill_id = str(row.get("skillId") or "").strip()
        if not rule_id:
            errors.append("A resolution rule has no id.")
            continue
        if rule_id in seen_rule_ids:
            errors.append(f"Duplicate resolution rule id: {rule_id}")
            continue
        seen_rule_ids.add(rule_id)
        if skill_id not in skill_ids:
            errors.append(f"Resolution rule {rule_id} references unknown SkillId {skill_id!r}.")

        compiled.append(
            CompiledRule(
                rule_id=rule_id,
                skill_id=skill_id,
                requires_title=bool(row.get("requiresTitleMatchForHighConfidence", True)),
                title_patterns=compile_patterns(row.get("titlePatterns"), f"{rule_id}.titlePatterns", errors),
                content_patterns=compile_patterns(row.get("contentPatterns"), f"{rule_id}.contentPatterns", errors),
                negative_patterns=compile_patterns(row.get("negativePatterns"), f"{rule_id}.negativePatterns", errors),
            )
        )
    return compiled, scores, errors


def any_match(patterns: Iterable[re.Pattern[str]], text: str) -> list[str]:
    hits: list[str] = []
    for pattern in patterns:
        if pattern.search(text):
            hits.append(pattern.pattern)
    return hits


def evidence_text(lesson: dict[str, Any]) -> dict[str, str]:
    translation = choose_translation(lesson)
    lesson_title = normalize_space(
        get_case(translation, "Title", "title", default="")
        or get_case(lesson, "Title", "title", default="")
    )
    return {
        "title": lesson_title,
        "keyConcepts": normalize_space(get_case(
            translation,
            "KeyConceptsAndRules",
            "keyConceptsAndRules",
            default="",
        )),
        "explanation": normalize_space(get_case(translation, "Explanation", "explanation", default="")),
        "workedExamples": normalize_space(get_case(translation, "WorkedExamples", "workedExamples", default="")),
        "solutions": normalize_space(get_case(
            translation,
            "StepByStepSolutions",
            "stepByStepSolutions",
            default="",
        )),
        "summary": normalize_space(get_case(translation, "QuickSummary", "quickSummary", default="")),
    }


def short_signal(text: str, limit: int = 220) -> str:
    text = normalize_space(text)
    return text if len(text) <= limit else text[: limit - 1].rstrip() + "â€¦"


def score_rule(
    rule: CompiledRule,
    fields: dict[str, str],
    scores: dict[str, int],
) -> dict[str, Any] | None:
    evidence: list[dict[str, Any]] = []
    score = 0

    title_hits = any_match(rule.title_patterns, fields["title"])
    if title_hits:
        score += scores["titlePattern"]
        evidence.append({
            "type": "LessonTitle",
            "weight": scores["titlePattern"],
            "ruleId": rule.rule_id,
            "patterns": title_hits,
            "signal": short_signal(fields["title"]),
        })

    for field_name in ("keyConcepts", "explanation", "workedExamples", "solutions", "summary"):
        hits = any_match(rule.content_patterns, fields[field_name])
        if not hits:
            continue
        weight_key = FIELD_WEIGHTS[field_name]
        weight = scores[weight_key]
        score += weight
        evidence.append({
            "type": field_name,
            "weight": weight,
            "ruleId": rule.rule_id,
            "patterns": hits,
            "signal": short_signal(fields[field_name]),
        })

    combined = "\n".join(fields.values())
    negative_hits = any_match(rule.negative_patterns, combined)
    if negative_hits:
        score += scores["negativePattern"]
        evidence.append({
            "type": "NegativeEvidence",
            "weight": scores["negativePattern"],
            "ruleId": rule.rule_id,
            "patterns": negative_hits,
            "signal": "Negative discriminator matched.",
        })

    if score <= 0 and not title_hits:
        return None

    return {
        "skillId": rule.skill_id,
        "ruleId": rule.rule_id,
        "score": score,
        "titleMatched": bool(title_hits),
        "requiresTitleMatchForHighConfidence": rule.requires_title,
        "negativeHitCount": len(negative_hits),
        "evidence": evidence,
    }


def classify_candidates(candidates: list[dict[str, Any]], scores: dict[str, int]) -> tuple[str, list[str]]:
    if not candidates:
        return "ONTOLOGY_GAP", ["No current exact-skill rule produced a positive candidate."]

    ordered = sorted(candidates, key=lambda row: (-int(row["score"]), str(row["skillId"])))
    top = ordered[0]
    runner_score = int(ordered[1]["score"]) if len(ordered) > 1 else -10_000
    winner_gap = int(top["score"]) - runner_score

    title_requirement_met = (not top["requiresTitleMatchForHighConfidence"]) or bool(top["titleMatched"])
    if (
        int(top["score"]) >= scores["highConfidenceMinimum"]
        and title_requirement_met
        and int(top["negativeHitCount"]) == 0
        and winner_gap >= scores["minimumWinnerGap"]
    ):
        return "HIGH_CONFIDENCE_CANDIDATE", [
            f"Top candidate exceeds the high-confidence threshold with winner gap {winner_gap}."
        ]

    if len(ordered) > 1 and winner_gap < scores["minimumWinnerGap"]:
        return "AMBIGUOUS", [
            f"Top two candidates are separated by only {winner_gap} point(s)."
        ]

    if int(top["negativeHitCount"]) > 0:
        return "REVIEW_REQUIRED", ["Top candidate also matched negative discriminator evidence."]

    if int(top["score"]) >= scores["reviewMinimum"]:
        return "REVIEW_REQUIRED", ["Candidate evidence exists but is insufficient for automatic promotion."]

    return "ONTOLOGY_GAP", ["Signals are below the minimum review threshold."]


def unresolved_terms(title: str) -> list[str]:
    words = [
        word
        for word in re.findall(r"[a-z][a-z0-9'-]+", title.lower())
        if len(word) >= 3 and word not in STOPWORDS
    ]
    terms = list(words)
    terms.extend(" ".join(words[i : i + 2]) for i in range(len(words) - 1))
    return terms


def audit() -> dict[str, Any]:
    skill_ids = load_skill_ids()
    mappings = load_existing_mappings()
    supporting_mappings, unmatched_supporting, supporting_rule_errors = (
        load_supporting_rule_mappings(CONTENT_DIR)
    )
    official_mappings, official_rule_errors = (
        load_reviewed_official_rule_mappings(CONTENT_DIR)
    )
    rules, scores, rule_errors = load_rules(skill_ids)
    g6_owner_skills = owner_approved_g6_declared_practice()
    g7_owner_skills = owner_approved_g7_declared_practice()
    g8_owner_skills = owner_approved_g8_declared_practice()
    g9_owner_skills, g9_teacher_only = owner_approved_g9_declared_practice()
    if len(g9_owner_skills) != 80 or len(g9_teacher_only) != 2:
        # An independently witnessed first-party Stage D is not permission to
        # disregard 80 registered digital skill/family mappings.
        raise ValueError("G9 first-party digital and teacher-only scope is not registry-complete")
    owner_declared_skills = {**g6_owner_skills, **g7_owner_skills,
                             **g8_owner_skills, **g9_owner_skills}

    summary = Counter()
    by_pack: dict[str, Counter] = defaultdict(Counter)
    unresolved_term_counter: Counter[str] = Counter()
    rows: list[dict[str, Any]] = []
    seen_lessons: set[str] = set()
    blockers: list[str] = (
        list(rule_errors)
        + list(supporting_rule_errors)
        + list(official_rule_errors)
    )

    for path in sorted(CONTENT_DIR.glob("*.lesson-content-pack.json")):
        doc = read_json(path)
        pack_code = str(get_case(doc, "PackCode", "packCode", default="") or "").strip()
        lessons = get_case(doc, "Lessons", "lessons", default=[])
        if not isinstance(lessons, list):
            continue

        for lesson in lessons:
            if not isinstance(lesson, dict):
                continue
            code = str(get_case(lesson, "LessonCode", "lessonCode", default="") or "").strip()
            if not code:
                continue
            if code in seen_lessons:
                continue
            seen_lessons.add(code)

            outcomes = clean_list(get_case(lesson, "OutcomeCodes", "outcomeCodes", default=[]))
            official_reference = str(
                get_case(
                    lesson,
                    "OfficialReferenceCode",
                    "officialReferenceCode",
                    default="",
                )
                or ""
            ).strip()
            source_type = (
                "OfficialMapped"
                if outcomes or official_reference
                else "PedagogicalUnmapped"
            )
            fields = evidence_text(lesson)
            existing = mappings.get(code)
            supporting_mapping = supporting_mappings.get(code)
            official_mapping = official_mappings.get(code)

            summary["lessonCount"] += 1
            summary[source_type] += 1
            by_pack[pack_code]["lessonCount"] += 1
            by_pack[pack_code][source_type] += 1

            if existing:
                status = "EXISTING_VERIFIED_MAPPING"
                candidates = [{
                    "skillId": skill,
                    "score": None,
                    "titleMatched": None,
                    "evidence": existing.get("evidence") or [],
                } for skill in clean_list(existing.get("primarySkills"))]
                diagnostics = ["Existing explicit lesson-skill mapping takes precedence over candidate resolution."]
            elif official_mapping:
                status = "EXISTING_VERIFIED_MAPPING"
                official_source = str(
                    official_mapping.get("sourceType")
                    or "OfficialReviewedRule"
                )
                official_rule_ids = clean_list(
                    official_mapping.get("officialPracticeRuleIds")
                )
                if not official_rule_ids:
                    single_rule = str(
                        official_mapping.get("officialPracticeRuleId")
                        or ""
                    ).strip()
                    official_rule_ids = [single_rule] if single_rule else []
                candidates = [{
                    "skillId": skill,
                    "score": None,
                    "titleMatched": (
                        official_source != "OfficialOutcomeRule"
                    ),
                    "evidence": [{
                        "type": official_source,
                        "ruleIds": official_rule_ids,
                        "signal": (
                            outcomes
                            if official_source == "OfficialOutcomeRule"
                            else fields["title"]
                        ),
                    }],
                } for skill in clean_list(official_mapping.get("primarySkills"))]
                diagnostics = [
                    (
                        "Every official OutcomeCode resolves through the reviewed official Practice rule registry."
                        if official_source == "OfficialOutcomeRule"
                        else "Reviewed official lesson evidence supplies an approved exact Practice mapping."
                    )
                ]
            elif code in owner_declared_skills:
                status = "OWNER_APPROVED_FIRST_PARTY_DECLARED_MAPPING"
                candidates = [{
                    "skillId": owner_declared_skills[code],
                    "score": None,
                    "titleMatched": True,
                    "evidence": [{
                        "type": (
                            "OwnerApprovedGrade8ExistingEngineScopedPracticeContract"
                            if code in g8_owner_skills
                            else "OwnerApprovedGrade7ExactPracticeContract"
                            if code in g7_owner_skills
                            else "OwnerApprovedGrade6ExactPracticeContract"
                        ),
                        "signal": fields["title"],
                    }],
                }]
                diagnostics = [
                    "Owner-approved first-party Arabic learning objective; exact C# Practice contract and registered families independently checked. Not an official outcome or book-parity claim."
                ]
            elif supporting_mapping:
                status = "EXISTING_VERIFIED_MAPPING"
                candidates = [{
                    "skillId": skill,
                    "score": None,
                    "titleMatched": True,
                    "evidence": [{
                        "type": "ReviewedSupportingRule",
                        "ruleId": supporting_mapping.get("supportingPracticeRuleId"),
                        "signal": fields["title"],
                    }],
                } for skill in clean_list(supporting_mapping.get("primarySkills"))]
                diagnostics = [
                    "Reviewed Supporting Practice target rule supplies an approved exact lesson-skill mapping."
                ]
            else:
                candidates = [
                    candidate
                    for rule in rules
                    if (candidate := score_rule(rule, fields, scores)) is not None
                ]
                candidates.sort(key=lambda row: (-int(row["score"]), str(row["skillId"])))
                status, diagnostics = classify_candidates(candidates, scores)

            summary[status] += 1
            by_pack[pack_code][status] += 1

            if status in {"ONTOLOGY_GAP", "AMBIGUOUS", "REVIEW_REQUIRED"}:
                unresolved_term_counter.update(unresolved_terms(fields["title"]))

            rows.append({
                "lessonCode": code,
                "packCode": pack_code,
                "sourceType": source_type,
                "outcomeCodes": outcomes,
                "title": fields["title"],
                "status": status,
                 "approvedMapping": bool(existing or supporting_mapping or official_mapping or code in owner_declared_skills),
                "supportingPracticeRuleId": None if not supporting_mapping else supporting_mapping.get("supportingPracticeRuleId"),
                "officialPracticeRuleId": None if not official_mapping else official_mapping.get("officialPracticeRuleId"),
                "diagnostics": diagnostics,
                "candidates": candidates[:5],
            })

    # The separate G12 owner-authorized Precalculus sequence is already
    # independently bound to 73 real C# Practice contracts and certified by
    # 73 HTTPS student journeys, 146 persisted attempts and 73 teacher rubrics.
    # An additional generic Supporting rule would overwrite those reviewed
    # course-specific families; preserve dedicated contract authority instead.
    certified_advanced = separately_certified_g12_practice()
    certified_grade4 = separately_certified_g4_practice()
    g6_seen = {code for code in seen_lessons if code.startswith(G6_PREFIX)}
    if g6_seen and g6_seen != set(g6_owner_skills):
        blockers.append("G6 128 owner-approved first-party exact Practice contracts not fully bound to canonical skills/families")
    g7_seen = {code for code in seen_lessons if code.startswith(G7_PREFIX)}
    if g7_seen and g7_seen != set(g7_owner_skills):
        blockers.append("G7 78 owner-approved first-party exact Practice contracts not fully bound to canonical skills/families")
    g8_seen = {code for code in seen_lessons if code.startswith(G8_PREFIX)}
    if g8_seen and g8_seen != set(g8_owner_skills):
        blockers.append("G8 76 owner-approved first-party lesson Practice contracts missing or unregistered")
    g4_seen = {c for c in seen_lessons if c.startswith(G4_PREFIX)}
    if g4_seen and certified_grade4 != g4_seen:
        blockers.append("G4 132 source-specific exact Practice contracts missing, altered or unverified")
    g12_seen = {c for c in seen_lessons if c.startswith(G12_ADVANCED_PREFIX)}
    if g12_seen and certified_advanced != g12_seen:
        blockers.append("G12 advanced source-specific Practice contract proof missing or incomplete")

    # A complete Supporting rollout is intentionally fail-closed: every
    # outcome-unmapped canonical lesson must be covered by either an explicit
    # mapping or a reviewed Supporting target rule.
    covered_by_non_supporting_mapping = set(mappings) | set(official_mappings)
    unmatched_after_explicit = [
        row for row in unmatched_supporting
        if row["lessonCode"] not in covered_by_non_supporting_mapping
        and row["lessonCode"] not in certified_advanced
        and row["lessonCode"] not in certified_grade4
        and row["lessonCode"] not in owner_declared_skills
    ]
    blockers.extend(
        f"Supporting Practice target rule missing for {row['lessonCode']}: {row['title']}"
        for row in unmatched_after_explicit
    )

    mapped_targets_missing = sorted(set(mappings) - seen_lessons)
    blockers.extend(
        f"Existing mapping target is absent from canonical lesson content: {code}"
        for code in mapped_targets_missing
    )

    high_confidence_pedagogical = sum(
        1
        for row in rows
        if row["sourceType"] == "PedagogicalUnmapped"
        and row["status"] == "HIGH_CONFIDENCE_CANDIDATE"
    )
    unresolved_pedagogical = sum(
        1
        for row in rows
        if row["sourceType"] == "PedagogicalUnmapped"
        and row["status"] in {"ONTOLOGY_GAP", "AMBIGUOUS", "REVIEW_REQUIRED"}
    )

    summary["grade12IndependentExactPracticeContracts"] = len(certified_advanced)
    summary["grade4IndependentExactPracticeContracts"] = len(certified_grade4)
    summary["grade6OwnerApprovedFirstPartyDeclaredPracticeMappings"] = len(g6_owner_skills)
    summary["grade7OwnerApprovedFirstPartyDeclaredPracticeMappings"] = len(g7_owner_skills)
    summary["grade8OwnerApprovedFirstPartyDeclaredPracticeMappings"] = len(g8_owner_skills)
    summary["ruleCount"] = len(rules)
    summary["skillRegistryCount"] = len(skill_ids)
    summary["blockerCount"] = len(blockers)
    summary["highConfidencePedagogicalCandidateCount"] = high_confidence_pedagogical
    summary["unresolvedPedagogicalCount"] = unresolved_pedagogical

    return {
        "schemaVersion": 1,
        "audit": "Edulytics deterministic lesson-skill candidate resolution audit",
        "authority": (
            "Candidate-only. HIGH_CONFIDENCE_CANDIDATE is not a production mapping and does not "
            "upgrade generation capability without LessonSkillProfile promotion and capability validation."
        ),
        "scoring": scores,
        "summary": dict(summary),
        "blockers": blockers,
        "supportingRuleUnmatched": unmatched_after_explicit,
        "topUnresolvedTerms": [
            {"term": term, "count": count}
            for term, count in unresolved_term_counter.most_common(100)
        ],
        "byPack": {
            pack: dict(counter)
            for pack, counter in sorted(by_pack.items())
        },
        "lessons": rows,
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
    if report["blockers"]:
        print(json.dumps({
            "blockers": report["blockers"],
            "supportingRuleUnmatched": report["supportingRuleUnmatched"],
        }, ensure_ascii=False, indent=2))
    if args.strict and report["summary"]["blockerCount"]:
        return 2
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
