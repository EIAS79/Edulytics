using Edulytics.Core.Curriculum;
using Edulytics.Services.LessonContent;
using Edulytics.Data.Seeding;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedAbsoluteEquationTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:01:04";
    const string Prefix="uae.g11.unified.u01.l04.";
    static Dictionary<string,int> P(int m)=>new(){{"mode",m},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8}};
    [Theory]
    [InlineData(0,"-7,1")]
    [InlineData(1,"-3,9")]
    [InlineData(2,"-19/10,-11/10")]
    [InlineData(3,"-3/2")]
    [InlineData(4,"7")]
    [InlineData(5,"1/5")]
    [InlineData(6,"9")]
    [InlineData(7,"1/3")]
    [InlineData(8,"-8,14/3")]
    [InlineData(9,"-5/2,-1/2")]
    [InlineData(10,"∅")]
    [InlineData(11,"-7/5")]
    [InlineData(12,"-1/3,7")]
    [InlineData(13,"1,3")]
    [InlineData(14,"-21/10,-9/10")]
    [InlineData(15,"-6,-14/3")]
    [InlineData(16,"-7,1")]
    [InlineData(17,"∅")]
    [InlineData(18,"1,3")]
    [InlineData(19,"-21/10,-9/10")]
    public void CompleteRootSets(int mode,string good)
    {
        var f=Prefix+"affine_absolute_roots";var p=P(mode);
        Assert.True(ExactSkillContractQuestionEngine.Verify(f,p,good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,p,"999999"));
        if(good.Contains(','))
        {
            string first=good.Split(',')[0];
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,p,first));
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,p,first+","+first));
        }
    }
    [Theory]
    [InlineData(0,"6")]
    [InlineData(1,"15")]
    [InlineData(2,"-24")]
    [InlineData(3,"-18")]
    [InlineData(4,"18")]
    [InlineData(5,"12")]
    [InlineData(6,"1")]
    [InlineData(7,"33/5")]
    [InlineData(8,"7")]
    [InlineData(9,"976/5")]
    [InlineData(10,"-82/5")]
    [InlineData(11,"-108/5")]
    [InlineData(12,"-42")]
    [InlineData(13,"71")]
    [InlineData(14,"8")]
    [InlineData(15,"-1/3")]
    [InlineData(16,"113/15")]
    [InlineData(17,"28/5")]
    public void ValueGoldens(int mode,string good)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"signed_rational_absolute_value",P(mode),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"signed_rational_absolute_value",P(mode),"999999"));
    }
    [Fact]
    public void BoundariesAndStructure()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"affine_absolute_roots",P(17),"∅"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"affine_absolute_roots",P(17),"0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"affine_absolute_roots",P(3),"−٣/٢"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"affine_absolute_roots",P(3),"3/0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"tolerance_equation",P(0),"|x−٢٢٫٣|=٤٫٥"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"tolerance_equation",P(0),"|x+22.3|=4.5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"tolerance_bounds",P(1),"5.19,5.27"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"tolerance_bounds",P(2),"12.7"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"tolerance_bounds",P(1),"5.27,5.19"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"translated_inequality_table",P(0),"<,<,<,>,>,>,<,<,<,>,>,>"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"translated_inequality_table",P(0),"<,<,<"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"absolute_truth_classification",P(0),"أحيانا"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"absolute_truth_classification",P(0),"دائما"));
    }
    [Theory]
    [InlineData("affine_absolute_roots")]
    [InlineData("signed_rational_absolute_value")]
    [InlineData("tolerance_bounds")]
    [InlineData("tolerance_equation")]
    [InlineData("absolute_truth_classification")]
    [InlineData("translated_inequality_table")]
    public void FixedSeedsAndNoAnswerLeak(string name)
    {
        string family=Prefix+name;var engine=new ExactSkillContractQuestionEngine();
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction));
        Assert.Equal(name=="signed_rational_absolute_value"?LessonPracticeInteractionKind.FractionEntry:LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        foreach(int seed in Enumerable.Range(20261129,4))
        foreach(var item in engine.Generate(Code,Code,[family],ExactSkillQuestionDifficulty.Standard,20,seed,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,item.Parameters,"999999"));
            Assert.Contains(item.Prompt,ch=>ch is >= '\u0600' and <= '\u06ff');
            Assert.Equal(7,item.Parameters.Count);
            Assert.False(item.Parameters.ContainsKey("answer"));
        }
    }
    [Theory]
    [InlineData("uae.g9.general.u02.l05.two_solutions")]
    [InlineData("uae.g9.general.u02.l05.one_solution")]
    [InlineData("uae.g9.general.u02.l05.no_solution")]
    [InlineData("uae.g9.general.u02.l05.evaluate_absolute")]
    [InlineData("uae.g9.general.u02.l05.midpoint")]
    [InlineData("uae.g9.general.u02.l05.composite_evaluation")]
    [InlineData("uae.g9.general.u02.l05.outer_coefficient_no_solution")]
    public void ExistingFamiliesRemainSupported(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out _));
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var item in engine.Generate(Code,Code,[family],ExactSkillQuestionDifficulty.Standard,12,20261129,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,item.Parameters,item.CorrectAnswer));
            Assert.Contains(item.Prompt,ch=>ch is >= '\u0600' and <= '\u06ff');
        }
    }
    [Fact]
    public void ExactSourceLessonIdentityWrongPathwayEnglishFallbackRejectedAndVisualAlignment()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Code));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:01:04"));
        var pack=Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),x=>x.Lessons.Any(y=>y.LessonCode==Code));
        Assert.Equal("ar",Assert.Single(Assert.Single(pack.Lessons,x=>x.LessonCode==Code).Translations).CultureCode);
        Assert.Equal(Edulytics.Core.Enums.CanonicalLessonContentStatus.Published, pack.Status);
        Assert.True(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        Assert.Equal("حل معادلات القيمة المطلقة",rich.Title);
        Assert.Null(RichLessonContentV2Registry.Find(Code,"en"));
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:01:04","ar"));
        Assert.Equal(96,rich.WorkedExamples.Count);
        Assert.All(rich.WorkedExamples,x=>Assert.True(x.Steps.Count>=3));
        Assert.Contains(rich.WorkedExamples,x=>x.Title.EndsWith("COOLDOWN"));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="absolute-distance-pair"&&x.Items.SequenceEqual(new[]{"156","180","204","24"}));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="scaled-number-line"&&x.Rows.Count==5);
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="absolute-review-prism"&&x.Items.SequenceEqual(new[]{"9 cm","6 cm","5 cm"}));
    }
}
