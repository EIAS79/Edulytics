using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson109SourceContractsTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:16:09";
    [Theory]
    [InlineData("uae.g10.general.u17.l04.geometric_infinite_sum")]
    [InlineData("uae.g11.unified.u16.l09.power_series_partial_sum")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.NotNull(interaction);
        var engine=new ExactSkillContractQuestionEngine();
        var qs=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,109001,[]);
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
    public void SineSeriesLargeExactRationalDoesNotRequireRounding()
    {
        const string family="uae.g11.unified.u16.l09.power_series_partial_sum";
        var p=new Dictionary<string,int>{{"a",2},{"b",2},{"m",2},{"t",16}};
        // Five terms of sin(3/4): x - x^3/3! + x^5/5! - x^7/7! + x^9/9!.
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"800520051/1174405120"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"1601040102/2348810240"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"800520052/1174405120"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"800520051/0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"0.68"));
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

}
