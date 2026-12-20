using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
using System.Globalization;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedExponentialLogEquationReuseTests
{
    private const string Lesson = "PED:UAE-MOE-MATH:L11:UNIFIED:07:05";
    private const string Prefix = "uae.g10.general.u05.l06.";

    [Theory]
    [InlineData("exponential_equation")]
    [InlineData("exponential_two_bases")]
    public void ExistingFamiliesGenerateAndVerifyForGrade11Lesson(string suffix)
    {
        string family = Prefix + suffix;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family, out var interaction));
        Assert.Equal(LessonPracticeInteractionKind.NumericEntry, interaction!.InteractionKind);
        var engine = new ExactSkillContractQuestionEngine();
        foreach (int seed in new[] {46, 281, 20261203})
        {
            var items = engine.Generate(Lesson, Lesson, [family], ExactSkillQuestionDifficulty.Standard, 4, seed, []);
            Assert.NotEmpty(items);
            foreach (var item in items)
            {
                var p = item.Parameters;
                double logB = (p["dir"] == 0 ? 1 : -1) * Math.Log(p["b"]);
                double logC = Math.Log(p["c"]);
                double expected = suffix == "exponential_equation"
                    ? (Math.Log(p["v"]) - p["n"] * logB) / (p["m"] * logB)
                    : (p["q"] * logC - p["n"] * logB) / (p["m"] * logB - p["p"] * logC);
                double answer = double.Parse(item.CorrectAnswer, CultureInfo.InvariantCulture);
                Assert.InRange(Math.Abs(expected - answer), 0, 0.0000500001);
                Assert.True(ExactSkillContractQuestionEngine.Verify(family, p, item.CorrectAnswer));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family, p, "invalid"));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family, p, ""));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family, p, (answer + .001).ToString("F4", CultureInfo.InvariantCulture)));
                var invalid = p.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
                invalid["b"] = 1;
                Assert.False(ExactSkillContractQuestionEngine.Verify(family, invalid, item.CorrectAnswer));
            }
        }
    }
}
