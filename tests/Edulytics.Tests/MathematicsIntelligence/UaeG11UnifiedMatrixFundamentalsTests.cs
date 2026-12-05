using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedMatrixFundamentalsTests
{
    const string Prefix="uae.g11.unified.u03.l05.";
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:03:05";
    private static Dictionary<string,int> P(int mode=0)=>new(){{"rows",2},{"cols",3},{"i",2},{"j",3},{"mode",mode},{"seed",7},{"a",2},{"b",3},{"c",4},{"x",2},{"y",-1},{"z",3}};
    [Fact]
    public void DimensionsAndEntryUseRowThenColumn()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_dimensions",P(),"2,3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_dimensions",P(),"3,2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_entry",P(),"−١٢"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_entry",P(),"6"));
    }
    [Fact]
    public void EqualityRequiresShapeAndEveryEntry()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_equality",P(),"1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_equality",P(1),"0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_equality",P(2),"0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_equality",P(2),"1"));
        var z=P(1);z["rows"]=1;z["cols"]=1;z["i"]=1;z["j"]=1;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_type",z,"1,1,1,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_type",z,"1,0,1,1"));
    }
    [Theory]
    [InlineData(0,"2,-1")]
    [InlineData(1,"2,-1,3")]
    [InlineData(2,"2,-1")]
    [InlineData(3,"2,-1,3")]
    public void CorrespondingExpressionsAreIndependentlyVerified(int mode,string answer)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_equality_variables",P(mode),answer));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_equality_variables",P(mode),mode is 0 or 2?"2,1":"2,-1,4"));
    }
    [Fact]
    public void CompleteRecordOrderTotalsAndRevenue()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_data_order",P(),"17,22,27,28,33,38"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_data_order",P(1),"28,33,38,17,22,27"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_data_order",P(1),"28,22,38,17,33,27"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_totals",P(),"66,99,45,55,65,165"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_totals",P(),"66,99,45,55,65,164"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_weighted_revenue",P(),"178,277,376,831"));
    }
    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)][InlineData(3)]
    public void IdentifiesTheOnlyFalseStatement(int mode)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_table_comparison",P(mode),(mode+1).ToString()));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"matrix_table_comparison",P(mode),((mode+1)%4+1).ToString()));
    }
    [Theory]
    [InlineData("matrix_dimensions")][InlineData("matrix_entry")][InlineData("matrix_type")][InlineData("matrix_equality")]
    [InlineData("matrix_equality_variables")][InlineData("matrix_data_order")][InlineData("matrix_totals")]
    [InlineData("matrix_weighted_revenue")][InlineData("matrix_table_comparison")]
    public void WrittenFixedSeedRoundTrip(string suffix)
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
