#!/usr/bin/env python3
"""Materialize a disposable, uncommitted G11 positive-runtime fixture.

This is NOT a source or release approval. The production candidate remains Draft.
No runtime authorization rules, source evidence, math content, or other grades
are changed. Only the two registry inputs of an isolated CI build are staged.
"""
import hashlib
import json
import os
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parents[2]
PACK = ROOT / "src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g11-unified-ar-v2.lesson-content-pack.json"
MAPPING = ROOT / "src/Edulytics.Core/Mathematics/Curriculum/lesson-skill-mappings.v1.json"
BLUEPRINT = ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g11-unified-ar-v2.lesson-blueprint.json"
OUT = Path("/tmp/uae-g11-stage-d-runtime")
PREFIX = "PED:UAE-MOE-MATH:L11:UNIFIED:"
PENDING = {"PREPARED_STAGE_D_NOT_RUN", "STAGE_C_AUTHORED_PENDING_STAGE_D",
           "STAGE_C_AUTHORED_PENDING_D", "STAGE_C_IN_PROGRESS"}


def require_disposable():
    expected = {"GITHUB_ACTIONS":"true", "RUNNER_OS":"Linux",
                "EDULYTICS_CI_REHEARSAL":"true",
                "EDULYTICS_CI_REHEARSAL_PROGRAMME":"UAE-G11",
                "EDULYTICS_CLEAN_DATABASE_NAME":"edulytics_clean_ci",
                "ASPNETCORE_ENVIRONMENT":"Staging",
                "EDULYTICS_G11_CI_RELEASE_REHEARSAL":"DERIVED_TEST_FIXTURE_ONLY",
                "GITHUB_REF":"refs/heads/feat/uae-g11-stage-d-targeted"}
    for key, value in expected.items():
        if os.environ.get(key) != value:
            raise RuntimeError("Not the disposable G11 diagnostic environment: " + key)
    if ROOT != Path(os.environ["GITHUB_WORKSPACE"]).resolve():
        raise RuntimeError("G11 diagnostic checkout mismatch")
    for key in ("ConnectionStrings__DefaultConnection", "ConnectionStrings__MigrationConnection",
                "EDULYTICS_CLEAN_DATABASE_CONNECTION"):
        fields = dict(tuple(part.strip().split("=", 1)) for part in os.environ[key].split(";") if part.strip())
        if fields.get("Host") != "127.0.0.1" or fields.get("Database") != "edulytics_clean_ci":
            raise RuntimeError("Non-disposable database: " + key)
        if set(fields) - {"Host","Port","Database","Username","Password","SSL Mode"}:
            raise RuntimeError("Unexpected connection fields: " + key)
    sha = subprocess.check_output(["git","rev-parse","HEAD"], cwd=ROOT, text=True).strip()
    if sha != os.environ["GITHUB_SHA"]:
        raise RuntimeError("G11 fixture source SHA mismatch")
    if subprocess.check_output(["git","status","--porcelain"], cwd=ROOT, text=True).strip():
        raise RuntimeError("G11 fixture requires an unchanged checkout")
    return sha


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def write(path, data):
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def main():
    source_sha = require_disposable()
    pack, mappings, blueprint = read(PACK), read(MAPPING), read(BLUEPRINT)
    codes = {row["LessonCode"] for row in blueprint["Lessons"]}
    if (blueprint["LogicalLevel"], blueprint["Pathway"], len(blueprint["Units"]), len(codes)) != (11, "Unified", 19, 130):
        raise RuntimeError("Unexpected exact G11 catalogue")
    if pack["Status"] != "Draft" or pack["AcademicLanguage"] != "ar":
        raise RuntimeError("Fixture expects the unpublished Arabic source")
    if len(pack["Lessons"]) != 130 or {x["LessonCode"] for x in pack["Lessons"]} != codes:
        raise RuntimeError("Content identities differ from blueprint")
    rows = [r for r in mappings["mappings"] if r["lessonCode"].startswith(PREFIX)]
    if len(rows) != 130 or {r["lessonCode"] for r in rows} != codes:
        raise RuntimeError("Candidate mapping identity drift")
    if any(r["sourceType"] != "UAEGrade11UnifiedLocalArabicFirstParty"
           or r["practiceReadiness"] not in PENDING for r in rows):
        raise RuntimeError("Unexpected G11 mapping state")
    previous = {str(p.relative_to(ROOT)): sha(p) for p in (PACK, MAPPING)}
    original_states = {r["lessonCode"]: r["practiceReadiness"] for r in rows}
    # These are fixture input states, not a certification of the authored
    # content or eligible skill denominator. Never commit these generated files.
    pack["Status"] = "Published"
    pack["ReviewedBy"] = "CI_FIXTURE_ONLY_NOT_HUMAN_REVIEW"
    pack["ReviewEvidence"] = "Disposable positive runtime fixture only; no release or source acceptance."
    for row in rows:
        if row.get("allowedQuestionFamilies"):
            row["practiceReadiness"] = "READY_VERIFIED"
    write(PACK, pack)
    write(MAPPING, mappings)
    changed = set(subprocess.check_output(["git","diff","--name-only"], cwd=ROOT, text=True).splitlines())
    if changed != set(previous):
        raise RuntimeError("Unexpected fixture input paths")
    OUT.mkdir(parents=True, exist_ok=True)
    manifest = {"sourceSha":source_sha, "mode":"DERIVED_TEST_FIXTURE_ONLY",
                "sourceParity":"UNKNOWN", "releaseAcceptance":False,
                "originalReadiness":original_states,
                "declaredDigitalCandidateLessons":sum(bool(r.get("allowedQuestionFamilies")) for r in rows),
                "inputs":[{"path":str(p.relative_to(ROOT)), "originalSha256":previous[str(p.relative_to(ROOT))],
                           "fixtureSha256":sha(p)} for p in (PACK, MAPPING)]}
    write(OUT / "fixture-manifest.json", manifest)
    print("G11_DERIVED_TEST_FIXTURE_CREATED", source_sha,
          manifest["declaredDigitalCandidateLessons"], "NO_RELEASE_ACCEPTANCE", flush=True)


if __name__ == "__main__":
    main()
