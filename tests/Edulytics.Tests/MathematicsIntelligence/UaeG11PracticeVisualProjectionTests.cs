using System.Text.Json;
using Edulytics.Services.Mathematics;
using Edulytics.Web.Presentation;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11PracticeVisualProjectionTests
{
    private static Dictionary<string,int> Given(int seed,int mode)
        => new(){{"seed",seed},{"mode",mode},{"den",2}};

    [Theory]
    [InlineData(0,0)]
    [InlineData(2230,20)]
    [InlineData(9999,7)]
    public void CircleUsesTheGeneratedGivenCenterAndDiameter(int seed,int mode)
    {
        const string family="uae.g11.unified.u03.l09.circle_standard";
        var p=Given(seed,mode);
        var spec=UaeG11PracticeVisualData.Describe(family,p);
        Assert.NotNull(spec);
        var c=Assert.IsType<UaeG11VisualCircle>(spec!.Circle);
        // Independently reconstruct the generator's seeded given coordinates.
        int Num(int salt,int lo,int hi)
        {
            uint v=unchecked((uint)(seed+1)*2654435761u+(uint)(salt+1)*2246822519u);
            v^=v>>16;v=unchecked(v*3266489917u);v^=v>>13;
            return lo+(int)(v%(uint)(hi-lo+1));
        }
        Assert.Equal((double)Num(270,-9,9),c.X);
        Assert.Equal((double)Num(271,-9,9),c.Y);
        Assert.Equal((double)(2*Num(272,2,12)),c.Diameter);
        var json=JsonSerializer.Serialize(new{parameters=p});
        var svg=PracticeMathVisualRenderer.RenderSvg(family,json);
        Assert.NotNull(svg);
        Assert.Contains("<circle",svg!,StringComparison.Ordinal);
        Assert.Contains("class='shape dash'",svg!,StringComparison.Ordinal);
        Assert.DoesNotContain("R²",svg!,StringComparison.Ordinal);
        Assert.Equal(svg,PracticeMathVisualRenderer.RenderSvg(family,json));
    }

    [Theory]
    [InlineData("uae.g11.unified.u03.l09.graph_features")]
    [InlineData("uae.g11.unified.u03.l09.end_behavior")]
    [InlineData("uae.g11.unified.u03.l09.decomposition")]
    [InlineData("uae.g11.unified.u03.l09.identity_check")]
    [InlineData("uae.g11.unified.u03.l09.rational_sum")]
    [InlineData("uae.g11.unified.u03.l09.sine_model")]
    [InlineData("uae.g11.unified.u04.l03.graph_analysis")]
    [InlineData("uae.g11.unified.u04.l03.root_multiplicity")]
    [InlineData("uae.g11.unified.u04.l03.construct_polynomial")]
    [InlineData("uae.g11.unified.u04.l03.power_transform")]
    [InlineData("uae.g11.unified.u04.l03.turning_points")]
    [InlineData("uae.g11.unified.u04.l03.root_location")]
    [InlineData("uae.g11.unified.u04.l03.graphical_equation")]
    [InlineData("uae.g11.unified.u04.l03.regression")]
    [InlineData("uae.g11.unified.u04.l03.log_regression")]
    [InlineData("uae.g11.unified.u04.l03.review_five_number")]
    [InlineData("uae.g11.unified.u04.l03.review_stddev")]
    [InlineData("uae.g11.unified.u05.l01.power_profile")]
    [InlineData("uae.g11.unified.u05.l01.radical_domain_range")]
    [InlineData("uae.g11.unified.u05.l01.radical_inequality_membership")]
    [InlineData("uae.g11.unified.u05.l01.radical_equation_set")]
    [InlineData("uae.g11.unified.u05.l01.radical_interval")]
    [InlineData("uae.g11.unified.u06.l03.reciprocal_profile")]
    [InlineData("uae.g11.unified.u06.l03.rational_factor_features")]
    [InlineData("uae.g11.unified.u06.l03.rational_equation_set")]
    [InlineData("uae.g11.unified.u06.l03.polynomial_asymptote")]
    [InlineData("uae.g11.unified.u06.l04.nonlinear_sign_chart")]
    [InlineData("uae.g11.unified.u04.l03.interval_comparison")]
    [InlineData("uae.g11.unified.u04.l04.radical_substitution")]
    [InlineData("uae.g11.unified.u04.l07.rational_actual_set")]
    [InlineData("uae.g11.unified.u05.l02.nth_root_real_count")]
    [InlineData("uae.g11.unified.u05.l05.affine_nth_root_equation")]
    [InlineData("uae.g11.unified.u05.l05.multiple_radical_equation")]
    [InlineData("uae.g11.unified.u05.l05.radical_interval_complete")]
    public void GivenGraphOrRawDataRendersAllModes(string family)
    {
        for(int mode=0;mode<=20;mode++)
        {
            var p=Given(2230+mode,mode);
            var json=JsonSerializer.Serialize(new{parameters=p});
            var svg=PracticeMathVisualRenderer.RenderSvg(family,json);
            Assert.False(string.IsNullOrWhiteSpace(svg),$"{family} mode {mode}");
            Assert.True(svg!.Contains("<path",StringComparison.Ordinal)||svg.Contains("<circle",StringComparison.Ordinal),$"{family} mode {mode}");
            Assert.DoesNotContain("NaN",svg,StringComparison.Ordinal);
            Assert.DoesNotContain("Infinity",svg,StringComparison.Ordinal);
            Assert.Equal(svg,PracticeMathVisualRenderer.RenderSvg(family,json));
        }
    }

    [Fact]
    public void RationalGraphSeparatesDiscontinuitiesAndRegressionShowsOnlyGivenPoints()
    {
        var p=Given(2230,20);
        var rational=UaeG11PracticeVisualData.Describe("uae.g11.unified.u03.l09.graph_features",p);
        Assert.NotNull(rational);
        var curve=Assert.Single(rational!.Curves);
        Assert.Equal(2,curve.ExcludedX.Length);
        Assert.All(curve.ExcludedX,x=>Assert.False(double.IsFinite(curve.Evaluate(x))));
        var regression=UaeG11PracticeVisualData.Describe("uae.g11.unified.u04.l03.regression",p);
        Assert.NotNull(regression);
        Assert.Empty(regression!.Curves);
        Assert.Equal(7,regression.Points.Length);
    }

    [Theory]
    [InlineData("{\"seed\":-1,\"mode\":0,\"den\":1}")]
    [InlineData("{\"seed\":1,\"mode\":21,\"den\":1}")]
    [InlineData("{\"seed\":1,\"mode\":0}")]
    [InlineData("{\"seed\":1,\"mode\":0,\"den\":1,\"answer\":5}")]
    public void InvalidSeedMetadataFailsClosed(string json)
        => Assert.Null(PracticeMathVisualRenderer.RenderSvg("uae.g11.unified.u03.l09.circle_standard",json));
}
