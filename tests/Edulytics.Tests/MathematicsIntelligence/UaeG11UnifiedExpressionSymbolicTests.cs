using Edulytics.Services.Mathematics;
using Edulytics.Core.Mathematics.Practice;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedExpressionSymbolicTests
{
    const string Family="uae.g11.unified.u01.l01.source_symbolic";
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:01:01";
    static Dictionary<string,int> P(int m,int a,int b,int c)=>new(){{"mode",m},{"a",a},{"b",b},{"c",c}};

    [Theory]
    [InlineData(0,3,4,1,"3x^2+12x","3x^2+4x")]
    [InlineData(1,2,3,1,"12س³","6س³")]
    [InlineData(2,5,7,1,"-7x+500","7x+500")]
    [InlineData(0,1,2,1,"س²+٢س","س²+٣س")]
    [InlineData(3,2,3,4,"6√6","-6√6")]
    [InlineData(3,2,3,4,"٦sqrt(٦)","15")]
    [InlineData(3,1,2,3,"6","5")]
    [InlineData(4,1,1,1,"(ad+bc)/(2bd)","(ad+bc)/(bd)")]
    [InlineData(4,2,3,1,"(٦cb+٤da)/(٤db)","(3ad+2bc)/(2bd)")]
    public void IndependentGoldens(int m,int a,int b,int c,string good,string bad)
    {
        var p=P(m,a,b,c);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Family,p,good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Family,p,bad));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Family,P(5,a,b,c),good));
    }

    [Fact]
    public void StructuredInteractionAndFixedSeeds()
    {
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(Family,out var interaction));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        var modes=new HashSet<int>();
        foreach(int seed in Enumerable.Range(20261128,8))
        foreach(var item in engine.Generate(Code,Code,[Family],ExactSkillQuestionDifficulty.Standard,20,seed,[]))
        {
            modes.Add(item.Parameters["mode"]);
            Assert.Equal(4,item.Parameters.Count);
            Assert.True(ExactSkillContractQuestionEngine.Verify(Family,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(Family,item.Parameters,"999999"));
        }
        Assert.Equal(Enumerable.Range(0,5),modes.OrderBy(x=>x));
    }
}
