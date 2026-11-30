using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.LessonContent;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedInverseTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:02:09";
    const string Prefix="uae.g11.unified.u02.l09.";
    static Dictionary<string,int> P(int mode,int op=0)=>new(){{"mode",mode},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData("inverse_relation",0,0,"-5,-2,6,0,14,3,8,7;-5,6,8,14;-2,0,3,7;1")]
    [InlineData("inverse_relation",1,0,"-5,-2,6,0,14,3,-5,7;-5,6,14;-2,0,3,7;0")]
    [InlineData("inverse_affine",0,0,"1/2,-3/2")]
    [InlineData("inverse_affine",1,1,"-5/2,-3/2")]
    [InlineData("inverse_branch",0,0,"4,1,1/2,-3/2;[3,∞);[4,∞)")]
    [InlineData("inverse_branch",1,1,"4,-1,-1/2,-3/2;(-∞,-3];(-∞,4]")]
    [InlineData("inverse_branch",2,0,"4,1/2,-3/2")]
    [InlineData("inverse_branch",3,0,"-1/2,11/2;[3,∞);(-∞,4]")]
    [InlineData("inverse_radical",0,0,"1/4,-3/2,25/4;[3,∞);[4,∞)")]
    [InlineData("inverse_radical",1,1,"4,-4;(0,∞);(-∞,4)")]
    [InlineData("inverse_rational",0,0,"4,2,3;(-∞,3)∪(3,∞);(-∞,4)∪(4,∞)")]
    [InlineData("inverse_profile",2,0,"0;[3,∞);ℝ")]
    [InlineData("inverse_profile",3,0,"1;(-∞,3];(-∞,4]")]
    [InlineData("inverse_profile",9,0,"0;[0,2];[-2,2]")]
    [InlineData("inverse_pair",0,0,"1")]
    [InlineData("inverse_pair",0,1,"0")]
    [InlineData("inverse_pair",4,0,"0")]
    [InlineData("inverse_context",0,0,"4")]
    [InlineData("inverse_context",1,0,"6")]
    [InlineData("inverse_context",2,0,"2")]
    [InlineData("inverse_context",3,0,"400")]
    [InlineData("inverse_context",4,0,"2")]
    [InlineData("inverse_context",5,0,"2")]
    [InlineData("inverse_composition",0,0,"1/8,7/8")]
    [InlineData("inverse_composition",1,0,"1/8,-7/8")]
    [InlineData("inverse_composition",2,0,"1/8,-7/8")]
    [InlineData("inverse_composition",3,0,"1/8,7/8")]
    [InlineData("inverse_composition",4,0,"1/8,1/4,-15/8")]
    [InlineData("inverse_piecewise",0,0,"1/2,5/2,1/6,8/3;(-∞,3]∪(8,∞);ℝ")]
    [InlineData("inverse_piecewise",1,0,"0;ℝ;ℝ")]
    [InlineData("inverse_parametric",0,0,"19,15")]
    [InlineData("inverse_parametric",1,0,"5,11")]
    [InlineData("inverse_parametric",2,0,"[5,∞);(-∞,11]")]
    [InlineData("inverse_parametric",3,0,"4,7")]
    [InlineData("inverse_parametric",4,0,"-8,-6,1")]
    public void IndependentlyComputedGoldens(string name,int mode,int op,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode,op),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode,op),"999999"));
    }
    [Fact]
    public void BranchAndDomainRejection()
    {
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"inverse_branch",P(0),"4,-1,1/2,-3/2;[3,∞);[4,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"inverse_rational",P(0),"4,2,3;ℝ;ℝ"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"inverse_affine",P(0),"1/0,-3/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"inverse_relation",P(1),"-5,-2,6,0,14,3,-5,7;-5,6,14;-2,0,3,7;1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"inverse_affine",P(0),"١/٢،−٣/٢"));
    }
    [Theory]
    [InlineData("inverse_relation")]
    [InlineData("inverse_profile")]
    [InlineData("inverse_affine")]
    [InlineData("inverse_branch")]
    [InlineData("inverse_radical")]
    [InlineData("inverse_rational")]
    [InlineData("inverse_pair")]
    [InlineData("inverse_context")]
    [InlineData("inverse_composition")]
    [InlineData("inverse_piecewise")]
    [InlineData("inverse_parametric")]
    public void FixedSeedsArabicAndExactVerification(string name)
    {
        var family=Prefix+name;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(int seed in Enumerable.Range(20261130,4))
        foreach(var q in engine.Generate(Code,Code,[family],ExactSkillQuestionDifficulty.Standard,12,seed,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"999999"));
            Assert.Contains(q.Prompt,c=>c>='\u0600'&&c<='\u06FF');
            Assert.DoesNotContain("Find ",q.Prompt);
            Assert.DoesNotContain("الإجابة:",q.Prompt);
        }
    }
}
