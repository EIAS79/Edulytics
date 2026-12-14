using Edulytics.Core.Curriculum;
using Edulytics.Services.LessonContent;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedGraphAnalysisTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:02:06";
    const string Prefix="uae.g11.unified.u02.l06.";
    static Dictionary<string,int> P(int mode,int op=0)=>new(){{"mode",mode},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData("graph_value",0,0,"80,74,72")]
    [InlineData("graph_value",1,0,"-93,3,78")]
    [InlineData("graph_value",2,0,"5,2,6")]
    [InlineData("graph_value",3,0,"-3,6,11")]
    [InlineData("graph_value",4,0,"5/3,-7,غيرمعرفة")]
    [InlineData("graph_value",5,0,"-5/9,0,غيرمعرفة")]
    [InlineData("graph_value",6,0,"0,غيرمعرفة,4")]
    [InlineData("graph_value",7,0,"غيرمعرفة,1,3")]
    [InlineData("graph_domain_range",0,0,"ℝ;[2,∞)")]
    [InlineData("graph_domain_range",1,0,"ℝ;[-3,∞)")]
    [InlineData("graph_domain_range",2,0,"(-2,4];(-3,5]")]
    [InlineData("graph_domain_range",3,0,"(-∞,-3)∪(-3,0)∪(0,2)∪(2,∞)")]
    [InlineData("graph_domain_range",4,0,"[-2,0)∪[5,∞);[3,3]∪[9,∞)")]
    [InlineData("graph_domain_range",5,0,"(-∞,-2]∪[0,3);(-∞,-2]∪[0,3)")]
    [InlineData("graph_domain_range",6,0,"[-2,2);[0,2]")]
    [InlineData("graph_domain_range",7,0,"[-3,-3]∪(2,∞);(-∞,-2)∪[4,4]")]
    [InlineData("graph_zeros",0,0,"لايوجد;2")]
    [InlineData("graph_zeros",1,0,"0;-3,0,2")]
    [InlineData("graph_zeros",2,0,"0;0")]
    [InlineData("graph_zeros",3,0,"4;2")]
    [InlineData("graph_zeros",4,0,"-12;-4,3/2")]
    [InlineData("graph_zeros",5,0,"8;-2")]
    [InlineData("graph_zeros",6,0,"2/3;لايوجد")]
    [InlineData("graph_zeros",7,0,"لايوجد;-2,3")]
    [InlineData("graph_zeros",8,0,"-6;21")]
    [InlineData("graph_zeros",9,0,"لايوجد;3/2")]
    [InlineData("graph_zeros",10,0,"-1;-1,5")]
    [InlineData("graph_zeros",4,1,"3/2,-4")]
    [InlineData("graph_zeros",6,2,"2/3")]
    [InlineData("relation_symmetry",0,0,"1,1,1")]
    [InlineData("relation_symmetry",1,0,"1,0,0")]
    [InlineData("relation_symmetry",2,0,"0,0,1")]
    [InlineData("relation_symmetry",3,0,"0,0,0")]
    [InlineData("relation_symmetry",4,0,"0,1,0")]
    [InlineData("relation_symmetry",5,0,"0,1,0")]
    [InlineData("function_parity",0,0,"زوجية")]
    [InlineData("function_parity",1,0,"فردية")]
    [InlineData("function_parity",2,0,"ليست أيًا منهما")]
    [InlineData("function_parity",3,0,"ليست أيًا منهما")]
    [InlineData("function_parity",4,0,"زوجية")]
    [InlineData("function_parity",5,0,"كلاهما")]
    [InlineData("graph_context",0,0,"27")]
    [InlineData("graph_context",1,0,"5")]
    [InlineData("graph_context",2,0,"4,594")]
    [InlineData("graph_context",3,0,"4")]
    [InlineData("graph_context",4,0,"16,2")]
    [InlineData("finite_graph_read",0,0,"1,2,4,6,8;-5,-2,0,3,7;4")]
    [InlineData("near_asymptote",0,0,"-10,-100,غيرمعرفة,100,10,-∞,+∞")]
    [InlineData("symmetry_points",0,0,"2,3,-4,-5")]
    [InlineData("symmetry_points",1,0,"-2,-3,4,5")]
    [InlineData("symmetry_points",2,0,"2,-3,-4,5")]
    [InlineData("parity_reasoning",0,0,"خطأ")]
    [InlineData("parity_reasoning",1,0,"خطأ")]
    [InlineData("parity_reasoning",2,0,"خطأ")]
    [InlineData("parity_reasoning",3,0,"صحيح")]
    [InlineData("parity_reasoning",4,0,"صحيح")]
    [InlineData("parity_composition",0,0,"فردية")]
    [InlineData("parity_composition",1,0,"فردية")]
    [InlineData("parity_composition",2,0,"زوجية")]
    [InlineData("parity_composition",3,0,"زوجية")]
    [InlineData("parity_composition",4,0,"فردية")]
    public void OriginalSourceGoldens(string name,int mode,int op,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode,op),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode,op),"999999"));
    }
    [Fact]
    public void BoundaryAndArabicDigitCases()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_value",P(4),"٥/٣،−٧،غير معرفة"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_value",P(4),"5/3,-7,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_value",P(4),"5/0,-7,غير معرفة"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_domain_range",P(2),"(−٢،٤]؛(−٣،٥]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_domain_range",P(2),"[-2,4];(-3,5]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_domain_range",P(3),"ℝ"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_zeros",P(4),"−١٢؛١٫٥،−٤"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_zeros",P(4),"-12;-4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_zeros",P(9),"0;3/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"relation_symmetry",P(2),"1,1,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"function_parity",P(3),"زوجية"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"near_asymptote",P(0),"-10,-100,0,100,10,-∞,+∞"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"near_asymptote",P(0),"-10,-100,غير معرفة,100,10,+∞,-∞"));
        var invalid=P(0);invalid["mode"]=99;
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_value",invalid,"0,0,0"));
    }
    [Theory]
    [InlineData("graph_value")]
    [InlineData("graph_domain_range")]
    [InlineData("graph_zeros")]
    [InlineData("relation_symmetry")]
    [InlineData("function_parity")]
    [InlineData("graph_context")]
    [InlineData("finite_graph_read")]
    [InlineData("near_asymptote")]
    [InlineData("symmetry_points")]
    [InlineData("parity_reasoning")]
    [InlineData("parity_composition")]
    public void FixedSeedsArabicAndNoAnswerLeak(string name)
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
            Assert.Equal(8,q.Parameters.Count);
            Assert.False(q.Parameters.ContainsKey("answer"));
            if(q.CorrectAnswer.Contains(';'))Assert.DoesNotContain(q.CorrectAnswer,q.Prompt);
        }
    }
    [Fact]
    public void ArabicIdentityAndNativeGraphFunctions()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Code));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:02:06"));
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        Assert.Null(RichLessonContentV2Registry.Find(Code,"en"));
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:02:06","ar"));
        Assert.Equal(133,rich.WorkedExamples.Count);
        Assert.Contains(rich.WorkedExamples,x=>x.Title.EndsWith("COOLDOWN"));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="unit2-function-graph-v1"&&x.Rows.Any(r=>r.Cells[0]=="curve-start"));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="unit2-function-graph-v1"&&x.Rows.Any(r=>r.Cells[0]=="open"));
        Assert.Contains(rich.Visuals,x=>x.Title.Contains("نافذة الرسم"));
    }
}
