using Edulytics.Core.AssessmentIntelligence;
using Edulytics.Core.Constants;
using Edulytics.Core.Curriculum;
using Edulytics.Core.Entities;
using Edulytics.Core.Enums;
using Edulytics.Core.MathematicsGeneration;
using Edulytics.Data.Contexts;
using Edulytics.Data.Identity;
using Edulytics.Data.Repositories;
using Edulytics.Data.Seeding;
using Edulytics.Services.Analytics;
using Edulytics.Services.AssessmentIntelligence;
using Edulytics.Services.MathematicsGeneration;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Edulytics.Web.Bootstrap;

/// <summary>
/// One-shot production-rehearsal dataset provisioner for the staging service.
/// It resets school-scoped operational data while preserving the platform
/// curriculum catalogue, EF migrations, Identity roles and data-protection keys.
/// A platform-scoped idempotency marker prevents an accidental second reset.
/// </summary>
internal static class MeetingDemoProvisioner
{
    private const string TargetRenderServiceId = "srv-dakq5n2fngtc73a62i10";
    private const string DedicatedDemoServiceId = "srv-db4jtht9fdbs73fioa20";
    private const string SeedVersion = "production-rehearsal-2026-10-01-v1";
    private const string MarkerOperation = "ProductionRehearsalSeed";
    private const string RepairMarkerOperation = "ProductionRehearsalRepair";
    private const string RepairVersion = "production-rehearsal-repair-2026-10-02-v2";

    private static readonly string[] FirstNames =
    [
        "Adam", "Aisha", "Alex", "Amelia", "Daniel",
        "Emma", "Ethan", "Fatima", "Hana", "Jacob",
        "Julia", "Karim", "Lena", "Leo", "Maya",
        "Noah", "Omar", "Sara", "Sofia", "Tomasz",
        "Victor", "Yara", "Zain", "Nadia", "Lucas"
    ];

    private static readonly string[] LastNames =
    [
        "Anderson", "Bennett", "Carter", "Davis", "Evans",
        "Garcia", "Hassan", "Ibrahim", "Johnson", "Kowalski",
        "Lewis", "Martin", "Nowak", "Patel", "Roberts",
        "Silva", "Smith", "Taylor", "Walker", "Williams",
        "Zielinski", "Morgan", "Khan", "Brown", "Clark"
    ];

    private sealed record SchoolDefinition(
        string Key,
        string Name,
        string SchoolCode,
        string CountryCode,
        string City,
        string DefaultCulture,
        string TimeZoneId,
        string PackCode,
        string ProgramName,
        string ProgramCode,
        string StageKey,
        int MinimumLogicalLevel,
        int MaximumLogicalLevel,
        int PrimaryLoginLogicalLevel,
        int SecondaryLoginLogicalLevel,
        string? SecondaryLoginPathway);

    private sealed record DemoAccount(
        string SchoolKey,
        string Role,
        string Email,
        string? ClassName);

    private sealed record SeededClass(
        ClassGroup ClassGroup,
        GradeLevel Grade,
        SchoolCurriculumAdoption Adoption,
        CurriculumLevelIdentity Level);

    private sealed record SeededSchool(
        Guid SchoolId,
        IReadOnlyList<DemoAccount> Accounts);

    private static readonly SchoolDefinition[] Schools =
    [
        new(
            "cambridge-primary",
            "Horizon British Primary School",
            "REHEARSAL-GB-PRIMARY",
            "GB",
            "London",
            "en",
            "Europe/London",
            MathematicsCurriculumPackRegistry.CambridgeCode,
            "British Programme",
            "BRITISH",
            "primary",
            1,
            6,
            4,
            5,
            null),
        new(
            "cambridge-middle",
            "Horizon British Middle School",
            "REHEARSAL-GB-MIDDLE",
            "GB",
            "London",
            "en",
            "Europe/London",
            MathematicsCurriculumPackRegistry.CambridgeCode,
            "British Programme",
            "BRITISH",
            "middle",
            7,
            9,
            8,
            9,
            null),
        new(
            "cambridge-secondary",
            "Horizon British Secondary School",
            "REHEARSAL-GB-SECONDARY",
            "GB",
            "London",
            "en",
            "Europe/London",
            MathematicsCurriculumPackRegistry.CambridgeCode,
            "British Programme",
            "BRITISH",
            "secondary",
            10,
            13,
            11,
            12,
            "Extended"),

        new(
            "commoncore-primary",
            "Liberty American Primary School",
            "REHEARSAL-US-PRIMARY",
            "US",
            "Boston",
            "en",
            "America/New_York",
            MathematicsCurriculumPackRegistry.CommonCoreCode,
            "American Programme",
            "AMERICAN",
            "primary",
            1,
            6,
            2, // CCSS logical level 2 = Grade 1 (logical level 1 is Kindergarten)
            6,
            null),
        new(
            "commoncore-middle",
            "Liberty American Middle School",
            "REHEARSAL-US-MIDDLE",
            "US",
            "Boston",
            "en",
            "America/New_York",
            MathematicsCurriculumPackRegistry.CommonCoreCode,
            "American Programme",
            "AMERICAN",
            "middle",
            7,
            9,
            8,
            9,
            null),
        new(
            "commoncore-secondary",
            "Liberty American Secondary School",
            "REHEARSAL-US-SECONDARY",
            "US",
            "Boston",
            "en",
            "America/New_York",
            MathematicsCurriculumPackRegistry.CommonCoreCode,
            "American Programme",
            "AMERICAN",
            "secondary",
            10,
            13,
            11,
            13,
            null),

        new(
            "uae-primary",
            "Emirates Future Primary Academy",
            "REHEARSAL-AE-PRIMARY",
            "AE",
            "Dubai",
            "en",
            "Asia/Dubai",
            MathematicsCurriculumPackRegistry.UaeCode,
            "UAE Programme",
            "UAE",
            "primary",
            1,
            4,
            3,
            4,
            null),
        new(
            "uae-middle",
            "Emirates Future Middle Academy",
            "REHEARSAL-AE-MIDDLE",
            "AE",
            "Dubai",
            "en",
            "Asia/Dubai",
            MathematicsCurriculumPackRegistry.UaeCode,
            "UAE Programme",
            "UAE",
            "middle",
            5,
            8,
            7,
            8,
            "Advanced"),
        new(
            "uae-secondary",
            "Emirates Future Secondary Academy",
            "REHEARSAL-AE-SECONDARY",
            "AE",
            "Dubai",
            "en",
            "Asia/Dubai",
            MathematicsCurriculumPackRegistry.UaeCode,
            "UAE Programme",
            "UAE",
            "secondary",
            9,
            12,
            10,
            12,
            "Advanced"),

        new(
            "polish-primary",
            "Akademia Vistula Szkoła Podstawowa",
            "REHEARSAL-PL-PRIMARY",
            "PL",
            "Warsaw",
            "pl",
            "Europe/Warsaw",
            MathematicsCurriculumPackRegistry.PolandCode,
            "Polish Programme",
            "POLISH",
            "primary",
            1,
            6,
            4,
            6,
            null),
        new(
            "polish-middle",
            "Akademia Vistula Middle School",
            "REHEARSAL-PL-MIDDLE",
            "PL",
            "Warsaw",
            "pl",
            "Europe/Warsaw",
            MathematicsCurriculumPackRegistry.PolandCode,
            "Polish Programme",
            "POLISH",
            "middle",
            7,
            8,
            7,
            8,
            null),
        new(
            "polish-secondary",
            "Akademia Vistula Liceum",
            "REHEARSAL-PL-SECONDARY",
            "PL",
            "Warsaw",
            "pl",
            "Europe/Warsaw",
            MathematicsCurriculumPackRegistry.PolandCode,
            "Polish Programme",
            "POLISH",
            "secondary",
            9,
            13,
            11,
            12,
            "Liceum ogólnokształcące")
    ];

    public static async Task RunAsync(
        EdulyticsDbContext db,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        // Disposable CI rehearsal is separate from the production-only reset path.
        // Four independent guards prevent this option from touching Neon or a
        // long-lived demo database, even if an environment flag is misconfigured.
        var disposableCi =
            string.Equals(Environment.GetEnvironmentVariable("GITHUB_ACTIONS"),
                "true", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL"),
                "true", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                "Staging", StringComparison.Ordinal) &&
            string.Equals(db.Database.GetDbConnection().Database,
                "edulytics_clean_ci", StringComparison.Ordinal);

        // Dedicated, permanent school demo: only the explicitly named FREE
        // Render service and its dedicated Neon branch may provision records.
        // This option is strictly one-shot and never resets populated data.
        var permanentDemo =
            string.Equals(Environment.GetEnvironmentVariable("RENDER_SERVICE_ID"),
                DedicatedDemoServiceId, StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                "Staging", StringComparison.Ordinal) &&
            configuration.GetValue<bool>("Edulytics:MeetingDemo:PermanentDemo") &&
            string.Equals(new NpgsqlConnectionStringBuilder(
                    db.Database.GetDbConnection().ConnectionString).Host,
                configuration["Edulytics:MeetingDemo:DedicatedDatabaseHost"],
                StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(
                configuration["Edulytics:MeetingDemo:DedicatedDatabaseHost"]);

        if (!disposableCi && !permanentDemo && !string.Equals(
                Environment.GetEnvironmentVariable("RENDER_SERVICE_ID"),
                TargetRenderServiceId,
                StringComparison.Ordinal))
        {
            return;
        }

        if (!configuration.GetValue<bool>("Edulytics:MeetingDemo:ResetAndSeed"))
            return;

        // The American fixture selection is allowed ONLY on the disposable
        // localhost GitHub CI path; permanent and production data paths
        // retain their existing, unchanged school selection behavior.
        var ciProgramme = Environment.GetEnvironmentVariable(
            "EDULYTICS_CI_REHEARSAL_PROGRAMME");
        // A separate disposable-only G10 geometry rehearsal preserves the
        // established Algebra 1 fixture and never alters real school adoptions.
        var geometryCi = disposableCi &&
            string.Equals(ciProgramme, "US-CCSS", StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_G10_GEOMETRY"),
                "true", StringComparison.OrdinalIgnoreCase);
        // Preserve the existing Grade 6/8 disposable fixture selection on main,
        // while selecting Grade 10 Geometry only when explicitly opted in.
        // UAE G1 Stage D: two disposable school tenants, a Grade 1 Arabic
        // primary school and an unrelated US school for cross-tenant denial.
        // This mode never changes production/permanent demo school selection.
        var isUaeEarlyGradeCi = disposableCi &&
            (string.Equals(ciProgramme, "UAE-G1", StringComparison.Ordinal) ||
             string.Equals(ciProgramme, "UAE-G2", StringComparison.Ordinal) ||
             string.Equals(ciProgramme, "UAE-G3", StringComparison.Ordinal) ||
             string.Equals(ciProgramme, "UAE-G4", StringComparison.Ordinal) ||
             string.Equals(ciProgramme, "UAE-G5", StringComparison.Ordinal) ||
              string.Equals(ciProgramme, "UAE-G6", StringComparison.Ordinal) ||
              string.Equals(ciProgramme, "UAE-G7", StringComparison.Ordinal));
        // Grade8 General-specific authenticated learner E2E; never alter demo
        // school data outside disposable GitHub PostgreSQL rehearsals.
        var isUaeG8Ci = disposableCi &&
            string.Equals(ciProgramme, "UAE-G8", StringComparison.Ordinal);
        // UAE G9 uses ONLY disposable PostgreSQL with a Grade9 General
        // Arabic secondary-school adoption and a foreign US school tenant.
        // The permanent school fixture remains unchanged.
        var isUaeG9Ci = disposableCi &&
            string.Equals(ciProgramme, "UAE-G9", StringComparison.Ordinal);
        var isUaeG10Ci = disposableCi &&
            string.Equals(ciProgramme, "UAE-G10", StringComparison.Ordinal) &&
            string.Equals(new NpgsqlConnectionStringBuilder(
                db.Database.GetDbConnection().ConnectionString).Host,
                "127.0.0.1", StringComparison.Ordinal);
        // G11 diagnostic fixtures use the existing disposable local CI boundary.
        // Never select these fixture classes for a production or permanent demo.
        var isUaeG11Ci = disposableCi &&
            string.Equals(ciProgramme, "UAE-G11", StringComparison.Ordinal) &&
            string.Equals(new NpgsqlConnectionStringBuilder(
                db.Database.GetDbConnection().ConnectionString).Host,
                "127.0.0.1", StringComparison.Ordinal);
        var activeSchools = isUaeG11Ci
            ? Schools.Where(s => s.Key is "uae-secondary" or "commoncore-secondary")
                .Select(s => s.Key == "uae-secondary"
                    ? s with
                    {
                        DefaultCulture = "ar",
                        PrimaryLoginLogicalLevel = 11,
                        SecondaryLoginLogicalLevel = 12,
                        SecondaryLoginPathway = "General"
                    }
                    : s).ToArray()
            : isUaeG10Ci
            ? Schools.Where(s => s.Key is "uae-secondary" or "commoncore-secondary")
                .Select(s => s.Key == "uae-secondary"
                    ? s with
                    {
                        DefaultCulture = "ar",
                        PrimaryLoginLogicalLevel = 10,
                        SecondaryLoginLogicalLevel = 12,
                        SecondaryLoginPathway = "General"
                    }
                    : s).ToArray()
            : isUaeG9Ci
            ? Schools.Where(s => s.Key is "uae-secondary" or "commoncore-secondary")
                .Select(s => s.Key == "uae-secondary"
                    ? s with
                    {
                        DefaultCulture = "ar",
                        PrimaryLoginLogicalLevel = 9,
                        SecondaryLoginLogicalLevel = 10,
                        SecondaryLoginPathway = "General"
                    }
                    : s).ToArray()
            : isUaeG8Ci
            ? Schools.Where(s => s.Key is "uae-middle" or "commoncore-middle")
                .Select(s => s.Key == "uae-middle"
                    ? s with
                    {
                        DefaultCulture = "ar",
                        PrimaryLoginLogicalLevel = 7,
                        SecondaryLoginLogicalLevel = 8,
                        SecondaryLoginPathway = "General"
                    }
                    : s).ToArray()
            : isUaeEarlyGradeCi
            ? Schools.Where(s => s.Key is "uae-primary" or "commoncore-primary")
                .Select(s => s.Key == "uae-primary"
                    ? s with
                    {
                        DefaultCulture = "ar",
                        // Grade 5 is enrolled only inside disposable GitHub Actions PostgreSQL.
                        // Existing school fixture and production paths remain unchanged.
                        MaximumLogicalLevel = ciProgramme == "UAE-G7" ? 7 :
                            ciProgramme == "UAE-G6" ? 6 :
                            ciProgramme == "UAE-G5" ? 5 : s.MaximumLogicalLevel,
                        PrimaryLoginLogicalLevel = ciProgramme == "UAE-G7" ? 7 :
                            ciProgramme == "UAE-G6" ? 6 :
                            ciProgramme == "UAE-G5" ? 5 :
                            ciProgramme == "UAE-G4" ? 4 :
                            ciProgramme == "UAE-G3" ? 3 :
                            ciProgramme == "UAE-G2" ? 2 : 1,
                        SecondaryLoginLogicalLevel = ciProgramme == "UAE-G7" ? 6 :
                            ciProgramme == "UAE-G6" ? 5 :
                            ciProgramme == "UAE-G5" ? 4 :
                            ciProgramme == "UAE-G4" ? 3 :
                            ciProgramme == "UAE-G3" ? 2 :
                            ciProgramme == "UAE-G2" ? 1 : 2
                    }
                    : s)
                .ToArray()
            : disposableCi &&
            (string.Equals(ciProgramme, "US-CCSS-G6", StringComparison.Ordinal) ||
             string.Equals(ciProgramme, "US-CCSS-G8", StringComparison.Ordinal))
            ? Schools.Where(s => s.Key is "commoncore-middle" or "commoncore-secondary").ToArray()
            : disposableCi &&
              string.Equals(ciProgramme, "US-CCSS", StringComparison.Ordinal)
                ? Schools.Where(s => s.Key is "commoncore-primary" or "commoncore-secondary")
                    .Select(s => geometryCi && s.Key == "commoncore-secondary"
                        ? s with { PrimaryLoginLogicalLevel = 10, SecondaryLoginLogicalLevel = 11 }
                        : s)
                    .ToArray()
                : disposableCi || permanentDemo
                    ? Schools.Take(2).ToArray()
                    : Schools;

        var password = configuration["Edulytics:MeetingDemo:Password"];
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Meeting demo reset was enabled without Edulytics:MeetingDemo:Password.");
        }

        var alreadyCompleted = await db.IdempotencyRecords
            .AsNoTracking()
            .AnyAsync(
                x =>
                    x.SchoolId == null &&
                    x.ActorUserId == Guid.Empty &&
                    x.Operation == MarkerOperation &&
                    x.IdempotencyKey == SeedVersion &&
                    x.Status == IdempotencyStatus.Completed,
                cancellationToken);

        if (alreadyCompleted)
        {
            Console.WriteLine(
                $"MEETING_DEMO_SEED_SKIPPED version={SeedVersion} reason=already-completed");
            return;
        }

        if (permanentDemo && await db.Schools.AnyAsync(cancellationToken))
        {
            throw new InvalidOperationException(
                "Permanent demo is populated without the seed marker; refusing any reset.");
        }

        Console.WriteLine($"MEETING_DEMO_SEED_BEGIN version={SeedVersion}");

        var seededSchools = new List<SeededSchool>();

        await using (var transaction =
                     await db.Database.BeginTransactionAsync(cancellationToken))
        {
            try
            {
                await ResetSchoolScopedDataAsync(db, cancellationToken);
                db.ChangeTracker.Clear();

                foreach (var definition in activeSchools)
                {
                    seededSchools.Add(
                        await SeedSchoolAsync(
                            db,
                            userManager,
                            definition,
                            password,
                            cancellationToken));
                }

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                Console.WriteLine("MEETING_DEMO_SEED_ROLLED_BACK stage=base-data");
                throw;
            }
        }

        db.ChangeTracker.Clear();

        var analytics = new AnalyticsProjectionRefreshService(
            new AnalyticsRepository(db),
            new AnalyticsProjectionBuilder());

        foreach (var school in seededSchools)
        {
            var refresh = await analytics.RefreshSchoolAsync(
                school.SchoolId,
                cancellationToken);

            if (!refresh.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Meeting demo analytics refresh failed for school {school.SchoolId:D}: {refresh.Error}.");
            }
        }

        db.IdempotencyRecords.Add(
            new IdempotencyRecord
            {
                Id = Guid.NewGuid(),
                SchoolId = null,
                ActorUserId = Guid.Empty,
                Operation = MarkerOperation,
                IdempotencyKey = SeedVersion,
                RequestHash = new string('0', 64),
                Status = IdempotencyStatus.Completed,
                ResultStatusCode = 200,
                CreatedAtUtc = DateTime.UtcNow,
                CompletedAtUtc = DateTime.UtcNow,
                ExpiresAtUtc = DateTime.UtcNow.AddYears(10),
                RowVersion = []
            });

        await db.SaveChangesAsync(cancellationToken);

        var schoolCount = await db.Schools.CountAsync(cancellationToken);
        if (!disposableCi && !permanentDemo)
        {
            // Preserve the strict twelve-school production rehearsal contract.
            if (schoolCount != Schools.Length)
            {
                throw new InvalidOperationException(
                    $"Production rehearsal verification failed: expected {Schools.Length} schools, found {schoolCount}.");
            }
        }
        else if (schoolCount != activeSchools.Length)
        {
            throw new InvalidOperationException(
                $"Disposable rehearsal verification failed: expected {activeSchools.Length} schools, found {schoolCount}.");
        }

        var seededCodes = await db.Schools
            .AsNoTracking()
            .Select(x => x.SchoolCode)
            .ToArrayAsync(cancellationToken);

        var missingCodes = activeSchools
            .Select(x => x.SchoolCode)
            .Except(seededCodes, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (missingCodes.Length > 0)
        {
            throw new InvalidOperationException(
                $"Production rehearsal verification failed: missing schools {string.Join(',', missingCodes)}.");
        }

        var classCount = await db.ClassGroups.CountAsync(cancellationToken);
        var studentCount = await db.StudentProfiles.CountAsync(cancellationToken);
        var enrollmentCount = await db.StudentEnrollments.CountAsync(cancellationToken);
        var assessmentCount = await db.Assessments.CountAsync(cancellationToken);
        var resultCount = await db.AssessmentResults.CountAsync(cancellationToken);
        var practiceCount = await db.PracticeAttempts.CountAsync(cancellationToken);
        var masteryCount = await db.StudentOutcomeMasteries.CountAsync(cancellationToken);
        var snapshotCount = await db.SchoolAnalyticsSnapshots.CountAsync(cancellationToken);

        foreach (var account in seededSchools.SelectMany(x => x.Accounts))
        {
            Console.WriteLine(
                $"MEETING_DEMO_ACCOUNT school={account.SchoolKey} role={account.Role} email={account.Email} class={account.ClassName ?? "-"}");
        }

        Console.WriteLine(
            "MEETING_DEMO_SEED_COMPLETED " +
            $"version={SeedVersion} schools={schoolCount} classes={classCount} " +
            $"students={studentCount} enrollments={enrollmentCount} " +
            $"assessments={assessmentCount} results={resultCount} " +
            $"practiceAttempts={practiceCount} masteries={masteryCount} " +
            $"schoolSnapshots={snapshotCount}");
    }

    public static async Task RepairExistingAsync(
        EdulyticsDbContext db,
        CancellationToken cancellationToken = default)
    {
        if (!string.Equals(
                Environment.GetEnvironmentVariable("RENDER_SERVICE_ID"),
                TargetRenderServiceId,
                StringComparison.Ordinal))
        {
            return;
        }

        var alreadyCompleted = await db.IdempotencyRecords
            .AsNoTracking()
            .AnyAsync(
                x =>
                    x.SchoolId == null &&
                    x.ActorUserId == Guid.Empty &&
                    x.Operation == RepairMarkerOperation &&
                    x.IdempotencyKey == RepairVersion &&
                    x.Status == IdempotencyStatus.Completed,
                cancellationToken);

        if (alreadyCompleted)
        {
            Console.WriteLine(
                $"MEETING_DEMO_REPAIR_SKIPPED version={RepairVersion} reason=already-completed");
            return;
        }

        Console.WriteLine($"MEETING_DEMO_REPAIR_BEGIN version={RepairVersion}");

        var repairedClasses = 0;
        var stillUnsupportedClasses = 0;
        var completeClasses = 0;
        var touchedSchools = new List<Guid>();

        foreach (var definition in Schools)
        {
            var school = await db.Schools
                .SingleOrDefaultAsync(
                    x => x.SchoolCode == definition.SchoolCode,
                    cancellationToken);

            if (school is null)
            {
                Console.WriteLine(
                    $"MEETING_DEMO_REPAIR_SCHOOL_SKIPPED key={definition.Key} reason=school-not-found");
                continue;
            }

            var academicYear = await db.AcademicYears
                .Where(x => x.SchoolId == school.Id)
                .OrderByDescending(x => x.StartsOn)
                .FirstOrDefaultAsync(cancellationToken);
            var subject = await db.Subjects
                .SingleOrDefaultAsync(
                    x => x.SchoolId == school.Id && x.NormalizedCode == "MATH",
                    cancellationToken);

            if (academicYear is null || subject is null)
            {
                Console.WriteLine(
                    $"MEETING_DEMO_REPAIR_SCHOOL_SKIPPED key={definition.Key} reason=academic-structure-missing");
                continue;
            }

            var term1 = await db.Terms
                .Where(
                    x =>
                        x.SchoolId == school.Id &&
                        x.AcademicYearId == academicYear.Id)
                .OrderBy(x => x.StartsOn)
                .FirstOrDefaultAsync(cancellationToken);

            if (term1 is null)
            {
                Console.WriteLine(
                    $"MEETING_DEMO_REPAIR_SCHOOL_SKIPPED key={definition.Key} reason=term-missing");
                continue;
            }

            var adoptions = await db.SchoolCurriculumAdoptions
                .Where(
                    x =>
                        x.SchoolId == school.Id &&
                        x.AcademicYearId == academicYear.Id &&
                        x.SubjectId == subject.Id &&
                        x.IsActive)
                .ToListAsync(cancellationToken);

            foreach (var adoption in adoptions)
            {
                await OfficialCurriculumOutcomeMaterializer.EnsureAsync(
                    db,
                    adoption,
                    cancellationToken);
            }

            var adoptionById = adoptions.ToDictionary(x => x.Id);
            var grades = await db.GradeLevels
                .Where(x => x.SchoolId == school.Id)
                .ToDictionaryAsync(x => x.Id, cancellationToken);
            var classGroups = await db.ClassGroups
                .Where(
                    x =>
                        x.SchoolId == school.Id &&
                        x.AcademicYearId == academicYear.Id &&
                        x.CurriculumAdoptionId.HasValue)
                .ToListAsync(cancellationToken);

            var seededClasses = new List<SeededClass>();
            foreach (var classGroup in classGroups)
            {
                if (!classGroup.CurriculumAdoptionId.HasValue ||
                    !adoptionById.TryGetValue(
                        classGroup.CurriculumAdoptionId.Value,
                        out var adoption) ||
                    !grades.TryGetValue(classGroup.GradeLevelId, out var grade))
                {
                    continue;
                }

                var level = CurriculumLevelIdentityRegistry.Find(
                    adoption.CurriculumLevelKey);
                if (level is null)
                    continue;

                seededClasses.Add(
                    new SeededClass(
                        classGroup,
                        grade,
                        adoption,
                        level));
            }

            var deepClasses = SelectDeepClasses(
                definition,
                seededClasses);

            foreach (var deepClass in deepClasses)
            {
                var hasAssessments = await db.Assessments
                    .AsNoTracking()
                    .AnyAsync(
                        x =>
                            x.SchoolId == school.Id &&
                            x.ClassGroupId == deepClass.ClassGroup.Id,
                        cancellationToken);

                if (hasAssessments)
                {
                    completeClasses++;
                    Console.WriteLine(
                        $"MEETING_DEMO_REPAIR_CLASS_SKIPPED school={school.Id:D} class={deepClass.ClassGroup.Id:D} logicalLevel={deepClass.Level.LogicalLevel} reason=already-seeded");
                    continue;
                }

                var outcomeCount = await db.LearningOutcomes
                    .AsNoTracking()
                    .CountAsync(
                        x =>
                            x.SchoolId == school.Id &&
                            x.CurriculumAdoptionId == deepClass.Adoption.Id,
                        cancellationToken);

                if (outcomeCount == 0)
                {
                    stillUnsupportedClasses++;
                    Console.WriteLine(
                        $"MEETING_DEMO_REPAIR_UNSUPPORTED school={school.Id:D} class={deepClass.ClassGroup.Id:D} logicalLevel={deepClass.Level.LogicalLevel} pathway={deepClass.Level.Pathway ?? "shared"} reason=insufficient-materialized-outcomes count={outcomeCount}");
                    continue;
                }

                var studentIds = await db.StudentEnrollments
                    .AsNoTracking()
                    .Where(
                        x =>
                            x.SchoolId == school.Id &&
                            x.AcademicYearId == academicYear.Id &&
                            x.ClassGroupId == deepClass.ClassGroup.Id)
                    .Select(x => x.StudentProfileId)
                    .ToArrayAsync(cancellationToken);

                var students = await db.StudentProfiles
                    .Where(x => studentIds.Contains(x.Id))
                    .OrderBy(x => x.StudentNumber)
                    .ToListAsync(cancellationToken);

                var teacherUserId = await db.TeacherAssignments
                    .AsNoTracking()
                    .Where(
                        x =>
                            x.SchoolId == school.Id &&
                            x.AcademicYearId == academicYear.Id &&
                            x.SubjectId == subject.Id &&
                            x.ClassGroupId == deepClass.ClassGroup.Id)
                    .Select(x => x.TeacherUserId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (students.Count == 0 || teacherUserId == Guid.Empty)
                {
                    Console.WriteLine(
                        $"MEETING_DEMO_REPAIR_CLASS_SKIPPED school={school.Id:D} class={deepClass.ClassGroup.Id:D} logicalLevel={deepClass.Level.LogicalLevel} reason=operational-links-missing");
                    continue;
                }

                await using var classTransaction = await db.Database.BeginTransactionAsync(cancellationToken);
                await SeedDeepClassDataAsync(
                    db,
                    school,
                    academicYear,
                    term1,
                    subject,
                    deepClass,
                    students,
                    teacherUserId,
                    students.Any(x => x.UserId.HasValue),
                    cancellationToken);

                await classTransaction.CommitAsync(cancellationToken);

                repairedClasses++;
                completeClasses++;
                if (!touchedSchools.Contains(school.Id))
                    touchedSchools.Add(school.Id);

                Console.WriteLine(
                    $"MEETING_DEMO_REPAIR_CLASS_COMPLETED school={school.Id:D} class={deepClass.ClassGroup.Id:D} logicalLevel={deepClass.Level.LogicalLevel} outcomes={outcomeCount}");
            }
        }

        var analytics = new AnalyticsProjectionRefreshService(
            new AnalyticsRepository(db),
            new AnalyticsProjectionBuilder());

        foreach (var schoolId in touchedSchools)
        {
            var refresh = await analytics.RefreshSchoolAsync(
                schoolId,
                cancellationToken);

            if (!refresh.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Meeting demo repair analytics refresh failed for school {schoolId:D}: {refresh.Error}.");
            }
        }

        if (stillUnsupportedClasses > 0 || completeClasses != Schools.Length * 2)
        {
            Console.WriteLine(
                $"MEETING_DEMO_REPAIR_INCOMPLETE version={RepairVersion} completeClasses={completeClasses} expectedClasses={Schools.Length * 2} unsupportedClasses={stillUnsupportedClasses}");
            return;
        }

        db.IdempotencyRecords.Add(
            new IdempotencyRecord
            {
                Id = Guid.NewGuid(),
                SchoolId = null,
                ActorUserId = Guid.Empty,
                Operation = RepairMarkerOperation,
                IdempotencyKey = RepairVersion,
                RequestHash = new string('0', 64),
                Status = IdempotencyStatus.Completed,
                ResultStatusCode = 200,
                CreatedAtUtc = DateTime.UtcNow,
                CompletedAtUtc = DateTime.UtcNow,
                ExpiresAtUtc = DateTime.UtcNow.AddYears(10),
                RowVersion = []
            });

        await db.SaveChangesAsync(cancellationToken);

        Console.WriteLine(
            $"MEETING_DEMO_REPAIR_COMPLETED version={RepairVersion} repairedClasses={repairedClasses} unsupportedClasses={stillUnsupportedClasses} touchedSchools={touchedSchools.Count}");
    }

    public static async Task RepairLessonLinksAsync(
        EdulyticsDbContext db,
        CancellationToken cancellationToken = default)
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("RENDER_SERVICE_ID"),
                TargetRenderServiceId, StringComparison.Ordinal))
            return;

        const string operation = "ProductionRehearsalLessonLinkRepair";
        const string version = "production-rehearsal-lesson-links-2026-10-02-v1";
        if (await db.IdempotencyRecords.AsNoTracking().AnyAsync(x =>
                x.SchoolId == null && x.ActorUserId == Guid.Empty &&
                x.Operation == operation && x.IdempotencyKey == version &&
                x.Status == IdempotencyStatus.Completed, cancellationToken))
            return;

        await using var transaction = db.Database.IsRelational()
            ? await db.Database.BeginTransactionAsync(cancellationToken)
            : null;
        var result = await RehearsalLessonLinkRepair.RunAsync(
            db, Schools.Select(x => x.SchoolCode).ToArray(), cancellationToken);
        db.IdempotencyRecords.Add(new IdempotencyRecord {
            Id = Guid.NewGuid(), SchoolId = null, ActorUserId = Guid.Empty,
            Operation = operation, IdempotencyKey = version, RequestHash = new string('0', 64),
            Status = IdempotencyStatus.Completed, ResultStatusCode = 200,
            CreatedAtUtc = DateTime.UtcNow, CompletedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddYears(10), RowVersion = []
        });
        await db.SaveChangesAsync(cancellationToken);
        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);
        Console.WriteLine($"MEETING_DEMO_LESSON_LINK_REPAIR items={result.Items} attempts={result.Attempts}");
    }

    private static async Task ResetSchoolScopedDataAsync(
        EdulyticsDbContext db,
        CancellationToken cancellationToken)
    {
        const string sql = """
DELETE FROM "OutboxRequeueAudits";
DELETE FROM "NotificationDeliveryJobs";
DELETE FROM "UserNotifications";
DELETE FROM "ReportExportJobs";
DELETE FROM "ImportValidationErrors";
DELETE FROM "ImportBatches";
DELETE FROM "BillingRefunds";
DELETE FROM "BankTransferPayments";
DELETE FROM "BillingInvoiceLines";
DELETE FROM "BillingInvoices";
DELETE FROM "SchoolBillingProfiles";
DELETE FROM "SubscriptionSeatChanges";
DELETE FROM "SchoolSubscriptions";
DELETE FROM "DemoAccesses";
DELETE FROM "DemoRequests";
DELETE FROM "AuditLogs" WHERE "SchoolId" IS NOT NULL;
DELETE FROM "IdempotencyRecords" WHERE "SchoolId" IS NOT NULL;
DELETE FROM "OutboxMessages" WHERE "SchoolId" IS NOT NULL;
DELETE FROM "AnalyticsRefreshStates";

DELETE FROM "AdaptivePracticeTurns";
DELETE FROM "AdaptiveDecisionSnapshots";
DELETE FROM "AdaptivePracticeShadowObservations";
DELETE FROM "StudentMisconceptionStates";
DELETE FROM "StudentRepresentationFluencyStates";
DELETE FROM "AdaptivePracticeSessions";

DELETE FROM "PracticeResponses";
DELETE FROM "LearningEvidence";
DELETE FROM "StudentItemExposures";
DELETE FROM "PracticeAttemptItems";
DELETE FROM "PracticeAttempts";
DELETE FROM "AssessmentItemOutcomes";
DELETE FROM "AssessmentItems";

DELETE FROM "StudentOutcomeMasteries";
DELETE FROM "ClassOutcomeSummaries";
DELETE FROM "ClassTopicSummaries";
DELETE FROM "ClassAssessmentTrends";
DELETE FROM "SchoolAnalyticsSnapshots";

DELETE FROM "AssessmentTaskResponses";
DELETE FROM "AssessmentAttempts";
DELETE FROM "StudentAnswers";
DELETE FROM "AssessmentResults";
DELETE FROM "QuestionLearningOutcomes";
DELETE FROM "AssessmentQuestions";
DELETE FROM "Assessments";

DELETE FROM "LearningLessonTranslations";
DELETE FROM "LearningLessonOutcomes";
DELETE FROM "LearningLessons";

DELETE FROM "TeacherAssignments";
DELETE FROM "SubjectSupervisorAssignments";
DELETE FROM "StudentEnrollments";
DELETE FROM "LearningOutcomes";
DELETE FROM "CurriculumTopics";
DELETE FROM "ClassGroups";
DELETE FROM "SchoolCurriculumAdoptions";
DELETE FROM "AcademicYearProgramOfferings";
DELETE FROM "Terms";
DELETE FROM "StudentProfiles";
DELETE FROM "GradeLevels";
DELETE FROM "Subjects";
DELETE FROM "AcademicPrograms";
DELETE FROM "AcademicYears";

DELETE FROM "AspNetUserTokens"
WHERE "UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "SchoolId" IS NOT NULL);
DELETE FROM "AspNetUserLogins"
WHERE "UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "SchoolId" IS NOT NULL);
DELETE FROM "AspNetUserClaims"
WHERE "UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "SchoolId" IS NOT NULL);
DELETE FROM "AspNetUserRoles"
WHERE "UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "SchoolId" IS NOT NULL);
DELETE FROM "AspNetUsers" WHERE "SchoolId" IS NOT NULL;

DELETE FROM "CurriculumLessonContentTranslations"
WHERE "CurriculumLessonContentId" IN (
    SELECT c."Id"
    FROM "CurriculumLessonContents" c
    JOIN "CurriculumFrameworkVersions" v ON v."Id" = c."FrameworkVersionId"
    JOIN "CurriculumFrameworks" f ON f."Id" = v."FrameworkId"
    WHERE f."OwnerSchoolId" IS NOT NULL
);
DELETE FROM "CurriculumLessonContents"
WHERE "FrameworkVersionId" IN (
    SELECT v."Id"
    FROM "CurriculumFrameworkVersions" v
    JOIN "CurriculumFrameworks" f ON f."Id" = v."FrameworkId"
    WHERE f."OwnerSchoolId" IS NOT NULL
);
DELETE FROM "CurriculumPedagogicalLessonOutcomes"
WHERE "FrameworkVersionId" IN (
    SELECT v."Id"
    FROM "CurriculumFrameworkVersions" v
    JOIN "CurriculumFrameworks" f ON f."Id" = v."FrameworkId"
    WHERE f."OwnerSchoolId" IS NOT NULL
);
DELETE FROM "CurriculumPedagogicalLessons"
WHERE "FrameworkVersionId" IN (
    SELECT v."Id"
    FROM "CurriculumFrameworkVersions" v
    JOIN "CurriculumFrameworks" f ON f."Id" = v."FrameworkId"
    WHERE f."OwnerSchoolId" IS NOT NULL
);
DELETE FROM "CurriculumPackNodeLinks"
WHERE "FrameworkVersionId" IN (
    SELECT v."Id"
    FROM "CurriculumFrameworkVersions" v
    JOIN "CurriculumFrameworks" f ON f."Id" = v."FrameworkId"
    WHERE f."OwnerSchoolId" IS NOT NULL
);
DELETE FROM "CurriculumPackContentNodes"
WHERE "FrameworkVersionId" IN (
    SELECT v."Id"
    FROM "CurriculumFrameworkVersions" v
    JOIN "CurriculumFrameworks" f ON f."Id" = v."FrameworkId"
    WHERE f."OwnerSchoolId" IS NOT NULL
);
DELETE FROM "CurriculumPackImportStates"
WHERE "FrameworkVersionId" IN (
    SELECT v."Id"
    FROM "CurriculumFrameworkVersions" v
    JOIN "CurriculumFrameworks" f ON f."Id" = v."FrameworkId"
    WHERE f."OwnerSchoolId" IS NOT NULL
);
DELETE FROM "CurriculumFrameworkVersions"
WHERE "FrameworkId" IN (
    SELECT "Id" FROM "CurriculumFrameworks" WHERE "OwnerSchoolId" IS NOT NULL
);
DELETE FROM "CurriculumFrameworks" WHERE "OwnerSchoolId" IS NOT NULL;

DELETE FROM "Schools";
""";

        await db.Database.ExecuteSqlRawAsync(sql, cancellationToken);

        Console.WriteLine(
            "MEETING_DEMO_RESET_COMPLETED scope=school-operational-data globalCurriculum=preserved roles=preserved");
    }

    private static async Task<SeededSchool> SeedSchoolAsync(
        EdulyticsDbContext db,
        UserManager<ApplicationUser> userManager,
        SchoolDefinition definition,
        string password,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = definition.Name,
            SchoolCode = definition.SchoolCode,
            NormalizedSchoolCode = definition.SchoolCode.ToUpperInvariant(),
            Status = SchoolStatus.Active,
            CountryCode = definition.CountryCode,
            City = definition.City,
            ContactEmail = $"{definition.Key}.school@edulytiks.com",
            DefaultCulture = definition.DefaultCulture,
            TimeZoneId = definition.TimeZoneId,
            CreatedAtUtc = now.AddMonths(-8),
            UpdatedAtUtc = now,
            RowVersion = []
        };

        db.Schools.Add(school);

        var academicYear = new AcademicYear
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "2026/2027",
            StartsOn = new DateOnly(2026, 9, 1),
            EndsOn = new DateOnly(2027, 6, 30),
            Status = AcademicStructureStatus.Active,
            CreatedAtUtc = now.AddMonths(-3),
            UpdatedAtUtc = now,
            RowVersion = []
        };

        var program = new AcademicProgram
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = definition.ProgramName,
            Code = definition.ProgramCode,
            NormalizedCode = definition.ProgramCode.ToUpperInvariant(),
            Status = AcademicStructureStatus.Active,
            IsDefault = true,
            CreatedAtUtc = now.AddMonths(-3),
            UpdatedAtUtc = now,
            RowVersion = []
        };

        var subject = new Subject
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "Mathematics",
            Code = "MATH",
            NormalizedCode = "MATH",
            Status = AcademicStructureStatus.Active,
            RowVersion = []
        };

        db.AcademicYears.Add(academicYear);
        db.AcademicPrograms.Add(program);
        db.Subjects.Add(subject);

        db.Terms.AddRange(
            new Term
            {
                Id = Guid.NewGuid(),
                SchoolId = school.Id,
                AcademicYearId = academicYear.Id,
                Name = "Term 1",
                StartsOn = new DateOnly(2026, 9, 1),
                EndsOn = new DateOnly(2026, 12, 18),
                Status = AcademicStructureStatus.Active
            },
            new Term
            {
                Id = Guid.NewGuid(),
                SchoolId = school.Id,
                AcademicYearId = academicYear.Id,
                Name = "Term 2",
                StartsOn = new DateOnly(2027, 1, 4),
                EndsOn = new DateOnly(2027, 3, 26),
                Status = AcademicStructureStatus.Active
            },
            new Term
            {
                Id = Guid.NewGuid(),
                SchoolId = school.Id,
                AcademicYearId = academicYear.Id,
                Name = "Term 3",
                StartsOn = new DateOnly(2027, 4, 5),
                EndsOn = new DateOnly(2027, 6, 30),
                Status = AcademicStructureStatus.Active
            });

        db.AcademicYearProgramOfferings.Add(
            new AcademicYearProgramOffering
            {
                Id = Guid.NewGuid(),
                SchoolId = school.Id,
                AcademicYearId = academicYear.Id,
                AcademicProgramId = program.Id,
                IsOffered = true,
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                RowVersion = []
            });

        await db.SaveChangesAsync(cancellationToken);

        var framework = await db.CurriculumFrameworks
            .AsNoTracking()
            .SingleAsync(
                x =>
                    x.OwnerSchoolId == null &&
                    x.Code == definition.PackCode &&
                    x.IsActive,
                cancellationToken);

        var version = await db.CurriculumFrameworkVersions
            .AsNoTracking()
            .Where(x => x.FrameworkId == framework.Id && x.IsActive)
            .OrderByDescending(x => x.UpdatedAtUtc)
            .FirstAsync(cancellationToken);

        var levels = CurriculumLevelIdentityRegistry
            .ForPack(definition.PackCode)
            .Where(
                x =>
                    x.LogicalLevel >= definition.MinimumLogicalLevel &&
                    x.LogicalLevel <= definition.MaximumLogicalLevel)
            // Disposable US-CCSS fixture: opt into a specific HS course only under
            // GitHub Actions isolated rehearsal. Never change real-school adoption.
            .Where(x =>
                definition.PackCode != MathematicsCurriculumPackRegistry.CommonCoreCode ||
                x.LogicalLevel <= 9 ||
                (string.Equals(Environment.GetEnvironmentVariable("GITHUB_ACTIONS"),
                      "true", StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL"),
                      "true", StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_G12_PRECALC"),
                      "true", StringComparison.OrdinalIgnoreCase) &&
                   (x.CourseCode == "ALG1" || x.CourseCode == "PRECALC")) ||
                  x.CourseCode == (
                    string.Equals(Environment.GetEnvironmentVariable("GITHUB_ACTIONS"),
                        "true", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL"),
                        "true", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_G11_ALG2"),
                        "true", StringComparison.OrdinalIgnoreCase)
                        ? "ALG2" :
                    string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_G10_GEOMETRY"),
                        "true", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(Environment.GetEnvironmentVariable("GITHUB_ACTIONS"),
                        "true", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL"),
                        "true", StringComparison.OrdinalIgnoreCase)
                        ? "GEO" : "ALG1"))
            .ToArray();

        if (levels.Length == 0)
        {
            throw new InvalidOperationException(
                $"No curriculum levels registered for {definition.PackCode} " +
                $"stage={definition.StageKey} range={definition.MinimumLogicalLevel}-{definition.MaximumLogicalLevel}.");
        }

        var gradeByLogicalLevel = new Dictionary<int, GradeLevel>();
        var usedGradeNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var logicalLevel in levels.Select(x => x.LogicalLevel).Distinct().OrderBy(x => x))
        {
            var representative = levels.First(x => x.LogicalLevel == logicalLevel);
            var gradeName = representative.Label;

            if (!usedGradeNames.Add(gradeName))
            {
                gradeName = $"{representative.Label} — Level {logicalLevel}";
                if (!usedGradeNames.Add(gradeName))
                {
                    throw new InvalidOperationException(
                        $"Unable to create a unique grade name for {definition.PackCode} logical level {logicalLevel}.");
                }
            }

            var grade = new GradeLevel
            {
                Id = Guid.NewGuid(),
                SchoolId = school.Id,
                Name = gradeName,
                Order = logicalLevel
            };
            gradeByLogicalLevel[logicalLevel] = grade;
            db.GradeLevels.Add(grade);
        }

        await db.SaveChangesAsync(cancellationToken);

        var classes = new List<SeededClass>();
        foreach (var level in levels.OrderBy(x => x.LogicalLevel).ThenBy(x => x.Pathway ?? string.Empty))
        {
            var grade = gradeByLogicalLevel[level.LogicalLevel];
            var adoption = new SchoolCurriculumAdoption
            {
                Id = Guid.NewGuid(),
                SchoolId = school.Id,
                AcademicYearId = academicYear.Id,
                AcademicProgramId = program.Id,
                GradeLevelId = grade.Id,
                SubjectId = subject.Id,
                FrameworkVersionId = version.Id,
                CurriculumLevelKey = level.Key,
                CurriculumLogicalLevel = level.LogicalLevel,
                CurriculumLevelLabel = level.Label,
                CurriculumStage = level.Stage,
                CurriculumPathway = level.Pathway,
                IsPrimary = true,
                IsActive = true,
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                RowVersion = []
            };

            var pathToken = PathToken(level.Pathway);
            var courseToken = string.IsNullOrWhiteSpace(level.CourseCode)
                ? string.Empty : $"-{level.CourseCode}";
            var classCode = $"L{level.LogicalLevel:D2}-{pathToken}{courseToken}-A";
            var className = string.IsNullOrWhiteSpace(level.Pathway)
                ? $"{level.Label} — A"
                : $"{level.Label} — {level.Pathway}" +
                  (string.IsNullOrWhiteSpace(level.CourseCode)
                      ? " — A" : $" — Level {level.LogicalLevel} — A");

            var classGroup = new ClassGroup
            {
                Id = Guid.NewGuid(),
                SchoolId = school.Id,
                AcademicYearId = academicYear.Id,
                AcademicProgramId = program.Id,
                GradeLevelId = grade.Id,
                CurriculumAdoptionId = adoption.Id,
                Name = Compact(className, 150),
                NormalizedName = Compact(className, 150).ToUpperInvariant(),
                Code = classCode,
                NormalizedCode = classCode.ToUpperInvariant(),
                Status = AcademicStructureStatus.Active,
                RowVersion = []
            };

            db.SchoolCurriculumAdoptions.Add(adoption);
            db.ClassGroups.Add(classGroup);
            classes.Add(new SeededClass(classGroup, grade, adoption, level));
        }

        await db.SaveChangesAsync(cancellationToken);

        var adminEmail = $"{definition.Key}.admin@edulytiks.com";
        var supervisorEmail = $"{definition.Key}.supervisor@edulytiks.com";
        var primaryTeacherEmail = $"{definition.Key}.teacher.primary@edulytiks.com";
        var secondaryTeacherEmail = $"{definition.Key}.teacher.secondary@edulytiks.com";
        var primaryStudentEmail = $"{definition.Key}.student.primary@edulytiks.com";
        var secondaryStudentEmail = $"{definition.Key}.student.secondary@edulytiks.com";

        var admin = await CreateDemoUserAsync(
            userManager, school.Id, adminEmail, RoleNames.SchoolAdmin, password);
        var supervisor = await CreateDemoUserAsync(
            userManager, school.Id, supervisorEmail, RoleNames.SubjectSupervisor, password);
        var primaryTeacher = await CreateDemoUserAsync(
            userManager, school.Id, primaryTeacherEmail, RoleNames.Teacher, password);
        var secondaryTeacher = await CreateDemoUserAsync(
            userManager, school.Id, secondaryTeacherEmail, RoleNames.Teacher, password);
        var primaryStudent = await CreateDemoUserAsync(
            userManager, school.Id, primaryStudentEmail, RoleNames.Student, password);
        var secondaryStudent = await CreateDemoUserAsync(
            userManager, school.Id, secondaryStudentEmail, RoleNames.Student, password);

        // SubjectSupervisor role assignment is authoritative here. The PostgreSQL
        // trigger installed by AutoAssignMathSupervisorsAndRefreshMastery creates
        // the Mathematics SubjectSupervisorAssignment automatically.
        foreach (var seededClass in classes)
        {
            db.TeacherAssignments.Add(
                new TeacherAssignment
                {
                    Id = Guid.NewGuid(),
                    SchoolId = school.Id,
                    TeacherUserId = seededClass.Level.LogicalLevel <= 6
                        ? primaryTeacher.Id
                        : secondaryTeacher.Id,
                    ClassGroupId = seededClass.ClassGroup.Id,
                    SubjectId = subject.Id,
                    AcademicYearId = academicYear.Id,
                    CreatedAtUtc = now
                });
        }

        var primaryLoginClass = SelectLoginClass(
            classes,
            definition.PrimaryLoginLogicalLevel,
            // In disposable G5-G7 and G9 rehearsals the login student's
            // adoption must be General, not the alphabetically first Advanced
            // class. This exact CI/environment/database guard never modifies
            // permanent demo or production school pathway selection.
            (definition.Key == "uae-primary" ||
             definition.Key == "uae-secondary") &&
            string.Equals(Environment.GetEnvironmentVariable("GITHUB_ACTIONS"),
                "true", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL"),
                "true", StringComparison.OrdinalIgnoreCase) &&
            ((definition.Key == "uae-primary" &&
              (string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL_PROGRAMME"),
                  "UAE-G5", StringComparison.Ordinal) ||
               string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL_PROGRAMME"),
                  "UAE-G6", StringComparison.Ordinal) ||
               string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL_PROGRAMME"),
                  "UAE-G7", StringComparison.Ordinal))) ||
             (definition.Key == "uae-secondary" &&
              (string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL_PROGRAMME"),
                  "UAE-G9", StringComparison.Ordinal) ||
               (string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL_PROGRAMME"),
                   "UAE-G10", StringComparison.Ordinal) &&
                string.Equals(new NpgsqlConnectionStringBuilder(
                    db.Database.GetDbConnection().ConnectionString).Host,
                    "127.0.0.1", StringComparison.Ordinal))))) &&
            string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                "Staging", StringComparison.Ordinal) &&
            string.Equals(db.Database.GetDbConnection().Database,
                "edulytics_clean_ci", StringComparison.Ordinal)
                ? "General"
                : null);

        var secondaryLoginClass = SelectLoginClass(
            classes,
            definition.SecondaryLoginLogicalLevel,
            definition.SecondaryLoginPathway);

        var studentsByClass = new Dictionary<Guid, List<StudentProfile>>();
        var schoolStudentSequence = 0;

        foreach (var seededClass in classes)
        {
            var students = new List<StudentProfile>(25);

            for (var index = 0; index < 25; index++)
            {
                schoolStudentSequence++;

                var userId = index == 0 && seededClass.ClassGroup.Id == primaryLoginClass.ClassGroup.Id
                    ? primaryStudent.Id
                    : index == 0 && seededClass.ClassGroup.Id == secondaryLoginClass.ClassGroup.Id
                        ? secondaryStudent.Id
                        : (Guid?)null;

                var firstName = FirstNames[index % FirstNames.Length];
                var lastName = LastNames[(index + seededClass.Level.LogicalLevel) % LastNames.Length];
                var number = $"{definition.Key[..Math.Min(definition.Key.Length, 4)].ToUpperInvariant()}-{schoolStudentSequence:D4}";

                var profile = new StudentProfile
                {
                    Id = Guid.NewGuid(),
                    SchoolId = school.Id,
                    UserId = userId,
                    StudentNumber = number,
                    NormalizedStudentNumber = number,
                    FirstName = firstName,
                    LastName = lastName,
                    DisplayName = $"{firstName} {lastName}",
                    Status = AcademicStructureStatus.Active,
                    IsArchived = false,
                    CreatedAtUtc = now.AddMonths(-2),
                    UpdatedAtUtc = now,
                    RowVersion = []
                };

                students.Add(profile);
                db.StudentProfiles.Add(profile);
                db.StudentEnrollments.Add(
                    new StudentEnrollment
                    {
                        Id = Guid.NewGuid(),
                        SchoolId = school.Id,
                        StudentProfileId = profile.Id,
                        ClassGroupId = seededClass.ClassGroup.Id,
                        AcademicYearId = academicYear.Id,
                        EnrolledAtUtc = now.AddMonths(-1)
                    });
            }

            studentsByClass[seededClass.ClassGroup.Id] = students;
        }

        await db.SaveChangesAsync(cancellationToken);

        foreach (var seededClass in classes)
        {
            await OfficialCurriculumOutcomeMaterializer.EnsureAsync(
                db,
                seededClass.Adoption,
                cancellationToken);
        }

        var term1 = await db.Terms
            .SingleAsync(
                x =>
                    x.SchoolId == school.Id &&
                    x.AcademicYearId == academicYear.Id &&
                    x.Name == "Term 1",
                cancellationToken);

        foreach (var deepClass in SelectDeepClasses(definition, classes))
        {
            var teacher = deepClass.Level.LogicalLevel <= 6
                ? primaryTeacher
                : secondaryTeacher;

            await SeedDeepClassDataAsync(
                db,
                school,
                academicYear,
                term1,
                subject,
                deepClass,
                studentsByClass[deepClass.ClassGroup.Id],
                teacher.Id,
                deepClass.ClassGroup.Id == primaryLoginClass.ClassGroup.Id ||
                deepClass.ClassGroup.Id == secondaryLoginClass.ClassGroup.Id,
                cancellationToken);
        }

        db.AuditLogs.AddRange(
            new AuditLog
            {
                Id = Guid.NewGuid(),
                SchoolId = school.Id,
                ActorUserId = supervisor.Id,
                ActorRole = RoleNames.SubjectSupervisor,
                Action = "Demo.CurriculumConfigured",
                EntityType = "School",
                EntityId = school.Id.ToString("D"),
                OccurredAtUtc = now.AddDays(-21),
                CorrelationId = $"demo-{definition.Key}-curriculum",
                IpAddress = "127.0.0.1",
                UserAgent = "Edulytics Demo Seeder",
                OldValuesJson = "{}",
                NewValuesJson = "{\"status\":\"configured\"}",
                ResultSummary = "Curriculum, grades and classes configured for the meeting dataset.",
                Source = "MeetingDemoSeed",
                Feature = "Curriculum"
            },
            new AuditLog
            {
                Id = Guid.NewGuid(),
                SchoolId = school.Id,
                ActorUserId = primaryTeacher.Id,
                ActorRole = RoleNames.Teacher,
                Action = "Demo.AssessmentsPublished",
                EntityType = "School",
                EntityId = school.Id.ToString("D"),
                OccurredAtUtc = now.AddDays(-3),
                CorrelationId = $"demo-{definition.Key}-assessment",
                IpAddress = "127.0.0.1",
                UserAgent = "Edulytics Demo Seeder",
                OldValuesJson = "{}",
                NewValuesJson = "{\"status\":\"published\"}",
                ResultSummary = "Representative assessments and results published.",
                Source = "MeetingDemoSeed",
                Feature = "Assessments"
            });

        await db.SaveChangesAsync(cancellationToken);

        Console.WriteLine(
            $"MEETING_DEMO_SCHOOL_COMPLETED key={definition.Key} schoolId={school.Id:D} classes={classes.Count} students={studentsByClass.Values.Sum(x => x.Count)}");

        var accounts = new[]
        {
            new DemoAccount(definition.Key, RoleNames.SchoolAdmin, adminEmail, null),
            new DemoAccount(definition.Key, RoleNames.SubjectSupervisor, supervisorEmail, null),
            new DemoAccount(definition.Key, $"{RoleNames.Teacher}-Primary", primaryTeacherEmail, primaryLoginClass.ClassGroup.Name),
            new DemoAccount(definition.Key, $"{RoleNames.Teacher}-Secondary", secondaryTeacherEmail, secondaryLoginClass.ClassGroup.Name),
            new DemoAccount(definition.Key, $"{RoleNames.Student}-Primary", primaryStudentEmail, primaryLoginClass.ClassGroup.Name),
            new DemoAccount(definition.Key, $"{RoleNames.Student}-Secondary", secondaryStudentEmail, secondaryLoginClass.ClassGroup.Name)
        };

        return new SeededSchool(school.Id, accounts);
    }

    private static async Task SeedDeepClassDataAsync(
        EdulyticsDbContext db,
        School school,
        AcademicYear academicYear,
        Term term,
        Subject subject,
        SeededClass seededClass,
        IReadOnlyList<StudentProfile> students,
        Guid teacherUserId,
        bool seedPrivateHistory,
        CancellationToken cancellationToken)
    {
        var outcomes = await db.LearningOutcomes
            .AsNoTracking()
            .Where(
                x =>
                    x.SchoolId == school.Id &&
                    x.CurriculumAdoptionId == seededClass.Adoption.Id)
            .OrderBy(x => x.TopicId)
            .ThenBy(x => x.Order)
            .ToListAsync(cancellationToken);

        if (outcomes.Count == 0)
        {
            Console.WriteLine(
                $"MEETING_DEMO_DEEP_SKIPPED school={school.Id:D} class={seededClass.ClassGroup.Id:D} logicalLevel={seededClass.Level.LogicalLevel} pathway={seededClass.Level.Pathway ?? "shared"} reason=insufficient-materialized-outcomes count={outcomes.Count}");
            return;
        }

        var selectedOutcomes = outcomes
            .GroupBy(x => x.TopicId)
            .OrderByDescending(x => x.Count())
            .ThenBy(x => x.Key)
            .FirstOrDefault(x => x.Count() >= 5)?
            .Take(5)
            .ToArray()
            ?? outcomes.Take(5).ToArray();

        var topicId = selectedOutcomes[0].TopicId;
        var lessonId = await ResolveLessonIdAsync(
            db,
            seededClass.Adoption,
            selectedOutcomes,
            cancellationToken);

        var generatedByAssessment = new List<IReadOnlyList<GeneratedMathematicsItem>>();
        var assessmentDates = new[]
        {
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-28)),
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-14)),
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-3)),
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3))
        };
        var titles = new[]
        {
            "Baseline Diagnostic",
            "Unit Checkpoint",
            "Term 1 Mathematics Assessment",
            "Next Learning Check"
        };

        for (var assessmentIndex = 0; assessmentIndex < 4; assessmentIndex++)
        {
            var generated = GenerateQuestionBatch(
                school.Id,
                seededClass.Adoption,
                topicId,
                lessonId,
                selectedOutcomes,
                AssessmentPurpose.TeacherAssessment,
                StableSeed($"{school.Id:N}|{seededClass.ClassGroup.Id:N}|assessment|{assessmentIndex}"));

            generatedByAssessment.Add(generated);

            var assessment = new Assessment
            {
                Id = Guid.NewGuid(),
                SchoolId = school.Id,
                SubjectId = subject.Id,
                ClassGroupId = seededClass.ClassGroup.Id,
                AcademicYearId = academicYear.Id,
                TermId = term.Id,
                Title = titles[assessmentIndex],
                AssessmentDate = assessmentDates[assessmentIndex],
                MaxScore = 50m,
                Status = assessmentIndex == 3
                    ? AssessmentStatus.Open
                    : AssessmentStatus.Closed,
                TargetType = AssessmentTargetType.Class,
                TargetStudentProfileId = null,
                DeliveryMode = assessmentIndex is 1 or 3
                    ? AssessmentDeliveryMode.Online
                    : AssessmentDeliveryMode.Offline,
                DifficultyBand = assessmentIndex == 3
                    ? AssessmentDifficultyBand.Stretch
                    : AssessmentDifficultyBand.AtClassLevel,
                CreatedByUserId = teacherUserId,
                CreatedAtUtc = UtcAt(assessmentDates[assessmentIndex], new TimeOnly(8, 0)).AddDays(-3),
                UpdatedAtUtc = DateTime.UtcNow,
                RowVersion = []
            };

            db.Assessments.Add(assessment);

            foreach (var pair in generated.Select((value, index) => (value, index)))
            {
                var item = pair.value.Item;
                var question = new AssessmentQuestion
                {
                    Id = item.Id,
                    SchoolId = school.Id,
                    AssessmentId = assessment.Id,
                    Prompt = item.Prompt,
                    MaxScore = 10m,
                    Order = pair.index + 1
                };

                db.AssessmentItems.Add(item);
                db.AssessmentItemOutcomes.Add(pair.value.OutcomeLink);
                db.AssessmentQuestions.Add(question);
                db.QuestionLearningOutcomes.Add(
                    new QuestionLearningOutcome
                    {
                        Id = Guid.NewGuid(),
                        SchoolId = school.Id,
                        AssessmentQuestionId = question.Id,
                        LearningOutcomeId = pair.value.OutcomeLink.LearningOutcomeId
                    });
            }

            if (assessment.Status == AssessmentStatus.Closed)
            {
                foreach (var studentPair in students.Select((value, index) => (value, index)))
                {
                    var resultId = Guid.NewGuid();
                    var questionScores = new decimal[generated.Count];

                    for (var questionIndex = 0; questionIndex < generated.Count; questionIndex++)
                    {
                        questionScores[questionIndex] = FormalQuestionScore(
                            studentPair.index,
                            questionIndex,
                            assessmentIndex,
                            seededClass.Level.LogicalLevel);
                    }

                    var score = questionScores.Sum();
                    var percentage = decimal.Round(score / 50m * 100m, 2);

                    db.AssessmentResults.Add(
                        new AssessmentResult
                        {
                            Id = resultId,
                            SchoolId = school.Id,
                            AssessmentId = assessment.Id,
                            StudentProfileId = studentPair.value.Id,
                            Score = score,
                            Percentage = percentage,
                            EnteredByUserId = teacherUserId,
                            EnteredAtUtc = UtcAt(assessment.AssessmentDate, new TimeOnly(15, 30)),
                            UpdatedAtUtc = UtcAt(assessment.AssessmentDate, new TimeOnly(15, 30)),
                            RowVersion = []
                        });

                    for (var questionIndex = 0; questionIndex < generated.Count; questionIndex++)
                    {
                        var item = generated[questionIndex].Item;
                        var qScore = questionScores[questionIndex];

                        db.StudentAnswers.Add(
                            new StudentAnswer
                            {
                                Id = Guid.NewGuid(),
                                SchoolId = school.Id,
                                AssessmentResultId = resultId,
                                AssessmentQuestionId = item.Id,
                                ResponseText = qScore >= 8m
                                    ? item.CorrectAnswer
                                    : "Demo learner response",
                                Score = qScore,
                                UpdatedAtUtc = UtcAt(assessment.AssessmentDate, new TimeOnly(15, 25))
                            });
                    }
                }
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        var practiceItems = generatedByAssessment[1];
        foreach (var studentPair in students.Select((value, index) => (value, index)))
        {
            await AddPracticeAttemptAsync(
                db,
                school.Id,
                seededClass.Adoption.Id,
                lessonId,
                studentPair.value,
                practiceItems,
                studentPair.index,
                seededClass.Level.LogicalLevel,
                isPrivate: false,
                attemptOffsetDays: 7 + studentPair.index % 5,
                cancellationToken);
        }

        if (seedPrivateHistory)
        {
            var linkedStudent = students.Single(x => x.UserId.HasValue);

            await AddPracticeAttemptAsync(
                db,
                school.Id,
                seededClass.Adoption.Id,
                lessonId,
                linkedStudent,
                practiceItems,
                2,
                seededClass.Level.LogicalLevel,
                isPrivate: true,
                attemptOffsetDays: 5,
                cancellationToken);

            await AddPracticeAttemptAsync(
                db,
                school.Id,
                seededClass.Adoption.Id,
                lessonId,
                linkedStudent,
                practiceItems,
                8,
                seededClass.Level.LogicalLevel,
                isPrivate: true,
                attemptOffsetDays: 1,
                cancellationToken);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task AddPracticeAttemptAsync(
        EdulyticsDbContext db,
        Guid schoolId,
        Guid adoptionId,
        Guid? lessonId,
        StudentProfile student,
        IReadOnlyList<GeneratedMathematicsItem> items,
        int studentIndex,
        int logicalLevel,
        bool isPrivate,
        int attemptOffsetDays,
        CancellationToken cancellationToken)
    {
        var started = DateTime.UtcNow
            .AddDays(-attemptOffsetDays)
            .AddMinutes(-(studentIndex % 17));

        var attempt = new PracticeAttempt
        {
            Id = Guid.NewGuid(),
            SchoolId = schoolId,
            StudentProfileId = student.Id,
            CurriculumAdoptionId = adoptionId,
            CurriculumPedagogicalLessonId = lessonId,
            IsPrivate = isPrivate,
            Status = PracticeAttemptStatus.Submitted,
            StartedAtUtc = started,
            SubmittedAtUtc = started.AddMinutes(18),
            Score = 0m,
            MaxScore = items.Count,
            Percentage = 0m,
            RowVersion = []
        };

        db.PracticeAttempts.Add(attempt);

        var earned = 0m;
        foreach (var pair in items.Select((value, index) => (value, index)))
        {
            var item = pair.value.Item;
            var roll = (
                studentIndex * 17 +
                pair.index * 23 +
                logicalLevel * 11 +
                (isPrivate ? 13 : 0)) % 100;

            var target = Math.Clamp(
                55 + (studentIndex * 7 % 35) + (isPrivate ? 5 : 0),
                40,
                95);

            var correct = roll < target;
            var score = correct ? 1m : 0m;
            earned += score;

            var attemptItem = new PracticeAttemptItem
            {
                Id = Guid.NewGuid(),
                SchoolId = schoolId,
                PracticeAttemptId = attempt.Id,
                AssessmentItemId = item.Id,
                Order = pair.index + 1,
                MaxScore = 1m
            };

            db.PracticeAttemptItems.Add(attemptItem);
            db.PracticeResponses.Add(
                new PracticeResponse
                {
                    Id = Guid.NewGuid(),
                    SchoolId = schoolId,
                    PracticeAttemptItemId = attemptItem.Id,
                    Answer = correct ? item.CorrectAnswer : "Demo learner response",
                    IsCorrect = correct,
                    Score = score,
                    Feedback = correct
                        ? "Correct. The method is secure."
                        : "Review the worked solution and try an equivalent problem.",
                    AnsweredAtUtc = started.AddMinutes(4 + pair.index * 2)
                });

            db.StudentItemExposures.Add(
                new StudentItemExposure
                {
                    Id = Guid.NewGuid(),
                    SchoolId = schoolId,
                    StudentProfileId = student.Id,
                    AssessmentItemId = item.Id,
                    ExposureFingerprint = item.ExposureFingerprint,
                    ExposedAtUtc = started.AddMinutes(pair.index)
                });

            if (!isPrivate)
            {
                db.LearningEvidence.Add(
                    new LearningEvidence
                    {
                        Id = Guid.NewGuid(),
                        SchoolId = schoolId,
                        StudentProfileId = student.Id,
                        LearningOutcomeId = pair.value.OutcomeLink.LearningOutcomeId,
                        PracticeAttemptId = attempt.Id,
                        AssessmentItemId = item.Id,
                        EvidenceType = LearningEvidenceType.Practice,
                        Difficulty = item.Difficulty,
                        IsCorrect = correct,
                        Score = score,
                        MaxScore = 1m,
                        OccurredAtUtc = started.AddMinutes(4 + pair.index * 2)
                    });
            }
        }

        attempt.Score = earned;
        attempt.Percentage = items.Count == 0
            ? 0m
            : decimal.Round(earned / items.Count * 100m, 2);

        await Task.CompletedTask;
    }

    private static IReadOnlyList<GeneratedMathematicsItem> GenerateQuestionBatch(
        Guid schoolId,
        SchoolCurriculumAdoption adoption,
        Guid topicId,
        Guid? lessonId,
        IReadOnlyList<LearningOutcome> outcomes,
        AssessmentPurpose purpose,
        int seed)
    {
        var profiles = outcomes
            .Select(
                outcome =>
                    new MathematicsOutcomeGenerationProfile(
                        outcome.Id,
                        outcome.Code,
                        [MathematicsGeneratorFamily.CurriculumContextCheck])
                    {
                        GenerationContext = outcome.Description,
                        IsContextualAssisted = true
                    })
            .ToArray();

        var blueprint = new AssessmentBlueprintEngine().Build(new AssessmentBlueprintRequest(
            schoolId,
            adoption.Id,
            adoption.CurriculumLevelKey!,
            topicId,
            lessonId,
            outcomes.Select(outcome => outcome.Id).ToArray(),
            null,
            purpose,
            5,
            new AssessmentDifficultyPolicy(40, 40, 20),
            []));

        return new UniversalMathematicsQuestionGenerationEngine()
            .Generate(
                new MathematicsGenerationRequest(
                    blueprint,
                    profiles,
                    seed))
            .Items;
    }

    private static async Task<Guid?> ResolveLessonIdAsync(
        EdulyticsDbContext db,
        SchoolCurriculumAdoption adoption,
        IReadOnlyList<LearningOutcome> outcomes,
        CancellationToken cancellationToken)
    {
        var officialNodeIds = outcomes
            .Where(x => x.OfficialContentNodeId.HasValue)
            .Select(x => x.OfficialContentNodeId!.Value)
            .ToArray();

        // A batch can name a lesson only when that lesson covers every outcome.
        if (officialNodeIds.Length != outcomes.Count || officialNodeIds.Length == 0)
            return null;
        var requiredOfficialCount = officialNodeIds.Distinct().Count();

        var logicalLevel = adoption.CurriculumLogicalLevel!.Value;
        var pathway = adoption.CurriculumPathway;

        var compatibleLessons = await db.CurriculumPedagogicalLessons
            .AsNoTracking()
            .Where(
                x =>
                    x.FrameworkVersionId == adoption.FrameworkVersionId &&
                    x.LogicalLevelFrom <= logicalLevel &&
                    logicalLevel <= x.LogicalLevelTo)
            .OrderBy(x => x.SortOrder)
            .Select(
                x =>
                    new
                    {
                        x.Id,
                        x.Pathway,
                        x.SortOrder
                    })
            .ToArrayAsync(cancellationToken);

        var compatibleLessonIds = compatibleLessons
            .Where(
                x =>
                    CurriculumPathwayCompatibility.Matches(
                        pathway,
                        x.Pathway))
            .OrderBy(x => x.SortOrder)
            .Select(x => x.Id)
            .ToArray();

        if (compatibleLessonIds.Length == 0)
            return null;

        if (officialNodeIds.Length > 0)
        {
            var mapped = await db.CurriculumPedagogicalLessonOutcomes
                .AsNoTracking()
                .Where(
                    x =>
                        compatibleLessonIds.Contains(x.PedagogicalLessonId) &&
                        officialNodeIds.Contains(x.OutcomeNodeId))
                .GroupBy(x => x.PedagogicalLessonId)
                .Where(x => x.Select(m => m.OutcomeNodeId).Distinct().Count() == requiredOfficialCount)
                .OrderBy(x => x.Key)
                .Select(x => (Guid?)x.Key)
                .FirstOrDefaultAsync(cancellationToken);

            if (mapped.HasValue)
                return mapped.Value;
        }

        return null;
    }

    private static SeededClass SelectLoginClass(
        IReadOnlyList<SeededClass> classes,
        int logicalLevel,
        string? pathway)
    {
        var candidates = classes
            .Where(x => x.Level.LogicalLevel == logicalLevel)
            .ToArray();

        if (!string.IsNullOrWhiteSpace(pathway))
        {
            var exact = candidates.SingleOrDefault(
                x => string.Equals(
                    x.Level.Pathway,
                    pathway,
                    StringComparison.OrdinalIgnoreCase));

            if (exact is not null)
                return exact;
        }

        return candidates
            .OrderBy(x => x.Level.Pathway ?? string.Empty)
            .First();
    }

    private static IReadOnlyList<SeededClass> SelectDeepClasses(
        SchoolDefinition definition,
        IReadOnlyList<SeededClass> classes)
    {
        return new[]
            {
                definition.PrimaryLoginLogicalLevel,
                definition.SecondaryLoginLogicalLevel
            }
            .Distinct()
            .Select(
                logicalLevel =>
                {
                    var candidates = classes
                        .Where(x => x.Level.LogicalLevel == logicalLevel)
                        .ToArray();

                    if (candidates.Length == 0)
                    {
                        throw new InvalidOperationException(
                            $"Production rehearsal stage '{definition.StageKey}' " +
                            $"does not contain configured deep logical level {logicalLevel} " +
                            $"for {definition.PackCode}.");
                    }

                    var preferred = PreferredPathway(
                        definition.PackCode,
                        logicalLevel);

                    if (!string.IsNullOrWhiteSpace(preferred))
                    {
                        var exact = candidates.SingleOrDefault(
                            x => string.Equals(
                                x.Level.Pathway,
                                preferred,
                                StringComparison.OrdinalIgnoreCase));

                        if (exact is not null)
                            return exact;
                    }

                    return candidates
                        .OrderBy(x => x.Level.Pathway ?? string.Empty)
                        .First();
                })
            .ToArray();
    }

    private static string? PreferredPathway(
        string packCode,
        int logicalLevel) =>
        packCode switch
        {
            MathematicsCurriculumPackRegistry.CambridgeCode
                when logicalLevel is 10 or 11 => "Extended",
            MathematicsCurriculumPackRegistry.UaeCode
                when logicalLevel >= 5 => "Advanced",
            MathematicsCurriculumPackRegistry.PolandCode
                when logicalLevel is >= 9 and <= 12 => "Liceum ogólnokształcące",
            MathematicsCurriculumPackRegistry.PolandCode
                when logicalLevel == 13 => "Technikum",
            _ => null
        };

    private static async Task<ApplicationUser> CreateDemoUserAsync(
        UserManager<ApplicationUser> userManager,
        Guid schoolId,
        string email,
        string role,
        string password)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            IsActive = true,
            SchoolId = schoolId,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            LockoutEnd = null,
            AccessFailedCount = 0
        };

        var create = await userManager.CreateAsync(user, password);
        EnsureIdentitySucceeded(create, $"create {email}");

        var addRole = await userManager.AddToRoleAsync(user, role);
        EnsureIdentitySucceeded(addRole, $"add role {role} to {email}");

        return user;
    }

    private static decimal FormalQuestionScore(
        int studentIndex,
        int questionIndex,
        int assessmentIndex,
        int logicalLevel)
    {
        var basePercentage =
            52 +
            (studentIndex * 11 + logicalLevel * 3) % 37;

        if (studentIndex % 9 == 0)
            basePercentage -= 18;

        var trend = assessmentIndex switch
        {
            0 => -6,
            1 => 2,
            2 => 9,
            _ => 0
        };

        var questionVariation =
            ((questionIndex * 7 + studentIndex * 3) % 11) - 5;

        var percentage = Math.Clamp(
            basePercentage + trend + questionVariation,
            25,
            99);

        return decimal.Round(
            percentage / 10m,
            1,
            MidpointRounding.AwayFromZero);
    }

    private static DateTime UtcAt(DateOnly date, TimeOnly time) =>
        DateTime.SpecifyKind(
            date.ToDateTime(time),
            DateTimeKind.Utc);

    private static int StableSeed(string value)
    {
        unchecked
        {
            uint hash = 2166136261;
            foreach (var character in value)
            {
                hash ^= character;
                hash *= 16777619;
            }

            return (int)(hash & 0x7fffffff);
        }
    }

    private static string PathToken(string? pathway)
    {
        if (string.IsNullOrWhiteSpace(pathway))
            return "SHARED";

        var token = new string(
            pathway
                .ToUpperInvariant()
                .Where(char.IsLetterOrDigit)
                .Take(12)
                .ToArray());

        return string.IsNullOrWhiteSpace(token)
            ? "PATH"
            : token;
    }

    private static string Compact(string value, int maximumLength) =>
        value.Length <= maximumLength
            ? value
            : value[..maximumLength];

    private static void EnsureIdentitySucceeded(
        IdentityResult result,
        string operation)
    {
        if (result.Succeeded)
            return;

        throw new InvalidOperationException(
            $"Meeting demo provisioning failed to {operation}: " +
            string.Join("; ", result.Errors.Select(x => x.Description)));
    }
}
