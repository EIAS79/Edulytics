using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson071CompositionTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:11:04";
    private const string Prefix="uae.g11.unified.u11.l04.";
    [Theory]
    [InlineData("uae.g11.unified.u11.l04.proof_step_choice")]
    [InlineData("uae.g11.unified.u11.l04.composition_coordinates")]

    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,71001,[]))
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
    public void ParallelReflectionsAndOrderGolden()
    {
        var p=new Dictionary<string,int>{{"a",12},{"b",13},{"m",4},{"t",20}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"composition_coordinates",p,"7,2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"composition_coordinates",p,"-5,2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"composition_coordinates",p,"7,2,0"));
    }
}
