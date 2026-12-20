using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson054SineRuleTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:08:06";
    private const string Prefix="uae.g11.unified.u08.l06.";
    [Theory]
    [InlineData(Prefix+"aas_complete")]
    [InlineData(Prefix+"ssa_complete")]
    [InlineData(Prefix+"regular_polygon_apothem")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,54001,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
        }
    }
    [Fact]
    public void SsaBoundaryAndIdentity()
    {
        var p=new Dictionary<string,int>{{"a",5},{"b",10},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"ssa_complete",p,"1,90,60,8.66"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"ssa_complete",p,"١,٩٠,٦٠,٨.٦٦"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"ssa_complete",p,"2,90,60,8.66"));
        p["a"]=4;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"ssa_complete",p,"0"));
        p["a"]=5;p["m"]=2;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"ssa_complete",p,"0"));
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Lesson));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:08:06"));
        var rich=RichLessonContentV2Registry.Find(Lesson,"ar");
        Assert.NotNull(rich);Assert.Null(RichLessonContentV2Registry.Find(Lesson,"en"));
        Assert.Contains(rich!.Visuals,v=>v.Title.StartsWith("LAB1",StringComparison.Ordinal));
        Assert.Contains(rich.WorkedExamples,v=>v.Title.StartsWith("COOLDOWN-3",StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("Q50", "m")]
    [InlineData("Q52", "21000 \u062f\u0631\u0647\u0645")]
    [InlineData("G3-Q59", "I(x)=480+0.08x\u061b x=9000 \u062f\u0631\u0647\u0645")]
    [InlineData("G3-Q62", "t=\u2212121/5")]
    [InlineData("Q64", "|x+7|")]
    [InlineData("Q67", "1")]
    [InlineData("Q68", "97/4")]
    [InlineData("Q69", "\u221217")]
    public void SourceAlignedCumulativeReviewHasOriginalWorkedSolution(string id, string answer)
    {
        var rich = RichLessonContentV2Registry.Find(Lesson, "ar");
        Assert.NotNull(rich);
        var item = Assert.Single(rich!.WorkedExamples,
            x => x.Title.StartsWith("CUM-054-" + id + " ", StringComparison.Ordinal));
        Assert.Equal(answer, item.Answer);
        Assert.Equal(4, item.Steps.Count);
        Assert.False(string.IsNullOrWhiteSpace(item.Question));
    }
}
