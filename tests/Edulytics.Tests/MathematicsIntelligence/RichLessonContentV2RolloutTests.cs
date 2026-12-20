using System.Text.Json;
using Edulytics.Core.Curriculum;
using Edulytics.Core.Lessons;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Data.Seeding;
using Edulytics.Services.LessonContent;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class RichLessonContentV2RolloutTests
{
    [Fact]
    public void R8_ClassifiesTheWholeCatalogue_AndCompilesEveryEligibleEnglishAndPolishLesson()
    {
        var documents = MathematicsCanonicalLessonContentSeeder
            .LoadEmbeddedDocuments()
            .OrderBy(x => x.PackCode, StringComparer.Ordinal)
            .ToArray();

        var rows = new List<object>();
        var readyCurated = 0;
        var readyRuntime = 0;
        var blockedLocalized = 0;
        var blockedContract = 0;
        var blockedGeneration = 0;

        foreach (var document in documents)
        {
            foreach (var lesson in document.Lessons)
            {
                var translation = ChooseTranslation(document, lesson);
                var explicitRich = RichLessonContentV2Registry.Find(
                    lesson.LessonCode,
                    translation.CultureCode);

                string status;
                string reason;

                if (explicitRich is not null)
                {
                    readyCurated++;
                    status = "RichContentReadyCurated";
                    reason = "Reviewed Rich V2 sidecar.";
                }
                else if (!string.Equals(
                             NormalizeCulture(translation.CultureCode),
                             "en",
                             StringComparison.Ordinal) &&
                         !string.Equals(
                             NormalizeCulture(translation.CultureCode),
                             "pl",
                             StringComparison.Ordinal))
                {
                    blockedLocalized++;
                    status = "BlockedLocalizedAuthoring";
                    reason =
                        "No reviewed Rich V2 runtime authoring path exists for this academic language.";
                }
                else if (!LessonPracticeContractRegistry.TryResolve(
                             lesson.LessonCode,
                             out var contract) ||
                         contract is null ||
                         !string.Equals(
                             contract.Readiness,
                             "READY_VERIFIED",
                             StringComparison.OrdinalIgnoreCase))
                {
                    blockedContract++;
                    status = "BlockedPracticeContract";
                    reason =
                        "No READY_VERIFIED lesson Practice contract is available for safe exact-example compilation.";
                }
                else
                {
                    var supported = contract.AllowedQuestionFamilies
                        .Where(ExactSkillContractQuestionEngine.SupportsFamily)
                        .Distinct(StringComparer.Ordinal)
                        .ToArray();

                    if (supported.Length == 0 ||
                        supported.Length !=
                        contract.AllowedQuestionFamilies
                            .Distinct(StringComparer.Ordinal)
                            .Count())
                    {
                        blockedGeneration++;
                        status = "BlockedGeneration";
                        reason =
                            "One or more approved question families are not supported by the exact Mathematics engine.";
                    }
                    else
                    {
                        readyRuntime++;
                        status = "RichContentReadyRuntimeVerified";
                        reason =
                            "Eligible for deterministic compilation from canonical lesson content plus READY_VERIFIED " +
                            "Practice contract. Worked examples are generated, solved and independently verified at runtime.";
                    }
                }

                rows.Add(new
                {
                    lessonCode = lesson.LessonCode,
                    packCode = document.PackCode,
                    cultureCode = translation.CultureCode,
                    title = translation.Title,
                    isSupporting = lesson.IsSupporting || lesson.OutcomeCodes.Count == 0,
                    officialOutcomeCount = lesson.OutcomeCodes.Count,
                    status,
                    reason
                });
            }
        }

        Assert.Equal(5183 - 93 + 132 - 59 + 128 - 62 + 78 - 77 + 76 - 77 - 220 + 82 - 48 - 52 + 148 - 123 + 130, rows.Count);
        // Curated count is data-driven: newly authored grades must not fail
        // rollout merely because the historical global total was pinned.
        // A curated sidecar with an unknown lesson or unexpected locale
        // fails closed instead of inflating the accepted count.
        var curatedLessons = RichLessonContentV2Registry.AllDocuments
            .SelectMany(x => x.Lessons)
            .ToArray();
        Assert.Equal(
            curatedLessons.Length,
            curatedLessons.Select(x => x.LessonCode)
                .Distinct(StringComparer.Ordinal)
                .Count());
        Assert.Equal(
            145,
            curatedLessons.Count(x => x.LessonCode.StartsWith(
                "PED:US-CCSS-MATH:G7:", StringComparison.Ordinal)));
        Assert.Equal(
            131,
            curatedLessons.Count(x => x.LessonCode.StartsWith(
                "PED:US-CCSS-MATH:G8:", StringComparison.Ordinal)));

        Assert.Equal(148, curatedLessons.Count(x => x.LessonCode.StartsWith(
            "PED:UAE-MOE-MATH:L10:GENERAL:", StringComparison.Ordinal)));
        Assert.DoesNotContain(curatedLessons, x => x.LessonCode.StartsWith(
            "PED:UAE-MOE-MATH:L10:ADVANCED:", StringComparison.Ordinal) ||
            x.LessonCode.StartsWith("PED:UAE-MOE-MATH:L10:APPLIED:", StringComparison.Ordinal));

        Assert.Equal(130, curatedLessons.Count(x => x.LessonCode.StartsWith(
            "PED:UAE-MOE-MATH:L11:UNIFIED:", StringComparison.Ordinal)));
        Assert.DoesNotContain(curatedLessons, x => x.LessonCode.StartsWith(
            "PED:UAE-MOE-MATH:L11:", StringComparison.Ordinal) &&
            !x.LessonCode.StartsWith("PED:UAE-MOE-MATH:L11:UNIFIED:", StringComparison.Ordinal));

        var canonicalCodes = documents
            .SelectMany(x => x.Lessons)
            .Select(x => x.LessonCode)
            .ToHashSet(StringComparer.Ordinal);
        Assert.All(curatedLessons, lesson =>
        {
            Assert.Contains(lesson.LessonCode, canonicalCodes);
            // UAE Grade 4 Common and Grade 5 General have their own reviewed,
            // first-party Arabic Rich V2 sidecars. UAE G8 General also has\n            // its own 76 original Arabic RichV2 lessons. Never silently reclassify
            // another curated cohort as an accepted locale.
            if (lesson.LessonCode.StartsWith(
                    "PED:UAE-MOE-MATH:L4:COMMON:", StringComparison.Ordinal) ||
                lesson.LessonCode.StartsWith(
                    "PED:UAE-MOE-MATH:L5:GENERAL:", StringComparison.Ordinal) ||
                lesson.LessonCode.StartsWith(
                    "PED:UAE-MOE-MATH:L6:GENERAL:", StringComparison.Ordinal) ||
                lesson.LessonCode.StartsWith(
                    "PED:UAE-MOE-MATH:L7:GENERAL:", StringComparison.Ordinal) ||
                lesson.LessonCode.StartsWith(
                    "PED:UAE-MOE-MATH:L8:GENERAL:", StringComparison.Ordinal) ||
                lesson.LessonCode.StartsWith(
                    "PED:UAE-MOE-MATH:L9:GENERAL:", StringComparison.Ordinal) ||
                lesson.LessonCode.StartsWith(
                    "PED:UAE-MOE-MATH:L10:GENERAL:", StringComparison.Ordinal) ||
                lesson.LessonCode.StartsWith(
                    "PED:UAE-MOE-MATH:L11:UNIFIED:", StringComparison.Ordinal))
                Assert.Equal("ar", NormalizeCulture(lesson.CultureCode));
            else
                Assert.Equal("en", NormalizeCulture(lesson.CultureCode));
        });

        Assert.Equal(curatedLessons.Length, readyCurated);
        // UAE Common G1/G2/G3 serve first-party canonical Arabic learning.
        // All 102 + 99 + 109 Arabic lessons are intentionally excluded from
        // the English/Polish-only Rich V2 compiler (310, not a generic fallback).
        Assert.Equal(102 + 99 + 109, blockedLocalized);
        Assert.Equal((5183 - 93 + 132 - 59 + 128 - 62 + 78 - 77 + 76 - 77 - 220 + 82 - 48 - 52 + 148 - 123 + 130) - readyCurated - blockedLocalized, readyRuntime);
        Assert.Equal(0, blockedContract);
        Assert.Equal(0, blockedGeneration);

        // Every lesson must be either Rich-ready under a deterministic,
        // verifiable route or explicitly identified as a concrete blocker.
        Assert.Equal(
            rows.Count,
            readyCurated +
            readyRuntime +
            blockedLocalized +
            blockedContract +
            blockedGeneration);

        var outputDirectory = Path.Combine(
            FindRoot(),
            "artifacts",
            "lesson-content-v2");
        Directory.CreateDirectory(outputDirectory);

        File.WriteAllText(
            Path.Combine(
                outputDirectory,
                "r8-rollout-status.json"),
            JsonSerializer.Serialize(
                new
                {
                    schemaVersion = 1,
                    generatedAtUtc = DateTimeOffset.UtcNow,
                    lessonCount = rows.Count,
                    statusCounts = new
                    {
                        richContentReadyCurated = readyCurated,
                        richContentReadyRuntimeVerified = readyRuntime,
                        blockedLocalizedAuthoring = blockedLocalized,
                        blockedPracticeContract = blockedContract,
                        blockedGeneration = blockedGeneration
                    },
                    lessons = rows
                },
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }));

        Console.WriteLine(
            $"R8 rollout: curated={readyCurated}; runtime={readyRuntime}; " +
            $"localized-block={blockedLocalized}; contract-block={blockedContract}; " +
            $"generation-block={blockedGeneration}.");
    }

    [Fact]
    public void RuntimeComposer_UsesVerifiedExamples_AndDoesNotOverrideCuratedPilot()
    {
        var documents = MathematicsCanonicalLessonContentSeeder
            .LoadEmbeddedDocuments();

        var candidate = documents
            .SelectMany(document =>
                document.Lessons.Select(lesson => new
                {
                    Document = document,
                    Lesson = lesson,
                    Translation = ChooseTranslation(document, lesson)
                }))
            .First(x =>
                string.Equals(
                    NormalizeCulture(x.Translation.CultureCode),
                    "en",
                    StringComparison.Ordinal) &&
                RichLessonContentV2Registry.Find(
                    x.Lesson.LessonCode,
                    x.Translation.CultureCode) is null &&
                LessonPracticeContractRegistry.TryResolve(
                    x.Lesson.LessonCode,
                    out var contract) &&
                contract is not null &&
                contract.Readiness == "READY_VERIFIED" &&
                contract.AllowedQuestionFamilies.Any(
                    ExactSkillContractQuestionEngine.SupportsFamily));

        var body = new CanonicalLessonTranslationRecord(
            candidate.Translation.CultureCode,
            candidate.Translation.Title,
            candidate.Translation.Explanation,
            candidate.Translation.KeyConceptsAndRules,
            candidate.Translation.WorkedExamples,
            candidate.Translation.StepByStepSolutions,
            candidate.Translation.CommonMistakes,
            candidate.Translation.QuickSummary);

        var rich = RichLessonContentV2RuntimeComposer.TryCompose(
            candidate.Lesson.LessonCode,
            body);

        Assert.NotNull(rich);
        Assert.True(rich!.ExplanationParagraphs.Count >= 4);
        Assert.True(rich.KeyConcepts.Count >= 3);
        Assert.True(rich.WorkedExamples.Count >= 4);
        Assert.True(rich.CommonMistakes.Count >= 3);
        Assert.True(rich.SummaryPoints.Count >= 4);
        Assert.NotEmpty(rich.Visuals);
        Assert.All(rich.WorkedExamples, example =>
        {
            Assert.True(example.Steps.Count >= 5);
            Assert.False(string.IsNullOrWhiteSpace(example.Question));
            Assert.False(string.IsNullOrWhiteSpace(example.Answer));
            Assert.Contains(
                "Verified by the exact Mathematics engine",
                example.Check,
                StringComparison.Ordinal);
        });

        var curated = RichLessonContentV2Registry.AllDocuments
            .SelectMany(x => x.Lessons)
            .First();

        // Find uses the intentionally isolated per-resource index so a broken
        // unrelated lesson cannot prevent a valid lesson from loading. It may
        // deserialize a different object instance; semantic parity is required.
        var found = RichLessonContentV2Registry.Find(
            curated.LessonCode,
            curated.CultureCode);
        Assert.NotNull(found);
        Assert.Equal(
            System.Text.Json.JsonSerializer.Serialize(curated),
            System.Text.Json.JsonSerializer.Serialize(found));
    }

    [Fact]
    public void RuntimeComposer_PreservesMathematicalConceptInFamilyLabels()
    {
        var ratioContract = LessonPracticeContractRegistry.All
            .First(x =>
                x.AllowedQuestionFamilies.Contains(
                    "ratio.unit_rate.direct",
                    StringComparer.Ordinal) &&
                x.Readiness == "READY_VERIFIED");

        var source = MathematicsCanonicalLessonContentSeeder
            .LoadEmbeddedDocuments()
            .SelectMany(document =>
                document.Lessons
                    .Where(lesson => lesson.LessonCode == ratioContract.LessonCode)
                    .Select(lesson => new
                    {
                        Document = document,
                        Lesson = lesson,
                        Translation = ChooseTranslation(document, lesson)
                    }))
            .Single();

        Assert.Equal(
            "en",
            NormalizeCulture(source.Translation.CultureCode));

        var body = new CanonicalLessonTranslationRecord(
            source.Translation.CultureCode,
            source.Translation.Title,
            source.Translation.Explanation,
            source.Translation.KeyConceptsAndRules,
            source.Translation.WorkedExamples,
            source.Translation.StepByStepSolutions,
            source.Translation.CommonMistakes,
            source.Translation.QuickSummary);

        var rich = RichLessonContentV2RuntimeComposer.TryCompose(
            source.Lesson.LessonCode,
            body);

        Assert.NotNull(rich);
        Assert.Contains(
            rich!.KeyConcepts,
            concept => concept.Title.Contains(
                "Ratio Unit Rate Direct",
                StringComparison.Ordinal));
        Assert.DoesNotContain(
            rich.KeyConcepts,
            concept => string.Equals(
                concept.Title,
                "Direct",
                StringComparison.Ordinal));
    }

    [Fact]
    public void RuntimeComposer_ComposesReviewedPolishLocalizedRichContent()
    {
        var document = MathematicsCanonicalLessonContentSeeder
            .LoadEmbeddedDocuments()
            .First(x => x.PackCode == "PL-NATIONAL-MATH");

        var lesson = document.Lessons.First();
        var translation = ChooseTranslation(document, lesson);

        Assert.Equal(
            "pl",
            NormalizeCulture(translation.CultureCode));

        var body = new CanonicalLessonTranslationRecord(
            translation.CultureCode,
            translation.Title,
            translation.Explanation,
            translation.KeyConceptsAndRules,
            translation.WorkedExamples,
            translation.StepByStepSolutions,
            translation.CommonMistakes,
            translation.QuickSummary);

        var rich = RichLessonContentV2RuntimeComposer.TryCompose(
            lesson.LessonCode,
            body);

        Assert.NotNull(rich);
        Assert.Equal("pl", NormalizeCulture(rich!.CultureCode));
        Assert.True(rich.ExplanationParagraphs.Count >= 4);
        Assert.True(rich.KeyConcepts.Count >= 3);
        Assert.True(rich.WorkedExamples.Count >= 4);
        Assert.True(rich.CommonMistakes.Count >= 3);
        Assert.NotEmpty(rich.Visuals);

        var learnerText = string.Join(
            " ",
            rich.ExplanationParagraphs
                .Concat(rich.KeyConcepts.SelectMany(x => new[]
                {
                    x.Title,
                    x.Definition,
                    x.Rule,
                    x.Example
                }))
                .Concat(rich.WorkedExamples.SelectMany(x =>
                    new[]
                    {
                        x.Title,
                        x.Question,
                        x.Method,
                        x.Answer,
                        x.Check
                    }.Concat(x.Steps)))
                .Concat(rich.CommonMistakes.SelectMany(x => new[]
                {
                    x.Mistake,
                    x.WhyWrong,
                    x.Correction
                }))
                .Concat(rich.SummaryPoints));

        Assert.DoesNotContain("Find the ", learnerText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Calculate ", learnerText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Evaluate ", learnerText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Solve ", learnerText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("The answer is", learnerText, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void LessonContentService_UsesCuratedThenRuntimeRichContentForStudentAndTeacher()
    {
        var root = FindRoot();
        var service = File.ReadAllText(Path.Combine(
            root,
            "src/Edulytics.Services/LessonContent/LessonContentService.cs"));

        Assert.Contains(
            "RichLessonContentV2Registry.Find",
            service,
            StringComparison.Ordinal);
        Assert.Contains(
            "RichLessonContentV2RuntimeComposer.TryCompose",
            service,
            StringComparison.Ordinal);

        var registryIndex = service.IndexOf(
            "RichLessonContentV2Registry.Find",
            StringComparison.Ordinal);
        var runtimeIndex = service.IndexOf(
            "RichLessonContentV2RuntimeComposer.TryCompose",
            registryIndex,
            StringComparison.Ordinal);

        Assert.True(registryIndex >= 0);
        Assert.True(runtimeIndex > registryIndex);
    }

    private static CanonicalLessonContentPackTranslation ChooseTranslation(
        CanonicalLessonContentPackDocument document,
        CanonicalLessonContentPackLesson lesson) =>
        lesson.Translations.FirstOrDefault(x =>
            string.Equals(
                x.CultureCode,
                document.AcademicLanguage,
                StringComparison.OrdinalIgnoreCase))
        ?? lesson.Translations.FirstOrDefault(x =>
            x.CultureCode.StartsWith(
                "en",
                StringComparison.OrdinalIgnoreCase))
        ?? lesson.Translations.First();

    private static string NormalizeCulture(string cultureCode)
    {
        var value = cultureCode.Trim();
        var separator = value.IndexOf('-');
        return (separator > 0 ? value[..separator] : value)
            .ToLowerInvariant();
    }

    private static string FindRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(
                    Path.Combine(
                        directory.FullName,
                        "Edulytics.sln")))
                return directory.FullName;

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "Edulytics solution root not found.");
    }
}
