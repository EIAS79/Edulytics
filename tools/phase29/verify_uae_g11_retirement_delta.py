#!/usr/bin/env python3
"""Owner-directed UAE Grade 11 retirement only; preserve every unrelated node."""
import hashlib
import json
import subprocess
from pathlib import Path

BASE = "5f249a9b3b27e8f2991ede798b56e7245d195a44"
PREFIX = "PED:UAE-MOE-MATH:L11:"
CORE_PACK = "src/Edulytics.Core/Curriculum/Packs/uae-moe-math.curriculum-pack.json"
CONTENT_PATHS = tuple(f"src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g11-{track}-t1-ogl-v1.lesson-content-pack.json" for track in ("general", "advanced"))
BLUEPRINT_PATHS = tuple(f"src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g11-{track}-t1-ogl-v1.lesson-blueprint.json" for track in ("general", "advanced"))
MANIFEST_PATHS = tuple(f"docs/curriculum/UAE_G11_{track.upper()}_OFFICIAL_MANIFEST.json" for track in ("general", "advanced"))
NEW_CONTENT = "src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g11-unified-ar-v2.lesson-content-pack.json"
NEW_BLUEPRINT = "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g11-unified-ar-v2.lesson-blueprint.json"
UNIT_COUNTS = (6, 10, 9, 7, 5, 4, 7, 7, 7, 5, 6, 8, 8, 6, 5, 9, 7, 6, 8)

def verify_unified_candidate(root, retired):
    """The new exact Arabic index is not a revival of retired English IDs."""
    present = ((root / NEW_CONTENT).is_file(), (root / NEW_BLUEPRINT).is_file())
    if not any(present):
        return set()
    if not all(present):
        raise ValueError("asymmetric G11 unified canonical/blueprint resources")
    content = json.loads((root / NEW_CONTENT).read_text(encoding="utf-8-sig"))
    blueprint = json.loads((root / NEW_BLUEPRINT).read_text(encoding="utf-8-sig"))
    expected = [(f"{PREFIX}UNIFIED:{u:02}:{n:02}", u, n)
                for u, count in enumerate(UNIT_COUNTS, 1)
                for n in range(1, count + 1)]
    codes = [code for code, _, _ in expected]
    if not (len(codes) == len(set(codes)) == 130 and set(codes).isdisjoint(retired)
            and content["PackCode"] == blueprint["PackCode"] == "UAE-MOE-MATH"
            and content["VersionCode"] == blueprint["VersionCode"]
            and content["AcademicLanguage"] == "ar"
            and content["CurriculumTranslationRequired"] is False
            and blueprint["LogicalLevel"] == 11 and blueprint["Pathway"] == "Unified"
            and [(u["Number"], u["LessonCount"], u["SortOrder"]) for u in blueprint["Units"]]
                == [(u, n, u) for u, n in enumerate(UNIT_COUNTS, 1)]
            and [l["LessonCode"] for l in content["Lessons"]] == codes
            and [(l["LessonCode"], l["UnitNumber"], l["LessonNumber"]) for l in blueprint["Lessons"]] == expected
            and [l["SortOrder"] for l in blueprint["Lessons"]] == list(range(1, 131))
            and all([t["CultureCode"] for t in l["Translations"]] == ["ar"]
                    for l in content["Lessons"])
            and all(l["Translations"][0]["Title"] == b["Title"]
                    for l, b in zip(content["Lessons"], blueprint["Lessons"]))):
        raise ValueError("G11 unified candidate must preserve exact 130/19 Arabic identities")
    return set(codes)


def target(node):
    return (node["LogicalLevelFrom"] == node["LogicalLevelTo"] == 11 and node["Kind"] in ("Reference", "SourceCatalog", "Lesson", "Unit", "TermScope"))

def digest(codes):
    return hashlib.sha256("\n".join(sorted(codes)).encode()).hexdigest()

def verify(root):
    root = Path(root)
    def baseline(path):
        return json.loads(subprocess.check_output(["git", "show", f"{BASE}:{path}"], cwd=root).decode("utf-8-sig"))
    def current(path):
        return json.loads((root / path).read_text(encoding="utf-8-sig"))
    if any((root / p).exists() for p in CONTENT_PATHS + BLUEPRINT_PATHS + MANIFEST_PATHS):
        raise ValueError("retired UAE Grade11 active resource reintroduced")
    identities = set()
    for track, cp, bp, count in zip(("GENERAL", "ADVANCED"), CONTENT_PATHS, BLUEPRINT_PATHS, (49, 74)):
        content, blueprint = baseline(cp), baseline(bp)
        codes = {x["LessonCode"] for x in content["Lessons"]}
        if not (content["PackCode"] == blueprint["PackCode"] == "UAE-MOE-MATH" and len(codes) == len(content["Lessons"]) == len(blueprint["Lessons"]) == count and codes == {x["LessonCode"] for x in blueprint["Lessons"]} and all(c.startswith(PREFIX + track + ":") for c in codes)):
            raise ValueError("unexpected historical G11 identities")
        identities.update(codes)
    if len(identities) != 123 or digest(identities) != "d058eb29f085df8de09ebb46ba6404696fc44388c0bd96afd6e8f1282b5305e3":
        raise ValueError("exact G11 identity digest mismatch")
    before, after = baseline(CORE_PACK), current(CORE_PACK)
    removed = [n for n in before["Nodes"] if target(n)]
    if not (len(removed) == 129 and sum(n["Kind"] == "Reference" and n["IsOfficial"] for n in removed) == 123 and sum(n["Kind"] == "SourceCatalog" for n in removed) == 6 and digest(n["Code"] for n in removed) == "3931c8676aedc61e28b209bb594bd1b1c0a6b021abd6635c5ed05417c808ba66"):
        raise ValueError("exact G11 source-node scope mismatch")
    expected = dict(before)
    expected["Nodes"] = [n for n in before["Nodes"] if not target(n)]
    expected["NodeCount"] = 1105
    expected["OfficialNodeCount"] = 1057
    expected["ContentDigest"] = hashlib.sha256(("EDULYTICS-UAE-G11-RETIREMENT-V1\n" + before["ContentDigest"] + "\n" + "\n".join(sorted(n["Code"] for n in removed))).encode()).hexdigest()
    if after != expected or any(target(n) for n in after["Nodes"]):
        raise ValueError("G11 retirement modified unrelated source nodes/metadata")
    unified = verify_unified_candidate(root, identities)
    for directory, suffix in (("LessonContent/Packs", ".lesson-content-pack.json"), ("LessonBlueprints/Packs", ".lesson-blueprint.json")):
        for path in (root / "src/Edulytics.Core/Curriculum" / directory).glob("*" + suffix):
            doc = json.loads(path.read_text(encoding="utf-8-sig"))
            allowed = unified if path.relative_to(root).as_posix() in (NEW_CONTENT, NEW_BLUEPRINT) else set()
            found = [str(x.get("LessonCode", "")) for x in doc.get("Lessons", [])
                     if str(x.get("LessonCode", "")).startswith(PREFIX)]
            if set(found) != allowed or len(found) != len(allowed) or set(found) & identities:
                raise ValueError(f"retired, duplicate or unapproved G11 identity in {path}")
    return {"oldContentPaths": CONTENT_PATHS, "oldBlueprintPaths": BLUEPRINT_PATHS, "corePackPath": CORE_PACK, "removedLessons": 123, "removedNodes": 129, "unifiedCandidateCount": len(unified)}

if __name__ == "__main__":
    print("UAE_G11_EXACT_RETIREMENT_PASS", verify(Path(__file__).resolve().parents[2]))
