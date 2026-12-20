using System.Globalization;
using System.Numerics;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

// Extend the existing shared exact engine only for multiple positive
// substitution roots. Ordinary log equations/intervals reuse Grade 10.
internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string ELSubstitution = "uae.g11.unified.u07.l05.exponential_substitution_root_set";
    private static bool ELSupports(string? f) => f == ELSubstitution;
    private static bool ELValid(string f, IReadOnlyDictionary<string,int> p) =>
        ELSupports(f) && p.Count==5 && new[]{"r","s","a","m","mode"}.All(p.ContainsKey)
        && p["r"] is >= -6 and <= 6 && p["s"] is >= -6 and <= 6
        && p["a"] is >= 1 and <= 3 && p["m"] is >= 1 and <= 4 && p["mode"] is 0 or 1;

    private static int[] ELRoots(IReadOnlyDictionary<string,int> p) =>
        new[]{p["r"],p["s"]}.Distinct().Where(x=>x>0).OrderBy(x=>x).ToArray();

    private static Item ELBuild(string f, Random random)
    {
        var p=new Dictionary<string,int>{{"r",random.Next(-6,7)},{"s",random.Next(-6,7)},
            {"a",random.Next(1,4)},{"m",random.Next(1,5)},{"mode",random.Next(2)}};
        int r=p["r"],s=p["s"],a=p["a"],m=p["m"],b=-a*(r+s),c=a*r*s;
        string eq=p["mode"]==0?$"{a}e^({2*m}x)+({b})e^({m}x)+({c})=0":
            $"{a}e^({m}x)+({b})+({c})e^(-{m}x)=0";
        string prompt=$"\u062d\u0644 {eq} \u0641\u064a \u0627\u0644\u0623\u0639\u062f\u0627\u062f \u0627\u0644\u062d\u0642\u064a\u0642\u064a\u0629. \u0627\u0643\u062a\u0628 \u062c\u0645\u064a\u0639 \u0627\u0644\u062c\u0630\u0648\u0631 \u0645\u0641\u0635\u0648\u0644\u0629 \u0628\u0641\u0648\u0627\u0635\u0644\u060c \u0628\u0635\u064a\u063a\u0629 ln(r)/m (\u0623\u0648 ln(r) \u0639\u0646\u062f\u0645\u0627 m=1)\u060c \u0623\u0648 \u0645\u0642\u0631\u0628\u0629 \u0625\u0644\u0649 \u062e\u0645\u0633\u0629 \u0645\u0646\u0627\u0632\u0644 \u0639\u0634\u0631\u064a\u0629. \u0627\u0643\u062a\u0628 \u2205 \u0625\u0630\u0627 \u0644\u0645 \u064a\u0648\u062c\u062f \u062d\u0644.";
        return new(f,prompt,ELSolve(f,p),AssessmentItemType.ShortAnswer,p);
    }

    private static string ELSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!ELValid(f,p))throw new InvalidOperationException("Invalid bounded exponential substitution parameters.");
        int[] roots=ELRoots(p);
        if(roots.Length==0)return "\u2205";
        return string.Join(",",roots.Select(r=>r==1?"0":p["m"]==1?$"ln({r})":$"ln({r})/{p["m"]}"));
    }

    private static bool ELMatches(string field,int root,int m)
    {
        if(field.StartsWith("ln(",StringComparison.Ordinal))
        {
            int close=field.IndexOf(')',3);
            if(close<4 || !int.TryParse(field[3..close],NumberStyles.None,CultureInfo.InvariantCulture,out int k)
                || k is <1 or >1000)return false;
            int n=1;
            if(close!=field.Length-1 && (field[close+1]!='/' ||
                !int.TryParse(field[(close+2)..],NumberStyles.None,CultureInfo.InvariantCulture,out n)
                || n is <1 or >16))return false;
            // ln(k)/n = ln(root)/m iff k^m = root^n. No floating-point
            // tolerance is used to accept exact symbolic answers.
            return BigInteger.Pow(k,m)==BigInteger.Pow(root,n);
        }
        if(!decimal.TryParse(field,NumberStyles.AllowLeadingSign|NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out decimal x)
            || Math.Abs(x)>10||x*100000m!=decimal.Truncate(x*100000m))return false;
        // Test the positive substitution variable against the rounding bucket.
        double lo=Math.Exp(m*((double)x-.000005)),hi=Math.Exp(m*((double)x+.000005));
        return lo<=root&&root<=hi;
    }

    private static bool ELVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!ELValid(f,p)||string.IsNullOrWhiteSpace(raw)||raw.Length>256)return false;
        string v=CNLogNorm(raw);
        // Independently enumerate the positive roots of the original
        // substitution polynomial; multiplying by e^(mx) never adds a root.
        int a=p["a"],b=-a*(p["r"]+p["s"]),c=a*p["r"]*p["s"];
        int[] roots=Enumerable.Range(1,6).Where(u=>a*u*u+b*u+c==0).ToArray();
        if(v is "\u2205" or "{}" or "empty")return roots.Length==0;
        if(v.StartsWith('{')&&v.EndsWith('}'))v=v[1..^1];
        var fields=v.Split(',');
        if(fields.Length!=roots.Length||roots.Length==0)return false;
        var matched=new HashSet<int>();
        foreach(string field in fields)
        {
            int[] hits=roots.Where(r=>ELMatches(field,r,p["m"])).ToArray();
            if(hits.Length!=1||!matched.Add(hits[0]))return false;
        }
        return true;
    }
}
