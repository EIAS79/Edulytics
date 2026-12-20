using Xunit;
using Edulytics.Services.Mathematics;
namespace Edulytics.Tests.MathematicsIntelligence;
public class UaeG10SphereTests {
    [Theory]
    [InlineData("uae.g10.general.u15.l04.surface_pi_coefficient")]
    [InlineData("uae.g10.general.u15.l04.volume_pi_coefficient")]
    [InlineData("uae.g10.general.u15.l04.hemisphere_total_surface_pi_coefficient")]
    [InlineData("uae.g10.general.u15.l04.hemisphere_volume_pi_coefficient")]
    [InlineData("uae.g10.general.u15.l04.radius_from_surface")]
    [InlineData("uae.g10.general.u15.l04.radius_from_volume")]
    [InlineData("uae.g10.general.u15.l04.radius_from_great_circle")]
    public void SeededQuestionsRoundTrip(string family){
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        var engine=new ExactSkillContractQuestionEngine();
        var batch=engine.Generate("g10-source-test","u15-l04",new[]{family},ExactSkillQuestionDifficulty.Standard,12,79001,System.Array.Empty<string>());
        Assert.Equal(12,batch.Count);
        Assert.Equal(12,batch.Select(q=>q.Parameters["r"]).Distinct().Count());
        foreach(var q in batch)
            Assert.True(ExactSkillContractQuestionEngine.Verify(q.Family,q.Parameters,q.CorrectAnswer));
        for(int seed=1;seed<=36;seed++){
            var q=Assert.Single(engine.Generate("g10-source-test","u15-l04",new[]{family},ExactSkillQuestionDifficulty.Standard,1,seed,System.Array.Empty<string>()));
            Assert.True(ExactSkillContractQuestionEngine.Verify(q.Family,q.Parameters,q.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(q.Family,q.Parameters,"-99999"));
        }
    }

    [Theory]
    [InlineData("surface_pi_coefficient","1600")]
    [InlineData("volume_pi_coefficient","32000/3")]
    [InlineData("hemisphere_total_surface_pi_coefficient","1200")]
    [InlineData("hemisphere_volume_pi_coefficient","16000/3")]
    [InlineData("radius_from_surface","20")]
    [InlineData("radius_from_volume","20")]
    [InlineData("radius_from_great_circle","20")]
    public void ExpandedSourceBoundaryHasExactAnswers(string suffix,string expected)
    {
        string family="uae.g10.general.u15.l04."+suffix;
        Assert.True(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>{{"r",20}},expected));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>{{"r",20}},"0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(family,new Dictionary<string,int>{{"r",21}},expected));
    }
}
