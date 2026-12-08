using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    // Existing registered exact family IDs used by the unified G11 source
    // contracts. Keep their response types and original-parameter verification.
    private const string SharedDerivative = "calculus.polynomial.derivative.exact";
    private const string SharedIntegral = "calculus.polynomial.definite_integral.exact";
    private const string SharedMean = "statistics.mean.arithmetic.exact";
    private static readonly string[] SharedMeanKeys = ["v1", "v2", "v3", "v4", "v5"];
    private static readonly string[] SharedPolynomialKeys = ["a", "b", "c", "d"];

    internal static bool SharedCalculusStatisticsSupports(string? family) =>
        family is SharedDerivative or SharedIntegral or SharedMean;

    private static bool SharedBounded(IReadOnlyDictionary<string, int> p, string key, int low, int high) =>
        p.TryGetValue(key, out var value) && value >= low && value <= high;

    private static bool SharedParametersValid(string family, IReadOnlyDictionary<string, int> p)
    {
        if (family == SharedMean)
            return SharedMeanKeys.All(key => SharedBounded(p, key, -60, 60));
        if (family is not (SharedDerivative or SharedIntegral) ||
            !SharedPolynomialKeys.All(key => SharedBounded(p, key, -12, 12)))
            return false;
        return family == SharedDerivative ||
            (SharedBounded(p, "lower", -8, 8) &&
             SharedBounded(p, "upper", -8, 8) && p["lower"] <= p["upper"]);
    }

    private static string SharedPolynomial(params int[] coefficients)
    {
        // Coefficients in ascending degree order. Omit zero terms.
        var parts = new List<string>();
        for (int degree = coefficients.Length - 1; degree >= 0; degree--)
        {
            int value = coefficients[degree];
            if (value == 0) continue;
            int magnitude = Math.Abs(value);
            string term = degree == 0 ? N(magnitude) :
                (magnitude == 1 ? "" : N(magnitude)) + "x" + (degree == 1 ? "" : "^" + degree);
            parts.Add((value < 0 ? "-" : parts.Count > 0 ? "+" : "") + term);
        }
        return parts.Count == 0 ? "0" : string.Concat(parts);
    }

    internal static (string Prompt, string Solution) SharedCalculusStatisticsDescribe(
        string family, IReadOnlyDictionary<string, int> p, bool arabic)
    {
        if (!SharedParametersValid(family, p))
            throw new InvalidOperationException("Invalid shared exact family parameters.");
        if (family == SharedMean)
        {
            string values = string.Join(", ", SharedMeanKeys.Select(key => N(p[key])));
            return arabic
                ? ($"احسب المتوسط الحسابي الدقيق للقيم: {values}.", "اجمع القيم الخمس ثم اقسم المجموع على 5؛ اكتب القيمة الدقيقة.")
                : ($"Find the exact arithmetic mean of {values}.", "Add all five values and divide the sum by 5; give the exact value.");
        }
        string expression = SharedPolynomial(p["d"], p["c"], p["b"], p["a"]);
        if (family == SharedDerivative)
            return arabic
                ? ($"إذا كان f(x)={expression}، فأوجد المشتقة f'(x) في صورة كثيرة حدود.", "طبق قاعدة القوة على كل حد، ومشتقة الحد الثابت صفر؛ اجمع الحدود الناتجة.")
                : ($"Differentiate f(x)={expression}. Give f'(x) as a polynomial.", "Apply the power rule to each term, differentiate the constant to zero, and combine the terms.");
        string lower = N(p["lower"]), upper = N(p["upper"]);
        return arabic
            ? ($"احسب التكامل المحدد للدالة f(x)={expression} من x={lower} إلى x={upper} بدقة.", "أوجد دالة أصلية باستعمال قاعدة القوة، ثم اطرح قيمتها عند الحد السفلي من قيمتها عند الحد العلوي.")
            : ($"Evaluate the exact definite integral of f(x)={expression} from x={lower} to x={upper}.", "Find an antiderivative using the power rule and subtract its value at the lower bound from its value at the upper bound.");
    }

    private static Item SharedCalculusStatisticsBuild(string family, Random random)
    {
        var p = new Dictionary<string, int>();
        if (family == SharedMean)
        {
            foreach (string key in SharedMeanKeys) p[key] = random.Next(-40, 41);
        }
        else
        {
            foreach (string key in SharedPolynomialKeys) p[key] = random.Next(-9, 10);
            if (p["a"] == 0 && p["b"] == 0 && p["c"] == 0) p["b"] = 1;
            if (family == SharedIntegral)
            {
                p["lower"] = random.Next(-4, 4);
                p["upper"] = p["lower"] + random.Next(1, 6);
            }
        }
        var wording = SharedCalculusStatisticsDescribe(family, p, arabic: false);
        return new(family, wording.Prompt, wording.Solution, AssessmentItemType.ShortAnswer, p);
    }

    private static long SharedAntiderivativeTimes12(IReadOnlyDictionary<string, int> p, long x) =>
        3L * p["a"] * x * x * x * x + 4L * p["b"] * x * x * x +
        6L * p["c"] * x * x + 12L * p["d"] * x;

    private static string SharedCalculusStatisticsSolve(string family, IReadOnlyDictionary<string, int> p)
    {
        if (!SharedParametersValid(family, p))
            throw new InvalidOperationException("Invalid shared exact family parameters.");
        return family switch
        {
            SharedMean => N(SharedMeanKeys.Sum(key => (long)p[key]), SharedMeanKeys.Length),
            SharedDerivative => SharedPolynomial(p["c"], 2 * p["b"], 3 * p["a"]),
            SharedIntegral => N(SharedAntiderivativeTimes12(p, p["upper"]) -
                                SharedAntiderivativeTimes12(p, p["lower"]), 12),
            _ => throw new InvalidOperationException("Unsupported shared exact family.")
        };
    }

    private static long SharedPolynomialAtHalfTimes8(IReadOnlyDictionary<string, int> p, long t) =>
        p["a"] * t * t * t + 2L * p["b"] * t * t + 4L * p["c"] * t + 8L * p["d"];

    private static bool SharedCalculusStatisticsVerify(
        string family, IReadOnlyDictionary<string, int> p, string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw) || raw.Length > 192 || !SharedParametersValid(family, p))
            return false;
        if (family == SharedMean)
        {
            long sum = 0;
            foreach (string key in SharedMeanKeys) sum += p[key];
            return Eq(raw, sum, SharedMeanKeys.Length);
        }
        if (family == SharedDerivative)
        {
            // Derive each coefficient from the original degree, independently of
            // the generated answer text; accept algebraically equivalent polynomials.
            int[] original = [p["d"], p["c"], p["b"], p["a"]];
            var expected = new int[original.Length - 1];
            for (int degree = 1; degree < original.Length; degree++)
                expected[degree - 1] = degree * original[degree];
            return BoundedLaurentPolynomialResponse.Equivalent(raw, SharedPolynomial(expected), ["x"], []);
        }
        if (family == SharedIntegral)
        {
            // Simpson's rule is exact for every polynomial of degree <= 3.
            // Evaluate in integers at twice the coordinate: independent of the
            // solver's antiderivative and valid even when the interval is zero.
            long lower = p["lower"], upper = p["upper"];
            long weighted = SharedPolynomialAtHalfTimes8(p, 2 * lower) +
                4L * SharedPolynomialAtHalfTimes8(p, lower + upper) +
                SharedPolynomialAtHalfTimes8(p, 2 * upper);
            return Eq(raw, (upper - lower) * weighted, 48);
        }
        return false;
    }
}
