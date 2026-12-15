using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

// Stage D.2: exercise the declared lesson/family denominator with the actual
// kernel and interaction registry. This does not activate the authored pack,
// certify independent mathematical correctness, or replace family-specific tests.
public sealed class UaeG11DeclaredFamilyCoverageTests
{
    private const string Prefix = "PED:UAE-MOE-MATH:L11:UNIFIED:";
    private const int Seed = 20261215;

    private static JsonDocument Read(string suffix)
    {
        var assembly = typeof(LessonPracticeContract).Assembly;
        var name = Assert.Single(assembly.GetManifestResourceNames(),
            n => n.EndsWith(suffix, StringComparison.Ordinal));
        using var stream = assembly.GetManifestResourceStream(name)!;
        return JsonDocument.Parse(stream);
    }

    public static IEnumerable<object[]> DeclaredPairs()
    {
        using var mappings = Read("lesson-skill-mappings.v1.json");
        foreach (var row in mappings.RootElement.GetProperty("mappings").EnumerateArray())
        {
            var code = row.GetProperty("lessonCode").GetString()!;
            if (!code.StartsWith(Prefix, StringComparison.Ordinal)) continue;
            foreach (var f in row.GetProperty("allowedQuestionFamilies").EnumerateArray())
                yield return new object[] { code, f.GetString()! };
        }
    }

    [Fact]
    public void EveryDeclaredG11LessonProjectsInMemoryWithoutActivatingPublishedRouting()
    {
        using var mappings = Read("lesson-skill-mappings.v1.json");
        using var skills = Read("skill-registry.v1.json");
        using var families = Read("question-family-registry.v1.json");
        var selected = mappings.RootElement.GetProperty("mappings").EnumerateArray()
            .Where(m => m.GetProperty("lessonCode").GetString()!.StartsWith(Prefix, StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(130, selected.Length);
        Assert.Equal(130, selected.Select(m => m.GetProperty("lessonCode").GetString()).Distinct().Count());
        var array = new JsonArray();
        foreach (var row in selected)
        {
            var node = JsonNode.Parse(row.GetRawText())!.AsObject();
            node["practiceReadiness"] = "READY_VERIFIED"; // in-memory test input only
            array.Add(node);
        }
        using var fixture = JsonDocument.Parse(new JsonObject { ["mappings"] = array }.ToJsonString());
        var type = typeof(LessonPracticeContract).Assembly.GetType(
            "Edulytics.Core.Mathematics.Practice.LessonPracticeContractProjection", throwOnError: true)!;
        var method = type.GetMethod("Project", BindingFlags.Static | BindingFlags.NonPublic)!;
        var result = Assert.IsAssignableFrom<IReadOnlyList<LessonPracticeContract>>(
            method.Invoke(null, new object[] { fixture.RootElement, skills.RootElement, families.RootElement }));
        Assert.Equal(selected.Length, result.Count);
        foreach (var row in selected)
        {
            var code = row.GetProperty("lessonCode").GetString()!;
            var expected = row.GetProperty("allowedQuestionFamilies").EnumerateArray()
                .Select(f => f.GetString()!).ToArray();
            Assert.NotEmpty(expected);
            Assert.Equal(expected.Length, expected.Distinct(StringComparer.Ordinal).Count());
            var projected = Assert.Single(result, c => c.LessonCode == code);
            Assert.Equal(expected.OrderBy(x => x, StringComparer.Ordinal),
                projected.AllowedQuestionFamilies.OrderBy(x => x, StringComparer.Ordinal));
            Assert.Equal(expected.Length, projected.FamilySkillIds.Count);
        }
    }

    [Theory]
    [MemberData(nameof(DeclaredPairs))]
    public void DeclaredFamilyGeneratesVerifiesAndReplaysInActualLessonScope(string lesson, string family)
    {
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family), $"{lesson}: {family}");
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family, out var interaction), $"{lesson}: {family}");
        Assert.NotNull(interaction);
        var engine = new ExactSkillContractQuestionEngine();
        var question = Assert.Single(engine.Generate(lesson, lesson, [family],
            ExactSkillQuestionDifficulty.Standard, 1, Seed, []));
        Assert.Equal(family, question.Family);
        Assert.False(string.IsNullOrWhiteSpace(question.Prompt));
        Assert.False(string.IsNullOrWhiteSpace(question.CorrectAnswer));
        Assert.True(ExactSkillContractQuestionEngine.Verify(family, question.Parameters, question.CorrectAnswer), $"{lesson}: {family}");
        Assert.False(ExactSkillContractQuestionEngine.Verify(family, question.Parameters, "invalid"), $"{lesson}: {family}");
        var replay = Assert.Single(engine.Generate(lesson, lesson, [family],
            ExactSkillQuestionDifficulty.Standard, 1, Seed, []));
        Assert.Equal(question.ExposureFingerprint, replay.ExposureFingerprint);
        Assert.Equal(question.Prompt, replay.Prompt);
        Assert.Equal(question.CorrectAnswer, replay.CorrectAnswer);
    }
}
