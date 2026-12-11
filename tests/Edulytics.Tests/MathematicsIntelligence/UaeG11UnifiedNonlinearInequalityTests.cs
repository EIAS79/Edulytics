using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedNonlinearInequalityTests
{
    const string Prefix="uae.g11.unified.u06.l04.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:06:04";
    static Dictionary<string,int> P(int mode=0,int seed=29)=>new(){{"seed",seed},{"mode",mode},{"den",1}};
    [Theory]
    [InlineData("nonlinear_sign_chart")]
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
        {
            var p=P(mode);string answer=UaeG11Unit3SystemsQuestions.Solve(f,p);
            Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,answer));
            Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"invalid"));
            var cells=answer.Split(',');
            if(cells.Length>1)Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",cells.Skip(1))));
            cells[0]="9999999";
            Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",cells)));
            p["den"]=0;Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,answer));
        }
    }
    // Independently calculated from the factored expression, using one
    // test coordinate in each interval and the original denominator at each root.
    [Theory]
    [InlineData(2030,3,"0,1,0,1,1,1,1")]
    [InlineData(29,0,"1,1,0,1,0,0,0")]
    [InlineData(29,1,"0,0,0,1,1,0,0")]
    [InlineData(29,2,"0,0,1,0,0,0,0")]
    [InlineData(29,3,"0,0,1,0,1,1,1")]
    [InlineData(29,6,"0")]
    public void IndependentSignChartGoldenCases(int seed,int mode,string expected)
    {
        const string family=Prefix+"nonlinear_sign_chart";
        var p=P(mode,seed);
        Assert.Equal(expected,UaeG11Unit3SystemsQuestions.Solve(family,p));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(family,p,expected));
        var cells=expected.Split(',');
        for(int i=0;i<cells.Length;i++)
        {
            var wrong=(string[])cells.Clone();
            wrong[i]=wrong[i]=="0"?"1":"0";
            Assert.False(UaeG11Unit3SystemsQuestions.Verify(family,p,string.Join(",",wrong)));
        }
        var ar=new string(expected.Select(c=>c is >= '0' and <= '9'?(char)('٠'+c-'0'):c).ToArray());
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(family,p,ar));
    }

    [Theory]
    [InlineData("nonlinear_sign_chart")]
    public void ArabicDigitsAreAccepted(string suffix)
    {
        string f=Prefix+suffix;var p=P(3,2030);
        string answer=UaeG11Unit3SystemsQuestions.Solve(f,p);
        string arabic=new(answer.Select(c=>c is >= '0' and <= '9'?(char)('٠'+c-'0'):c).ToArray());
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,arabic));
    }
}
