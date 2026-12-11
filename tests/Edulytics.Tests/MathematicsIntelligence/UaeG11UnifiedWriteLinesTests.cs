using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedWriteLinesTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:02:04";
    const string Prefix="uae.g11.unified.u02.l04.";
    static Dictionary<string,int> P(int mode,int op=0)=>new(){{"mode",mode},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData("line_point",0,0,"2,-5")]
    [InlineData("line_point",0,3,"-2/3,-1/2")]
    [InlineData("line_point",1,0,"2,-13")]
    [InlineData("line_point",2,1,"-2/3,-7/3")]
    [InlineData("line_two_points",0,0,"5/4,11/2")]
    [InlineData("line_two_points",1,0,"5/4,11/20")]
    [InlineData("line_two_points",2,1,"-5/4,1/2")]
    [InlineData("line_related",0,0,"2/3,-23/3")]
    [InlineData("line_related",1,0,"-3/2,1")]
    [InlineData("line_context",0,0,"3,20,32")]
    [InlineData("line_context",1,0,"3/10,2,14")]
    [InlineData("line_context",2,0,"300,2000,3500")]
    [InlineData("line_context",3,0,"-3,200,188")]
    [InlineData("line_context",4,0,"-2,14,6")]
    [InlineData("line_context",5,0,"3,40,64")]
    [InlineData("line_context",6,0,"3,20,44")]
    [InlineData("line_crossing",0,0,"5")]
    [InlineData("line_crossing",1,0,"0")]
    [InlineData("direct_variation",0,0,"2/3")]
    [InlineData("direct_variation",1,0,"8/3")]
    public void OriginalSourceGoldens(string family,int mode,int op,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+family,P(mode,op),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+family,P(mode,op),"999999"));
    }
    [Fact]
    public void BoundariesAndArabicDigits()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"line_point",P(0),"٢،−٥"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"line_point",P(1),"2,-5"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"line_related",P(1),"3/2,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"line_context",P(0),"3,20,33"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"line_two_points",P(0),"5/0,11/2"));
        var invalid=P(0);invalid["op"]=99;
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"line_point",invalid,"2,-5"));
    }
    [Theory]
    [InlineData("line_point")]
    [InlineData("line_two_points")]
    [InlineData("line_related")]
    [InlineData("line_context")]
    [InlineData("line_crossing")]
    [InlineData("direct_variation")]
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
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:02:04","ar"));
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        Assert.Equal("كتابة المعادلات الخطية",rich.Title);
        Assert.Contains(rich.Visuals,v=>v.PrimaryLabel=="unit2-function-graph-v1"&&v.Rows.Any(r=>r.Cells[0]=="dashed"));
        Assert.Contains(rich.Visuals,v=>v.Title=="مقارنة التغيرات الطردية"&&v.Rows.Count==4);
        Assert.Contains(rich.WorkedExamples,v=>v.Title.EndsWith("COOLDOWN"));
    }
}
