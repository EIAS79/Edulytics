using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson055CosineRuleTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:08:07";
    private const string Prefix="uae.g11.unified.u08.l07.";
    [Theory]
    [InlineData(Prefix+"sas_complete")]
    [InlineData(Prefix+"sss_complete")]
    [InlineData(Prefix+"cosine_context")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,55001,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
        }
    }
    [Fact]
    public void LargestDiagonalAndIdentity()
    {
        var p=new Dictionary<string,int>{{"a",6},{"b",8},{"m",0},{"t",60}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"cosine_context",p,"12.17"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"cosine_context",p,"١٢.١٧"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"cosine_context",p,"7.21"));
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Lesson));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:08:07"));
        var rich=RichLessonContentV2Registry.Find(Lesson,"ar");
        Assert.NotNull(rich);Assert.Null(RichLessonContentV2Registry.Find(Lesson,"en"));
        Assert.Contains(rich!.Visuals,v=>v.Title.StartsWith("Q24",StringComparison.Ordinal));
        Assert.Contains(rich.WorkedExamples,v=>v.Title.StartsWith("COOLDOWN-3",StringComparison.Ordinal));
    }
}
