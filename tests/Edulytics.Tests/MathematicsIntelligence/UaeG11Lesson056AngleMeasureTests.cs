using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Core.Curriculum;
using Edulytics.Services.Mathematics;
using Edulytics.Services.LessonContent;
namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson056AngleMeasureTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:09:01";
    private const string Prefix="uae.g11.unified.u09.l01.";
    [Theory]
    [InlineData("uae.g11.unified.u09.l01.degree_dms")]
    [InlineData("uae.g11.unified.u09.l01.coterminal_pair")]
    [InlineData("uae.g11.unified.u09.l01.arc_sector_outputs")]
    [InlineData("uae.g11.unified.u09.l01.angular_linear_motion")]
    [InlineData("uae.g11.unified.u09.l01.complement_supplement")]
    [InlineData("uae.g11.unified.u09.l01.review_normal_manufacturing")]

    [InlineData("uae.g11.unified.u09.l01.quadrant_axes")]
    [InlineData("uae.g11.unified.u09.l01.radian_complement_supplement")]
    [InlineData("uae.g11.unified.u09.l01.compound_arc_sector")]
    [InlineData("uae.g11.unified.u09.l01.clock_and_motion_context")]
    [InlineData("uae.g11.unified.u09.l01.review_cancel_quadratic_linear")]
    [InlineData("uae.g11.unified.u09.l01.review_growth_cost")]
    [InlineData("uae.g11.unified.u09.l01.review_reciprocal_trig")]
    [InlineData("uae.g11.unified.u09.l01.review_exponential_rate")]
    [InlineData("uae.g11.unified.u09.l01.vertical_line")]
    [InlineData("uae.g11.unified.u09.l01.arc_sector_composite")]
    [InlineData("uae.g11.unified.u09.l01.motion_time_composite")]
    [InlineData("uae.g11.unified.u09.l01.angle_turn_outputs")]
    public void CandidateFamiliesGenerateAndVerify(string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family),family);
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var interaction),family);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,interaction!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var q in engine.Generate(Lesson,Lesson,[family],ExactSkillQuestionDifficulty.Standard,12,56001,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"invalid"));
            Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>(),q.CorrectAnswer));
        }
    }
    [Fact]
    public void ArabicIdentityAndOriginalCooldown()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Lesson));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Lesson.Replace("UNIFIED","ADVANCED")));
        var rich=RichLessonContentV2Registry.Find(Lesson,"ar");
        Assert.NotNull(rich);Assert.Null(RichLessonContentV2Registry.Find(Lesson,"en"));
        Assert.Contains(rich!.WorkedExamples,v=>v.Title.StartsWith("COOLDOWN-3",StringComparison.Ordinal));
    }

    [Fact]
    public void GoldenAngleAndSectorContracts()
    {
        var p=new Dictionary<string,int>{{"a",6},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"arc_sector_outputs",p,"2,6"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"arc_sector_outputs",p,"٢,٦"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"arc_sector_outputs",p,"6,2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"coterminal_pair",p,"270,-90"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"coterminal_pair",p,"-90,270"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"complement_supplement",p,"60,150"));
    }

    [Fact]
    public void CompoundAndBoundaryGoldenCases()
    {
        var p=new Dictionary<string,int>{{"a",6},{"b",4},{"m",0},{"t",30}};
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"arc_sector_composite",p,"43/3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"arc_sector_composite",p,"43"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"motion_time_composite",p,"960"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"review_cancel_quadratic_linear",p,"3/2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"review_reciprocal_trig",p,"2/3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"radian_complement_supplement",p,"N,N"));
    }
}
