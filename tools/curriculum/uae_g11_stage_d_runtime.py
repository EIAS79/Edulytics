#!/usr/bin/env python3
"""D.3 runtime diagnostic for the actual UAE G11 candidate, local disposable CI only.
Draft denial is evidence of publication isolation, never positive Arabic E2E.
No source, academic, Practice, assessment, or release acceptance inferred.
"""
import hashlib
import html
import json
import os
from pathlib import Path
import re
import sys
import urllib.error
import urllib.request

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "phase29"))
from g5_stage_d_authenticated_https import BASE, UUID, get_page, login_actor, sql

ROOT = Path(__file__).resolve().parents[2]
PACK = ROOT / "src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g11-unified-ar-v2.lesson-content-pack.json"
BLUEPRINT = ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g11-unified-ar-v2.lesson-blueprint.json"
OUT = Path("/tmp/uae-g11-stage-d-runtime")
PREFIX = "PED:UAE-MOE-MATH:L11:UNIFIED:"
STUDENT = "uae-secondary.student.primary@edulytiks.com"
ROLES = (
    (STUDENT, "Student"),
    ("uae-secondary.teacher.secondary@edulytiks.com", "Teacher"),
    ("uae-secondary.supervisor@edulytiks.com", "SubjectSupervisor"),
    ("uae-secondary.admin@edulytiks.com", "SchoolAdmin"),
)

def required_environment():
    for key, expected in {
        "GITHUB_ACTIONS": "true", "EDULYTICS_CI_REHEARSAL": "true",
        "EDULYTICS_CI_REHEARSAL_PROGRAMME": "UAE-G11",
        "EDULYTICS_CLEAN_DATABASE_NAME": "edulytics_clean_ci",
        "ASPNETCORE_ENVIRONMENT": "Staging",
    }.items():
        if os.environ.get(key) != expected:
            raise RuntimeError("G11 diagnostic refuses non-disposable environment: " + key)
    assert BASE == "https://localhost:5052"

def load_catalogue():
    pack = json.loads(PACK.read_text(encoding="utf-8-sig"))
    blueprint = json.loads(BLUEPRINT.read_text(encoding="utf-8-sig"))
    assert pack["AcademicLanguage"] == "ar"
    assert blueprint["LogicalLevel"] == 11 and blueprint["Pathway"] == "Unified"
    assert len(blueprint["Units"]) == 19
    ordered = sorted(blueprint["Lessons"], key=lambda row: row["SortOrder"])
    titles = {row["LessonCode"]: next(t["Title"] for t in row["Translations"]
              if t["CultureCode"] == "ar") for row in pack["Lessons"]}
    assert len(ordered) == len(titles) == 130
    assert [row["SortOrder"] for row in ordered] == list(range(1, 131))
    assert {row["LessonCode"] for row in ordered} == set(titles)
    rows = json.loads(sql("""SELECT COALESCE(json_agg(json_build_object(
        'code', p."Code", 'id', p."Id"::text, 'title', p."Title",
        'pathway', p."Pathway", 'status', c."Status")), '[]')
        FROM "CurriculumPedagogicalLessons" p
        LEFT JOIN "CurriculumLessonContents" c ON c."LessonNodeId"=p."Id"
        WHERE p."Code" LIKE 'PED:UAE-MOE-MATH:L11:%';"""))
    assert len(rows) == 130 and len({row["id"] for row in rows}) == 130
    by_code = {row["code"]: row for row in rows}
    assert set(by_code) == set(titles)
    expected_status = {"Draft": 1, "Verified": 2, "Published": 3}[pack["Status"]]
    result = []
    for lesson in ordered:
        code = lesson["LessonCode"]
        row = by_code[code]
        assert code.startswith(PREFIX)
        assert row["pathway"] == "Unified" and row["status"] == expected_status
        assert row["title"] == titles[code] == lesson["Title"]
        assert re.fullmatch(UUID, row["id"])
        result.append(row)
    return pack["Status"], result

def verify_enrollment():
    result = sql("""SELECT a."CurriculumLogicalLevel"::text||'|'||
        COALESCE(a."CurriculumPathway",'')||'|'||COALESCE(s."DefaultCulture",'')
        FROM "StudentEnrollments" e
        JOIN "StudentProfiles" p ON p."Id"=e."StudentProfileId"
        JOIN "AspNetUsers" u ON u."Id"=p."UserId"
        JOIN "ClassGroups" c ON c."Id"=e."ClassGroupId"
        JOIN "SchoolCurriculumAdoptions" a ON a."Id"=c."CurriculumAdoptionId"
        JOIN "Schools" s ON s."Id"=c."SchoolId"
        WHERE u."Email"='uae-secondary.student.primary@edulytiks.com'
        AND s."SchoolCode"='REHEARSAL-AE-SECONDARY';""")
    assert result == "11|Unified|ar", "G11 exact enrollment not established"

def denial(opener, path):
    try:
        get_page(opener, path)
    except urllib.error.HTTPError as error:
        return error.code in (403, 404)
    return False

def assert_arabic_sections(page, title):
    assert title in page
    assert re.search(r"[\u0600-\u06ff]", page)
    for section in ("explanation", "concepts", "examples", "steps", "mistakes", "summary"):
        assert "lesson-learning-section--" + section in page, section
    for marker in ("Concept model", "Instructional diagram"):
        assert marker not in page

def render_all(student, rows, report):
    from playwright.sync_api import sync_playwright
    cookies = []
    for handler in student.handlers:
        if isinstance(handler, urllib.request.HTTPCookieProcessor):
            cookies = [{"name": c.name, "value": c.value, "url": BASE,
                        "httpOnly": c.has_nonstandard_attr("HttpOnly"),
                        "secure": bool(c.secure)} for c in handler.cookiejar]
    assert cookies
    with sync_playwright() as pw:
        browser = pw.chromium.launch(headless=True)
        try:
            for width, height in ((1280, 900), (390, 844)):
                context = browser.new_context(viewport={"width": width, "height": height},
                    locale="ar-AE", ignore_https_errors=True, reduced_motion="reduce")
                context.add_cookies(cookies)
                page = context.new_page()
                try:
                    for ordinal, row in enumerate(rows, 1):
                        record = {"ordinal": ordinal, "lessonCode": row["code"],
                                  "width": width, "status": "FAIL"}
                        try:
                            response = page.goto(BASE + "/student/learning/lesson/" +
                                row["id"] + "?culture=ar", wait_until="domcontentloaded",
                                timeout=60000)
                            assert response and response.status == 200
                            assert_arabic_sections(page.content(), row["title"])
                            section = page.locator(".lesson-learning-section--explanation").first
                            layout = section.evaluate("""e=>({dir:getComputedStyle(e).direction,
                                width:e.clientWidth,scroll:e.scrollWidth})""")
                            assert layout["dir"] == "rtl" and layout["scroll"] <= layout["width"] + 16
                            assert page.locator("body").evaluate(
                                "e=>e.scrollWidth<=e.clientWidth+16")
                            record["status"] = "PASS"
                            if ordinal in (1, 17, 49, 74, 82, 110, 117, 130):
                                dest = OUT / f"g11-{ordinal:03}-{width}.png"
                                page.screenshot(path=str(dest), full_page=False)
                                record["screenshotSha256"] = hashlib.sha256(dest.read_bytes()).hexdigest()
                        except Exception as error:
                            record["status"] = "FAIL"
                            record["errorType"] = type(error).__name__
                        report["browser"].append(record)
                        print("G11_RENDER", ordinal, width, record["status"], flush=True)
                finally:
                    context.close()
        finally:
            browser.close()

def run():
    required_environment()
    OUT.mkdir(parents=True, exist_ok=True)
    report = {"candidateSha": os.environ["GITHUB_SHA"], "mode": "DIAGNOSTIC",
              "productionWritten": False, "sourceParity": "UNKNOWN",
              "academicAcceptance": "NOT_ASSERTED", "practice": "NOT_RUN",
              "assessment": "NOT_RUN", "positiveRuntime": "NOT_RUN",
              "roles": {}, "pages": [], "browser": []}
    try:
        status, rows = load_catalogue()
        report["packStatus"] = status
        report["catalogueIdentities"] = len(rows)
        verify_enrollment()
        sessions = {}
        for email, role in ROLES:
            sessions[role] = login_actor(email, role)
            report["roles"][role] = "LOGIN_PASS"
        student = sessions["Student"]
        if status != "Published":
            for ordinal, row in enumerate(rows, 1):
                path = "/student/learning/lesson/" + row["id"]
                ar = denial(student, path + "?culture=ar")
                en = denial(student, path + "?culture=en")
                report["pages"].append({"ordinal": ordinal, "lessonCode": row["code"],
                    "draftArabicDenied": ar, "draftEnglishDenied": en})
            report["draftIsolation"] = ("PASS" if all(
                row["draftArabicDenied"] and row["draftEnglishDenied"]
                for row in report["pages"]) else "FAIL")
            assert report["draftIsolation"] == "PASS"
            print("G11_DRAFT_ISOLATION_PASS; POSITIVE_D3_NOT_RUN", flush=True)
            return
        for ordinal, row in enumerate(rows, 1):
            path = "/student/learning/lesson/" + row["id"]
            record = {"ordinal": ordinal, "lessonCode": row["code"], "status": "FAIL"}
            try:
                page = html.unescape(get_page(student, path + "?culture=ar"))
                assert_arabic_sections(page, row["title"])
                try:
                    english = html.unescape(get_page(student, path + "?culture=en"))
                except urllib.error.HTTPError as error:
                    assert error.code in (403, 404, 406)
                else:
                    assert_arabic_sections(english, row["title"])
                record.update(status="PASS", pageSha256=hashlib.sha256(page.encode()).hexdigest())
            except Exception as error:
                record["errorType"] = type(error).__name__
            report["pages"].append(record)
        render_all(student, rows, report)
        report["positiveRuntime"] = ("PASS" if
            len(report["pages"]) == 130 and all(r["status"] == "PASS" for r in report["pages"])
            and len(report["browser"]) == 260 and all(r["status"] == "PASS" for r in report["browser"])
            else "FAIL")
        assert report["positiveRuntime"] == "PASS"
    finally:
        (OUT / "report.json").write_text(json.dumps(report, ensure_ascii=False, indent=2)+"\n",
                                        encoding="utf-8")

if __name__ == "__main__":
    run()
