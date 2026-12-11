using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson114SourceContractsTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:17:05";
    [Theory]
    [InlineData("uae.g10.general.u16.l05.at_least_one_probability")]
    [InlineData("uae.g10.general.u16.l05.data_category_odds")]
    [InlineData("uae.g10.general.u16.l05.data_union_probability")]
    [InlineData("uae.g10.general.u16.l05.hypergeometric_odds")]
    [InlineData("uae.g10.general.u16.l05.hypergeometric_probability")]
    [InlineData("uae.g10.general.u16.l05.odds_from_counts")]
    [InlineData("uae.g10.general.u16.l05.odds_from_decimal")]
    [InlineData("uae.g10.general.u16.l05.ordered_pattern_probability")]
    [InlineData("uae.g10.general.u16.l05.probability_from_odds")]
    [InlineData("uae.g10.general.u16.l05.repeated_result_probability")]
    [InlineData("uae.g10.general.u16.l05.single_event_boundary")]
    [InlineData("uae.g10.general.u16.l05.two_suit_pattern_odds")]
    [InlineData("uae.g10.general.u16.l05.uniform_cut_probability")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.NotNull(interaction);
        var engine=new ExactSkillContractQuestionEngine();
        var qs=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,114001,[]);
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

}
