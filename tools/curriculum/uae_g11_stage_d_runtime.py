#!/usr/bin/env python3
"""D.3 runtime diagnostic for the actual UAE G11 candidate, local disposable CI only.
Draft denial is evidence of publication isolation, never positive Arabic E2E.
Published-mode Practice probes exercise actual persisted submissions, not independent source or release acceptance.
A derived rehearsal fixture is explicitly distinguished from the exact candidate.
"""
import datetime
import hashlib
import html
import json
import os
from pathlib import Path
import re
import sys
import urllib.error
import urllib.request
import urllib.parse
import uuid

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
                            assert response and response.status == 200, "BROWSER_HTTP_STATUS"
                            for kind in ("explanation", "concepts", "examples", "steps", "mistakes", "summary"):
                                assert page.locator(".lesson-learning-section--" + kind).count() >= 1, "MISSING_SECTION_" + kind
                            visible = page.locator("body").inner_text()
                            assert row["title"] in visible, "ARABIC_TITLE_MISSING"
                            assert re.search(r"[\u0600-\u06ff]", visible), "ARABIC_TEXT_MISSING"
                            for marker in ("Concept model", "Instructional diagram"):
                                assert marker not in visible, "UNAPPROVED_GENERIC_FALLBACK"
                            section = page.locator(".lesson-learning-section--explanation").first
                            layout = section.evaluate("""e=>({dir:getComputedStyle(e).direction,
                                width:e.clientWidth,scroll:e.scrollWidth})""")
                            body = page.locator("body").evaluate("""e=>({dir:getComputedStyle(e).direction,
                                width:e.clientWidth,scroll:e.scrollWidth})""")
                            record.update(contentLayout=layout, bodyLayout=body)
                            assert layout["dir"] == "rtl", "CONTENT_DIRECTION_NOT_RTL"
                            assert layout["scroll"] <= layout["width"] + 16, "CONTENT_HORIZONTAL_OVERFLOW"
                            assert body["scroll"] <= body["width"] + 16, "BODY_HORIZONTAL_OVERFLOW"
                            record["status"] = "PASS"
                            if ordinal in (1, 17, 49, 74, 82, 110, 117, 130):
                                dest = OUT / f"g11-{ordinal:03}-{width}.png"
                                page.screenshot(path=str(dest), full_page=False)
                                record["screenshotSha256"] = hashlib.sha256(dest.read_bytes()).hexdigest()
                        except Exception as error:
                            record["status"] = "FAIL"
                            record["errorType"] = type(error).__name__
                            if isinstance(error, AssertionError):
                                record["failureCheck"] = str(error)[:160]
                            if ordinal in (1, 17, 49, 74, 82, 110, 117, 130):
                                dest = OUT / f"g11-failed-{ordinal:03}-{width}.png"
                                try:
                                    page.screenshot(path=str(dest), full_page=False, timeout=10000)
                                    record["screenshotSha256"] = hashlib.sha256(dest.read_bytes()).hexdigest()
                                except Exception:
                                    pass
                            print("G11_BROWSER_FAILURE", ordinal, width,
                                  record.get("failureCheck", record["errorType"]),
                                  record.get("contentLayout", {}), record.get("bodyLayout", {}), flush=True)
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
                        answer_mode=mode, wrong_answer_profile="uae-g11" if mode == "well_formed_wrong" else None)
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


def probe_targeted_practice(student, rows, adoption, report, rehearsal):
    # D.4 repair-only retest; the full D.3 path remains unchanged.
    assert rehearsal
    targets = {37:"uae.g11.unified.u05.l05.affine_nth_root_equation",
               60:"uae.g11.unified.u01.l06.compound_interval"}
    mappings = load_declared_practice(rows, rehearsal)
    report["mode"] = "DERIVED_TARGETED_PRACTICE_ONLY"
    report["fullDigitalEligibilityDenominator"] = "NOT_CERTIFIED"
    report["declaredDigitalCandidateLessons"] = sum(bool(x.get("allowedQuestionFamilies")) for x in mappings.values())
    report["targetedPractice"] = []
    for ordinal, family in targets.items():
        row = rows[ordinal-1]
        assert family in mappings[row["code"]]["allowedQuestionFamilies"]
        record = {"ordinal":ordinal,"lessonCode":row["code"],"family":family,"status":"RUNNING"}
        for label,mode,required in (
            ("correct","correct","SELF_CONSISTENT_GRADE_PERSISTED"),
            ("wrong","well_formed_wrong","WELL_FORMED_WRONG_ANSWER_REJECTED_AND_PERSISTED"),
            ("invalid","malformed","MALFORMED_ANSWER_REJECTED_AND_PERSISTED")):
            outcome = {"status":"TARGET_FAMILY_NOT_SELECTED"}
            for selection in range(120):
                form = get_page(student, "/student/practice")
                adopt,csrf,nonce = extract_adoption(form),extract_csrf(form),extract_idempotency_key(form)
                assert adopt and adopt.lower()==adoption.lower() and csrf and nonce
                outcome=probe_lesson(student,BASE,row["id"],adopt,csrf,nonce,sql,
                    answer_mode=mode,wrong_answer_profile="uae-g11" if mode=="well_formed_wrong" else None,
                    expected_family=family)
                if outcome["status"]!="TARGET_FAMILY_NOT_SELECTED": break
            record[label]=outcome
            record[label+"Selections"]=selection+1
            record[label+"Passed"]=outcome.get("status")==required and outcome.get("family")==family
        record["status"]="PASS" if all(record[x+"Passed"] for x in ("correct","wrong","invalid")) else "FAIL"
        report["targetedPractice"].append(record)
        write_report(report)
        print("G11_TARGETED_PRACTICE",ordinal,family,record["status"],flush=True)
    report["practice"]="PASS_TARGETED_RETEST_ONLY" if len(report["targetedPractice"])==2 and all(r["status"]=="PASS" for r in report["targetedPractice"]) else "FAIL"
    assert report["practice"]=="PASS_TARGETED_RETEST_ONLY"


def probe_assessment(sessions, rows, adoption, report):
    """Actual teacher-to-student assessment in the disposable rehearsal only."""
    required_environment()
    teacher, student = sessions["Teacher"], sessions["Student"]
    details = report.setdefault("assessmentDetails", {})
    details["status"] = "RUNNING"

    def checkpoint(stage):
        details["lastCompletedStep"] = stage
        write_report(report)
        print("G11_ASSESSMENT", stage, flush=True)

    def post(opener, path, values):
        data = urllib.parse.urlencode(values).encode()
        with opener.open(urllib.request.Request(BASE + path, data=data, method="POST"),
                         timeout=55) as response:
            assert response.status == 200, "ASSESSMENT_POST_NON_200"
            return html.unescape(response.read().decode("utf-8"))

    def version(markup):
        found = re.search(r'name="rowVersion"[^>]*value="([^"]+)"', markup)
        assert found, "ASSESSMENT_ROW_VERSION_MISSING"
        # A base64 concurrency token can contain an HTML-encoded plus sign.
        return html.unescape(found.group(1))

    fields = sql(f"""SELECT c."Id"::text,a."SubjectId"::text,t."Id"::text,t."StartsOn"::text
        FROM "ClassGroups" c
        JOIN "SchoolCurriculumAdoptions" a ON a."Id"=c."CurriculumAdoptionId"
        JOIN "Terms" t ON t."AcademicYearId"=c."AcademicYearId"
        JOIN "StudentEnrollments" e ON e."ClassGroupId"=c."Id"
        JOIN "StudentProfiles" p ON p."Id"=e."StudentProfileId"
        JOIN "AspNetUsers" u ON u."Id"=p."UserId"
        JOIN "Schools" s ON s."Id"=c."SchoolId"
        WHERE a."Id"='{adoption}' AND t."Name"='Term 1'
        AND u."Email"='uae-secondary.student.primary@edulytiks.com'
        AND s."SchoolCode"='REHEARSAL-AE-SECONDARY'
        ORDER BY t."Id" LIMIT 1;""").split("|")
    assert len(fields) == 4 and all(re.fullmatch(UUID, x) for x in fields[:3]) and re.fullmatch(r"\d{4}-\d{2}-\d{2}", fields[3]), "ASSESSMENT_CLASS_FIXTURE_MISSING"
    title = "G11 Stage D CI " + uuid.uuid4().hex[:12]
    page = get_page(teacher, "/school/assessments")
    token = extract_csrf(page)
    assert token, "ASSESSMENT_CREATE_TOKEN_MISSING"
    post(teacher, "/school/assessments", {
        "classGroupId": fields[0], "subjectId": fields[1], "termId": fields[2],
        "title": title, "assessmentDate": fields[3],
        "maxScore": "100", "assessmentType": "Exam", "deliveryMode": "Online",
        "__RequestVerificationToken": token})
    saved = sql(f"""SELECT a."Id"::text FROM "Assessments" a
        JOIN "Schools" s ON s."Id"=a."SchoolId"
        WHERE a."Title"='{title}' AND a."ClassGroupId"='{fields[0]}'
        AND s."SchoolCode"='REHEARSAL-AE-SECONDARY';""").splitlines()
    assert len(saved) == 1 and re.fullmatch(UUID, saved[0]), "ASSESSMENT_DRAFT_NOT_PERSISTED"
    aid = saved[0]
    checkpoint("DRAFT_CREATED")
    other_teacher = login_actor("commoncore-secondary.teacher.secondary@edulytiks.com", "Teacher")
    assert denial(other_teacher, "/school/assessments/" + aid), "CROSS_SCHOOL_TEACHER_ACCESS"
    builder = "/school/assessments/" + aid + "/builder"
    page = get_page(teacher, builder)
    page = post(teacher, builder + "/settings", {
        "__RequestVerificationToken": extract_csrf(page), "rowVersion": version(page),
        "targetType": "Class", "targetStudentProfileId": "", "deliveryMode": "Online",
        "difficultyBand": "AtClassLevel"})
    assert 'data-delivery-saved="true"' in page.lower(), "ASSESSMENT_SETTINGS_NOT_SAVED"
    lesson = rows[1]
    assert lesson["code"] == PREFIX + "01:02"
    mapping = load_declared_practice(rows, True)[lesson["code"]]
    registry = json.loads((ROOT / "src/Edulytics.Core/Mathematics/Generation/question-family-registry.v1.json").read_text(encoding="utf-8-sig"))
    family_skills = {f["id"]: f["skillId"] for f in registry["families"]}
    request_seed = 20261214
    page = post(teacher, builder + "/generate", {
        "__RequestVerificationToken": extract_csrf(page), "rowVersion": version(page),
        "questionCount": "2", "maxScorePerQuestion": "50", "difficulty": "AtClassLevel",
        "scopeType": "Lessons", "lessonIds": lesson["id"], "seed": str(request_seed)})
    questions = json.loads(sql(f"""SELECT COALESCE(json_agg(json_build_object(
        'id',q."Id"::text,'family',i."GenerationFamily",
        'generation',i."GenerationParametersJson"::json,
        'validation',i."ValidationMetadataJson"::json,
        'answer',i."CorrectAnswer") ORDER BY q."Order"),'[]')
        FROM "AssessmentQuestions" q JOIN "AssessmentItems" i ON i."Id"=q."Id"
        WHERE q."AssessmentId"='{aid}';"""))
    assert len(questions) == 2, "ASSESSMENT_GENERATION_COUNT"
    details.update(lessonCode=lesson["code"], seed=request_seed, generated=[])
    for q in questions:
        assert re.fullmatch(UUID, q["id"]) and q["family"] in mapping["allowedQuestionFamilies"], "ASSESSMENT_FAMILY_SCOPE"
        expected_skill = family_skills[q["family"]]
        assert q["generation"]["skillId"] == q["validation"]["skillContract"] == expected_skill, "ASSESSMENT_FAMILY_SKILL_MISMATCH"
        assert q["validation"]["builderStatus"] == "Draft", "ASSESSMENT_REVIEW_BYPASSED"
        assert q["generation"]["lessonCode"] == lesson["code"], "ASSESSMENT_LESSON_SCOPE"
        details["generated"].append({"family": q["family"], "skillId": expected_skill,
                                     "questionId": q["id"]})
    checkpoint("GENERATED_EXACT_SKILL_BINDINGS")
    for q in questions:
        page = post(teacher, builder + "/questions/" + q["id"] + "/approve", {
            "__RequestVerificationToken": extract_csrf(page), "rowVersion": version(page)})
        meta = json.loads(sql(f"""SELECT "ValidationMetadataJson"::text FROM "AssessmentItems"
            WHERE "Id"='{q["id"]}';"""))
        assert meta["builderStatus"] == "Approved", "ASSESSMENT_APPROVAL_NOT_SAVED"
    before = sql(f"""SELECT "Status"::text FROM "Assessments" WHERE "Id"='{aid}';""")
    page = post(teacher, builder + "/publish", {
        "__RequestVerificationToken": extract_csrf(page), "rowVersion": version(page)})
    after = sql(f"""SELECT "Status"::text FROM "Assessments" WHERE "Id"='{aid}';""")
    assert before != after, "ASSESSMENT_PUBLICATION_NOT_SAVED"
    assert aid.lower() in get_page(student, "/student/assessments").lower(), "ASSESSMENT_NOT_ASSIGNED"
    foreign = login_actor("commoncore-secondary.student.primary@edulytiks.com", "Student")
    assert denial(foreign, "/student/assessments/" + aid), "CROSS_SCHOOL_STUDENT_ACCESS"
    checkpoint("SYNTHETIC_TEACHER_REVIEW_APPROVAL_AND_PUBLICATION")
    exam = get_page(student, "/student/assessments/" + aid)
    assert not re.search(r'(?i)(?:"correctAnswer"\s*:|data-(?:correct|expected)-answer\s*=|name="correctAnswer")', exam), "ASSESSMENT_PRE_SUBMISSION_KEY_LEAK"
    token = extract_csrf(exam)
    question_ids = re.findall(r'name="questionIds"[^>]*value="([0-9a-fA-F-]{36})"', exam)
    assert token and set(x.lower() for x in question_ids) == {q["id"].lower() for q in questions}, "ASSESSMENT_STUDENT_QUESTION_FORM"
    answer_by_id = {q["id"].lower(): q["answer"] for q in questions}
    expected_correct_id = questions[0]["id"].lower()
    submission = [("__RequestVerificationToken", token)]
    for qid in question_ids:
        answer = answer_by_id[qid.lower()] if qid.lower() == expected_correct_id else "G11_CI_INVALID_RESPONSE"
        submission.extend([("questionIds", qid), ("responses", answer)])
    post(student, "/student/assessments/" + aid + "/submit", submission)
    persisted = json.loads(sql(f"""SELECT COALESCE(json_agg(json_build_object(
        'questionId',sa."AssessmentQuestionId"::text,'score',sa."Score",
        'total',ar."Score")),'[]') FROM "StudentAnswers" sa
        JOIN "AssessmentResults" ar ON ar."Id"=sa."AssessmentResultId"
        WHERE ar."AssessmentId"='{aid}';"""))
    assert len(persisted) == 2, "ASSESSMENT_ANSWERS_NOT_PERSISTED"
    assert all(r["total"] == 50 and r["score"] == (50 if r["questionId"].lower() == expected_correct_id else 0)
               for r in persisted), "ASSESSMENT_GRADE_MISMATCH"
    assert sql(f"""SELECT COUNT(*) FROM "AssessmentAttempts"
        WHERE "AssessmentId"='{aid}' AND "SubmittedAtUtc" IS NOT NULL;""") == "1", "ASSESSMENT_SUBMISSION_NOT_PERSISTED"
    details.update(status="PASS", correctScore=50, invalidScore=0, totalScore=50,
                   crossSchoolTeacherDenied=True, crossSchoolStudentDenied=True,
                   academicApproval="NOT_ASSERTED")
    report["assessment"] = "PASS_SYNTHETIC_REHEARSAL"
    checkpoint("STUDENT_SUBMISSION_AND_GRADES_PERSISTED")


def run():
    required_environment()
    OUT.mkdir(parents=True, exist_ok=True)
    rehearsal = os.environ.get("EDULYTICS_G11_CI_RELEASE_REHEARSAL") == "DERIVED_TEST_FIXTURE_ONLY"
    if rehearsal:
        manifest = json.loads((OUT / "fixture-manifest.json").read_text(encoding="utf-8"))
        assert manifest["sourceSha"] == os.environ["GITHUB_SHA"] and not manifest["releaseAcceptance"]
        for entry in manifest["inputs"]:
            assert hashlib.sha256((ROOT / entry["path"]).read_bytes()).hexdigest() == entry["fixtureSha256"]
        if manifest.get("mode") == "UNCHANGED_INPUTS_DISPOSABLE_DB":
            assert {entry["path"] for entry in manifest["inputs"]} == {
                str(p.relative_to(ROOT)) for p in (PACK, BLUEPRINT, MAPPINGS)}
            assert json.loads(PACK.read_text(encoding="utf-8-sig"))["Status"] == "Published"
            rehearsal = False  # Enforce published readiness checks on the real candidate.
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
        if os.environ.get("EDULYTICS_G11_D4_PRACTICE_RETEST") == "37,60":
            probe_targeted_practice(student, rows, adoption, report, rehearsal)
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
        try:
            probe_assessment(sessions, rows, adoption, report)
        except Exception as error:
            report["assessment"] = "FAIL"
            details = report.setdefault("assessmentDetails", {})
            details.update(status="FAIL", errorType=type(error).__name__)
            if isinstance(error, AssertionError):
                details["failureCheck"] = str(error)[:160]
            print("G11_ASSESSMENT_FAILURE", details.get("lastCompletedStep", "START"),
                  details.get("failureCheck", details["errorType"]), flush=True)
            write_report(report)
        assert report["positiveRuntime"] == "PASS"
        assert report["foreignStudentDenied"]
        assert report["teacherAssessmentIndex"] == "PASS"
        assert report["practice"] == "PASS_DECLARED_CANDIDATES_ONLY"
        assert report["assessment"] == "PASS_SYNTHETIC_REHEARSAL"
    finally:
        write_report(report)

if __name__ == "__main__":
    run()
