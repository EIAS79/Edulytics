using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson057GeneralTrigTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:09:02";
    private const string Prefix="uae.g11.unified.u09.l02.";
    [Theory]
    [InlineData("uae.g11.unified.u09.l02.axis_six_ratios")]
    [InlineData("uae.g11.unified.u09.l02.given_ratio_signed_five")]
    [InlineData("uae.g11.unified.u09.l02.exact_general_special_ratio")]
    [InlineData("uae.g11.unified.u09.l02.radius_angle_coordinates")]
    [InlineData("uae.g11.unified.u09.l02.cofunction_angle")]
    [InlineData("uae.g11.unified.u09.l02.parity_reciprocal")]
    [InlineData("uae.g11.unified.u09.l02.trig_context_outputs")]
    [InlineData("uae.g11.unified.u09.l02.reciprocal_periods")]
    [InlineData("uae.g11.unified.u09.l02.review_complex_square")]
    [InlineData("uae.g11.unified.u09.l02.review_log_integer")]

    [InlineData("uae.g11.unified.u09.l02.projectile_model_inverse")]
    [InlineData("uae.g11.unified.u09.l02.periodic_model_table")]
    [InlineData("uae.g11.unified.u09.l02.review_sum_difference_product")]
    [InlineData("uae.g11.unified.u09.l02.review_nested_midpoint")]
    [InlineData("uae.g11.unified.u09.l02.review_fraction_operations")]
    [InlineData("uae.g11.unified.u09.l02.review_arithmetic_sum_formula")]
    [InlineData("uae.g11.unified.u09.l02.review_circle_diameter")]
    [InlineData("uae.g11.unified.u09.l02.review_rational_sum_domain")]
    [InlineData("uae.g11.unified.u09.l02.review_exponential_precision")]
    [InlineData("uae.g11.unified.u09.l02.review_affine_proportion")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,57001,[]))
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
    public void AxisAndParityGoldenCases()
    {
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"axis_six_ratios",p,"0,1,0,N,1,N"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"axis_six_ratios",p,"0,1,0,0,1,0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"cofunction_angle",p,"60"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"reciprocal_periods",p,"2,1/2"));
    }

    [Fact]
    public void SourceReviewGoldenCases()
    {
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"review_sum_difference_product",p,"21"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"review_nested_midpoint",p,"24"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"review_rational_sum_domain",p,"-2,-3,4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"review_rational_sum_domain",p,"-2,3,4"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"periodic_model_table",p,"4,7,4,1,4,7"));
    }
}
