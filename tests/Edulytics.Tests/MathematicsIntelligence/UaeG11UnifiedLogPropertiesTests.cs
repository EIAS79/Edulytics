using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedLogPropertiesTests
{
    const string Prefix="uae.g11.unified.u07.l03.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:07:03";
    static Dictionary<string,int> P(int mode=0,int s=1)=>new(){{"b",3},{"u",-2},{"v",4},{"w",2},{"m",3},{"n",4},{"s",s},{"mode",mode}};
    [Theory]
    [InlineData("fractional_log_coefficients")]
    [InlineData("log_base_from_point")]
    [InlineData("mixed_base_identity")]
    public void SharedEngineAndRenderer(string suffix)
    {
        string f=Prefix+suffix;Assert.True(UaeG11Unit3SystemsQuestions.Supports(f));
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(f));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(f,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var item in engine.Generate(Lesson,Lesson,[f],ExactSkillQuestionDifficulty.Standard,8,20261202,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,"99999999"));
        }
    }
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void RationalExponents(int mode)
    {
        string f=Prefix+"fractional_log_coefficients";var p=P(mode);
        Assert.Equal("-2/3,4/3,-3/4",UaeG11Unit3SystemsQuestions.Solve(f,p));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,"−٤/٦،٨/٦،−٦/٨"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"-2/3,4/3,3/4"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"-2/0,4/3,-3/4"));
        p["m"]=0;Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"-2/3,4/3,-3/4"));
    }
    [Fact]
    public void BaseFromPoint()
    {
        string f=Prefix+"log_base_from_point";
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(),"3"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(s:-1),"2/6"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(s:-1),"3"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(s:-1),"-1/3"));
    }
    [Theory]
    [InlineData(0,"4")]
    [InlineData(1,"3/4")]
    [InlineData(2,"1/32")]
    [InlineData(3,"4/3")]
    public void MixedBaseIdentities(int mode,string expected)
    {
        string f=Prefix+"mixed_base_identity";var p=P(mode);
        Assert.Equal(expected,UaeG11Unit3SystemsQuestions.Solve(f,p));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,expected));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"0"));
    }
    [Theory]
    [InlineData("approx_from_given")]
    [InlineData("expand_coefficients")]
    [InlineData("condense_powers")]
    [InlineData("property_root_set")]
    [InlineData("fractional_property_value")]
    [InlineData("ph_concentration")]
    [InlineData("pressure_rounded")]
    [InlineData("benford_percent")]
    [InlineData("relative_sound")]
    [InlineData("repayment_payment")]
    [InlineData("repayment_months")]
    public void ReusedG10Families(string suffix)
    {
        string f="uae.g10.general.u05.l05."+suffix;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(f));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(f,out _));
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var item in engine.Generate(Lesson,Lesson,[f],ExactSkillQuestionDifficulty.Standard,4,20261202,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,"invalid"));
        }
    }
}
