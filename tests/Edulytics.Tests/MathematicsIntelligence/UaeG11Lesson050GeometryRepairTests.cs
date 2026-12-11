using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson050GeometryRepairTests
{
    [Theory]
    [InlineData("uae.g11.unified.u08.l02.exact_fractional_length")]
    [InlineData("uae.g11.unified.u08.l02.coordinate_triangle_classification")]
    [InlineData("uae.g11.unified.u08.l02.shifted_leg_equation")]
    [InlineData("uae.g11.unified.u08.l02.parallel_line_distance")]
    [InlineData("uae.g11.unified.u08.l02.perimeter_and_area")]
    [InlineData("uae.g11.unified.u08.l02.acute_triangle_interval")]
    [InlineData("uae.g11.unified.u08.l02.radical_linear_equation")]
    [InlineData("uae.g11.unified.u08.l02.scaled_distance_3d")]
    [InlineData("uae.g11.unified.u08.l02.scaled_midpoint_3d")]
    [InlineData("uae.g11.unified.u08.l02.fraction_radical_triangle_classification")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        const string lesson="PED:UAE-MOE-MATH:L11:UNIFIED:08:02";
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out _),family);
        var engine=new ExactSkillContractQuestionEngine();
        var questions=engine.Generate(lesson,lesson,[family],ExactSkillQuestionDifficulty.Standard,8,50001,[]);
        Assert.NotEmpty(questions);
        foreach(var q in questions)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"-1"));
        }
    }
}
