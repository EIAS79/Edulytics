using Edulytics.Services.Mathematics;
using Edulytics.Core.Mathematics.Practice;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedRealNumberTests
{
    const string Prefix="uae.g11.unified.u01.l02.";
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:01:02";
    static Dictionary<string,int> P(int m,int a=4,int b=5,int c=6)=>new(){{"mode",m},{"a",a},{"b",b},{"c",c}};
    [Theory]
    [InlineData(0,"R,Q,Z,W,N","R,Q,Z,W")]
    [InlineData(1,"W,Z,Q,R","N,W,Z,Q,R")]
    [InlineData(2,"Z,Q,R","Q,R")]
    [InlineData(3,"N,W,Z,Q,R","Q,R")]
    [InlineData(4,"Q,R","Z,Q,R")]
    [InlineData(5,"Q,R","I,R")]
    [InlineData(6,"Q,R","Z,Q,R")]
    [InlineData(7,"Q,R","I,R")]
    [InlineData(8,"N,W,Z,Q,R","I,R")]
    [InlineData(9,"Z,Q,R","N,W,Z,Q,R")]
    [InlineData(10,"I,R","Q,R")]
    [InlineData(11,"Q,R","Z,Q,R")]
    [InlineData(12,"I,R","Q,R")]
    public void CompleteMembership(int m,string good,string bad)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"number_sets",P(m),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"number_sets",P(m),bad));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"number_sets",P(m),good+",R"));
    }
    [Theory]
    [InlineData(0,"-4;1/4","4;1/4")]
    [InlineData(1,"٤؛−١/٤","4;1/4")]
    [InlineData(2,"-4/5;5/4","-4/5;4/5")]
    [InlineData(3,"4/5;-5/4","4/5;5/4")]
    [InlineData(4,"-4.3;10/43","-4.3;0.23")]
    [InlineData(5,"0;لا يوجد","0;1/0")]
    [InlineData(6,"4.3;-10/43","4.3;10/43")]
    [InlineData(7,"-21/5;5/21","-21/5;21/5")]
    public void ExactRationalInverses(int m,string good,string bad)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"rational_inverses",P(m),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"rational_inverses",P(m),bad));
    }
    [Theory]
    [InlineData(0,"-√5;√5/5","√5;√5/5")]
    [InlineData(1,"sqrt(5);-1/sqrt(5)","sqrt(5);1/sqrt(5)")]
    public void RadicalInverses(int m,string good,string bad)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"radical_inverses",P(m),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"radical_inverses",P(m),bad));
    }
    [Theory]
    [InlineData(0,"التجميع","التبديل")]
    [InlineData(2,"التوزيع","التجميع")]
    [InlineData(4,"المعكوس الجمعي","المعكوس الضربي")]
    [InlineData(5,"المعكوس الضربي","المعكوس الجمعي")]
    [InlineData(9,"الانغلاق","المحايد")]
    public void Properties(int m,string good,string bad)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"property_identification",P(m),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"property_identification",P(m),bad));
    }
    [Theory]
    [InlineData("number_sets")]
    [InlineData("rational_inverses")]
    [InlineData("radical_inverses")]
    [InlineData("property_identification")]
    public void FixedSeedsAndRenderer(string family)
    {
        string id=Prefix+family;
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(id,out var contract));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,contract!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(int seed in Enumerable.Range(20261128,4))
        foreach(var item in engine.Generate(Code,Code,[id],ExactSkillQuestionDifficulty.Standard,20,seed,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(id,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(id,item.Parameters,"999999"));
            Assert.Equal(4,item.Parameters.Count);
            Assert.False(item.Parameters.ContainsKey("answer"));
        }
    }
}
