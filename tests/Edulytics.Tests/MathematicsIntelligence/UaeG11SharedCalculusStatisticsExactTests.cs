using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11SharedCalculusStatisticsExactTests
{
    private const string Derivative = "calculus.polynomial.derivative.exact";
    private const string Integral = "calculus.polynomial.definite_integral.exact";
    private const string Mean = "statistics.mean.arithmetic.exact";

    [Fact]
    public void DerivativeAcceptsEquivalentPolynomialsAndRejectsWrongOrUndefinedExpressions()
    {
        var p = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = -3, ["d"] = 4 };
        Assert.True(ExactSkillContractQuestionEngine.Verify(Derivative, p, "3x^2+4x-3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Derivative, p, "٤س+٣س²−٣"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Derivative, p, "x(3x+4)-3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Derivative, p, "3x^2+4x-2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Derivative, p, "3x^2+4x-3+x/x-1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Derivative, new Dictionary<string,int>(), "0"));
        p["a"] = p["b"] = p["c"] = 0;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Derivative, p, "0"));
    }

    [Fact]
    public void IntegralUsesExactSignedValueAndRejectsInvalidBoundsAndResponses()
    {
        var p = new Dictionary<string, int>
        { ["a"] = 1, ["b"] = 2, ["c"] = -3, ["d"] = 4, ["lower"] = 0, ["upper"] = 2 };
        Assert.True(ExactSkillContractQuestionEngine.Verify(Integral, p, "34/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Integral, p, "٦٨/٦"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Integral, p, "11.33"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Integral, p, "1/0"));
        p["upper"] = 0;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Integral, p, "0"));
        p["lower"] = 2;
        p["upper"] = 0;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Integral, p, "-34/3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Integral, p, "34/3"));
        p["upper"] = 9;
        Assert.False(ExactSkillContractQuestionEngine.Verify(Integral, p, "0"));
    }

    [Fact]
    public void MeanUsesEveryOriginalValueAndAcceptsExactEquivalentDecimal()
    {
        var p = new Dictionary<string, int>
        { ["v1"] = -3, ["v2"] = 2, ["v3"] = 4, ["v4"] = 8, ["v5"] = 11 };
        Assert.True(ExactSkillContractQuestionEngine.Verify(Mean, p, "22/5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Mean, p, "٤٫٤"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Mean, p, "4"));
        p.Remove("v5");
        Assert.False(ExactSkillContractQuestionEngine.Verify(Mean, p, "22/5"));
    }
}
