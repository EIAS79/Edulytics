using Edulytics.Core.Mathematics.Practice;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class LessonPracticeInteractionRegistryTests
{
    [Fact]
    public void EveryRuntimeLessonPracticeFamilyHasAnInteractionContract()
    {
        var runtimeFamilies = LessonPracticeContractRegistry.All
            .SelectMany(contract =>
                contract.AllowedQuestionFamilies)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();

        Assert.NotEmpty(runtimeFamilies);

        var missing = runtimeFamilies
            .Where(family =>
                !LessonPracticeInteractionRegistry.TryResolve(
                    family,
                    out _))
            .ToArray();

        Assert.Empty(missing);
    }

    [Fact]
    public void EveryRegistryLessonPracticeFamilyHasAPresentationInteraction()
    {
        // Preserve eight Algebra 2 families; Grade 12 Section 1.1 adds four explicit function interactions.
        var algebra2 = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId.StartsWith("usccss.g11.alg2.", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(8, algebra2.Length);
        // Preserve the legacy 1,691 families independently of the
        // 100 new UAE Grade 1 first-party exact lesson families.
        var uaeGrade1 = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId.StartsWith("uae.g1.", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(100, uaeGrade1.Length);
        var uaeGrade2 = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId.StartsWith("uae.g2.", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(90, uaeGrade2.Length);
        // Grade 3 adds 107 explicitly typed presentation families. Protect the
        // pre-existing 1,691-family baseline without misclassifying new UAE
        // families as legacy or reducing registry coverage.
        var uaeGrade3 = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId.StartsWith("uae.g3.", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(107, uaeGrade3.Length);
        // The owner-authored Grade 4 132-lesson release adds exactly 295
        // separately routed question families. Keep the legacy baseline
        // unchanged and certify the entire expanded registry below.
        var uaeGrade4 = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId.StartsWith("uae.g4.", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(295, uaeGrade4.Length);
        // UAE Grade 5 adds 308 explicitly routed first-party families. Preserve
        // the previously certified registry baseline without hiding any legacy drift.
        var uaeGrade5 = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId.StartsWith("uae.g5.", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(308, uaeGrade5.Length);
        // Add exactly the owner-authored UAE G6 interaction families while
        // keeping the prior 1,691 generic/legacy families unchanged.
        var uaeGrade6 = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId.StartsWith("uae.g6.", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(192, uaeGrade6.Length);
        // Grade 7 General adds seven independently verified solid-geometry
        // and scale families; keep the original 1,691 other families intact.
        var uaeGrade7 = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId.StartsWith("uae.g7.u09.", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(7, uaeGrade7.Length);
        // G8 owner-scoped 76-lesson remediation adds 19 exact question families
        // to 16 previously independently audited semantic families. Preserve
        // the 1,691 original non-G8 interaction contracts byte-for-byte.
        var uaeGrade8 = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId.StartsWith("uae.g8.", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(35, uaeGrade8.Length);
        // Grade 9 General adds precisely 27 separately registered first-party
        // presentation families. Protect the legacy baseline independently,
        // rather than disguising the extra families as unexplained drift.
        var uaeGrade9 = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId.StartsWith("uae.g9.general.", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(27, uaeGrade9.Length);
        var grade8Symbolic = new HashSet<string>(StringComparer.Ordinal)
        {
            "uae.g8.u01.l03.monomial_multiply",
            "uae.g8.u01.l03.monomial_divide",
            "uae.g8.u01.l04.monomial_power",
            "uae.g8.u02.l03.write_two_step_equation"
        };
        Assert.All(uaeGrade8, contract =>
        {
            var expected = grade8Symbolic.Contains(contract.FamilyId)
                ? "contract_defined"
                : contract.FamilyId == "uae.g8.u01.l05.negative_integer_exponent"
                    ? "exact_fraction"
                    : "exact_integer";
            Assert.Equal(expected, contract.AnswerType);
            Assert.Equal(expected switch
            {
                "contract_defined" => LessonPracticeInteractionKind.ContractDriven,
                "exact_fraction" => LessonPracticeInteractionKind.FractionEntry,
                _ => LessonPracticeInteractionKind.IntegerKeypad
            }, contract.InteractionKind);
            Assert.False(contract.HasVisualRepresentation);
        });
        // G10 U01L02 adds exactly one bounded distribution-equation family.
        var grade10DistributedEquation = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId == "uae.g10.general.u01.l02.distributed_linear_equation_integer_root")
            .ToArray();
        Assert.Single(grade10DistributedEquation);
        Assert.Equal(LessonPracticeInteractionKind.IntegerKeypad, grade10DistributedEquation[0].InteractionKind);
        var grade10 = LessonPracticeInteractionRegistry.All.Where(x =>
            x.FamilyId.StartsWith("uae.g10.general.", StringComparison.Ordinal)).ToArray();
        // 545 previously registered interactions plus 23 rational and 96 remaining G10 candidate families.
        Assert.Equal(664, grade10.Length);
        var uaeGrade11 = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId.StartsWith("uae.g11.unified.", StringComparison.Ordinal))
            .ToArray();
        Assert.Equal(629, uaeGrade11.Length);
        // Three existing shared exact families gained lesson routing in the
        // G11 release; count them separately from the preserved legacy cohort.
        var sharedG11Routed = LessonPracticeInteractionRegistry.All
            .Where(x => x.FamilyId is "calculus.polynomial.derivative.exact" or
                "calculus.polynomial.definite_integral.exact" or
                "statistics.mean.arithmetic.exact")
            .ToArray();
        Assert.Equal(3, sharedG11Routed.Length);
        Assert.Equal(1691,
            LessonPracticeInteractionRegistry.All.Count - grade10.Length -
            algebra2.Length - uaeGrade1.Length - uaeGrade2.Length -
            uaeGrade3.Length - uaeGrade4.Length - uaeGrade5.Length -
            uaeGrade6.Length - uaeGrade7.Length - uaeGrade8.Length -
            uaeGrade9.Length - uaeGrade11.Length - sharedG11Routed.Length);

        Assert.All(
            LessonPracticeInteractionRegistry.All,
            contract =>
            {
                Assert.False(
                    string.IsNullOrWhiteSpace(
                        contract.FamilyId));
                Assert.False(
                    string.IsNullOrWhiteSpace(
                        contract.AnswerType));
                Assert.True(
                    Enum.IsDefined(
                        contract.InteractionKind));
            });
    }

    [Fact]
    public void TwoByTwoSystemFamilyNowHasActualStructuredLearnerInteraction()
    {
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(
            "algebra.linear.systems.two_by_two.integer_coefficients", out var contract));
        Assert.NotNull(contract);
        Assert.Equal("exact_ordered_pair", contract.AnswerType);
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry, contract.InteractionKind);
    }

    [Theory]
    [InlineData("usccss.t001.g1.dot_pair_sum")]
    [InlineData("usccss.t001.g1.add_one_or_two")]
    [InlineData("usccss.t001.g1.subtract_one_or_two")]
    [InlineData("usccss.t001.g1.mixed_add_subtract")]
    [InlineData("usccss.t001.g1.make_ten_missing_part")]
    [InlineData("usccss.t001.g1.sort_math_tools")]
    [InlineData("usccss.t001.g1.sort_shape_cards")]
    [InlineData("usccss.t001.g1.class_survey_categories")]
    [InlineData("usccss.t001.g1.choose_dot_expression")]
    [InlineData("usccss.t001.g1.choose_tool_sort")]
    [InlineData("usccss.t001.g1.choose_shape_chart")]
    [InlineData("usccss.t001.g1.choose_survey_table")]
    public void AllTwelveT001FamiliesHaveSafeIntegerKeypadAndVisualInteraction(string family)
    {
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var contract));
        Assert.NotNull(contract);
        Assert.Equal(LessonPracticeInteractionKind.IntegerKeypad,contract.InteractionKind);
        Assert.True(contract.HasVisualRepresentation);
        Assert.Equal("exact_integer",contract.AnswerType);
    }

    [Theory]
    [InlineData("usccss.t001.g1.write_dot_expression")]
    [InlineData("usccss.t001.g1.construct_tool_sort")]
    [InlineData("usccss.t001.g1.collect_survey_graph")]
    public void NewT001AuthoringFamiliesAreContractDriven(string family)
    {
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var contract));
        Assert.NotNull(contract);
        Assert.Equal(LessonPracticeInteractionKind.ContractDriven,contract.InteractionKind);
        Assert.Equal("contract_defined",contract.AnswerType);
        Assert.True(contract.HasVisualRepresentation);
    }

    [Fact]
    public void L08ConstructedShapeGraphUsesAContractDrivenInteraction()
    {
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(
            "usccss.t001.g1.construct_shape_graph",out var contract));
        Assert.NotNull(contract);
        Assert.Equal(LessonPracticeInteractionKind.ContractDriven, contract.InteractionKind);
        Assert.Equal("contract_defined", contract.AnswerType);
        Assert.True(contract.HasVisualRepresentation);
    }

    [Theory]
    [InlineData("usccss.g1.u01.l01.count_collection_to20")]
    [InlineData("usccss.g1.u01.l01.add_dot_cubes_to10")]
    public void G1CountAndAddInteractiveQuestionsUseDotVisualsAndIntegerKeypad(string family)
    {
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family, out var contract));
        Assert.NotNull(contract);
        Assert.True(contract!.HasVisualRepresentation);
        Assert.Equal(LessonPracticeInteractionKind.IntegerKeypad, contract.InteractionKind);
    }

    [Theory]
    [InlineData(
        "fractions.compare.unlike.common_denominator",
        LessonPracticeInteractionKind.RelationChoice)]
    [InlineData(
        "fractions.of_quantity.build",
        LessonPracticeInteractionKind.IntegerKeypad)]
    [InlineData(
        "fractions.add_subtract.common_denominator.build",
        LessonPracticeInteractionKind.FractionEntry)]
    [InlineData(
        "geometry.coordinate.evaluate_linear_rule",
        LessonPracticeInteractionKind.IntegerKeypad)]
    [InlineData(
        "algebra.linear.inequality.ax_plus_b_relation_c",
        LessonPracticeInteractionKind.StructuredEntry)]
    public void KnownFamiliesResolveExpectedInteraction(
        string family,
        LessonPracticeInteractionKind expected)
    {
        Assert.True(
            LessonPracticeInteractionRegistry.TryResolve(
                family,
                out var contract));

        Assert.NotNull(contract);
        Assert.Equal(
            expected,
            contract!.InteractionKind);
    }
}
