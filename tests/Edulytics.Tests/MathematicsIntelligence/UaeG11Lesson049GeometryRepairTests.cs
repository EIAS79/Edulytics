using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson049GeometryRepairTests
{
    [Theory]
    [InlineData("uae.g11.unified.u08.l01.indirect_right_angle_height")]
    [InlineData("uae.g11.unified.u08.l01.projection_from_leg_and_segment")]
    [InlineData("uae.g11.unified.u08.l01.geometric_mean_algebra")]
    [InlineData("uae.g11.unified.u08.l01.radical_pair_geometric_mean")]
    [InlineData("uae.g11.unified.u08.l01.regular_polygon_sides_from_angle")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        const string lesson="PED:UAE-MOE-MATH:L11:UNIFIED:08:01";
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out _),family);
        var engine=new ExactSkillContractQuestionEngine();
        var questions=engine.Generate(lesson,lesson,[family],ExactSkillQuestionDifficulty.Standard,8,49001,[]);
        Assert.NotEmpty(questions);
        foreach(var q in questions)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"-1"));
        }
    }
}
