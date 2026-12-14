using Edulytics.Services.Mathematics;
using Edulytics.Core.Mathematics.Practice;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedRealDistributionTests
{
    const string Prefix="uae.g11.unified.u01.l02.";
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:01:02";
    static Dictionary<string,int> P(int m)=>new(){{"mode",m},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8}};
    [Theory]
    [InlineData(0,"6x-8y","7x-8y")]
    [InlineData(1,"36x-32y","36x+32y")]
    [InlineData(2,"24x-32y","-24x-32y")]
    [InlineData(3,"27/10x+2/5y","27/10x-2/5y")]
    [InlineData(4,"3/10x-18/5y","3/10x+18/5y")]
    [InlineData(5,"-36x-8y-40z","-36x-8y+40z")]
    [InlineData(6,"78/5x-77/5y","78/5x+77/5y")]
    [InlineData(7,"-36x-8y+40z","-36x-8y-40z")]
    [InlineData(8,"-6x-2y","6x-2y")]
    [InlineData(9,"-24x-32y","24x-32y")]
    [InlineData(10,"36x-48y","36x+48y")]
    [InlineData(11,"-36x+32y","-36x-32y")]
    public void LinearGoldens(int mode,string good,string bad)
    {
        string f=Prefix+"signed_fractional_distribution";
        Assert.True(ExactSkillContractQuestionEngine.Verify(f,P(mode),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(mode),bad));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(mode),good+"+x"));
    }
    [Theory]
    [InlineData(0,"66")]
    [InlineData(1,"57/2")]
    [InlineData(2,"14")]
    [InlineData(3,"84")]
    [InlineData(4,"6")]
    [InlineData(5,"7")]
    [InlineData(6,"0")]
    [InlineData(7,"30")]
    [InlineData(8,"173/6")]
    public void ContextGoldens(int mode,string good)
    {
        string f=Prefix+"distributive_context_value";
        Assert.True(ExactSkillContractQuestionEngine.Verify(f,P(mode),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(f,P(mode),"999"));
    }
    [Fact]
    public void DefinedExpression()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"defined_expression_multiple",P(0),"٢٠u"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"defined_expression_multiple",P(0),"10u"));
    }
    [Fact]
    public void NegativeDecimalInverses()
    {
        var p=new Dictionary<string,int>{{"mode",6},{"a",4},{"b",5},{"c",6}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"rational_inverses",p,"4.3;-10/43"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"rational_inverses",p,"4.3;10/43"));
    }
    [Theory]
    [InlineData("signed_fractional_distribution")]
    [InlineData("distributive_context_value")]
    [InlineData("defined_expression_multiple")]
    public void FixedSeeds(string name)
    {
        var engine=new ExactSkillContractQuestionEngine();
        string f=Prefix+name;
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(f,out _));
        foreach(int seed in Enumerable.Range(20261129,4))
        foreach(var item in engine.Generate(Code,Code,[f],ExactSkillQuestionDifficulty.Standard,20,seed,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,"999999"));
            Assert.Equal(7,item.Parameters.Count);
        }
    }
}
