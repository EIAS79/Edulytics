using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Edulytics.Core.Enums;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Practice;
using Edulytics.Services.Assessments;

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
        Assert.True(LessonPracticeContractRegistry.TryResolve(Code, out var released));
        Assert.NotNull(released);
        Assert.Contains(Classify, released!.SkillIds);
        Assert.Contains(Inverses, released.SkillIds);
        Assert.Contains(Family1, released.AllowedQuestionFamilies);
        Assert.Contains(Family2, released.AllowedQuestionFamilies);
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

    [Theory]
    [InlineData(Family1, Classify)]
    [InlineData(Family2, Inverses)]
    public void AssessmentResolvesTheGeneratedFamilySkillInsteadOfAlwaysThePrimary(string family, string expected)
    {
        var contract = new LessonPracticeContract(Code, Classify, "REAL_NUMBERS", [Family1, Family2],
            "UAEGrade11UnifiedLocalArabicFirstParty", "READY_VERIFIED", "synthetic-test")
        {
            SkillIds = [Classify, Inverses],
            FamilySkillIds = new Dictionary<string, string> { [Family1] = Classify, [Family2] = Inverses }
        };
        Assert.Equal(expected, AssessmentBuilderService.ResolveLessonAssessmentSkill(contract, family));
        Assert.Throws<InvalidOperationException>(() =>
            AssessmentBuilderService.ResolveLessonAssessmentSkill(contract, "outside.lesson.contract"));
    }

    [Fact]
    public void AssessmentPreservesLegacySingleSkillBinding()
    {
        var contract = new LessonPracticeContract(Code, Classify, "REAL_NUMBERS", [Family1],
            "legacy", "READY_VERIFIED", "synthetic-test");
        Assert.Equal(Classify, AssessmentBuilderService.ResolveLessonAssessmentSkill(contract, Family1));
    }

    [Fact]
    public void AllG11AllowedFamilySkillsAreExplicitlyDeclaredWithoutPublishing()
    {
        var assembly = typeof(LessonPracticeContract).Assembly;
        static JsonDocument Read(Assembly assembly, string suffix)
        {
            var name = Assert.Single(assembly.GetManifestResourceNames(), n =>
                n.EndsWith(suffix, StringComparison.Ordinal));
            using var stream = assembly.GetManifestResourceStream(name)!;
            return JsonDocument.Parse(stream);
        }
        using var mappings = Read(assembly, "lesson-skill-mappings.v1.json");
        using var families = Read(assembly, "question-family-registry.v1.json");
        using var skills = Read(assembly, "skill-registry.v1.json");
        var byFamily = families.RootElement.GetProperty("families").EnumerateArray()
            .ToDictionary(f => f.GetProperty("id").GetString()!, StringComparer.Ordinal);
        var registeredSkills = skills.RootElement.GetProperty("skills").EnumerateArray()
            .Select(s => s.GetProperty("id").GetString()!).ToHashSet(StringComparer.Ordinal);
        var rows = mappings.RootElement.GetProperty("mappings").EnumerateArray()
            .Where(m => m.GetProperty("lessonCode").GetString()!
                .StartsWith("PED:UAE-MOE-MATH:L11:UNIFIED:", StringComparison.Ordinal)).ToArray();
        Assert.Equal(130, rows.Length);
        foreach (var row in rows)
        {
            var code = row.GetProperty("lessonCode").GetString()!;
            var declared = row.GetProperty("primarySkills").EnumerateArray()
                .Select(s => s.GetString()!).ToHashSet(StringComparer.Ordinal);
            if (row.TryGetProperty("secondarySkills", out var secondary))
                foreach (var skill in secondary.EnumerateArray())
                    declared.Add(skill.GetString()!);
            foreach (var family in row.GetProperty("allowedQuestionFamilies").EnumerateArray())
            {
                var id = family.GetString()!;
                Assert.True(byFamily.TryGetValue(id, out var definition), $"{code}: {id}");
                var skill = definition.GetProperty("skillId").GetString()!;
                Assert.Contains(skill, registeredSkills);
                Assert.True(declared.Contains(skill), $"{code}: {id} -> {skill}");
                Assert.True(definition.GetProperty("lessonPracticeRouting").GetBoolean());
            }
        }
    }
}
