using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson052RightTriangleTrigTests
{
    [Theory]
    [InlineData("uae.g11.unified.u08.l04.six_ratios_exact")]
    [InlineData("uae.g11.unified.u08.l04.arbitrary_angle_side_rounded")]
    [InlineData("uae.g11.unified.u08.l04.solve_right_triangle_rounded")]
    [InlineData("uae.g11.unified.u08.l04.special_angle_six_exact")]
    [InlineData("uae.g11.unified.u08.l04.inverse_angle_rounded")]
    [InlineData("uae.g11.unified.u08.l04.right_triangle_area_perimeter_rounded")]
    [InlineData("uae.g11.unified.u08.l04.two_angle_triples")]
    [InlineData("uae.g11.unified.u08.l04.remaining_five_ratios")]
    [InlineData("uae.g11.unified.u08.l04.six_ratios_rounded")]
    [InlineData("uae.g11.unified.u08.l04.single_ratio_exact_or_rounded")]
    [InlineData("uae.g11.unified.u08.l04.special_angle_from_ratio")]
    [InlineData("uae.g11.unified.u08.l04.special_ratio_comparison")]
    [InlineData("uae.g11.unified.u08.l04.compound_right_triangle")]
    [InlineData("uae.g11.unified.u08.l04.solve_from_varied_givens")]
    [InlineData("uae.g11.unified.u08.l04.isosceles_area_perimeter")]
    [InlineData("uae.g11.unified.u08.l04.symbolic_right_triangle_system")]
    [InlineData("uae.g11.unified.u08.l04.midpoint_two_angles")]
    [InlineData("uae.g11.unified.u08.l04.extreme_acute_ratio")]
    [InlineData("uae.g11.unified.u08.l04.vertical_observation")]
    [InlineData("uae.g11.unified.u08.l04.right_triangle_context_outputs")]
    [InlineData("uae.g11.unified.u08.l04.special_triangle_algebra")]
    [InlineData("uae.g11.unified.u08.l04.six_ratios_missing_side")]
    [InlineData("uae.g11.unified.u08.l04.two_selected_ratios")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        const string lesson="PED:UAE-MOE-MATH:L11:UNIFIED:08:04";
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        var questions=engine.Generate(lesson,lesson,[family],ExactSkillQuestionDifficulty.Standard,8,52001,[]);
        Assert.NotEmpty(questions);
        foreach(var q in questions)
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,""));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"-1"));
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void InverseAngleUsesRequestedRatioBranch(int mode)
    {
        const string family="uae.g11.unified.u08.l04.inverse_angle_rounded";
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",mode},{"t",30}};
        // sin(theta)=3/5, cos(theta)=4/5, tan(theta)=3/4: theta=36.869897... degrees.
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"36.87"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,p,"٣٦٫٨٧"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"36.86"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,p,"36.8701"));
    }

    [Fact]
    public void SourceModeGoldenFixtures()
    {
        const string prefix="uae.g11.unified.u08.l04.";
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"two_angle_triples",p,"3/5,4/5,3/4,4/5,3/5,4/3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(prefix+"two_angle_triples",p,"3/5,4/5,3/4,5/3,5/4,4/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"remaining_five_ratios",p,"4/5,3/4,5/3,5/4,4/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"special_angle_from_ratio",p,"30"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(prefix+"special_angle_from_ratio",p,"60"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"six_ratios_rounded",p,"0.50,0.87,0.58,2,1.15,1.73"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(prefix+"six_ratios_rounded",p,"0.50,0.87,0.58,2,1.15"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(prefix+"six_ratios_rounded",p,"0.50001,0.87,0.58,2,1.15,1.73"));
        p["m"]=3;
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"solve_from_varied_givens",p,"1.50,2.60"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(prefix+"solve_from_varied_givens",p,"2.60,1.50"));
    }

    [Fact]
    public void SymbolicAndExtremaGoldenFixtures()
    {
        const string prefix="uae.g11.unified.u08.l04.";
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"symbolic_right_triangle_system",p,"4,3,12,9,15"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(prefix+"symbolic_right_triangle_system",p,"4,-3,0,3,-3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"extreme_acute_ratio",p,"4/5"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(prefix+"extreme_acute_ratio",p,"3/5"));
        p["m"]=1;
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"extreme_acute_ratio",p,"4/3"));
    }

    [Fact]
    public void SourceContextAndDigitFixtures()
    {
        const string prefix="uae.g11.unified.u08.l04.";
        var p=new Dictionary<string,int>{{"a",3},{"b",4},{"m",2},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"right_triangle_context_outputs",p,"15"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"right_triangle_context_outputs",p,"١٥"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(prefix+"right_triangle_context_outputs",p,"12"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"six_ratios_missing_side",p,"3/5,4/5,3/4,5/3,5/4,4/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"six_ratios_missing_side",p,"٣/٥,٤/٥,٣/٤,٥/٣,٥/٤,٤/٣"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"two_selected_ratios",p,"4/3,3/5"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(prefix+"two_selected_ratios",p,"3/4,3/5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"special_triangle_algebra",p,"3"));
        p["m"]=3;
        Assert.True(ExactSkillContractQuestionEngine.Verify(prefix+"special_triangle_algebra",p,"3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(prefix+"special_triangle_algebra",p,"-3"));
        p["a"]=1;
        Assert.False(ExactSkillContractQuestionEngine.Verify(prefix+"special_triangle_algebra",p,"1"));
    }
}
