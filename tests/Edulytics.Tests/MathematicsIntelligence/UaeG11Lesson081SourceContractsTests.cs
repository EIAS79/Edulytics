using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson081SourceContractsTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:12:08";
    [Theory]
    [InlineData("uae.g10.general.u15.l08.box_similarity")]
    [InlineData("uae.g10.general.u15.l08.length_from_area_ratio")]
    [InlineData("uae.g10.general.u15.l08.length_from_volume_ratio")]
    [InlineData("uae.g10.general.u15.l08.scale_ratio")]
    [InlineData("uae.g10.general.u15.l08.surface_area_ratio")]
    [InlineData("uae.g10.general.u15.l08.surface_area_scaled")]
    [InlineData("uae.g10.general.u15.l08.volume_ratio")]
    [InlineData("uae.g10.general.u15.l08.volume_scaled")]
    [InlineData("uae.g11.unified.u12.l08.solid_classification")]
    [InlineData("uae.g11.unified.u12.l08.solid_similarity_context_choice")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.NotNull(interaction);
        var engine=new ExactSkillContractQuestionEngine();
        var qs=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,81001,[]);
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

    [Theory]
    [InlineData(18,"1")]
    [InlineData(19,"2")]
    [InlineData(20,"3")]
    public void ClassificationDistinguishesThreeCases(int t,string answer)
    {
        const string family="uae.g11.unified.u12.l08.solid_classification";
        for(int m=0;m<=5;m++)
        {
            var p=new Dictionary<string,int>{{"a",4},{"b",7},{"m",m},{"t",t}};
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,answer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,answer=="1"?"2":"1"));
            p["a"]=1;
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,answer));
        }
    }

}
