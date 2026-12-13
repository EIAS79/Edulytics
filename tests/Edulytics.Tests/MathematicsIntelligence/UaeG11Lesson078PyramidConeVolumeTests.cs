using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson078PyramidConeVolumeTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:12:05";
    private const string Prefix="uae.g11.unified.u12.l05.";
    [Theory]
    [InlineData("uae.g11.unified.u12.l05.proof_step_choice")]

    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,78001,[]))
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
        // G11-078 uses the original authoring IDs CD1–CD3 in both native and canonical content.
        // Verify all three actual cooldowns, not an identifier from a different lesson.
        var expected = new[]
        {
            (Id: "CD1", Answer: "108π سم³"),
            (Id: "CD2", Answer: "80 سم³"),
            (Id: "CD3", Answer: "3")
        };
        foreach (var item in expected)
        {
            var example = Assert.Single(rich!.WorkedExamples.Where(v =>
                v.Title.StartsWith(item.Id + " —", StringComparison.Ordinal)));
            Assert.Equal(item.Answer, example.Answer);
            Assert.True(example.Steps.Count() >= 3, item.Id);
        }
    }
}
