


using Edulytics.Core.Curriculum;
using Edulytics.Core.Mathematics.Practice;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeOfficialReferenceCoverageTests
{
    [Fact]
    public void UaeBlueprints_KeepOfficialOutcomesSeparateFromTextbookReferences()
    {
        var lessons = PedagogicalLessonBlueprintRegistry
            .LoadEmbeddedDocuments()
            .Where(x => x.PackCode == MathematicsCurriculumPackRegistry.UaeCode)
            .SelectMany(x => x.Lessons)
            .ToArray();

        Assert.NotEmpty(lessons);

        var referenceCodes = lessons
            .Where(x => !string.IsNullOrWhiteSpace(x.OfficialReferenceCode))
            .Select(x => x.OfficialReferenceCode!)
            .ToArray();

        Assert.Equal(
            referenceCodes.Length,
            referenceCodes.Distinct(StringComparer.Ordinal).Count());

        foreach (var lesson in lessons)
        {
            Assert.All(
                lesson.OutcomeCodes,
                code => Assert.StartsWith(
                    "UAE:STD:MAT.",
                    code,
                    StringComparison.Ordinal));

            if (string.IsNullOrWhiteSpace(lesson.OfficialReferenceCode))
                continue;

            Assert.StartsWith(
                "UAE:REF:TEXTBOOK:",
                lesson.OfficialReferenceCode,
                StringComparison.Ordinal);

            Assert.Contains(
                lesson.Alignments,
                x =>
                    x.Role == "Addressing" &&
                    x.ReferenceKind == "OfficialReference" &&
                    x.ResolutionKind == "ExactAcceptedReference" &&
                    x.ReferenceCode == lesson.OfficialReferenceCode &&
                    string.IsNullOrWhiteSpace(x.OutcomeCode));
        }
    }

    [Fact]
    public void UaeCurriculum_HasZeroSupportingLessons_AndNoGrade5Or6AdvancedPathway()
    {
        var blueprints = PedagogicalLessonBlueprintRegistry
            .LoadEmbeddedDocuments()
            .Where(x => x.PackCode == MathematicsCurriculumPackRegistry.UaeCode)
            .ToArray();

        Assert.DoesNotContain(
            blueprints,
            x => (x.LogicalLevel == 5 || x.LogicalLevel == 6) &&
                 string.Equals(x.Pathway, "Advanced", StringComparison.OrdinalIgnoreCase));

        var grade4 = Assert.Single(blueprints, x =>
            x.LogicalLevel == 4 &&
            string.Equals(x.Pathway, "Common",
                StringComparison.OrdinalIgnoreCase));
        Assert.Equal(132, grade4.Lessons.Count);
        Assert.Equal(49, grade4.Lessons.Count(x =>
            x.OutcomeCodes.Count == 0 &&
            string.IsNullOrWhiteSpace(x.OfficialReferenceCode)));
        Assert.Equal(83, grade4.Lessons.Count(x =>
            !string.IsNullOrWhiteSpace(x.OfficialReferenceCode)));

        var grade6General = Assert.Single(blueprints, x =>
            x.LogicalLevel == 6 &&
            string.Equals(x.Pathway, "General", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(128, grade6General.Lessons.Count);
        var grade10 = Assert.Single(blueprints, x => x.LogicalLevel == 10);
        Assert.Equal("General", grade10.Pathway);
        Assert.Equal(148, grade10.Lessons.Count);
        Assert.Equal(18, grade10.Units.Count);
        Assert.Equal(48, grade10.Lessons.Count(x => !string.IsNullOrWhiteSpace(x.OfficialReferenceCode)));
        Assert.Equal(100, grade10.Lessons.Count(x => string.IsNullOrWhiteSpace(x.OfficialReferenceCode)));

        var grade11 = Assert.Single(blueprints, x => x.LogicalLevel == 11);
        Assert.Equal("Unified", grade11.Pathway);
        Assert.Equal("UAE-G11-UNIFIED-AR-V2:FIRST-PARTY", grade11.BlueprintCode);
        Assert.Equal(130, grade11.Lessons.Count);
        Assert.Equal(19, grade11.Units.Count);
        Assert.Equal(130, grade11.Lessons.Select(x => x.LessonCode).Distinct(StringComparer.Ordinal).Count());

        foreach (var blueprint in blueprints)
        {
            Assert.All(
                blueprint.Lessons,
                lesson =>
                {
                    Assert.True(
                        CanonicalLessonRoleRegistry.TryGetIsSupporting(
                            lesson.LessonCode,
                            out var isSupporting));

                    // G11 is an exact first-party, reference-only candidate; its
                    // canonical Supporting flag reflects missing formal mappings.
                    // This must not invent official outcomes or grant publication.
                    if (blueprint == grade11)
                    {
                        Assert.True(isSupporting);
                        Assert.StartsWith("PED:UAE-MOE-MATH:L11:UNIFIED:", lesson.LessonCode, StringComparison.Ordinal);
                        Assert.Empty(lesson.OutcomeCodes);
                        Assert.Empty(lesson.Alignments);
                        Assert.True(string.IsNullOrWhiteSpace(lesson.OfficialReferenceCode));
                        return;
                    }

                    var approvedG6 =
                        blueprint.LogicalLevel == 6 &&
                        string.Equals(blueprint.Pathway, "General",
                            StringComparison.OrdinalIgnoreCase) &&
                        lesson.LessonCode.StartsWith(
                            "PED:UAE-MOE-MATH:L6:GENERAL:", StringComparison.Ordinal);
                    var approvedG7 =
                        blueprint.LogicalLevel == 7 &&
                        string.Equals(blueprint.Pathway, "General", StringComparison.OrdinalIgnoreCase) &&
                        lesson.LessonCode.StartsWith(
                            "PED:UAE-MOE-MATH:L7:GENERAL:", StringComparison.Ordinal);
                    var approvedG9 =
                        blueprint.LogicalLevel == 9 &&
                        string.Equals(blueprint.Pathway, "General", StringComparison.OrdinalIgnoreCase) &&
                        lesson.LessonCode.StartsWith(
                            "PED:UAE-MOE-MATH:L9:GENERAL:", StringComparison.Ordinal);
                    // First-party source lesson, without fabricated official outcomes.
                    if (approvedG6 || approvedG7 || approvedG9)
                    {
                        // Explicit first-party approval permits genuine skills
                        // without inventing official learning-outcome references.
                        // The canonical RoleRegistry explicitly marks these learning
                        // lessons as student-facing, not Supporting, despite
                        // absence of invented official outcome codes.
                        Assert.False(isSupporting);
                        Assert.Empty(lesson.OutcomeCodes);
                        Assert.Empty(lesson.Alignments);
                        Assert.True(string.IsNullOrWhiteSpace(lesson.OfficialReferenceCode));
                        return;
                    }
                    Assert.False(isSupporting);

                    // The exact G10 148-item candidate includes 100 original
                    // lessons with no accepted official textbook reference.
                    // Preserve the absence of fabricated official mappings.
                    if (blueprint == grade10 && string.IsNullOrWhiteSpace(lesson.OfficialReferenceCode))
                    {
                        Assert.StartsWith("PED:UAE-MOE-MATH:L10:GENERAL:", lesson.LessonCode, StringComparison.Ordinal);
                        Assert.Empty(lesson.OutcomeCodes);
                        Assert.Empty(lesson.Alignments);
                        return;
                    }

                    // The G4 owner-authored source audit explicitly records
                    // 49 lessons without an accepted official reference node.
                    // Do not invent official outcomes or imply source parity:
                    // the independent authority/release gate stays mandatory.
                    if (blueprint.LogicalLevel == 4 &&
                        string.Equals(blueprint.Pathway, "Common",
                            StringComparison.OrdinalIgnoreCase) &&
                        string.IsNullOrWhiteSpace(lesson.OfficialReferenceCode) &&
                        lesson.OutcomeCodes.Count == 0)
                    {
                        Assert.StartsWith(
                            "PED:UAE-MOE-MATH:L4:COMMON:",
                            lesson.LessonCode, StringComparison.Ordinal);
                        Assert.Empty(lesson.Alignments);
                    }
                    else
                    {
                        Assert.True(
                            lesson.OutcomeCodes.Count > 0 ||
                            !string.IsNullOrWhiteSpace(lesson.OfficialReferenceCode));
                    }
                });
        }
    }


    [Fact]
    public void RetiredUaeGrade11PathwaysCannotResolveAnyActiveLessonOrPracticeContract()
    {
        const string prefix = "PED:UAE-MOE-MATH:L11:";
        const string unifiedPrefix = prefix + "UNIFIED:";
        // The approved G11 Arabic handoff restores 130 lessons under the
        // single Unified pathway. The retired pathway identities stay absent.
        var documents = PedagogicalLessonBlueprintRegistry.LoadEmbeddedDocuments();
        var unified = Assert.Single(documents, x => x.PackCode == MathematicsCurriculumPackRegistry.UaeCode && x.LogicalLevel == 11);
        Assert.Equal("Unified", unified.Pathway);
        Assert.Equal(19, unified.Units.Count);
        Assert.Equal(130, unified.Lessons.Count);
        Assert.All(unified.Lessons, x => Assert.StartsWith(unifiedPrefix, x.LessonCode, StringComparison.Ordinal));
        Assert.DoesNotContain(documents.SelectMany(x => x.Lessons),
            x => x.LessonCode.StartsWith(prefix, StringComparison.Ordinal) &&
                 !x.LessonCode.StartsWith(unifiedPrefix, StringComparison.Ordinal));
        Assert.False(LessonPracticeContractRegistry.TryResolve(prefix + "ADVANCED:05:04:PARTIAL-FRACTIONS", out _));
        Assert.False(LessonPracticeContractRegistry.TryResolve(prefix + "GENERAL:01:06:RATES-AND-UNIT-RATES", out _));
        Assert.Contains(MathematicsCurriculumPackRegistry.All.Single(x => x.Code == MathematicsCurriculumPackRegistry.UaeCode).Levels,
            x => x.LogicalLevel == 12 && x.Pathway == "General");
    }

}
