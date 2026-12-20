using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.LessonContent;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedCompositionTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:02:08";
    const string Prefix="uae.g11.unified.u02.l08.";
    static Dictionary<string,int> P(int mode,int op=0)=>new(){{"mode",mode},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData("operation_coefficients",0,0,"3,-8,10")]
    [InlineData("operation_coefficients",1,0,"1,2,-2")]
    [InlineData("operation_coefficients",2,0,"2,-13,31,-38,24")]
    [InlineData("operation_domain",0,0,"[2,∞)")]
    [InlineData("operation_domain",0,3,"[2,5)∪(5,∞)")]
    [InlineData("operation_domain",1,3,"[-2,3)")]
    [InlineData("operation_domain",2,3,"(-∞,2)∪(2,∞)")]
    [InlineData("operation_domain",3,0,"(-∞,-3)∪(-3,2)∪(2,∞)")]
    [InlineData("operation_domain",4,3,"(5,∞)")]
    [InlineData("operation_domain",5,3,"(-4,4)")]
    [InlineData("operation_domain",6,3,"[-2,7)∪(7,∞)")]
    [InlineData("operation_domain",7,3,"(0,∞)")]
    [InlineData("composition_coefficients",0,0,"10,15")]
    [InlineData("composition_coefficients",0,1,"-10,21")]
    [InlineData("composition_coefficients",1,0,"50,105,58")]
    [InlineData("composition_evaluation",0,0,"10")]
    [InlineData("composition_evaluation",1,0,"2")]
    [InlineData("composition_evaluation",2,0,"24")]
    [InlineData("composition_evaluation",3,0,"-2/3")]
    [InlineData("composition_evaluation",4,0,"24")]
    [InlineData("composition_evaluation",5,0,"24")]
    [InlineData("composition_evaluation",6,0,"3744")]
    [InlineData("composition_evaluation",7,0,"32")]
    [InlineData("composition_domain",0,0,"(-∞,-3]∪[3,∞)")]
    [InlineData("composition_domain",1,0,"(-∞,-3)∪(-3,3)∪(3,∞)")]
    [InlineData("composition_domain",2,0,"[3,∞)")]
    [InlineData("composition_domain",3,0,"[3,19)∪(19,∞)")]
    [InlineData("composition_domain",4,0,"(3,∞)")]
    [InlineData("composition_domain",5,0,"(0,4)∪(4,∞)")]
    [InlineData("composition_domain",6,0,"(-∞,4)∪(4,7)∪(7,∞)")]
    [InlineData("composition_domain",7,0,"[-2,2]")]
    [InlineData("composition_domain",7,1,"[0,4]")]
    [InlineData("finite_composition",0,0,"-5,34,26,-5,34,26,48,48;-5,26,34,48;-5,26,34,48")]
    [InlineData("finite_composition",1,0,"-2,3,0,-2,3,0,7,7;-2,0,3,7;-2,0,3,7")]
    [InlineData("composition_context",0,0,"980,986")]
    [InlineData("composition_context",1,0,"80")]
    [InlineData("composition_context",2,0,"8.243216")]
    [InlineData("composition_context",3,0,"450,1000")]
    [InlineData("composition_context",4,0,"16,20,6,506")]
    [InlineData("recover_function",0,0,"2,-3,4")]
    [InlineData("recover_function",1,0,"2,-3,4")]
    [InlineData("recover_function",2,0,"2,-3,4")]
    [InlineData("recover_function",3,0,"2,-3,4")]
    [InlineData("recover_function",4,0,"2,-3,4")]
    [InlineData("recover_function",5,0,"2,3")]
    [InlineData("recover_function",6,0,"1,8,16")]
    [InlineData("composition_range",0,0,"ℝ")]
    [InlineData("composition_range",1,0,"[3,∞)")]
    [InlineData("composition_range",2,0,"(-∞,-5]")]
    [InlineData("composition_range",3,0,"[3,∞)")]
    [InlineData("composition_range",4,0,"[13,∞)")]
    [InlineData("composition_range",5,0,"[0,∞)")]
    [InlineData("operation_range",0,0,"[-3,∞)")]
    [InlineData("operation_range",1,0,"(-∞,11]")]
    [InlineData("operation_range",2,0,"[-4,∞)")]
    [InlineData("operation_range",3,0,"(-∞,1)∪(1,∞)")]
    [InlineData("operation_range",4,0,"(-∞,0]∪[8,∞)")]
    [InlineData("operation_range",5,0,"(-∞,5)∪(5,∞)")]
    [InlineData("operation_range",6,0,"[-9,∞)")]
    [InlineData("operation_range",7,0,"(-∞,-2/9]∪(1,∞)")]
    [InlineData("quotient_rule",0,0,"1,3;1;(-∞,2)∪(2,∞)")]
    [InlineData("quotient_rule",1,0,"2,3;1,-4;(-∞,4)∪(4,∞)")]
    [InlineData("quotient_rule",2,0,"1,0,2;1,-3;(-∞,3)∪(3,∞)")]
    [InlineData("quotient_rule",3,0,"1,3;1;(-∞,-2)∪(-2,2)∪(2,∞)")]
    [InlineData("quotient_rule",4,0,"1,0,2;1,0,-9;(-∞,-3)∪(-3,3)∪(3,∞)")]
    [InlineData("quotient_rule",5,0,"1,-2;1;(-∞,-3)∪(-3,∞)")]
    [InlineData("finite_composition",0,2,"∅;∅;∅")]
    [InlineData("finite_composition",1,3,"∅;∅;∅")]
    public void IndependentlyComputedGoldens(string name,int mode,int op,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode,op),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode,op),"999999"));
    }
    [Fact]
    public void BoundariesAndWrongOrder()
    {
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"quotient_rule",P(0),"1,3;1;ℝ"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"operation_range",P(7),"(-∞,-2/9)∪[1,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"finite_composition",P(0,2),"0,0;0;0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"operation_domain",P(2,3),"ℝ"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"operation_domain",P(1,3),"[-2,3]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"composition_domain",P(2),"ℝ"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"composition_domain",P(6),"(-∞,7)∪(7,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"composition_domain",P(5),"[0,4)∪(4,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"composition_range",P(3),"(3,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"composition_coefficients",P(0),"10,21"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"operation_coefficients",P(0),"3,-8,10/0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"composition_evaluation",P(8),"0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"operation_coefficients",P(0),"٣،−٨،١٠"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"composition_domain",P(0),"(-∞،−٣]∪[٣،∞)"));
    }
    [Theory]
    [InlineData("operation_coefficients")]
    [InlineData("operation_domain")]
    [InlineData("composition_coefficients")]
    [InlineData("composition_evaluation")]
    [InlineData("composition_domain")]
    [InlineData("finite_composition")]
    [InlineData("composition_context")]
    [InlineData("recover_function")]
    [InlineData("composition_range")]
    [InlineData("operation_range")]
    [InlineData("quotient_rule")]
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
            // Do not mistake values shared with an operand for answer leaks.
            Assert.DoesNotContain("الإجابة:",q.Prompt);
        }
    }
}
