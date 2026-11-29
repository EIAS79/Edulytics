using Edulytics.Services.Mathematics;
using Edulytics.Core.Mathematics.Practice;

namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedEquationExactTests
{
    const string Prefix="uae.g11.unified.u01.l03.";
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:01:03";
    static Dictionary<string,int> P(int m)=>new(){{"mode",m},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8}};
    [Theory]
    [InlineData(0,"5")]
    [InlineData(1,"-5")]
    [InlineData(2,"-2")]
    [InlineData(3,"-3/2")]
    [InlineData(4,"-1/2")]
    [InlineData(5,"-7/2")]
    [InlineData(6,"41/24")]
    [InlineData(7,"-13/10")]
    [InlineData(8,"-26/11")]
    [InlineData(9,"-42/29")]
    [InlineData(10,"-10/7")]
    [InlineData(11,"-2/3")]
    [InlineData(12,"64/27")]
    [InlineData(13,"8")]
    [InlineData(14,"-2")]
    [InlineData(15,"-13/18")]
    [InlineData(16,"1")]
    [InlineData(17,"-8")]
    [InlineData(19,"15/7")]
    [InlineData(20,"8/25")]
    [InlineData(21,"-6")]
    [InlineData(22,"40/77")]
    [InlineData(23,"40/13")]
    [InlineData(24,"-1/2")]
    [InlineData(25,"2")]
    [InlineData(26,"-3/2")]
    [InlineData(27,"19/12")]
    [InlineData(28,"1/2")]
    public void IndependentGoldens(int mode,string good)
    {
        var p=P(mode);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"solve_exact_equation",p,good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"solve_exact_equation",p,"999999"));
    }
    [Theory]
    [InlineData("solve_exact_equation")]
    [InlineData("equality_property")]
    [InlineData("equation_context_value")]
    [InlineData("equation_context_pair")]
    [InlineData("related_expression_value")]
    [InlineData("equation_solution_kind")]
    [InlineData("absolute_distance_table")]
    public void FixedSeedsAndRegistration(string name)
    {
        var f=Prefix+name;var engine=new ExactSkillContractQuestionEngine();
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(f,out _));
        foreach(int seed in Enumerable.Range(20261129,4))
        foreach(var item in engine.Generate(Code,Code,[f],ExactSkillQuestionDifficulty.Standard,name=="absolute_distance_table"?4:20,seed,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,"999999"));
            Assert.Contains(item.Prompt,ch=>ch is >= '\u0600' and <= '\u06ff');
            Assert.False(item.Parameters.ContainsKey("answer"));
        }
    }
    [Fact]
    public void AbsoluteDistanceTableOrderAndSigns()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"absolute_distance_table",P(0),"٤،٣،٢،١،٠،١،٢،٣،٤"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"absolute_distance_table",P(0),"-4,3,2,1,0,1,2,3,4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"absolute_distance_table",P(0),"4,3,2,1,0,1,2,3"));
    }
    [Fact]
    public void BoundariesAndArabicDigits()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"solve_exact_equation",P(3),"−٣/٢"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"solve_exact_equation",P(19),"0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"solve_exact_equation",P(18),"0")); // zero net coefficient not generated
        var f=P(18); f["c"]=3; // 2/3−3/6=1/6; rhs=1/5+1/8=13/40
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"solve_exact_equation",f,"39/20"));
        var q=P(0);q["a"]=0;
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"solve_exact_equation",q,"3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"equation_solution_kind",P(0),"جميع الأعداد الحقيقية"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"equation_solution_kind",P(1),"لا حل"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"equation_solution_kind",P(1),"جميع الأعداد الحقيقية"));
    }
}
