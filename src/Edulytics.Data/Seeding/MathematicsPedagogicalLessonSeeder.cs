using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Edulytics.Core.Curriculum;
using Edulytics.Core.Entities;
using Edulytics.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Edulytics.Data.Seeding;

/// <summary>
/// Seeds platform-scoped Edulytics pedagogical lessons without mutating verified
/// official curriculum packs.
///
/// UAE keeps its verified official Lesson identities and verified
/// LessonStandardAlignment links.
///
/// For a curriculum scope with an accepted source-driven pedagogical blueprint,
/// Edulytics seeds the real lesson sequence and only the explicit formal
/// Standard/Outcome targets recorded by that blueprint. A blueprint lesson may
/// therefore have zero, one, or multiple formal mappings.
///
/// Scopes without a resolved blueprint keep the deterministic one-outcome-per-
/// lesson fallback except Cambridge International Mathematics. Cambridge is
/// reference-only until reviewed real pedagogical blueprints exist; synthetic
/// Cambridge fallback lessons are prohibited.
/// No fuzzy text matching or invented official relationship is permitted.
/// </summary>
public sealed class MathematicsPedagogicalLessonSeeder
{
    private static readonly string[] SupportedCodes =
    [
        MathematicsCurriculumPackRegistry.CambridgeCode,
        MathematicsCurriculumPackRegistry.CommonCoreCode,
        MathematicsCurriculumPackRegistry.UaeCode,
        MathematicsCurriculumPackRegistry.PolandCode
    ];

    private readonly EdulyticsDbContext _db;

    public MathematicsPedagogicalLessonSeeder(EdulyticsDbContext db) => _db = db;

    // The historical G6/G7 production inventories include 48 General + 52
    // Advanced G10 lessons. The clean candidate fixture instead includes the
    // exact 148 General lessons (+48). Never relax the real production guard.
    private async Task<int> GetG10CandidateFixtureDeltaAsync(
        IReadOnlyCollection<CurriculumPedagogicalLesson> expectedLessons,
        string programme, CancellationToken ct)
    {
        if (Environment.GetEnvironmentVariable("GITHUB_ACTIONS") != "true" ||
            Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL") != "true" ||
            Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL_PROGRAMME") != programme ||
            Environment.GetEnvironmentVariable("EDULYTICS_CLEAN_DATABASE_NAME") != "edulytics_clean_ci" ||
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") != "Staging")
            return 0;

        var connection = new Npgsql.NpgsqlConnectionStringBuilder(
            _db.Database.GetDbConnection().ConnectionString);
        if (!_db.Database.IsNpgsql() ||
            connection.Host != "127.0.0.1" ||
            connection.Database != "edulytics_clean_ci")
            throw new InvalidOperationException("G10 fixture delta requires disposable local PostgreSQL.");

        const string prefix = "PED:UAE-MOE-MATH:L10:";
        const string general = prefix + "GENERAL:";
        var expected = expectedLessons.Where(x =>
            x.Code.StartsWith(prefix, StringComparison.Ordinal))
            .ToDictionary(x => x.Code, StringComparer.Ordinal);
        var actual = await _db.CurriculumPedagogicalLessons.AsNoTracking()
            .Where(x => x.Code.StartsWith(prefix)).ToArrayAsync(ct);
        if (expected.Count != 148 || actual.Length != 148 ||
            expected.Keys.Any(x => !x.StartsWith(general, StringComparison.Ordinal)) ||
            actual.Select(x => x.Code).Distinct(StringComparer.Ordinal).Count() != 148 ||
            actual.Any(x => !expected.TryGetValue(x.Code, out var target) ||
                x.Id != target.Id || x.FrameworkVersionId != target.FrameworkVersionId ||
                x.Pathway != "General" || x.LogicalLevelFrom != 10 || x.LogicalLevelTo != 10))
            throw new InvalidOperationException("G10 fixture delta refused: exact 148 General identities required.");

        var ids = actual.Select(x => x.Id).ToArray();
        var contentIds = await _db.CurriculumLessonContents.AsNoTracking()
            .Where(x => ids.Contains(x.PedagogicalLessonId))
            .Select(x => x.PedagogicalLessonId).ToArrayAsync(ct);
        if (contentIds.Length != 148 || !contentIds.ToHashSet().SetEquals(ids))
            throw new InvalidOperationException("G10 fixture delta refused: exact metadata coverage required.");

        const string unified = "PED:UAE-MOE-MATH:L11:UNIFIED:";
        var expectedG11 = expectedLessons.Where(x =>
            x.Code.StartsWith(unified, StringComparison.Ordinal))
            .ToDictionary(x => x.Code, StringComparer.Ordinal);
        var actualG11 = await _db.CurriculumPedagogicalLessons.AsNoTracking()
            .Where(x => x.Code.StartsWith(unified)).ToArrayAsync(ct);
        if (expectedG11.Count != 130 || actualG11.Length != 130 ||
            actualG11.Select(x => x.Code).Distinct(StringComparer.Ordinal).Count() != 130 ||
            actualG11.Any(x => !expectedG11.TryGetValue(x.Code, out var target) ||
                x.Id != target.Id || x.FrameworkVersionId != target.FrameworkVersionId ||
                x.Pathway != target.Pathway || x.LogicalLevelFrom != 11 || x.LogicalLevelTo != 11))
            throw new InvalidOperationException("G11 fixture delta refused: exact 130 Unified identities required.");

        var g11Ids = actualG11.Select(x => x.Id).ToArray();
        var g11ContentIds = await _db.CurriculumLessonContents.AsNoTracking()
            .Where(x => g11Ids.Contains(x.PedagogicalLessonId))
            .Select(x => x.PedagogicalLessonId).ToArrayAsync(ct);
        if (g11ContentIds.Length != 130 || !g11ContentIds.ToHashSet().SetEquals(g11Ids))
            throw new InvalidOperationException("G11 fixture delta refused: exact metadata coverage required.");

        return 148 - (48 + 52) + 130;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        MathematicsCurriculumPackRegistry.Validate();

        var states = await _db.CurriculumPackImportStates
            .AsNoTracking()
            .Where(x =>
                x.IsComplete &&
                SupportedCodes.Contains(x.FrameworkCode))
            .ToArrayAsync(ct);

        if (states.Length != 4 ||
            !SupportedCodes.ToHashSet(StringComparer.Ordinal)
                .SetEquals(states.Select(x => x.FrameworkCode)))
        {
            throw new InvalidOperationException(
                "Exactly four accepted Mathematics pack import states are required before pedagogical lesson seeding.");
        }

        var stateByCode = states.ToDictionary(
            x => x.FrameworkCode,
            StringComparer.Ordinal);

        var expectedLessons = new List<CurriculumPedagogicalLesson>();
        var expectedMappings = new List<CurriculumPedagogicalLessonOutcome>();
        var blueprintLessonIds = new HashSet<Guid>();

        // A Published first-party G9 JSON is not permission for an ordinary
        // global startup to insert 82 production lessons. Only the explicit
        // G9 scoped token may write production; a clean disposable CI fixture
        // may seed G9 for isolated rehearsal and authenticated E2E.
        var isDisposableG9Fixture =
            string.Equals(Environment.GetEnvironmentVariable("GITHUB_ACTIONS"),
                "true", StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL"),
                "true", StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL_PROGRAMME"),
                "UAE-G9", StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CLEAN_DATABASE_NAME"),
                "edulytics_clean_ci", StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                "Staging", StringComparison.Ordinal);
        var blueprints =
            PedagogicalLessonBlueprintRegistry.LoadEmbeddedDocuments()
                .Where(x => isDisposableG9Fixture ||
                    !(x.PackCode == MathematicsCurriculumPackRegistry.UaeCode &&
                      x.LogicalLevel == 9 &&
                      string.Equals(x.Pathway, "General", StringComparison.Ordinal)))
                .ToArray();

        await BuildUaeAsync(
            stateByCode[MathematicsCurriculumPackRegistry.UaeCode],
            expectedLessons,
            expectedMappings,
            ct);

        await BuildBlueprintLessonsAsync(
            stateByCode,
            blueprints,
            expectedLessons,
            expectedMappings,
            blueprintLessonIds,
            ct);

        await BuildOutcomeBackedLessonsAsync(
            stateByCode,
            blueprints,
            expectedLessons,
            expectedMappings,
            ct);

        ValidateExpectedGraph(
            expectedLessons,
            expectedMappings,
            blueprintLessonIds);

        if (IsExplicitGrade4ReplacementToken(
                Environment.GetEnvironmentVariable(
                    "EDULYTICS_G4_REPLACE_LEGACY_93_WITH_132")))
        {
            // One-shot, owner-approved replacement of the exact backed-up
            // Grade 4 baseline. No Neon branch and no other grade deletion.
            // All pedagogical delete/insert steps commit or roll back together.
            await using var replacementTransaction =
                await _db.Database.BeginTransactionAsync(ct);

            // Production's older non-Grade4 titles/metadata can differ from the
            // rebuild fixture. Owner approval covers ONLY UAE Grade 4, not
            // repairing or rewriting US/Cambridge/other UAE lesson identities.
            const string grade4Prefix = "PED:UAE-MOE-MATH:L4:COMMON:";
            var grade4Lessons = expectedLessons
                .Where(x => x.Code.StartsWith(grade4Prefix, StringComparison.Ordinal))
                .ToArray();
            var grade4Ids = grade4Lessons.Select(x => x.Id).ToHashSet();
            var grade4Mappings = expectedMappings
                .Where(x => grade4Ids.Contains(x.PedagogicalLessonId))
                .ToArray();

            await ReplaceOnlyVerifiedLegacyGrade4Async(expectedLessons, ct);
            await UpsertLessonsAsync(grade4Lessons, ct);
            await UpsertMappingsAsync(grade4Lessons, grade4Mappings, ct);
            // The strict replacement helper has already removed exactly the
            // approved 93 historical Grade4 records. Never run the global stale
            // lesson retirement under this narrowly scoped production token.
            var count = await _db.CurriculumPedagogicalLessons.CountAsync(
                x => x.Code.StartsWith(grade4Prefix), ct);
            if (count != 132)
                throw new InvalidOperationException(
                    "UAE Grade4 scoped replacement must leave exactly 132 lessons.");
            await replacementTransaction.CommitAsync(ct);
        }
        else
        {
            await UpsertLessonsAsync(expectedLessons, ct);
            await UpsertMappingsAsync(expectedLessons, expectedMappings, ct);
            await RemoveStaleLessonsSafelyAsync(expectedLessons, ct);
        }
    }

    /// <summary>
    /// Guarded, idempotent production import of ONLY the 128 Arabic UAE Grade6
    /// General lessons and their JSON-backed canonical metadata. The old 59
    /// Grade6 records must already have been retired by the owner. Never run
    /// global pack retirement, resync other grade titles, or seed unpublished G12.
    /// This is a single PostgreSQL transaction (or full rollback).
    /// </summary>
    public async Task SeedOnlyApprovedUaeGrade6Async(
        CancellationToken ct = default)
    {
        const string prefix = "PED:UAE-MOE-MATH:L6:GENERAL:";
        const string g4Prefix = "PED:UAE-MOE-MATH:L4:COMMON:";
        const string g5Prefix = "PED:UAE-MOE-MATH:L5:GENERAL:";
        const string g7Prefix = "PED:UAE-MOE-MATH:L7:GENERAL:";
        const string g12Prefix =
            "PED:US-CCSS-MATH:HS:ADV:PRECALC:OPENSTAX-2017:";

        if (!_db.Database.IsNpgsql())
            throw new InvalidOperationException(
                "Scoped Grade6 production import requires PostgreSQL.");

        MathematicsCurriculumPackRegistry.Validate();
        var states = await _db.CurriculumPackImportStates
            .AsNoTracking()
            .Where(x => x.IsComplete &&
                SupportedCodes.Contains(x.FrameworkCode))
            .ToArrayAsync(ct);
        if (states.Length != 4 ||
            !SupportedCodes.ToHashSet(StringComparer.Ordinal)
                .SetEquals(states.Select(x => x.FrameworkCode)))
            throw new InvalidOperationException(
                "Scoped Grade6 import requires all four accepted pack states.");
        var byCode = states.ToDictionary(x => x.FrameworkCode,
            StringComparer.Ordinal);

        var lessons = new List<CurriculumPedagogicalLesson>();
        var mappings = new List<CurriculumPedagogicalLessonOutcome>();
        var blueprintIds = new HashSet<Guid>();
        var blueprints = PedagogicalLessonBlueprintRegistry
            .LoadEmbeddedDocuments();

        await BuildUaeAsync(byCode[MathematicsCurriculumPackRegistry.UaeCode],
            lessons, mappings, ct);
        await BuildBlueprintLessonsAsync(byCode, blueprints, lessons, mappings,
            blueprintIds, ct);
        await BuildOutcomeBackedLessonsAsync(byCode, blueprints, lessons,
            mappings, ct);
        ValidateExpectedGraph(lessons, mappings, blueprintIds);

        var scoped = lessons
            .Where(x => x.Code.StartsWith(prefix, StringComparison.Ordinal))
            .ToArray();
        if (scoped.Length != 128 ||
            scoped.Select(x => x.Code)
                .Distinct(StringComparer.Ordinal).Count() != 128)
            throw new InvalidOperationException(
                "Owner-approved Grade6 import needs exactly 128 distinct identities.");
        var scopedIds = scoped.Select(x => x.Id).ToHashSet();
        var scopedMappings = mappings
            .Where(x => scopedIds.Contains(x.PedagogicalLessonId))
            .ToArray();

        // Exact SELECT-only baseline observed in production before this
        // owner-scoped release: 5,090 canonical records, no old G6 and no
        // staged G12 publication. Repeats must preserve 5,090 unrelated
        // identities plus the exact 128 G6 identities and metadata.
        var allCount = await _db.CurriculumPedagogicalLessons.CountAsync(ct);
        var contentCount = await _db.CurriculumLessonContents.CountAsync(ct);
        var g6Count = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(prefix), ct);
        var g4Count = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(g4Prefix), ct);
        var g5Count = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(g5Prefix), ct);
        var g7Count = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(g7Prefix), ct);
        var g8GeneralCount = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(
                "PED:UAE-MOE-MATH:L8:GENERAL:"), ct);
        var g12Count = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(g12Prefix), ct);
        var translationCount = await _db.CurriculumLessonContentTranslations
            .CountAsync(ct);

        // Before G7 cutover: 5,090 unrelated includes 62 old English G7.
        // After G7 62-to-78, 5,106 unrelated; after G8 77-to-76,
        // 5,105 unrelated. Preserve only these exact observed cohorts.
        var g8AdvancedCount = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(
                "PED:UAE-MOE-MATH:L8:ADVANCED:"), ct);
        var historicUnrelatedBaseline = g7Count == 78
            ? g8GeneralCount == 76 ? 5105 : g8GeneralCount == 77 ? 5106 : -1
            : g7Count == 0 && g8GeneralCount == 77 ? 5090 : -1;
        // The owner-retired Grade9 General/Advanced cohort is exactly 220
        // records; subtract them from every otherwise pinned baseline.
        // The retired Grade8 Advanced cohort is exactly 77 records.
        // Both the historical full inventory and the retired clean inventory
        // have exact pinned totals; reject partial/ad-hoc deletions.
        var g10FixtureDelta = await GetG10CandidateFixtureDeltaAsync(lessons, "UAE-G6", ct);
        var unrelatedBaseline = g8AdvancedCount is 0 or 77 &&
            historicUnrelatedBaseline >= 0
            ? historicUnrelatedBaseline - (77 - g8AdvancedCount) - 220 + g10FixtureDelta - 123
            : -1;
        if (unrelatedBaseline < 0 ||
            g6Count is not (0 or 128) || g7Count is not (0 or 78) ||
            allCount != unrelatedBaseline + g6Count ||
            contentCount != allCount ||
            g4Count != 132 || g5Count != 127 ||
            g12Count != 0 || translationCount != 0)
            throw new InvalidOperationException(
                "Scoped Grade6 release refused: production baseline drift. " +
                "Expected audited 5090 pre-G7, 5106 post-G7 or 5105 " +
                "post-G8 unrelated lessons, 132 G4, 127 G5, 0/78 G7, " +
                "zero G12, zero stored translations and 0/128 complete G6.");

        await using var transaction =
            await _db.Database.BeginTransactionAsync(ct);
        await _db.Database.ExecuteSqlRawAsync(
            "SELECT pg_advisory_xact_lock(27500029);", ct);

        await UpsertLessonsAsync(scoped, ct);
        await UpsertMappingsAsync(scoped, scopedMappings, ct);
        await new MathematicsCanonicalLessonContentSeeder(_db)
            .SeedOnlyApprovedUaeGrade6MetadataAsync(ct);

        var afterCount = await _db.CurriculumPedagogicalLessons.CountAsync(ct);
        var afterContent = await _db.CurriculumLessonContents.CountAsync(ct);
        var actualG6 = await _db.CurriculumPedagogicalLessons
            .Where(x => x.Code.StartsWith(prefix))
            .Select(x => x.Id).ToArrayAsync(ct);
        var actualG6Content = await _db.CurriculumLessonContents
            .CountAsync(x => actualG6.Contains(x.PedagogicalLessonId), ct);
        var actualG12 = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(g12Prefix), ct);

        if (actualG6.Length != 128 ||
            actualG6Content != 128 ||
            afterCount != unrelatedBaseline + 128 ||
            afterContent != unrelatedBaseline + 128 ||
            actualG12 != 0)
            throw new InvalidOperationException(
                "Scoped Grade6 release postconditions failed; transaction rolled back.");

        await transaction.CommitAsync(ct);
        Console.WriteLine(
            "UAE_G6_SCOPED_PRODUCTION_128_LESSONS_AND_128_METADATA_PASS " +
            $"unrelatedBaseline={unrelatedBaseline} grade7={g7Count} " +
            "grade12=0 lessonTranslations=0");
    }

    /// <summary>
    /// Owner-authorized exact-scope UAE Grade7 General Arabic production release.
    /// The obsolete 62 English General lessons and their 65 source nodes must
    /// already have been retired in a backed-up owner-directed transaction.
    /// Insert/verify ONLY 78 first-party Arabic lesson identities and JSON
    /// canonical metadata; never reseed any other programme or stored prose.
    /// An absent or wrong release token never enables this code path.
    /// </summary>
    public async Task SeedOnlyApprovedUaeGrade7Async(
        CancellationToken ct = default)
    {
        const string prefix = "PED:UAE-MOE-MATH:L7:GENERAL:";
        const string g4Prefix = "PED:UAE-MOE-MATH:L4:COMMON:";
        const string g5Prefix = "PED:UAE-MOE-MATH:L5:GENERAL:";
        const string g6Prefix = "PED:UAE-MOE-MATH:L6:GENERAL:";
        const string g12Prefix =
            "PED:US-CCSS-MATH:HS:ADV:PRECALC:OPENSTAX-2017:";

        if (!_db.Database.IsNpgsql())
            throw new InvalidOperationException(
                "Scoped UAE Grade7 production import requires PostgreSQL.");

        MathematicsCurriculumPackRegistry.Validate();
        var states = await _db.CurriculumPackImportStates
            .AsNoTracking()
            .Where(x => x.IsComplete &&
                SupportedCodes.Contains(x.FrameworkCode))
            .ToArrayAsync(ct);
        if (states.Length != 4 ||
            !SupportedCodes.ToHashSet(StringComparer.Ordinal)
                .SetEquals(states.Select(x => x.FrameworkCode)))
            throw new InvalidOperationException(
                "Scoped Grade7 import requires all four accepted pack states.");
        var byCode = states.ToDictionary(
            x => x.FrameworkCode, StringComparer.Ordinal);

        var lessons = new List<CurriculumPedagogicalLesson>();
        var mappings = new List<CurriculumPedagogicalLessonOutcome>();
        var blueprintIds = new HashSet<Guid>();
        var blueprints = PedagogicalLessonBlueprintRegistry
            .LoadEmbeddedDocuments();
        await BuildUaeAsync(byCode[MathematicsCurriculumPackRegistry.UaeCode],
            lessons, mappings, ct);
        await BuildBlueprintLessonsAsync(
            byCode, blueprints, lessons, mappings, blueprintIds, ct);
        await BuildOutcomeBackedLessonsAsync(
            byCode, blueprints, lessons, mappings, ct);
        ValidateExpectedGraph(lessons, mappings, blueprintIds);

        var scoped = lessons.Where(x =>
            x.Code.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
        if (scoped.Length != 78 ||
            scoped.Select(x => x.Code)
                .Distinct(StringComparer.Ordinal).Count() != 78)
            throw new InvalidOperationException(
                "Owner-approved Grade7 release requires exactly 78 unique Arabic identities.");
        var scopedIds = scoped.Select(x => x.Id).ToHashSet();
        var scopedMappings = mappings
            .Where(x => scopedIds.Contains(x.PedagogicalLessonId))
            .ToArray();

        // Read-only verified 2026-11-16 Neon production baseline AFTER
        // retirement: 5,156 non-G7 lessons + 5,156 metadata, G7=0;
        // 132 G4, 127 G5, 128 G6, 0 staged G12, 0 translations.
        // Repeated import permits 5,156 unrelated + 0/78 complete G7.
        var allCount = await _db.CurriculumPedagogicalLessons.CountAsync(ct);
        var contentCount = await _db.CurriculumLessonContents.CountAsync(ct);
        var g7Count = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(prefix), ct);
        // G8 owner-approved replacement removes only one General lesson.
        // Preserve exact current G8 scope. All pinned pre-Grade9-retirement
        // inventories are reduced by the verified 220 removed G9 lessons.
        var g8GeneralCount = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(
                "PED:UAE-MOE-MATH:L8:GENERAL:"), ct);
        var g8AdvancedCount = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(
                "PED:UAE-MOE-MATH:L8:ADVANCED:"), ct);
        var historicG7Unrelated = g8GeneralCount == 77 ? 5156 :
            g8GeneralCount == 76 ? 5155 : -1;
        var g10FixtureDelta = await GetG10CandidateFixtureDeltaAsync(lessons, "UAE-G7", ct);
        var g7UnrelatedBaseline =
            (g8AdvancedCount is 0 or 77) && historicG7Unrelated >= 0
                ? historicG7Unrelated - (77 - g8AdvancedCount) - 220 + g10FixtureDelta - 123
                : -1;
        var g4Count = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(g4Prefix), ct);
        var g5Count = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(g5Prefix), ct);
        var g6Count = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(g6Prefix), ct);
        var g12Count = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(g12Prefix), ct);
        var translationCount = await _db.CurriculumLessonContentTranslations
            .CountAsync(ct);
        var legacyNodeCount = await _db.CurriculumPackContentNodes
            .CountAsync(x =>
                x.Code.StartsWith("UAE:REF:TEXTBOOK:G7:GENERAL:") ||
                x.Code.StartsWith("UAE:CATALOG:G7:GENERAL:"), ct);

        if (g7Count is not (0 or 78) ||
            g7UnrelatedBaseline < 0 ||
            allCount != g7UnrelatedBaseline + g7Count ||
            contentCount != allCount ||
            g4Count != 132 || g5Count != 127 ||
            g6Count != 128 || g12Count != 0 ||
            translationCount != 0 || legacyNodeCount != 0)
            throw new InvalidOperationException(
                "Scoped Grade7 release refused: production baseline drift. " +
                "Expected 5156 unrelated lessons and metadata, 132 G4, " +
                "127 G5, 128 G6, zero staged G12, zero translations, " +
                "zero legacy G7 source nodes, and 0/78 complete G7.");

        await using var transaction =
            await _db.Database.BeginTransactionAsync(ct);
        await _db.Database.ExecuteSqlRawAsync(
            "SELECT pg_advisory_xact_lock(27500029);", ct);

        await UpsertLessonsAsync(scoped, ct);
        await UpsertMappingsAsync(scoped, scopedMappings, ct);
        await new MathematicsCanonicalLessonContentSeeder(_db)
            .SeedOnlyApprovedUaeGrade7MetadataAsync(ct);

        var actualG7 = await _db.CurriculumPedagogicalLessons
            .Where(x => x.Code.StartsWith(prefix))
            .Select(x => x.Id).ToArrayAsync(ct);
        var actualG7Content = await _db.CurriculumLessonContents
            .CountAsync(x => actualG7.Contains(x.PedagogicalLessonId), ct);
        var publishedG7 = await _db.CurriculumLessonContents
            .CountAsync(x => actualG7.Contains(x.PedagogicalLessonId) &&
                (int)x.Status == 3, ct);
        var afterCount = await _db.CurriculumPedagogicalLessons.CountAsync(ct);
        var afterContent = await _db.CurriculumLessonContents.CountAsync(ct);
        if (actualG7.Length != 78 || actualG7Content != 78 ||
            publishedG7 != 78 || afterCount != g7UnrelatedBaseline + 78 ||
            afterContent != g7UnrelatedBaseline + 78)
            throw new InvalidOperationException(
                "Scoped Grade7 0-to-78 import postconditions failed; rolled back.");

        await transaction.CommitAsync(ct);
        Console.WriteLine(
            "UAE_G7_SCOPED_PRODUCTION_78_LESSONS_AND_78_METADATA_PASS " +
            "unrelatedBaseline=" + g7UnrelatedBaseline + " advancedAndUsUnaffected=true");
    }


    /// <summary>
    /// Owner-authorized first-party UAE Grade9 General Arabic scope. Import only
    /// 82 canonical identities and 82 Published JSON metadata records. The
    /// 86 source-edition entries are research evidence, not a seeding target.
    /// Never rewrite historical Grade9 IDs or another curriculum. Like Grade7,
    /// literal publisher-item parity stays UNKNOWN, not falsely 100%.
    /// </summary>
    public async Task SeedOnlyApprovedUaeGrade9Async(
        CancellationToken ct = default)
    {
        const string prefix = "PED:UAE-MOE-MATH:L9:GENERAL:";

        if (!_db.Database.IsNpgsql())
            throw new InvalidOperationException(
                "Scoped UAE Grade9 production import requires PostgreSQL.");

        MathematicsCurriculumPackRegistry.Validate();
        var states = await _db.CurriculumPackImportStates
            .AsNoTracking()
            .Where(x => x.IsComplete && SupportedCodes.Contains(x.FrameworkCode))
            .ToArrayAsync(ct);
        if (states.Length != 4 ||
            !SupportedCodes.ToHashSet(StringComparer.Ordinal)
                .SetEquals(states.Select(x => x.FrameworkCode)))
            throw new InvalidOperationException(
                "Scoped Grade9 import requires exactly four accepted pack states.");
        var byCode = states.ToDictionary(x => x.FrameworkCode, StringComparer.Ordinal);

        var expectedLessons = new List<CurriculumPedagogicalLesson>();
        var expectedMappings = new List<CurriculumPedagogicalLessonOutcome>();
        var blueprintIds = new HashSet<Guid>();
        var blueprints = PedagogicalLessonBlueprintRegistry.LoadEmbeddedDocuments();
        var g9Documents = blueprints.Where(x =>
            x.PackCode == MathematicsCurriculumPackRegistry.UaeCode &&
            x.LogicalLevel == 9 &&
            string.Equals(x.Pathway, "General", StringComparison.Ordinal))
            .ToArray();
        if (g9Documents.Length != 1 ||
            g9Documents[0].Lessons.Count != 82 ||
            g9Documents[0].Units.Count != 13 ||
            g9Documents[0].BlueprintCode !=
                "UAE-G9-GENERAL-AR82-OWNER-FIRST-PARTY-V1:COMPOSITE-SOURCE-CANDIDATE")
            throw new InvalidOperationException(
                "Grade9 release requires the exact owner-selected 13-unit/82-lesson first-party blueprint.");

        await BuildUaeAsync(byCode[MathematicsCurriculumPackRegistry.UaeCode],
            expectedLessons, expectedMappings, ct);
        await BuildBlueprintLessonsAsync(
            byCode, blueprints, expectedLessons, expectedMappings, blueprintIds, ct);
        await BuildOutcomeBackedLessonsAsync(
            byCode, blueprints, expectedLessons, expectedMappings, ct);
        ValidateExpectedGraph(expectedLessons, expectedMappings, blueprintIds);

        var scoped = expectedLessons.Where(x =>
            x.Code.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
        if (scoped.Length != 82 ||
            scoped.Select(x => x.Code).Distinct(StringComparer.Ordinal).Count() != 82 ||
            scoped.Any(x =>
                x.LogicalLevelFrom != 9 || x.LogicalLevelTo != 9 ||
                !string.Equals(x.Pathway, "General", StringComparison.Ordinal) ||
                !x.Title.Any(c => c is >= '\u0600' and <= '\u06ff')))
            throw new InvalidOperationException(
                "Grade9 release requires precisely 82 unique Arabic General lessons.");

        var ids = scoped.Select(x => x.Id).ToHashSet();
        var mappings = expectedMappings.Where(x =>
            ids.Contains(x.PedagogicalLessonId)).ToArray();

        var existing = await _db.CurriculumPedagogicalLessons
            .Where(x => x.Code.StartsWith(prefix)).ToArrayAsync(ct);
        var g9ActualCount = existing.Length;
        var scopedByCode = scoped.ToDictionary(x => x.Code, StringComparer.Ordinal);
        if (g9ActualCount is not (0 or 82) ||
            existing.Any(x =>
                !scopedByCode.TryGetValue(x.Code, out var expected) ||
                x.Id != expected.Id ||
                x.FrameworkVersionId != expected.FrameworkVersionId))
            throw new InvalidOperationException(
                "Grade9 scoped release refused: unexpected existing lesson identity.");

        var allCount = await _db.CurriculumPedagogicalLessons.CountAsync(ct);
        var contentCount = await _db.CurriculumLessonContents.CountAsync(ct);
        var g9Content = await _db.CurriculumLessonContents
            .CountAsync(x => existing.Select(p => p.Id)
                .Contains(x.PedagogicalLessonId), ct);
        var unrelated = allCount - g9ActualCount;
        var g7General = await _db.CurriculumPedagogicalLessons.CountAsync(
            x => x.Code.StartsWith("PED:UAE-MOE-MATH:L7:GENERAL:"), ct);
        var g8General = await _db.CurriculumPedagogicalLessons.CountAsync(
            x => x.Code.StartsWith("PED:UAE-MOE-MATH:L8:GENERAL:"), ct);
        var g8Advanced = await _db.CurriculumPedagogicalLessons.CountAsync(
            x => x.Code.StartsWith("PED:UAE-MOE-MATH:L8:ADVANCED:"), ct);
        var g9Advanced = await _db.CurriculumPedagogicalLessons.CountAsync(
            x => x.Code.StartsWith("PED:UAE-MOE-MATH:L9:ADVANCED:"), ct);
        var translations = await _db.CurriculumLessonContentTranslations.CountAsync(ct);
        var isCiRehearsal =
            string.Equals(Environment.GetEnvironmentVariable("GITHUB_ACTIONS"),
                "true", StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL"),
                "true", StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CLEAN_DATABASE_NAME"),
                "edulytics_clean_ci", StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                "Staging", StringComparison.Ordinal);

        if (allCount != contentCount ||
            g9Content != g9ActualCount ||
            g7General != 78 || g8General != 76 ||
            g8Advanced != 0 || g9Advanced != 0 ||
            translations != 0 ||
            (!isCiRehearsal && unrelated != 4936 - 123) ||
            (isCiRehearsal && unrelated < 4800 - 123))
            throw new InvalidOperationException(
                "Grade9 scoped release refused: unexpected production/isolated DB baseline. " +
                "No unrelated grade or historical identity is eligible for replacement.");

        await using var transaction =
            await _db.Database.BeginTransactionAsync(ct);
        await _db.Database.ExecuteSqlRawAsync(
            "SELECT pg_advisory_xact_lock(27500029);", ct);

        await UpsertLessonsAsync(scoped, ct);
        await UpsertMappingsAsync(scoped, mappings, ct);
        await new MathematicsCanonicalLessonContentSeeder(_db)
            .SeedOnlyApprovedUaeGrade9MetadataAsync(ct);

        var after = await _db.CurriculumPedagogicalLessons
            .Where(x => x.Code.StartsWith(prefix)).ToArrayAsync(ct);
        var afterIds = after.Select(x => x.Id).ToArray();
        var metadata = await _db.CurriculumLessonContents
            .Where(x => afterIds.Contains(x.PedagogicalLessonId))
            .ToArrayAsync(ct);
        var afterAll = await _db.CurriculumPedagogicalLessons.CountAsync(ct);
        var afterContents = await _db.CurriculumLessonContents.CountAsync(ct);
        if (after.Length != 82 ||
            metadata.Length != 82 ||
            metadata.Any(x => (int)x.Status != 3) ||
            after.Any(x => !scopedByCode.TryGetValue(x.Code, out var expected) ||
                x.Id != expected.Id || x.Title != expected.Title) ||
            afterAll != unrelated + 82 || afterContents != unrelated + 82 ||
            await _db.CurriculumPedagogicalLessons.CountAsync(
                x => x.Code.StartsWith("PED:UAE-MOE-MATH:L7:GENERAL:"), ct) != 78 ||
            await _db.CurriculumPedagogicalLessons.CountAsync(
                x => x.Code.StartsWith("PED:UAE-MOE-MATH:L8:GENERAL:"), ct) != 76)
            throw new InvalidOperationException(
                "Grade9 0-to-82 postconditions failed; entire transaction rolled back.");

        await transaction.CommitAsync(ct);
        Console.WriteLine(
            "UAE_G9_SCOPED_PRODUCTION_82_LESSONS_AND_82_METADATA_PASS " +
            $"unrelatedBaseline={unrelated} otherCurriculaUnchanged=true");
    }


    /// <summary>
    /// Owner-authorized Grade8 General 77 legacy to 76 first-party Arabic cutover.
    /// Preserves deterministic 76 pedagogical lesson IDs and all adoptions.
    /// The extra U12L05 and its single metadata row retire inside the SAME
    /// transaction as Arabic title, mapping and JSON metadata reconciliation.
    /// Never edits Grade8 Advanced records, students, or any other curriculum.
    /// The owner may have separately retired Grade8 Advanced (0), or an
    /// existing production database may still retain the 77 historic records.
    /// </summary>
    public async Task SeedOnlyApprovedUaeGrade8Async(
        CancellationToken ct = default)
    {
        const string prefix = "PED:UAE-MOE-MATH:L8:GENERAL:";
        const string retired = prefix + "12:05:INFINITE-SETS";
        const string advanced = "PED:UAE-MOE-MATH:L8:ADVANCED:";
        const string obsoleteVersion = "supporting-practice-remediation-v2";

        if (!_db.Database.IsNpgsql())
            throw new InvalidOperationException(
                "Grade8 scoped release requires PostgreSQL.");

        MathematicsCurriculumPackRegistry.Validate();
        var states = await _db.CurriculumPackImportStates
            .AsNoTracking().Where(x => x.IsComplete &&
                SupportedCodes.Contains(x.FrameworkCode))
            .ToArrayAsync(ct);
        if (states.Length != 4 ||
            !SupportedCodes.ToHashSet(StringComparer.Ordinal)
                .SetEquals(states.Select(x => x.FrameworkCode)))
            throw new InvalidOperationException(
                "Grade8 scoped release requires all four accepted pack states.");
        var byCode = states.ToDictionary(x => x.FrameworkCode,
            StringComparer.Ordinal);

        var lessons = new List<CurriculumPedagogicalLesson>();
        var mappings = new List<CurriculumPedagogicalLessonOutcome>();
        var blueprintIds = new HashSet<Guid>();
        var blueprints = PedagogicalLessonBlueprintRegistry.LoadEmbeddedDocuments();
        await BuildUaeAsync(
            byCode[MathematicsCurriculumPackRegistry.UaeCode], lessons, mappings, ct);
        await BuildBlueprintLessonsAsync(
            byCode, blueprints, lessons, mappings, blueprintIds, ct);
        await BuildOutcomeBackedLessonsAsync(
            byCode, blueprints, lessons, mappings, ct);
        ValidateExpectedGraph(lessons, mappings, blueprintIds);
        var scope = lessons.Where(x =>
            x.Code.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
        if (scope.Length != 76 ||
            scope.Select(x => x.Code).Distinct(StringComparer.Ordinal).Count() != 76 ||
            scope.Any(x => x.Code == retired) ||
            scope.Any(x => !x.Title.Any(c => c >= '\u0600' && c <= '\u06ff')))
            throw new InvalidOperationException(
                "Grade8 owner-selected release requires exactly 76 unique Arabic pedagogical lessons.");

        var scopeIds = scope.Select(x => x.Id).ToHashSet();
        var scopedMappings = mappings
            .Where(x => scopeIds.Contains(x.PedagogicalLessonId)).ToArray();

        // Production 2026-11-17 pinned read-only inventory:
        // 5,157 non-G8 General lessons/contents, plus 77 G8 General,
        // Previously 77 G8 Advanced (now owner-retired from clean builds);
        // 77 legacy General metadata Published, no saved translations.
        // This also allows repeat invocation after a complete 76-only release.
        var allCount = await _db.CurriculumPedagogicalLessons.CountAsync(ct);
        var contentCount = await _db.CurriculumLessonContents.CountAsync(ct);
        var existing = await _db.CurriculumPedagogicalLessons
            .Where(x => x.Code.StartsWith(prefix)).ToArrayAsync(ct);
        var advancedCount = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(advanced), ct);
        var translationCount = await _db.CurriculumLessonContentTranslations
            .CountAsync(ct);
        var actualByCode = existing.ToDictionary(x => x.Code, StringComparer.Ordinal);
        var expectedByCode = scope.ToDictionary(x => x.Code, StringComparer.Ordinal);
        var unexpected = existing.Where(x => !expectedByCode.ContainsKey(x.Code))
            .ToArray();
        // One disposable GitHub-only clean database can contain additional
        // synthetic CI curricula; the production baseline was reduced by
        // exactly 220 owner-retired UAE Grade9 lessons, without changing other grades.
        var isIsolatedRehearsal =
            string.Equals(Environment.GetEnvironmentVariable("GITHUB_ACTIONS"),
                "true", StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL"),
                "true", StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("EDULYTICS_CLEAN_DATABASE_NAME"),
                "edulytics_clean_ci", StringComparison.Ordinal) &&
            string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                "Staging", StringComparison.Ordinal);
        var unrelatedBefore = allCount - existing.Length;
        if (existing.Length is not (76 or 77) ||
            unexpected.Length != (existing.Length == 77 ? 1 : 0) ||
            unexpected.Any(x => x.Code != retired) ||
            existing.Where(x => x.Code != retired).Count() != 76 ||
            !scope.All(x => actualByCode.TryGetValue(x.Code, out var live) &&
                live.Id == x.Id && live.FrameworkVersionId == x.FrameworkVersionId) ||
            (!isIsolatedRehearsal && unrelatedBefore != (advancedCount == 0 ? 4860 : 4937) - 123) ||
            (isIsolatedRehearsal && unrelatedBefore < 4780 - 123) ||
            contentCount != allCount ||
            (advancedCount != 0 && advancedCount != 77) || translationCount != 0)
            throw new InvalidOperationException(
                "Grade8 77-to-76 cutover refused: exact production inventory, identity or metadata drift.");

        var currentIds = existing.Select(x => x.Id).ToArray();
        var currentContents = await _db.CurriculumLessonContents
            .Where(x => currentIds.Contains(x.PedagogicalLessonId)).ToArrayAsync(ct);
        if (currentContents.Length != existing.Length ||
            currentContents.Any(x => (int)x.Status != 3) ||
            (existing.Length == 77 &&
                currentContents.Any(x => x.ContentVersion != obsoleteVersion)))
            throw new InvalidOperationException(
                "Grade8 legacy Published metadata baseline drift.");

        await using var transaction = await _db.Database.BeginTransactionAsync(ct);
        await _db.Database.ExecuteSqlRawAsync(
            "SELECT pg_advisory_xact_lock(27500029);", ct);
        if (existing.Length == 77)
        {
            var obsolete = actualByCode[retired];
            var obsoleteContent = currentContents.Single(x =>
                x.PedagogicalLessonId == obsolete.Id);
            // Restricting FKs reject deletion if any student/assessment/
            // adaptive-practice/rubric row points to this obsolete lesson.
            // No such references were observed in the owner-directed read-only
            // Neon inventory; every FK is still enforced by PostgreSQL.
            _db.CurriculumLessonContents.Remove(obsoleteContent);
            _db.CurriculumPedagogicalLessons.Remove(obsolete);
            await _db.SaveChangesAsync(ct);
        }

        await UpsertLessonsAsync(scope, ct);
        await UpsertMappingsAsync(scope, scopedMappings, ct);
        await new MathematicsCanonicalLessonContentSeeder(_db)
            .SeedOnlyApprovedUaeGrade8MetadataAsync(ct);

        var actualScope = await _db.CurriculumPedagogicalLessons
            .Where(x => x.Code.StartsWith(prefix)).ToArrayAsync(ct);
        var actualScopeIds = actualScope.Select(x => x.Id).ToArray();
        var actualMetadata = await _db.CurriculumLessonContents
            .Where(x => actualScopeIds.Contains(x.PedagogicalLessonId))
            .ToArrayAsync(ct);
        var afterAll = await _db.CurriculumPedagogicalLessons.CountAsync(ct);
        var afterContent = await _db.CurriculumLessonContents.CountAsync(ct);
        var stillAdvanced = await _db.CurriculumPedagogicalLessons
            .CountAsync(x => x.Code.StartsWith(advanced), ct);
        if (actualScope.Length != 76 ||
            actualMetadata.Length != 76 ||
            actualMetadata.Any(x => (int)x.Status != 3 ||
                x.ContentVersion == obsoleteVersion) ||
            actualScope.Any(x => !expectedByCode.TryGetValue(x.Code,
                out var expected) || x.Id != expected.Id ||
                x.Title != expected.Title) ||
            await _db.CurriculumPedagogicalLessons.AnyAsync(x => x.Code == retired, ct) ||
            stillAdvanced != advancedCount || afterAll != unrelatedBefore + 76 ||
            afterContent != unrelatedBefore + 76)
            throw new InvalidOperationException(
                "Grade8 Arabic 76-lesson cutover failed postconditions; transaction rolled back.");

        await transaction.CommitAsync(ct);
        Console.WriteLine(
            "UAE_G8_SCOPED_REPLACE_77_WITH_76_ARABIC_PASS " +
            $"otherCurriculaUntouched=true advanced={advancedCount} publishedArabicMetadata=76");
    }

    public const string Grade10ScopedReleaseToken =
        "CONFIRM_REPLACE_UAE_GRADE10_LEGACY_100_WITH_GENERAL_AR148";

    private bool IsGrade10DisposableCi()
    {
        if (!_db.Database.IsNpgsql()) return false;
        var target = new Npgsql.NpgsqlConnectionStringBuilder(
            _db.Database.GetDbConnection().ConnectionString);
        return target.Host == "127.0.0.1" && target.Port == 5432 &&
            target.Database == "edulytics_clean_ci" &&
            Environment.GetEnvironmentVariable("GITHUB_ACTIONS") == "true" &&
            Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL") == "true" &&
            Environment.GetEnvironmentVariable("EDULYTICS_CI_REHEARSAL_PROGRAMME") == "UAE-G10" &&
            Environment.GetEnvironmentVariable("EDULYTICS_CLEAN_DATABASE_NAME") == "edulytics_clean_ci" &&
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Staging";
    }

    private static System.IO.Stream OpenGrade10ReleaseResource(string name) =>
        typeof(MathematicsPedagogicalLessonSeeder).Assembly.GetManifestResourceStream(
            "Edulytics.Data.Grade10." + name) ??
        throw new InvalidOperationException("Missing embedded G10 release resource: " + name);

    private static IReadOnlyDictionary<string, string> ReadGrade10Predecessor()
    {
        using var stream = OpenGrade10ReleaseResource("LegacyScope");
        using var document = System.Text.Json.JsonDocument.Parse(stream);
        if (document.RootElement.GetProperty("baselineSha").GetString() !=
            "83c31a13ffc173c7be9d1d85b24f4fa83c222aee")
            throw new InvalidOperationException("G10 predecessor baseline SHA drift.");
        return document.RootElement.GetProperty("legacyLessons").EnumerateArray()
            .ToDictionary(x => x.GetProperty("code").GetString()!,
                          x => x.GetProperty("title").GetString()!, StringComparer.Ordinal);
    }

    // Production is opt-in only, host/database pinned, with an independently
    // verified backup reference. No ordinary seed path calls this method.
    public async Task SeedOnlyApprovedUaeGrade10Async(CancellationToken ct = default)
    {
        if (!_db.Database.IsNpgsql() ||
            Environment.GetEnvironmentVariable("EDULYTICS_G10_SCOPED_RELEASE") != Grade10ScopedReleaseToken ||
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") != "Production" ||
            Environment.GetEnvironmentVariable("GITHUB_ACTIONS") == "true" ||
            string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EDULYTICS_G10_BACKUP_REFERENCE")))
            throw new InvalidOperationException("G10 production cutover requires explicit scoped release and backup reference.");
        var target = new Npgsql.NpgsqlConnectionStringBuilder(
            _db.Database.GetDbConnection().ConnectionString);
        if (string.IsNullOrWhiteSpace(target.Host) || string.IsNullOrWhiteSpace(target.Database) ||
            !string.Equals(target.Host, Environment.GetEnvironmentVariable("EDULYTICS_G10_EXPECTED_DB_HOST"), StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(target.Database, Environment.GetEnvironmentVariable("EDULYTICS_G10_EXPECTED_DB_NAME"), StringComparison.Ordinal))
            throw new InvalidOperationException("G10 production target is not the independently approved host/database.");
        if ((await _db.Database.GetPendingMigrationsAsync(ct)).Any())
            throw new InvalidOperationException("G10 scoped release requires all reviewed schema migrations to be applied first.");
        await ReplaceUaeGrade10Async(ReadGrade10Predecessor(), true, false, ct);
    }

    // Exact same transaction and embedded SQL as production; never remote.
    public async Task RehearseUaeGrade10FullCutoverAsync(bool forceRollback, CancellationToken ct = default)
    {
        if (!IsGrade10DisposableCi())
            throw new InvalidOperationException("G10 tenant cutover rehearsal requires disposable local GitHub PostgreSQL.");
        await ReplaceUaeGrade10Async(ReadGrade10Predecessor(), true, forceRollback, ct);
    }

    // Retain the original catalogue-only negative isolation boundary.
    public async Task RehearseUaeGrade10CatalogueReplacementAsync(
        IReadOnlyDictionary<string, string> legacyTitles, CancellationToken ct = default)
    {
        if (!IsGrade10DisposableCi())
            throw new InvalidOperationException("G10 catalogue rehearsal requires disposable local GitHub PostgreSQL.");
        await ReplaceUaeGrade10Async(legacyTitles, false, false, ct);
    }

    private async Task ReplaceUaeGrade10Async(
        IReadOnlyDictionary<string, string> legacyTitles, bool includeTenants,
        bool forceRollback, CancellationToken ct)
    {
        const string prefix = "PED:UAE-MOE-MATH:L10:";
        const string general = prefix + "GENERAL:";
        const string advanced = prefix + "ADVANCED:";
        if (legacyTitles.Count != 100 ||
            legacyTitles.Keys.Count(x => x.StartsWith(general, StringComparison.Ordinal)) != 48 ||
            legacyTitles.Keys.Count(x => x.StartsWith(advanced, StringComparison.Ordinal)) != 52)
            throw new InvalidOperationException("G10 exact 48+52 predecessor inventory required.");

        MathematicsCurriculumPackRegistry.Validate();
        var state = await _db.CurriculumPackImportStates.AsNoTracking()
            .SingleAsync(x => x.FrameworkCode == MathematicsCurriculumPackRegistry.UaeCode &&
                x.VersionCode == "MOE-2026-2027-T1" && x.IsComplete, ct);
        var documents = PedagogicalLessonBlueprintRegistry.LoadEmbeddedDocuments()
            .Where(x => x.PackCode == MathematicsCurriculumPackRegistry.UaeCode &&
                x.LogicalLevel == 10).ToArray();
        if (documents.Length != 1 || documents[0].Pathway != "General" ||
            documents[0].BlueprintCode != "UAE-G10-GENERAL-T1-OGL-V1:OGL-V1" ||
            documents[0].Units.Count != 18 || documents[0].Lessons.Count != 148)
            throw new InvalidOperationException("G10 requires exact unified 148/18 General blueprint.");

        var expected = new List<CurriculumPedagogicalLesson>();
        var mappings = new List<CurriculumPedagogicalLessonOutcome>();
        var ids = new HashSet<Guid>();
        await BuildBlueprintLessonsAsync(
            new Dictionary<string, CurriculumPackImportState>
            { [MathematicsCurriculumPackRegistry.UaeCode] = state },
            documents, expected, mappings, ids, ct);
        ValidateExpectedGraph(expected, mappings, ids);
        var byCode = expected.ToDictionary(x => x.Code, StringComparer.Ordinal);
        if (byCode.Count != 148 || expected.Any(x =>
            !x.Code.StartsWith(general, StringComparison.Ordinal) ||
            x.Pathway != "General" || x.LogicalLevelFrom != 10 ||
            x.LogicalLevelTo != 10 || !x.Title.Any(c => c is >= '\u0600' and <= '\u06ff')) ||
            !legacyTitles.Keys.Where(x => x.StartsWith(general, StringComparison.Ordinal)).All(byCode.ContainsKey))
            throw new InvalidOperationException("G10 canonical target or legacy General identity drift.");

        var contentDocuments = MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments()
            .Where(x => x.Lessons.Any(y => y.LessonCode.StartsWith(prefix, StringComparison.Ordinal)))
            .ToArray();
        if (contentDocuments.Length != 1 ||
            contentDocuments[0].PackCode != MathematicsCurriculumPackRegistry.UaeCode ||
            contentDocuments[0].AcademicLanguage != "ar" ||
            contentDocuments[0].Status != Edulytics.Core.Enums.CanonicalLessonContentStatus.Published ||
            contentDocuments[0].Lessons.Count != 148 ||
            !contentDocuments[0].Lessons.Select(x => x.LessonCode).ToHashSet(StringComparer.Ordinal)
                .SetEquals(byCode.Keys))
            throw new InvalidOperationException("G10 exact Arabic Published metadata candidate required.");

        await using var tx = await _db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, ct);
        await _db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(27500029);", ct);
        // This is a catalogue-only rehearsal. It refuses any tenant, student,
        // saved assessment or practice records rather than deleting them.
        if (!includeTenants && (await _db.Users.AnyAsync(ct) || await _db.Schools.AnyAsync(ct) ||
            await _db.StudentProfiles.AnyAsync(ct) || await _db.DirectStudentProfiles.AnyAsync(ct) ||
            await _db.SchoolCurriculumAdoptions.AnyAsync(ct) ||
            await _db.AssessmentAttempts.AnyAsync(ct) || await _db.PracticeAttempts.AnyAsync(ct) ||
            await _db.AssessmentItems.AnyAsync(ct)))
            throw new InvalidOperationException("G10 clean catalogue rehearsal refuses tenant/learner data.");

        var existing = await _db.CurriculumPedagogicalLessons
            .Where(x => x.Code.StartsWith(prefix)).ToArrayAsync(ct);
        var currentIds = existing.Select(x => x.Id).ToArray();
        var metadata = await _db.CurriculumLessonContents
            .Where(x => currentIds.Contains(x.PedagogicalLessonId)).ToArrayAsync(ct);
        var metadataIds = metadata.Select(x => x.Id).ToArray();
        var otherLessons = await _db.CurriculumPedagogicalLessons.CountAsync(ct) - existing.Length;
        var otherMetadata = await _db.CurriculumLessonContents.CountAsync(ct) - metadata.Length;
        if (metadata.Length != existing.Length ||
            metadata.Select(x => x.PedagogicalLessonId).Distinct().Count() != existing.Length ||
            existing.Any(x => x.FrameworkVersionId != state.FrameworkVersionId) ||
            metadata.Any(x => x.FrameworkVersionId != state.FrameworkVersionId || (int)x.Status != 3) ||
            await _db.CurriculumLessonContentTranslations.AnyAsync(
                x => metadataIds.Contains(x.CurriculumLessonContentId), ct))
            throw new InvalidOperationException("G10 predecessor metadata mismatch or stored prose.");

        var alreadyReplaced = existing.Length == 148 &&
            existing.Select(x => x.Code).ToHashSet(StringComparer.Ordinal).SetEquals(byCode.Keys);
        var deletedLegacyLessons = 0;
        var deletedLegacyMetadata = 0;
        if (alreadyReplaced)
        {
            foreach (var row in existing)
            {
                if (row.Id != byCode[row.Code].Id)
                    throw new InvalidOperationException("G10 replay identity drift.");
                EnsureLessonMatches(row, byCode[row.Code]);
            }
        }
        else
        {
            if (existing.Length != 100 ||
                !existing.Select(x => x.Code).ToHashSet(StringComparer.Ordinal).SetEquals(legacyTitles.Keys) ||
                existing.Any(x => x.Title != legacyTitles[x.Code]) ||
                existing.Where(x => x.Code.StartsWith(general, StringComparison.Ordinal))
                    .Any(x => x.Id != byCode[x.Code].Id))
                throw new InvalidOperationException("G10 exact legacy baseline mismatch; transaction not changed.");

            // Refuse rather than null, delete or reassign any saved learner evidence.
            // Other RESTRICT foreign keys (including teacher rubrics) remain a
            // further database-enforced safety boundary inside this transaction.
            if (await _db.AssessmentItems.AnyAsync(x => x.CurriculumPedagogicalLessonId.HasValue &&
                    currentIds.Contains(x.CurriculumPedagogicalLessonId.Value), ct) ||
                await _db.PracticeAttempts.AnyAsync(x => x.CurriculumPedagogicalLessonId.HasValue &&
                    currentIds.Contains(x.CurriculumPedagogicalLessonId.Value), ct) ||
                await _db.AdaptivePracticeSessions.AnyAsync(x =>
                    currentIds.Contains(x.CurriculumPedagogicalLessonId), ct) ||
                await _db.AdaptivePracticeShadowObservations.AnyAsync(x =>
                    currentIds.Contains(x.CurriculumPedagogicalLessonId), ct))
                throw new InvalidOperationException("G10 legacy learner evidence exists; refusing cutover.");

            // Owner explicitly requires deletion of ALL 100 legacy rows,
            // including the 48 General rows that share deterministic codes.
            // No in-place update or retained teaching metadata is permitted.
            _db.CurriculumLessonContents.RemoveRange(metadata);
            await _db.SaveChangesAsync(ct);
            deletedLegacyMetadata = metadata.Length;
            var retiredMappings = await _db.CurriculumPedagogicalLessonOutcomes
                .Where(x => currentIds.Contains(x.PedagogicalLessonId)).ToArrayAsync(ct);
            _db.CurriculumPedagogicalLessonOutcomes.RemoveRange(retiredMappings);
            _db.CurriculumPedagogicalLessons.RemoveRange(existing);
            await _db.SaveChangesAsync(ct);
            deletedLegacyLessons = existing.Length;
            if (deletedLegacyLessons != 100 || deletedLegacyMetadata != 100 ||
                await _db.CurriculumPedagogicalLessons.AnyAsync(x => x.Code.StartsWith(prefix), ct) ||
                await _db.CurriculumLessonContents.AnyAsync(x => currentIds.Contains(x.PedagogicalLessonId), ct) ||
                await _db.CurriculumPedagogicalLessonOutcomes.AnyAsync(x => currentIds.Contains(x.PedagogicalLessonId), ct))
                throw new InvalidOperationException("G10 all-legacy deletion did not reach zero before import.");
            Console.WriteLine("UAE_G10_ISOLATED_ZERO_LEGACY_BEFORE_IMPORT deletedLessons=100 deletedMetadata=100");
            // Insert every approved row afresh, not UpsertLessonsAsync.
            _db.CurriculumPedagogicalLessons.AddRange(expected);
            await _db.SaveChangesAsync(ct);
            await UpsertMappingsAsync(expected, mappings, ct);
        }

        await new MathematicsCanonicalLessonContentSeeder(_db)
            .SeedDocumentsAsync(contentDocuments, ct, metadataOnly: true);

        var after = await _db.CurriculumPedagogicalLessons.AsNoTracking()
            .Where(x => x.Code.StartsWith(prefix)).ToArrayAsync(ct);
        var afterIds = after.Select(x => x.Id).ToArray();
        var afterMetadata = await _db.CurriculumLessonContents.AsNoTracking()
            .Where(x => afterIds.Contains(x.PedagogicalLessonId)).ToArrayAsync(ct);
        if (after.Length != 148 || afterMetadata.Length != 148 ||
            afterMetadata.Select(x => x.PedagogicalLessonId).Distinct().Count() != 148 ||
            afterMetadata.Any(x => (int)x.Status != 3) ||
            await _db.CurriculumPedagogicalLessons.CountAsync(ct) != otherLessons + 148 ||
            await _db.CurriculumLessonContents.CountAsync(ct) != otherMetadata + 148)
            throw new InvalidOperationException("G10 scoped replacement postcondition failure; rollback.");
        foreach (var row in after)
        {
            if (!byCode.TryGetValue(row.Code, out var targetRow) || row.Id != targetRow.Id)
                throw new InvalidOperationException("G10 target identity drift; rollback.");
            EnsureLessonMatches(row, targetRow);
        }

        if (includeTenants)
        {
            await _db.Database.ExecuteSqlRawAsync(
                "SET LOCAL edulytics.g10_transition_scope='UAE-MOE-MATH:L10:ADVANCED_TO_GENERAL:2';", ct);
            using var stream = OpenGrade10ReleaseResource("TenantTransition");
            using var reader = new System.IO.StreamReader(stream);
            var transitionSql = await reader.ReadToEndAsync(ct);
            await _db.Database.ExecuteSqlRawAsync(transitionSql, ct);
            if (forceRollback)
                throw new InvalidOperationException("G10_FULL_CUTOVER_ROLLBACK_NEGATIVE_CONTROL");
        }
        await tx.CommitAsync(ct);
        if (includeTenants)
            Console.WriteLine("UAE_G10_ATOMIC_TENANT_CATALOGUE_CUTOVER_PASS");
        Console.WriteLine("UAE_G10_ISOLATED_CATALOGUE_148_AND_148_METADATA_PASS " +
            $"replay={alreadyReplaced} deletedLegacyLessons={deletedLegacyLessons} deletedLegacyMetadata={deletedLegacyMetadata} otherLessons={otherLessons} otherMetadata={otherMetadata}");
    }

    private async Task BuildUaeAsync(
        CurriculumPackImportState state,
        ICollection<CurriculumPedagogicalLesson> expectedLessons,
        ICollection<CurriculumPedagogicalLessonOutcome> expectedMappings,
        CancellationToken ct)
    {
        var nodes = await _db.CurriculumPackContentNodes
            .AsNoTracking()
            .Where(x =>
                x.FrameworkVersionId == state.FrameworkVersionId &&
                x.FrameworkCode == MathematicsCurriculumPackRegistry.UaeCode &&
                x.IsActive)
            .OrderBy(x => x.SortOrder)
            .ToArrayAsync(ct);

        var lessons = nodes
            .Where(x => x.NodeKind == "Lesson")
            .ToArray();

        if (lessons.Length != 0)
        {
            throw new InvalidOperationException(
                "Owner-retired UAE Grade 9 must have zero official Lesson nodes.");
        }

        var nodeById = nodes.ToDictionary(x => x.Id);
        var now = DateTime.UtcNow;

        foreach (var lesson in lessons)
        {
            var unit = lesson.ParentId.HasValue &&
                       nodeById.TryGetValue(lesson.ParentId.Value, out var parent)
                ? parent
                : null;

            expectedLessons.Add(new CurriculumPedagogicalLesson
            {
                // Reuse the verified official Lesson id so existing canonical
                // Phase 29 UAE content stays attached without data migration.
                Id = lesson.Id,
                FrameworkVersionId = lesson.FrameworkVersionId,
                OfficialLessonNodeId = lesson.Id,
                Code = $"PED:{lesson.Code}",
                UnitKey = unit?.Code ?? string.Empty,
                UnitTitle = unit?.Title ?? string.Empty,
                Title = lesson.Title,
                LogicalLevelFrom = lesson.LogicalLevelFrom,
                LogicalLevelTo = lesson.LogicalLevelTo,
                NativeLevel = lesson.NativeLevel,
                Pathway = lesson.Pathway,
                SortOrder = lesson.SortOrder,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            });
        }

        var lessonIds = lessons.Select(x => x.Id).ToArray();
        var links = await _db.CurriculumPackNodeLinks
            .AsNoTracking()
            .Where(x =>
                x.FrameworkVersionId == state.FrameworkVersionId &&
                lessonIds.Contains(x.FromNodeId) &&
                x.LinkKind == "LessonStandardAlignment")
            .OrderBy(x => x.SortOrder)
            .ToArrayAsync(ct);

        if (links.Length != 0)
        {
            throw new InvalidOperationException(
                "Owner-retired UAE Grade 9 must have zero LessonStandardAlignment links.");
        }

        foreach (var link in links)
        {
            expectedMappings.Add(new CurriculumPedagogicalLessonOutcome
            {
                PedagogicalLessonId = link.FromNodeId,
                FrameworkVersionId = link.FrameworkVersionId,
                OutcomeNodeId = link.ToNodeId,
                SortOrder = link.SortOrder
            });
        }
    }

    private async Task BuildBlueprintLessonsAsync(
        IReadOnlyDictionary<string, CurriculumPackImportState> stateByCode,
        IReadOnlyCollection<PedagogicalLessonBlueprintDocument> blueprints,
        ICollection<CurriculumPedagogicalLesson> expectedLessons,
        ICollection<CurriculumPedagogicalLessonOutcome> expectedMappings,
        ISet<Guid> blueprintLessonIds,
        CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        foreach (var document in blueprints
                     .OrderBy(x => x.PackCode, StringComparer.Ordinal)
                     .ThenBy(
                         x =>
                             x.SchemaVersion == 1
                                 ? x.LogicalLevel
                                 : x.LogicalLevelFrom)
                     .ThenBy(x => x.BlueprintCode, StringComparer.Ordinal))
        {
            PedagogicalLessonBlueprintContract.Validate(document);

            if (!stateByCode.TryGetValue(
                    document.PackCode,
                    out var state))
            {
                throw new InvalidOperationException(
                    $"Blueprint pack is not an accepted Mathematics pack: " +
                    $"{document.PackCode}.");
            }

            if (!string.Equals(
                    state.VersionCode,
                    document.VersionCode,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"Blueprint version drift for {document.BlueprintCode}. " +
                    $"Accepted={state.VersionCode}, " +
                    $"blueprint={document.VersionCode}.");
            }

            var outcomeCodes =
                document.Lessons
                    .SelectMany(
                        x =>
                            document.SchemaVersion == 1
                                ? x.OutcomeCodes
                                : x.FormalTargets
                                    .Select(
                                        y =>
                                            y.OutcomeCode))
                    .Distinct(StringComparer.Ordinal)
                    .ToArray();

            var officialReferenceCodes =
                document.Lessons
                    .Select(x => x.OfficialReferenceCode)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x!)
                    .Distinct(StringComparer.Ordinal)
                    .ToArray();

            var officialReferenceNodes =
                officialReferenceCodes.Length == 0
                    ? []
                    : await _db.CurriculumPackContentNodes
                        .AsNoTracking()
                        .Where(x =>
                            x.FrameworkVersionId ==
                                state.FrameworkVersionId &&
                            x.FrameworkCode ==
                                document.PackCode &&
                            officialReferenceCodes.Contains(
                                x.Code))
                        .ToArrayAsync(ct);

            var officialReferenceByCode =
                officialReferenceNodes.ToDictionary(
                    x => x.Code,
                    StringComparer.Ordinal);

            if (officialReferenceByCode.Count !=
                officialReferenceCodes.Length)
            {
                var missingReferences =
                    officialReferenceCodes
                        .Except(
                            officialReferenceByCode.Keys,
                            StringComparer.Ordinal)
                        .OrderBy(x => x)
                        .ToArray();

                throw new InvalidOperationException(
                    $"Blueprint {document.BlueprintCode} " +
                    $"references missing official references: " +
                    string.Join(", ", missingReferences));
            }

            foreach (var reference in officialReferenceNodes)
            {
                if (!reference.IsOfficial ||
                    !reference.IsActive ||
                    reference.NodeKind != "Reference")
                {
                    throw new InvalidOperationException(
                        $"Blueprint {document.BlueprintCode} " +
                        $"resolved invalid official reference: " +
                        $"{reference.Code}.");
                }
            }

            var officialNodes =
                await _db.CurriculumPackContentNodes
                    .AsNoTracking()
                    .Where(x =>
                        x.FrameworkVersionId ==
                            state.FrameworkVersionId &&
                        x.FrameworkCode ==
                            document.PackCode &&
                        outcomeCodes.Contains(x.Code))
                    .ToArrayAsync(ct);

            var officialByCode =
                officialNodes.ToDictionary(
                    x => x.Code,
                    StringComparer.Ordinal);

            if (officialByCode.Count !=
                outcomeCodes.Length)
            {
                var missing =
                    outcomeCodes
                        .Except(
                            officialByCode.Keys,
                            StringComparer.Ordinal)
                        .OrderBy(x => x)
                        .ToArray();

                throw new InvalidOperationException(
                    $"Blueprint {document.BlueprintCode} " +
                    $"references missing official outcomes: " +
                    string.Join(", ", missing));
            }

            foreach (var official in officialNodes)
            {
                if (!official.IsOfficial ||
                    !official.IsActive ||
                    (
                        official.NodeKind is not ("Standard" or "Outcome") &&
                        !(
                            document.PackCode ==
                                MathematicsCurriculumPackRegistry.CambridgeCode &&
                            official.NodeKind == "Reference" &&
                            official.Code.StartsWith(
                                "CAM:REF:9709:",
                                StringComparison.Ordinal)
                        )
                    ) ||
                    official.LogicalLevelFrom >
                        (
                            document.SchemaVersion == 1
                                ? document.LogicalLevel
                                : document.LogicalLevelTo
                        ) ||
                    official.LogicalLevelTo <
                        (
                            document.SchemaVersion == 1
                                ? document.LogicalLevel
                                : document.LogicalLevelFrom
                        ))
                {
                    throw new InvalidOperationException(
                        $"Blueprint {document.BlueprintCode} " +
                        $"resolved invalid official outcome: " +
                        $"{official.Code}.");
                }
            }

            foreach (var lesson in document.Lessons
                         .OrderBy(x => x.SortOrder))
            {
                var lessonId =
                    G(
                        $"pedagogical-blueprint|" +
                        $"{state.FrameworkVersionId}|" +
                        $"{document.BlueprintCode}|" +
                        $"{lesson.SourceLessonCode}");

                if (!blueprintLessonIds.Add(
                        lessonId))
                {
                    throw new InvalidOperationException(
                        $"Duplicate deterministic blueprint lesson id: " +
                        $"{lesson.LessonCode}.");
                }

                expectedLessons.Add(
                    new CurriculumPedagogicalLesson
                    {
                        Id = lessonId,
                        FrameworkVersionId =
                            state.FrameworkVersionId,
                        OfficialLessonNodeId =
                            string.IsNullOrWhiteSpace(
                                lesson.OfficialReferenceCode)
                                ? null
                                : officialReferenceByCode[
                                    lesson.OfficialReferenceCode].Id,
                        Code = lesson.LessonCode,
                        UnitKey =
                            document.SchemaVersion == 1
                                ? $"{document.BlueprintCode}:" +
                                  $"U{lesson.UnitNumber:D2}"
                                : $"{document.BlueprintCode}:" +
                                  document.Units
                                      .Single(
                                          x =>
                                              x.Number ==
                                              lesson.UnitNumber)
                                      .UnitCode,
                        UnitTitle =
                            lesson.UnitTitle,
                        Title =
                            CommonCoreG1Unit2NextFiveSourceTeachingCorrections
                                .ProjectVerifiedPublisherTitle(lesson.LessonCode,lesson.Title),
                        LogicalLevelFrom =
                            document.SchemaVersion == 1
                                ? document.LogicalLevel
                                : document.LogicalLevelFrom,
                        LogicalLevelTo =
                            document.SchemaVersion == 1
                                ? document.LogicalLevel
                                : document.LogicalLevelTo,
                        NativeLevel =
                            document.NativeLevel,
                        Pathway =
                            document.Pathway,
                        SortOrder =
                            lesson.SortOrder,
                        CreatedAtUtc =
                            now,
                        UpdatedAtUtc =
                            now
                    });

                IEnumerable<
                    (string OutcomeCode, int SortOrder)>
                    formalTargets =
                        document.SchemaVersion == 1
                            ? lesson.OutcomeCodes
                                .Select(
                                    (
                                        outcomeCode,
                                        index
                                    ) =>
                                        (
                                            OutcomeCode:
                                                outcomeCode,
                                            SortOrder:
                                                index + 1
                                        ))
                            : lesson.FormalTargets
                                .OrderBy(
                                    x => x.SortOrder)
                                .Select(
                                    x =>
                                        (
                                            OutcomeCode:
                                                x.OutcomeCode,
                                            SortOrder:
                                                x.SortOrder
                                        ));

                foreach (var target in formalTargets)
                {
                    expectedMappings.Add(
                        new CurriculumPedagogicalLessonOutcome
                        {
                            PedagogicalLessonId =
                                lessonId,
                            FrameworkVersionId =
                                state.FrameworkVersionId,
                            OutcomeNodeId =
                                officialByCode[
                                    target.OutcomeCode].Id,
                            SortOrder =
                                target.SortOrder
                        });
                }
            }
        }
    }

    private async Task BuildOutcomeBackedLessonsAsync(
        IReadOnlyDictionary<string, CurriculumPackImportState> stateByCode,
        IReadOnlyCollection<PedagogicalLessonBlueprintDocument> blueprints,
        ICollection<CurriculumPedagogicalLesson> expectedLessons,
        ICollection<CurriculumPedagogicalLessonOutcome> expectedMappings,
        CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        foreach (var pack in MathematicsCurriculumPackRegistry.All
                     .Where(
                         x =>
                             x.Code !=
                                 MathematicsCurriculumPackRegistry.UaeCode &&
                             x.Code !=
                                 MathematicsCurriculumPackRegistry.CambridgeCode))
        {
            var state = stateByCode[pack.Code];

            var nodes = await _db.CurriculumPackContentNodes
                .AsNoTracking()
                .Where(x =>
                    x.FrameworkVersionId == state.FrameworkVersionId &&
                    x.FrameworkCode == pack.Code &&
                    x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Code)
                .ToArrayAsync(ct);

            var officialOutcomes = nodes
                .Where(x =>
                    x.IsOfficial &&
                    (x.NodeKind == "Standard" || x.NodeKind == "Outcome"))
                .ToArray();

            if (officialOutcomes.Length != state.OfficialNodeCount)
            {
                throw new InvalidOperationException(
                    $"Official outcome count drift for {pack.Code}. Expected {state.OfficialNodeCount}, got {officialOutcomes.Length}.");
            }

            var nodeById = nodes.ToDictionary(x => x.Id);
            var levels = pack.Levels
                .GroupBy(x => new { x.LogicalLevel, x.NativeLabel, x.Pathway })
                .Select(x => x.First())
                .OrderBy(x => x.LogicalLevel)
                .ThenBy(x => x.Pathway)
                .ToArray();

            foreach (var level in levels)
            {
                // Edulytics Mathematics product scope begins at Grade 1.
                //
                // Common Core Kindergarten remains in the verified official
                // framework for source integrity, but no Kindergarten
                // pedagogical product lessons are seeded.
                //
                // RemoveStaleLessonsSafelyAsync retires historical fallback
                // lessons and refuses removal if canonical content references
                // any stale lesson.
                if (
                    string.Equals(
                        pack.Code,
                        MathematicsCurriculumPackRegistry.CommonCoreCode,
                        StringComparison.Ordinal) &&
                    level.LogicalLevel == 1 &&
                    string.Equals(
                        level.NativeLabel,
                        "Kindergarten",
                        StringComparison.Ordinal))
                {
                    continue;
                }

                var ownedByBlueprint =
                    blueprints.Any(
                        x =>
                            string.Equals(
                                x.PackCode,
                                pack.Code,
                                StringComparison.Ordinal) &&
                            string.Equals(
                                x.VersionCode,
                                state.VersionCode,
                                StringComparison.Ordinal) &&
                            (
                                (
                                    x.SchemaVersion == 1 &&
                                    x.LogicalLevel ==
                                        level.LogicalLevel &&
                                    string.Equals(
                                        x.NativeLevel,
                                        level.NativeLabel,
                                        StringComparison.Ordinal) &&
                                    string.Equals(
                                        x.Pathway,
                                        level.Pathway,
                                        StringComparison.Ordinal)
                                )
                                ||
                                (
                                    x.SchemaVersion == 2 &&
                                    x.SuppressOutcomeFallbackForLogicalRange &&
                                    level.LogicalLevel >=
                                        x.LogicalLevelFrom &&
                                    level.LogicalLevel <=
                                        x.LogicalLevelTo
                                )
                            ));

                if (ownedByBlueprint)
                {
                    continue;
                }

                var applicable = officialOutcomes
                    .Where(x =>
                        x.LogicalLevelFrom <= level.LogicalLevel &&
                        x.LogicalLevelTo >= level.LogicalLevel &&
                        PathwayMatches(level.Pathway, x.Pathway))
                    .OrderBy(x => x.SortOrder)
                    .ThenBy(x => x.Code)
                    .ToArray();

                if (applicable.Length == 0)
                {
                    throw new InvalidOperationException(
                        $"No official Standard/Outcome applies to {pack.Code} logical level {level.LogicalLevel} ({level.NativeLabel}, {level.Pathway ?? "core"}).");
                }

                var pathwayKey = string.IsNullOrWhiteSpace(level.Pathway)
                    ? "CORE"
                    : NormalizeKey(level.Pathway);

                var nativeKey = NormalizeKey(level.NativeLabel);
                var unitCounters = new Dictionary<string, int>(StringComparer.Ordinal);
                var lessonSort = 0;

                foreach (var outcome in applicable)
                {
                    var unit = ResolveTeachingUnit(outcome, nodeById)
                        ?? throw new InvalidOperationException(
                            $"Official node {outcome.Code} has no Domain/Strand/Unit ancestor.");

                    var unitKey =
                        $"{unit.Code}:L{level.LogicalLevel}:{nativeKey}:{pathwayKey}";

                    unitCounters.TryGetValue(unitKey, out var withinUnit);
                    withinUnit++;
                    unitCounters[unitKey] = withinUnit;
                    lessonSort++;

                    var code =
                        $"PED:{pack.Code}:L{level.LogicalLevel}:{nativeKey}:{pathwayKey}:{NormalizeKey(outcome.Code)}";

                    var lessonId = G(
                        $"pedagogical|{state.FrameworkVersionId}|L{level.LogicalLevel}|{nativeKey}|{pathwayKey}|{outcome.Id}");

                    expectedLessons.Add(new CurriculumPedagogicalLesson
                    {
                        Id = lessonId,
                        FrameworkVersionId = state.FrameworkVersionId,
                        OfficialLessonNodeId = null,
                        Code = code,
                        UnitKey = unitKey,
                        UnitTitle = unit.Title,
                        Title = $"{unit.Title} — Lesson {withinUnit:D2}",
                        LogicalLevelFrom = level.LogicalLevel,
                        LogicalLevelTo = level.LogicalLevel,
                        NativeLevel = level.NativeLabel,
                        Pathway = level.Pathway,
                        SortOrder = lessonSort,
                        CreatedAtUtc = now,
                        UpdatedAtUtc = now
                    });

                    expectedMappings.Add(new CurriculumPedagogicalLessonOutcome
                    {
                        PedagogicalLessonId = lessonId,
                        FrameworkVersionId = state.FrameworkVersionId,
                        OutcomeNodeId = outcome.Id,
                        SortOrder = 1
                    });
                }
            }
        }
    }

    private static CurriculumPackContentNode? ResolveTeachingUnit(
        CurriculumPackContentNode outcome,
        IReadOnlyDictionary<Guid, CurriculumPackContentNode> nodeById)
    {
        var parentId = outcome.ParentId;

        while (parentId.HasValue &&
               nodeById.TryGetValue(parentId.Value, out var parent))
        {
            if (parent.NodeKind is "Domain" or "Strand" or "Unit")
                return parent;

            parentId = parent.ParentId;
        }

        return null;
    }

    private static bool PathwayMatches(
        string? levelPathway,
        string? officialPathway)
    {
        if (string.IsNullOrWhiteSpace(officialPathway))
            return true;

        if (string.IsNullOrWhiteSpace(levelPathway))
            return false;

        var wanted = levelPathway.Trim();
        var exact = officialPathway
            .Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Any(x => string.Equals(x, wanted, StringComparison.OrdinalIgnoreCase));

        if (exact)
            return true;

        var officialNormalized = NormalizeKey(officialPathway);
        var wantedNormalized = NormalizeKey(wanted);

        return officialNormalized.Contains(
                   wantedNormalized,
                   StringComparison.Ordinal) ||
               wantedNormalized.Contains(
                   officialNormalized,
                   StringComparison.Ordinal);
    }

    private static void ValidateExpectedGraph(
        IReadOnlyCollection<CurriculumPedagogicalLesson> lessons,
        IReadOnlyCollection<CurriculumPedagogicalLessonOutcome> mappings,
        IReadOnlySet<Guid> blueprintLessonIds)
    {
        var duplicateLessonIds = lessons
            .GroupBy(x => x.Id)
            .Where(x => x.Count() != 1)
            .Select(x => x.Key)
            .ToArray();

        if (duplicateLessonIds.Length != 0)
            throw new InvalidOperationException("Duplicate pedagogical lesson ids were generated.");

        var duplicateCodes = lessons
            .GroupBy(
                x => (x.FrameworkVersionId, x.Code),
                EqualityComparer<(Guid, string)>.Default)
            .Where(x => x.Count() != 1)
            .ToArray();

        if (duplicateCodes.Length != 0)
            throw new InvalidOperationException("Duplicate pedagogical lesson codes were generated.");

        var uaeLessonIds = lessons
            .Where(x =>
                x.OfficialLessonNodeId.HasValue &&
                !blueprintLessonIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToHashSet();

        if (uaeLessonIds.Count != 0)
            throw new InvalidOperationException("UAE pedagogical lesson cardinality drift.");

        var uaeMappings = mappings
            .Count(x => uaeLessonIds.Contains(x.PedagogicalLessonId));

        if (uaeMappings != 0)
            throw new InvalidOperationException("UAE pedagogical alignment cardinality drift.");

        var mappingCountByLesson = mappings
            .GroupBy(x => x.PedagogicalLessonId)
            .ToDictionary(x => x.Key, x => x.Count());

        var blueprintLessons =
            lessons
                .Where(
                    x =>
                        blueprintLessonIds.Contains(
                            x.Id))
                .ToArray();

        if (blueprintLessons.Length !=
            blueprintLessonIds.Count)
        {
            throw new InvalidOperationException(
                "Blueprint lesson identity/cardinality drift.");
        }

        var fallbackLessons =
            lessons
                .Where(
                    x =>
                        !blueprintLessonIds.Contains(
                            x.Id) &&
                        !uaeLessonIds.Contains(x.Id))
                .ToArray();

        if (fallbackLessons.Any(
                x =>
                    mappingCountByLesson
                        .GetValueOrDefault(
                            x.Id) != 1))
        {
            throw new InvalidOperationException(
                "Every fallback non-UAE pedagogical lesson must map " +
                "to exactly one applicable official Standard/Outcome.");
        }

        var duplicateMappings =
            mappings
                .GroupBy(
                    x => (
                        x.PedagogicalLessonId,
                        x.OutcomeNodeId))
                .Where(x => x.Count() != 1)
                .ToArray();

        if (duplicateMappings.Length != 0)
        {
            throw new InvalidOperationException(
                "Duplicate pedagogical lesson outcome mapping generated.");
        }

        if (mappings.Any(m =>
                lessons.All(l =>
                    l.Id != m.PedagogicalLessonId ||
                    l.FrameworkVersionId != m.FrameworkVersionId)))
        {
            throw new InvalidOperationException(
                "Pedagogical mapping points outside its lesson framework version.");
        }
    }

    // Grade 4 Common changed academic sources from the legacy 93-lesson English
    // sequence to the selected 132-lesson Arabic sequence. The same LessonCode
    // alone does not establish the same academic identity. Never repurpose the
    // persisted lesson UUID and all its relationships by rewriting its title
    // on the existing framework version. A separately versioned migration must
    // preserve the old material and explicitly establish new identities.
    private static void EnsureNoUnsafeGrade4IdentityMutation(
        CurriculumPedagogicalLesson current,
        CurriculumPedagogicalLesson expected)
    {
        const string grade4Prefix = "PED:UAE-MOE-MATH:L4:COMMON:";
        if (!current.Code.StartsWith(grade4Prefix, StringComparison.Ordinal) &&
            !expected.Code.StartsWith(grade4Prefix, StringComparison.Ordinal))
            return;

        if (!string.Equals(current.Code, expected.Code, StringComparison.Ordinal) ||
            !string.Equals(current.Title, expected.Title, StringComparison.Ordinal) ||
            current.FrameworkVersionId != expected.FrameworkVersionId)
        {
            throw new InvalidOperationException(
                "UAE Grade 4 lesson identity collision: refusing to rewrite " +
                "persisted English/old textbook lessons as different Arabic " +
                "academic content in the same framework version. " +
                "Release requires a separately versioned and rehearsed mapping.");
        }
    }

    private static void EnsureNoUnsafeGrade4Retirement(
        CurriculumPedagogicalLesson obsolete)
    {
        if (obsolete.Code.StartsWith(
                "PED:UAE-MOE-MATH:L4:COMMON:",
                StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "UAE Grade 4 legacy canonical content exists on a stale lesson. " +
                "Do not delete or reattach it by coincidental LessonCode; " +
                "migrate on an isolated framework version with explicit mapping.");
        }
    }

    // Production Grade 4 93→132 owner-approved replacement; this trigger
    // is intentionally not enabled for an ordinary app startup.
    private static bool IsExplicitGrade4ReplacementToken(string? value) =>
        string.Equals(
            value,
            "CONFIRM_REPLACE_OLD_GRADE4_93_WITH_NEW_132",
            StringComparison.Ordinal);

    private static string FingerprintLegacyGrade4(
        IEnumerable<CurriculumPedagogicalLesson> lessons)
    {
        var canonical = string.Join(
            "\n",
            lessons
                .OrderBy(x => x.Code, StringComparer.Ordinal)
                .Select(x => $"{x.Code}|{x.Title}|{x.Id:D}"));
        return Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(canonical)))
            .ToLowerInvariant();
    }

    private async Task ReplaceOnlyVerifiedLegacyGrade4Async(
        IReadOnlyCollection<CurriculumPedagogicalLesson> expectedLessons,
        CancellationToken ct)
    {
        const string prefix = "PED:UAE-MOE-MATH:L4:COMMON:";
        const string expectedOldFingerprint =
            "55b7798964f7f3e93c9186037cbed0c55702a82f265edf69e2089b851def2084";

        var expectedGrade4 = expectedLessons
            .Where(x => x.Code.StartsWith(prefix, StringComparison.Ordinal))
            .OrderBy(x => x.Code, StringComparer.Ordinal)
            .ToArray();

        if (expectedGrade4.Length != 132 ||
            expectedGrade4.Select(x => x.Code).Distinct(StringComparer.Ordinal).Count() != 132 ||
            expectedGrade4.Select(x => x.FrameworkVersionId).Distinct().Count() != 1)
            throw new InvalidOperationException(
                "Grade 4 replacement requires exactly 132 unique validated target lesson identities.");

        var old = await _db.CurriculumPedagogicalLessons
            .Where(x => x.Code.StartsWith(prefix))
            .AsNoTracking()
            .ToArrayAsync(ct);

        if (old.Length == 132)
        {
            var targetById = expectedGrade4.ToDictionary(x => x.Id);
            if (old.All(x =>
                    targetById.TryGetValue(x.Id, out var target) &&
                    target.Code == x.Code && target.Title == x.Title &&
                    target.FrameworkVersionId == x.FrameworkVersionId))
                return; // Second startup after successful owner-approved swap.
            throw new InvalidOperationException(
                "Grade 4 has 132 persisted lessons but titles or deterministic IDs differ; refusing overwrite.");
        }

        if (old.Length == 0)
            return; // Fresh installation; nothing to remove.

        if (old.Length != 93 ||
            FingerprintLegacyGrade4(old) != expectedOldFingerprint ||
            old.Any(x => x.FrameworkVersionId != expectedGrade4[0].FrameworkVersionId))
            throw new InvalidOperationException(
                "Production Grade 4 93-lesson baseline differs from the backed-up owner-approved snapshot.");

        var oldIds = old.Select(x => x.Id).ToArray();
        var content = await _db.CurriculumLessonContents
            .Where(x => oldIds.Contains(x.PedagogicalLessonId))
            .ToArrayAsync(ct);

        if (content.Length != 93)
            throw new InvalidOperationException(
                "Refusing Grade 4 replace: expected exactly 93 backed-up canonical content rows.");

        var contentIds = content.Select(x => x.Id).ToArray();
        if (await _db.CurriculumLessonContentTranslations
                .AnyAsync(x => contentIds.Contains(x.CurriculumLessonContentId), ct) ||
            await _db.AssessmentItems.AnyAsync(x =>
                x.CurriculumPedagogicalLessonId.HasValue &&
                oldIds.Contains(x.CurriculumPedagogicalLessonId.Value), ct) ||
            await _db.PracticeAttempts.AnyAsync(x =>
                x.CurriculumPedagogicalLessonId.HasValue &&
                oldIds.Contains(x.CurriculumPedagogicalLessonId.Value), ct) ||
            await _db.AdaptivePracticeSessions.AnyAsync(x =>
                oldIds.Contains(x.CurriculumPedagogicalLessonId), ct) ||
            await _db.AdaptivePracticeShadowObservations.AnyAsync(x =>
                oldIds.Contains(x.CurriculumPedagogicalLessonId), ct))
        {
            throw new InvalidOperationException(
                "Grade 4 old lessons have learner/assessment/content-translation dependencies. " +
                "Manual migration needed; automatic deletion is forbidden.");
        }

        var oldMappings = await _db.CurriculumPedagogicalLessonOutcomes
            .Where(x => oldIds.Contains(x.PedagogicalLessonId))
            .ToArrayAsync(ct);

        _db.CurriculumPedagogicalLessonOutcomes.RemoveRange(oldMappings);
        _db.CurriculumLessonContents.RemoveRange(content);
        _db.CurriculumPedagogicalLessons.RemoveRange(old);
        await _db.SaveChangesAsync(ct);

        Console.WriteLine(
            "G4_OWNER_REPLACEMENT_REMOVED_93_LEGACY_LESSONS_AND_CONTENTS_TRANSACTION_PENDING");
    }

    private async Task UpsertLessonsAsync(
        IReadOnlyCollection<CurriculumPedagogicalLesson> expected,
        CancellationToken ct)
    {
        var versionIds = expected
            .Select(x => x.FrameworkVersionId)
            .Distinct()
            .ToArray();

        var existing = await _db.CurriculumPedagogicalLessons
            .Where(x => versionIds.Contains(x.FrameworkVersionId))
            .ToArrayAsync(ct);

        var byId = existing.ToDictionary(x => x.Id);

        foreach (var row in expected)
        {
            if (byId.TryGetValue(row.Id, out var current))
            {
                EnsureNoUnsafeGrade4IdentityMutation(current, row);
                if (!TryReconcileAcceptedUaeOfficialLessonProjection(
                        current,
                        row) &&
                    !TryReconcileAcceptedUaeBlueprintLessonProjection(
                        current,
                        row) &&
                    !TryReconcileAcceptedCambridgeBlueprintLessonProjection(
                        current,
                        row) &&
                    !TryUpgradeAcceptedCommonCoreGrade1B3Lesson(
                        current,
                        row) &&
                    !TryReconcileG1PublisherLessonTitle(
                        current,
                        row))
                {
                    EnsureLessonMatches(
                        current,
                        row);
                }

                continue;
            }

            _db.CurriculumPedagogicalLessons.Add(row);
        }

        await _db.SaveChangesAsync(ct);
    }

    private async Task UpsertMappingsAsync(
        IReadOnlyCollection<CurriculumPedagogicalLesson> expectedLessons,
        IReadOnlyCollection<CurriculumPedagogicalLessonOutcome> expected,
        CancellationToken ct)
    {
        var lessonIds =
            expectedLessons
                .Select(x => x.Id)
                .Distinct()
                .ToArray();

        var existing =
            await _db.CurriculumPedagogicalLessonOutcomes
                .Where(
                    x =>
                        lessonIds.Contains(
                            x.PedagogicalLessonId))
                .ToArrayAsync(ct);

        var expectedKeys =
            expected
                .Select(
                    x => (
                        x.PedagogicalLessonId,
                        x.OutcomeNodeId))
                .ToHashSet();

        var unexpected =
            existing
                .Where(
                    x =>
                        !expectedKeys.Contains(
                            (
                                x.PedagogicalLessonId,
                                x.OutcomeNodeId
                            )))
                .ToArray();

        if (unexpected.Length != 0)
        {
            var expectedLessonById =
                expectedLessons.ToDictionary(x => x.Id);

            var unexpectedOutsideAcceptedRebuilds =
                unexpected
                    .Where(
                        x =>
                            !expectedLessonById.TryGetValue(
                                x.PedagogicalLessonId,
                                out var lesson) ||
                            (
                                !lesson.Code.StartsWith(
                                    "PED:UAE-MOE-MATH:",
                                    StringComparison.Ordinal) &&
                                !lesson.Code.StartsWith(
                                    "PED:CAMBRIDGE-INTL-MATH:",
                                    StringComparison.Ordinal) &&
                                !CommonCoreOfficialOutcomeMappingCorrections
                                    .IsTarget(lesson.Code)
                            ))
                    .ToArray();

            if (unexpectedOutsideAcceptedRebuilds.Length != 0)
            {
                throw new InvalidOperationException(
                    "Unexpected existing pedagogical outcome alignment drift: " +
                    string.Join(
                        ", ",
                        unexpectedOutsideAcceptedRebuilds.Select(
                            x =>
                                $"{x.PedagogicalLessonId}:" +
                                $"{x.OutcomeNodeId}")));
            }

            // UAE and Cambridge rebuild lesson identities are deterministic.
            // A reviewed source-driven rebuild can legitimately replace the
            // formal target for an existing stable lesson slot. Remove only
            // stale mappings belonging to those explicitly accepted rebuild
            // scopes; every other framework remains fail-closed.
            _db.CurriculumPedagogicalLessonOutcomes
                .RemoveRange(unexpected);
        }

        var unexpectedKeys =
            unexpected
                .Select(
                    x => (
                        x.PedagogicalLessonId,
                        x.OutcomeNodeId))
                .ToHashSet();

        var byKey =
            existing
                .Where(
                    x =>
                        !unexpectedKeys.Contains(
                            (
                                x.PedagogicalLessonId,
                                x.OutcomeNodeId)))
                .ToDictionary(
                    x => (
                        x.PedagogicalLessonId,
                        x.OutcomeNodeId));

        foreach (var row in expected)
        {
            var key =
                (
                    row.PedagogicalLessonId,
                    row.OutcomeNodeId
                );

            if (byKey.TryGetValue(
                    key,
                    out var current))
            {
                if (current.FrameworkVersionId !=
                        row.FrameworkVersionId ||
                    current.SortOrder !=
                        row.SortOrder)
                {
                    throw new InvalidOperationException(
                        $"Pedagogical lesson outcome alignment drift: " +
                        $"{key.PedagogicalLessonId}:" +
                        $"{key.OutcomeNodeId}.");
                }

                continue;
            }

            _db.CurriculumPedagogicalLessonOutcomes
                .Add(row);
        }

        await _db.SaveChangesAsync(ct);
    }

    private async Task RemoveStaleLessonsSafelyAsync(
        IReadOnlyCollection<CurriculumPedagogicalLesson> expected,
        CancellationToken ct)
    {
        var versionIds = expected
            .Select(x => x.FrameworkVersionId)
            .Distinct()
            .ToArray();

        var expectedIds = expected
            .Select(x => x.Id)
            .ToHashSet();

        var allExisting = await _db.CurriculumPedagogicalLessons
            .Where(x => versionIds.Contains(x.FrameworkVersionId))
            .ToArrayAsync(ct);

        // Grade 8 Advanced was removed from the offered/seeded curriculum,
        // but historical school adoptions and learner data may still reference
        // its legacy rows. Ordinary startup maintenance must never unlink or
        // cascade-delete those records. The owner-directed retirement is a
        // separate, explicitly scoped production transaction.
        const string retiredGrade8AdvancedPrefix =
            "PED:UAE-MOE-MATH:L8:ADVANCED:";
        // G10 Advanced is no longer an offered catalogue. Preserve historical
        // records, assessments and learner links until the explicit G10 migration
        // is rehearsed and approved; removing an embedded resource is not a DB deletion token.
        const string retiredGrade10AdvancedPrefix = "PED:UAE-MOE-MATH:L10:ADVANCED:";
        var stale = allExisting
            .Where(x => !expectedIds.Contains(x.Id) &&
                !x.Code.StartsWith(retiredGrade8AdvancedPrefix,
                    StringComparison.Ordinal) &&
                !x.Code.StartsWith(retiredGrade10AdvancedPrefix,
                    StringComparison.Ordinal) &&
                // Scoped Grade9 records are never purged by ordinary
                // maintenance after the explicit owner-approved cutover.
                !x.Code.StartsWith("PED:UAE-MOE-MATH:L9:GENERAL:",
                    StringComparison.Ordinal))
            .ToArray();

        if (stale.Length == 0)
            return;

        var staleIds = stale
            .Select(x => x.Id)
            .ToArray();

        var canonicalContents =
            await _db.CurriculumLessonContents
                .Where(x => staleIds.Contains(x.PedagogicalLessonId))
                .ToArrayAsync(ct);

        if (canonicalContents.Length != 0)
        {
            var expectedByIdentity = expected
                .GroupBy(x => (x.FrameworkVersionId, x.Code))
                .ToDictionary(
                    x => x.Key,
                    x => x.Single());

            var staleById = stale.ToDictionary(x => x.Id);
            var nonUaeReferences = canonicalContents
                .Where(content =>
                    !staleById[content.PedagogicalLessonId].Code.StartsWith(
                        "PED:UAE-MOE-MATH:",
                        StringComparison.Ordinal))
                .Select(x => x.PedagogicalLessonId)
                .Distinct()
                .ToArray();

            if (nonUaeReferences.Length != 0)
            {
                throw new InvalidOperationException(
                    "Refusing to reconcile obsolete pseudo-lesson canonical content outside the UAE migration scope. " +
                    $"Referenced lesson ids: {string.Join(", ", nonUaeReferences)}");
            }

            var targetIds = canonicalContents
                .Select(content =>
                {
                    var obsolete = staleById[content.PedagogicalLessonId];
                    return expectedByIdentity.TryGetValue(
                        (obsolete.FrameworkVersionId, obsolete.Code),
                        out var target)
                            ? target.Id
                            : Guid.Empty;
                })
                .Where(x => x != Guid.Empty)
                .Distinct()
                .ToArray();

            var occupiedTargetIds = targetIds.Length == 0
                ? []
                : await _db.CurriculumLessonContents
                    .AsNoTracking()
                    .Where(x => targetIds.Contains(x.PedagogicalLessonId))
                    .Select(x => x.PedagogicalLessonId)
                    .Distinct()
                    .ToArrayAsync(ct);

            if (occupiedTargetIds.Length != 0)
            {
                throw new InvalidOperationException(
                    "Refusing to reconcile obsolete UAE pseudo-lesson content because the canonical target already has content. " +
                    $"Target lesson ids: {string.Join(", ", occupiedTargetIds)}");
            }

            var retiredContents =
                new List<CurriculumLessonContent>();

            foreach (var content in canonicalContents)
            {
                var obsolete = staleById[content.PedagogicalLessonId];
                EnsureNoUnsafeGrade4Retirement(obsolete);
                if (expectedByIdentity.TryGetValue(
                        (obsolete.FrameworkVersionId, obsolete.Code),
                        out var target))
                {
                    content.PedagogicalLessonId = target.Id;
                    content.UpdatedAtUtc = DateTime.UtcNow;
                    continue;
                }

                // UAE canonical content packs are source-certified against
                // the current pedagogical graph by the production CI gate.
                // A referenced UAE row that is absent from the complete
                // expected graph is therefore a retired pre-rebuild
                // projection, not a current canonical target. Do not load
                // and materialize the full embedded content corpus here:
                // doing so duplicates the canonical seeder's large startup
                // working set during a rolling production deploy.
                retiredContents.Add(content);
            }

            if (retiredContents.Count != 0)
            {
                _db.CurriculumLessonContents.RemoveRange(retiredContents);
            }

            await _db.SaveChangesAsync(ct);
        }

        var expectedByStaleIdentity = expected
            .GroupBy(x => (x.FrameworkVersionId, x.Code))
            .ToDictionary(x => x.Key, x => x.Single());

        var staleByLessonId = stale.ToDictionary(x => x.Id);
        var assessmentItems = await _db.AssessmentItems
            .Where(x =>
                x.CurriculumPedagogicalLessonId.HasValue &&
                staleIds.Contains(x.CurriculumPedagogicalLessonId.Value))
            .ToArrayAsync(ct);
        var practiceAttempts = await _db.PracticeAttempts
            .Where(x =>
                x.CurriculumPedagogicalLessonId.HasValue &&
                staleIds.Contains(x.CurriculumPedagogicalLessonId.Value))
            .ToArrayAsync(ct);

        foreach (var reference in assessmentItems)
        {
            var obsolete = staleByLessonId[
                reference.CurriculumPedagogicalLessonId!.Value];

            if (!obsolete.Code.StartsWith(
                    "PED:UAE-MOE-MATH:",
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Refusing to reconcile AssessmentItem references outside the UAE migration scope.");
            }

            reference.CurriculumPedagogicalLessonId =
                expectedByStaleIdentity.TryGetValue(
                    (obsolete.FrameworkVersionId, obsolete.Code),
                    out var target)
                    ? target.Id
                    : null;
        }

        foreach (var reference in practiceAttempts)
        {
            var obsolete = staleByLessonId[
                reference.CurriculumPedagogicalLessonId!.Value];

            if (!obsolete.Code.StartsWith(
                    "PED:UAE-MOE-MATH:",
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Refusing to reconcile PracticeAttempt references outside the UAE migration scope.");
            }

            reference.CurriculumPedagogicalLessonId =
                expectedByStaleIdentity.TryGetValue(
                    (obsolete.FrameworkVersionId, obsolete.Code),
                    out var target)
                    ? target.Id
                    : null;
        }

        var staleMappings = await _db.CurriculumPedagogicalLessonOutcomes
            .Where(x => staleIds.Contains(x.PedagogicalLessonId))
            .ToArrayAsync(ct);

        _db.CurriculumPedagogicalLessonOutcomes.RemoveRange(staleMappings);
        _db.CurriculumPedagogicalLessons.RemoveRange(stale);
        await _db.SaveChangesAsync(ct);
    }

    private static bool TryReconcileAcceptedUaeOfficialLessonProjection(
        CurriculumPedagogicalLesson current,
        CurriculumPedagogicalLesson expected)
    {
        if (!expected.Code.StartsWith(
                "PED:UAE-MOE-MATH:",
                StringComparison.Ordinal) ||
            expected.OfficialLessonNodeId != expected.Id)
        {
            return false;
        }

        // These 42 rows are a deterministic projection of already-validated
        // official UAE Lesson nodes. Accept only the same persisted identity
        // and resynchronize derived descriptive fields from that authoritative
        // node. This keeps production upgrades fail-closed for any identity
        // drift while allowing older Phase29 projections to converge.
        var legacyOfficialLessonNodeId =
            G(
                $"node|{MathematicsCurriculumPackRegistry.UaeCode}|" +
                $"MOE-2026-2027-T1|" +
                $"{expected.Code["PED:".Length..]}");

        if (current.Id != expected.Id ||
            current.FrameworkVersionId != expected.FrameworkVersionId ||
            !string.Equals(
                current.Code,
                expected.Code,
                StringComparison.Ordinal) ||
            (
                current.OfficialLessonNodeId.HasValue &&
                current.OfficialLessonNodeId != expected.OfficialLessonNodeId &&
                current.OfficialLessonNodeId != legacyOfficialLessonNodeId
            ))
        {
            return false;
        }

        current.OfficialLessonNodeId =
            expected.OfficialLessonNodeId;
        current.UnitKey =
            expected.UnitKey;
        current.UnitTitle =
            expected.UnitTitle;
        current.Title =
            expected.Title;
        current.LogicalLevelFrom =
            expected.LogicalLevelFrom;
        current.LogicalLevelTo =
            expected.LogicalLevelTo;
        current.NativeLevel =
            expected.NativeLevel;
        current.Pathway =
            expected.Pathway;
        current.SortOrder =
            expected.SortOrder;
        current.UpdatedAtUtc =
            DateTime.UtcNow;

        return true;
    }

    private static bool TryReconcileAcceptedUaeBlueprintLessonProjection(
        CurriculumPedagogicalLesson current,
        CurriculumPedagogicalLesson expected)
    {
        if (!expected.Code.StartsWith(
                "PED:UAE-MOE-MATH:",
                StringComparison.Ordinal) ||
            !expected.OfficialLessonNodeId.HasValue ||
            expected.OfficialLessonNodeId == expected.Id)
        {
            return false;
        }

        // UAE blueprint lesson Ids are deterministic from
        // FrameworkVersionId + BlueprintCode + SourceLessonCode. The official
        // rebuild intentionally changed the projected LessonCode/title/unit
        // and official reference for some source lesson slots while retaining
        // that deterministic pedagogical identity. Reconcile only an exact
        // identity match; any Id/version drift still fails closed.
        if (current.Id != expected.Id ||
            current.FrameworkVersionId != expected.FrameworkVersionId)
        {
            return false;
        }

        current.OfficialLessonNodeId =
            expected.OfficialLessonNodeId;
        current.Code =
            expected.Code;
        current.UnitKey =
            expected.UnitKey;
        current.UnitTitle =
            expected.UnitTitle;
        current.Title =
            expected.Title;
        current.LogicalLevelFrom =
            expected.LogicalLevelFrom;
        current.LogicalLevelTo =
            expected.LogicalLevelTo;
        current.NativeLevel =
            expected.NativeLevel;
        current.Pathway =
            expected.Pathway;
        current.SortOrder =
            expected.SortOrder;
        current.UpdatedAtUtc =
            DateTime.UtcNow;

        return true;
    }

    private static bool TryReconcileAcceptedCambridgeBlueprintLessonProjection(
        CurriculumPedagogicalLesson current,
        CurriculumPedagogicalLesson expected)
    {
        if (!expected.Code.StartsWith(
                "PED:CAMBRIDGE-INTL-MATH:",
                StringComparison.Ordinal))
        {
            return false;
        }

        // Cambridge blueprint lesson identities are deterministic and remain
        // stable across the reviewed official-mapping rebuild. Some legacy
        // slots were intentionally retitled/re-scoped in place when the old
        // topic did not belong to the current Stage/tier/syllabus. Reconcile
        // only the exact persisted identity and framework version; any identity
        // drift remains fail-closed.
        if (current.Id != expected.Id ||
            current.FrameworkVersionId != expected.FrameworkVersionId ||
            !string.Equals(
                current.Code,
                expected.Code,
                StringComparison.Ordinal))
        {
            return false;
        }

        current.OfficialLessonNodeId =
            expected.OfficialLessonNodeId;
        current.UnitKey =
            expected.UnitKey;
        current.UnitTitle =
            expected.UnitTitle;
        current.Title =
            expected.Title;
        current.LogicalLevelFrom =
            expected.LogicalLevelFrom;
        current.LogicalLevelTo =
            expected.LogicalLevelTo;
        current.NativeLevel =
            expected.NativeLevel;
        current.Pathway =
            expected.Pathway;
        current.SortOrder =
            expected.SortOrder;
        current.UpdatedAtUtc =
            DateTime.UtcNow;

        return true;
    }

    private static bool TryUpgradeAcceptedCommonCoreGrade1B3Lesson(
        CurriculumPedagogicalLesson current,
        CurriculumPedagogicalLesson expected)
    {
        const string grade1Prefix =
            "PED:US-CCSS-MATH:L2:GRADE-1:CORE:";

        if (!expected.Code.StartsWith(
                grade1Prefix,
                StringComparison.Ordinal))
        {
            return false;
        }

        var oaAffected =
            expected.Code.EndsWith(
                ":CCSS-1-OA-B-4",
                StringComparison.Ordinal) ||
            expected.Code.EndsWith(
                ":CCSS-1-OA-C-5",
                StringComparison.Ordinal) ||
            expected.Code.EndsWith(
                ":CCSS-1-OA-C-6",
                StringComparison.Ordinal) ||
            expected.Code.EndsWith(
                ":CCSS-1-OA-D-7",
                StringComparison.Ordinal) ||
            expected.Code.EndsWith(
                ":CCSS-1-OA-D-8",
                StringComparison.Ordinal);

        var practiceAffected =
            expected.Code.EndsWith(
                ":CCSS-MP-1",
                StringComparison.Ordinal) ||
            expected.Code.EndsWith(
                ":CCSS-MP-2",
                StringComparison.Ordinal) ||
            expected.Code.EndsWith(
                ":CCSS-MP-3",
                StringComparison.Ordinal) ||
            expected.Code.EndsWith(
                ":CCSS-MP-4",
                StringComparison.Ordinal) ||
            expected.Code.EndsWith(
                ":CCSS-MP-5",
                StringComparison.Ordinal) ||
            expected.Code.EndsWith(
                ":CCSS-MP-6",
                StringComparison.Ordinal) ||
            expected.Code.EndsWith(
                ":CCSS-MP-7",
                StringComparison.Ordinal) ||
            expected.Code.EndsWith(
                ":CCSS-MP-8",
                StringComparison.Ordinal);

        if (!oaAffected &&
            !practiceAffected)
        {
            return false;
        }

        if (current.FrameworkVersionId !=
                expected.FrameworkVersionId ||
            current.OfficialLessonNodeId !=
                expected.OfficialLessonNodeId ||
            !string.Equals(
                current.Code,
                expected.Code,
                StringComparison.Ordinal) ||
            !string.Equals(
                current.UnitKey,
                expected.UnitKey,
                StringComparison.Ordinal) ||
            !string.Equals(
                current.UnitTitle,
                expected.UnitTitle,
                StringComparison.Ordinal) ||
            current.LogicalLevelFrom !=
                expected.LogicalLevelFrom ||
            current.LogicalLevelTo !=
                expected.LogicalLevelTo ||
            !string.Equals(
                current.NativeLevel,
                expected.NativeLevel,
                StringComparison.Ordinal) ||
            !string.Equals(
                current.Pathway,
                expected.Pathway,
                StringComparison.Ordinal) ||
            current.SortOrder !=
                expected.SortOrder - 1)
        {
            return false;
        }

        if (oaAffected)
        {
            const string marker =
                " — Lesson ";

            var markerIndex =
                expected.Title.LastIndexOf(
                    marker,
                    StringComparison.Ordinal);

            if (markerIndex < 0)
            {
                return false;
            }

            var numberStart =
                markerIndex +
                marker.Length;

            var currentNumberText =
                expected.Title[
                    numberStart..];

            if (!int.TryParse(
                    currentNumberText,
                    out var currentNumber) ||
                currentNumber <= 1)
            {
                return false;
            }

            var historicalTitle =
                expected.Title[
                    ..numberStart] +
                (currentNumber - 1)
                    .ToString("D2");

            if (!string.Equals(
                    current.Title,
                    historicalTitle,
                    StringComparison.Ordinal))
            {
                return false;
            }

            current.Title =
                expected.Title;
        }
        else
        {
            // Adding 1.OA.B.3 increases the Grade 1 global
            // fallback lesson SortOrder before the eight
            // Mathematical Practices. Their unit-local titles
            // remain unchanged.
            if (!string.Equals(
                    current.Title,
                    expected.Title,
                    StringComparison.Ordinal))
            {
                return false;
            }
        }

        current.SortOrder =
            expected.SortOrder;

        current.UpdatedAtUtc =
            DateTime.UtcNow;

        return true;
    }

    private static bool TryReconcileG1PublisherLessonTitle(
        CurriculumPedagogicalLesson current,
        CurriculumPedagogicalLesson expected)
    {
        if(!CommonCoreG1Unit2NextFiveSourceTeachingCorrections
            .TryGetVerifiedPublisherTitle(expected.Code,out var historical,
                out var publisher))
            return false;
        if(expected.Title!=publisher ||
            (current.Title!=historical && current.Title!=publisher))
            throw new InvalidOperationException(
                $"G1 U02 source title migration refused: {expected.Code}");
        if(current.Title==historical)
        {
            current.Title=publisher;
            current.UpdatedAtUtc=DateTime.UtcNow;
        }
        // Every property except the explicitly authorized title still has
        // to agree with the canonical historical curriculum projection.
        EnsureLessonMatches(current,expected);
        return true;
    }

    private static void EnsureLessonMatches(
        CurriculumPedagogicalLesson current,
        CurriculumPedagogicalLesson expected)
    {
        if (current.FrameworkVersionId != expected.FrameworkVersionId ||
            current.OfficialLessonNodeId != expected.OfficialLessonNodeId ||
            !string.Equals(current.Code, expected.Code, StringComparison.Ordinal) ||
            !string.Equals(current.UnitKey, expected.UnitKey, StringComparison.Ordinal) ||
            !string.Equals(current.UnitTitle, expected.UnitTitle, StringComparison.Ordinal) ||
            !string.Equals(current.Title, expected.Title, StringComparison.Ordinal) ||
            current.LogicalLevelFrom != expected.LogicalLevelFrom ||
            current.LogicalLevelTo != expected.LogicalLevelTo ||
            !string.Equals(current.NativeLevel, expected.NativeLevel, StringComparison.Ordinal) ||
            !string.Equals(current.Pathway, expected.Pathway, StringComparison.Ordinal) ||
            current.SortOrder != expected.SortOrder)
        {
            throw new InvalidOperationException(
                $"Pedagogical lesson baseline drift: {expected.Code}.");
        }
    }

    private static string NormalizeKey(string value)
    {
        var normalized = Regex.Replace(
            value.Trim().ToUpperInvariant(),
            @"[^A-Z0-9]+",
            "-");

        return normalized.Trim('-');
    }

    private static Guid G(string value)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        Span<byte> bytes = stackalloc byte[16];
        hash.AsSpan(0, 16).CopyTo(bytes);
        bytes[6] = (byte)((bytes[6] & 0x0f) | 0x50);
        bytes[8] = (byte)((bytes[8] & 0x3f) | 0x80);
        return new Guid(bytes);
    }
}
