using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson062InverseTrigTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:09:07";
    private const string Prefix="uae.g11.unified.u09.l07.";
    [Theory]
    [InlineData("uae.g11.unified.u09.l07.principal_exact_pair")]
    [InlineData("uae.g11.unified.u09.l07.principal_composition")]
    [InlineData("uae.g11.unified.u09.l07.cross_inverse_composition")]
    [InlineData("uae.g11.unified.u09.l07.symbolic_inverse_composition")]
    [InlineData("uae.g11.unified.u09.l07.inverse_graph_profile")]
    [InlineData("uae.g11.unified.u09.l07.viewing_angle_context")]
    [InlineData("uae.g11.unified.u09.l07.reciprocal_solution_set")]
    [InlineData("uae.g11.unified.u09.l07.inverse_identity")]
    [InlineData("uae.g11.unified.u09.l07.inverse_compound_angle")]
    [InlineData("uae.g11.unified.u09.l07.review_score_threshold")]
    [InlineData("uae.g11.unified.u09.l07.composition_domain_range")]

    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,62001,[]))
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
    public void InverseBranchDomainGoldens()
    {
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"inverse_graph_profile",p,"-7/3,-5/3,3/2,5/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"inverse_graph_profile",p,"-7/3,-5/3,-1/2,1/2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"reciprocal_solution_set",p,"1,1/2"));
        p["m"]=1;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"reciprocal_solution_set",p,"2,0,2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"reciprocal_solution_set",p,"1,0"));
    }
}
