using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedRationalZeroTests
{
    const string Prefix="uae.g11.unified.u04.l07.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:04:07";
    static Dictionary<string,int> P(int mode=0,int seed=29)=>new(){{"seed",seed},{"mode",mode},{"den",1}};
    [Theory]
    [InlineData("rational_actual_set")]
    [InlineData("review_ordered_places")]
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
    [Theory]
    [InlineData("rational_actual_set")]
    [InlineData("review_ordered_places")]
    public void ArabicDigitsAreAccepted(string suffix)
    {
        string f=Prefix+suffix;var p=P(3,2030);
        string answer=UaeG11Unit3SystemsQuestions.Solve(f,p);
        string arabic=new(answer.Select(c=>c is >= '0' and <= '9'?(char)('٠'+c-'0'):c).ToArray());
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,arabic));
    }
    [Fact]
    public void EmptyAndZeroRootCasesAreDistinct()
    {
        string f=Prefix+"rational_actual_set";
        var empty=P(5,2032);
        Assert.Equal("لا يوجد",UaeG11Unit3SystemsQuestions.Solve(f,empty));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,empty,"لا يوجد"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,empty,"0"));
        var p=P(6,2032);var cells=UaeG11Unit3SystemsQuestions.Solve(f,p).Split(',');
        Assert.Contains("0",cells);
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",cells.Where(x=>x!="0"))));
    }
}
