using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedPolynomialEquationsTests
{
    const string Prefix="uae.g11.unified.u04.l04.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:04:04";
    static Dictionary<string,int> P(int mode=0,int seed=29)=>new(){{"seed",seed},{"mode",mode},{"den",1}};
    [Theory]
    [InlineData("cube_factor")]
    [InlineData("grouping_factor")]
    [InlineData("quadratic_form")]
    [InlineData("quadratic_substitution")]
    [InlineData("cubic_complex")]
    [InlineData("identity")]
    [InlineData("physical_root")]
    [InlineData("factorability")]
    [InlineData("radical_substitution")]
    [InlineData("fraction_distance")]
    [InlineData("combined_factor")]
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
    [InlineData("quadratic_substitution")]
    [InlineData("cubic_complex")]
    [InlineData("radical_substitution")]
    [InlineData("fraction_distance")]
    public void ArabicAndWesternDigitsRepresentTheSameExactAnswer(string suffix)
    {
        string f=Prefix+suffix;var p=P(3,2029);
        string answer=UaeG11Unit3SystemsQuestions.Solve(f,p);
        string arabic=new(answer.Select(c=>c is >= '0' and <= '9'?(char)('٠'+c-'0'):c).ToArray());
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,answer));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,arabic));
    }
    [Theory]
    [InlineData("cube_factor")]
    [InlineData("grouping_factor")]
    [InlineData("combined_factor")]
    [InlineData("quadratic_substitution")]
    [InlineData("cubic_complex")]
    public void ChangedOrIncompleteFactorRootIdentityIsRejected(string suffix)
    {
        string f=Prefix+suffix;var p=P(9,9029);
        string answer=UaeG11Unit3SystemsQuestions.Solve(f,p);
        var cells=answer.Split(',');
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",cells.Skip(1))));
        cells[^1]="999999";
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",cells)));
    }
    [Fact]
    public void ExactFractionGoldenCase()
    {
        // mode 0: |k-1/8|=1/2, k>0 => 5/8; negative -3/8 is extraneous.
        string f=Prefix+"fraction_distance";var p=P(0,29);
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,"5/8"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,"0.625"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"-3/8"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"3/8"));
    }
}
