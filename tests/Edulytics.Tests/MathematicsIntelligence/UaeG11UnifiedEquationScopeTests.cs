using Edulytics.Core.Curriculum;
using Edulytics.Services.LessonContent;
using Edulytics.Data.Seeding;
using Edulytics.Core.Mathematics.Practice;

namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedEquationScopeTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:01:03";
    const string Framework="UAE-MOE-MATH";
    const string Prefix="uae.g11.unified.u01.l03.";
    [Fact]
    public void ExactSourceIdentityAndArabicOnly()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson(Framework,Code));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson(Framework,"PED:UAE-MOE-MATH:L11:ADVANCED:01:03"));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("US-CCSS-MATH",Code));
        var pack=Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),x=>x.Lessons.Any(y=>y.LessonCode==Code));
        var body=Assert.Single(pack.Lessons,x=>x.LessonCode==Code);
        Assert.Equal("ar",Assert.Single(body.Translations).CultureCode);
        Assert.Equal(Edulytics.Core.Enums.CanonicalLessonContentStatus.Published, pack.Status);
        Assert.True(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
        var rich=RichLessonContentV2Registry.Find(Code,"ar");
        Assert.NotNull(rich);
        Assert.Equal("حل المعادلات",rich!.Title);
        Assert.Null(RichLessonContentV2Registry.Find(Code,"en"));
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:01:03","ar"));
        Assert.Equal(108,rich.WorkedExamples.Count);
        Assert.Equal(16,rich.WorkedExamples.Count(x=>x.Title.StartsWith("نقل ومراجعة ",StringComparison.Ordinal)));
        Assert.Equal(10,rich.WorkedExamples.Count(x=>x.Title.StartsWith("تحقق موجه ",StringComparison.Ordinal)));
        Assert.All(rich.WorkedExamples,x=>Assert.True(x.Steps.Count>=3));
        Assert.Equal(13,rich.Visuals.Count);
    }
    [Fact]
    public void GeometryAndTableDataAlignment()
    {
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        var trapezoid=Assert.Single(rich.Visuals,x=>x.PrimaryLabel=="equation-trapezoid");
        Assert.Equal(new[]{"b₁","b₂","h"},trapezoid.Items);
        var cylinder=Assert.Single(rich.Visuals,x=>x.PrimaryLabel=="equation-cylinder");
        Assert.Equal(new[]{"r","h"},cylinder.Items);
        var graph=Assert.Single(rich.Visuals,x=>x.PrimaryLabel=="equation-abs-graph");
        Assert.Equal(9,graph.Rows.Count);
        Assert.Equal("4",graph.Rows[0].Cells[0]);
        Assert.Equal("0",graph.Rows[4].Cells[0]);
        Assert.Equal("4",graph.Rows[8].Cells[0]);
        var inequality=Assert.Single(rich.Visuals,x=>x.PrimaryLabel=="equation-inequality");
        Assert.Equal("y > (5/3)x + 2",Assert.Single(inequality.Items));
        var transform=Assert.Single(rich.Visuals,x=>x.PrimaryLabel=="equation-transform");
        Assert.Equal(new[]{"A","B","C","A′","B′","C′"},transform.Items);
        var shadows=Assert.Single(rich.Visuals,x=>x.PrimaryLabel=="equation-shadows");
        Assert.Equal(new[]{"1.8 m","1.2 m","h","48 m"},shadows.Items);
    }
    [Fact]
    public void CorrectInteractionContracts()
    {
        foreach(string name in new[]{"equality_property","equation_context_pair","equation_solution_kind","word_to_symbolic_expression","literal_formula_isolation","distance_formula_branches","absolute_distance_table"})
        {
            Assert.True(LessonPracticeInteractionRegistry.TryResolve(Prefix+name,out var c));
            Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,c!.InteractionKind);
        }
        foreach(string name in new[]{"solve_exact_equation","equation_context_value","related_expression_value"})
        {
            Assert.True(LessonPracticeInteractionRegistry.TryResolve(Prefix+name,out var c));
            Assert.Equal(LessonPracticeInteractionKind.FractionEntry,c!.InteractionKind);
        }
    }
}
