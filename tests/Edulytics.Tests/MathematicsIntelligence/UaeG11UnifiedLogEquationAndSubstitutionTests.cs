using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
using System.Globalization;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedLogEquationAndSubstitutionTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:07:05";
    private const string G10="uae.g10.general.u05.l04.";
    private const string Sub="uae.g11.unified.u07.l05.exponential_substitution_root_set";
    static Dictionary<string,int> LogP()=>new(){{"b",2},{"m",1},{"n",2},{"dir",1},{"op",0},
        {"a",1},{"c",-3},{"d",-1},{"e",2},{"r",4},{"s",-3},{"z",5}};
    static Dictionary<string,int> ExpP(int r,int s,int m=1,int mode=0)=>new()
        {{"r",r},{"s",s},{"a",2},{"m",m},{"mode",mode}};

    [Theory]
    [InlineData(G10+"direct_rational",LessonPracticeInteractionKind.FractionEntry)]
    [InlineData(G10+"quadratic_root_set",LessonPracticeInteractionKind.StructuredEntry)]
    [InlineData(G10+"one_side_interval",LessonPracticeInteractionKind.StructuredEntry)]
    [InlineData(G10+"two_sides_interval",LessonPracticeInteractionKind.StructuredEntry)]
    [InlineData(Sub,LessonPracticeInteractionKind.StructuredEntry)]
    public void DispatchAndRejectMalformed(string family,LessonPracticeInteractionKind kind)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction));
        Assert.Equal(kind,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(int seed in new[]{46,125,20261203})
        {
            var tasks=engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,4,seed,[]);
            Assert.NotEmpty(tasks);
            foreach(var q in tasks)
            {
                Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,""));
                if(family==Sub)
                {
                    var p=q.Parameters;
                    int a=p["a"],b=-a*(p["r"]+p["s"]),c=a*p["r"]*p["s"];
                    var roots=Enumerable.Range(1,6).Where(u=>a*u*u+b*u+c==0).ToArray();
                    string independent=roots.Length==0?"\u2205":string.Join(",",roots.Select(u=>
                        Math.Round(Math.Log(u)/p["m"],5,MidpointRounding.AwayFromZero).ToString("F5",CultureInfo.InvariantCulture)));
                    Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,independent));
                }
            }
        }
    }

    [Fact]
    public void LogDomainAndBaseDirection()
    {
        var p=LogP();
        Assert.True(ExactSkillContractQuestionEngine.Verify(G10+"one_side_interval",p,"(3,7)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(G10+"one_side_interval",p,"[3,7)"));
        p["op"]=1;
        Assert.True(ExactSkillContractQuestionEngine.Verify(G10+"one_side_interval",p,"(3,7]"));
        p["dir"]=0;
        Assert.True(ExactSkillContractQuestionEngine.Verify(G10+"one_side_interval",p,"[13/4,inf)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(G10+"one_side_interval",p,"(13/4,inf)"));
        p["dir"]=1;p["a"]=1;p["c"]=0;
        Assert.True(ExactSkillContractQuestionEngine.Verify(G10+"quadratic_root_set",p,"4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(G10+"quadratic_root_set",p,"-3,4"));
        p["c"]=8;
        Assert.True(ExactSkillContractQuestionEngine.Verify(G10+"quadratic_root_set",p,"4,-3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(G10+"quadratic_root_set",p,"4"));
        p["a"]=1;p["c"]=1;p["d"]=1;p["e"]=1;p["op"]=1;
        Assert.True(ExactSkillContractQuestionEngine.Verify(G10+"two_sides_interval",p,"(-1,inf)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(G10+"two_sides_interval",p,"[-1,inf)"));
        p["op"]=0;
        Assert.True(ExactSkillContractQuestionEngine.Verify(G10+"two_sides_interval",p,"\u2205"));
    }

    [Fact]
    public void AllAndOnlyPositiveSubstitutionRoots()
    {
        var p=ExpP(1,4,2);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Sub,p,"0,ln(4)/2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Sub,p,"ln(2),ln(1)"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Sub,p,"0,0.69315"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Sub,p,"ln(2)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Sub,p,"0,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Sub,p,"0,0.69316"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Sub,p,"0,ln(4)/0"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Sub,ExpP(-3,2,3,1),"ln(2)/3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Sub,ExpP(-3,2,3,1),"ln(2)/3,ln(3)/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Sub,ExpP(0,-2),"\u2205"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Sub,ExpP(2,2),"ln(2)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Sub,ExpP(2,2),"ln(2),ln(2)"));
        p["m"]=0;
        Assert.False(ExactSkillContractQuestionEngine.Verify(Sub,p,"0,ln(2)"));
    }
}
