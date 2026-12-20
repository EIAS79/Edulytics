using Edulytics.Core.Curriculum;
using Edulytics.Services.LessonContent;
using Edulytics.Data.Seeding;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedInequalityTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:01:05";
    const string Prefix="uae.g11.unified.u01.l05.";
    static Dictionary<string,int> P(int m,int op=0)=>new(){{"mode",m},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData(0,"x<7")]
    [InlineData(1,"x>7")]
    [InlineData(2,"x<-2")]
    [InlineData(3,"x>-6")]
    [InlineData(4,"x>6")]
    [InlineData(5,"x<-2")]
    [InlineData(6,"x<7/2")]
    [InlineData(7,"x>1/2")]
    [InlineData(8,"x>1")]
    [InlineData(9,"x>-8/9")]
    [InlineData(10,"x<4/15")]
    [InlineData(11,"x>-38/3")]
    [InlineData(12,"x<54/23")]
    [InlineData(13,"ℝ")]
    [InlineData(14,"x<51/10")]
    [InlineData(15,"x<-4/9")]
    [InlineData(16,"x>-7/4")]
    [InlineData(17,"x<3/5")]
    [InlineData(18,"x>-27/4")]
    [InlineData(19,"x>-4/11")]
    [InlineData(20,"x>16/3")]
    [InlineData(21,"x<7/2")]
    [InlineData(22,"x>-27/2")]
    [InlineData(23,"x>-2")]
    [InlineData(24,"x>45/23")]
    [InlineData(25,"x>-1/2")]
    [InlineData(26,"x>-4/9")]
    [InlineData(27,"x>-4/15")]
    public void AffineGoldens(int mode,string good)
    {
        string f=Prefix+"affine_interval";
        Assert.True(ExactSkillContractQuestionEngine.Verify(f,P(mode),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(mode),"x=0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(mode),"x<1/0"));
        if(good.Contains('<'))Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(mode),good.Replace("<","≤")));
        if(good.Contains('>'))Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(mode),good.Replace(">","≥")));
    }
    [Theory]
    [InlineData(0,"x<7/2")]
    [InlineData(1,"x<-6")]
    [InlineData(2,"x<3")]
    [InlineData(3,"x<-11")]
    [InlineData(4,"x>-9/8")]
    [InlineData(5,"x>16/7")]
    public void VerbalGoldens(int mode,string good)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"verbal_interval",P(mode),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"verbal_interval",P(mode),"x=0"));
    }
    [Theory]
    [InlineData(0,"5","20,3,37")]
    [InlineData(1,"39/5","5550,25,7500")]
    [InlineData(2,"59/12","120,-110,480")]
    [InlineData(3,"6","20,3,37")]
    [InlineData(4,"x>400","3,200,2,600")]
    [InlineData(5,"7/2","4,14,8")]
    [InlineData(6,"4/3","3,6,10")]
    [InlineData(7,"13","200,3,240")]
    [InlineData(8,"134","200,3,600")]
    public void ContextAndModelGoldens(int mode,string good,string model)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"context_boundary",P(mode),good));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"context_model",P(mode),model));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"context_boundary",P(mode),"999999"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"context_model",P(mode),"0,0,0"));
    }
    [Fact]
    public void ExactBoundaryOrientationAndOtherSourceActions()
    {
        string f=Prefix+"affine_interval";
        Assert.True(ExactSkillContractQuestionEngine.Verify(f,P(6,1),"x ≤ ٧/٢"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(6,1),"x < 3.5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(f,P(13,2),"∅"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(f,P(13,1),"جميع الأعداد الحقيقية"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(13,2),"x>0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"number_line_solution",P(6,1),"x≤٣٫٥؛مغلقة؛يسار"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"number_line_solution",P(6,1),"x≤3.5;مفتوحة;يسار"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"number_line_solution",P(6,1),"x≤3.5;مغلقة;يمين"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"verbal_model",P(4),"10,15,18,24,<"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"verbal_model",P(4),"10,15,18,24,>"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"point_truth_table",P(0),"T,F,T,T,F"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"point_truth_table",P(1),"F,F,T,F,F"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"point_truth_table",P(0),"T,T,T,T,T"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"ratio_bounds",P(0),"-8,12,4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"ratio_bounds",P(0),"-8,12,5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"triangle_bound",P(0),"x>2/3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"triangle_bound",P(0),"x≥2/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"truth_classification",P(0),"دائمًا"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"truth_classification",P(1),"أحيانًا"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"truth_classification",P(2),"أبدًا"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"context_boundary",P(0),"6"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"context_boundary",P(7),"14"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"context_boundary",P(8),"133"));
        var invalid=P(0);invalid["op"]=99;
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,invalid,"x<7"));
    }
    [Theory]
    [InlineData("affine_interval")]
    [InlineData("number_line_solution")]
    [InlineData("verbal_interval")]
    [InlineData("verbal_model")]
    [InlineData("context_boundary")]
    [InlineData("context_model")]
    [InlineData("point_truth_table")]
    [InlineData("ratio_bounds")]
    [InlineData("triangle_bound")]
    [InlineData("truth_classification")]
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
        }
    }
    [Fact]
    public void ExactSourceIdentityArabicOnlyAndNativeVisuals()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Code));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:01:05"));
        var pack=Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),x=>x.Lessons.Any(y=>y.LessonCode==Code));
        Assert.Equal("ar",Assert.Single(Assert.Single(pack.Lessons,x=>x.LessonCode==Code).Translations).CultureCode);
        Assert.Equal(Edulytics.Core.Enums.CanonicalLessonContentStatus.Published, pack.Status);
        Assert.True(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        Assert.Equal("حل المتباينات",rich.Title);
        Assert.Null(RichLessonContentV2Registry.Find(Code,"en"));
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:01:05","ar"));
        Assert.Equal(87,rich.WorkedExamples.Count);
        Assert.Contains(rich.WorkedExamples,x=>x.Title.EndsWith("COOLDOWN"));
        Assert.Contains(rich.Visuals,x=>x.Kind==RichLessonVisualKind.InequalityNumberLine&&x.Rows.Any(r=>r.Cells.SequenceEqual(new[]{"≥","-40/17"})));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="inequality-expanded-rectangle");
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="inequality-point-classification"&&x.Rows.Count==5);
    }
}
