#!/usr/bin/env python3
"""D.1/D.4 exact source-term metadata reconciliation; not semantic parity.

Only use the recorded PDF identity and term established by the approved A-C V2
source list and historical exact source locators. G4/G5/G6 remain unverified
supplementary physical terms. The M2 edition remains UNKNOWN.
"""
import argparse
from collections import Counter
import copy
import hashlib
import json
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parents[2]
BASE = "65f765097c73c27769f12a6bf8d4db3b79fdd5e8"
DIR = Path("artifacts/curriculum-delivery/UAE-MOE-MATH/G11")
INVENTORY = DIR / "source-inventory.json"
REPORT = DIR / "grade11-stage-d-source-term-reconciliation.json"
TERMS = {"G1":"T1", "G2":"T2", "G3":"T3", "M1":"T1", "M2":"T2",
         "M3":"T3", "M4":"T1", "T1":"T1", "T2":"T2", "T3":"T3"}


def read_old(path):
    return json.loads(subprocess.check_output(
        ["git","show",BASE+":"+path.as_posix()],cwd=ROOT).decode("utf-8-sig"))


def read_current(path):
    return json.loads((ROOT/path).read_text(encoding="utf-8-sig"))


def write(path, data):
    (ROOT/path).write_text(json.dumps(data, ensure_ascii=False, indent=2)+"\n", encoding="utf-8")


def digest(data):
    return hashlib.sha256(json.dumps(data,ensure_ascii=False,sort_keys=True,
        separators=(",",":")).encode("utf-8")).hexdigest()


def transform(data, books):
    out = copy.deepcopy(data)
    counts, unresolved = Counter(), Counter()

    def exact(loc):
        b = loc.get("book")
        h = loc.get("sourcePdfSha256", loc.get("sha256"))
        pg = loc.get("physicalPage")
        return (b in TERMS and b in books and h == books[b]["sha256"]
                and type(pg) is int and 1 <= pg <= books[b]["pdfPages"])

    def walk(obj):
        if isinstance(obj, dict):
            if obj.get("sourceTerm") == "NOT_STATED_IN_INVENTORY":
                loc = obj.get("sourceLocation")
                if isinstance(loc, dict) and exact(loc):
                    b = loc["book"]
                    obj["sourceTerm"] = TERMS[b]
                    counts["row:"+b] += 1
                else:
                    unresolved["row:"+str(loc.get("book") if isinstance(loc,dict) else None)] += 1
            if obj.get("book") in TERMS and "physicalPage" in obj:
                if exact(obj):
                    b = obj["book"]
                    if obj.get("term") is None:
                        obj["term"] = TERMS[b]
                        counts["locator:"+b] += 1
                    elif obj["term"] != TERMS[b]:
                        raise ValueError("Contradictory previously recorded term "+b)
                else:
                    unresolved["unproven_locator:"+str(obj["book"])] += 1
            for value in obj.values():
                walk(value)
        elif isinstance(obj, list):
            for value in obj:
                walk(value)
    walk(out)
    # Do not change any original approval, denominator, or parity value.
    for field in ("sourceElementDenominatorVerified","visibleSourceActionDenominatorReconciled",
                  "sourceParityPercent","remainingGaps","sourceSnapshotId"):
        assert data.get(field) == out.get(field)
    return out, counts, unresolved


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--apply", action="store_true")
    args = parser.parse_args()
    old_inventory = read_old(INVENTORY)
    inventory = copy.deepcopy(old_inventory)
    books = {r["id"]:r for r in old_inventory["books"]}
    assert len(books) == 13 and set(TERMS).issubset(books)
    assert books["M2"]["edition"] == "UNKNOWN"
    for r in inventory["books"]:
        if r["id"] in TERMS:
            assert r.get("term") in (None,TERMS[r["id"]])
            r["term"] = TERMS[r["id"]]
    docs = []
    total, unresolved = Counter(), Counter()
    for ordinal in range(1,131):
        path = DIR / f"lesson-{ordinal:03}-source-elements.json"
        old = read_old(path)
        new, counts, remains = transform(old, books)
        total.update(counts)
        unresolved.update(remains)
        if args.apply:
            assert read_current(path) == old, "Unexpected input changes: "+str(path)
            if new != old:
                write(path,new)
        else:
            assert read_current(path) == new, "Metadata scope or values drift: "+str(path)
        if new != old:
            docs.append({"lessonOrdinal":ordinal,"path":path.as_posix(),
                "oldSemanticJsonSha256":digest(old),"newSemanticJsonSha256":digest(new),
                "changes":dict(sorted(counts.items()))})
    if args.apply:
        assert read_current(INVENTORY) == old_inventory
        write(INVENTORY,inventory)
    else:
        assert read_current(INVENTORY) == inventory
    evidence = {"schemaVersion":1,"baseSha":BASE,"scope":"D1_D4_SOURCE_TERM_METADATA_ONLY",
        "basis":"Approved A-C V2 section 2 source list and prior exact hash-matched term locators; not a new source selection.",
        "termByBook":TERMS,"inventoryOldSemanticJsonSha256":digest(old_inventory),
        "inventoryNewSemanticJsonSha256":digest(inventory),
        "sourceSnapshotId":inventory["sourceSnapshotId"],"affectedLessons":len(docs),
        "changedRowTerms":sum(v for k,v in total.items() if k.startswith("row:")),
        "addedLocatorTerms":sum(v for k,v in total.items() if k.startswith("locator:")),
        "changeCounts":dict(sorted(total.items())),
        "unresolved":dict(sorted(unresolved.items())),
        "unchangedSourceEditionUnknown":"M2",
        "unverifiedSupplementaryPhysicalTerms":["G4","G5","G6"],
        "sourceDenominatorChanged":False,"semanticParityChanged":False,
        "runtimeOrReleaseAcceptance":False,"lessons":docs}
    if args.apply:
        write(REPORT,evidence)
    else:
        assert read_current(REPORT) == evidence
    print(json.dumps({k:v for k,v in evidence.items() if k!="lessons"},ensure_ascii=True,indent=2))
    print("G11_EXACT_SOURCE_TERM_METADATA_ONLY_VERIFIED; NO_SOURCE_PARITY_OR_RELEASE_ACCEPTANCE")


if __name__ == "__main__":
    main()
