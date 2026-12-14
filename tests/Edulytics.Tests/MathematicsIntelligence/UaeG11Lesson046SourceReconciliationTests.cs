using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11Lesson046SourceReconciliationTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:07:05";
    [Theory]
    [InlineData("uae.g10.general.u05.l04.quadratic_root_set")]
    [InlineData("uae.g10.general.u05.l04.wind_distance")]
    [InlineData("uae.g10.general.u05.l04.rounded_amplitude_ratio")]
    [InlineData("uae.g10.general.u05.l04.music_key")]
    [InlineData("uae.g10.general.u05.l04.sound_level")]
    [InlineData("uae.g10.general.u05.l04.one_side_interval")]
    [InlineData("uae.g11.unified.u07.l03.mixed_base_identity")]
    [InlineData("uae.g10.general.u05.l03.evaluate_rational")]
    [InlineData("uae.g10.general.u02.l01.same_base_exponent")]
    [InlineData("uae.g10.general.u02.l02.zero_exponent_value")]
    [InlineData("uae.g10.general.u05.l07.natural_log_equation")]
    [InlineData("uae.g10.general.u05.l05.property_root_set")]
    [InlineData("uae.g10.general.u05.l06.exponential_equation")]
    [InlineData("uae.g10.general.u05.l07.natural_exponential_equation")]
    [InlineData("uae.g10.general.u05.l06.exponential_two_bases")]
    [InlineData("uae.g10.general.u05.l08.continuous_growth_rate")]
    [InlineData("uae.g10.general.u05.l08.continuous_growth_target")]
    [InlineData("uae.g10.general.u05.l08.spreadsheet_balance")]
    [InlineData("uae.g11.unified.u07.l02.log_domain_value")]
    [InlineData("uae.g10.general.u05.l08.continuous_growth_forecast")]
    [InlineData("uae.g10.general.u05.l04.direct_rational")]
    [InlineData("uae.g10.general.u05.l05.ph_concentration")]
    [InlineData("uae.g10.general.u05.l08.decay_age")]
    [InlineData("uae.g10.general.u05.l07.cooling_time")]
    [InlineData("uae.g10.general.u05.l07.cooling_temperature")]
    [InlineData("uae.g10.general.u05.l08.logistic_value")]
    [InlineData("uae.g10.general.u05.l08.logistic_time")]
    [InlineData("uae.g10.general.u05.l08.logistic_limit")]
    [InlineData("uae.g10.general.u05.l06.sound_intensity_micro")]
    [InlineData("uae.g10.general.u05.l03.convert_exponential")]
    [InlineData("uae.g10.general.u05.l04.two_sides_interval")]
    public void ReusedFamiliesResolveGenerateAndGrade(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out _),family);
        var engine=new ExactSkillContractQuestionEngine();
        var questions=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,4,46046,[]);
        Assert.NotEmpty(questions);
        foreach(var q in questions)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer),family);
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
        }
    }

    [Fact]
    public void ReconciledRichExamplesUseIndependentMathematics()
    {
        var rich=RichLessonContentV2Registry.Find(Lesson,"ar");
        Assert.NotNull(rich);
        var examples=rich!.WorkedExamples;
        string Answer(string id)=>Assert.Single(examples,e=>e.Title.StartsWith(id+" —",StringComparison.Ordinal)).Answer;
        Assert.Contains("3.63853",Answer("ADV-Q10"));
        double t=Math.Log(1.04)/(.05-Math.Log(1.04));
        Assert.InRange(Math.Abs(1000*Math.Exp(.05*t)-1040*Math.Pow(1.04,t)),0,1e-8);
        Assert.Contains("1920",Answer("ADV-Q81"));
        Assert.Equal(1920d,120*Math.Pow(4,8d/4));
        Assert.Contains("0.002",Answer("ADV-Q86"));
        Assert.InRange(Math.Abs(200*Math.Pow(10,-5)-.002),0,1e-12);
        Assert.Contains("32.54070",Answer("ADV-Q102"));
        double room=(50-80*Math.Exp(-1))/(1-Math.Exp(-1));
        Assert.InRange(Math.Abs(room+(80-room)*Math.Exp(-1)-50),0,1e-9);
        Assert.Contains("6.67456",Answer("ADV-Q112"));
        Assert.InRange(Math.Abs(90/(1+8*Math.Exp(-Math.Log(792)))-89.1),0,1e-9);
        Assert.Contains("100",Answer("ADV-Q122"));
        Assert.Contains("8.2",Answer("ADV-Q138"));
        Assert.Contains("(19,3)",Answer("G2-Q58"));
        Assert.Contains(rich.Visuals,v=>v.Title.Contains("G2-Q58")&&v.Kind.ToString()=="CoordinatePlane");
    }
}
