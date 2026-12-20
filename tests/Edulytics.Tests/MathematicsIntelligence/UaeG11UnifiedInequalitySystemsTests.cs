using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
using Edulytics.Data.Seeding;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedInequalitySystemsTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:03:02";
    const string Prefix="uae.g11.unified.u03.l02.";
    static Dictionary<string,int> P(int a=1,int b=2,int m=2,int k=3,int c=12,int d=4,int mode=0,int flags=0,int x=2,int y=2,int u=4,int v=2)
        =>new(){{"a",a},{"b",b},{"m",m},{"k",k},{"c",c},{"d",d},{"mode",mode},{"flags",flags},{"x",x},{"y",y},{"u",u},{"v",v}};

    [Fact]
    public void StrictAndWeakPointMembership()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_membership",P(),"1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_membership",P(flags:1),"0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_membership",P(flags:1),"1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_membership",P(x:14,y:2),"١"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"linear_membership",P(flags:2,x:14,y:2),"٠"));
    }
    [Fact]
    public void FractionalVerticesAndStrictBoundaries()
    {
        var p=P(mode:1,flags:2);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"region_vertices",p,"1,2,1;5,2,1;5,10/3,0;1,6,0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"region_vertices",p,"١،٦،٠؛٥،١٠/٣،٠؛٥،٢،١؛١،٢،١"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"region_vertices",p,"1,2,1;5,2,1;5,10/3,1;1,6,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"region_vertices",p,"1,2,1;1,2,1;5,10/3,0;1,6,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"region_vertices",p,"1,2,1;5,2,1;5,10/0,0;1,6,0"));
    }
    [Theory]
    [InlineData(0,0,"0")]
    [InlineData(1,0,"1")]
    [InlineData(1,2,"0")]
    [InlineData(2,0,"2")]
    [InlineData(3,0,"2")]
    [InlineData(4,0,"3")]
    [InlineData(4,1,"0")]
    [InlineData(5,0,"4")]
    public void RegionClassification(int mode,int flags,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"region_classification",P(mode:mode,flags:flags),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"region_classification",P(mode:mode,flags:flags),"5"));
    }
    [Fact]
    public void MixedNegativeFloorAndAbsoluteBoundary()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"mixed_membership",P(x:-1,y:2),"1,1,1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"mixed_membership",P(x:-1,y:2,flags:2),"0,1,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"mixed_membership",P(x:-1,y:2,flags:2),"0,1,1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"mixed_membership",P(x:-1,y:4),"1,0,0"));
    }
    [Fact]
    public void CountAreaAndFinancialExtrema()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"lattice_count",P(),"19"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"lattice_count",P(flags:2),"16"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"lattice_count",P(flags:2),"19"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"polygon_area",P(),"12"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"polygon_area",P(mode:1),"32/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"polygon_area",P(mode:2),"183"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"polygon_area",P(mode:2),"12"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"context_extrema",P(),"1600,2860"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"context_extrema",P(mode:2),"4000/3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"context_extrema",P(mode:2),"1333"));
    }
    [Fact]
    public void ExactIdentityAndArabicOnly()
    {
        var pack=Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),x=>x.Lessons.Any(y=>y.LessonCode==Code));
        Assert.Equal("ar",Assert.Single(Assert.Single(pack.Lessons,x=>x.LessonCode==Code).Translations).CultureCode);
        var rich=RichLessonContentV2Registry.Find(Code,"ar");
        Assert.NotNull(rich);
        Assert.Equal(Code,rich!.LessonCode);
        Assert.Equal("حل أنظمة المتباينات بالتمثيل البياني",rich.Title);
        Assert.Null(RichLessonContentV2Registry.Find(Code,"en"));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:03:02"));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("US-CCSS-MATH",Code));
        Assert.Equal(Edulytics.Core.Enums.CanonicalLessonContentStatus.Published, pack.Status);
        Assert.True(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
    }
    [Theory]
    [InlineData("linear_membership")]
    [InlineData("region_vertices")]
    [InlineData("region_classification")]
    [InlineData("mixed_membership")]
    [InlineData("lattice_count")]
    [InlineData("polygon_area")]
    [InlineData("context_extrema")]
    public void FixedSeedsAndArabicExactRoute(string suffix)
    {
        var f=Prefix+suffix;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(f));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(f,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(int seed in Enumerable.Range(20261130,4))
        {
            var batch=engine.Generate(Code,Code,[f],ExactSkillQuestionDifficulty.Standard,12,seed,[]).ToArray();
            Assert.NotEmpty(batch);
            foreach(var q in batch)
            {
                Assert.True(ExactSkillContractQuestionEngine.Verify(f,q.Parameters,q.CorrectAnswer));
                Assert.False(ExactSkillContractQuestionEngine.Verify(f,q.Parameters,"999999"));
                Assert.Contains(q.Prompt,c=>c>='\u0600'&&c<='\u06FF');
                Assert.DoesNotContain("Find ",q.Prompt);
                Assert.DoesNotContain("الإجابة:",q.Prompt);
            }
        }
    }
}
