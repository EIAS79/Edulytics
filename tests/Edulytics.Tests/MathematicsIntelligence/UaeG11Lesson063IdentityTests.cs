using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson063IdentityTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:10:01";
    private const string Prefix="uae.g11.unified.u10.l01.";
    [Theory]
    [InlineData("uae.g11.unified.u10.l01.signed_ratio_target")]
    [InlineData("uae.g11.unified.u10.l01.signed_ratio_pair")]
    [InlineData("uae.g11.unified.u10.l01.cofunction_shift_value")]
    [InlineData("uae.g11.unified.u10.l01.symbolic_identity_choice")]
    [InlineData("uae.g11.unified.u10.l01.identity_context_value")]

    [InlineData(Prefix+"review_probability_add_count")]
    [InlineData(Prefix+"review_subset_relation")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,63001,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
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
    public void IdentityContextAndChoiceGoldens()
    {
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"identity_context_value",p,"1/4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"identity_context_value",p,"3/4"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"symbolic_identity_choice",p,"2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"symbolic_identity_choice",p,"1"));
        p["m"]=1;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"identity_context_value",p,"180"));
    }

    [Fact]
    public void AdditionalReviewGoldens()
    {
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"review_probability_add_count",p,"24"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"review_probability_add_count",p,"12"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"review_subset_relation",p,"1"));
        p["m"]=1;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"review_subset_relation",p,"0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"review_subset_relation",p,"1"));
    }
}
