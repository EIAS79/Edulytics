using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedPolynomialGraphsTests
{
    const string Prefix="uae.g11.unified.u04.l03.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:04:03";
    static Dictionary<string,int> P(int mode=0,int seed=28)=>new(){{"seed",seed},{"mode",mode},{"den",1}};
    [Theory]
    [InlineData("graph_analysis")]
    [InlineData("root_multiplicity")]
    [InlineData("regression")]
    [InlineData("construct_polynomial")]
    [InlineData("power_transform")]
    [InlineData("degree_leading")]
    [InlineData("turning_points")]
    [InlineData("root_location")]
    [InlineData("graphical_equation")]
    [InlineData("ratio_end")]
    [InlineData("interval_comparison")]
    [InlineData("review_five_number")]
    [InlineData("review_stddev")]
    [InlineData("log_regression")]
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
            p["den"]=0;Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,answer));
        }
    }
    [Theory]
    [InlineData("root_multiplicity")]
    [InlineData("graph_analysis")]
    [InlineData("regression")]
    [InlineData("log_regression")]
    public void RejectsWrongOrIncompleteExactIdentity(string suffix)
    {
        string f=Prefix+suffix;var p=P(3);
        var answer=UaeG11Unit3SystemsQuestions.Solve(f,p).Split(',');
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",answer.Skip(1))));
        answer[0]="999999";
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",answer)));
    }

    [Theory]
    [InlineData("root_location")]
    [InlineData("graphical_equation")]
    public void SourceGraphEstimatesRejectInvalidBracketsAndRounding(string suffix)
    {
        string f=Prefix+suffix;
        foreach(int mode in Enumerable.Range(0,21))
        {
            var p=P(mode,9028);
            var expected=UaeG11Unit3SystemsQuestions.Solve(f,p);
            Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,expected));
            var cells=expected.Split(',');
            Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",cells.Skip(1))));
            cells[0]="999";
            Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",cells)));
        }
    }
}
