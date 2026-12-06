using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson086SourceContractsTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:13:05";
    [Theory]
    [InlineData("uae.g11.unified.u13.l05.conic_context")]
    [InlineData("uae.g11.unified.u13.l05.discriminant_classification")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.NotNull(interaction);
        var engine=new ExactSkillContractQuestionEngine();
        var qs=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,86001,[]);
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
    public void LargeDiscriminantKeepsExactSignAndClassification()
    {
        const string family="uae.g11.unified.u13.l05.discriminant_classification";
        var p=new Dictionary<string,int>{{"a",20},{"b",2},{"m",2},{"t",30}};
        // B^2-4AC = 960^2 - 4*1460*1040 = -5152000; A != C, ellipse.
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"-5152000;3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"-١٠٣٠٤٠٠٠/٢؛٣"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"-5151999;3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"-5152000;4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"-5152000/0;3"));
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

}
