using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson048ExtendedRegressionTests
{
    [Fact]
    public void ExpandedComparisonGeneratesAndRejectsMalformedAnswers()
    {
        const string lesson="PED:UAE-MOE-MATH:L11:UNIFIED:07:07";
        const string family="uae.g11.unified.u07.l07.polynomial_residual_comparison";
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out _));
        var engine=new ExactSkillContractQuestionEngine();
        foreach(int seed in new[]{48,148,248,348})
        {
            var questions=engine.Generate(lesson,lesson,[family],ExactSkillQuestionDifficulty.Standard,8,seed,[]);
            Assert.NotEmpty(questions);
            foreach(var q in questions)
            {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"9,0"));
            }
        }
    }
}
