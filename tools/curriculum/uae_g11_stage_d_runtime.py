#!/usr/bin/env python3
"""D.3 runtime diagnostic for the actual UAE G11 candidate, local disposable CI only.
Draft denial is evidence of publication isolation, never positive Arabic E2E.
Published-mode Practice probes exercise actual persisted submissions, not independent source or release acceptance.
A derived rehearsal fixture is explicitly distinguished from the exact candidate.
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
from g5_stage_d_authenticated_https import (BASE, UUID, get_page, login_actor, sql,
    extract_adoption, extract_csrf, extract_idempotency_key, probe_lesson)

ROOT = Path(__file__).resolve().parents[2]
PACK = ROOT / "src/Edulytics.Core/Curriculum/LessonContent/Packs/uae-g11-unified-ar-v2.lesson-content-pack.json"
BLUEPRINT = ROOT / "src/Edulytics.Core/Curriculum/LessonBlueprints/Packs/uae-g11-unified-ar-v2.lesson-blueprint.json"
MAPPINGS = ROOT / "src/Edulytics.Core/Mathematics/Curriculum/lesson-skill-mappings.v1.json"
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
    adoption = sql('''SELECT c."CurriculumAdoptionId"::text FROM "StudentEnrollments" e
        JOIN "StudentProfiles" p ON p."Id"=e."StudentProfileId"
        JOIN "AspNetUsers" u ON u."Id"=p."UserId"
        JOIN "ClassGroups" c ON c."Id"=e."ClassGroupId"
        JOIN "Schools" s ON s."Id"=c."SchoolId"
        WHERE u."Email"='uae-secondary.student.primary@edulytiks.com'
        AND s."SchoolCode"='REHEARSAL-AE-SECONDARY';''')
    assert re.fullmatch(UUID, adoption)
    return adoption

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
                        write_report(report)
                        print("G11_RENDER", ordinal, width, record["status"], flush=True)
                finally:
                    context.close()
        finally:
            browser.close()


def load_declared_practice(rows, rehearsal):
    data = json.loads(MAPPINGS.read_text(encoding="utf-8-sig"))
    mappings = {x["lessonCode"]: x for x in data["mappings"]
                if x["lessonCode"].startswith(PREFIX)}
    assert set(mappings) == {r["code"] for r in rows}
    assert len(mappings) == 130
    if not rehearsal:
        assert all(m.get("practiceReadiness") == "READY_VERIFIED"
                   for m in mappings.values() if m.get("allowedQuestionFamilies")), (
                       "Published candidate has unverified declared Practice routes")
    return mappings


def write_report(report):
    (OUT / "report.json").write_text(json.dumps(report, ensure_ascii=False, indent=2)+"\n",
                                    encoding="utf-8")


def probe_practice(student, rows, adoption, report, rehearsal):
    mappings = load_declared_practice(rows, rehearsal)
    report["practice"] = "RUNNING"
    report["declaredDigitalCandidateLessons"] = sum(bool(m.get("allowedQuestionFamilies"))
                                                       for m in mappings.values())
    report["fullDigitalEligibilityDenominator"] = "NOT_CERTIFIED"
    report["practiceLessons"] = []
    for ordinal, row in enumerate(rows, 1):
        m = mappings[row["code"]]
        families = m.get("allowedQuestionFamilies") or []
        record = {"ordinal": ordinal, "lessonCode": row["code"],
                  "declaredFamilyCount": len(families), "practiceStatus":"NOT_RUN"}
        if not families:
            record["practiceStatus"] = "NO_DECLARED_DIGITAL_FAMILY_TEACHER_REVIEW_PENDING"
        else:
            for field, mode, required in (
                ("correct", "correct", "SELF_CONSISTENT_GRADE_PERSISTED"),
                ("wrong", "well_formed_wrong", "WELL_FORMED_WRONG_ANSWER_REJECTED_AND_PERSISTED"),
                ("invalid", "malformed", "MALFORMED_ANSWER_REJECTED_AND_PERSISTED"),
            ):
                try:
                    form = get_page(student, "/student/practice")
                    adopt, csrf, nonce = extract_adoption(form), extract_csrf(form), extract_idempotency_key(form)
                    assert adopt and adopt.lower() == adoption.lower() and csrf and nonce
                    # Existing typed controls deliberately fail closed for an
                    # unsupported answer format. Never count invalid as wrong.
                    outcome = probe_lesson(student, BASE, row["id"], adopt, csrf, nonce, sql,
                        answer_mode=mode, wrong_answer_profile="uae-g9" if mode == "well_formed_wrong" else None)
                    record[field] = outcome
                    record[field+"Passed"] = (outcome.get("status") == required and
                                               outcome.get("family") in families)
                except (AssertionError, ValueError, urllib.error.URLError, TimeoutError) as error:
                    record[field] = {"status":"PROBE_FAILED", "errorType":type(error).__name__}
                    record[field+"Passed"] = False
            record["practiceStatus"] = ("PASS" if all(record.get(k+"Passed")
                                        for k in ("correct","wrong","invalid")) else "FAIL")
        report["practiceLessons"].append(record)
        write_report(report)
        print("G11_PRACTICE", ordinal, record["practiceStatus"],
              *(record.get(k, {}).get("status", "NOT_RUN") for k in ("correct","wrong","invalid")),
              flush=True)
    report["practiceCorrectCount"] = sum(r.get("correctPassed", False) for r in report["practiceLessons"])
    report["practiceWrongCount"] = sum(r.get("wrongPassed", False) for r in report["practiceLessons"])
    report["practiceInvalidCount"] = sum(r.get("invalidPassed", False) for r in report["practiceLessons"])
    total = report["declaredDigitalCandidateLessons"]
    report["practice"] = ("PASS_DECLARED_CANDIDATES_ONLY" if total > 0 and
        report["practiceCorrectCount"] == report["practiceWrongCount"] ==
        report["practiceInvalidCount"] == total else "FAIL")


def run():
    required_environment()
    OUT.mkdir(parents=True, exist_ok=True)
    rehearsal = os.environ.get("EDULYTICS_G11_CI_RELEASE_REHEARSAL") == "DERIVED_TEST_FIXTURE_ONLY"
    if rehearsal:
        manifest = json.loads((OUT / "fixture-manifest.json").read_text(encoding="utf-8"))
        assert manifest["sourceSha"] == os.environ["GITHUB_SHA"] and not manifest["releaseAcceptance"]
        for entry in manifest["inputs"]:
            assert hashlib.sha256((ROOT / entry["path"]).read_bytes()).hexdigest() == entry["fixtureSha256"]
    report = {"candidateSha": os.environ["GITHUB_SHA"],
              "mode": "DERIVED_TEST_FIXTURE_ONLY" if rehearsal else "DIAGNOSTIC",
              "exactCandidateBuild": not rehearsal, "releaseAcceptance": False,
              "productionWritten": False, "sourceParity": "UNKNOWN",
              "academicAcceptance": "NOT_ASSERTED", "practice": "NOT_RUN",
              "assessment": "NOT_RUN", "positiveRuntime": "NOT_RUN",
              "roles": {}, "pages": [], "browser": []}
    try:
        status, rows = load_catalogue()
        report["packStatus"] = status
        report["catalogueIdentities"] = len(rows)
        adoption = verify_enrollment()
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
        try:
            assert "assessments" in get_page(sessions["Teacher"], "/school/assessments").lower()
            report["teacherAssessmentIndex"] = "PASS"
        except (AssertionError, urllib.error.URLError, TimeoutError) as error:
            report["teacherAssessmentIndex"] = "FAIL"
            report["teacherAssessmentIndexError"] = type(error).__name__
        try:
            foreign = login_actor("commoncore-secondary.student.primary@edulytiks.com", "Student")
            report["foreignStudentDenied"] = denial(foreign, "/student/learning/lesson/" + rows[0]["id"] + "?culture=ar")
        except (AssertionError, urllib.error.URLError, TimeoutError) as error:
            report["foreignStudentDenied"] = False
            report["foreignStudentError"] = type(error).__name__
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
            write_report(report)
        render_all(student, rows, report)
        report["positiveRuntime"] = ("PASS" if
            len(report["pages"]) == 130 and all(r["status"] == "PASS" for r in report["pages"])
            and len(report["browser"]) == 260 and all(r["status"] == "PASS" for r in report["browser"])
            else "FAIL")
        probe_practice(student, rows, adoption, report, rehearsal)
        assert report["positiveRuntime"] == "PASS"
        assert report["foreignStudentDenied"]
        assert report["teacherAssessmentIndex"] == "PASS"
        assert report["practice"] == "PASS_DECLARED_CANDIDATES_ONLY"
    finally:
        write_report(report)

if __name__ == "__main__":
    run()
