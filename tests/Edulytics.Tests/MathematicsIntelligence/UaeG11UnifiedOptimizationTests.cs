using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
using Edulytics.Data.Seeding;
using System.Text.Json;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedOptimizationTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:03:03";
    const string Prefix="uae.g11.unified.u03.l03.";
    static Dictionary<string,int> P(int a=1,int b=2,int m=2,int k=3,int c=12,int d=4,int u=2,int v=3,int mode=0)
        =>new(){{"a",a},{"b",b},{"m",m},{"k",k},{"c",c},{"d",d},{"u",u},{"v",v},{"mode",mode}};

    [Fact]
    public void BoundedTriangleTieAndFractionalTrapezoid()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_extrema",P(),"8,20,1,2,7,2,1,2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_extrema",P(),"٨،٢٠،١،٢،١،٦،١،٢"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_extrema",P(),"8,20,1,2,7,2,1,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_extrema",P(),"8,20,1,2,4,4,1,2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_extrema",P(mode:1,u:3,v:1),"5,55/3,1,2,5,10/3,1,1"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_extrema",P(mode:1,u:3,v:1),"5,55/3,1,2,5,10/0,1,1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"bounded_extrema",P(mode:4,u:1,v:1),"3,15,1,2,7,8,2,2"));
    }

    [Fact]
    public void UnboundedRegionCanHaveZeroOneOrTwoFiniteExtrema()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"unbounded_extrema",P(),"1,8,1,2,0,0,0,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"unbounded_extrema",P(),"1,8,1,2,1,8,1,2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"unbounded_extrema",P(mode:1,u:2,v:0),"1,2,1,2,1,10,5,2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"unbounded_extrema",P(mode:2,u:2,v:-1),"0,0,0,0,0,0,0,0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"unbounded_extrema",P(mode:3,u:1,v:-1),"1,-6,1,7,1,-2,1,3"));
    }

    [Theory]
    [InlineData(0,"-1,2")]
    [InlineData(1,"1,2")]
    [InlineData(2,"-1,-2")]
    [InlineData(3,"1,-2")]
    [InlineData(4,"1,3")]
    [InlineData(5,"-1,0")]
    public void ParameterRangeAndEqualityBoundary(int mode,string answer)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_range",P(mode:mode),answer));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_range",P(mode:mode),"0,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_range",P(mode:mode),"1,999"));
    }

    [Fact]
    public void IntegerContextChecksFeasibilityAndGlobalObjective()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"integer_context",P(),"6,0,12"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"integer_context",P(),"0,4,12"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"integer_context",P(),"5,1,13"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"integer_context",P(),"3/2,3,12"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"integer_context",P(mode:1),"5,3,19"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"integer_context",P(mode:1),"4,4,20"));
    }

    [Fact]
    public void CurvedBoundaryNeedsAnInteriorCriticalPoint()
    {
        var p=P(m:1,u:1,v:2);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"nonlinear_extrema",p,"-7,65/8,-1,3,1/4,-63/16"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"nonlinear_extrema",p,"-7,8,-1,3,0,-4"));
        // Reverse objective is -x+2y, so (1,3) gives 5, not 7.
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"nonlinear_extrema",P(m:1,u:1,v:2,mode:1),"-65/8,5,1/4,-63/16,1,3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"nonlinear_extrema",P(m:1,u:1,v:2,mode:1),"-65/8,7,1/4,-63/16,1,3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"nonlinear_extrema",P(m:1,u:2,v:2),"0,0,0,0,0,0"));
    }

    [Fact]
    public void ExistingLinearProgrammingAndAreaFamiliesRemainAvailable()
    {
        var p=new Dictionary<string,int>{{"a",2},{"b",3},{"k",2},{"p",1},{"q",2},{"mode",0}};
        Assert.True(ExactSkillContractQuestionEngine.Verify("uae.g10.general.u03.l03.optimal_objective_value",p,"8"));
        Assert.True(ExactSkillContractQuestionEngine.Verify("uae.g10.general.u03.l03.unique_optimal_vertex",p,"2"));
        var area=new Dictionary<string,int>{{"a",1},{"b",2},{"m",2},{"k",3},{"c",12},{"d",4},{"mode",0},{"flags",0},{"x",2},{"y",2},{"u",4},{"v",2}};
        Assert.True(ExactSkillContractQuestionEngine.Verify("uae.g11.unified.u03.l02.polygon_area",area,"12"));
    }

    [Fact]
    public void ExactIdentityArabicOnlyAndSourceVisualAlignment()
    {
        var pack=Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),x=>x.Lessons.Any(y=>y.LessonCode==Code));
        Assert.Equal("ar",Assert.Single(Assert.Single(pack.Lessons,x=>x.LessonCode==Code).Translations).CultureCode);
        var rich=RichLessonContentV2Registry.Find(Code,"ar");
        Assert.NotNull(rich);
        Assert.Equal(Code,rich!.LessonCode);
        Assert.Equal("إيجاد الحل الأمثل بالبرمجة الخطية",rich.Title);
        Assert.Null(RichLessonContentV2Registry.Find(Code,"en"));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:03:03"));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("US-CCSS-MATH",Code));
        Assert.Equal(Edulytics.Core.Enums.CanonicalLessonContentStatus.Published, pack.Status);
        Assert.True(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
        static JsonElement Prop(JsonElement e,string name)=>e.EnumerateObject().Single(p=>string.Equals(p.Name,name,StringComparison.OrdinalIgnoreCase)).Value;
        var visuals=Prop(JsonSerializer.SerializeToElement(rich),"Visuals").EnumerateArray().ToArray();
        var level=Assert.Single(visuals,v=>Prop(v,"Title").GetString()=="خطوط مستوى الربح المتوازية");
        Assert.Contains(Prop(level,"Rows").EnumerateArray(),r=>Prop(r,"Cells").EnumerateArray().Select(c=>c.GetString()).SequenceEqual(new[]{"closed","600","1200"}));
        Assert.Equal(4200,3*600+2*1200);
        Assert.Contains(visuals,v=>Prop(v,"Title").GetString()=="منطقة حل بحدود منحنية"&&Prop(v,"Rows").EnumerateArray().Any(r=>Prop(r,"Cells").EnumerateArray().Select(c=>c.GetString()).SequenceEqual(new[]{"closed","0.25","-3.9375"})));
    }

    [Theory]
    [InlineData("bounded_extrema")]
    [InlineData("unbounded_extrema")]
    [InlineData("parameter_range")]
    [InlineData("integer_context")]
    [InlineData("nonlinear_extrema")]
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
                Assert.DoesNotContain("CorrectAnswer",q.Prompt);
            }
        }
    }
}
