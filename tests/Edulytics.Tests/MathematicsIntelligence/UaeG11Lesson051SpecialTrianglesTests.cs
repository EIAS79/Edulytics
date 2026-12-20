using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson051SpecialTrianglesTests
{
    [Theory]
    [InlineData("uae.g11.unified.u08.l03.special_triangle_exact_lengths")]
    [InlineData("uae.g11.unified.u08.l03.equilateral_square_exact")]
    [InlineData("uae.g11.unified.u08.l03.special_triangle_coordinate")]
    [InlineData("uae.g11.unified.u08.l03.regular_hexagon_exact_area")]
    [InlineData("uae.g11.unified.u08.l03.triangle_angle_ratio")]
    [InlineData("uae.g11.unified.u08.l03.successive_isosceles_hypotenuse")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        const string lesson="PED:UAE-MOE-MATH:L11:UNIFIED:08:03";
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out _),family);
        var engine=new ExactSkillContractQuestionEngine();
        var questions=engine.Generate(lesson,lesson,[family],ExactSkillQuestionDifficulty.Standard,8,51001,[]);
        Assert.NotEmpty(questions);
        foreach(var q in questions)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"-1"));
        }
    }
}
