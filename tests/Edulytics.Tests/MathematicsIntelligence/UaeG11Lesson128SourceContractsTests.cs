using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson128SourceContractsTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:19:06";
    [Theory]
    [InlineData("calculus.polynomial.derivative.exact")]
    [InlineData("supporting.calculus.derivative_value")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.NotNull(interaction);
        var engine=new ExactSkillContractQuestionEngine();
        var qs=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,128001,[]);
        Assert.NotEmpty(qs);
        foreach(var q in qs)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"-999999"));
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
    public void OriginalQ84TangentSlopeIsPresentAndCorrect()
    {
        var rich = RichLessonContentV2Registry.Find(Lesson, "ar");
        Assert.NotNull(rich);
        var q = Assert.Single(rich!.WorkedExamples, x => x.Title.StartsWith("Q84 ", StringComparison.Ordinal));
        Assert.Contains("3x\u00b2", q.Question);
        Assert.Contains("(2,12)", q.Question);
        Assert.Equal((6 * 2).ToString(System.Globalization.CultureInfo.InvariantCulture), q.Answer);
        Assert.Equal(3, q.Steps.Count);
    }
}
