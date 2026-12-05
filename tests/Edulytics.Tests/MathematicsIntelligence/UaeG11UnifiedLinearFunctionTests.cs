using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedLinearFunctionTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:02:02";
    const string Prefix="uae.g11.unified.u02.l02.";
    static Dictionary<string,int> P(int mode,int op=0)=>new(){{"mode",mode},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData("linear_classify",0,"نعم")]
    [InlineData("linear_classify",1,"لا")]
    [InlineData("linear_classify",2,"لا")]
    [InlineData("linear_classify",3,"لا")]
    [InlineData("linear_classify",4,"لا")]
    [InlineData("linear_classify",5,"نعم")]
    [InlineData("standard_form",0,"2,-3,4")]
    [InlineData("standard_form",1,"15,10,24")]
    [InlineData("standard_form",2,"2,-3,4")]
    [InlineData("standard_form",3,"2,-3,4")]
    [InlineData("intercepts",0,"4;-8/3")]
    [InlineData("intercepts",1,"0;0")]
    [InlineData("intercepts",2,"لا يوجد;4/3")]
    [InlineData("intercepts",3,"2;لا يوجد")]
    [InlineData("linear_context",0,"19/5")]
    [InlineData("linear_context",1,"11/3")]
    [InlineData("linear_context",2,"4")]
    [InlineData("linear_context",3,"2")]
    [InlineData("linear_context",4,"4,3,40")]
    [InlineData("linear_context",5,"31/2")]
    [InlineData("linear_context",6,"5,1,4")]
    [InlineData("linear_context",7,"39")]
    [InlineData("linear_context",8,"3,-2")]
    [InlineData("linear_properties",0,"نعم")]
    [InlineData("linear_properties",1,"لا")]
    [InlineData("linear_properties",2,"لا")]
    [InlineData("linear_zero",0,"3/2")]
    [InlineData("linear_zero",1,"3/2")]
    [InlineData("linear_zero",2,"4")]
    public void OriginalLinearGoldens(string family,int mode,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+family,P(mode),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+family,P(mode),"999999"));
    }
    [Fact]
    public void StandardFormAndAxisBoundaryRejections()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"standard_form",P(0),"٢،−٣،٤"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"standard_form",P(0),"4,-6,8"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"standard_form",P(0),"-2,3,-4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"standard_form",P(0),"2,-3,5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"intercepts",P(0),"٤؛−٨/٣"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"intercepts",P(0),"-8/3;4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"intercepts",P(2),"0;4/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_zero",P(0),"١٫٥"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_zero",P(0),"-3"));
        var invalid=P(0);invalid["op"]=99;
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_zero",invalid,"3/2"));
    }
    [Theory]
    [InlineData("linear_classify")]
    [InlineData("standard_form")]
    [InlineData("intercepts")]
    [InlineData("linear_context")]
    [InlineData("linear_properties")]
    [InlineData("linear_zero")]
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
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:02:02","ar"));
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        Assert.Equal("العلاقات والدوال الخطية",rich.Title);
        Assert.Contains(rich.Visuals,v=>v.PrimaryLabel=="unit2-function-graph-v1"&&v.Rows.Any(r=>r.Cells[0]=="curve"));
        Assert.Contains(rich.Visuals,v=>v.Title=="جذر المعادلة وصفر الدالة");
        Assert.Contains(rich.WorkedExamples,v=>v.Title.EndsWith("COOLDOWN"));
    }
}
