#!/usr/bin/env python3
"""D.1 Arabic pathway guard. Synthetic PostgreSQL only; no release acceptance."""
import hashlib
import html
import json
import os
import re
import urllib.error
import urllib.parse
import uuid
from pathlib import Path
from uae_g11_stage_d_runtime import (
    ROOT, OUT, PACK, BASE, UUID, required_environment, load_catalogue,
    verify_enrollment, login_actor, get_page, sql, ROLES, assert_arabic_sections,
)

MARKER = "G11_D1_TEST_ENGLISH_FALLBACK_SENTINEL"

def quote(value):
    return "'" + str(value).replace("'", "''") + "'"

def denied(session, path):
    try:
        get_page(session, path)
    except urllib.error.HTTPError as error:
        assert error.code == 404, (path, error.code)
        assert MARKER not in error.read().decode("utf-8", errors="replace")
        return error.code
    raise AssertionError("Missing-Arabic lesson was exposed: " + path)

def main():
    required_environment()
    assert os.environ.get("EDULYTICS_G11_CI_RELEASE_REHEARSAL") == "DERIVED_TEST_FIXTURE_ONLY"
    assert os.environ.get("EDULYTICS_G11_D1_GUARD") == "DISPOSABLE_MISSING_ARABIC"
    assert os.environ.get("Edulytics__LessonContent__ReadFromJson") == "false"
    for key in ("ConnectionStrings__DefaultConnection", "ConnectionStrings__MigrationConnection",
                "EDULYTICS_CLEAN_DATABASE_CONNECTION"):
        fields = dict(part.strip().split("=", 1) for part in os.environ[key].split(";") if part.strip())
        assert fields.get("Host") == "127.0.0.1" and fields.get("Database") == "edulytics_clean_ci"
    manifest = json.loads((OUT / "fixture-manifest.json").read_text(encoding="utf-8"))
    assert manifest["sourceSha"] == os.environ["GITHUB_SHA"] and not manifest["releaseAcceptance"]
    for entry in manifest["inputs"]:
        assert hashlib.sha256((ROOT / entry["path"]).read_bytes()).hexdigest() == entry["fixtureSha256"]
    report = {"candidateSha":os.environ["GITHUB_SHA"], "mode":"DERIVED_TEST_FIXTURE_DB_READER",
              "releaseAcceptance":False, "productionWritten":False, "guard":"RUNNING", "checks":[]}
    def record(label, **data):
        report["checks"].append({"check":label,**data})
        (OUT / "d1-arabic-guard.json").write_text(json.dumps(report,indent=2)+"\n",encoding="utf-8")
    try:
        status, rows = load_catalogue()
        assert status == "Published" and len(rows) == 130
        verify_enrollment()
        record("EXACT_CATALOGUE_AND_ENROLLMENT",lessons=130,units=19)
        translations = {x["LessonCode"]:next(t for t in x["Translations"] if t["CultureCode"]=="ar")
                        for x in json.loads(PACK.read_text(encoding="utf-8-sig"))["Lessons"]}
        # Two lessons, one negative target and one positive control. Only
        # explicitly inserted test translations are subsequently removed.
        fields=("Title","Explanation","KeyConceptsAndRules","WorkedExamples","StepByStepSolutions","CommonMistakes","QuickSummary")
        target, control = rows[:2]
        inserted = {}
        for row in (target,control):
            assert re.fullmatch(UUID,row["id"])
            cid = sql('SELECT "Id"::text FROM "CurriculumLessonContents" WHERE "LessonNodeId"='+quote(row["id"])+'::uuid AND "Status"=3;')
            assert re.fullmatch(UUID,cid)
            assert sql('SELECT count(*) FROM "CurriculumLessonContentTranslations" WHERE "CurriculumLessonContentId"='+quote(cid)+'::uuid;')=="0"
            for culture,values in (("ar",[translations[row["code"]][k] for k in fields]),
                                   ("en",[MARKER]*len(fields))):
                rid=str(uuid.uuid4())
                cols=['Id','CurriculumLessonContentId','CultureCode',*fields,'CreatedAtUtc','UpdatedAtUtc','RowVersion']
                vals=[quote(rid)+'::uuid',quote(cid)+'::uuid',quote(culture),*[quote(v) for v in values],
                      'CURRENT_TIMESTAMP','CURRENT_TIMESTAMP',"decode('01020304','hex')"]
                sql('INSERT INTO "CurriculumLessonContentTranslations" ('+','.join('"'+c+'"' for c in cols)+') VALUES ('+','.join(vals)+');')
                inserted[row["code"],culture]=rid
        student=login_actor(ROLES[0][0],ROLES[0][1])
        teacher=login_actor(ROLES[1][0],ROLES[1][1])
        def paths(row):
            return ((student,"/student/learning/lesson/"+row["id"]),
                    (teacher,"/lesson-content/"+row["id"]))
        failures=[]
        def attempt(label, row, path, culture, operation):
            try:
                status=operation()
                record(label,lessonCode=row["code"],path=path,culture=culture,status=status)
            except Exception as error:
                item={"check":label,"lessonCode":row["code"],"path":path,"culture":culture,
                      "errorType":type(error).__name__}
                if isinstance(error, urllib.error.HTTPError):
                    item["httpStatus"]=error.code
                failures.append(item)
                record(label+"_FAIL",**{k:v for k,v in item.items() if k!="check"})
                print("G11_D1_PROBE_FAILURE",json.dumps(item),flush=True)
        def positive(row):
            for session,path in paths(row):
                for culture in ("ar","en"):
                    def read_positive():
                        page=html.unescape(get_page(session,path+"?culture="+culture))
                        assert row["title"] in page and MARKER not in page, path
                        assert_arabic_sections(page,row["title"])
                        if session is teacher:
                            assert "/css/lesson-youtube-studio.css" in page
                        return 200
                    attempt("ARABIC_POSITIVE",row,path,culture,read_positive)
        positive(target)
        positive(control)
        rid=inserted[target["code"],"ar"]
        assert sql('DELETE FROM "CurriculumLessonContentTranslations" WHERE "Id"='+quote(rid)+'::uuid AND "CultureCode"=\'ar\' RETURNING "Id"::text;').splitlines()[0]==rid
        enid=inserted[target["code"],"en"]
        assert sql('SELECT "Title" FROM "CurriculumLessonContentTranslations" WHERE "Id"='+quote(enid)+'::uuid;')==MARKER
        for session,path in paths(target):
            for culture in ("ar","en"):
                attempt("MISSING_ARABIC_DENIED",target,path,culture,
                        lambda:denied(session,path+"?culture="+culture))
                # Real JSON endpoint must fail before invoking video discovery.
                attempt("MISSING_ARABIC_API_DENIED",target,path+"/youtube",culture,
                        lambda:denied(session,path+"/youtube?culture="+culture))
        positive(control)
        assert len([r for r in report["checks"] if r["check"]=="MISSING_ARABIC_DENIED"])==4
        assert len([r for r in report["checks"] if r["check"]=="MISSING_ARABIC_API_DENIED"])==4
        assert len([r for r in report["checks"] if r["check"]=="ARABIC_POSITIVE"])==12
        assert not failures, failures
        report["guard"]="PASS"
        print("G11_D1_ARABIC_GUARD_PASS 4 HTML denials, 4 API denials, 12 positive controls; DB reader fixture only",flush=True)
    except Exception as error:
        report["guard"]="FAIL"
        report["failureType"]=type(error).__name__
        raise
    finally:
        (OUT / "d1-arabic-guard.json").write_text(json.dumps(report,indent=2)+"\n",encoding="utf-8")

if __name__=="__main__":
    main()
