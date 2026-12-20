using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11Lesson046PracticeRoutingTests
{
    private const string Lesson = "PED:UAE-MOE-MATH:L11:UNIFIED:07:05";

    [Theory]
    [InlineData("uae.g10.general.u01.l11.polynomial_end_behavior")]
    [InlineData("uae.g10.general.u05.l08.spreadsheet_balance")]
    [InlineData("uae.g10.general.u11.l01.proportion_missing_term")]
    [InlineData("uae.g11.unified.u04.l03.graph_analysis")]
    [InlineData("uae.g11.unified.u04.l03.review_stddev")]
    [InlineData("uae.g11.unified.u07.l02.log_domain_value")]
    [InlineData("uae.g11.unified.u07.l02.signed_log_profile")]
    [InlineData("uae.g11.unified.u07.l05.compound_exponential_interval")]
    [InlineData("uae.g11.unified.u07.l05.same_base_affine_equation")]
    [InlineData("uae.g11.unified.u07.l05.same_base_affine_inequality")]
    public void RegisteredCandidateFamiliesGenerateAndRejectMalformedAnswers(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family), family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family, out _), family);
        var engine = new ExactSkillContractQuestionEngine();
        var questions = engine.Generate(Lesson, Lesson, [family], ExactSkillQuestionDifficulty.Standard, 4, 46047, []);
        Assert.NotEmpty(questions);
        foreach (var question in questions)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family, question.Parameters, question.CorrectAnswer), family);
            Assert.False(ExactSkillContractQuestionEngine.Verify(family, question.Parameters, "invalid"), family);
        }
    }

    [Fact]
    public void AffineExponentAndIntervalVerifyIndependentBoundaries()
    {
        var p = new Dictionary<string, int>
        {
            ["b"]=2, ["d"]=1, ["k"]=2, ["l"]=1, ["n"]=3, ["q"]=7, ["s"]=1, ["op"]=0
        };
        const string eq = "uae.g11.unified.u07.l05.same_base_affine_equation";
        const string inequality = "uae.g11.unified.u07.l05.same_base_affine_inequality";
        Assert.True(ExactSkillContractQuestionEngine.Verify(eq, p, "4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(eq, p, "3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(inequality, p, "(-inf,4)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(inequality, p, "(-inf,4]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(inequality, p, "(4,inf)"));
        var interval = new Dictionary<string, int>
        {
            ["b"]=2, ["inv"]=0, ["m"]=1, ["n"]=0, ["lo"]=2, ["hi"]=8, ["den"]=1, ["op"]=3
        };
        const string compound = "uae.g11.unified.u07.l05.compound_exponential_interval";
        Assert.True(ExactSkillContractQuestionEngine.Verify(compound, interval, "[1,3]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(compound, interval, "(1,3]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(compound, interval, "[1,4]"));
    }
}
