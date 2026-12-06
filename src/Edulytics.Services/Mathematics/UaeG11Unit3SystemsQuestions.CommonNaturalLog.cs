using System.Globalization;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string CNLogPrefix="uae.g11.unified.u07.l04.";
    private const string CNLogIntersection=CNLogPrefix+"cross_base_log_intersection";
    private const string CNLogInterval=CNLogPrefix+"cross_base_log_interval";
    private const string CNLogPower=CNLogPrefix+"shifted_log_power_interval";
    private const string CNLogReciprocal=CNLogPrefix+"ln_reciprocal_argument_interval";
    private static bool CNLogSupports(string? f)=>f is CNLogIntersection or CNLogInterval or CNLogPower or CNLogReciprocal;
    private static bool CNLogValid(string f,IReadOnlyDictionary<string,int> p)=>
        CNLogSupports(f)&&p.Count==8&&new[]{"b","a","r","s","h","k","c","op"}.All(p.ContainsKey)&&
        p["b"] is >=2 and <=5&&p["a"] is >=1 and <=4&&p["r"] is >=1 and <=4&&p["s"]>p["r"]&&p["s"]<=9&&
        p["h"] is >=-5 and <=5&&p["k"] is >=1 and <=3&&p["c"] is >=1 and <=6&&p["op"] is >=0 and <=3;
    private static string CNLogRelation(int op)=>op switch{0=>"<",1=>"≤",2=>">",_=>"≥"};
    private static string CNLogRound(double x)=>Math.Round(x,5,MidpointRounding.AwayFromZero).ToString("0.00000",CultureInfo.InvariantCulture);
    private static string CNLogInt(int x)=>x.ToString(CultureInfo.InvariantCulture);
    private static string CNLogPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int b=p["b"],a=p["a"],r=p["r"],s=p["s"],h=p["h"],k=p["k"],c=p["c"],op=p["op"],l=2*a+r+s,d=a*a-r*s;
        string rel=CNLogRelation(op);
        if(f==CNLogIntersection)return $"حل log_{b}(x+{a})=log_{b*b}({l}x+({d})). اكتب الجذرين مفصولين بفاصلة، بعد فحص المجال.";
        if(f==CNLogInterval)return $"حل log_{b}(x+{a}) {rel} log_{b*b}({l}x+({d})). اكتب مجموعة الحل بالفترات، والحدود الكسرية بدقة، واستعمل ∪ عند الحاجة.";
        if(f==CNLogPower)return $"حل ln((x−({h}))^{2*k}) {rel} {c}. اكتب مجموعة الحل بالفترات، مع تقريب الحدود غير الصحيحة إلى خمس منازل، واستبعد نقاط عدم التعريف.";
        return $"حل −{k}ln((x−({h}))^(-1)) {rel} {c}. اكتب مجموعة الحل بالفترات، وقرّب الحد غير الصحيح إلى خمس منازل.";
    }
    private static Item CNLogBuild(string f,Random random)
    {
        int r=random.Next(1,5);
        var p=new Dictionary<string,int>{{"b",random.Next(2,6)},{"a",random.Next(1,5)},{"r",r},{"s",random.Next(r+1,10)},{"h",random.Next(-5,6)},{"k",random.Next(1,4)},{"c",random.Next(1,7)},{"op",random.Next(4)}};
        return new(f,CNLogPrompt(f,p),CNLogSolve(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string CNLogSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!CNLogValid(f,p))throw new InvalidOperationException("Invalid bounded common/natural log parameters");
        int a=p["a"],r=p["r"],s=p["s"],h=p["h"],k=p["k"],c=p["c"],op=p["op"];
        bool closed=(op&1)==1;char lb=closed?'[':'(',rb=closed?']':')';
        if(f==CNLogIntersection)return $"{r},{s}";
        if(f==CNLogInterval)
        {
            string d=LogPropRat(r*s-a*a,2*a+r+s);
            return op<2?$"{lb}{r},{s}{rb}":$"({d},{r}{rb}∪{lb}{s},∞)";
        }
        if(f==CNLogPower)
        {
            double t=Math.Exp(c/(2.0*k));string lo=CNLogRound(h-t),hi=CNLogRound(h+t);
            return op<2?$"{lb}{lo},{h})∪({h},{hi}{rb}":$"(-∞,{lo}{rb}∪{lb}{hi},∞)";
        }
        string edge=CNLogRound(h+Math.Exp(c/(double)k));
        return op<2?$"({h},{edge}{rb}":$"{lb}{edge},∞)";
    }
    private static string CNLogNorm(string raw)=>string.Concat(raw.Trim().Select(ch=>ch switch{
        >= '٠' and <= '٩'=>(char)('0'+ch-'٠'),>= '۰' and <= '۹'=>(char)('0'+ch-'۰'),
        '−' or '–'=>'-','،' or '؛'=>',','٫'=>'.','⁄' or '∕'=>'/',_=>ch})).Replace(" ","").ToLowerInvariant().Replace("+inf","∞").Replace("inf","∞").Replace("+∞","∞").Replace("union","∪");
    private static bool CNLogExact(string raw,int n,int d=1)=>LogPropParse(raw,out long a,out long b)&&a*d==b*n;
    private static bool CNLogRounded(string raw,Func<double,double> residual,Func<double,bool> domain)
    {
        if(!decimal.TryParse(raw,NumberStyles.AllowLeadingSign|NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out decimal v)||Math.Abs(v)>10000||v*100000!=decimal.Truncate(v*100000))return false;
        double x=(double)v,lo=x-.000005,hi=x+.000005;
        if(!domain(lo)||!domain(hi))return false;
        double l=residual(lo),u=residual(hi);
        return (l<=0&&u>=0)||(l>=0&&u<=0);
    }
    private static bool CNLogMatch(string value,char lb,char rb,Func<string,bool> left,Func<string,bool> right)
    {
        if(value.Length<5||value[0]!=lb||value[^1]!=rb)return false;
        var x=value[1..^1].Split(',');return x.Length==2&&left(x[0])&&right(x[1]);
    }
    private static bool CNLogVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!CNLogValid(f,p)||string.IsNullOrWhiteSpace(raw)||raw.Length>256)return false;
        string v=CNLogNorm(raw);int a=p["a"],r=p["r"],s=p["s"],h=p["h"],k=p["k"],c=p["c"],op=p["op"],l=2*a+r+s,d=a*a-r*s;
        bool closed=(op&1)==1;char lb=closed?'[':'(',rb=closed?']':')';
        if(f==CNLogIntersection)
        {
            var z=v.Trim('{','}','(',')').Split(',');
            if(z.Length!=2||!LogPropParse(z[0],out long n1,out long d1)||!LogPropParse(z[1],out long n2,out long d2)||n1%d1!=0||n2%d2!=0)return false;
            long x=n1/d1,y=n2/d2;
            if(x==y||x+a<=0||y+a<=0||l*x+d<=0||l*y+d<=0)return false;
            return (x+a)*(x+a)==l*x+d&&(y+a)*(y+a)==l*y+d;
        }
        var pz=v.Split('∪');
        bool Root(string text,int x)=>CNLogExact(text,x)&&x+a>0&&l*x+d>0&&(x+a)*(x+a)==l*x+d;
        if(f==CNLogInterval)
        {
            // The common domain is lx+d>0; a positive monic quadratic has negative sign between its two distinct roots.
            if(op<2)return pz.Length==1&&CNLogMatch(pz[0],lb,rb,z=>Root(z,r),z=>Root(z,s));
            return pz.Length==2&&CNLogMatch(pz[0],'(',rb,z=>CNLogExact(z,-d,l),z=>Root(z,r))&&CNLogMatch(pz[1],lb,')',z=>Root(z,s),z=>z=="∞");
        }
        bool Center(string z)=>CNLogExact(z,h);
        if(f==CNLogPower)
        {
            bool Left(string z)=>CNLogRounded(z,x=>2*k*Math.Log(Math.Abs(x-h))-c,x=>x<h);
            bool Right(string z)=>CNLogRounded(z,x=>2*k*Math.Log(Math.Abs(x-h))-c,x=>x>h);
            // x=h is excluded independently of the strictness of the outer inequality.
            if(pz.Length!=2)return false;
            if(op<2)return CNLogMatch(pz[0],lb,')',Left,Center)&&CNLogMatch(pz[1],'(',rb,Center,Right);
            return CNLogMatch(pz[0],'(',rb,z=>z=="-∞",Left)&&CNLogMatch(pz[1],lb,')',Right,z=>z=="∞");
        }
        bool Edge(string z)=>CNLogRounded(z,x=>k*Math.Log(x-h)-c,x=>x>h);
        return pz.Length==1&&(op<2?CNLogMatch(pz[0],'(',rb,Center,Edge):CNLogMatch(pz[0],lb,')',Edge,z=>z=="∞"));
    }
}
