using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.LessonContent;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedInequalityGraphTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:02:10";
    const string Prefix="uae.g11.unified.u02.l10.";
    static Dictionary<string,int> P(int mode,int op=0)=>new(){{"mode",mode},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData("linear_boundary",0,0,"-2/3,4/3,0,-1,1")]
    [InlineData("linear_boundary",1,3,"2/3,-4/3,1,-1,0")]
    [InlineData("linear_boundary",2,2,"2/3,-4/3,0,1,0")]
    [InlineData("linear_boundary",3,1,"0,4,1,-1,1")]
    [InlineData("linear_boundary",4,2,"0,4,0,-1,0")]
    [InlineData("linear_boundary",5,0,"-4/9,4/9,0,-1,0")]
    [InlineData("absolute_boundary",0,2,"0,-5,-2,2,0,1,0")]
    [InlineData("absolute_boundary",1,1,"-4/3,-5/2,-3,3,1,-1,1")]
    [InlineData("absolute_boundary",2,3,"4/3,5/2,3,-3,1,-1,1")]
    [InlineData("absolute_boundary",3,0,"4/3,-5,6,-6,0,-1,0")]
    [InlineData("absolute_boundary",4,2,"-4/3,-5,-6,6,0,1,0")]
    [InlineData("absolute_boundary",5,1,"4/3,5/2,-3,3,1,1,0")]
    [InlineData("absolute_regions",0,2,"0,0,1,3")]
    [InlineData("absolute_regions",0,3,"0,1,1,3")]
    [InlineData("absolute_regions",1,1,"1,1,0,2")]
    [InlineData("absolute_regions",2,3,"1,1,1,1")]
    [InlineData("absolute_regions",2,0,"0,0,0,0")]
    [InlineData("absolute_regions",3,2,"0,0,1,5")]
    [InlineData("absolute_regions",4,2,"1,0,1,6")]
    [InlineData("piecewise_membership",0,3,"-1,0,2,1,1,1")]
    [InlineData("piecewise_membership",0,2,"-1,0,2,0,0,0")]
    [InlineData("piecewise_membership",1,1,"-1,0,3,1,1,1")]
    [InlineData("piecewise_membership",2,3,"4,3,5,1,1,1")]
    [InlineData("piecewise_membership",3,2,"0,0,1,0,0,0")]
    [InlineData("piecewise_membership",3,3,"0,0,1,1,1,1")]
    [InlineData("constraint_model",0,0,"2,3,29,1,7")]
    [InlineData("constraint_model",0,1,"2,3,17,0,3")]
    [InlineData("constraint_model",2,0,"2,3,29,0,7")]
    [InlineData("constraint_model",3,1,"2,3,17,1,3")]
    [InlineData("absolute_regions",3,1,"1,1,0,4")]
    [InlineData("absolute_regions",3,3,"1,1,1,1")]
    [InlineData("absolute_regions",4,0,"0,0,0,7")]
    public void IndependentlyComputedGoldens(string name,int mode,int op,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode,op),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode,op),"999999"));
    }
    [Fact]
    public void BoundariesAndSide()
    {
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_boundary",P(1,3),"2/3,-4/3,1,1,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_boundary",P(3,1),"0,4,0,-1,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"absolute_regions",P(0,2),"0,1,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"piecewise_membership",P(0,2),"-1,0,2,1,1,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"constraint_model",P(0,0),"2,3,29,1,8"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_boundary",P(0),"1/0,4/3,0,-1,1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_boundary",P(0),"−٢/٣،٤/٣،٠،−١،١"));
    }
    [Theory]
    [InlineData("linear_boundary")]
    [InlineData("absolute_boundary")]
    [InlineData("absolute_regions")]
    [InlineData("piecewise_membership")]
    [InlineData("constraint_model")]
    public void FixedSeedsArabicAndIndependentVerification(string name)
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
