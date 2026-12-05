using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11Lesson047ReviewEvidenceTests
{
    [Fact]
    public void OriginalReviewAndCooldownAreVisible()
    {
        var rich=RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:UNIFIED:07:06","ar");
        Assert.NotNull(rich);
        Assert.Equal(58,rich!.WorkedExamples.Count);
        Assert.Equal(3,rich.WorkedExamples.Count(x=>x.Title.StartsWith("COOLDOWN-",StringComparison.Ordinal)));
        Assert.Contains(rich.WorkedExamples,x=>x.Title.StartsWith("REV-Q48",StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("uae.g10.general.u05.l02.compound_balance")]
    [InlineData("uae.g10.general.u05.l02.model_forecast_rounded")]
    [InlineData("uae.g10.general.u05.l02.model_parameters")]
    [InlineData("uae.g10.general.u05.l05.approx_from_given")]
    [InlineData("uae.g10.general.u05.l05.first_decay_year")]
    [InlineData("uae.g10.general.u05.l06.observed_growth_rate")]
    [InlineData("uae.g10.general.u05.l06.observed_growth_time")]
    [InlineData("uae.g10.general.u05.l07.convert_equivalent")]
    [InlineData("uae.g10.general.u05.l07.ln_condense_ratio")]
    [InlineData("uae.g10.general.u05.l08.continuous_crossing")]
    [InlineData("uae.g10.general.u05.l08.continuous_growth_forecast")]
    [InlineData("uae.g10.general.u05.l08.continuous_growth_rate")]
    [InlineData("uae.g10.general.u05.l08.continuous_growth_target")]
    [InlineData("uae.g10.general.u05.l08.decay_age")]
    [InlineData("uae.g10.general.u05.l08.exponential_logistic_crossing")]
    [InlineData("uae.g10.general.u05.l08.half_life_amount")]
    [InlineData("uae.g10.general.u05.l08.half_life_constant")]
    [InlineData("uae.g10.general.u05.l08.half_life_from_loss")]
    [InlineData("uae.g10.general.u05.l08.logistic_limit")]
    [InlineData("uae.g10.general.u05.l08.logistic_rate")]
    [InlineData("uae.g10.general.u05.l08.logistic_reachable")]
    [InlineData("uae.g10.general.u05.l08.logistic_time")]
    [InlineData("uae.g10.general.u13.l02.pie_angle")]
    [InlineData("uae.g10.general.u13.l09.sector_rounded")]
    [InlineData("uae.g10.general.u16.l02.combination_probability")]
    [InlineData("uae.g10.general.u18.l02.rational_linear_equation")]
    [InlineData("uae.g11.unified.u07.l05.log_scale_model")]
    public void ReusedFamilyHasRegisteredInteraction(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out _),family);
    }
}
