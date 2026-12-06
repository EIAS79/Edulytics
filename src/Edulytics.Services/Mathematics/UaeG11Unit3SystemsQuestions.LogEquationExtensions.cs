using System.Globalization;
using System.Numerics;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

// Stage C bounded extensions to the existing shared exact engine. Tests written, not run.
internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string ELXPrefix = "uae.g11.unified.u07.l05.";
    private static bool ELXSupports(string? f) => f is not null && f.StartsWith(ELXPrefix, StringComparison.Ordinal) &&
        f[ELXPrefix.Length..] is "affine_log_equation" or "log_power_root_set" or "log_rational_square_root_set"
        or "reciprocal_exponential_ratio" or "log_quotient_equation" or "log_variable_base_reciprocity"
        or "logistic_capacity" or "discrete_growth_threshold" or "sound_multiplier_change";
    private static bool ELXValid(string f, IReadOnlyDictionary<string,int> p) =>
        ELXSupports(f) && p.Count==8 && new[]{"b","n","a","h","m","k","r","s"}.All(p.ContainsKey)
        && p["b"] is >=2 and <=5 && p["n"] is >=1 and <=3 && p["a"] is >=1 and <=5
        && p["h"] is >=1 and <=6 && p["m"] is >=2 and <=4 && p["k"] is >=2 and <=7
        && p["r"] is >=2 and <=8 && p["s"] is 0 or 1;
    private static int ELXPow(int b,int n) => (int)BigInteger.Pow(b,n);
    private static string ELXRound(double x) => Math.Round(x,5,MidpointRounding.AwayFromZero).ToString("F5",CultureInfo.InvariantCulture);
    private static string ELXKey(string f) => f[ELXPrefix.Length..];
    private static Item ELXBuild(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"b",random.Next(2,6)},{"n",random.Next(1,4)},{"a",random.Next(1,6)},
            {"h",random.Next(1,7)},{"m",random.Next(2,5)},{"k",random.Next(2,8)},{"r",random.Next(2,9)},{"s",random.Next(2)}};
        int b=p["b"],n=p["n"],a=p["a"],h=p["h"],m=p["m"],k=p["k"],r=p["r"],s=p["s"];
        int v=ELXPow(b,n),shift=v-(k*k+h),delta=r*r-r;
        string basis=s==0?$"{b}":$"1/{b}";
        string prompt=ELXKey(f) switch
        {
            "affine_log_equation"=>$"حل {a}log_({basis})({m}x+({h}))+{k}={a*n+k}. اكتب x كعدد صحيح أو كسر مبسط وتحقق من المجال.",
            "log_power_root_set"=>$"حل log_{b}(x^{m}+({shift}))={n} في الأعداد الحقيقية. اكتب جميع الجذور إلى خمس منازل عشرية، مفصولة بفاصلة.",
            "log_rational_square_root_set"=>$"حل log_{b}(((x−{h})/(x+{k}))²)={2*(s+1)}. اكتب جميع الجذور كأعداد صحيحة أو كسور، مفصولة بفاصلة.",
            "reciprocal_exponential_ratio"=>s==0?$"حل (e^x+e^(−x))/(e^x−e^(−x))={r}. قرّب x إلى خمس منازل عشرية.":$"حل (e^x−e^(−x))/(e^x+e^(−x))=1/{r}. قرّب x إلى خمس منازل عشرية.",
            "log_quotient_equation"=>$"حل log_{b}(x)/log_{b}(x−{delta})=2. اكتب الحل الدقيق مع فحص المجال والمقام.",
            "log_variable_base_reciprocity"=>$"حل log_x({b})=log_{b}(x)، حيث x>0 وx≠1. اكتب الحلين كعددين أو كسرين مفصولين بفاصلة.",
            "logistic_capacity"=>$"في النموذج P(t)=L/(1+{a}e^(−{b}t))، وP(0)={100*k}، أوجد L.",
            "discrete_growth_threshold"=>$"كمية ابتدائية تزداد {r}% في كل فترة. أوجد أقل عدد صحيح من الفترات حتى تبلغ {m} أمثال البداية أو تتجاوزها. لا تقرّب قبل المقارنة.",
            "sound_multiplier_change"=>$"في النموذج الرياضي L=10log_10(I/I₀)، إذا أصبحت الشدة {r} أمثال قيمتها، فأوجد الزيادة في L إلى خمس منازل عشرية.",
            _=>throw new InvalidOperationException()
        };
        return new(f,prompt,ELXSolve(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static int ELXThreshold(int r,int m)
    {
        BigInteger num=1,den=1;int t=0;
        while(num<m*den){num*=100+r;den*=100;t++;}
        return t;
    }
    private static string ELXSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!ELXValid(f,p))throw new InvalidOperationException("Invalid bounded log parameters.");
        int b=p["b"],n=p["n"],a=p["a"],h=p["h"],m=p["m"],k=p["k"],r=p["r"],s=p["s"],v=ELXPow(b,n);
        int ratio=ELXPow(b,s+1); double root=Math.Pow(k*k+h,1.0/m);
        return ELXKey(f) switch
        {
            "affine_log_equation"=>s==0?LogPropRat(v-h,m):LogPropRat(1-h*v,m*v),
            "log_power_root_set"=>m%2==0?ELXRound(-root)+","+ELXRound(root):ELXRound(root),
            "log_rational_square_root_set"=>LogPropRat(h+ratio*k,1-ratio)+","+LogPropRat(h-ratio*k,1+ratio),
            "reciprocal_exponential_ratio"=>ELXRound(Math.Log((double)(r+1)/(r-1))/2),
            "log_quotient_equation"=>(r*r).ToString(CultureInfo.InvariantCulture),
            "log_variable_base_reciprocity"=>LogPropRat(1,b)+","+b,
            "logistic_capacity"=>(100*k*(1+a)).ToString(CultureInfo.InvariantCulture),
            "discrete_growth_threshold"=>ELXThreshold(r,m).ToString(CultureInfo.InvariantCulture),
            "sound_multiplier_change"=>ELXRound(10*Math.Log10(r)),
            _=>throw new InvalidOperationException()
        };
    }
    private static bool ELXVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!ELXValid(f,p)||string.IsNullOrWhiteSpace(raw)||raw.Length>256)return false;
        int b=p["b"],n=p["n"],a=p["a"],h=p["h"],m=p["m"],k=p["k"],r=p["r"],s=p["s"],v=ELXPow(b,n);
        string z=CNLogNorm(raw);var fields=z.Trim('{','}').Split(',');
        if(ELXKey(f)=="log_power_root_set")
        {
            int rad=k*k+h,shift=v-rad;
            bool ValidRoot(string x,bool positive)=>CNLogRounded(x,t=>Math.Pow(t,m)+shift-v,t=>Math.Pow(t,m)+shift>0&&(positive?t>0:t<0));
            return m%2!=0?fields.Length==1&&ValidRoot(fields[0],true):fields.Length==2&&
                ((ValidRoot(fields[0],true)&&ValidRoot(fields[1],false))||(ValidRoot(fields[0],false)&&ValidRoot(fields[1],true)));
        }
        if(ELXKey(f)=="reciprocal_exponential_ratio")
            return fields.Length==1&&CNLogRounded(fields[0],x=>(r-1)*Math.Exp(2*x)-(r+1),x=>x>0);
        if(ELXKey(f)=="sound_multiplier_change")
            return fields.Length==1&&CNLogRounded(fields[0],x=>Math.Pow(10,x/10)-r,x=>x>0);
        if(ELXKey(f) is "log_rational_square_root_set" or "log_variable_base_reciprocity")
        {
            if(fields.Length!=2||!LogPropParse(fields[0],out long u,out long d)||!LogPropParse(fields[1],out long w,out long e))return false;
            if(u*e==w*d)return false;
            if(ELXKey(f)=="log_variable_base_reciprocity")
            {
                bool Valid(long x,long y)=>x>0&&x!=y&&(x==b*y||b*x==y);
                return Valid(u,d)&&Valid(w,e);
            }
            int ratio=ELXPow(b,s+1);
            bool ValidR(long x,long y)=>x+k*y!=0&&x-h*y!=0&&Math.Abs(x-h*y)==ratio*Math.Abs(x+k*y);
            return ValidR(u,d)&&ValidR(w,e);
        }
        if(fields.Length!=1||!LogPropParse(fields[0],out long num,out long den))return false;
        switch(ELXKey(f))
        {
            case "affine_log_equation":
                long arg=m*num+h*den;return arg>0&&(s==0?arg==v*den:arg*v==den);
            case "log_quotient_equation":
                long delta=r*r-r,y=num-delta*den;return num>0&&y>0&&y!=den&&y*y==num*den;
            case "logistic_capacity":return num==100L*k*(1+a)*den;
            case "discrete_growth_threshold":
                if(num%den!=0||num/den is <1 or >500)return false;
                int t=(int)(num/den);BigInteger prevN=BigInteger.Pow(100+r,t-1),prevD=BigInteger.Pow(100,t-1);
                return prevN<m*prevD&&prevN*(100+r)>=m*prevD*100;
            default:return false;
        }
    }
}
