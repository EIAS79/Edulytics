using Edulytics.Core.Curriculum;
using Edulytics.Services.LessonContent;
using Edulytics.Data.Seeding;
using Edulytics.Core.Mathematics.Practice;

namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedRealNumberScopeTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:01:02";
    const string Framework="UAE-MOE-MATH";
    [Fact]
    public void ExactSourceLessonIdentityAndArabicOnly()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson(Framework,Code));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson(Framework,"PED:UAE-MOE-MATH:L11:ADVANCED:01:02"));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("US-CCSS-MATH",Code));
        var pack=Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),x=>x.Lessons.Any(y=>y.LessonCode==Code));
        var body=Assert.Single(pack.Lessons,x=>x.LessonCode==Code);
        Assert.Equal("ar",Assert.Single(body.Translations).CultureCode);
        Assert.Equal(Edulytics.Core.Enums.CanonicalLessonContentStatus.Published, pack.Status);
        Assert.True(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
        var rich=RichLessonContentV2Registry.Find(Code,"ar");
        Assert.NotNull(rich);
        Assert.Equal("خواص الأعداد الحقيقية",rich!.Title);
        Assert.Null(RichLessonContentV2Registry.Find(Code,"en"));
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:01:02","ar"));
        Assert.Equal(114,rich.WorkedExamples.Count);
        Assert.Equal(28,rich.WorkedExamples.Count(x=>x.Title.StartsWith("مراجعة تراكمية ",StringComparison.Ordinal)));
        Assert.All(rich.WorkedExamples,x=>Assert.True(x.Steps.Count>=3));
        Assert.Equal(13,rich.Visuals.Count);
    }
    [Fact]
    public void SourceVisualGeometryAndDataAlignment()
    {
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        var sets=Assert.Single(rich.Visuals,x=>x.PrimaryLabel=="real-number-sets");
        Assert.Equal(new[]{"R","Q","I","Z","W","N"},sets.Items);
        var rect=Assert.Single(rich.Visuals,x=>x.PrimaryLabel=="partitioned-rectangle");
        Assert.Equal(new[]{"18 m","7 m","12 m","216 m²","84 m²"},rect.Items);
        var line=Assert.Single(rich.Visuals,x=>x.PrimaryLabel=="scaled-number-line");
        Assert.Equal(8,line.Rows.Count);
        Assert.Equal("-4",line.Rows[0].Cells[0]);
        Assert.Equal("0.625",line.Rows[3].Cells[0]);
        var circle=Assert.Single(rich.Visuals,x=>x.PrimaryLabel=="circle-diameter");
        Assert.Equal(new[]{"d = t + 5","r = (t + 5)/2"},circle.Items);
        Assert.Contains(rich.Visuals,x=>x.Title=="جدول انتماء الأعداد إلى المجموعات"&&x.Rows.Count==9);
    }
    [Fact]
    public void CorrectInteractionContracts()
    {
        foreach(string name in new[]{"number_sets","rational_inverses","radical_inverses","property_identification","signed_fractional_distribution","defined_expression_multiple","order_real_numbers","interval_witness","distributive_expression_forms","classify_real_number_table","odd_root_classification"})
        {
            Assert.True(LessonPracticeInteractionRegistry.TryResolve("uae.g11.unified.u01.l02."+name,out var c));
            Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,c!.InteractionKind);
        }
        Assert.True(LessonPracticeInteractionRegistry.TryResolve("uae.g11.unified.u01.l02.distributive_context_value",out var numeric));
        Assert.Equal(LessonPracticeInteractionKind.FractionEntry,numeric!.InteractionKind);
    }
}
