using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedPolynomialDivisionTests
{
    const string Prefix="uae.g11.unified.u04.l02.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:04:02";
    static Dictionary<string,int> P(int mode=0,int den=1,int seed=27)=>new(){{"seed",seed},{"mode",mode},{"den",den}};
    [Theory]
    [InlineData("quotient_remainder")]
    [InlineData("monomial_division")]
    [InlineData("synthetic_table")]
    [InlineData("context_division")]
    [InlineData("difference_powers")]
    [InlineData("successive_synthetic")]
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
    [InlineData("quotient_remainder")]
    [InlineData("synthetic_table")]
    public void RejectsWrongOrIncompletePolynomialIdentity(string suffix)
    {
        var f=Prefix+suffix;var p=P(5,3);
        var answer=UaeG11Unit3SystemsQuestions.Solve(f,p).Split(',');
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",answer.Skip(1))));
        answer[0]="999999";
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",answer)));
    }
}
