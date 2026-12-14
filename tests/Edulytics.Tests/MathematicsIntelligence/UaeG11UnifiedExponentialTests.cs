using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11UnifiedExponentialTests
{
    const string Prefix="uae.g11.unified.u07.l01.";
    const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:07:01";
    static Dictionary<string,int> P(int mode=1,int rate=500,int n=12,int t=2)=>new(){{"b",2},{"a",-2},{"h",1},{"k",3},{"c",mode},{"principal",1000},{"rate",rate},{"n",n},{"t",t}};
    [Theory]
    [InlineData("transformed_profile")]
    [InlineData("periodic_cashflow")]
    [InlineData("exponential_value")]
    public void SharedEngineAndRenderer(string suffix)
    {
        string f=Prefix+suffix;
        Assert.True(UaeG11Unit3SystemsQuestions.Supports(f));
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
    [InlineData(1,"3,-1,-1,1,1,2.0000,1.5850,-1")]
    [InlineData(-1,"3,-1,1,1,1,-1.0000,0.4150,1")]
    public void ProfileIndependentExpected(int c,string expected)
    {
        string f=Prefix+"transformed_profile";var p=P(c);
        Assert.Equal(expected,UaeG11Unit3SystemsQuestions.Solve(f,p));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,expected));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"3,1,-1,1,1,2,1.5850,-1"));
    }
    [Fact]
    public void FinancialZeroRateAndArabicDigits()
    {
        var p=P(0,0,4,2);
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"periodic_cashflow",p,"٨٠٠٠"));
        p["c"]=1;
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"periodic_cashflow",p,"١٢٥،١٠٠٠"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"periodic_cashflow",p,"125,999"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"exponential_value",p,"1000"));
        p["n"]=0;
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"exponential_value",p,"1000"));
    }
    [Fact]
    public void ExactPeriodicAndContinuousExamples()
    {
        var p=P(0,500,1,2);
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"exponential_value",p,"1102.50"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"periodic_cashflow",p,"2050.00"));
        p["c"]=1;
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"exponential_value",p,"1105.17"));
        Assert.False(UaeG11Unit3SystemsQuestions.Verify(Prefix+"exponential_value",p,"1105.16"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"periodic_cashflow",p,"537.80,1075.61"));
        p["c"]=2;
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"exponential_value",p,"904.84"));
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"periodic_cashflow",p,"1034.85"));
        p["c"]=4;
        Assert.True(UaeG11Unit3SystemsQuestions.Verify(Prefix+"exponential_value",p,"902.50"));
    }
    [Fact]
    public void BoundedModesWrittenNotRun()
    {
        foreach(string suffix in new[]{"transformed_profile","periodic_cashflow","exponential_value"})
        {
            string f=Prefix+suffix;int[] modes=suffix=="transformed_profile"?[-3,-2,-1,1,2,3]:suffix=="periodic_cashflow"?[0,1,2]:[0,1,2,3,4,5,6,7,8];
            foreach(int mode in modes)
            foreach(int b in new[]{0,2,5})
            foreach(int rate in new[]{1,500,800})
            {
                var p=P(mode,rate,12,3);p["b"]=b;
                string expected=UaeG11Unit3SystemsQuestions.Solve(f,p);
                Assert.True(UaeG11Unit3SystemsQuestions.Verify(f,p,expected));
                Assert.False(UaeG11Unit3SystemsQuestions.Verify(f,p,"invalid"));
            }
        }
    }
}
