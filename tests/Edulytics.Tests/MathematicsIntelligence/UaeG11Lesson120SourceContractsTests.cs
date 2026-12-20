using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson120SourceContractsTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:18:04";
    [Theory]
    [InlineData("uae.g10.general.u16.l04.simulation_expected_count")]
    [InlineData("uae.g11.unified.u09.l03.review_binomial_probability")]
    [InlineData("uae.g11.unified.u18.l04.binomial_tail_exact")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.NotNull(interaction);
        var engine=new ExactSkillContractQuestionEngine();
        var qs=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,120001,[]);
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
    public void ReviewBinomialAcceptsLargeExactFractionsWithoutRounding()
    {
        const string family="uae.g11.unified.u09.l03.review_binomial_probability";
        var p=new Dictionary<string,int>{{"a",19},{"b",20},{"m",0},{"t",19}};
        // n=8, k=7 failures: C(8,1) * 19 * 20^7 / 39^8.
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"194560000000/5352009260481"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"389120000000/10704018520962"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"194560000001/5352009260481"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"194560000000/0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"0"));
    }
    [Fact]
    public void BinomialTailAcceptsExactFractionsBeyondScalarLimit()
    {
        const string family="uae.g11.unified.u18.l04.binomial_tail_exact";
        var p=new Dictionary<string,int>{{"a",5},{"b",3},{"m",5},{"t",19}};
        // n=9, p=4/5, X<=6; sum C(9,j)*4^j for j=0..6.
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"511333/1953125"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"1022666/3906250"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"511334/1953125"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"511333/0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"-511333/-1953125"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"511333/1953125/1"));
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
