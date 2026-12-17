using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson067TrigEquationTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:10:05";
    private const string Prefix="uae.g11.unified.u10.l05.";
    [Theory]
    [InlineData("uae.g11.unified.u10.l05.proof_step_choice")]
    [InlineData("uae.g11.unified.u10.l05.bounded_root_set_degrees")]

    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,67001,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
        }
    }
    [Fact]
    public void ArabicIdentityAndOriginalCooldown()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Lesson));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Lesson.Replace("UNIFIED","ADVANCED")));
        var rich=RichLessonContentV2Registry.Find(Lesson,"ar");
        Assert.NotNull(rich);Assert.Null(RichLessonContentV2Registry.Find(Lesson,"en"));
        Assert.Contains(rich!.WorkedExamples,v=>v.Title.StartsWith("COOLDOWN-3",StringComparison.Ordinal));
    }

    [Fact]
    public void CompleteRootSetIndependentGolden()
    {
        var p=new Dictionary<string,int>{{"a",3},{"b",3},{"m",0},{"t",18}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_root_set_degrees",p,"30,150"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_root_set_degrees",p,"150,30"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_root_set_degrees",p,"30"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_root_set_degrees",p,"30,30"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_root_set_degrees",p,"30,210"));
    }
    [Theory]
    [InlineData("GEN-G6-Q5-REPEAT", "120\u00b0\u060c 240\u00b0", 1, false)]
    [InlineData("GEN-G6-Q6-REPEAT", "105\u00b0\u060c 165\u00b0\u060c 285\u00b0\u060c 345\u00b0", 2, true)]
    public void RepeatedPrintedLabelsHaveDistinctOriginalRootSets(string id, string answer, int multiplier, bool sine)
    {
        var rich = RichLessonContentV2Registry.Find(Lesson, "ar");
        Assert.NotNull(rich);
        var item = Assert.Single(rich!.WorkedExamples, x => x.Title.StartsWith(id + " ", StringComparison.Ordinal));
        Assert.Contains(sine ? "sin 2x=\u22121/2" : "cos x=\u22121/2", item.Question);
        var independentlySolved = Enumerable.Range(0, 361)
            .Where(x => Math.Abs((sine ? Math.Sin(multiplier*x*Math.PI/180) : Math.Cos(multiplier*x*Math.PI/180)) + 0.5) < 1e-10)
            .Select(x => x.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\u00b0");
        Assert.Equal(answer, string.Join("\u060c ", independentlySolved));
        Assert.Equal(answer, item.Answer);
        Assert.Equal(4, item.Steps.Count);
    }

    [Theory]
    [InlineData("ACT1")]
    [InlineData("ACT2")]
    [InlineData("Q1")]
    [InlineData("Q2")]
    [InlineData("Q3")]
    [InlineData("Q4")]
    [InlineData("Q5")]
    [InlineData("Q6")]
    public void OriginalGraphLabHasWorkedSolutionAndGraph(string id)
    {
        var rich = RichLessonContentV2Registry.Find(Lesson, "ar");
        Assert.NotNull(rich);
        var prefix = "GEN-GRAPH-LAB-" + id + " ";
        var item = Assert.Single(rich!.WorkedExamples, x => x.Title.StartsWith(prefix, StringComparison.Ordinal));
        Assert.False(string.IsNullOrWhiteSpace(item.Answer));
        Assert.True(item.Steps.Count >= 3);
        Assert.Single(rich.Visuals, x => x.Title.StartsWith(prefix, StringComparison.Ordinal));
    }
}
