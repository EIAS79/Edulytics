using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
using Edulytics.Data.Seeding;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11Unit3SystemsTests
{
    private const string Prefix="uae.g11.unified.u03.l01.";
    private static Dictionary<string,int> P(int a,int b,int c,int d,int e,int f,int g=3,int h=1,int i=6,int x=1,int y=2)
        =>new(){{"a",a},{"b",b},{"c",c},{"d",d},{"e",e},{"f",f},{"g",g},{"h",h},{"i",i},{"x",x},{"y",y},{"s",1},{"t",1},{"mode",0}};

    [Fact]
    public void ExactPairAndRoundingHaveIndependentGoldens()
    {
        var p=P(2,3,7,1,-2,1);
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(Prefix+"system_solution"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"system_solution",p,"17/7,5/7"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"system_solution",p,"5/7,17/7"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"system_approximate",p,"2.43,0.71"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"system_approximate",p,"2.42,0.71"));
    }

    [Fact]
    public void ClassificationAndMembership()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"system_classification",P(2,3,7,4,6,14),"2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"system_classification",P(2,3,7,4,6,15),"0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"system_classification",P(1,0,2,0,1,3),"1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"system_membership",P(2,3,8,1,1,3),"1,1,0,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"system_membership",P(2,3,8,1,1,3),"1,1,0,1"));
    }

    [Fact]
    public void ContextAndZeroParameter()
    {
        var p=P(410,45,0,-80,61,0,x:50);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"system_break_even",p,"245/8,31,310"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"system_break_even",p,"245/8,30,310"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"system_parameter",P(5,0,0,0,0,0),"-5,5,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"system_parameter",P(5,0,0,0,0,0),"-5,5,1"));
    }

    [Fact]
    public void ArabicBodyUsesExactLessonIdentity()
    {
        const string lesson="PED:UAE-MOE-MATH:L11:UNIFIED:03:01";
        var pack=Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),x=>x.Lessons.Any(y=>y.LessonCode==lesson));
        Assert.Equal("ar",Assert.Single(Assert.Single(pack.Lessons,x=>x.LessonCode==lesson).Translations).CultureCode);
        Assert.NotNull(RichLessonContentV2Registry.Find(lesson,"ar"));
        Assert.Null(RichLessonContentV2Registry.Find(lesson,"en"));
        Assert.Equal(Edulytics.Core.Enums.CanonicalLessonContentStatus.Published, pack.Status);
        Assert.True(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
    }

    [Fact]
    public void ArabicDigitsAndMalformedDenominator()
    {
        var p=P(2,3,7,1,-2,1);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"system_solution",p,"١٧/٧،٥/٧"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"system_solution",p,"17/0,5/7"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"system_solution",P(2,3,7,4,6,14),"2,1"));
    }

    [Theory]
    [InlineData("system_solution")]
    [InlineData("system_classification")]
    [InlineData("system_approximate")]
    [InlineData("system_membership")]
    [InlineData("system_break_even")]
    [InlineData("system_parameter")]
    public void FixedSeedsAndArabicExactRoute(string suffix)
    {
        const string lesson="PED:UAE-MOE-MATH:L11:UNIFIED:03:01";
        var family=Prefix+suffix;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(int seed in Enumerable.Range(20261130,4))
        {
            var batch=engine.Generate(lesson,lesson,[family],ExactSkillQuestionDifficulty.Standard,12,seed,[]).ToArray();
            Assert.NotEmpty(batch);
            foreach(var q in batch)
            {
                Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"999999"));
                Assert.Contains(q.Prompt,c=>c>='\u0600'&&c<='\u06FF');
                Assert.DoesNotContain("Find ",q.Prompt);
                Assert.DoesNotContain("الإجابة:",q.Prompt);
            }
        }
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:03:01"));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("US-CCSS-MATH",lesson));
    }
}
