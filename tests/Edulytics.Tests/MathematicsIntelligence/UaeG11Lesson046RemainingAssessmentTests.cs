using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11Lesson046RemainingAssessmentTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:07:05";
    private const string Prefix="uae.g11.unified.u07.l05.";
    [Theory]
    [InlineData("uae.g11.unified.u07.l05.log_sign_and_base")]
    [InlineData("uae.g11.unified.u07.l05.conditional_after_removal")]
    [InlineData("uae.g11.unified.u07.l05.proportional_cylinder_height")]
    [InlineData("uae.g11.unified.u07.l05.continuous_decay_infer")]
    [InlineData("uae.g11.unified.u07.l05.mixed_exponential_crossing")]
    [InlineData("uae.g11.unified.u07.l05.log_scale_model")]
    [InlineData("uae.g11.unified.u07.l05.ph_ratio_amount")]
    [InlineData("uae.g11.unified.u07.l05.half_life_delay_fraction")]
    [InlineData("uae.g11.unified.u07.l05.cooling_ambient")]
    [InlineData("uae.g11.unified.u07.l05.signed_logistic_inversion")]
    [InlineData("uae.g11.unified.u07.l05.factored_polynomial_value")]
    [InlineData("uae.g11.unified.u07.l05.rational_absolute_end")]
    [InlineData("uae.g11.unified.u07.l05.adjacency_probability")]
    [InlineData("uae.g11.unified.u07.l05.quadratic_log_interval")]
    public void CandidateFamiliesGenerateAndRejectMalformedAnswers(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out _),family);
        var engine=new ExactSkillContractQuestionEngine();
        var questions=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,8,46049,[]);
        Assert.NotEmpty(questions);
        foreach(var q in questions)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer),family);
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"),family);
        }
    }

    [Fact]
    public void IndependentlyComputedBoundaryCases()
    {
        var p=new Dictionary<string,int>{{"b",2},{"n",2},{"a",3},{"h",4},{"m",3},{"k",3},{"r",3},{"s",0}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"conditional_after_removal",p,"1/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"conditional_after_removal",p,"3/5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"proportional_cylinder_height",p,"9"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"half_life_delay_fraction",p,"1/4"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"ph_ratio_amount",p,"1/10"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"adjacency_probability",p,"2/5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"quadratic_log_interval",p,"2.56155,1,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"quadratic_log_interval",p,"2.56155,1,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"quadratic_log_interval",p,"2.56155,-1,1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"factored_polynomial_value",p,"-192"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"rational_absolute_end",p,"-3/2"));
        p["s"]=1;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"rational_absolute_end",p,"1,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"rational_absolute_end",p,"-1,1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"ph_ratio_amount",p,"3/100"));
    }
}
