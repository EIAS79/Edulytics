using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11Lesson046ExtendedLogTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:07:05";
    private const string Prefix="uae.g11.unified.u07.l05.";
    [Theory]
    [InlineData("uae.g11.unified.u07.l05.affine_log_equation")]
    [InlineData("uae.g11.unified.u07.l05.log_power_root_set")]
    [InlineData("uae.g11.unified.u07.l05.log_rational_square_root_set")]
    [InlineData("uae.g11.unified.u07.l05.reciprocal_exponential_ratio")]
    [InlineData("uae.g11.unified.u07.l05.log_quotient_equation")]
    [InlineData("uae.g11.unified.u07.l05.log_variable_base_reciprocity")]
    [InlineData("uae.g11.unified.u07.l05.logistic_capacity")]
    [InlineData("uae.g11.unified.u07.l05.discrete_growth_threshold")]
    [InlineData("uae.g11.unified.u07.l05.sound_multiplier_change")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family), family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family, out _), family);
        var engine=new ExactSkillContractQuestionEngine();
        var questions=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,8,46048,[]);
        Assert.NotEmpty(questions);
        foreach(var q in questions)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer),family);
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"),family);
        }
    }
    [Fact]
    public void IndependentRootAndThresholdOracles()
    {
        var p=new Dictionary<string,int>{{"b",2},{"n",3},{"a",2},{"h",2},{"m",2},{"k",3},{"r",3},{"s",0}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"affine_log_equation",p,"3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"affine_log_equation",p,"-1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"log_power_root_set",p,"-3.31662,3.31662"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"log_power_root_set",p,"3.31662"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"log_power_root_set",p,"3.31662,3.31662"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"log_rational_square_root_set",p,"-8,-4/3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"log_rational_square_root_set",p,"-3,-4/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"log_quotient_equation",p,"9"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"log_quotient_equation",p,"7"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"log_variable_base_reciprocity",p,"2,1/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"log_variable_base_reciprocity",p,"2,2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"logistic_capacity",p,"900"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"discrete_growth_threshold",p,"24"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"discrete_growth_threshold",p,"23"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"sound_multiplier_change",p,"4.77121"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"sound_multiplier_change",p,"30"));
    }
}
