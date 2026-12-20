using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11Lesson046ClosureEvidenceTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:07:05";

    [Fact]
    public void ArabicLessonIncludesIndependentCooldownAndNoEnglishRichFallback()
    {
        var rich=RichLessonContentV2Registry.Find(Lesson,"ar");
        Assert.NotNull(rich);
        Assert.Equal(277,rich!.WorkedExamples.Count);
        Assert.Equal(30,rich.Visuals.Count);
        Assert.Equal(3,rich.WorkedExamples.Count(x=>x.Title.StartsWith("COOLDOWN-",StringComparison.Ordinal)));
        Assert.Contains(rich.WorkedExamples,x=>x.Title.StartsWith("COOLDOWN-3",StringComparison.Ordinal)&&x.Answer=="(1,9]");
        Assert.Contains(rich.Visuals,x=>x.Title.Contains("ADV-Q49",StringComparison.Ordinal)&&x.SecondaryLabel=="Δm=m₁−m₂");
        Assert.Null(RichLessonContentV2Registry.Find(Lesson,"en"));
    }

    [Theory]
    [InlineData("uae.g11.unified.u07.l05.same_base_affine_equation")]
    [InlineData("uae.g10.general.u05.l04.quadratic_root_set")]
    [InlineData("uae.g10.general.u05.l04.one_side_interval")]
    public void CooldownCompanionUsesExistingRegisteredInteraction(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out _),family);
    }
}
