using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson053ElevationTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:08:05";
    private const string Prefix="uae.g11.unified.u08.l05.";
    [Theory]
    [InlineData(Prefix+"line_of_sight_context")]
    [InlineData(Prefix+"centroid_coordinates_exact")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,8,53001,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
        }
    }
    [Fact]
    public void SourceIdentityAndGoldenCoordinates()
    {
        var p=new Dictionary<string,int>{{"a",10},{"b",10},{"m",3},{"t",20}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"centroid_coordinates_exact",p,"1,7/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"centroid_coordinates_exact",p,"١,٧/٣"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"centroid_coordinates_exact",p,"7/3,1"));
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Lesson));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:08:05"));
        var rich=RichLessonContentV2Registry.Find(Lesson,"ar");
        Assert.NotNull(rich);
        Assert.Null(RichLessonContentV2Registry.Find(Lesson,"en"));
        Assert.Contains(rich!.Visuals,v=>v.Title.StartsWith("Q22",StringComparison.Ordinal));
        Assert.Contains(rich.WorkedExamples,v=>v.Title.StartsWith("COOLDOWN-3",StringComparison.Ordinal));
    }
}
