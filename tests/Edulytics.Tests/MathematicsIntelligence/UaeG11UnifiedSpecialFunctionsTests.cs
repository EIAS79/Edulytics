using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedSpecialFunctionsTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:02:05";
    const string Prefix="uae.g11.unified.u02.l05.";
    static Dictionary<string,int> P(int mode,int op=0)=>new(){{"mode",mode},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData("piecewise_domain_range",0,0,"ℝ;(-∞,-16]∪(-10,20)")]
    [InlineData("piecewise_domain_range",1,0,"(-∞,-2]∪(0,∞);(5,9]∪[6,∞)")]
    [InlineData("piecewise_domain_range",2,0,"(-∞,4]∪(6,∞);(-∞,-6]∪[5,5]")]
    [InlineData("piecewise_domain_range",3,0,"(-∞,-4)∪[-2,4]∪(6,∞);[-16,∞)")]
    [InlineData("piecewise_domain_range",4,0,"ℝ;(-∞,-3]∪[1,6]")]
    [InlineData("piecewise_domain_range",5,0,"ℝ;(-∞,-2)∪[0,∞)")]
    [InlineData("piecewise_rule",0,0,"3,5;(-∞,-2);-1,6;[-2,4];0,8;(4,∞)")]
    [InlineData("piecewise_rule",1,0,"-1/2,-3/2;(-∞,-2];0,5;(-2,4);6,8;[4,∞)")]
    [InlineData("piecewise_rule",2,0,"3,5;(-∞,-2);-1,6;[-2,4);-1,8;[4,∞)")]
    [InlineData("piecewise_rule",3,0,"0,-8;(-∞,-4];1/4,5/4;[-2,4];3,6;(6,∞)")]
    [InlineData("floor_profile",0,0,"-8,2,0")]
    [InlineData("floor_profile",1,0,"-5,1,0")]
    // At x=-5/6: floor(3x+4)-5=-4; 2floor(x/2+4)=6.
    // The corresponding ranges are Z and 2Z; both have residue zero.
    [InlineData("floor_profile",2,0,"-4,1,0")]
    [InlineData("floor_profile",3,0,"6,2,0")]
    // |floor(x/2)|=1 and |floor(3x)|=3 at x=-5/6.
    // Both ranges have minimum zero and consecutive difference one.
    [InlineData("absolute_floor",0,0,"1,0,1")]
    [InlineData("absolute_floor",1,0,"3,0,1")]
    [InlineData("absolute_profile",0,0,"0,5;-6,6;[5,∞)")]
    [InlineData("absolute_profile",1,0,"-4/3,5;-6,6;[5,∞)")]
    [InlineData("absolute_profile",2,0,"-4/3,5;6,-6;(-∞,5]")]
    [InlineData("absolute_profile",3,0,"-8,5;1,-1;(-∞,5]")]
    [InlineData("absolute_rule",0,0,"1,0,5")]
    [InlineData("absolute_rule",1,1,"-2,-4,-5")]
    [InlineData("step_context",0,0,"65")]
    [InlineData("step_context",1,0,"8")]
    [InlineData("step_context",2,1,"5")]
    [InlineData("step_context",3,0,"2")]
    [InlineData("step_context",3,1,"5")]
    [InlineData("step_context",3,2,"9")]
    [InlineData("step_context",3,3,"14")]
    [InlineData("step_context",4,0,"2,0,1,20,34")]
    [InlineData("step_context",4,1,"2,0,1,20,43")]
    [InlineData("step_context",5,0,"25;3;[0,∞)")]
    [InlineData("absolute_relation",0,0,"[0,∞);ℝ;0")]
    [InlineData("absolute_relation",1,0,"(-∞,-7]∪[1,∞);ℝ;0")]
    public void OriginalSourceGoldens(string family,int mode,int op,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+family,P(mode,op),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+family,P(mode,op),"999999"));
    }
    [Theory]
    [InlineData("floor_profile",2,"-8,2,0")]
    [InlineData("floor_profile",3,"-5,1,0")]
    [InlineData("absolute_floor",0,"-4,1,0")]
    [InlineData("absolute_floor",1,"6,2,0")]
    public void RejectsMathematicallyIncorrectLegacyGoldens(string family,int mode,string incorrect)
    {
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+family,P(mode),incorrect));
    }
    [Fact]
    public void BoundariesAndArabicDigits()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"absolute_floor",P(0),"١،٠،١"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"absolute_floor",P(0),"0,0,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"absolute_profile",P(2),"-4/3,5;6,-6;(-∞,5)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"piecewise_rule",P(0),"3,5;(-∞,-2];-1,6;[-2,4];0,8;(4,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"absolute_relation",P(0),"[0,∞);ℝ;1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"step_context",P(3,2),"14"));
        var invalid=P(0);invalid["op"]=99;
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"floor_profile",invalid,"-8,2,0"));
    }
    [Theory]
    [InlineData("piecewise_domain_range")]
    [InlineData("piecewise_rule")]
    [InlineData("floor_profile")]
    [InlineData("absolute_profile")]
    [InlineData("absolute_rule")]
    [InlineData("absolute_floor")]
    [InlineData("step_context")]
    [InlineData("absolute_relation")]
    public void ArabicFixedSeedsAndRenderer(string name)
    {
        string family=Prefix+name;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(int seed in Enumerable.Range(20261129,4))
        foreach(var q in engine.Generate(Code,Code,[family],ExactSkillQuestionDifficulty.Standard,12,seed,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"999999"));
            Assert.Contains(q.Prompt,ch=>ch is >= '\u0600' and <= '\u06ff');
            Assert.False(q.Parameters.ContainsKey("answer"));
        }
    }
    [Fact]
    public void ExactIdentityAndVisualAlignment()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Code));
        Assert.Null(RichLessonContentV2Registry.Find(Code,"en"));
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:02:05","ar"));
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        Assert.Equal("الدوال الخاصة",rich.Title);
        Assert.Contains(rich.Visuals,v=>v.PrimaryLabel=="unit2-function-graph-v1"&&v.Rows.Any(r=>r.Cells[0]=="open")&&v.Rows.Any(r=>r.Cells[0]=="closed"));
        Assert.Contains(rich.WorkedExamples,v=>v.Title.EndsWith("Q37")&&v.Answer.Contains("التعريف المتداخل"));
        Assert.Contains(rich.WorkedExamples,v=>v.Title.EndsWith("COOLDOWN"));
    }
}
