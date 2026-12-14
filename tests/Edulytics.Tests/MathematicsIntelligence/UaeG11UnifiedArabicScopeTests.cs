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
        Assert.False(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
    }
}
