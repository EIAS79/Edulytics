using System.Globalization;
using System.Text.RegularExpressions;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11U01L02RealNumberQuestions
{
    internal const string Linear = "uae.g11.unified.u01.l02.signed_fractional_distribution";
    internal const string Context = "uae.g11.unified.u01.l02.distributive_context_value";
    internal const string Multiple = "uae.g11.unified.u01.l02.defined_expression_multiple";

    static bool IsDistribution(string? f) => f is Linear or Context or Multiple;

    static bool DistributionParams(string f, IReadOnlyDictionary<string,int>? p, out int m,
        out int a,out int b,out int c,out int d,out int e,out int g)
    {
        m=a=b=c=d=e=g=0;
        return IsDistribution(f) && p is not null && p.Count==7
            &&p.TryGetValue("mode",out m)&&p.TryGetValue("a",out a)&&p.TryGetValue("b",out b)
            &&p.TryGetValue("c",out c)&&p.TryGetValue("d",out d)&&p.TryGetValue("e",out e)&&p.TryGetValue("g",out g)
            &&a is >=2 and <=9 && b is >=2 and <=9 && c is >=2 and <=9
            &&d is >=2 and <=9 && e is >=2 and <=9 && g is >=2 and <=9
            &&(f==Linear?m is >=0 and <=11:f==Context?m is >=0 and <=8:m==0);
    }

    static Item BuildDistribution(string family,Random r)
    {
        int a=r.Next(2,10),b=r.Next(2,10),c=r.Next(2,10),d=r.Next(2,10),e=r.Next(2,10),g=r.Next(2,10);
        int m=r.Next(family==Linear?12:family==Context?9:1);
        var p=new Dictionary<string,int>{{"mode",m},{"a",a},{"b",b},{"c",c},{"d",d},{"e",e},{"g",g}};
        string prompt=family==Linear ? m switch {
            0=>$"بسّط {a}x−{b}y+{c}x−{d}y.",
            1=>$"بسّط {a}({b}x+{c}y)+{d}({e}x−{g}y).",
            2=>$"بسّط −{a}({b}x−{c}y)−{d}(−{e}x+{g}y).",
            3=>$"بسّط (1/{a})({b}x+{c}y)+(1/{d})({e}x−{g}y).",
            4=>$"بسّط (1/{a})({b}x−{c}y)−(1/{d})({e}x+{g}y).",
            5=>$"بسّط −{a}({b}x+{c}y)−{d}({e}x+{g}z).",
            6=>$"بسّط ({b}/{a})({c}x−{e}y)+({g}/{d})({e}x−{c}y).",
            7=>$"بسّط −{a}({b}x+{c}y)−{d}({e}x−{g}z).",
            8=>$"بسّط −{a}x+{b}y−{c}x−{d}y.",
            9=>$"بسّط {a}({b}x+{c}y)−{d}({e}x+{g}y).",
            10=>$"بسّط −{a}(−{b}x+{c}y)−{d}(−{e}x+{g}y).",
            _=>$"بسّط −{a}({b}x+{c}y)−{d}({e}x−{g}y)."
        } + " اكتب التعبير المبسط، مستعملًا x وy وz وكسورًا دقيقة مثل 1/2x؛ احذف الحدود الصفرية."
        :family==Multiple?$"إذا كان u={a}x+{b}y، اكتب {c}({a*d}x+{b*d}y) بدلالة u فقط."
        :m switch {
            0=>$"أجر إنجاز كل عمل {a} دراهم. أنجز طالب في سبعة أيام بالترتيب {b}، {c}، {d}، {e}، {g}، {c}، {b} أعمال. احسب مجموع الدخل بالتوزيع.",
            1=>$"ورشة تستخدم {a} دفعات وزن كل منها {b} وربع kg، و{c} دفعات وزن كل منها {d} ونصف kg. احسب الكتلة الكلية.",
            2=>$"حديقة عرضها {a} m وطولها مقسم إلى {b} m و{c} m. احسب المساحة.",
            3=>$"مركز فيه {100*e} مشترك. نسب ثماني فئات منفصلة هي {a}%، 1%، {b}%، 0.5%، {c}%، 0.25%، {d}%، 0.1%. احسب عدد المشتركين في أعلى أربع فئات.",
            4=>$"وجبة دافئة سعرها {a} دراهم. اشتراها الطالب في يوم واحد من الأسبوع الأول ويومين من الثاني. احسب التكلفة.",
            5=>$"ميزانية وجبات 10 أيام هي {3*a+g*b} درهمًا. اشترى 3 وجبات دافئة بسعر {a}، والباردة بسعر {b}. كم وجبة باردة يستطيع شراءها من الباقي بحد أقصى 7 أيام؟",
            6=>$"ميزانية وجبات 10 أيام هي {3*a+g*b} درهمًا. اشترى 3 وجبات دافئة بسعر {a}، والباردة بسعر {b}. في كم يوم يلزم إحضار الوجبة من المنزل إذا اشترى أكبر عدد ممكن من الباردة؟",
            7=>$"سعر الدفتر {a} ونصف درهم. اشترت ثلاث مجموعات {b} و{c} و{d} دفاتر. احسب التكلفة.",
            _=>$"خياط يصنع {a} قطع طول كل منها {b} وثلاثة أرباع متر، و{c} قطع طول كل منها {d} وثلث متر. احسب إجمالي الطول."
        } + " اكتب الناتج العددي الدقيق دون الوحدة.";
        return new(family,prompt,"وزّع العوامل على كل حد، ثم اجمع الحدود المتشابهة فقط. راعِ الإشارة والوحدات والحد الأقصى للأيام.",
            AssessmentItemType.ShortAnswer,p);
    }

    static string LinearText(long x,long y,long z,long den)
    {
        string result="";
        foreach(var (value,letter) in new[]{(x,"x"),(y,"y"),(z,"z")})
        {
            if(value==0)continue;
            string coeff=Math.Abs(value)==den?"":Frac(Math.Abs(value),den);
            result+=(value<0?"-":result.Length==0?"":"+")+coeff+letter;
        }
        return result.Length==0?"0":result;
    }

    static string SolveDistribution(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!DistributionParams(f,p,out int m,out int a,out int b,out int c,out int d,out int e,out int g))
            throw new InvalidOperationException("Invalid bounded distribution parameters");
        if(f==Multiple)return FormattableString.Invariant($"{c*d}u");
        if(f==Linear)
        {
            (long x,long y,long z,long den)=m switch {
                0=>(a+c,-b-d,0,1),
                1=>(a*b+d*e,a*c-d*g,0,1),
                2=>(-a*b+d*e,a*c-d*g,0,1),
                3=>(b*d+e*a,c*d-g*a,0,a*d),
                4=>(b*d-e*a,-c*d-g*a,0,a*d),
                5=>(-a*b-d*e,-a*c,-d*g,1),
                6=>(b*c*d+g*e*a,-b*e*d-g*c*a,0,a*d),
                7=>(-a*b-d*e,-a*c,d*g,1),
                8=>(-a-c,b-d,0,1),
                9=>(a*b-d*e,a*c-d*g,0,1),
                10=>(a*b+d*e,-a*c-d*g,0,1),
                _=>(-a*b-d*e,-a*c+d*g,0,1)
            };
            return LinearText(x,y,z,den);
        }
        return m switch {
            0=>Frac(a*(2*b+2*c+d+e+g),1),
            1=>Frac(a*(4*b+1)+c*(4*d+2),4),
            2=>Frac(a*(b+c),1),
            3=>Frac(e*(a+b+c+d),1),
            4=>Frac(3*a,1),
            5=>Frac(Math.Min(7,g),1),
            6=>Frac(7-Math.Min(7,g),1),
            7=>Frac((2*a+1)*(b+c+d),2),
            _=>Frac(3*a*(4*b+3)+4*c*(3*d+1),12)
        };
    }

    // Parse a simplified linear expression with at most one term for each
    // variable. Coefficients are exact rational numbers; reject extraneous terms.
    static bool ParseLinear(string raw,string variables,out Dictionary<char,(long N,long D)> terms)
    {
        terms=new();
        string s=Normalize(raw).ToLowerInvariant().Replace("س","x").Replace("ص","y").Replace("ع","z").Replace("×","*");
        if(s=="0")return true;
        var matches=Regex.Matches(s,@"[+-]?(?:[0-9]{1,6}(?:/[0-9]{1,6}|\.[0-9]{1,6})?\*?)?[xyzu]");
        int pos=0;
        foreach(Match mat in matches)
        {
            if(mat.Index!=pos||(pos>0&&mat.Value[0] is not ('+' or '-')))return false;
            pos+=mat.Length;
            char v=mat.Value[^1];
            if(!variables.Contains(v)||terms.ContainsKey(v))return false;
            string q=mat.Value[..^1].TrimEnd('*');
            if(q is "" or "+")q="1";
            if(q=="-")q="-1";
            if(!Rational(q,out long n,out long d)||n==0)return false;
            terms.Add(v,(n,d));
        }
        return pos==s.Length&&terms.Count>0;
    }

    static bool EqualCoefficient(Dictionary<char,(long N,long D)> t,char v,long expectedN,long expectedD)
    {
        if(!t.TryGetValue(v,out var q))return expectedN==0;
        return q.N*expectedD==expectedN*q.D;
    }

    static bool VerifyDistribution(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!DistributionParams(f,p,out int m,out int a,out int b,out int c,out int d,out int e,out int g)
            ||string.IsNullOrWhiteSpace(raw)||raw.Length>128)return false;
        if(f==Multiple)
            return ParseLinear(raw,"u",out var u)&&EqualCoefficient(u,'u',c*d,1);
        if(f==Linear)
        {
            if(!ParseLinear(raw,"xyz",out var t))return false;
            // Evaluate the source expression on each basis vector: independent
            // coefficient oracle, without calling Solve or comparing answer text.
            for(int j=0;j<3;j++)
            {
                long x=j==0?1:0,y=j==1?1:0,z=j==2?1:0;
                long den=m is 3 or 4 or 6?a*d:1;
                long v=m switch {
                    0=>a*x-b*y+c*x-d*y,
                    1=>a*(b*x+c*y)+d*(e*x-g*y),
                    2=>-a*(b*x-c*y)-d*(-e*x+g*y),
                    3=>d*(b*x+c*y)+a*(e*x-g*y),
                    4=>d*(b*x-c*y)-a*(e*x+g*y),
                    5=>-a*(b*x+c*y)-d*(e*x+g*z),
                    6=>b*d*(c*x-e*y)+g*a*(e*x-c*y),
                    7=>-a*(b*x+c*y)-d*(e*x-g*z),
                    8=>-a*x+b*y-c*x-d*y,
                    9=>a*(b*x+c*y)-d*(e*x+g*y),
                    10=>-a*(-b*x+c*y)-d*(-e*x+g*y),
                    _=>-a*(b*x+c*y)-d*(e*x-g*y)
                };
                if(!EqualCoefficient(t,"xyz"[j],v,den))return false;
            }
            return true;
        }
        if(!Rational(raw,out long n,out long q))return false;
        // Exact context checks use expanded subtotals or direct budget limits.
        return m switch {
            0=>n==q*(a*b+a*c+a*d+a*e+a*g+a*c+a*b),
            1=>4*n==q*(4*a*b+a+4*c*d+2*c),
            2=>n==q*(a*b+a*c),
            3=>n==q*(e*a+e*b+e*c+e*d),
            4=>n==q*(a+2*a),
            5=>q!=0&&n%q==0&&n/q>=0&&n/q<=7&&b*(n/q)<=g*b&&(n/q==7||b*(n/q+1)>g*b),
            6=>q!=0&&n%q==0&&n/q>=0&&n/q<=7&&b*(7-n/q)<=g*b&&(n/q==0||b*(8-n/q)>g*b),
            7=>2*n==q*((2*a+1)*b+(2*a+1)*c+(2*a+1)*d),
            _=>12*n==q*(12*a*b+9*a+12*c*d+4*c)
        };
    }
}
