using Edulytics.Core.Curriculum;
using Edulytics.Services.LessonContent;
using Edulytics.Data.Seeding;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedArabicScopeTests
{
    private const string Framework = "UAE-MOE-MATH";
    private const string Lesson = "PED:UAE-MOE-MATH:L11:UNIFIED:01:01";

    [Fact]
    public void NewUnifiedGrade11HasOneScopeAndExactArabicCatalogue()
    {
        MathematicsCurriculumPackRegistry.Validate();
        var uae = Assert.Single(MathematicsCurriculumPackRegistry.All, x => x.Code == Framework);
        var level = Assert.Single(uae.Levels, x => x.LogicalLevel == 11);
        Assert.Equal("Unified", level.Pathway);
        var doc = Assert.Single(PedagogicalLessonBlueprintRegistry.LoadEmbeddedDocuments(),
            x => x.PackCode == Framework && x.LogicalLevel == 11);
        Assert.Equal(19, doc.Units.Count);
        Assert.Equal(130, doc.Lessons.Count);
        Assert.Equal(Enumerable.Range(1,130), doc.Lessons.Select(x => x.SortOrder));
        Assert.All(doc.Lessons, x =>
        {
            Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson(Framework,x.LessonCode));
            Assert.Empty(x.OutcomeCodes);
            Assert.Null(x.OfficialReferenceCode);
            Assert.Contains(x.Title, ch => ch is >= '\u0600' and <= '\u06ff');
        });
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson(Framework,
            "PED:UAE-MOE-MATH:L11:UNIFIED:99:99"));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson(Framework,
            "PED:UAE-MOE-MATH:L11:ADVANCED:01:01"));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("US-CCSS-MATH",Lesson));
    }

    [Fact]
    public void CylinderActivityVisualMatchesItsOwnUnequalVolumeTask()
    {
        var rich = RichLessonContentV2Registry.Find(Lesson, "ar");
        Assert.NotNull(rich);
        var diagram = Assert.Single(rich!.Visuals, v =>
            v.Kind == RichLessonVisualKind.DimensionedGeometry && v.PrimaryLabel == "cylinders");
        Assert.Equal(new[] { "r=2", "h=5", "r=3", "h=4" }, diagram.Items);
        Assert.Contains("20π", diagram.Description);
        Assert.Contains("36π", diagram.Description);
        Assert.Contains("16π", diagram.Description);
        var activity = Assert.Single(rich.WorkedExamples, x => x.Title == "نشاط تطبيقي: رسم الأسطوانتين");
        Assert.Contains("20π", activity.Answer);
        Assert.Contains("36π", activity.Answer);
        Assert.Contains("16π", activity.Answer);
    }

    [Fact]
    public void FirstLessonRetainsMeasuredActivityThresholdApproximationAndErrorReasoning()
    {
        var rich = RichLessonContentV2Registry.Find(Lesson, "ar");
        Assert.NotNull(rich);
        var pack = Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),
            x => x.Lessons.Any(y => y.LessonCode == Lesson));
        var canonical = Assert.Single(Assert.Single(pack.Lessons, x => x.LessonCode == Lesson).Translations);
        var cone = Assert.Single(rich!.WorkedExamples, x => x.Title.Contains("E05", StringComparison.Ordinal));
        var threshold = Assert.Single(rich.WorkedExamples, x => x.Title.Contains("E27", StringComparison.Ordinal));
        var error = Assert.Single(rich.WorkedExamples, x => x.Title.Contains("E43", StringComparison.Ordinal));
        var activity = Assert.Single(rich.WorkedExamples, x => x.Title == "\u0646\u0634\u0627\u0637 \u062a\u0637\u0628\u064a\u0642\u064a: \u0631\u0633\u0645 \u0627\u0644\u0623\u0633\u0637\u0648\u0627\u0646\u062a\u064a\u0646");
        Assert.Contains("24\u03c0", cone.Answer);
        Assert.Contains("75.4", cone.Answer);
        Assert.Contains("390", threshold.Question);
        Assert.Contains("400", threshold.Question);
        Assert.Contains("435", threshold.Check);
        Assert.Contains("\u22126\u221212 \u062e\u0637\u0623\u064b \u0625\u0644\u0649 \u22126+12", string.Join(" ", error.Steps));
        Assert.Contains("\u0642\u0650\u0633 \u0646\u0635\u0641 \u0627\u0644\u0642\u0637\u0631 \u0648\u0627\u0644\u0627\u0631\u062a\u0641\u0627\u0639 \u0628\u0627\u0644\u0645\u0633\u0637\u0631\u0629", activity.Question);
        Assert.Contains("20\u03c0", activity.Answer);
        Assert.Contains("36\u03c0", activity.Answer);
        Assert.Contains("16\u03c0", activity.Answer);
        Assert.Contains("\u0645\u0631\u0628\u0639 x", canonical.KeyConceptsAndRules);
        Assert.Contains("\u0645\u0643\u0639\u0628 x", canonical.KeyConceptsAndRules);
        foreach (var example in new[] { cone, threshold, error, activity })
        {
            Assert.Contains(example.Question, canonical.WorkedExamples);
            Assert.Contains(example.Answer, canonical.WorkedExamples);
            foreach (var step in example.Steps)
                Assert.Contains(step, canonical.StepByStepSolutions);
        }
    }

    [Fact]
    public void FirstLessonHasExactArabicRichAndCanonicalBody()
    {
        var pack = Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),
            x => x.Lessons.Any(y => y.LessonCode == Lesson));
        Assert.Equal("ar", pack.AcademicLanguage);
        var body = Assert.Single(pack.Lessons, x => x.LessonCode == Lesson);
        Assert.Equal("ar", Assert.Single(body.Translations).CultureCode);
        var rich = RichLessonContentV2Registry.Find(Lesson, "ar");
        Assert.NotNull(rich);
        Assert.Equal("ar", rich!.CultureCode);
        Assert.Equal(Lesson, rich.LessonCode);
        Assert.Null(RichLessonContentV2Registry.Find(Lesson, "en"));
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:UNIFIED:99:99", "ar"));
        Assert.Contains(rich.Visuals, x => x.Kind == RichLessonVisualKind.DimensionedGeometry && x.PrimaryLabel == "cone");
        Assert.Equal(Edulytics.Core.Enums.CanonicalLessonContentStatus.Published, pack.Status);
        Assert.True(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
    }
}
