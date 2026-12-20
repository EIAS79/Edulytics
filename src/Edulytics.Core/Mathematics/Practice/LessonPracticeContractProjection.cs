using System.Reflection;
using System.Text.Json;

namespace Edulytics.Core.Mathematics.Practice;

/// <summary>
/// Fail-closed projection from approved lesson-skill mapping metadata into
/// learner-facing exact Practice contracts. Projection never authorizes a
/// lesson unless the mapping explicitly declares READY_VERIFIED and explicitly
/// lists question families that are themselves marked lessonPracticeRouting.
/// </summary>
internal static class LessonPracticeContractProjection
{
    private const string MappingResource =
        "Edulytics.Core.Mathematics.Curriculum.lesson-skill-mappings.v1.json";
    private const string SkillResource =
        "Edulytics.Core.Mathematics.Skills.skill-registry.v1.json";
    private const string FamilyResource =
        "Edulytics.Core.Mathematics.Generation.question-family-registry.v1.json";

    public const string ContractVersion = "lesson-practice-projection-v1";

    public static IReadOnlyList<LessonPracticeContract> Load()
    {
        try
        {
            using var mappings = LoadDocument(MappingResource);
            using var skills = LoadDocument(SkillResource);
            using var families = LoadDocument(FamilyResource);
            if (mappings is null || skills is null || families is null)
                return [];

            return Project(mappings.RootElement, skills.RootElement, families.RootElement);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                "Approved lesson-skill Practice projection failed while reading embedded JSON.",
                ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(
                "Approved lesson-skill Practice projection failed while building exact contracts.",
                ex);
        }
    }

    // Kept pure so synthetic ready mappings can exercise projection without
    // modifying embedded readiness or authorizing production content.
    internal static IReadOnlyList<LessonPracticeContract> Project(
        JsonElement mappings, JsonElement skills, JsonElement families)
    {
            var skillIds = skills
                .GetProperty("skills")
                .EnumerateArray()
                .Where(row => row.TryGetProperty("id", out _))
                .Select(row => row.GetProperty("id").GetString())
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .ToHashSet(StringComparer.Ordinal);

            var familyById = families
                .GetProperty("families")
                .EnumerateArray()
                .Where(row => row.TryGetProperty("id", out _))
                .ToDictionary(
                    row => row.GetProperty("id").GetString()!,
                    row => new FamilyRouting(
                        row.GetProperty("skillId").GetString() ?? string.Empty,
                        row.TryGetProperty("lessonPracticeRouting", out var routing) &&
                            routing.ValueKind == JsonValueKind.True,
                        row.TryGetProperty("verificationPolicy", out var verification) &&
                            !string.IsNullOrWhiteSpace(verification.GetString())),
                    StringComparer.Ordinal);

            var projected = new List<LessonPracticeContract>();
            foreach (var row in mappings.GetProperty("mappings").EnumerateArray())
            {
                if (!row.TryGetProperty("lessonCode", out var lessonCodeNode) ||
                    !row.TryGetProperty("practiceReadiness", out var readinessNode) ||
                    !string.Equals(
                        readinessNode.GetString(),
                        "READY_VERIFIED",
                        StringComparison.Ordinal) ||
                    !row.TryGetProperty("primarySkills", out var primaryNode) ||
                    primaryNode.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                var primarySkills = primaryNode
                    .EnumerateArray()
                    .Select(value => value.GetString())
                    .Where(value => !string.IsNullOrWhiteSpace(value))
                    .Cast<string>()
                    .ToArray();
                var lessonCode = lessonCodeNode.GetString();
                if (string.IsNullOrWhiteSpace(lessonCode))
                    continue;

                var isGrade11 = lessonCode.StartsWith("PED:UAE-MOE-MATH:L11:", StringComparison.Ordinal);
                if (isGrade11 &&
                    (!lessonCode.StartsWith("PED:UAE-MOE-MATH:L11:UNIFIED:", StringComparison.Ordinal) ||
                     !row.TryGetProperty("sourceType", out var g11Source) ||
                     g11Source.GetString() != "UAEGrade11UnifiedLocalArabicFirstParty"))
                    continue;

                // G11 source-linked mappings can explicitly contain several
                // skills. Reuse the existing multi-skill contract; never infer
                // additional skills from unrelated families or a lesson title.
                var declaredSkills = primarySkills.AsEnumerable();
                if (isGrade11 && row.TryGetProperty("secondarySkills", out var secondary) &&
                    secondary.ValueKind == JsonValueKind.Array)
                {
                    declaredSkills = declaredSkills.Concat(secondary.EnumerateArray()
                        .Select(value => value.GetString())
                        .Where(value => !string.IsNullOrWhiteSpace(value))
                        .Cast<string>());
                }
                var declared = declaredSkills.ToHashSet(StringComparer.Ordinal);
                if (primarySkills.Length == 0 || (!isGrade11 && primarySkills.Length != 1) ||
                    declared.Any(skill => !skillIds.Contains(skill)))
                    continue;

                if (!row.TryGetProperty("allowedQuestionFamilies", out var allowedNode) ||
                    allowedNode.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                var allowed = allowedNode
                    .EnumerateArray()
                    .Select(value => value.GetString())
                    .Where(value => !string.IsNullOrWhiteSpace(value))
                    .Cast<string>()
                    .Distinct(StringComparer.Ordinal)
                    .ToArray();

                if (allowed.Length == 0 ||
                    allowed.Any(familyId =>
                        !familyById.TryGetValue(familyId, out var family) ||
                        !family.LessonPracticeRouting ||
                        !family.HasVerificationPolicy ||
                        !declared.Contains(family.SkillId)))
                {
                    continue;
                }

                var mechanic = row.TryGetProperty("practiceMechanic", out var mechanicNode)
                    ? mechanicNode.GetString()
                    : null;
                var sourceType = row.TryGetProperty("sourceType", out var sourceNode)
                    ? sourceNode.GetString()
                    : null;

                var contract = new LessonPracticeContract(
                    lessonCode,
                    primarySkills[0],
                    string.IsNullOrWhiteSpace(mechanic) ? "SUPPORTING_EXACT" : mechanic!,
                    allowed,
                    string.IsNullOrWhiteSpace(sourceType) ? "ApprovedLessonSkillMapping" : sourceType!,
                    "READY_VERIFIED",
                    ContractVersion);
                if (isGrade11)
                {
                    var perFamily = allowed.ToDictionary(id => id,
                        id => familyById[id].SkillId, StringComparer.Ordinal);
                    contract = contract with
                    {
                        SkillIds = perFamily.Values.Distinct(StringComparer.Ordinal).ToArray(),
                        FamilySkillIds = perFamily
                    };
                }
                projected.Add(contract);
            }

            return projected;
    }

    private static JsonDocument? LoadDocument(string logicalName)
    {
        var stream = typeof(LessonPracticeContractProjection)
            .Assembly
            .GetManifestResourceStream(logicalName);
        if (stream is null)
            return null;

        using (stream)
        {
            return JsonDocument.Parse(stream);
        }
    }

    private sealed record FamilyRouting(
        string SkillId,
        bool LessonPracticeRouting,
        bool HasVerificationPolicy);
}
