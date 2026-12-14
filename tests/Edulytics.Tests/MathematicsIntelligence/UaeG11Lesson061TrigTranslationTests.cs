using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson061TrigTranslationTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:09:06";
    private const string Prefix="uae.g11.unified.u09.l06.";
    [Theory]
    [InlineData("uae.g11.unified.u09.l06.translation_profile_and_equation")]
    [InlineData("uae.g11.unified.u09.l06.translated_extremum")]
    [InlineData("uae.g11.unified.u09.l06.translation_equivalence")]
    [InlineData("uae.g11.unified.u09.l06.review_arithmetic_budget_limit")]
    [InlineData("uae.g11.unified.u09.l06.review_binomial_fourth")]
    [InlineData("uae.g11.unified.u09.l06.translated_model_value")]

    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,61001,[]))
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
    public void TranslationGoldenCases()
    {
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"translation_profile_and_equation",p,"3,180,30,-2,-5,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"translation_profile_and_equation",p,"3,180,-30,-2,-5,1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"translated_extremum",p,"3/8,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"translated_extremum",p,"7/8,1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"review_binomial_fourth",p,"81,-432,864,-768,256"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"translated_model_value",p,"3,30,1/8,33"));
    }
}
