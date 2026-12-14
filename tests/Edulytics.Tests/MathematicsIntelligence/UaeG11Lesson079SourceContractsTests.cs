using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson079SourceContractsTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:12:06";
    [Theory]
    [InlineData("uae.g10.general.u15.l04.hemisphere_volume_pi_coefficient")]
    [InlineData("uae.g10.general.u15.l04.radius_from_great_circle")]
    [InlineData("uae.g10.general.u15.l04.radius_from_surface")]
    [InlineData("uae.g10.general.u15.l04.radius_from_volume")]
    [InlineData("uae.g10.general.u15.l04.surface_pi_coefficient")]
    [InlineData("uae.g10.general.u15.l04.volume_pi_coefficient")]
    [InlineData("uae.g11.unified.u12.l06.source_measurement")]
    [InlineData("uae.g11.unified.u12.l06.sphere_context_choice")]
    [InlineData("uae.g10.general.u15.l04.hemisphere_total_surface_pi_coefficient")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.NotNull(interaction);
        var engine=new ExactSkillContractQuestionEngine();
        var qs=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,79001,[]);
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
    public void MeasurementBoundariesAndChoiceRejection()
    {
        const string family="uae.g11.unified.u12.l06.source_measurement";
        var p=new Dictionary<string,int>{{"a",2},{"b",10},{"m",0},{"t",18}};
        // Radius 3.0, sphere surface 36*pi, rounded to 113.1.
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"113.1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"113.0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"113.1;113.1"));
        p["a"]=1;
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"113.1"));
    }

}
