using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedPartialFractionsTests
{
    const string Prefix="uae.g11.unified.u03.l09.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:03:09";
    static Dictionary<string,int> P(int mode=0,int den=1,int seed=25)=>new(){{"seed",seed},{"mode",mode},{"den",den}};
    [Theory]
    [InlineData("decomposition")]
    [InlineData("parameter_coefficients")]
    [InlineData("graph_features")]
    [InlineData("end_behavior")]
    [InlineData("identity_check")]
    [InlineData("rectangular_system")]
    [InlineData("trig_simplify")]
    [InlineData("sine_model")]
    [InlineData("circle_standard")]
    [InlineData("rational_sum")]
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
    [InlineData(0,2)]
    [InlineData(3,5)]
    [InlineData(4,3)]
    [InlineData(5,4)]
    [InlineData(6,5)]
    [InlineData(11,8)]
    [InlineData(16,4)]
    [InlineData(17,4)]
    public void PolynomialRecombinationRejectsOmittedOrChangedCoefficient(int mode,int count)
    {
        string f=Prefix+"decomposition";var p=P(mode,3);
        string[] answer=UaeG11Unit3SystemsQuestions.Solve(f,p).Split(',');
        Assert.Equal(count,answer.Length);
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",answer)));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",answer.Skip(1))));
        answer[0]="1000";Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",answer)));
    }
    [Theory]
    [InlineData(0,"1")]
    [InlineData(1,"0")]
    public void IdentityRepairRequiresTruthValueAndAllCoefficients(int mode,string truth)
    {
        string f=Prefix+"identity_check";var p=P(mode);
        string[] answer=UaeG11Unit3SystemsQuestions.Solve(f,p).Split(',');
        Assert.Equal(truth,answer[0]);answer[0]=truth=="1"?"0":"1";
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,string.Join(",",answer)));
    }
    [Fact]
    public void ProperRationalEndBehaviorIsZero()
    {
        string f=Prefix+"end_behavior";var p=P(0);
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,"0"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"1"));
    }
}
