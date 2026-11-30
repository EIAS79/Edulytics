using Edulytics.Services.Mathematics;
using Edulytics.Core.Mathematics.Practice;
namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedRowOperationsTests
{
    const string Prefix="uae.g11.unified.u03.l04.";
    private static Dictionary<string,int> P(int mode)=>new(){{"a",2},{"b",-1},{"c",3},{"x",2},{"y",-1},{"z",4},{"k",2},{"mode",mode}};
    [Theory]
    [InlineData(0,"0")]
    [InlineData(1,"1")]
    [InlineData(2,"2")]
    public void IndependentRankClassifiesSystem(int mode,string answer)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_classification",P(mode),answer));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_classification",P(mode),((mode+1)%3).ToString()));
    }
    [Fact]
    public void ExactSolutionAndFreeParameter()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_solution",P(1),"2,-1,4"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_solution",P(1),"٢،−١،٤"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_solution",P(1),"2,-1,3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"free_parameter_solution",P(2),"-26,7,11,-3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"free_parameter_solution",P(2),"-26,7,11,3"));
    }
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void EchelonAndElementaryRowOperations(int mode)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"echelon_form",P(mode),mode.ToString()));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"echelon_form",P(mode),((mode+1)%3).ToString()));
        string answer=mode==0?"1,2,-1,-4":mode==1?"4,10,2,6":"4,9,-1,-5";
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"row_operation",P(mode),answer));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"row_operation",P(mode),"0,0,0,0"));
    }
    [Fact]
    public void AugmentedMatrixAndMalformedResponse()
    {
        var p=P(1);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"augmented_matrix",p,"1,2,-1,-4,2,5,1,3,-1,0,8,30"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"augmented_matrix",p,"1,2,-1,-4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_solution",p,"2/0,-1,4"));
    }
}
