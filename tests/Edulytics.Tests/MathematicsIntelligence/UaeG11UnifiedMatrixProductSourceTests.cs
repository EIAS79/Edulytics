using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedMatrixProductSourceTests
{
    const string Prefix="uae.g11.unified.u03.l07.";
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:03:07";
    static Dictionary<string,int> P(int seed=0,int mode=0)=>new(){{"m",2},{"k",2},{"p",1},{"n",2},{"seed",seed},{"den",2},{"mode",mode}};
    [Fact]
    public void PowerZeroAndRotationAndPolygonGoldenCases()
    {
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_power",P(),"1,0,0,1"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_power",P(7,1),"0,1,-1,0"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_power",P(7,1),"0,-1,1,0"));
        // Unscaled quadrilateral (0,0),(4,0),(5,3),(1,4): area 14.5; translation preserves it.
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_polygon_area",P(),"29/2"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_polygon_area",P(),"-29/2"));
    }
    [Fact]
    public void MissingSourceMechanicsGoldenCases()
    {
        var p=P();p["m"]=1;p["n"]=1;
        // Seed zero produces price 240, 10% discount, and tax 6.25%.
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_discount_tax",p,"216,229.5,13.5"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_discount_tax",p,"216,229.5,13.4"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_product_unknown",P(),"-5,-5"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_product_unknown",P(),"-5,5"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_expression",P(mode:1),"غير معرف"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_expression",P(mode:1),"0,0,0,0"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_inverse_pair",P(),"1"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_inverse_pair",P(mode:1),"0"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_inverse_pair",P(mode:1),"1"));
    }
    [Fact]
    public void RectangularSymbolicAndCumulativeReviewGoldenCases()
    {
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_symbolic_product",P(mode:1),"غير معرف"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_symbolic_product",P(mode:1),"0,0"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"review_linear_regression",P(),"80,5,110"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"review_linear_regression",P(),"81,5,111"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"review_exponential_regression",P(),"20,2,320"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"review_exponential_regression",P(),"20,2,160"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"review_missing_mean",P(),"5"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"review_midpoint",P(),"-11/2,-13/2"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"review_multiset_permutation",P(),"360"));
    }
    [Theory]
    [InlineData("review_linear_regression")][InlineData("review_exponential_regression")]
    [InlineData("review_missing_mean")][InlineData("review_midpoint")][InlineData("review_multiset_permutation")]
    [InlineData("matrix_discount_tax")][InlineData("matrix_weighted_comparison")]
    [InlineData("matrix_product_unknown")][InlineData("matrix_expression")][InlineData("matrix_inverse_pair")]
    [InlineData("matrix_power")][InlineData("matrix_equation_exact")][InlineData("matrix_polygon_area")]
    [InlineData("matrix_contextual_product")][InlineData("matrix_symbolic_product")]
    public void WrittenDeterministicGenerationAndWrongAnswer(string suffix)
    {
        string family=Prefix+suffix;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Code,Code,[family],ExactSkillQuestionDifficulty.Standard,8,20261201,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"not-an-answer"));
        }
        var rng=new Random(20261201);
        for(int i=0;i<32;i++)
        {
            var q=UaeG11Unit3SystemsQuestions.Build(family,rng);
            Assert.True(UaeG11Unit3SystemsQuestions.Verify(family,q.Parameters,q.Solution));
            Assert.False(UaeG11Unit3SystemsQuestions.Verify(family,q.Parameters,"999999999"));
        }
    }
}
