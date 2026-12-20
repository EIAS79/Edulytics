using Edulytics.Core.Curriculum;
using Edulytics.Services.LessonContent;
using Edulytics.Data.Seeding;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedFunctionTests
{
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:02:01";
    const string Prefix="uae.g11.unified.u02.l01.";
    static Dictionary<string,int> P(int mode,int op=0)=>new(){{"mode",mode},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8},{"op",op}};
    [Theory]
    [InlineData("finite_relation",0,"-2,0,3,7;-5,6,8,14;1;1;1")]
    [InlineData("finite_relation",1,"-2,0,3;-5,6,8,14;0;0;0")]
    [InlineData("finite_relation",2,"-2,0,3,7;-5,6,14;1;0;1")]
    [InlineData("finite_relation",3,"-2,0,3,7;-5,6,8,14;1;1;0")]
    [InlineData("finite_relation",6,"-1/5,0,3/10,7/10;-1/2,3/5,4/5,7/5;1;1;1")]
    [InlineData("equation_classification",0,"ℝ;ℝ;1;1;1")]
    [InlineData("equation_classification",1,"ℝ;[-3,∞);1;0;0")]
    [InlineData("equation_classification",2,"ℝ;(-∞,3];1;0;0")]
    [InlineData("equation_classification",3,"[2,2];ℝ;0;0;0")]
    [InlineData("equation_classification",4,"ℝ;ℝ;1;1;1")]
    [InlineData("equation_classification",5,"[-2,∞);ℝ;0;0;0")]
    [InlineData("equation_classification",6,"[-2,2];[-2,2];0;0;0")]
    [InlineData("equation_classification",7,"(-∞,0)∪(0,∞);(-∞,0)∪(0,∞);1;1;0")]
    [InlineData("equation_classification",8,"[0,∞);[0,∞);1;1;0")]
    [InlineData("equation_classification",9,"ℝ;[-3,∞);1;0;0")]
    [InlineData("equation_classification",10,"ℝ;ℝ;1;1;1")]
    [InlineData("equation_classification",11,"(-∞,0];ℝ;0;0;0")]
    [InlineData("equation_classification",12,"[0,∞);ℝ;0;0;0")]
    [InlineData("equation_classification",13,"[-3,∞);ℝ;0;0;0")]
    [InlineData("equation_classification",14,"ℝ;ℝ;1;0;1")]
    [InlineData("equation_classification",15,"[-4,∞);(-∞,0)∪(0,∞);0;0;0")]
    [InlineData("equation_classification",16,"ℝ;ℝ;1;1;1")]
    [InlineData("equation_classification",17,"ℝ;[0,∞);1;0;0")]
    [InlineData("equation_classification",18,"ℝ;ℝ;1;1;1")]
    [InlineData("equation_classification",19,"ℝ;[0,∞);1;0;0")]
    [InlineData("equation_classification",20,"ℝ;ℝ;1;1;1")]
    [InlineData("equation_classification",21,"ℝ;[0,∞);1;0;0")]
    [InlineData("exact_evaluation",0,"-13")]
    [InlineData("exact_evaluation",1,"69")]
    [InlineData("exact_evaluation",2,"253")]
    [InlineData("exact_evaluation",3,"21/25")]
    [InlineData("exact_evaluation",4,"3/22")]
    [InlineData("exact_evaluation",5,"2")]
    [InlineData("exact_evaluation",6,"30")]
    [InlineData("exact_evaluation",7,"55/29")]
    [InlineData("exact_evaluation",8,"1331/45")]
    [InlineData("polynomial_substitution",0,"50,-15,4")]
    [InlineData("polynomial_substitution",1,"50,105,58")]
    [InlineData("polynomial_substitution",2,"50,105,58")]
    [InlineData("implicit_domain",0,"(-∞,0)∪(0,2)∪(2,∞)")]
    [InlineData("implicit_domain",1,"(-∞,-5)∪(-5,-2)∪(-2,∞)")]
    [InlineData("implicit_domain",2,"[2,∞)")]
    [InlineData("implicit_domain",3,"[-2,2]")]
    [InlineData("implicit_domain",4,"(-∞,-2]∪[2,∞)")]
    [InlineData("implicit_domain",5,"(-∞,-2)∪(2,∞)")]
    [InlineData("implicit_domain",6,"(-2,∞)")]
    [InlineData("implicit_domain",7,"(-∞,-4)∪(-4,0)∪(0,∞)")]
    [InlineData("implicit_domain",8,"ℝ")]
    [InlineData("implicit_domain",9,"(-∞,-5)∪(-5,-2)∪(-2,4)∪(4,∞)")]
    [InlineData("implicit_domain",10,"(-∞,-2)∪(-2,4)∪(4,∞)")]
    [InlineData("implicit_domain",11,"(-∞,-2)∪(-2,2)∪(2,∞)")]
    [InlineData("piecewise_value",0,"9")]
    [InlineData("piecewise_value",1,"4")]
    [InlineData("piecewise_value",2,"2/5")]
    [InlineData("piecewise_value",3,"4")]
    [InlineData("piecewise_value",4,"4")]
    [InlineData("interval_notation",0,"(-2,3)")]
    [InlineData("interval_notation",1,"(-∞,3)")]
    [InlineData("interval_notation",2,"(-2,∞)")]
    [InlineData("interval_notation",3,"(-∞,-2)∪(3,∞)")]
    [InlineData("discrete_set_rule",0,"-2,1")]
    [InlineData("discrete_set_rule",1,"2")]
    [InlineData("discrete_set_rule",2,"2002,3")]
    [InlineData("discrete_set_rule",3,"2")]
    [InlineData("discrete_set_rule",4,"2")]
    [InlineData("polynomial_difference_quotient",0,"0")]
    [InlineData("polynomial_difference_quotient",1,"2")]
    [InlineData("polynomial_difference_quotient",2,"4,2")]
    [InlineData("polynomial_difference_quotient",3,"6,6,2")]
    [InlineData("polynomial_difference_quotient",4,"10,20,20,10,2")]
    [InlineData("polynomial_difference_quotient",5,"4,2,3")]
    [InlineData("context_function",0,"32")]
    [InlineData("context_function",1,"32")]
    [InlineData("context_function",2,"4")]
    [InlineData("context_function",3,"2")]
    [InlineData("context_function",4,"11/4")]
    [InlineData("context_function",5,"12")]
    [InlineData("context_function",6,"6")]
    [InlineData("context_function",7,"25/4")]
    [InlineData("context_function",8,"1/9")]
    [InlineData("context_function",9,"44/17")]
    [InlineData("context_function",10,"1")]
    [InlineData("context_function",11,"1/9")]
    [InlineData("function_truth",0,"صحيح")]
    [InlineData("function_truth",1,"خطأ")]
    [InlineData("function_truth",2,"خطأ")]
    [InlineData("function_truth",3,"صحيح")]
    [InlineData("function_truth",4,"صحيح")]
    [InlineData("function_truth",5,"خطأ")]
    [InlineData("function_truth",6,"صحيح")]
    [InlineData("function_truth",7,"خطأ")]
    [InlineData("function_truth",8,"خطأ")]
    [InlineData("rational_substitution",0,"10,15,5,2;(-∞,-2/5)∪(-2/5,∞)")]
    [InlineData("rational_substitution",1,"10,15,25,120,140;(-∞,-14/5)∪(-14/5,-2)∪(-2,∞)")]
    [InlineData("rational_substitution",2,"250,900,1080,432,25,40,-20;(-∞,-2)∪(-2,2/5)∪(2/5,∞)")]
    [InlineData("rational_substitution",3,"2,3,20,32;(-∞,-8/5)∪(-8/5,∞)")]
    [InlineData("rational_substitution",4,"1,4,5,6;(-∞,-6/5)∪(-6/5,∞)")]
    [InlineData("radical_substitution",0,"2,25,60,27;(-∞,-9/5]∪[-3/5,∞)")]
    [InlineData("radical_substitution",1,"6,5,6")]
    [InlineData("radical_substitution",2,"50")]
    [InlineData("radical_substitution",3,"2,5,6")]
    [InlineData("rational_difference_quotient",0,"-2,3")]
    [InlineData("rational_difference_quotient",1,"2,3")]
    [InlineData("rational_difference_quotient",2,"2,3")]
    [InlineData("rational_difference_quotient",3,"2,3")]
    [InlineData("rational_difference_quotient",4,"2,3")]
    [InlineData("rational_difference_quotient",5,"2,3")]
    [InlineData("rational_difference_quotient",6,"-2,3")]
    [InlineData("rational_difference_quotient",7,"-2,3,4")]
    [InlineData("rational_difference_quotient",8,"-2,3,4")]
    [InlineData("radical_difference_quotient",0,"2,3")]
    [InlineData("radical_difference_quotient",1,"2,3")]
    [InlineData("radical_difference_quotient",2,"2,3")]
    [InlineData("symbolic_input_expansion",0,"6")]
    [InlineData("symbolic_input_expansion",1,"2,4")]
    [InlineData("symbolic_input_expansion",2,"2,4")]
    [InlineData("symbolic_input_expansion",3,"2,4")]
    [InlineData("symbolic_input_expansion",4,"2,4")]
    [InlineData("symbolic_input_expansion",5,"2,3,4")]
    [InlineData("graph_classification",0,"0,1,2")]
    [InlineData("graph_classification",1,"0,1")]
    [InlineData("graph_classification",2,"1,2,3")]
    [InlineData("graph_classification",3,"1")]
    [InlineData("graph_classification",4,"0")]
    [InlineData("graph_classification",5,"1")]
    [InlineData("graph_classification",6,"0")]
    [InlineData("graph_classification",7,"1")]
    [InlineData("context_domain",0,"[0,2]")]
    [InlineData("context_domain",1,"(0,∞)")]
    [InlineData("context_domain",2,"[0,9]")]
    [InlineData("context_domain",3,"[2002,2005]")]
    [InlineData("geometry_function_model",0,"1/3;[6,18]")]
    [InlineData("geometry_function_model",1,"3;[2,6]")]
    [InlineData("geometry_function_model",2,"1/4;(0,∞)")]
    public void OriginalFunctionGoldens(string name,int mode,string expected)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode),expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+name,P(mode),"999999"));
    }
    [Fact]
    public void DomainEndpointsArabicNumbersAndIndependentSymbolicChecks()
    {
        string d=Prefix+"implicit_domain";
        Assert.True(ExactSkillContractQuestionEngine.Verify(d,P(4),"(-∞,−٢]∪[٢,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(d,P(4),"(-∞,-2)∪(2,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(d,P(5),"(-∞,-2]∪[2,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(d,P(5),"ℝ"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(d,P(0),"(-∞,0)∪(0,∞)"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"exact_evaluation",P(3),"٠٫٨٤"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"piecewise_value",P(0,1),"-4"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"piecewise_value",P(0,2),"-25"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"piecewise_value",P(0,3),"28"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"piecewise_value",P(0,1),"13"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"polynomial_substitution",P(1),"50,105,59"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"rational_substitution",P(0),"10,15,5,2;ℝ"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"radical_substitution",P(0),"2,25,60,27;(-∞,-9/5)∪(-3/5,∞)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"finite_relation",P(1),"-2,0,3;-5,6,8,14;1;0;0"));
        var p=P(4);p["g"]=3;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"symbolic_input_expansion",p,"2,10,20,20,10,2,4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"symbolic_input_expansion",p,"2,10,20,20,10,3,3"));
        var invalid=P(0);invalid["op"]=99;
        Assert.False(ExactSkillContractQuestionEngine.Verify(d,invalid,"ℝ"));
    }
    [Theory]
    [InlineData("finite_relation")]
    [InlineData("equation_classification")]
    [InlineData("exact_evaluation")]
    [InlineData("polynomial_substitution")]
    [InlineData("implicit_domain")]
    [InlineData("piecewise_value")]
    [InlineData("interval_notation")]
    [InlineData("discrete_set_rule")]
    [InlineData("polynomial_difference_quotient")]
    [InlineData("context_function")]
    [InlineData("function_truth")]
    [InlineData("rational_substitution")]
    [InlineData("radical_substitution")]
    [InlineData("rational_difference_quotient")]
    [InlineData("radical_difference_quotient")]
    [InlineData("symbolic_input_expansion")]
    [InlineData("graph_classification")]
    [InlineData("context_domain")]
    [InlineData("geometry_function_model")]
    public void FixedSeedsArabicSourceNoAnswerLeak(string name)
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
    public void SourceIdentityArabicOnlyAndNativeVisuals()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Code));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:02:01"));
        var pack=Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),x=>x.Lessons.Any(y=>y.LessonCode==Code));
        Assert.Equal("ar",Assert.Single(Assert.Single(pack.Lessons,x=>x.LessonCode==Code).Translations).CultureCode);
        Assert.Equal(Edulytics.Core.Enums.CanonicalLessonContentStatus.Published, pack.Status);
        Assert.True(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
        var rich=RichLessonContentV2Registry.Find(Code,"ar")!;
        Assert.Equal("العلاقات والدوال",rich.Title);
        Assert.Null(RichLessonContentV2Registry.Find(Code,"en"));
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:GENERAL:02:01","ar"));
        Assert.Contains(rich.WorkedExamples,x=>x.Title.EndsWith("COOLDOWN"));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="unit2-mapping-v1");
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="unit2-function-graph-v1"&&x.Rows.Any(r=>r.Cells[0]=="region"));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="unit2-function-graph-v1"&&x.Rows.Any(r=>r.Cells[0]=="open"));
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="compound-intervals-v1");
        Assert.Contains(rich.Visuals,x=>x.PrimaryLabel=="unit2-right-triangle");
    }
}
