using System.Globalization;
using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// Source-scoped extension of the existing exact practice engine.
// Every numerical response is verified against the original relation.
internal static partial class UaeG11U01L03EquationQuestions
{
    internal const string Prefix="uae.g11.unified.u01.l03.";
    internal const string Equation=Prefix+"solve_exact_equation";
    internal const string Property=Prefix+"equality_property";
    internal const string Context=Prefix+"equation_context_value";
    internal const string Pair=Prefix+"equation_context_pair";
    internal const string Related=Prefix+"related_expression_value";
    internal const string Count=Prefix+"equation_solution_kind";
    internal const string AbsoluteTable=Prefix+"absolute_distance_table";
    internal sealed record Item(string Family,string Prompt,string Solution,AssessmentItemType ItemType,IReadOnlyDictionary<string,int> Parameters);
    private readonly record struct P(int M,int A,int B,int C,int D,int E,int G);
    internal static bool Supports(string? f)=>f is Equation or Property or Context or Pair or Related or Count or AbsoluteTable || IsSymbolic(f);
    private static bool Read(string f,IReadOnlyDictionary<string,int>? p,out P v)
    {
        v=default;
        if(!Supports(f)||p is null||p.Count!=7||!p.TryGetValue("mode",out int m)
            ||!p.TryGetValue("a",out int a)||!p.TryGetValue("b",out int b)||!p.TryGetValue("c",out int c)
            ||!p.TryGetValue("d",out int d)||!p.TryGetValue("e",out int e)||!p.TryGetValue("g",out int g))return false;
        if(new[]{a,b,c,d,e,g}.Any(n=>n<2||n>9))return false;
        v=new(m,a,b,c,d,e,g);
        return f switch {
            Equation=>m is >=0 and <=28 && (m!=6||a*b!=d*e) && (m!=11||a!=d)
                &&(m!=13||b*d!=e*a)&&(m!=18||a*e!=c*b)&&(m!=19||b*c!=d)
                &&(m!=23||a*c*g!=e*d*b)&&(m!=24||a!=c)&&(m!=27||a*b!=d*e),
            Property=>m is >=0 and <=8,
            Context=>m is >=0 and <=6,
            Pair=>m is 0 or 1,
            Related=>m is >=0 and <=2,
            Count=>m is 0 or 1,
            AbsoluteTable=>m==0,
            _=>SymbolicMode(f,m)
        };
    }
    private static string DecimalTenths(int n)=>((decimal)n/10m).ToString("0.0",CultureInfo.InvariantCulture);
    private static string DecimalHundredths(int n)=>((decimal)n/100m).ToString("0.00",CultureInfo.InvariantCulture);
    private static string EquationPrompt(P v)
    {
        var (m,a,b,c,d,e,g)=v;
        return m switch {
            0=>$"x−{a}={b}",1=>$"x+{a}=−{b}",2=>$"−x={a}",3=>$"−{a}x={b}",
            4=>$"{a}x−{b}=−{c}",5=>$"−{a}x−{b}={c}",
            6=>$"{a}({b}x+{c})−{d}({e}x−{g})={b+c}",
            7=>$"{a}(x−{b})−{a+1}({c}x+{d})=−{g}",
            8=>$"−{a}(−{b}x+{c})+{d}(x+{g})={e}",
            9=>$"−{a}({b}x−{c})−{d}(−{a*b+1}x−{g})={e}",
            10=>$"{a+b}x−{b}x+{c}+{d}x=−{e}",
            11=>$"{a+b}x+{c}−{b}x−{d}x={e}",
            12=>$"(1/{a})({b}x−{c})+(1/{d})({e}x+{g})={e}",
            13=>$"(1/{a})({b}x+{c})−(1/{d})({e}x−{g})={e}",
            14=>$"{a}x−{b}={a+c}x+{d}",
            15=>$"{DecimalTenths(a)}({b}x−{c})+{DecimalTenths(d)}({e}x+{g})={DecimalTenths(e)}",
            16=>$"{DecimalTenths(a)}x−{DecimalTenths(b)}={DecimalTenths(c)}−{DecimalTenths(d)}x",
            17=>$"({a}/{b})x+{c}=−({d}/{e})x−{g}",
            18=>$"({a}/{b})x−1/{d}=({c}/{e})x+1/{g}",
            19=>$"1/x+1/{b}={c}/{d}، حيث x≠0",
            20=>$"x−{DecimalHundredths(a)}={DecimalTenths(b)}",
            21=>$"−({a}/{b})x={c}",
            22=>$"({a}/{b})({c}x−{d})+({e}/{g})({d}x+{c})={b}",
            23=>$"({a}/{b})({c}x+{d})−({e}/{g})({d}x−{c})={b}",
            24=>$"−{a}(x−{b})+{c}x={d}",
            25=>$"x/{a}+{b}={c}",
            26=>$"{a}(−{b}x−{c})−{d}({e}x+{g})={e}",
            27=>$"−{a}({b}x−{c})+{d}({e}x−{g})={e}",
            _=>$"{a}x+{b}={c}"
        };
    }
    private static string PropertyPrompt(P v)
    {
        var (m,a,b,c,d,e,g)=v;
        return m switch {
            0=>$"{a}(x+{b})={a}(x+{b})",
            1=>$"إذا كان u={a} وv={a}، فإن u=v",
            2=>$"إذا كان y=−{b}، فإن {a}y={a}(−{b})",
            3=>$"إذا كان x+{a}={b+c}، فإن x+{a}−{a}={b+c}−{a}",
            4=>$"إذا كان −y={a}، فإن −(−y)=−{a}",
            5=>$"إذا كان {a}x+{b}={c}، فإن {c}={a}x+{b}",
            6=>$"إذا كان x−{a}={b}، فإن x−{a}+{a}={b}+{a}",
            7=>$"إذا كان {a}x={b}، فإن ({a}x)/{a}={b}/{a}",
            _=>$"إذا كان u={a}v و{a}v={c}، فإن u={c}"
        };
    }
    private static string ContextPrompt(P v)
    {
        var (m,a,b,c,d,e,g)=v;
        return m switch {
            0=>$"دفع شخصان {2*a+b*(c+d)} درهمًا. دخول كل واحد {a} دراهم، وكل جولة {b} دراهم. كم جولة بالمجموع؟",
            1=>$"مضلع منتظم له {a+3} أضلاع ومحيطه {(a+3)*(b+c)} cm. أوجد طول الضلع بالسنتيمتر.",
            2=>$"تحتاج ورشة إلى {a+b*(c+d)} قطعة. ركّبت {a} في اليوم الأول، و{b} كل يوم بعده. كم يومًا تعمل بالمعدل الثابت؟",
            3=>$"قاعة تتسع لـ{a+b*(c+1)+d} شخصًا. يوجد {a} مشرفين و{b} طلاب. ما أكبر عدد ضيوف لكل طالب إذا تساوت الحصص؟",
            4=>$"المصروف السنوي {12*100*(a+b)+100*c+10*d+10*e+10*g} درهمًا. الكهرباء {100*c}، الماء {10*d}، الغاز {10*e}، التأمين {10*g}. الباقي إيجار على 12 شهرًا. كم الإيجار الشهري؟",
            5=>$"بنى فريقان جسرًا من طرفيه والتقيا بعد {a} أشهر. طول الجسر {a*10*(b+c+d)} m، ومتوسط الأول {10*b} m شهريًا. أوجد متوسط الثاني بالمتر في الشهر.",
            _=>$"إذا كان (x/{a})+{b}={c}، أوجد قيمة x/{a}−{d} دون الحاجة إلى إيجاد x."
        };
    }
    internal static Item Build(string f,Random r)
    {
        if(IsSymbolic(f))return BuildSymbolic(f,r);
        if(!Supports(f))throw new InvalidOperationException("Unknown source equation family");
        int modes=f switch {Equation=>29,Property=>9,Context=>7,Related=>3,AbsoluteTable=>1,_=>2};
        Dictionary<string,int> p;P v;
        do {p=new(){{"mode",r.Next(modes)},{"a",r.Next(2,10)},{"b",r.Next(2,10)},{"c",r.Next(2,10)},{"d",r.Next(2,10)},{"e",r.Next(2,10)},{"g",r.Next(2,10)}};}while(!Read(f,p,out v));
        var (m,a,b,c,d,e,g)=v;
        string prompt=f switch {
            Equation=>"حل المعادلة "+EquationPrompt(v)+". اكتب قيمة x فقط، ككسر دقيق أو عدد عشري منته.",
            Property=>"سم خاصية المساواة في العلاقة: "+PropertyPrompt(v)+". اكتب الانعكاس، التماثل، التعدي، التعويض، الجمع، الطرح، الضرب أو القسمة.",
            Context=>ContextPrompt(v)+" اكتب الناتج العددي فقط.",
            Pair=>m==0?$"سدد لاعبان {2*(a+b)+c} تسديدة؛ سدد الثاني أكثر من الأول بمقدار {c}. أوجد عدد تسديدات الأول ثم الثاني، وافصل بفاصلة منقوطة.":$"التقى فريقا بناء جسر بعد {a} أشهر، طول الجسر {a*100*(b+c+d)} m، ومعدل الأول {100*b} m شهريًا. أوجد المسافتين بالكيلومترات بالترتيب، وافصل بفاصلة منقوطة.",
            Related=>m switch {0=>$"إذا كان x/{a}+{b}={c}، أوجد x/{a}−{d}.",1=>$"إذا كان {a}x−{b}={c}، أوجد {a}x+{d} دون إيجاد x.",_=>$"إذا كان {a}x+{b}={c}/{d}، أوجد {a}x−{e} دون إيجاد x."},
            AbsoluteTable=>$"أكمل صف المسافات عن الصفر للأعداد الصحيحة مرتبة من −{a%4+2} إلى {a%4+2}. اكتب المسافات بالترتيب مفصولة بفواصل.",
            _=>$"حدد مجموعة حلول {a}(x+{b})={a}x+{a*b+m}. اكتب لا حل أو جميع الأعداد الحقيقية."
        };
        return new(f,prompt,"أجرِ عمليات متكافئة على الطرفين، وراعِ القيود، ثم تحقق من العلاقة الأصلية أو معطيات المسألة.",AssessmentItemType.ShortAnswer,p);
    }

    // Integer coefficients after clearing only the nonzero numeric denominators.
    private static (long A,long B) Coeff(P v)
    {
        var (m,a,b,c,d,e,g)=v;
        return m switch {
            0=>(1,-a-b),1=>(1,a+b),2=>(-1,-a),3=>(-a,-b),4=>(a,c-b),5=>(-a,-b-c),
            6=>(a*b-d*e,a*c+d*g-b-c),7=>(a-(a+1)*c,-a*b-(a+1)*d+g),
            8=>(a*b+d,-a*c+d*g-e),9=>(-a*b+d*(a*b+1),a*c+d*g-e),
            10=>(a+d,c+e),11=>(a-d,c-e),
            12=>(b*d+e*a,-c*d+g*a-e*a*d),
            13=>(b*d-e*a,c*d+g*a-e*a*d),
            14=>(-c,-b-d),15=>(a*b+d*e,-a*c+d*g-e),
            16=>(a+d,-b-c),17=>(a*e+d*b,(c+g)*b*e),
            18=>((a*e-c*b)*d*g,-b*e*(g+d)),
            20=>(100,-a-10*b),21=>(-a,-b*c),
            22=>(a*c*g+e*d*b,-a*d*g+e*c*b-b*b*g),
            23=>(a*c*g-e*d*b,a*d*g+e*c*b-b*b*g),
            24=>(c-a,a*b-d),25=>(1,a*(b-c)),
            26=>(-a*b-d*e,-a*c-d*g-e),27=>(-a*b+d*e,a*c-d*g-e),_=>(a,b-c)
        };
    }
    internal static string Solve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(IsSymbolic(f))return SolveSymbolic(f,p);
        if(!Read(f,p,out P v))throw new InvalidOperationException("Invalid bounded source equation parameters");
        var (m,a,b,c,d,e,g)=v;
        if(f==Equation)
        {
            if(m==19)return Frac(b*d,b*c-d);
            var (coef,offset)=Coeff(v);return Frac(-offset,coef);
        }
        if(f==Property)return m switch {0=>"الانعكاس",1=>"التعدي",2=>"التعويض",3=>"الطرح",4=>"الضرب",5=>"التماثل",6=>"الجمع",7=>"القسمة",_=>"التعدي"};
        if(f==Related)return m==2?Frac(c-(b+e)*d,d):Frac(m==0?c-b-d:c+b+d,1);
        if(f==AbsoluteTable){int n=a%4+2;return string.Join(",",Enumerable.Range(-n,2*n+1).Select(x=>Math.Abs(x)));}
        if(f==Count)return m==0?"جميع الأعداد الحقيقية":"لا حل";
        if(f==Pair)return m==0?Frac(a+b,1)+";"+Frac(a+b+c,1):Frac(a*b,10)+";"+Frac(a*(c+d),10);
        return m switch {0=>Frac(c+d,1),1=>Frac(b+c,1),2=>Frac(c+d,1),3=>Frac(c+d/b,1),4=>Frac(100*(a+b),1),5=>Frac(10*(c+d),1),_=>Frac(c-b-d,1)};
    }
    private static bool Eq(string response,long n,long d=1)=>Rational(response,out long rn,out long rd)&&rn*d==rd*n;

    internal static bool Verify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(IsSymbolic(f))return VerifySymbolic(f,p,raw);
        if(!Read(f,p,out P v)||string.IsNullOrWhiteSpace(raw)||raw.Length>160)return false;
        var (m,a,b,c,d,e,g)=v;
        string s=Normalize(raw);
        if(f==Property)
        {
            string label=m switch {0=>"الانعكاس",1=>"التعدي",2=>"التعويض",3=>"الطرح",4=>"الضرب",5=>"التماثل",6=>"الجمع",7=>"القسمة",_=>"التعدي"};
            return s==label||s=="خاصية"+label||s=="خاصية"+label+"للمساواة";
        }
        if(f==AbsoluteTable)
        {
            int length=a%4+2;var parts=s.Split(',');
            if(parts.Length!=2*length+1)return false;
            for(int i=0;i<parts.Length;i++)
            {
                if(!Rational(parts[i],out long nn,out long dd))return false;
                int x=i-length;
                if(nn!=(x<0?-x:x)*dd)return false;
            }
            return true;
        }
        if(f==Count)return m==0?s is "جميعالأعدادالحقيقية" or "عددلانهائيمنالحلول" or "R" or "ℝ":s is "لاحل" or "المجموعةالخالية" or "∅";
        if(f==Pair)
        {
            var pair=s.Split(';');
            if(pair.Length!=2||!Rational(pair[0],out long n1,out long q1)||!Rational(pair[1],out long n2,out long q2))return false;
            if(m==0)return n1%q1==0&&n2%q2==0&&n1/q1>=0&&n2/q2>=0
                &&n1/q1+n2/q2==2*(a+b)+c&&n2/q2-n1/q1==c;
            return 1000*n1==q1*a*100*b&&1000*((BigInteger)n1*q2+(BigInteger)n2*q1)==(BigInteger)a*100*(b+c+d)*q1*q2;
        }
        if(!Rational(s,out long n,out long q))return false;
        if(f==Related)return m==2?(n+(b+e)*q)*d==c*q:m==0?n+q*d==q*(c-b):n-q*d==q*(c+b);
        if(f==Context)return m switch {
            0=>2*a*q+b*n==(2*a+b*(c+d))*q,
            1=>(a+3)*n==(a+3)*(b+c)*q,
            2=>a*q+b*n==(a+b*(c+d))*q,
            3=>n%q==0&&n/q>=0&&a+b*(1+n/q)<=a+b*(c+1)+d&&a+b*(2+n/q)>a+b*(c+1)+d,
            4=>12*n+(100*c+10*d+10*e+10*g)*q==(12*100*(a+b)+100*c+10*d+10*e+10*g)*q,
            5=>a*n+a*10*b*q==a*10*(b+c+d)*q,
            _=>n+d*q==(c-b)*q
        };
        // Substitute n/q in the original equation after multiplying by
        // its numeric denominators. No invocation of Solve or answer strings.
        return m switch {
            0=>n-a*q==b*q,1=>n+a*q==-b*q,2=>-n==a*q,3=>-a*n==b*q,
            4=>a*n-b*q==-c*q,5=>-a*n-b*q==c*q,
            6=>a*(b*n+c*q)-d*(e*n-g*q)==(b+c)*q,
            7=>a*(n-b*q)-(a+1)*(c*n+d*q)==-g*q,
            8=>-a*(-b*n+c*q)+d*(n+g*q)==e*q,
            9=>-a*(b*n-c*q)-d*(-(a*b+1)*n-g*q)==e*q,
            10=>(a+b)*n-b*n+c*q+d*n==-e*q,
            11=>(a+b)*n+c*q-b*n-d*n==e*q,
            12=>d*(b*n-c*q)+a*(e*n+g*q)==e*a*d*q,
            13=>d*(b*n+c*q)-a*(e*n-g*q)==e*a*d*q,
            14=>a*n-b*q==(a+c)*n+d*q,
            15=>a*(b*n-c*q)+d*(e*n+g*q)==e*q,
            16=>a*n-b*q==c*q-d*n,
            17=>a*e*n+c*b*e*q==-d*b*n-g*b*e*q,
            18=>a*e*d*g*n-b*e*g*q==c*b*d*g*n+b*e*d*q,
            19=>n!=0&&b*d*q+d*n==b*c*n,
            20=>100*n-a*q==10*b*q,21=>-a*n==b*c*q,
            22=>a*g*(c*n-d*q)+e*b*(d*n+c*q)==b*b*g*q,
            23=>a*g*(c*n+d*q)-e*b*(d*n-c*q)==b*b*g*q,
            24=>-a*(n-b*q)+c*n==d*q,25=>n+a*b*q==a*c*q,
            26=>a*(-b*n-c*q)-d*(e*n+g*q)==e*q,
            27=>-a*(b*n-c*q)+d*(e*n-g*q)==e*q,_=>a*n+b*q==c*q
        };
    }
}
