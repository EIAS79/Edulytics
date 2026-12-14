using System.Globalization;
using System.Numerics;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

// Lesson-scoped extension of the shared exact practice engine. Stage D pending.
internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string ExpPrefix="uae.g11.unified.u07.l01.";
    private const string ExpProfile=ExpPrefix+"transformed_profile",ExpCash=ExpPrefix+"periodic_cashflow",ExpValue=ExpPrefix+"exponential_value";
    private static bool ExpSupports(string? f)=>f is ExpProfile or ExpCash or ExpValue;
    private static bool ExpValid(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!ExpSupports(f)||p.Count!=9||!new[]{"b","a","h","k","c","principal","rate","n","t"}.All(p.ContainsKey))return false;
        int c=p["c"];
        return (p["b"]==0||p["b"] is >=2 and <=5) && p["a"] is >=-5 and <=5 && p["a"]!=0 &&
            p["h"] is >=-2 and <=2 && p["k"] is >=-5 and <=5 &&
            (f==ExpProfile?c is >=-3 and <=3 && c!=0:f==ExpCash?c is >=0 and <=2:c is >=0 and <=8) &&
            p["principal"] is >=100 and <=20000 && p["principal"]%100==0 &&
            p["rate"] is >=0 and <=800 && (f!=ExpValue||c!=5||p["rate"]>0) &&
            p["n"] is 1 or 2 or 4 or 12 or 13 or 24 or 365 && p["t"] is >=1 and <=30 &&
            (f!=ExpCash||p["n"]<=24);
    }
    private static double ExpRate(IReadOnlyDictionary<string,int> p)=>p["rate"]/10000.0;
    private static double ExpBase(IReadOnlyDictionary<string,int> p)=>p["b"]==0?Math.E:p["b"];
    private static string ExpNumber(double x,int d)=>Math.Round(x,d,MidpointRounding.AwayFromZero).ToString("F"+d,CultureInfo.InvariantCulture);
    private static string ExpMoney(BigInteger n,BigInteger d)
    {
        if(d<=0||n<0)throw new InvalidOperationException("Invalid positive financial result");
        BigInteger cents=(2*n*100+d)/(2*d);
        return ((decimal)cents/100m).ToString("0.00",CultureInfo.InvariantCulture);
    }
    private static bool ExpMoneyValid(decimal x,BigInteger n,BigInteger d)
    {
        if(x<0||x*100m!=decimal.Truncate(x*100m)||d<=0)return false;
        BigInteger c=(BigInteger)(x*100m);
        return (2*c-1)*d<=200*n&&200*n<(2*c+1)*d;
    }
    private static (BigInteger N,BigInteger D)[] ExpExactFinancial(string f,IReadOnlyDictionary<string,int> p)
    {
        int P=p["principal"],n=p["n"],t=p["t"],m=n*t,c=p["c"],R=p["rate"];
        BigInteger D=10000*n,F=D+R;
        if(f==ExpCash&&R==0)
            return c switch {0=>[((BigInteger)P*m,BigInteger.One)],1=>[(P,m),(P,1)],_=>[(P-(P/30)*t,1)]};
        BigInteger q=BigInteger.Pow(F,m),d=BigInteger.Pow(D,m);
        if(f==ExpCash)
        {
            if(c==0)return [(P*(q-d)*D,d*R)];
            if(c==1){BigInteger num=P*R*q,den=D*(q-d);return [(num,den),(num*m,den)];}
            BigInteger f1=BigInteger.Pow(F,n),d1=BigInteger.Pow(D,n);
            BigInteger withdrawal=P/30;
            return [(P*q*(f1-d1)-withdrawal*(q-d)*d1,d*(f1-d1))];
        }
        return c switch {0=>[(P*q,d)],3=>[(P*d,q)],4=>[(P*BigInteger.Pow(D-R,m),d)],_=>throw new InvalidOperationException()};
    }
    private static double[] ExpFitData(IReadOnlyDictionary<string,int> p)
    {
        double P=p["principal"];return [P,2*P+3*Math.Abs(p["a"]),4*P+7*p["h"],8*P+11*p["k"],16*P+13*p["b"]];
    }
    private static (double A,double B,double Future) ExpFit(IReadOnlyDictionary<string,int> p)
    {
        double[] y=ExpFitData(p);double mean=y.Select(v=>Math.Log(v)).Average();
        double b=y.Select((v,i)=>(i-2)*Math.Log(v)).Sum()/10;
        double a=Math.Exp(mean-2*b);return (a,Math.Exp(b),Math.Exp(mean+3*b));
    }
    private static string ExpPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int b=p["b"],a=p["a"],h=p["h"],k=p["k"],c=p["c"],P=p["principal"],n=p["n"],t=p["t"];
        string r=(p["rate"]/100m).ToString(CultureInfo.InvariantCulture),baseText=b==0?"e":b.ToString(CultureInfo.InvariantCulture);
        return f switch
        {
            ExpProfile=>$"للدالة f(x)={a}·{baseText}^({c}(x−({h})))+({k}) اكتب بالترتيب: قيمة التقارب الأفقي، اتجاه المدى (1 أعلى، −1 أسفل)، الرتابة (1 تزايد، −1 تناقص)، وجود مقطع أفقي (1 نعم،0 لا)، قيمة f(h)، وقيمة f(0) لأربعة أجزاء عشرية، وقيمة x عند المقطع الأفقي لأربعة أجزاء عشرية (0 إن لم يوجد)، واتجاه الاقتراب من التقارب (1 عند +∞، −1 عند −∞). افصل القيم بفواصل.",
            ExpCash when c==0=>$"تودع {P} درهمًا في نهاية كل فترة، {n} مرة سنويًا مدة {t} سنوات بمعدل سنوي {r}%. احسب القيمة المستقبلية لأقرب فلس.",
            ExpCash when c==1=>$"قرض {P} درهمًا بمعدل سنوي {r}% و{n} دفعات في السنة مدة {t} سنوات. احسب قيمة كل دفعة والإجمالي لأقرب فلس دون تقريب وسيط، وافصل بفاصلة.",
            ExpCash=>$"رصيد {P} درهم بمعدل سنوي {r}% يضاف {n} مرة سنويًا. تسحب {P/30} درهمًا في نهاية كل سنة بعد إضافة الربح. احسب الرصيد بعد {t} سنوات لأقرب فلس.",
            ExpValue when c==0=>$"استثمار {P} درهم بمعدل {r}% سنويًا مضاف {n} مرة في السنة لمدة {t} سنوات. احسب الرصيد لأقرب فلس.",
            ExpValue when c==1=>$"استثمار {P} درهم بمعدل مستمر {r}% لمدة {t} سنوات. احسب الرصيد لأقرب فلس.",
            ExpValue when c==2=>$"كمية تبدأ من {P} وتتناقص بمعدل مستمر {r}% لكل سنة لمدة {t} سنوات. احسب المتبقي لأقرب جزء من مائة.",
            ExpValue when c==3=>$"يلزم رصيد {P} درهم بعد {t} سنوات بمعدل سنوي {r}% يضاف {n} مرة سنويًا. احسب الإيداع الابتدائي لأقرب فلس.",
            ExpValue when c==4=>$"كمية تبدأ من {P} وتتناقص بنسبة سنوية اسمية {r}% موزعة بالتساوي على {n} فترات سنويًا. احسب المتبقي بعد {t} سنوات لأقرب جزء من مائة.",
            ExpValue when c==5=>$"استثمار بمعدل {r}% سنويًا يضاف {n} مرة في السنة. كم سنة حتى يتضاعف وفق النموذج الأسي (الزمن الحقيقي)؟ قرّب لأربعة أجزاء عشرية.",
            ExpValue when c==6=>$"حل e^({Math.Abs(a)}x)={b+6} بيانيا أو عدديا. قرّب x لأربعة أجزاء عشرية.",
            ExpValue when c==7=>$"حل −e^({a}x)>−{b+6}. اكتب الحد العددي لأربعة أجزاء عشرية ثم 1 إذا كان الحل x أكبر من الحد أو −1 إذا كان أصغر منه.",
            _=>$"للقيم الموجبة y عند x=0،1،2،3،4: {string.Join("، ",ExpFitData(p).Select(v=>v.ToString(CultureInfo.InvariantCulture)))}. استعمل انحدار ln(y) مقابل x، واكتب A وB في النموذج y=A·B^x لأربعة أجزاء عشرية ثم y(5) لأقرب جزء من مائة."
        };
    }
    private static Item ExpBuild(string f,Random random)
    {
        int c=f==ExpProfile?new[]{-3,-2,-1,1,2,3}[random.Next(6)]:f==ExpCash?random.Next(3):random.Next(9);
        int[] freq=f==ExpCash?[1,2,4,12,13,24]:[1,2,4,12,24,365];
        int rate=random.Next(c==5&&f==ExpValue?1:0,801);
        var p=new Dictionary<string,int>{{"b",new[]{0,2,3,4,5}[random.Next(5)]},{"a",random.Next(1,6)*(random.Next(2)==0?-1:1)},{"h",random.Next(-2,3)},{"k",random.Next(-5,6)},{"c",c},{"principal",100*random.Next(1,201)},{"rate",rate},{"n",freq[random.Next(freq.Length)]},{"t",random.Next(1,31)}};
        return new(f,ExpPrompt(f,p),ExpSolve(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string ExpSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!ExpValid(f,p))throw new InvalidOperationException("Invalid bounded exponential parameters");
        int a=p["a"],h=p["h"],k=p["k"],c=p["c"],P=p["principal"],n=p["n"],t=p["t"];
        double b=ExpBase(p),r=ExpRate(p);
        if(f==ExpProfile)
        {
            bool root=a*k<0;
            return string.Join(",",k,Math.Sign(a),Math.Sign(a*c),root?1:0,a+k,ExpNumber(a*Math.Pow(b,-c*h)+k,4),ExpNumber(root?h+Math.Log(-(double)k/a)/(c*Math.Log(b)):0,4),-Math.Sign(c));
        }
        if(f==ExpCash||c is 0 or 3 or 4)return string.Join(",",ExpExactFinancial(f,p).Select(z=>ExpMoney(z.N,z.D)));
        if(c==1||c==2)return ExpNumber(P*Math.Exp((c==1?1:-1)*r*t),2);
        if(c==5)return ExpNumber(Math.Log(2)/(n*Math.Log(1+r/n)),4);
        if(c==6)return ExpNumber(Math.Log(p["b"]+6)/Math.Abs(a),4);
        if(c==7)return ExpNumber(Math.Log(p["b"]+6)/a,4)+","+(-Math.Sign(a));
        var fit=ExpFit(p);return ExpNumber(fit.A,4)+","+ExpNumber(fit.B,4)+","+ExpNumber(fit.Future,2);
    }
    private static string ExpNormalize(string raw)=>string.Concat(raw.Trim().Select(ch=>ch switch{>= '٠' and <= '٩'=>(char)('0'+ch-'٠'),>= '۰' and <= '۹'=>(char)('0'+ch-'۰'),'−' or '–'=>'-','٫'=>'.','،'=>',',_=>ch})).Replace(" ","");
    private static bool ExpParse(string? raw,int count,out decimal[] v)
    {
        v=[];if(string.IsNullOrWhiteSpace(raw)||raw.Length>256)return false;
        string[] fields=ExpNormalize(raw).Split(',');if(fields.Length!=count)return false;
        v=new decimal[count];
        for(int j=0;j<count;j++)if(!decimal.TryParse(fields[j],NumberStyles.AllowLeadingSign|NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out v[j])||Math.Abs(v[j])>1000000000m)return false;
        return true;
    }
    private static bool ExpRounded(decimal input,double expected,int digits)
    {
        decimal scale=digits==4?10000m:100m;
        if(input*scale!=decimal.Truncate(input*scale)||!double.IsFinite(expected))return false;
        return input==(decimal)Math.Round(expected,digits,MidpointRounding.AwayFromZero);
    }
    private static double ExpTaylor(double z)
    {
        double sum=1,term=1;for(int j=1;j<=48;j++){term*=z/j;sum+=term;}return sum;
    }
    private static bool ExpVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!ExpValid(f,p))return false;
        int a=p["a"],h=p["h"],k=p["k"],c=p["c"],P=p["principal"],n=p["n"],t=p["t"];
        double b=ExpBase(p),r=ExpRate(p);
        if(f==ExpProfile)
        {
            if(!ExpParse(raw,8,out var q))return false;
            double v=1;int e=-c*h;for(int j=0;j<Math.Abs(e);j++)v=e<0?v/b:v*b;
            bool root=k!=0&&Math.Sign(k)!=Math.Sign(a);
            double rootX=root?(Math.Log(Math.Abs((double)k/a))/Math.Log(b))/c+h:0;
            return q[0]==k&&q[1]==(a>0?1:-1)&&q[2]==((a>0)==(c>0)?1:-1)&&q[3]==(root?1:0)&&q[4]==a+k&&ExpRounded(q[5],a*v+k,4)&&ExpRounded(q[6],rootX,4)&&q[7]==(c>0?-1:1);
        }
        int count=f==ExpCash&&c==1?2:f==ExpValue&&c==7?2:f==ExpValue&&c==8?3:1;
        if(!ExpParse(raw,count,out var z))return false;
        if(f==ExpCash||c is 0 or 3 or 4)
        {
            var values=ExpExactFinancial(f,p);
            return values.Length==z.Length&&values.Select((v,j)=>ExpMoneyValid(z[j],v.N,v.D)).All(x=>x);
        }
        if(c==1||c==2)return ExpRounded(z[0],P*ExpTaylor((c==1?1:-1)*r*t),2);
        if(c==5)return ExpRounded(z[0],Math.Log(2)/Math.Log(Math.Pow(1+r/n,n)),4);
        if(c==6)return ExpRounded(z[0],Math.Log(p["b"]+6)/Math.Abs(a),4);
        if(c==7)return ExpRounded(z[0],Math.Log(p["b"]+6)/a,4)&&z[1]==(a>0?-1:1);
        // Independently obtain the regression coefficients from the uncentered normal equations.
        var data=ExpFitData(p);double sy=data.Select(v=>Math.Log(v)).Sum(),sxy=data.Select((v,j)=>j*Math.Log(v)).Sum();
        double beta=(5*sxy-10*sy)/50,alpha=(sy-10*beta)/5;
        return ExpRounded(z[0],Math.Exp(alpha),4)&&ExpRounded(z[1],Math.Exp(beta),4)&&ExpRounded(z[2],Math.Exp(alpha+5*beta),2);
    }
}
