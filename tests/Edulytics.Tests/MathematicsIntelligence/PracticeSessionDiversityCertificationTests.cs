using System.Text.RegularExpressions;
using Edulytics.Core.Mathematics.Practice;
using Edulytics.Services.Mathematics;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class PracticeSessionDiversityCertificationTests
{
    [Fact]
    public void EveryLessonPracticeContractGeneratesVerifiedDiverseSession()
    {
        var engine = new ExactSkillContractQuestionEngine();
        var failures = new List<string>();
        var contracts = LessonPracticeContractRegistry.All
            .OrderBy(x => x.LessonCode, StringComparer.Ordinal)
            .ToArray();

        // Lock the existing certified catalogue independently of the expanding
        // Grade12 verified-subskill cohort; every new entry must still generate
        // 10 varied questions and pass the same verification below.
        const string grade12Prefix = "PED:US-CCSS-MATH:HS:ADV:PRECALC:OPENSTAX-2017:";
        // All 48 General and 52 Advanced legacy G10 contracts are retired.
        // The 97 declared new candidates are exercised only in isolated G10
        // CI; none are silently counted as previously certified contracts.
        Assert.DoesNotContain(contracts, x => x.LessonCode.StartsWith(
            "PED:UAE-MOE-MATH:L10:", StringComparison.Ordinal));
        Assert.Equal(5110 - 93 + 132 - 59 + 128 - 62 + 78 - 77 + 76 - 77 - 220 - 100 - 123 + 130, contracts.Count(x => !x.LessonCode.StartsWith(
            grade12Prefix, StringComparison.Ordinal)));
        Assert.Equal(130, contracts.Count(x => x.LessonCode.StartsWith(
            "PED:UAE-MOE-MATH:L11:UNIFIED:", StringComparison.Ordinal)));
        Assert.DoesNotContain(contracts, x => x.LessonCode.StartsWith(
            "PED:UAE-MOE-MATH:L11:", StringComparison.Ordinal) &&
            !x.LessonCode.StartsWith("PED:UAE-MOE-MATH:L11:UNIFIED:", StringComparison.Ordinal));
        Assert.InRange(contracts.Count(x => x.LessonCode.StartsWith(
            grade12Prefix, StringComparison.Ordinal)), 21, 73);

        for (var index = 0; index < contracts.Length; index++)
        {
            var contract = contracts[index];
            var allowed = contract.AllowedQuestionFamilies
                .Distinct(StringComparer.Ordinal)
                .ToArray();

            if (allowed.Length == 0)
            {
                failures.Add($"{contract.LessonCode}: no allowed question families");
                continue;
            }

            const int questionCount = 10;

            // The exact kernel bounds a single request to 64 families.
            // Wide source contracts still receive ten verified questions per
            // batch; every approved family remains in the tested scope.
            var batches = allowed.Length > 64 ? allowed.Chunk(questionCount).ToArray() : new[] { allowed };
            for (var batchIndex = 0; batchIndex < batches.Length; batchIndex++)
            {
                var batch = batches[batchIndex];
                try
                {
                    var questions = engine.Generate(
                        "lesson-session-certification",
                        contract.LessonCode,
                        batch,
                        ExactSkillQuestionDifficulty.Standard,
                        questionCount,
                        730000 + index + batchIndex * 100000,
                        []);

                    if (questions.Count != questionCount)
                        failures.Add($"{contract.LessonCode}: generated {questions.Count}/{questionCount}");

                    if (questions
                        .Select(x => x.ExposureFingerprint)
                        .Distinct(StringComparer.Ordinal)
                        .Count() != questions.Count)
                    {
                        failures.Add($"{contract.LessonCode}: duplicate exposure fingerprint");
                    }

                    var observedFamilies = questions
                        .Select(x => x.Family)
                        .Distinct(StringComparer.Ordinal)
                        .ToHashSet(StringComparer.Ordinal);

                    foreach (var expectedFamily in batch.Take(questionCount))
                    {
                        if (!observedFamilies.Contains(expectedFamily))
                            failures.Add($"{contract.LessonCode}: family not represented in session: {expectedFamily}");
                    }

                    foreach (var question in questions)
                    {
                        if (!allowed.Contains(question.Family, StringComparer.Ordinal))
                            failures.Add($"{contract.LessonCode}: generated disallowed family {question.Family}");

                        if (string.IsNullOrWhiteSpace(question.Prompt))
                            failures.Add($"{contract.LessonCode}/{question.Family}: blank prompt");

                        if (string.IsNullOrWhiteSpace(question.Solution))
                            failures.Add($"{contract.LessonCode}/{question.Family}: blank solution");

                        if (!ExactSkillContractQuestionEngine.Verify(
                                question.Family,
                                question.Parameters,
                                question.CorrectAnswer))
                        {
                            failures.Add($"{contract.LessonCode}/{question.Family}: verifier rejected answer");
                        }
                    }
                }
                catch (Exception ex)
                {
                    failures.Add(
                        $"{contract.LessonCode} [{string.Join(",", batch)}]: " +
                        $"{ex.GetType().Name}: {ex.Message}");
                }
            }
        }

        Assert.True(
            failures.Count == 0,
            "Lesson Practice session certification failures: " +
            string.Join(" | ", failures.Take(100)) +
            (failures.Count > 100
                ? $" (+{failures.Count - 100} more)"
                : string.Empty));
    }

    [Fact]
    public void EveryLessonPracticeFamilyCanSustainItsCertifiedMeaningfulSessionCapacity()
    {
        var engine = new ExactSkillContractQuestionEngine();
        var families = LessonPracticeContractRegistry.All
            .SelectMany(contract => contract.AllowedQuestionFamilies)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();

        // Certify the actual maximum number of distinct first-party source
        // models in these explicitly enumerated UAE G5 finite families.
        // Counts come from the original generators (four fixed triangle growth
        // rounds, five growth weeks, six angle-pattern or toothpick models,
        // eight fraction pairs, symbolic models, circle descriptions or
        // quadrilateral descriptions). Do not add cosmetic duplicates or
        // invent extra lesson models to satisfy an impossible ten-item quota.
        // The separate per-lesson test still certifies ten diverse verified
        // questions across each lesson's approved family mix. Every other
        // family below must independently sustain ten distinct questions.
        var finiteG5FamilyCapacities = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["uae.g5.u02.l02.triangle_growth"] = 4,
            ["uae.g5.u06.l06.model_unknown_minus"] = 8,
            ["uae.g5.u06.l06.model_unknown_plus"] = 8,
            ["uae.g5.u06.l07.compare_three_six_growth"] = 6,
            ["uae.g5.u06.l07.matchstick_adjacent_squares"] = 6,
            ["uae.g5.u06.l07.matchstick_shared_triangles"] = 6,
            ["uae.g5.u06.l07.matchstick_square_diagonal"] = 6,
            ["uae.g5.u06.l08.compare_weekly_growth"] = 5,
            ["uae.g5.u07.l08.reducible_fraction_to_decimal"] = 8,
            ["uae.g5.u12.l02.acute_angle_count"] = 6,
            ["uae.g5.u12.l02.obtuse_angle_count"] = 6,
            ["uae.g5.u12.l02.right_angle_count"] = 6,
            ["uae.g5.u12.l02.third_angle"] = 6,
            ["uae.g5.u12.l03.triangle_angle_type"] = 6,
            ["uae.g5.u12.l04.circle_segment_classify"] = 8,
            ["uae.g5.u12.l05.opposite_equal_angle_pairs"] = 8,
            ["uae.g5.u12.l05.opposite_equal_pairs"] = 8,
            ["uae.g5.u12.l05.opposite_parallel_pairs"] = 8,
            ["uae.g5.u12.l05.right_angle_count"] = 8,
            ["uae.g5.u12.l06.quadrilateral_most_specific"] = 8
        };
        Assert.Equal(20, finiteG5FamilyCapacities.Count);
        Assert.All(finiteG5FamilyCapacities.Keys, family => Assert.Contains(family, families));
        // Some Grade 6 exact learning models have a deliberately finite
        // source-defined scenario space: a binary property, four operation
        // classes, five repeated-group counts, or nine powers of ten.
        // Certify the real unique capacity, never cosmetic duplicates.
        var finiteG6FamilyCapacities =
            UaeG6FinitePracticeFamilyCapacity.FamilyCapacities;
        Assert.Equal(15, finiteG6FamilyCapacities.Count);
        Assert.All(finiteG6FamilyCapacities.Keys, family => Assert.Contains(family, families));

        var failures = new List<string>();

        for (var index = 0; index < families.Length; index++)
        {
            var family = families[index];

            try
            {
                var questionCount = finiteG5FamilyCapacities.TryGetValue(family, out var certifiedCapacity)
                    ? certifiedCapacity
                    : finiteG6FamilyCapacities.TryGetValue(family, out var g6Capacity)
                        ? g6Capacity : 10;

                var questions = engine.Generate(
                    "family-session-capacity-certification",
                    family,
                    [family],
                    ExactSkillQuestionDifficulty.Standard,
                    questionCount,
                    910000 + index,
                    []);

                if (questions.Count != questionCount)
                    failures.Add($"{family}: generated {questions.Count}/{questionCount}");

                if (questions
                    .Select(x => x.ExposureFingerprint)
                    .Distinct(StringComparer.Ordinal)
                    .Count() != questionCount)
                {
                    failures.Add($"{family}: duplicate exposure fingerprints");
                }

                foreach (var question in questions)
                {
                    if (!ExactSkillContractQuestionEngine.Verify(
                            question.Family,
                            question.Parameters,
                            question.CorrectAnswer))
                    {
                        failures.Add($"{family}: verifier rejected generated answer");
                    }
                }
            }
            catch (Exception ex)
            {
                failures.Add(
                    $"{family}: {ex.GetType().Name}: {ex.Message}");
            }
        }

        Assert.True(
            failures.Count == 0,
            "Question-family ten-item capacity failures: " +
            string.Join(" | ", failures));
    }

    [Fact]
    public void ShapeDimensionProvidesGenuineQuestionFormAndSemanticDiversity()
    {
        const string family = "supporting.geometry.shape_dimension";
        var engine = new ExactSkillContractQuestionEngine();

        var questions = engine.Generate(
            "shape-form-certification",
            family,
            [family],
            ExactSkillQuestionDifficulty.Standard,
            10,
            20260923,
            []);

        Assert.Equal(10, questions.Count);

        var forms = questions
            .Select(question => question.Parameters["form"])
            .Distinct()
            .OrderBy(value => value)
            .ToArray();

        Assert.True(
            forms.Length >= 3,
            $"Expected at least 3 genuine shape question forms, got {string.Join(",", forms)}.");

        var semanticKeys = questions
            .Select(question =>
                PracticeSemanticQuestionIdentityPolicy
                    .Create(
                        question.Family,
                        question.Parameters)
                    .Key)
            .ToArray();

        Assert.Equal(
            questions.Count,
            semanticKeys.Distinct(StringComparer.Ordinal).Count());

        Assert.All(
            questions,
            question => Assert.True(
                ExactSkillContractQuestionEngine.Verify(
                    question.Family,
                    question.Parameters,
                    question.CorrectAnswer)));
    }

    [Fact]
    public void QuantifiedRelationshipsMultistepFamilyHasMultipleReasoningForms()
    {
        const string family = "supporting.reasoning.multistep";

        var questions = new ExactSkillContractQuestionEngine().Generate(
            "multistep-diversity-certification",
            "PED:CAMBRIDGE-INTL-MATH:S6:6AS-MD-1:BUILD",
            [family],
            ExactSkillQuestionDifficulty.Standard,
            16,
            20260920,
            []);

        Assert.Equal(16, questions.Count);
        Assert.All(
            questions,
            question =>
                Assert.True(
                    ExactSkillContractQuestionEngine.Verify(
                        question.Family,
                        question.Parameters,
                        question.CorrectAnswer)));

        var modes = questions
            .Select(question => question.Parameters["mode"])
            .Distinct()
            .OrderBy(x => x)
            .ToArray();

        Assert.True(
            modes.Length >= 3,
            $"Expected at least 3 multistep reasoning modes, got {string.Join(",", modes)}.");

        var promptShapes = questions
            .Select(question => NormalizePromptShape(question.Prompt))
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            promptShapes.Length >= 3,
            $"Expected at least 3 prompt structures, got {promptShapes.Length}.");
    }

    [Fact]
    public void PowersOf10LessonsResolveToFourDedicatedQuestionFamilies()
    {
        Assert.True(
            SupportingPracticeTargetRuleRegistry.TryResolve(
                "PED:CAMBRIDGE-INTL-MATH:S6:6NPV-1:APPLY",
                "Powers of 10: Reason and Apply",
                out var rule));

        Assert.NotNull(rule);
        Assert.Equal("powers-of-ten-primary", rule!.Id);
        Assert.Equal(
            new[]
            {
                "supporting.powers10.evaluate",
                "supporting.powers10.multiply",
                "supporting.powers10.divide",
                "supporting.powers10.missing_exponent"
            },
            rule.Families);
    }

    [Fact]
    public void PowersOf10PracticeRoutingDoesNotRewriteReviewedLessonBodyRecipe()
    {
        Assert.True(
            SupportingPracticeTargetRuleRegistry.TryGetById(
                "powers-of-ten-primary",
                out var powersOfTen));
        Assert.True(
            SupportingPracticeTargetRuleRegistry.TryGetById(
                "powers-roots",
                out var reviewedLegacyRecipe));

        Assert.NotNull(powersOfTen);
        Assert.NotNull(reviewedLegacyRecipe);
        Assert.Equal(
            reviewedLegacyRecipe!.Content,
            powersOfTen!.Content);
        Assert.NotEqual(
            reviewedLegacyRecipe.Families,
            powersOfTen.Families);
    }

    [Fact]
    public void QuantifiedRelationshipsSupportsAllEightReasoningTemplates()
    {
        const string family = "supporting.reasoning.multistep";
        var engine = new ExactSkillContractQuestionEngine();
        var questions = Enumerable.Range(0, 8)
            .Select(mode =>
                engine.Generate(
                    "multistep-template-certification",
                    "PED:CAMBRIDGE-INTL-MATH:S6:6AS-MD-1:BUILD",
                    [family],
                    ExactSkillQuestionDifficulty.Standard,
                    1,
                    81000 + mode,
                    [],
                    preferredVariant: mode)[0])
            .ToArray();

        Assert.Equal(
            Enumerable.Range(0, 8),
            questions.Select(question => question.Parameters["mode"]));

        Assert.Equal(
            8,
            questions
                .Select(question => NormalizePromptShape(question.Prompt))
                .Distinct(StringComparer.Ordinal)
                .Count());

        Assert.All(
            questions,
            question => Assert.True(
                ExactSkillContractQuestionEngine.Verify(
                    question.Family,
                    question.Parameters,
                    question.CorrectAnswer)));
    }

    [Fact]
    public void StructuredTilingCoverageCanSustainTenIndependentQuestions()
    {
        // The original four configurations exhaust a ten-item exact session.
        // More geometrically distinct positive/negative mosaics are required;
        // relaxing uniqueness or the certified ten-item target is not a fix.
        const string family = "usccss.g6.u01.l01.structured_tiling_coverage";
        var questions = new ExactSkillContractQuestionEngine().Generate(
            "g6-structured-tiling-regression",
            family,
            [family],
            ExactSkillQuestionDifficulty.Standard,
            10,
            20261102,
            []);

        Assert.Equal(10, questions.Count);
        Assert.Equal(10, questions.Select(x => x.ExposureFingerprint)
            .Distinct(StringComparer.Ordinal).Count());
        Assert.All(questions, question => Assert.True(
            ExactSkillContractQuestionEngine.Verify(
                question.Family, question.Parameters, question.CorrectAnswer)));
        Assert.All(questions, question => Assert.Contains(
            "The placed pieces are:", question.Prompt, StringComparison.Ordinal));
    }

    private static string NormalizePromptShape(string prompt) =>
        Regex.Replace(
            Regex.Replace(
                prompt.ToLowerInvariant(),
                @"-?\d+(?:\.\d+)?",
                "#",
                RegexOptions.CultureInvariant),
            @"\s+",
            " ",
            RegexOptions.CultureInvariant)
        .Trim();
}