using Edulytics.Services.Mathematics;
using Edulytics.Core.Mathematics.Practice;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedRealOrderingTests
{
    const string Prefix="uae.g11.unified.u01.l02.";
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:01:02";
    static Dictionary<string,int> P(int m)=>new(){{"mode",m},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8}};
    [Theory]
    [InlineData(0,"2.47","2.5")]
    [InlineData(1,"sqrt(61010/10000)","sqrt(25/4)")]
    [InlineData(2,"16/5","13/4")]
    [InlineData(3,"√10","sqrt(9)")]
    [InlineData(4,"3.005","3")]
    [InlineData(5,"sqrt(901/100)","sqrt(9)")]
    public void StrictWitness(int mode,string good,string bad)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"interval_witness",P(mode),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"interval_witness",P(mode),bad));
    }
    [Theory]
    [InlineData(0,"2*(3+4+5+6+8+4+3);2*3+2*4+2*5+2*6+2*8+2*4+2*3")]
    [InlineData(1,"2*(3+4);3*2+4*2")]
    [InlineData(2,"600*(0.02+0.03+0.04+0.05);600*2/100+600*3/100+600*4/100+600*5/100")]
    [InlineData(3,"2*(1+2);2*1+2*2")]
    [InlineData(4,"5/2*(3+4+5);2.5*3+2.5*4+2.5*5")]
    public void DistributiveForms(int mode,string good)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"distributive_expression_forms",P(mode),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"distributive_expression_forms",P(mode),"12;12"));
    }
    [Fact]
    public void OrderAndDuplicateRejection()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"order_real_numbers",P(0),"A,B,C,D,E,F,G,H"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"order_real_numbers",P(0),"A,B,C,D,F,E,G,H"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"order_real_numbers",P(0),"A,B,C,D,E,F,G,G"));
    }
    [Fact]
    public void FullTableAndOddRoot()
    {
        const string answer="A:Z,Q,R;B:I,R;C:W,Z,Q,R;D:Q,R;E:Q,R;F:I,R;G:N,W,Z,Q,R;H:N,W,Z,Q,R";
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"classify_real_number_table",P(0),answer));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"classify_real_number_table",P(0),answer.Replace("C:W","C:N,W")));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"odd_root_classification",P(2),"C"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"odd_root_classification",P(2),"D"));
    }
    [Theory]
    [InlineData("classify_real_number_table")]
    [InlineData("odd_root_classification")]
    [InlineData("order_real_numbers")]
    [InlineData("interval_witness")]
    [InlineData("distributive_expression_forms")]
    public void FixedSeeds(string name)
    {
        string f=Prefix+name;var engine=new ExactSkillContractQuestionEngine();
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(f,out _));
        foreach(int seed in Enumerable.Range(20261129,4))
        foreach(var item in engine.Generate(Code,Code,[f],ExactSkillQuestionDifficulty.Standard,20,seed,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,"999999"));
        }
    }
}
