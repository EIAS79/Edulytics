using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
using System.Globalization;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11Batch046To050ExactPracticeTests
{
    private const string Gm="uae.g11.unified.u08.l01.";
    private const string Py="uae.g11.unified.u08.l02.";
    private const string Reg="uae.g11.unified.u07.l07.";
    private const string Model="uae.g10.general.u05.l08.";

    [Theory]
    [InlineData(Gm+"geometric_mean_exact","08:01")]
    [InlineData(Gm+"altitude_projection_lengths","08:01")]
    [InlineData(Gm+"right_triangle_similarity","08:01")]
    [InlineData(Py+"distance_3d","08:02")]
    [InlineData(Py+"midpoint_3d","08:02")]
    [InlineData(Py+"box_vertices_3d","08:02")]
    [InlineData(Reg+"nonlinear_linearized_fit","07:07")]
    [InlineData(Reg+"model_residual_comparison","07:07")]
    [InlineData(Model+"half_life_constant","07:06")]
    [InlineData(Model+"half_life_amount","07:06")]
    [InlineData(Model+"decay_age","07:06")]
    [InlineData(Model+"half_life_from_loss","07:06")]
    [InlineData(Model+"continuous_growth_rate","07:06")]
    [InlineData(Model+"continuous_growth_target","07:06")]
    [InlineData(Model+"continuous_growth_forecast","07:06")]
    [InlineData(Model+"continuous_crossing","07:06")]
    [InlineData(Model+"logistic_limit","07:06")]
    [InlineData(Model+"logistic_reachable","07:06")]
    [InlineData(Model+"logistic_time","07:06")]
    [InlineData(Model+"logistic_rate","07:06")]
    [InlineData(Model+"exponential_logistic_crossing","07:06")]
    public void GeneratedAnswerAcceptedAndMalformedRejected(string family,string code)
    {
        string lesson="PED:UAE-MOE-MATH:L11:UNIFIED:"+code;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction));
        if(!family.StartsWith(Model,StringComparison.Ordinal))
            Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(int seed in new[]{46,47,48,49,50,20261203})
        {
            var tasks=engine.Generate(lesson,lesson,[family],ExactSkillQuestionDifficulty.Standard,4,seed,[]);
            Assert.NotEmpty(tasks);
            foreach(var q in tasks)
            {
                Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer),family+" "+q.CorrectAnswer);
                Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,""));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
            }
        }
    }

    [Fact]
    public void GeometricMeanAndProjectionExact()
    {
        var p=new Dictionary<string,int>{{"a",4},{"b",9},{"scale",1},{"mode",0}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Gm+"geometric_mean_exact",p,"6"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Gm+"geometric_mean_exact",p,"-6"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Gm+"altitude_projection_lengths",p,"6,2sqrt(13),3sqrt(13)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Gm+"altitude_projection_lengths",p,"6,3sqrt(13),2sqrt(13)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Gm+"altitude_projection_lengths",p,"6,2sqrt(13)"));
        p["mode"]=1;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Gm+"altitude_projection_lengths",p,"9,2sqrt(13),3sqrt(13)"));
        p["mode"]=2;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Gm+"altitude_projection_lengths",p,"4,6,3sqrt(13)"));
        p["a"]=2;p["b"]=8;p["scale"]=5;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Gm+"geometric_mean_exact",p,"4/5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Gm+"geometric_mean_exact",p,"0.8"));
        p["b"]=3;
        Assert.True(ExactSkillContractQuestionEngine.Verify(Gm+"geometric_mean_exact",p,"sqrt(6)/5"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Gm+"geometric_mean_exact",p,"0.48990"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Gm+"right_triangle_similarity",new Dictionary<string,int>{{"offset",0}},"ADC,CDB"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Gm+"right_triangle_similarity",new Dictionary<string,int>{{"offset",0}},"ACD,CDB"));
    }

    [Fact]
    public void SpatialCoordinatesAndAllEightVertices()
    {
        var p=new Dictionary<string,int>{{"ax",1},{"ay",2},{"az",3},{"bx",5},{"by",-1},{"bz",15}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Py+"distance_3d",p,"13"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Py+"distance_3d",p,"sqrt(169)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Py+"distance_3d",p,"5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Py+"midpoint_3d",p,"3,1/2,9"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Py+"midpoint_3d",p,"(3,0.5,9)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Py+"midpoint_3d",p,"3,0.5,8"));
        string vertices="(1,2,3);(1,2,15);(1,-1,3);(1,-1,15);(5,2,3);(5,2,15);(5,-1,3);(5,-1,15)";
        Assert.True(ExactSkillContractQuestionEngine.Verify(Py+"box_vertices_3d",p,vertices));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Py+"box_vertices_3d",p,vertices.Replace("(5,-1,15)","(5,-1,3)")));
    }

    [Fact]
    public void RegressionUsesDisplayedNoisyDataAndOriginalScale()
    {
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"mode",0},{"noise",2},{"target",7}};
        int[] noise=[-2,1,-1,2,-1,1];
        double[] x=[1,2,3,4,5,6];
        double[] y=x.Select((v,i)=>Math.Round(300*Math.Exp(.4*v)+2*noise[i],MidpointRounding.AwayFromZero)/100).ToArray();
        double[] z=y.Select(v=>Math.Log(v)).ToArray();
        double m=(6*x.Select((v,i)=>v*z[i]).Sum()-x.Sum()*z.Sum())/(6*x.Sum(v=>v*v)-x.Sum()*x.Sum());
        double c=(z.Sum()-m*x.Sum())/6;
        string Round(double v)=>Math.Round(v,5,MidpointRounding.AwayFromZero).ToString("F5",CultureInfo.InvariantCulture);
        string expected=string.Join(",",Round(m),Round(c),Round(Math.Exp(7*m+c)));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Reg+"nonlinear_linearized_fit",p,expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Reg+"nonlinear_linearized_fit",p,string.Join(",",Round(.4),Round(Math.Log(3)),Round(3*Math.Exp(2.8)))));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Reg+"nonlinear_linearized_fit",p,string.Join(",",Round(m),Round(c),Round(Math.Exp(7*m+c)+.01))));
    }
}
