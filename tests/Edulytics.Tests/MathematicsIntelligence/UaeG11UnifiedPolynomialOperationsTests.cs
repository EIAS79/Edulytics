using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedPolynomialOperationsTests
{
    const string Prefix="uae.g11.unified.u04.l01.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:04:01";
    static Dictionary<string,int> P(int mode=0,int den=1,int seed=26)=>new(){{"seed",seed},{"mode",mode},{"den",den}};
    [Theory]
    [InlineData("monomial_exact")]
    [InlineData("degree_classification")]
    [InlineData("sparse_operations")]
    [InlineData("context_linear")]
    [InlineData("scientific_time")]
    [InlineData("power_reasoning")]
    [InlineData("mean_median_ratio")]
    [InlineData("factor_grouping")]
    [InlineData("dimensional_analysis")]
    public void AuthoredFamilyContract(string suffix)
    {
        string f=Prefix+suffix;
        Assert.True(UaeG11Unit3SystemsQuestions.Supports(f));
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(f));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(f,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var item in engine.Generate(Lesson,Lesson,[f],ExactSkillQuestionDifficulty.Standard,8,20261201,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,"invalid"));
        }
        foreach(int mode in Enumerable.Range(0,21))
        foreach(int den in new[]{1,2,3})
        {
            var p=P(mode,den);
            string answer=UaeG11Unit3SystemsQuestions.Solve(f,p);
            Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,answer));
            Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"invalid"));
            p["den"]=0;Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,answer));
        }
    }
    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(6)]
    public void MonomialUsesNonnegativeNumeratorAndDenominatorPowers(int mode)
    {
        string f=Prefix+"monomial_exact";var p=P(mode);
        var answer=UaeG11Unit3SystemsQuestions.Solve(f,p).Split(',');
        Assert.Equal(9,answer.Length);
        for(int i=1;i<=4;i++)
        {
            Assert.True(int.Parse(answer[i])>=0);
            Assert.True(int.Parse(answer[i+4])>=0);
            Assert.True(answer[i]=="0"||answer[i+4]=="0");
        }
        answer[1]="-1";Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",answer)));
    }
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void NonPolynomialClassification(int mode)
    {
        string f=Prefix+"degree_classification";
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(mode),"-1"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(mode),"2"));
    }
    [Fact]
    public void SparseProductRequiresAllCoefficients()
    {
        string f=Prefix+"sparse_operations";var p=P(9);
        var answer=UaeG11Unit3SystemsQuestions.Solve(f,p).Split(',');
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",answer.Skip(1))));
        answer[0]="999999";Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",answer)));
    }
}
