using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Practice;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11MultiSkillPracticeProjectionTests
{
    private const string Code = "PED:UAE-MOE-MATH:L11:UNIFIED:01:02";
    private const string Classify = "number.real.classify";
    private const string Inverses = "number.real.inverses";
    private const string Family1 = "uae.g11.unified.u01.l02.number_sets";
    private const string Family2 = "uae.g11.unified.u01.l02.rational_inverses";

    [Fact]
    public void SyntheticReadyG11ProjectionUsesDeclaredFamilySkillsWithoutActivatingDraft()
    {
        using var mappings = JsonDocument.Parse("""
        {"mappings":[
          {"lessonCode":"PED:UAE-MOE-MATH:L11:UNIFIED:01:02","sourceType":"UAEGrade11UnifiedLocalArabicFirstParty","practiceReadiness":"READY_VERIFIED","primarySkills":["number.real.classify"],"secondarySkills":["number.real.inverses"],"allowedQuestionFamilies":["uae.g11.unified.u01.l02.number_sets","uae.g11.unified.u01.l02.rational_inverses"]},
          {"lessonCode":"PED:UAE-MOE-MATH:L11:UNIFIED:01:03","sourceType":"UAEGrade11UnifiedLocalArabicFirstParty","practiceReadiness":"READY_VERIFIED","primarySkills":["number.real.classify"],"allowedQuestionFamilies":["uae.g11.unified.u01.l02.rational_inverses"]},
          {"lessonCode":"PED:UAE-MOE-MATH:L11:UNIFIED:01:04","sourceType":"UAEGrade11UnifiedLocalArabicFirstParty","practiceReadiness":"STAGE_C_AUTHORED_PENDING_D","primarySkills":["number.real.classify"],"allowedQuestionFamilies":["uae.g11.unified.u01.l02.number_sets"]},
          {"lessonCode":"PED:UAE-MOE-MATH:L11:ADVANCED:01:02","sourceType":"UAEGrade11UnifiedLocalArabicFirstParty","practiceReadiness":"READY_VERIFIED","primarySkills":["number.real.classify"],"allowedQuestionFamilies":["uae.g11.unified.u01.l02.number_sets"]},
          {"lessonCode":"PED:UAE-MOE-MATH:L10:GENERAL:01:02","sourceType":"Other","practiceReadiness":"READY_VERIFIED","primarySkills":["number.real.classify","number.real.inverses"],"allowedQuestionFamilies":["uae.g11.unified.u01.l02.number_sets","uae.g11.unified.u01.l02.rational_inverses"]}
        ]}
        """);
        using var skills = JsonDocument.Parse("""{"skills":[{"id":"number.real.classify"},{"id":"number.real.inverses"}]}""");
        using var families = JsonDocument.Parse("""
        {"families":[
          {"id":"uae.g11.unified.u01.l02.number_sets","skillId":"number.real.classify","lessonPracticeRouting":true,"verificationPolicy":"exact"},
          {"id":"uae.g11.unified.u01.l02.rational_inverses","skillId":"number.real.inverses","lessonPracticeRouting":true,"verificationPolicy":"exact"}
        ]}
        """);
        var type = typeof(LessonPracticeContract).Assembly.GetType(
            "Edulytics.Core.Mathematics.Practice.LessonPracticeContractProjection", throwOnError: true)!;
        var method = type.GetMethod("Project", BindingFlags.Static | BindingFlags.NonPublic)!;
        var result = Assert.IsAssignableFrom<IReadOnlyList<LessonPracticeContract>>(
            method.Invoke(null, new object[] { mappings.RootElement, skills.RootElement, families.RootElement }));
        var contract = Assert.Single(result);
        Assert.Equal(Code, contract.LessonCode);
        Assert.Equal(Classify, contract.FamilySkillIds[Family1]);
        Assert.Equal(Inverses, contract.FamilySkillIds[Family2]);
        Assert.Equal(2, contract.SkillIds.Count);
        Assert.False(LessonPracticeContractRegistry.TryResolve(Code, out _));
    }

    [Theory]
    [InlineData(Family1, Classify)]
    [InlineData(Family2, Inverses)]
    public void GeneratedItemPersistsActualFamilySkillAndRejectsIncorrectSkill(string family, string expectedSkill)
    {
        var contract = new LessonPracticeContract(Code, Classify, "REAL_NUMBERS", [family],
            "UAEGrade11UnifiedLocalArabicFirstParty", "READY_VERIFIED", "synthetic-test")
        {
            SkillIds = [Classify, Inverses],
            FamilySkillIds = new Dictionary<string,string> { [family] = expectedSkill }
        }.ToLegacyStage18Contract();
        var engine = new Stage18SkillContractPracticeEngine();
        var item = Assert.Single(engine.Generate(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            contract, StudentPrivatePracticeDifficulty.AtClassLevel, 1, 20261214, [], Guid.NewGuid()));
        using var generation = JsonDocument.Parse(item.GenerationParametersJson!);
        Assert.Equal(expectedSkill, generation.RootElement.GetProperty("skillId").GetString());
        Assert.True(Stage18SkillContractPracticeEngine.VerifyPersistedItem(contract, item));
        var metadata = JsonNode.Parse(item.GenerationParametersJson!)!.AsObject();
        metadata["skillId"] = expectedSkill == Classify ? Inverses : Classify;
        item.GenerationParametersJson = metadata.ToJsonString();
        Assert.False(Stage18SkillContractPracticeEngine.VerifyPersistedItem(contract, item));
    }
}
