using System.Globalization;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

// Lesson-scoped exact extensions: rational exponents and base-change identities.
// Existing Grade 10 properties, models, and domain-filtered equations are shared.
internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string LogPropPrefix="uae.g11.unified.u07.l03.";
    private const string LogPropFractional=LogPropPrefix+"fractional_log_coefficients";
    private const string LogPropBase=LogPropPrefix+"log_base_from_point";
    private const string LogPropIdentity=LogPropPrefix+"mixed_base_identity";
    private static bool LogPropSupports(string? f)=>f is LogPropFractional or LogPropBase or LogPropIdentity;
    private static bool LogPropValid(string f,IReadOnlyDictionary<string,int> p)=>
        LogPropSupports(f)&&p.Count==8&&new[]{"b","u","v","w","m","n","s","mode"}.All(p.ContainsKey)&&
        p["b"] is >=2 and <=9&&p["u"] is >=-5 and <=5&&p["v"] is >=1 and <=5&&p["w"] is >=1 and <=5&&
        p["m"] is >=2 and <=5&&p["n"] is >=2 and <=5&&p["s"] is -1 or 1&&p["mode"] is >=0 and <=3;
    private static long LogPropPow(long x,int n){long a=1;for(int j=0;j<n;j++)a*=x;return a;}
    private static long LogPropGcd(long a,long b){a=Math.Abs(a);while(b!=0){long t=a%b;a=b;b=t;}return a;}
    private static string LogPropRat(long a,long b)
    {
        if(b<0){a=-a;b=-b;}long g=LogPropGcd(a,b);a/=g;b/=g;
        return b==1?a.ToString(CultureInfo.InvariantCulture):$"{a.ToString(CultureInfo.InvariantCulture)}/{b.ToString(CultureInfo.InvariantCulture)}";
    }
    private static string LogPropPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int b=p["b"],u=p["u"],v=p["v"],w=p["w"],m=p["m"],n=p["n"],s=p["s"],mode=p["mode"];
        if(f==LogPropFractional)
        {
            string l=$"log_{b}";
            if(mode%2==0)return $"حيث x,y>0، وسّع (1/{m}){l}(x^({u})·y^{v})−(1/{n}){l}((x+{w})^{m}) إلى A {l} x + B {l} y + C {l}(x+{w}). اكتب A,B,C ككسور أو أعداد صحيحة مفصولة بفواصل.";
            return $"حيث x,y>0، ادمج ({u}/{m}){l} x+({v}/{m}){l} y−({m}/{n}){l}(x+{w}) إلى {l}(x^A·y^B·(x+{w})^C). اكتب A,B,C ككسور أو أعداد صحيحة مفصولة بفواصل.";
        }
        if(f==LogPropBase)
        {
            long x=LogPropPow(b,v);
            string point=s==1?$"({x},{v})":$"({x},−{v})";
            return $"يمر منحنى y=log_B x بالنقطتين (1,0) و{point}. اكتب الأساس B كعدد صحيح أو كسر موجب، لا يساوي 1.";
        }
        return mode switch
        {
            0=>$"بسّط (log_{b}({LogPropPow(b,m)}))·(log_{LogPropPow(b,m)}({LogPropPow(b,n)})) إلى قيمة دقيقة.",
            1=>$"بسّط log_{b}({LogPropPow(b,m)}) / log_{b}({LogPropPow(b,n)}) ككسر أو عدد صحيح.",
            2=>$"بسّط {b}^(({u})log_{b}({v})−log_{b}({w})) ككسر أو عدد صحيح موجب.",
            _=>$"بسّط log_{LogPropPow(b,m)}({LogPropPow(b,n)}) إلى كسر أو عدد صحيح."
        };
    }
    private static Item LogPropBuild(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"b",random.Next(2,10)},{"u",random.Next(-5,6)},{"v",random.Next(1,6)},{"w",random.Next(1,6)},{"m",random.Next(2,6)},{"n",random.Next(2,6)},{"s",random.Next(2)==0?-1:1},{"mode",random.Next(4)}};
        return new(f,LogPropPrompt(f,p),LogPropSolve(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string LogPropSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!LogPropValid(f,p))throw new InvalidOperationException("Invalid bounded log properties parameters");
        int b=p["b"],u=p["u"],v=p["v"],w=p["w"],m=p["m"],n=p["n"];
        if(f==LogPropFractional)return string.Join(",",LogPropRat(u,m),LogPropRat(v,m),LogPropRat(-m,n));
        if(f==LogPropBase)return p["s"]==1?LogPropRat(b,1):LogPropRat(1,b);
        return p["mode"] switch {0=>LogPropRat(n,1),1=>LogPropRat(m,n),2=>LogPropRat(LogPropPow(v,Math.Max(u,0)),w*LogPropPow(v,Math.Max(-u,0))),_=>LogPropRat(n,m)};
    }
    private static string LogPropNormalize(string raw)=>string.Concat(raw.Trim().Select(ch=>ch switch{>= '٠' and <= '٩'=>(char)('0'+ch-'٠'),>= '۰' and <= '۹'=>(char)('0'+ch-'۰'),'−' or '–'=>'-','⁄' or '∕'=>'/','،' or '؛'=>',',_=>ch})).Replace(" ","").Trim('(',')');
    private static bool LogPropParse(string text,out long n,out long d)
    {
        n=0;d=1;var x=text.Split('/');
        if(x.Length is <1 or >2||!long.TryParse(x[0],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out n)||n is <-1000000 or >1000000)return false;
        if(x.Length==2&&(!long.TryParse(x[1],NumberStyles.None,CultureInfo.InvariantCulture,out d)||d is <1 or >1000000))return false;
        return true;
    }
    private static bool LogPropVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!LogPropValid(f,p)||string.IsNullOrWhiteSpace(raw)||raw.Length>128)return false;
        var xs=LogPropNormalize(raw).Split(',');
        int b=p["b"],u=p["u"],v=p["v"],w=p["w"],m=p["m"],n=p["n"];
        if(f==LogPropFractional)
        {
            if(xs.Length!=3||!LogPropParse(xs[0],out long a1,out long d1)||!LogPropParse(xs[1],out long a2,out long d2)||!LogPropParse(xs[2],out long a3,out long d3))return false;
            // Each exponent is independently determined by collecting the corresponding factor.
            return a1*m==d1*u&&a2*m==d2*v&&a3*n==-d3*m;
        }
        if(xs.Length!=1||!LogPropParse(xs[0],out long a,out long d))return false;
        if(f==LogPropBase)
        {
            if(a<=0||a==d)return false;
            // From B^(s*v)=b^v and positivity, equality of positive v-th roots suffices.
            return p["s"]==1?a==b*d:d==b*a;
        }
        return p["mode"] switch
        {
            0=>a==n*d,
            1=>a*n==d*m,
            2=>a>0&&a*w*LogPropPow(v,Math.Max(-u,0))==d*LogPropPow(v,Math.Max(u,0)),
            _=>a*m==d*n
        };
    }
}
