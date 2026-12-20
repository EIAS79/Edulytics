using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedMatrixOperationsTests
{
    const string Prefix="uae.g11.unified.u03.l06.";
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:03:06";
    static Dictionary<string,int> P(int other=2,int k=2)=>new(){{"rows",1},{"cols",2},{"other",other},{"seed",1},{"k",k},{"l",-1},{"den",2},{"rate",20}};
    [Fact]
    public void FullMatrixUsesEveryCorrespondingEntryAndExactFractions()
    {
        // A=[-19,-8], B=[-5,6]; (2A-B)/2=[-33/2,-22/2].
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_linear_combination",P(),"-33/2,-11"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_linear_combination",P(),"−١٦.٥,−١١"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_linear_combination",P(),"-11,-33/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_linear_combination",P(),"-33/2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_linear_combination",P(3),"undefined"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_linear_combination",P(3),"-33/2,-11"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_scalar_full",P(k:0),"0,0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_operation_defined",P(3),"0,0,0"));
    }
    [Fact]
    public void EquationSymbolicAndPercentHaveIndependentGoldenValues()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_equation",P(),"9,20"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_equation",P(),"9,19"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_symbolic_coefficients",P(),"-38,-10,-16,12"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_percentage_change",P(),"3.48,2.16,0.58,0.36"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_percentage_change",P(),"3.48,2.16,0.58,0.35"));
    }
    [Fact]
    public void ThreeMatricesAndMultivariateCoefficients()
    {
        var p=P();p["rate"]=21;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_linear_combination",p,"-315/2,189"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_linear_combination",p,"-315/2,188"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_symbolic_coefficients",p,"-33,-19,37,-22,-8,48"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_symbolic_coefficients",p,"-33,-19,37,-22,-8,47"));
    }
    [Theory]
    [InlineData("matrix_linear_combination")][InlineData("matrix_scalar_full")][InlineData("matrix_equation")]
    [InlineData("matrix_symbolic_coefficients")][InlineData("matrix_percentage_change")][InlineData("matrix_operation_defined")]
    public void WrittenFixedSeeds(string suffix)
    {
        string family=Prefix+suffix;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(int seed in new[]{20261130,20261201,20261202})
            foreach(var q in engine.Generate(Code,Code,[family],ExactSkillQuestionDifficulty.Standard,8,seed,[]))
            {
                Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"999999999"));
                Assert.Contains(q.Prompt,ch=>ch>='\u0600'&&ch<='\u06ff');
            }
    }
}
