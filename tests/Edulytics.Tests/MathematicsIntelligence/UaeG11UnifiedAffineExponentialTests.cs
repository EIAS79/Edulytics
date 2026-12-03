using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedAffineExponentialTests
{
    private const string P="uae.g11.unified.u07.l05.";
    [Theory]
    [InlineData("same_base_affine_equation")]
    [InlineData("same_base_affine_inequality")]
    [InlineData("compound_exponential_interval")]
    public void DispatchAndAnswerContract(string suffix)
    {
        var family=P+suffix;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        string lesson="PED:UAE-MOE-MATH:L11:UNIFIED:07:05";
        foreach(var seed in new[]{46,135,136,20261203})
        {
            var items=engine.Generate(lesson,lesson,[family],ExactSkillQuestionDifficulty.Standard,4,seed,[]);
            Assert.NotEmpty(items);
            foreach(var q in items)
            {
                Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
            }
        }
    }
    [Fact]
    public void ExactSameBaseAndDirection()
    {
        var p=new Dictionary<string,int>{{"b",2},{"d",1},{"k",3},{"l",1},{"n",1},{"q",7},{"s",1},{"op",0}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(P+"same_base_affine_equation",p,"3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(P+"same_base_affine_equation",p,"4"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(P+"same_base_affine_inequality",p,"(-inf,3)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(P+"same_base_affine_inequality",p,"(-inf,3]"));
        p["b"]=2;p["d"]=3;p["s"]=2;
        Assert.True(ExactSkillContractQuestionEngine.Verify(P+"same_base_affine_inequality",p,"(3,inf)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(P+"same_base_affine_inequality",p,"(-inf,3)"));
        p["d"]=1;p["k"]=-2;p["l"]=-1;p["n"]=1;p["q"]=-3;p["op"]=3;
        Assert.True(ExactSkillContractQuestionEngine.Verify(P+"same_base_affine_inequality",p,"(-inf,4]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(P+"same_base_affine_inequality",p,"[4,inf)"));
    }
    [Fact]
    public void CompoundEndpointsSwapWhenDecreasing()
    {
        var p=new Dictionary<string,int>{{"b",2},{"inv",0},{"m",1},{"n",0},{"lo",8},{"hi",32},{"den",1},{"op",2}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(P+"compound_exponential_interval",p,"(3,5]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(P+"compound_exponential_interval",p,"[3,5]"));
        p["inv"]=1;
        Assert.True(ExactSkillContractQuestionEngine.Verify(P+"compound_exponential_interval",p,"[-5,-3)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(P+"compound_exponential_interval",p,"(-5,-3]"));
        p["inv"]=2;p["lo"]=2;p["hi"]=9;p["m"]=-1;p["n"]=2;p["op"]=3;
        Assert.True(ExactSkillContractQuestionEngine.Verify(P+"compound_exponential_interval",p,"[-0.19722,1.30685]"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(P+"compound_exponential_interval",p,"[-0.19721,1.30685]"));
    }
}
