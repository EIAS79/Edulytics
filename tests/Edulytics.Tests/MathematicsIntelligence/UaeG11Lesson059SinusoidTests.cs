using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson059SinusoidTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:09:04";
    private const string Prefix="uae.g11.unified.u09.l04.";
    [Theory]
    [InlineData("uae.g11.unified.u09.l04.sinusoid_profile")]
    [InlineData("uae.g11.unified.u09.l04.sinusoid_from_extrema")]
    [InlineData("uae.g11.unified.u09.l04.sinusoid_frequency_model")]
    [InlineData("uae.g11.unified.u09.l04.sinusoid_common_period")]
    [InlineData("uae.g11.unified.u09.l04.sinusoid_zero_count")]
    [InlineData("uae.g11.unified.u09.l04.review_ellipse_equation")]

    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,59001,[]))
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
    public void SinusoidGoldenCases()
    {
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"sinusoid_profile",p,"3,1/2,1/8,-1,-4,2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"sinusoid_profile",p,"3,1/2,-1/8,-1,-4,2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"sinusoid_from_extrema",p,"3,30,1/3,4,6"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"sinusoid_common_period",p,"2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"sinusoid_zero_count",p,"6"));
    }
}
