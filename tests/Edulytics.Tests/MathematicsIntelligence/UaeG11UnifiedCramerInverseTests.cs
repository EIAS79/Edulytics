using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedCramerInverseTests
{
    const string Prefix="uae.g11.unified.u03.l08.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:03:08";
    static Dictionary<string,int> P(int mode=0,int den=1,int seed=0)=>new(){{"seed",seed},{"mode",mode},{"den",den}};
    [Theory]
    [InlineData("inverse_system_2")]
    [InlineData("inverse_system_3")]
    [InlineData("cramer_system_2")]
    [InlineData("cramer_system_3")]
    [InlineData("singular_parameter")]
    [InlineData("singular_classification")]
    [InlineData("contextual_system")]
    [InlineData("matrix_left_solve")]
    [InlineData("symbolic_inverse_exponents")]
    [InlineData("symbolic_inverse_rational")]
    [InlineData("complex_inverse")]
    [InlineData("symbolic_isolation")]
    [InlineData("cubic_interpolation")]
    [InlineData("matrix_lab_encode")]
    [InlineData("matrix_lab_decode")]
    [InlineData("angle_sector_check")]
    [InlineData("sector_perimeter")]
    [InlineData("stellar_comparison")]
    [InlineData("solution_augmented_2")]
    public void WrittenGenerationAndVerificationCases(string suffix)
    {
        string family=Prefix+suffix;
        Assert.True(UaeG11Unit3SystemsQuestions.Supports(family));
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,8,20261201,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"not-an-answer"));
        }
        foreach(int den in new[]{1,2,3})
        foreach(int mode in Enumerable.Range(0,12))
        {
            var p=P(mode,den,37+mode);
            string expected=UaeG11Unit3SystemsQuestions.Solve(family,p);
            Assert.True(UaeG11Unit3SystemsQuestions.Verify(family,p,expected));
            Assert.False(UaeG11Unit3SystemsQuestions.Verify(family,p,"not-an-answer"));
            var malformed=P(mode,den,37+mode);malformed["den"]=0;
            Assert.False(UaeG11Unit3SystemsQuestions.Verify(family,malformed,expected));
            malformed=P(mode,den,37+mode);malformed["extra"]=1;
            Assert.False(UaeG11Unit3SystemsQuestions.Verify(family,malformed,expected));
        }
    }
    [Theory]
    [InlineData(0,0)]
    [InlineData(1,1)]
    [InlineData(2,2)]
    [InlineData(3,0)]
    [InlineData(4,1)]
    [InlineData(5,2)]
    public void SingularClassificationDistinguishesZeroDeterminantCases(int mode,int expectedClass)
    {
        string family=Prefix+"singular_classification";var p=P(mode,1,123);
        string solution=UaeG11Unit3SystemsQuestions.Solve(family,p);
        string[] fields=solution.Split(',');
        Assert.Equal(expectedClass.ToString(),fields[1]);
        if(expectedClass!=1)Assert.Equal("0",fields[0]);
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(family,p,fields[0]+","+((expectedClass+1)%3)));
    }
    [Fact]
    public void SymbolicIsolationAcceptsOnlyCommonNonzeroScaling()
    {
        string f=Prefix+"symbolic_isolation";var p=P(0,1,88);
        var v=UaeG11Unit3SystemsQuestions.Solve(f,p).Split(',').Select(int.Parse).ToArray();
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",v.Select(x=>-2*x))));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"0,0,0,0,0,0"));
        v[0]++;Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",v)));
    }
    [Fact]
    public void SectorPerimeterUsesBothRadiiAndArc()
    {
        string f=Prefix+"sector_perimeter";var p=P(1,1,77);
        string[] fields=UaeG11Unit3SystemsQuestions.Solve(f,p).Split(',');
        int r=int.Parse(fields[0]);
        Assert.Equal((2*r).ToString(),fields[1]);
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,$"{r},{2*r},{r}/2"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,$"{r},0,{r}/2"));
    }
    [Fact]
    public void MatrixLabRecoversOriginalMessageAndRejectsChangedMessage()
    {
        string f=Prefix+"matrix_lab_decode";var p=P(0);
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,"MATH CLUB"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,"math club"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"MATH CLASS"));
    }
}
