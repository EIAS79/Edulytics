using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson121SourceContractsTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:18:05";
    [Theory]
    [InlineData("supporting.probability.normal_symmetry")]
    [InlineData("uae.g11.unified.u18.l05.standard_score")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.NotNull(interaction);
        var engine=new ExactSkillContractQuestionEngine();
        var qs=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,121001,[]);
        Assert.NotEmpty(qs);
        foreach(var q in qs)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"-999999"));
        }
    }
    [Theory]
    [InlineData(0,1,2,"1/2","1/4")]
    [InlineData(1,1,4,"1/4","3/4")]
    [InlineData(2,1,2,"0.5","1/4")]
    [InlineData(3,3,10,"3/10","7/10")]
    public void NormalSymmetryRequiresQuestionParameters(int mode,int numerator,int denominator,string correct,string wrong)
    {
        const string family="supporting.probability.normal_symmetry";
        var p=new Dictionary<string,int>{{"mode",mode},{"numerator",numerator},{"denominator",denominator}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,correct));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,wrong));
        foreach(var key in p.Keys)
        {
            var missing=new Dictionary<string,int>(p);
            missing.Remove(key);
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,missing,correct));
        }
        p["denominator"]=0;
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,correct));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),"1/2"));
        var half=new Dictionary<string,int>{{"mode",0},{"numerator",1},{"denominator",2}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,half,"٠٫٥"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,half,"٢/٤"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,half,"0.50000000000000000000000000000000000001"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,half,"1/0"));
    }
    [Fact]
    public void LegacyNormalSymmetrySchemaIsNotConfusedWithIncompleteCurrentSchema()
    {
        const string family="supporting.probability.normal_symmetry";
        var legacy=new Dictionary<string,int>{{"variant",322}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,legacy,"1/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,legacy,"1/4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>{{"variant",0}},"1/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>{{"variant",9999}},"1/2"));
        legacy["numerator"]=1;
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,legacy,"1/2"));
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
