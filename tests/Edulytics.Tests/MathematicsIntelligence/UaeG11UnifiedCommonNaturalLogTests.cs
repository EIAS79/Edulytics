using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedCommonNaturalLogTests
{
    const string Prefix="uae.g11.unified.u07.l04.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:07:04";
    static Dictionary<string,int> P(int op=0)=>new(){{"b",2},{"a",1},{"r",1},{"s",3},{"h",2},{"k",1},{"c",2},{"op",op}};
    [Theory]
    [InlineData("cross_base_log_intersection")]
    [InlineData("cross_base_log_interval")]
    [InlineData("shifted_log_power_interval")]
    [InlineData("ln_reciprocal_argument_interval")]
    public void RoutedAndVerified(string suffix)
    {
        string f=Prefix+suffix;
        Assert.True(UaeG11Unit3SystemsQuestions.Supports(f));
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(f));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(f,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var item in engine.Generate(Lesson,Lesson,[f],ExactSkillQuestionDifficulty.Standard,12,20261202,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,"(-∞,∞)"));
        }
    }
    [Fact]
    public void BothCrossBaseRootsRequired()
    {
        string f=Prefix+"cross_base_log_intersection";
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(),"٣،١"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(),"1,1"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(),"1"));
    }
    [Fact]
    public void CrossBaseDomainAndBrackets()
    {
        string f=Prefix+"cross_base_log_interval";
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(3),"(1/3,1]∪[3,∞)"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(3),"[1/3,1]∪[3,∞)"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(0),"(1,3)"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(0),"[1,3]"));
    }
    [Fact]
    public void PowerHoleAndReciprocalArgument()
    {
        string f=Prefix+"shifted_log_power_interval";
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(1),"[-0.71828,2)∪(2,4.71828]"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(1),"[-0.71828,4.71828]"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(1),"[-0.71828,2]∪(2,4.71828]"));
        f=Prefix+"ln_reciprocal_argument_interval";
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(1),"(2,9.38906]"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(1),"[2,9.38906]"));
        var p=P();p["k"]=0;Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"(2,9.38906)"));
    }
}
