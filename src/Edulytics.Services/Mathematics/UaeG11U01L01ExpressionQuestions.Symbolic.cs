using System.Globalization;
using System.Text.RegularExpressions;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11U01L01ExpressionQuestions
{
    internal const string SourceSymbolic = "uae.g11.unified.u01.l01.source_symbolic";

    private static bool ReadSymbolic(IReadOnlyDictionary<string,int>? p,
        out int m,out int a,out int b,out int c)
    {
        m=a=b=c=0;
        return p is not null && p.Count==4 && p.TryGetValue("mode",out m)
            && p.TryGetValue("a",out a) && p.TryGetValue("b",out b)
            && p.TryGetValue("c",out c) && m is >=0 and <=3
            && a is >=1 and <=8 && b is >=1 and <=10 && c is >=1 and <=8;
    }

    private static Item BuildSymbolic(Random random)
    {
        int m=random.Next(4),a=random.Next(1,9),b=random.Next(1,11),c=random.Next(1,9);
        string prompt=m switch
        {
            0=>$"مثلث قاعدته (س+{b}) وارتفاعه {2*a}س. اكتب كثير الحدود المبسط لمساحته بدلالة س، بترتيب الدرجات تنازليًا.",
            1=>$"مخروط قطر قاعدته {2*a}س وارتفاعه {3*b}س. اكتب كثير الحدود المبسط الذي يساوي حجم المخروط مقسومًا على π بدلالة س.",
            2=>$"جسم على ارتفاع {100*a} متر يهبط بمعدل {b} متر/ثانية. اكتب كثير الحدود المبسط لارتفاعه بعد س ثانية.",
            _=>$"مثلث أطوال أضلاعه {a+b} و{b+c} و{c+a} سم. احسب المساحة الدقيقة بصيغة هيرون. اكتب عددًا صحيحًا أو جذرًا مثل 6√6 (يمكن كتابة 6sqrt(6))."
        };
        return new Item(SourceSymbolic,prompt,
            "اكتب الصيغة المناسبة ثم عوّض وبسّط. في المخروط نصف القطر نصف طول القطر، وفي هيرون احسب نصف المحيط ثم الجذر.",
            AssessmentItemType.ShortAnswer,new Dictionary<string,int>{{"mode",m},{"a",a},{"b",b},{"c",c}});
    }

    private static string SolveSymbolic(IReadOnlyDictionary<string,int> p)
    {
        if(!ReadSymbolic(p,out int m,out int a,out int b,out int c))
            throw new InvalidOperationException("Invalid bounded symbolic parameters.");
        if(m!=3)
        {
            int[] terms=m switch {0=>[0,a*b,a,0,0],1=>[0,0,0,a*a*b,0],_=>[100*a,-b,0,0,0]};
            return UaeG10MonomialPolynomialResponse.Format(terms);
        }
        int n=(a+b+c)*a*b*c, k=1;
        for(int i=2;i*i<=n;i++)
            while(n%(i*i)==0){n/=i*i;k*=i;}
        return n==1?k.ToString(CultureInfo.InvariantCulture):
            (k==1?"":k.ToString(CultureInfo.InvariantCulture))+"√"+n.ToString(CultureInfo.InvariantCulture);
    }

    private static bool VerifySymbolic(IReadOnlyDictionary<string,int> p,string? response)
    {
        if(!ReadSymbolic(p,out int m,out int a,out int b,out int c)
            || string.IsNullOrWhiteSpace(response)||response.Length>128)return false;
        if(m==3)
        {
            // Compare positive squared area via the independent side-length identity.
            string s=string.Concat(Normalize(response).Where(ch=>!char.IsWhiteSpace(ch)));
            long x=a+b,y=b+c,z=c+a;
            long target=(x+y+z)*(-x+y+z)*(x-y+z)*(x+y-z);
            if(long.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out long integer))
                return integer is >0 and <=100000 && 16*integer*integer==target;
            var match=Regex.Match(s,@"^(?<k>[0-9]{0,5})(?:√(?<n>[0-9]{1,6})|sqrt\((?<n>[0-9]{1,6})\))$",RegexOptions.CultureInvariant);
            if(!match.Success)return false;
            long k=match.Groups["k"].Length==0?1:long.Parse(match.Groups["k"].Value,CultureInfo.InvariantCulture);
            long n=long.Parse(match.Groups["n"].Value,CultureInfo.InvariantCulture);
            return k>0&&n>0&&16*k*k*n==target;
        }
        if(!UaeG10MonomialPolynomialResponse.TryParse(response,out int[] terms))return false;
        // A degree <=4 polynomial is uniquely determined by five distinct values.
        for(int x=-2;x<=2;x++)
        {
            long actual=0;
            for(int i=4;i>=0;i--)actual=actual*x+terms[i];
            long expected=m switch
            {
                0=>(long)(x+b)*(2*a*x)/2,
                1=>(long)(2*a*x)*(2*a*x)*(3*b*x)/12,
                _=>100L*a-b*x
            };
            if(actual!=expected)return false;
        }
        return true;
    }
}
