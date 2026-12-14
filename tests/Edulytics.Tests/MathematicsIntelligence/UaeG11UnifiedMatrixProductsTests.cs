using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedMatrixProductsTests
{
    const string Prefix="uae.g11.unified.u03.l07.";
    static Dictionary<string,int> P(int mode=0,int other=2)=>new(){{"m",1},{"k",2},{"p",other},{"n",1},{"seed",0},{"den",2},{"mode",mode}};
    [Fact]
    public void DimensionsAndExactDotProduct()
    {
        // A=[-9,-4]/2; B=[4; -8]/2. AB=-1.
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_product_full",P(),"-1"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_product_full",P(),"−١"));
        var large=P();large["m"]=6;large["k"]=5;large["p"]=5;large["n"]=8;
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_product_dimensions",large,"٦,٨"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_product_dimensions",large,"8,6"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_product_full",large,"0"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_product_full",P(),"1"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_product_dimensions",P(),"1,1"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_product_dimensions",P(other:3),"غير معرف"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_product_full",P(other:3),"undefined"));
    }
    [Fact]
    public void ExactDeterminantAndInverseIncludingSingular()
    {
        // A=[-2,3;5,2]/2; det=-19/4.
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_determinant",P(),"-19/4"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_inverse",P(),"-4/19,6/19,10/19,4/19"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_inverse",P(),"-4/19,10/19,6/19,4/19"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_inverse",P(mode:2),"undefined"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"matrix_determinant",P(mode:3),"0"));
    }
    [Theory]
    [InlineData("matrix_product_full")][InlineData("matrix_product_dimensions")][InlineData("matrix_determinant")]
    [InlineData("matrix_inverse")][InlineData("matrix_triangle_area")]
    public void WrittenGenerationCases(string suffix)
    {
        var family=Prefix+suffix;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate("PED:UAE-MOE-MATH:L11:UNIFIED:03:07","PED:UAE-MOE-MATH:L11:UNIFIED:03:07",[family],ExactSkillQuestionDifficulty.Standard,8,20261201,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"not-an-answer"));
        }
        Assert.True(UaeG11Unit3SystemsQuestions.Supports(family));
        var rng=new Random(20261201);
        for(int i=0;i<32;i++)
        {
            var q=UaeG11Unit3SystemsQuestions.Build(family,rng);
            Assert.True(UaeG11Unit3SystemsQuestions.Verify(family,q.Parameters,q.Solution));
            Assert.False(UaeG11Unit3SystemsQuestions.Verify(family,q.Parameters,"not-an-answer"));
        }
    }
}
