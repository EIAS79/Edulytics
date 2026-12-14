using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.LessonContent;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedTransformationTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:02:07";
    const string Prefix="uae.g11.unified.u02.l07.";
    static Dictionary<string,int> P(int mode,int op=0)=>new(){{"mode",mode},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData("parent_classify",0,0,"ثابتة")]
    [InlineData("parent_classify",1,0,"خطية")]
    [InlineData("parent_classify",2,0,"تربيعية")]
    [InlineData("parent_classify",3,0,"تكعيبية")]
    [InlineData("parent_classify",4,0,"جذرية")]
    [InlineData("parent_classify",5,0,"مقلوب")]
    [InlineData("parent_classify",6,0,"قيمة مطلقة")]
    [InlineData("parent_classify",7,0,"أكبر عدد صحيح")]
    [InlineData("point_transform",0,0,"10,-21")]
    [InlineData("point_transform",1,1,"6,11")]
    [InlineData("point_transform",2,2,"-14,-21")]
    [InlineData("recover_parameters",0,0,"2,-4,5")]
    [InlineData("recover_parameters",1,1,"-2,-4,5")]
    [InlineData("recover_parameters",2,0,"2,-4,5")]
    [InlineData("absolute_transform",0,1,"22")]
    [InlineData("absolute_transform",1,1,"14")]
    [InlineData("absolute_transform",2,1,"22,14")]
    [InlineData("absolute_transform",2,0,"27,27")]
    [InlineData("quadratic_context",0,0,"4,37")]
    [InlineData("transformed_floor",0,0,"-15")]
    [InlineData("transformed_floor",1,0,"-35")]
    [InlineData("transformed_floor",2,0,"-9")]
    [InlineData("transformed_floor",2,3,"-1")]
    [InlineData("recover_parameters",3,0,"2,-4,5")]
    [InlineData("recover_parameters",4,1,"-2,-4,5")]
    [InlineData("transform_descriptors",0,0,"4,-5,1,2,0,0")]
    [InlineData("transform_descriptors",1,1,"4/3,-5,1/3,2,1,0")]
    [InlineData("transform_descriptors",2,2,"-12,-5,3,2,0,1")]
    [InlineData("parent_profile",0,0,"ℝ;[-2,-2];زوجية;∅;-2")]
    [InlineData("parent_profile",1,0,"ℝ;ℝ;فردية;[0,0];0")]
    [InlineData("parent_profile",2,0,"ℝ;[0,∞);زوجية;[0,0];0")]
    [InlineData("parent_profile",3,0,"ℝ;ℝ;فردية;[0,0];0")]
    [InlineData("parent_profile",4,0,"[0,∞);[0,∞);لا زوجية ولا فردية;[0,0];0")]
    [InlineData("parent_profile",5,0,"(-∞,0)∪(0,∞);(-∞,0)∪(0,∞);فردية;∅;لا يوجد")]
    [InlineData("parent_profile",6,0,"ℝ;[0,∞);زوجية;[0,0];0")]
    [InlineData("parent_profile",7,0,"ℝ;ℤ;لا زوجية ولا فردية;[0,1);0")]
    [InlineData("parent_profile",8,0,"ℝ;[0,∞);زوجية;[0,0];0")]
    [InlineData("parent_profile",9,0,"ℝ;[0,0];كلاهما;ℝ;0")]
    [InlineData("graph_inequality_comparison",0,0,"(1/2,∞)")]
    [InlineData("graph_inequality_comparison",0,3,"(-∞,1/2]")]
    [InlineData("graph_inequality_comparison",1,1,"[-7,7]")]
    [InlineData("graph_inequality_comparison",1,2,"(-∞,-7)∪(7,∞)")]
    [InlineData("graph_inequality_comparison",2,0,"(-6,7)")]
    [InlineData("graph_inequality_comparison",2,3,"[-6,7]")]
    public void IndependentlyComputedGoldens(string name,int mode,int op,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode,op),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode,op),"999999"));
    }
    [Fact]
    public void BoundaryAndArabicDigits()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"point_transform",P(1,1),"٦،١١"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"point_transform",P(1,1),"22,11"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"point_transform",P(1,1),"6/0,11"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"recover_parameters",P(0),"2,4,5"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"absolute_transform",P(2,1),"14,22"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"transformed_floor",P(0),"-13"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"quadratic_context",P(0),"4,-37"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"transform_descriptors",P(1,1),"4/3,-5,3,2,1,0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"transform_descriptors",P(1,1),"٤/٣،−٥،١/٣،٢،١،٠"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"parent_profile",P(5),"ℝ;ℝ;فردية;∅;0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"parent_profile",P(7),"ℝ;ℝ;لازوجيةولافردية;[0,1);0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_inequality_comparison",P(2),"[-6,7)"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_inequality_comparison",P(0,3),"(−∞،١/٢]"));
        var invalid=P(3);
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"point_transform",invalid,"4,5"));
    }
    [Theory]
    [InlineData("parent_classify")]
    [InlineData("point_transform")]
    [InlineData("recover_parameters")]
    [InlineData("absolute_transform")]
    [InlineData("quadratic_context")]
    [InlineData("transformed_floor")]
    [InlineData("transform_descriptors")]
    [InlineData("parent_profile")]
    [InlineData("graph_inequality_comparison")]
    public void FixedSeedsArabicAndNoAnswerLeak(string name)
    {
        var family=Prefix+name;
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
            if(q.CorrectAnswer.Contains(','))Assert.DoesNotContain(q.CorrectAnswer,q.Prompt);
        }
    }
    [Fact]
    public void ArabicIdentity()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Code));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:02:07"));
        Assert.Null(RichLessonContentV2Registry.Find(Code,"en"));
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:02:07","ar"));
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        Assert.Contains(rich.WorkedExamples,x=>x.Title.EndsWith("COOLDOWN"));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="unit2-function-graph-v1"&&x.Rows.Any(r=>r.Cells[0]=="open"));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="unit2-function-graph-v1"&&x.Rows.Any(r=>r.Cells[0]=="region"));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="unit2-mapping-v1");
    }
}
