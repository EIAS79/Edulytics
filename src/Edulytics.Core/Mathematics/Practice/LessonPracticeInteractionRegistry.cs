using System.Text.Json;

namespace Edulytics.Core.Mathematics.Practice;

public enum LessonPracticeInteractionKind
{
    IntegerKeypad = 1,
    NumericEntry = 2,
    FractionEntry = 3,
    RelationChoice = 4,
    StructuredEntry = 5,
    ContractDriven = 6
}

public sealed record LessonPracticeInteractionContract(
    string FamilyId,
    LessonPracticeInteractionKind InteractionKind,
    string AnswerType,
    IReadOnlyList<string> Representations,
    bool HasVisualRepresentation);

/// <summary>
/// Presentation contract for every question family that may appear in
/// lesson-launched Practice. Mathematical generation remains owned by the
/// question engine; this registry only selects the learner interaction.
/// </summary>
public static class LessonPracticeInteractionRegistry
{
    private const string ResourceName =
        "Edulytics.Core.Mathematics.Generation.question-family-registry.v1.json";

    private static readonly IReadOnlyDictionary<
        string,
        LessonPracticeInteractionContract> ByFamily =
        Load();

    public static IReadOnlyCollection<
        LessonPracticeInteractionContract> All =>
        ByFamily.Values
            .OrderBy(x => x.FamilyId, StringComparer.Ordinal)
            .ToArray();

    public static bool TryResolve(
        string familyId,
        out LessonPracticeInteractionContract? contract)
    {
        contract = null;
        if (string.IsNullOrWhiteSpace(familyId))
            return false;

        return ByFamily.TryGetValue(
            familyId.Trim(),
            out contract);
    }

    private static IReadOnlyDictionary<
        string,
        LessonPracticeInteractionContract> Load()
    {
        var assembly =
            typeof(LessonPracticeInteractionRegistry).Assembly;

        using var stream =
            assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException(
                $"Missing embedded question-family registry: {ResourceName}.");

        using var document =
            JsonDocument.Parse(stream);

        var result =
            new Dictionary<
                string,
                LessonPracticeInteractionContract>(
                StringComparer.Ordinal);

        foreach (var family in document.RootElement
                     .GetProperty("families")
                     .EnumerateArray())
        {
            if (!family.TryGetProperty(
                    "lessonPracticeRouting",
                    out var routing) ||
                routing.ValueKind != JsonValueKind.True)
            {
                continue;
            }

            var id =
                family.GetProperty("id").GetString()?.Trim()
                ?? string.Empty;

            var answerType =
                family.GetProperty("answerType").GetString()?.Trim()
                ?? string.Empty;

            var representations =
                family.TryGetProperty(
                    "representations",
                    out var representationRows)
                    ? representationRows
                        .EnumerateArray()
                        .Select(x => x.GetString()?.Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(x => x!)
                        .Distinct(StringComparer.Ordinal)
                        .ToArray()
                    : [];

            if (string.IsNullOrWhiteSpace(id))
                throw new InvalidOperationException(
                    "Lesson Practice question family has no id.");

            var interaction =
                ResolveInteraction(id, answerType);

            var hasVisual =
                representations.Any(IsVisualRepresentation);

            if (!result.TryAdd(
                    id,
                    new LessonPracticeInteractionContract(
                        id,
                        interaction,
                        answerType,
                        representations,
                        hasVisual)))
            {
                throw new InvalidOperationException(
                    $"Duplicate Lesson Practice interaction family: {id}.");
            }
        }

        return result;
    }

    private static LessonPracticeInteractionKind ResolveInteraction(
        string familyId,
        string answerType)
    {
        // U06 responses are keyed LONGER/DIFFERENCE/RESULT/EQUATION,
        // never bare <,>,= choice; center/manual measurement needs a teacher.
        if(familyId.StartsWith("usccss.g1.u06.l",StringComparison.Ordinal) &&
           answerType=="contract_defined")
            return LessonPracticeInteractionKind.ContractDriven;

        // G1 U08 has a keyed DIFFERENCE=number Compare story, not
        // the generic symbol-only relation choice interface.
        if (familyId=="usccss.g1.u08.l06.compare_difference_story" &&
            answerType=="contract_defined")
            return LessonPracticeInteractionKind.ContractDriven;

        // G1 U04 L16-L23 answers are keyed strings (SYMBOL, ORDER, TENS,
        // ONES, COUNT/GAP), not the bare relation-choice widget. Keep the
        // original exact answer contract for the source-goal digital tasks.
        if (familyId.StartsWith("usccss.g1.u04.l",StringComparison.Ordinal) &&
            int.TryParse(familyId.AsSpan("usccss.g1.u04.l".Length,2),out var u04Number) &&
            u04Number>=16&&u04Number<=23&&answerType=="contract_defined")
            return LessonPracticeInteractionKind.ContractDriven;

        // Source-specific G1 two-digit comparison prompts use structured
        // RELATION=GREATER/LESS/EQUAL or SYMBOL=<,>,= entries, not a single
        // RelationChoice response. Preserve that real grading contract.
        if ((familyId.StartsWith("usccss.g1.u04.l14.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u04.l15.",StringComparison.Ordinal)) &&
            answerType == "contract_defined")
            return LessonPracticeInteractionKind.ContractDriven;

        // Structured comparison families may share a ".compare" family prefix
        // without using the < = > response shape. Resolve their declared answer
        // contract before the generic comparison fallback.
        if ((familyId.StartsWith("usccss.g1.u03.l09.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u03.l10.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u03.l11.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u03.l12.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u03.l13.",StringComparison.Ordinal)) &&
            answerType == "contract_defined")
            return LessonPracticeInteractionKind.ContractDriven;

        if ((familyId.StartsWith("usccss.g1.u03.l04.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u03.l05.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u03.l06.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u03.l07.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u03.l08.",StringComparison.Ordinal)) &&
            answerType == "contract_defined")
            return LessonPracticeInteractionKind.ContractDriven;

        if ((familyId.StartsWith("usccss.g1.u02.l21.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u02.l22.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u03.l01.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u03.l02.",StringComparison.Ordinal) ||
             familyId.StartsWith("usccss.g1.u03.l03.",StringComparison.Ordinal)) &&
            answerType == "contract_defined")
            return LessonPracticeInteractionKind.ContractDriven;

        if ((familyId.StartsWith("usccss.g1.u02.story.",StringComparison.Ordinal) ||
             familyId == "usccss.g1.u02.story.compare_unknowns_equations" ||
             familyId.StartsWith("usccss.g1.u02.compare.",StringComparison.Ordinal)) &&
            answerType == "contract_defined")
            return LessonPracticeInteractionKind.ContractDriven;

        // G2 U01 L18 category comparisons ask for an exact count/gap,
        // not a <, = or > relation. Numeric answerType takes precedence.
        if (familyId.StartsWith("usccss.g2.u01.l18.",StringComparison.Ordinal) &&
            answerType=="exact_integer")
            return LessonPracticeInteractionKind.IntegerKeypad;

        // G2 U02 L03 compare-gap answers are integers, not bare <,=,>.
        if(familyId.StartsWith("usccss.g2.u02.l03.",StringComparison.Ordinal) &&
           answerType=="exact_integer")
            return LessonPracticeInteractionKind.IntegerKeypad;

        // UAE Grade 1 supports structured exact-response families, including
        // compare_models/compare_symbols: a word in the ID must never replace
        // the declared answer contract with a bare <,=,> response widget.
        if (familyId.StartsWith("uae.g1.", StringComparison.Ordinal) &&
            answerType == "contract_defined")
            return LessonPracticeInteractionKind.ContractDriven;

        // G9/G10 original coefficient-only arithmetic has a single signed
        // integer answer. The two exact solver/verifier families are shared;
        // their registry still declares contract_defined for general routing.
        // Render an integer keypad instead of a free-text/structured widget.
        // This does NOT authorize Practice; capability remains fail-closed
        // until Stage D explicitly certifies the exact lesson mapping.
        if (answerType == "contract_defined" &&
            familyId is "uae.g9.general.u07.l01.add_coefficient" or
                        "uae.g9.general.u07.l01.subtract_coefficient")
            return LessonPracticeInteractionKind.IntegerKeypad;

        // G10 U04L04 has an unordered pair of integer roots; it is not a
        // single numeric answer nor an arbitrary generic contract widget.
        if(answerType=="contract_defined" &&
           (familyId=="uae.g10.general.u04.l04.completed_square_roots" ||
            familyId=="uae.g10.general.u04.l05.integer_roots_formula"))
            return LessonPracticeInteractionKind.StructuredEntry;

        // Real-number inverse pairs require a two-part structured response.
        if (familyId.StartsWith("uae.g11.unified.u01.l02.", StringComparison.Ordinal) &&
            answerType == "contract_defined")
            return LessonPracticeInteractionKind.StructuredEntry;

        // G11-003 response pairs and formulas use a bounded structured contract.
        if (familyId.StartsWith("uae.g11.unified.u01.l03.", StringComparison.Ordinal) &&
            answerType == "contract_defined")
            return LessonPracticeInteractionKind.StructuredEntry;

        if ((familyId.StartsWith("uae.g11.unified.u02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u03.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u03.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u03.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u03.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u03.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u03.l06.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u03.l07.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u03.l08.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u03.l09.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u04.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u04.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u04.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u04.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u04.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u04.l06.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u04.l07.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u05.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u05.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u05.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u05.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u05.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u06.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u06.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u06.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u06.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u07.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u07.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u07.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u07.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u07.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u07.l07.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u08.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u08.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u08.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u08.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u08.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u08.l06.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u08.l07.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u09.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u09.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u09.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u09.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u09.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u09.l06.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u09.l07.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u10.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u10.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u10.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u10.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u10.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u11.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u11.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u11.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u11.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u11.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u11.l06.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u12.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u12.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u12.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u12.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u12.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u12.l06.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u12.l07.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u12.l08.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u13.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u13.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u13.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u13.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u13.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u13.l06.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u13.l07.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u13.l08.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u14.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u14.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u14.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u14.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u14.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u14.l06.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u15.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u15.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u15.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u15.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u15.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u16.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u16.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u16.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u16.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u16.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u16.l06.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u16.l07.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u16.l08.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u16.l09.", StringComparison.Ordinal)) &&
            (answerType is "contract_defined" or "exact_interval_or_union" or "enum_text"))
            return LessonPracticeInteractionKind.StructuredEntry;

        if (familyId.StartsWith("uae.g11.unified.u01.l06.", StringComparison.Ordinal) &&
            (answerType is "contract_defined" or "exact_interval_or_union" or "enum_text"))
            return LessonPracticeInteractionKind.StructuredEntry;

        if (familyId.StartsWith("uae.g11.unified.u01.l05.", StringComparison.Ordinal) &&
            (answerType is "contract_defined" or "exact_interval_or_union" or "enum_text"))
            return LessonPracticeInteractionKind.StructuredEntry;

        // G11-004 has a single exact-rational value contract, not a structured root set.
        if (familyId == "uae.g11.unified.u01.l04.signed_rational_absolute_value" &&
            answerType == "exact_rational")
            return LessonPracticeInteractionKind.FractionEntry;

        if (familyId.StartsWith("uae.g11.unified.u01.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u17.l02.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u17.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u17.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u17.l06.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u18.l01.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u18.l03.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u18.l04.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u18.l05.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u18.l06.", StringComparison.Ordinal) || familyId.StartsWith("uae.g11.unified.u19.l02.", StringComparison.Ordinal) &&
            answerType == "contract_defined")
            return LessonPracticeInteractionKind.StructuredEntry;

        // Whole polynomial is a symbolic structured response, not a numeric coefficient.
        if(answerType=="contract_defined" &&
           (familyId=="uae.g11.unified.u01.l01.source_symbolic" ||
            familyId=="uae.g10.general.u01.l01.full_polynomial_add_subtract_expression" ||
            familyId=="uae.g10.general.u01.l02.full_monomial_polynomial_product" ||
            familyId=="uae.g10.general.u01.l03.full_polynomial_product" ||
            familyId=="uae.g10.general.u01.l04.full_special_product" ||
            familyId=="uae.g10.general.u03.l08.inverse2_entry" ||
            familyId=="uae.g10.general.u01.l10.monomial_division_expression" ||
            familyId=="uae.g10.general.u01.l05.gcf_complete_factor" ||
            familyId=="uae.g10.general.u01.l05.zero_product_roots" ||
            familyId=="uae.g10.general.u01.l06.monic_full_factor" ||
            familyId=="uae.g10.general.u01.l06.monic_integer_roots" ||
            familyId=="uae.g10.general.u01.l06.monic_prime_over_integers" ||
            familyId=="uae.g10.general.u01.l07.nonmonic_full_factor" ||
            familyId=="uae.g10.general.u01.l07.nonmonic_rational_roots" ||
            familyId=="uae.g10.general.u01.l07.nonmonic_prime_over_integers" ||
            familyId=="uae.g10.general.u01.l08.full_difference_squares_factor" ||
            familyId=="uae.g10.general.u01.l08.difference_squares_rational_roots" ||
            familyId=="uae.g10.general.u01.l09.full_perfect_square_factor" ||
            familyId=="uae.g10.general.u01.l09.classify_perfect_square" ||
            familyId=="uae.g10.general.u01.l09.shifted_square_two_roots" ||
            familyId=="uae.g10.general.u01.l10.full_linear_divisor_quotient"))
            return LessonPracticeInteractionKind.StructuredEntry;

        // Declared numeric answer type is authoritative. Families named compare*
        // may ask for a numerical gap, not a <, =, > relation.
        if ((familyId=="uae.g10.general.u05.l04.quadratic_root_set" || familyId=="uae.g10.general.u05.l05.property_root_set") && answerType=="contract_defined")
            return LessonPracticeInteractionKind.StructuredEntry;

        if (answerType=="exact_integer")
            return LessonPracticeInteractionKind.IntegerKeypad;

        if (answerType is "side_label" or "boolean" or "ordered_labels")
            return LessonPracticeInteractionKind.StructuredEntry;

        if (string.Equals(
                answerType,
                "relation",
                StringComparison.Ordinal) ||
            familyId.Contains(
                ".compare",
                StringComparison.Ordinal) ||
            familyId.EndsWith(
                ".comparison",
                StringComparison.Ordinal))
        {
            return LessonPracticeInteractionKind.RelationChoice;
        }

        return answerType switch
        {
            "exact_integer" =>
                LessonPracticeInteractionKind.IntegerKeypad,

            "exact_decimal" or
            "exact_scalar" =>
                LessonPracticeInteractionKind.NumericEntry,

            "exact_rational" or
            "exact_fraction" =>
                LessonPracticeInteractionKind.FractionEntry,

            "exact_polynomial_expression" or
            "exact_ordered_pair" or
            "exact_vector" or
            "exact_ordered_ratio" or
            "exact_ordered_ratio_three_term" or
            "exact_interval_or_union" or
            "quotient_and_remainder" or
            "enum_text" =>
                LessonPracticeInteractionKind.StructuredEntry,

            "contract_defined" =>
                LessonPracticeInteractionKind.ContractDriven,

            _ =>
                throw new InvalidOperationException(
                    $"Unsupported Lesson Practice answer type " +
                    $"{answerType} for {familyId}.")
        };
    }

    private static bool IsVisualRepresentation(
        string representation) =>
        representation is not (
            "symbolic" or
            "contextual" or
            "textual_constraint");
}
