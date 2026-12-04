using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson058PeriodicTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:09:03";
    private const string Prefix="uae.g11.unified.u09.l03.";
    [Theory]
    [InlineData("uae.g11.unified.u09.l03.unit_circle_pair")]
    [InlineData("uae.g11.unified.u09.l03.period_from_rate")]
    [InlineData("uae.g11.unified.u09.l03.exact_sin_cos_combination")]
    [InlineData("uae.g11.unified.u09.l03.unit_circle_inverse_angle")]
    [InlineData("uae.g11.unified.u09.l03.review_binomial_probability")]
    [InlineData("uae.g11.unified.u09.l03.review_distinct_mean_max")]
    [InlineData("uae.g11.unified.u09.l03.review_nonlinear_system")]
    [InlineData("uae.g11.unified.u09.l03.review_absolute_complex_fraction")]

    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,58001,[]))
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
    public void PeriodicAndReviewGoldens()
    {
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"period_from_rate",p,"1/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"period_from_rate",p,"١/٣"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"period_from_rate",p,"3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"exact_sin_cos_combination",p,"0,3/2,-2,0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"review_nonlinear_system",p,"-3,27,4,34"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"review_nonlinear_system",p,"-3,27,-3,27"));
        p["m"]=1;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"review_nonlinear_system",p,"-3,-7,-3,7,4,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"review_nonlinear_system",p,"-3,7,-3,7,4,0"));
    }
}
