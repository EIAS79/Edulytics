using Edulytics.Core.Curriculum;
using Edulytics.Services.LessonContent;
using Edulytics.Data.Seeding;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedCompoundInequalityTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:01:06";
    const string Prefix="uae.g11.unified.u01.l06.";
    static Dictionary<string,int> P(int mode,int op=0)=>new(){{"mode",mode},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData("compound_interval",0,"(-1/2,7)")]
    [InlineData("compound_interval",1,"(-8,1/2)")]
    [InlineData("compound_interval",2,"(-∞,-7)∪(11/2,∞)")]
    [InlineData("compound_interval",3,"(-∞,-6)∪(3,∞)")]
    [InlineData("compound_interval",4,"ℝ")]
    [InlineData("compound_interval",5,"(-4,∞)")]
    [InlineData("compound_interval",6,"(-7,5)")]
    [InlineData("compound_interval",7,"∅")]
    [InlineData("compound_interval",8,"(15,22)")]
    [InlineData("compound_interval",9,"(-∞,1)∪(2,∞)")]
    [InlineData("compound_interval",10,"(-7/2,9/4)")]
    [InlineData("absolute_interval",0,"(-3,3)")]
    [InlineData("absolute_interval",1,"∅")]
    [InlineData("absolute_interval",2,"(-3,6)")]
    [InlineData("absolute_interval",3,"(-6,3)")]
    [InlineData("absolute_interval",4,"(-4,4)")]
    [InlineData("absolute_interval",5,"(-4,4)")]
    [InlineData("absolute_interval",6,"(-6,3)")]
    [InlineData("absolute_interval",7,"ℝ")]
    [InlineData("absolute_interval",8,"(-1/2,7/2)")]
    [InlineData("absolute_interval",9,"(-17/2,23/2)")]
    [InlineData("graph_absolute_model",0,"|x+1|<7/2")]
    [InlineData("graph_absolute_model",1,"|x+1|>7/2")]
    [InlineData("distance_model",0,"|x+2|≥3")]
    [InlineData("distance_model",1,"|x+2|≤3/5")]
    [InlineData("distance_model",2,"|x+2|>3")]
    [InlineData("distance_band_model",0,"3≤|x-2|≤7")]
    [InlineData("tolerance_interval",0,"[220,280]")]
    [InlineData("tolerance_interval",1,"[263/5,303/5]")]
    [InlineData("tolerance_interval",2,"[3017/100,3023/100]")]
    [InlineData("tolerance_model",0,"|x-250|≤30")]
    [InlineData("tolerance_model",1,"|x-283/5|≤4")]
    [InlineData("tolerance_model",2,"|x-151/5|≤3/100")]
    [InlineData("formula_tolerance_model",0,"11/5,30,4")]
    [InlineData("context_range",0,"[192/25,448/25]")]
    [InlineData("context_range",1,"[110,122]")]
    [InlineData("baggage_interval",0,"[0,22]")]
    [InlineData("baggage_interval",1,"(22,35]")]
    [InlineData("baggage_interval",2,"(35,54]")]
    [InlineData("baggage_interval",3,"(54,∞)")]
    [InlineData("baggage_fee",0,"25")]
    [InlineData("angle_order",0,">,>")]
    [InlineData("absolute_difference",0,"(-∞,-4/3)")]
    [InlineData("compound_truth",0,"خطأ")]
    [InlineData("compound_truth",1,"خطأ")]
    [InlineData("compound_truth",2,"صحيح")]
    [InlineData("compound_truth",3,"صحيح")]
    [InlineData("compound_truth",4,"B")]
    public void OriginalSourceGoldens(string name,int mode,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode),"999999"));
    }
    [Fact]
    public void OriginalPredicateRejectsMissingWrongOrExtraIntervalsAndBoundaryErrors()
    {
        string f=Prefix+"compound_interval";
        Assert.True(ExactSkillContractQuestionEngine.Verify(f,P(2),"(-∞,-7)∪(11/2,∞)"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(f,P(2),"(11/2,∞)∪(-∞,-7)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(2),"(-∞,-7]∪(11/2,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(2),"(-∞,-7)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(2),"(-∞,-7)∪(11/2,∞)∪[0,0]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(2),"(-∞,-7)∪(11/0,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(2),"[-∞,-7)∪(11/2,∞)"));
        string a=Prefix+"absolute_interval";
        Assert.True(ExactSkillContractQuestionEngine.Verify(a,P(1,1),"{٠}"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(a,P(1,1),"[0,0]"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(a,P(1,2),"(-∞,0)∪(0,∞)"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(a,P(1,3),"ℝ"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(a,P(1,2),"ℝ"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(a,P(0,1),"[−٣،٣]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(a,P(0,1),"(−٣،٣]"));
        var neg=P(1,3);neg["g"]=3;
        Assert.True(ExactSkillContractQuestionEngine.Verify(a,neg,"جميع الأعداد الحقيقية"));
        var p=P(1,0);p["g"]=3;
        Assert.True(ExactSkillContractQuestionEngine.Verify(a,p,"∅"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"tolerance_interval",P(2),"[٣٠٫١٧،٣٠٫٢٣]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"tolerance_interval",P(2),"(30.17,30.23]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_absolute_model",P(0),"|x-1|<7/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"graph_absolute_model",P(0),"|x+1|≤7/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"baggage_interval",P(1),"[22,35]"));
        var invalid=P(0);invalid["op"]=99;
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,invalid,"ℝ"));
    }
    [Theory]
    [InlineData("compound_interval")]
    [InlineData("absolute_interval")]
    [InlineData("graph_absolute_model")]
    [InlineData("distance_model")]
    [InlineData("distance_band_model")]
    [InlineData("tolerance_interval")]
    [InlineData("tolerance_model")]
    [InlineData("formula_tolerance_model")]
    [InlineData("context_range")]
    [InlineData("baggage_interval")]
    [InlineData("baggage_fee")]
    [InlineData("angle_order")]
    [InlineData("absolute_difference")]
    [InlineData("compound_truth")]
    public void FixedSeedsArabicSourceAndNoAnswerLeak(string name)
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
            if(q.CorrectAnswer.Contains('∪'))Assert.DoesNotContain(q.CorrectAnswer,q.Prompt);
        }
    }
    [Fact]
    public void ExactSourceIdentityArabicOnlyAndNativeVisuals()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Code));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:01:06"));
        var pack=Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),x=>x.Lessons.Any(y=>y.LessonCode==Code));
        Assert.Equal("ar",Assert.Single(Assert.Single(pack.Lessons,x=>x.LessonCode==Code).Translations).CultureCode);
        Assert.Equal(Edulytics.Core.Enums.CanonicalLessonContentStatus.Published, pack.Status);
        Assert.True(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        Assert.Equal("حل المتباينات المركبة ومتباينات القيمة المطلقة",rich.Title);
        Assert.Null(RichLessonContentV2Registry.Find(Code,"en"));
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:01:06","ar"));
        Assert.Equal(112,rich.WorkedExamples.Count);
        Assert.Contains(rich.WorkedExamples,x=>x.Title.EndsWith("COOLDOWN"));
        Assert.Contains(rich.Visuals,x=>x.Kind==RichLessonVisualKind.InequalityNumberLine&&x.PrimaryLabel=="compound-intervals-v1"&&x.SecondaryLabel=="shared-scale"&&x.Rows.Count==3);
        Assert.Contains(rich.Visuals,x=>x.Rows.Any(r=>r.Cells.SequenceEqual(new[]{"-inf","-5","0","1","3","inf","1","0"})));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="compound-exterior-angle");
    }
}
