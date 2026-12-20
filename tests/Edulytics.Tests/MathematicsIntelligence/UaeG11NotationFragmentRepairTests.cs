using Edulytics.Core.Curriculum;
using Edulytics.Data.Seeding;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11NotationFragmentRepairTests
{
    [Theory]
    [InlineData("08:02", 113, "|\u0394z|")]
    [InlineData("13:01", 75, "\u2212|x|")]
    [InlineData("16:03", 118, "|x|\u2265\u221a(1+y\u00b2)")]
    [InlineData("16:05", 39, "|r|=0.8<1")]
    [InlineData("16:05", 55, "|r|=0.99<1")]
    [InlineData("16:05", 63, "|r|=1/2<1")]
    [InlineData("16:05", 65, "|r|=2/5<1")]
    [InlineData("16:05", 67, "|r|=49/50<1")]
    [InlineData("16:05", 70, "|r|=0.7<1")]
    [InlineData("16:05", 71, "|r|=2>1")]
    [InlineData("16:05", 73, "|r|=1/3<1")]
    [InlineData("16:05", 75, "|r|<1")]
    [InlineData("16:05", 76, "|2b|<1")]
    [InlineData("16:05", 77, "|r|\u22651")]
    [InlineData("16:05", 78, "|a\u2099\u208a\u2081|/|a\u2099|=|r|")]
    [InlineData("16:05", 109, "|r|=1/2<1")]
    [InlineData("16:05", 110, "|r|=1/3<1")]
    [InlineData("16:06", 85, "P(B|A)=P(B)=1/6")]
    public void MathematicalNotationIsIntactInBothLearnerRepresentations(string suffix, int index, string expected)
    {
        var code = "PED:UAE-MOE-MATH:L11:UNIFIED:" + suffix;
        var rich = RichLessonContentV2Registry.Find(code, "ar");
        Assert.NotNull(rich);
        var example = rich!.WorkedExamples[index];
        Assert.Equal(3, example.Steps.Count());
        Assert.All(example.Steps, step => Assert.True(step.Trim().Length > 3));
        Assert.Contains(expected, string.Join("\n", example.Steps));
        var pack = Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),
            x => x.Lessons.Any(y => y.LessonCode == code));
        var canonical = Assert.Single(Assert.Single(pack.Lessons, x => x.LessonCode == code).Translations);
        Assert.Contains(string.Join("\n", new[] { example.Title }.Concat(example.Steps)),
            canonical.StepByStepSolutions);
        Assert.Contains(example.Question, canonical.WorkedExamples);
        Assert.Contains(example.Answer, canonical.WorkedExamples);
    }
}
