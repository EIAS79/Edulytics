using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson052RightTriangleTrigTests
{
    [Theory]
    [InlineData("uae.g11.unified.u08.l04.six_ratios_exact")]
    [InlineData("uae.g11.unified.u08.l04.arbitrary_angle_side_rounded")]
    [InlineData("uae.g11.unified.u08.l04.solve_right_triangle_rounded")]
    [InlineData("uae.g11.unified.u08.l04.special_angle_six_exact")]
    [InlineData("uae.g11.unified.u08.l04.inverse_angle_rounded")]
    [InlineData("uae.g11.unified.u08.l04.right_triangle_area_perimeter_rounded")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        const string lesson="PED:UAE-MOE-MATH:L11:UNIFIED:08:04";
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out _),family);
        var engine=new ExactSkillContractQuestionEngine();
        var questions=engine.Generate(lesson,lesson,[family],ExactSkillQuestionDifficulty.Standard,8,52001,[]);
        Assert.NotEmpty(questions);
        foreach(var q in questions)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"-1"));
        }
    }
}
