using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedSlopeRateTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:02:03";
    const string Prefix="uae.g11.unified.u02.l03.";
    static Dictionary<string,int> P(int mode,int op=0)=>new(){{"mode",mode},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData("slope_points",0,0,"5/4")]
    [InlineData("slope_points",1,0,"5/4")]
    [InlineData("slope_points",2,0,"0")]
    [InlineData("slope_points",3,0,"غير معرف")]
    [InlineData("slope_points",4,0,"-5/4")]
    [InlineData("slope_points",5,0,"5/4")]
    [InlineData("rate_table",0,0,"2")]
    [InlineData("rate_table",1,0,"-1/5")]
    [InlineData("rate_table",2,0,"-2")]
    [InlineData("rate_table",2,2,"-3/2")]
    [InlineData("rate_compare",0,0,"-5/2,3")]
    [InlineData("rate_compare",1,0,"5/2,3")]
    [InlineData("rate_compare",2,0,"2")]
    [InlineData("slope_equation",0,0,"2/3")]
    [InlineData("slope_equation",1,0,"-3/2")]
    [InlineData("slope_equation",2,0,"2/3")]
    [InlineData("slope_equation",3,0,"غير معرف")]
    [InlineData("missing_coordinate",0,0,"7")]
    [InlineData("missing_coordinate",1,0,"3")]
    [InlineData("missing_coordinate",2,0,"11")]
    [InlineData("quadratic_rate",0,0,"-15")]
    [InlineData("quadratic_rate",1,0,"-15,-11,-7")]
    [InlineData("rate_geometry",0,0,"3")]
    [InlineData("rate_geometry",1,0,"31")]
    public void SourceGoldens(string family,int mode,int op,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+family,P(mode,op),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+family,P(mode,op),"999999"));
    }
    [Fact]
    public void BoundariesAndArabicDigits()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"slope_points",P(0),"٥/٤"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"slope_points",P(0),"4/5"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"slope_points",P(3),"0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"missing_coordinate",P(1),"-2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"quadratic_rate",P(1),"-15,-11,-8"));
        var invalid=P(0);invalid["op"]=99;
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"slope_points",invalid,"0"));
    }
    [Theory]
    [InlineData("slope_points")]
    [InlineData("rate_table")]
    [InlineData("rate_compare")]
    [InlineData("slope_equation")]
    [InlineData("missing_coordinate")]
    [InlineData("quadratic_rate")]
    [InlineData("rate_geometry")]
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
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:02:03","ar"));
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        Assert.Equal("معدل التغير والميل",rich.Title);
        Assert.Contains(rich.Visuals,v=>v.PrimaryLabel=="unit2-function-graph-v1"&&v.Rows.Any(r=>r.Cells[0]=="dashed"));
        Assert.Contains(rich.WorkedExamples,v=>v.Title.EndsWith("COOLDOWN"));
    }
}
