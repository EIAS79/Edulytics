using System.Globalization;
using System.Numerics;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

// Additional bounded families in the existing shared exact-contract engine, not a separate engine.
internal static partial class UaeG11Unit3SystemsQuestions
{
    private static bool ELRSupports(string? f) => f is not null && f.StartsWith(ELXPrefix,StringComparison.Ordinal) &&
        f[ELXPrefix.Length..] is "log_sign_and_base" or "conditional_after_removal" or "proportional_cylinder_height"
        or "continuous_decay_infer" or "mixed_exponential_crossing" or "log_scale_model" or "ph_ratio_amount"
        or "half_life_delay_fraction" or "cooling_ambient" or "signed_logistic_inversion" or "factored_polynomial_value"
        or "rational_absolute_end" or "adjacency_probability" or "quadratic_log_interval";
    private static bool ELRValid(string f,IReadOnlyDictionary<string,int> p) =>
        ELRSupports(f) && p.Count==8 && new[]{"b","n","a","h","m","k","r","s"}.All(p.ContainsKey)
        && p["b"] is >=2 and <=5 && p["n"] is >=1 and <=3 && p["a"] is >=1 and <=5
        && p["h"] is >=1 and <=6 && p["m"] is >=2 and <=4 && p["k"] is >=2 and <=7
        && p["r"] is >=2 and <=8 && p["s"] is 0 or 1;
    private static Item ELRBuild(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"b",random.Next(2,6)},{"n",random.Next(1,4)},{"a",random.Next(1,6)},
            {"h",random.Next(1,7)},{"m",random.Next(2,5)},{"k",random.Next(2,8)},{"r",random.Next(2,9)},{"s",random.Next(2)}};
        int b=p["b"],n=p["n"],a=p["a"],h=p["h"],m=p["m"],k=p["k"],r=p["r"],s=p["s"];
        int ten=ELXPow(10,n),initial=100*k,x=r-4;string round=" قرّب إلى خمس منازل عشرية.";
        string prompt=ELXKey(f) switch
        {
            "log_sign_and_base"=>$"حدد إشارة log_({(s==0?$"{b}":$"1/{b}")})({(h%2==0?$"{k}":$"1/{k}")}). اكتب 1 للموجبة أو −1 للسالبة.",
            "conditional_after_removal"=>$"في صندوق {a} كرة زرقاء و{b} كرة حمراء. أزيلت كرة زرقاء. ما احتمال سحب زرقاء الآن؟ اكتب كسرًا مختزلًا.",
            "proportional_cylinder_height"=>$"ارتفاع أسطوانة يساوي {m} أمثال نصف قطرها، وحجمها {m*k*k*k}π وحدة مكعبة. أوجد ارتفاعها.",
            "continuous_decay_infer"=>m switch {2=>$"كمية بدأت بـ{initial} وأصبحت {initial}/{b} بعد {h} وحدات زمن. أوجد k في N(t)=N(0)e^(kt)."+round,
                3=>$"كمية بدأت بـ{initial} وأصبحت {initial}/{b} بعد {h} وحدات زمن في نموذج اضمحلال مستمر. احسب الكمية بعد {2*h}."+round,
                _=>$"A(t)={initial*b}·((1/{b}))^(2t/{h}) وB(t)={initial}·((1/{b}))^(t/{h}). متى يتساويان؟"+round},
            "mixed_exponential_crossing"=>$"A(t)={100*a}e^(({r+1}/100)t)، B(t)={100*a+10*b}(1+{r}/100)^t. أوجد زمن التساوي." +round,
            "log_scale_model"=>m switch {
                2=>s==0?$"في النموذج R={a}log₁₀(D/{k})+{h}، أوجد D إذا R={a*n+h}.":$"في النموذج R={a}log₁₀(D/{k})+{h}، أوجد R إذا D={k*ten}.",
                3=>s==0?$"إذا كانت نسبة سطوع نموذجين B₁/B₂=10^((m₂−m₁)/2.5)، وكان فرق المقدارين {5*n}/2، فأوجد النسبة.":$"في النموذج B₁/B₂=10^((m₂−m₁)/2.5)، إذا كانت النسبة {ten}، فأوجد فرق المقدارين كعدد صحيح أو كسر.",
                _=>s==0?$"في النموذج L=10log₁₀(R)، R={ten}. هل L≥{10*h}؟ اكتب 1 لنعم أو 0 للا.":$"في p={h}+log₁₀({ten})، اختر القيمة الأقرب: (1) {h+n-2}، (2) ({5*(h+n)+1}/5)، (3) {h+n+3}. أدخل رقم الخيار."},
            "ph_ratio_amount"=>s==0?$"في النموذج pH=−log₁₀(C)، لعينتين قيمتا pH هما {h} و{k}. احسب نسبة تركيز الأولى إلى الثانية ككسر أو عدد صحيح.":$"في نموذج حسابي pH=−log₁₀(C)، حجم العينة {100*a} لتر وpH={h}. أوجد كمية المادة بالمول ككسر أو عدد صحيح.",
            "half_life_delay_fraction"=>$"نصفا عمر كميتين هما {h} و{h+k}. عند أي نسبة متبقية مشتركة R يستغرق النموذج الثاني {k*n} وحدات زمن إضافية؟ اكتب كسرًا.",
            "cooling_ambient"=>$"T(t)=R+(80−R)e^(−{r}t/10). إذا T({h})=50، أوجد حرارة المحيط R."+round,
            "signed_logistic_inversion"=>$"حل {100*a*k}={100*a}/(1−e^(−x)/{b}) في الأعداد الحقيقية، مع المقام الموجب."+round,
            "factored_polynomial_value"=>$"لدالة f(x)=(x+{h})(x−{k})^{m}، احسب f({x}).",
            "rational_absolute_end"=>s==0?$"أوجد نهاية ({a}x²+{h})/({k}−{b}x²) عند x→∞ ككسر.":$"للدالة |(x+{h})²−{k}| اكتب إشارتَي النهايتين يسارًا ويمينًا: 1 لـ+∞ و−1 لـ−∞، مفصولتين بفاصلة.",
            "adjacency_probability"=>$"رتب {r+2} أشخاص مختلفين عشوائيًا. ما احتمال تجاور شخصين محددين؟ اكتب كسرًا مختزلًا.",
            "quadratic_log_interval"=>$"حل log₂(x²−{h})≥log₂(x). أدخل ثلاث خانات: الحد إلى خمس منازل عشرية، اتجاه الشعاع (1 يمين، −1 يسار)، شمول الحد (1 نعم، 0 لا).",
            _=>throw new InvalidOperationException()
        };
        return new(f,prompt,ELRSolve(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string ELRSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!ELRValid(f,p))throw new InvalidOperationException();
        int b=p["b"],n=p["n"],a=p["a"],h=p["h"],m=p["m"],k=p["k"],r=p["r"],s=p["s"],ten=ELXPow(10,n),x=r-4;
        int diff=k-h;double decay=Math.Exp(-r*h/10.0);
        return ELXKey(f) switch
        {
            "log_sign_and_base"=>((s==0)==(h%2==0)?"1":"-1"),
            "conditional_after_removal"=>LogPropRat(a-1,a+b-1),
            "proportional_cylinder_height"=>(m*k).ToString(CultureInfo.InvariantCulture),
            "continuous_decay_infer"=>ELXRound(m==2?-Math.Log(b)/h:m==3?100.0*k/(b*b):h),
            "mixed_exponential_crossing"=>ELXRound(Math.Log((100.0*a+10*b)/(100.0*a))/((r+1)/100.0-Math.Log(1+r/100.0))),
            "log_scale_model"=>m==2?(s==0?(k*ten).ToString(CultureInfo.InvariantCulture):(a*n+h).ToString(CultureInfo.InvariantCulture)):
                m==3?(s==0?ten.ToString(CultureInfo.InvariantCulture):LogPropRat(5*n,2)):s==0?(n>=h?"1":"0"):"2",
            "ph_ratio_amount"=>s==0?LogPropRat(ELXPow(10,Math.Max(0,diff)),ELXPow(10,Math.Max(0,-diff))):LogPropRat(100*a,ELXPow(10,h)),
            "half_life_delay_fraction"=>LogPropRat(1,ELXPow(2,n)),
            "cooling_ambient"=>ELXRound((50-80*decay)/(1-decay)),
            "signed_logistic_inversion"=>ELXRound(-Math.Log(b*(1-1.0/k))),
            "factored_polynomial_value"=>((x+h)*(int)BigInteger.Pow(x-k,m)).ToString(CultureInfo.InvariantCulture),
            "rational_absolute_end"=>s==0?LogPropRat(-a,b):"1,1",
            "adjacency_probability"=>LogPropRat(2,r+2),
            "quadratic_log_interval"=>ELXRound((1+Math.Sqrt(1+4*h))/2)+",1,1",
            _=>throw new InvalidOperationException()
        };
    }
    private static bool ELRVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!ELRValid(f,p)||string.IsNullOrWhiteSpace(raw)||raw.Length>256)return false;
        int b=p["b"],n=p["n"],a=p["a"],h=p["h"],m=p["m"],k=p["k"],r=p["r"],s=p["s"],x=r-4;
        string z=CNLogNorm(raw),key=ELXKey(f);var fields=z.Split(',');
        if(key=="quadratic_log_interval")
            return fields.Length==3&&fields[1]=="1"&&fields[2]=="1"&&CNLogRounded(fields[0],t=>t*t-h-t,t=>t>0&&t*t>h);
        if(key=="rational_absolute_end"&&s==1)return fields.Length==2&&fields[0]=="1"&&fields[1]=="1";
        if(fields.Length!=1)return false;
        if(key=="continuous_decay_infer")
            return m switch {2=>CNLogRounded(z,t=>b*Math.Exp(t*h)-1,t=>t<0),
                3=>CNLogRounded(z,t=>b*b*t-100*k,t=>t>0),
                _=>CNLogRounded(z,t=>Math.Log(b)-t*Math.Log(b)/h,t=>t>=0)};
        if(key=="mixed_exponential_crossing")
            return CNLogRounded(z,t=>Math.Log(100.0*a/(100*a+10*b))+((r+1)/100.0-Math.Log(1+r/100.0))*t,t=>t>=0);
        if(key=="cooling_ambient")
            return CNLogRounded(z,t=>t+(80-t)*Math.Exp(-r*h/10.0)-50,t=>t<50);
        if(key=="signed_logistic_inversion")
            return CNLogRounded(z,t=>k*(1-Math.Exp(-t)/b)-1,t=>1-Math.Exp(-t)/b>0);
        if(!LogPropParse(z,out long num,out long den))return false;
        switch(key)
        {
            case "log_sign_and_base":
                return Math.Abs(num)==den&&num*(s==0?1:-1)*(h%2==0?1:-1)>0;
            case "conditional_after_removal":return num>=0&&num*(a+b-1)==den*(a-1);
            case "proportional_cylinder_height":
                return num>0&&BigInteger.Pow(num,3)==(BigInteger)m*m*m*k*k*k*BigInteger.Pow(den,3);
            case "log_scale_model":
                int ten=ELXPow(10,n);
                if(m==2)return s==0?num==den*k*ten:(num-h*den)==a*n*den;
                if(m==3)return s==0?num==ten*den:2*num==5*n*den;
                if(s==0)return num==(n>=h?den:0);
                return num==2*den;
            case "ph_ratio_amount":
                return s==0?(BigInteger)num*ELXPow(10,h)==(BigInteger)den*ELXPow(10,k):num*ELXPow(10,h)==100L*a*den;
            case "half_life_delay_fraction":return num>0&&num*ELXPow(2,n)==den;
            case "factored_polynomial_value":
                BigInteger prod=x+h;for(int i=0;i<m;i++)prod*=x-k;return num==prod*den;
            case "rational_absolute_end":return num*b==-a*den;
            case "adjacency_probability":
                BigInteger total=1,blocks=1;for(int j=2;j<=r+2;j++)total*=j;for(int j=2;j<=r+1;j++)blocks*=j;
                return num>=0&&(BigInteger)num*total==2*blocks*den;
            default:return false;
        }
    }
}
