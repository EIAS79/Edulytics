using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson060OtherTrigGraphTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:09:05";
    private const string Prefix="uae.g11.unified.u09.l05.";
    [Theory]
    [InlineData("uae.g11.unified.u09.l05.reciprocal_graph_profile")]
    [InlineData("uae.g11.unified.u09.l05.variable_envelope")]
    [InlineData("uae.g11.unified.u09.l05.damped_motion_model")]
    [InlineData("uae.g11.unified.u09.l05.reciprocal_distance_tension")]
    [InlineData("uae.g11.unified.u09.l05.reciprocal_trig_equation")]

    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,60001,[]))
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
    public void OtherTrigGoldenCases()
    {
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"reciprocal_graph_profile",p,"1/4,-5/8,-3/8,-1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"reciprocal_graph_profile",p,"1/2,-5/8,-3/8,-1"));
        p["m"]=2;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"reciprocal_graph_profile",p,"1/2,-5/8,-3/8,2,-4,2"));
        p["m"]=0;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"reciprocal_distance_tension",p,"60"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"damped_motion_model",p,"3/2,2/5,60,1.73"));
        p["m"]=4;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"reciprocal_trig_equation",p,"78.69"));
    }

}
