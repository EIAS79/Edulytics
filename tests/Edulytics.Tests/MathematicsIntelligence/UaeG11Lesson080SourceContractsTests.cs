using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson080SourceContractsTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:12:07";
    [Theory]
    [InlineData("uae.g10.general.u15.l07.arc_length_pi_coefficient")]
    [InlineData("uae.g10.general.u15.l07.great_circle_classification")]
    [InlineData("uae.g10.general.u15.l07.great_circle_intersections")]
    [InlineData("uae.g10.general.u15.l07.great_circle_uniqueness")]
    [InlineData("uae.g11.unified.u12.l07.spherical_arc_pair")]
    [InlineData("uae.g11.unified.u12.l07.spherical_incidence_choice")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.NotNull(interaction);
        var engine=new ExactSkillContractQuestionEngine();
        var qs=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,80001,[]);
        Assert.NotEmpty(qs);
        foreach(var q in qs)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"-999999"));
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
    public void PairedArcsPreserveOrderAndRounding()
    {
        const string family="uae.g11.unified.u12.l07.spherical_arc_pair";
        var p=new Dictionary<string,int>{{"a",4},{"b",10},{"m",0},{"t",16}};
        // r=6, theta=90, lengths 3*pi and 9*pi.
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"9.4;28.3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"28.3;9.4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"9.4"));
        p["t"]=15;
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"9.4;28.3"));
    }

}
