using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedLogarithmicTests
{
    const string Prefix="uae.g11.unified.u07.l02.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:07:02";
    static Dictionary<string,int> P(int b=2,int a=-1,int h=2,int k=1,int c=-1,int s=1,int x=20,int mode=0)
        =>new(){{"b",b},{"a",a},{"h",h},{"k",k},{"c",c},{"s",s},{"x",x},{"mode",mode}};
    [Theory]
    [InlineData("signed_log_profile")]
    [InlineData("log_domain_value")]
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
    [Fact]
    public void ReflectedArgumentAndDomain()
    {
        string f=Prefix+"signed_log_profile";
        var p=P();Assert.Equal("2,-1,1,0.0000,1,0.0000,1",UaeG11Unit3SystemsQuestions.Solve(f,p));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,"٢،−١،١،٠،١،٠،١"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"2,1,1,0,1,0,1"));
        p=P(a:1,h:0,k:0,c:1);Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,"0,1,1,1,0,0,-1"));
        p["s"]=-1;Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,"0,1,-1,1,0,0,1"));
        p["c"]=0;Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"0,1,-1,1,0,0,1"));
    }
    [Fact]
    public void DefinitionIdentityAndInvalidArguments()
    {
        string f=Prefix+"log_domain_value";
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(x:100,mode:0),"1"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(x:10,mode:1),"0"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(x:0,mode:2),"غير معرف"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(x:0,mode:2),"0"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(x:1,mode:3),"غير معرف"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(x:-7,mode:4),"-7"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(x:37,mode:5),"3.7"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,P(b:2,s:-1,x:80,mode:6),"-3"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,P(b:2,s:-1,x:80,mode:6),"3"));
    }
    [Theory]
    [InlineData("uae.g10.general.u05.l03.evaluate_rational")]
    [InlineData("uae.g10.general.u05.l03.convert_exponential")]
    [InlineData("uae.g10.general.u05.l03.convert_logarithmic")]
    [InlineData("uae.g10.general.u05.l03.domain_boundary")]
    [InlineData("uae.g10.general.u05.l03.inverse_shift")]
    [InlineData("uae.g10.general.u05.l06.common_log_rounded")]
    [InlineData("uae.g10.general.u05.l07.ln_value")]
    public void ExistingFamiliesRemainShared(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out _));
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var item in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,4,20261202,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,item.Parameters,"invalid"));
        }
    }
}
