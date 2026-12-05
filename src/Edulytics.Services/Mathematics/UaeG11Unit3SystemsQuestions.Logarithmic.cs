using System.Globalization;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

// Bounded extension of the shared engine for signed argument transformations and invalid logarithm inputs.
internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string LogPrefix="uae.g11.unified.u07.l02.";
    private const string LogProfile=LogPrefix+"signed_log_profile", LogValue=LogPrefix+"log_domain_value";
    private static bool LogSupports(string? f)=>f is LogProfile or LogValue;
    private static bool LogValid(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!LogSupports(f)||p.Count!=8||!new[]{"b","a","h","k","c","s","x","mode"}.All(p.ContainsKey))return false;
        int m=p["mode"],x=p["x"];
        return (p["b"]==0||p["b"] is >=2 and <=10) && p["a"] is >=-3 and <=3 && p["a"]!=0 &&
            p["h"] is >=-4 and <=4 && p["k"] is >=-3 and <=3 && p["c"] is >=-3 and <=3 && p["c"]!=0 &&
            p["s"] is -1 or 1 && x is >=-20 and <=100 &&
            (f==LogProfile?m==0:m is >=0 and <=6 && (m==2?x<=0:m==3?x is -2 or 0 or 1:m==4?x is >=-20 and <=20:x>0));
    }
    private static double LogBase(IReadOnlyDictionary<string,int> p)
    {
        double b=p["b"]==0?Math.E:p["b"];return p["s"]==1?b:1/b;
    }
    private static string LogBaseText(IReadOnlyDictionary<string,int> p)
    {
        string b=p["b"]==0?"e":p["b"].ToString(CultureInfo.InvariantCulture);return p["s"]==1?b:"1/"+b;
    }
    private static string LogNumber(double v)=>Math.Round(v,4,MidpointRounding.AwayFromZero).ToString("F4",CultureInfo.InvariantCulture);
    private static string LogPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],h=p["h"],k=p["k"],c=p["c"],x=p["x"],m=p["mode"];
        string b=LogBaseText(p),arg=(x/10m).ToString(CultureInfo.InvariantCulture);
        if(f==LogProfile)return $"للدالة f(x)={a}·log_({b})({c}(x−({h})))+({k}) اكتب بالترتيب: المقارب الرأسي، اتجاه المجال (1 يمين،−1 يسار)، الرتابة (1 تزايد،−1 تناقص)، المقطع الأفقي x، وجود مقطع رأسي (1 نعم،0 لا)، قيمة المقطع الرأسي (0 إن لم يوجد)، اتجاه y قرب المقارب (1 نحو +∞،−1 نحو −∞). قرّب القيم غير الصحيحة لأربعة أجزاء عشرية وافصل بفواصل.";
        return m switch
        {
            0=>$"احسب log({arg}) للأساس 10 لأربعة أجزاء عشرية.",
            1=>$"احسب ln({arg}) لأربعة أجزاء عشرية.",
            2=>$"احسب log_({b})({x}) أو اكتب غير معرف إذا لم يكن حقيقيًا.",
            3=>$"احسب log_({x})(8) أو اكتب غير معرف إذا كان الأساس غير صالح.",
            4=>$"بسّط log_({b})(({b})^({x})) بدقة.",
            5=>$"بسّط ({b})^(log_({b})({arg})) بدقة.",
            _=>$"احسب log_({b})({arg}) لأربعة أجزاء عشرية."
        };
    }
    private static Item LogBuild(string f,Random random)
    {
        int m=f==LogProfile?0:random.Next(7),x=m==2?random.Next(-20,1):m==3?new[]{-2,0,1}[random.Next(3)]:m==4?random.Next(-20,21):random.Next(1,101);
        int[] bs=[0,2,3,4,5,6,7,8,9,10], cs=[-3,-2,-1,1,2,3];
        var p=new Dictionary<string,int>{{"b",bs[random.Next(bs.Length)]},{"a",new[]{-3,-2,-1,1,2,3}[random.Next(6)]},{"h",random.Next(-4,5)},{"k",random.Next(-3,4)},{"c",cs[random.Next(cs.Length)]},{"s",random.Next(2)==0?-1:1},{"x",x},{"mode",m}};
        return new(f,LogPrompt(f,p),LogSolve(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string LogSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!LogValid(f,p))throw new InvalidOperationException("Invalid bounded logarithm parameters");
        int a=p["a"],h=p["h"],k=p["k"],c=p["c"],s=p["s"],x=p["x"],m=p["mode"];double b=LogBase(p),arg=x/10.0;
        if(f==LogProfile)
        {
            bool y=-c*h>0;double root=h+Math.Pow(b,-(double)k/a)/c, y0=y?a*Math.Log(-c*h,b)+k:0;
            return string.Join(",",h,Math.Sign(c),Math.Sign(a*c*s),LogNumber(root),y?1:0,LogNumber(y0),-Math.Sign(a*s));
        }
        return m switch {0=>LogNumber(Math.Log10(arg)),1=>LogNumber(Math.Log(arg)),2 or 3=>"غير معرف",4=>x.ToString(CultureInfo.InvariantCulture),5=>(x/10m).ToString(CultureInfo.InvariantCulture),_=>LogNumber(Math.Log(arg,b))};
    }
    private static string LogNormalize(string raw)=>string.Concat(raw.Trim().Select(ch=>ch switch{>= '٠' and <= '٩'=>(char)('0'+ch-'٠'),>= '۰' and <= '۹'=>(char)('0'+ch-'۰'),'−' or '–'=>'-','٫'=>'.','،'=>',',_=>ch}));
    private static bool LogParse(string? raw,int count,out decimal[] vals)
    {
        vals=[];if(string.IsNullOrWhiteSpace(raw)||raw.Length>256)return false;
        string[] fields=LogNormalize(raw).Split(',');if(fields.Length!=count)return false;
        vals=new decimal[count];
        for(int i=0;i<count;i++)if(!decimal.TryParse(fields[i].Trim(),NumberStyles.AllowLeadingSign|NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out vals[i])||Math.Abs(vals[i])>1000000m)return false;
        return true;
    }
    private static bool LogRoundMatches(decimal x,double expected)=>double.IsFinite(expected)&&x*10000m==decimal.Truncate(x*10000m)&&x==(decimal)Math.Round(expected,4,MidpointRounding.AwayFromZero);
    private static bool LogVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!LogValid(f,p)||string.IsNullOrWhiteSpace(raw))return false;
        int a=p["a"],h=p["h"],k=p["k"],c=p["c"],s=p["s"],x=p["x"],m=p["mode"];
        double baseLn=s*(p["b"]==0?1:Math.Log(p["b"]));
        if(f==LogProfile)
        {
            if(!LogParse(raw,7,out var v))return false;
            bool y=c*(-h)>0;
            double root=h+Math.Exp(-k*baseLn/a)/c, y0=y?a*Math.Log(c*(-h))/baseLn+k:0;
            return v[0]==h&&v[1]==(c>0?1:-1)&&v[2]==(a*c*baseLn>0?1:-1)&&LogRoundMatches(v[3],root)&&v[4]==(y?1:0)&&LogRoundMatches(v[5],y0)&&v[6]==(a/baseLn>0?-1:1);
        }
        if(m is 2 or 3)return raw.Trim() is "غير معرف" or "غير معرّف" or "غير معرف حقيقيًا" or "undefined";
        if(!LogParse(raw,1,out var q))return false;
        if(m==4)return q[0]==x;
        if(m==5)return q[0]==x/10m;
        double expected=Math.Log(x/10.0)/(m==0?Math.Log(10):m==1?1:baseLn);
        return LogRoundMatches(q[0],expected);
    }
}
