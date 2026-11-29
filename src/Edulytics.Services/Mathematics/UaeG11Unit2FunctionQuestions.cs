using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// Shared unit 02 mathematics; Arabic lesson-scoped routes. Reuse exact rational
// and interval-set checking from unit 01. No production routing until Stage D.
internal static class UaeG11Unit2FunctionQuestions
{
    const string Prefix="uae.g11.unified.u02.l01.";
    const string Relation=Prefix+"finite_relation";
    const string Equation=Prefix+"equation_classification";
    const string Evaluation=Prefix+"exact_evaluation";
    const string Substitute=Prefix+"polynomial_substitution";
    const string Domain=Prefix+"implicit_domain";
    const string Piecewise=Prefix+"piecewise_value";
    const string Interval=Prefix+"interval_notation";
    const string Discrete=Prefix+"discrete_set_rule";
    const string Difference=Prefix+"polynomial_difference_quotient";
    const string Context=Prefix+"context_function";
    const string Truth=Prefix+"function_truth";
    internal sealed record Item(string Family,string Prompt,string Solution,AssessmentItemType ItemType,IReadOnlyDictionary<string,int> Parameters);
    private readonly record struct P(int M,int A,int B,int C,int D,int E,int G,int O);
    private static int Modes(string f)=>f switch {Relation=>6,Equation=>11,Evaluation=>8,Substitute=>3,Domain=>9,Piecewise=>4,Interval=>4,Discrete=>3,Difference=>6,Context=>6,Truth=>6,_=>0};
    internal static bool Supports(string? f)=>f is not null&&Modes(f)>0;
    private static bool Read(string f,IReadOnlyDictionary<string,int>? p,out P v)
    {
        v=default;
        if(!Supports(f)||p is null||p.Count!=8||!p.TryGetValue("mode",out int m)||!p.TryGetValue("a",out int a)
            ||!p.TryGetValue("b",out int b)||!p.TryGetValue("c",out int c)||!p.TryGetValue("d",out int d)
            ||!p.TryGetValue("e",out int e)||!p.TryGetValue("g",out int g)||!p.TryGetValue("op",out int o))return false;
        if(m<0||m>=Modes(f)||o<0||o>3||new[]{a,b,c,d,e,g}.Any(n=>n<2||n>9))return false;
        v=new(m,a,b,c,d,e,g,o);return true;
    }
    private static string Num(long n,long d=1)=>Frac(n,d);
    private static string Vec(params long[] xs)=>string.Join(",",xs);
    private static bool Eq(string raw,long n,long d=1)=>Rational(raw,out long a,out long b)&&a*d==n*b;
    private static bool Vector(string raw,params long[] expected)
    {
        var xs=raw.Split(',');return xs.Length==expected.Length&&xs.Select((s,i)=>Eq(s,expected[i])).All(x=>x);
    }
    private static bool SetEqual(string raw,IEnumerable<int> expected)
    {
        raw=raw.Trim('{','}');var xs=raw.Split(',');
        var e=expected.Distinct().ToArray();
        return xs.Length==e.Length&&e.All(n=>xs.Count(x=>Eq(x,n))==1);
    }
    private static ((int X,int Y)[] Points,int[] B) RelationData(P p)
    {
        var xs=new[]{-p.A,0,p.B,p.B+p.C};var ys=new[]{-p.D,p.E,p.E+p.G,p.G};
        if(p.M==1||p.M==4)xs[3]=xs[1];
        if(p.M==2||p.M==5)ys[3]=ys[1];
        var b=ys.Distinct().ToList();if(p.M>=3)b.Add(p.E+p.G+1);
        return (xs.Zip(ys,(x,y)=>(x,y)).ToArray(),b.ToArray());
    }
    private static (int[] D,int[] R,int F,int I,int S) RelationResult(P p)
    {
        var(points,b)=RelationData(p);var d=points.Select(x=>x.X).Distinct().Order().ToArray();
        var r=points.Select(x=>x.Y).Distinct().Order().ToArray();
        bool f=points.GroupBy(x=>x.X).All(g=>g.Select(x=>x.Y).Distinct().Count()==1);
        return (d,r,f?1:0,f&&d.Length==r.Length?1:0,f&&r.ToHashSet().SetEquals(b)?1:0);
    }
    private static (string Text,string D,string R,int F,int I,int S) EquationData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;string all="ℝ",positive="[0,∞)";
        return m switch
        {
            0=>($"y={a}x+{b}",all,all,1,1,1),
            1=>($"y={a}x²−{b}",all,$"[-{b},∞)",1,0,0),
            2=>($"y=−{a}x²+{b}",all,$"(-∞,{b}]",1,0,0),
            3=>($"x={a}",$"[{a},{a}]",all,0,0,0),
            4=>($"y={a}x³−{b}",all,all,1,1,1),
            5=>($"x=y²−{a}",$"[-{a},∞)",all,0,0,0),
            6=>($"x²+y²={a*a}",$"[-{a},{a}]",$"[-{a},{a}]",0,0,0),
            7=>($"y={a}/x","(-∞,0)∪(0,∞)","(-∞,0)∪(0,∞)",1,1,0),
            8=>($"√({a*a}y)=x",positive,positive,1,1,0),
            9=>($"y=|x|−{b}",all,$"[-{b},∞)",1,0,0),
            _=>($"x=y³+{a}",all,all,1,1,1)
        };
    }
    private static (string Rule,string Input,long N,long D) EvalData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;long n=o%2==0?-d:d,q=o>=2?e:1;
        return m switch
        {
            0=>($"{a}x−{b}",Num(n,q),a*n-b*q,q),
            1=>($"{a}x²−{b}x+{c}",Num(n,q),a*n*n-b*n*q+c*q*q,q*q),
            2=>($"−{a}x³+{b}",Num(n,q),-a*n*n*n+b*q*q*q,q*q*q),
            3=>($"({a}x+{b})/(x−{c})²",Num(c+d),(long)a*(c+d)+b,d*d),
            4=>($"({a}x+{b})/((x+{c})(x+{d}))",Num(e),a*e+b,(e+c)*(e+d)),
            5=>($"{a}+√(x²−{b*b})",Num(b),a,1),
            6=>($"{a}√({b*b}x²)",Num(n,q),a*b*Math.Abs(n),q),
            _=>($"{a}−{b}/({c}x+{d})",Num(e),a*(c*e+d)-b,c*e+d)
        };
    }
    private static (string Rule,string Input,long[] Coeff) SubData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;int k=o%2==0?d:-d,t=m==0?0:e;
        return ($"{a}x²−{b}x+{c}",$"{k}z+{t}",new long[]{a*k*k,2*a*k*t-b*k,a*t*t-b*t+c});
    }
    private static (string Expression,string Set) DomainData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;int s=a+b;
        return m switch
        {
            0=>($"(x+{c})/(x(x−{a}))",$"(-∞,0)∪(0,{a})∪({a},∞)"),
            1=>($"({c}x+1)/((x+{a})(x+{s}))",$"(-∞,-{s})∪(-{s},-{a})∪(-{a},∞)"),
            2=>($"√(x−{a})",$"[{a},∞)"),
            3=>($"√({a*a}−x²)",$"[-{a},{a}]"),
            4=>($"√(x²−{a*a})",$"(-∞,-{a}]∪[{a},∞)"),
            5=>($"1/√(x²−{a*a})",$"(-∞,-{a})∪({a},∞)"),
            6=>($"{b}x/√({c}x+{a*c})",$"(-{a},∞)"),
            7=>($"{a}/x+{b}/(x+{c})",$"(-∞,-{c})∪(-{c},0)∪(0,∞)"),
            _=>($"√(x²+{a})","ℝ")
        };
    }
    private static (string Rule,int X,long N,long D) PieceData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;int left=a,right=a+b,x=o==0?left-1:o==1?left:o==2?right:right+1;
        if(m==0)return ($"{c}x+{d} إذا x<{left}؛ −x² إذا {left}≤x≤{right}؛ {e}x−{g} إذا x>{right}",x,x<left?c*x+d:x<=right?-x*x:e*x-g,1);
        if(m==1)return ($"{c}x إذا 0≤x≤{left}؛ {c*left} إذا {left}<x<{right}؛ {c*left}+{d}(x−{right}) إذا x≥{right}",x,x<=left?c*x:x<right?c*left:c*left+d*(x-right),1);
        if(m==2)return ($"{c}x/10 إذا 0≤x≤{left}؛ ({c*left}+{d}(x−{left}))/10 إذا {left}<x≤{right}؛ ({c*left+d*b}+{e}(x−{right}))/10 إذا x>{right}",x,x<=left?c*x:x<=right?c*left+d*(x-left):c*left+d*b+e*(x-right),10);
        return ($"{c} إذا x<{left}؛ {d}−x² إذا {left}≤x<{right}؛ {g} إذا x≥{right}",x,x<left?c:x<right?d-x*x:g,1);
    }
    private static (string Rule,string Set) IntervalData(P p)
    {
        string a=p.O%2==0?"<":"≤",b=p.O>=2?"≤":"<";string l=a=="≤"?"[":"(",r=b=="≤"?"]":")";
        return p.M switch
        {
            0=>($"−{p.A}{a}x{b}{p.B}",$"{l}-{p.A},{p.B}{r}"),
            1=>($"x{a}{p.B}",$"(-∞,{p.B}{(a=="≤"?"]":")")}"),
            2=>($"−{p.A}{a}x",$"{l}-{p.A},∞)"),
            _=>($"x{a}−{p.A} أو {p.B}{b}x",$"(-∞,-{p.A}{(a=="≤"?"]":")")}∪{(b=="≤"?"[":"(")}{p.B},∞)")
        };
    }
    private static (string Prompt,long[] Coeff) DiscreteData(P p)=>p.M switch
    {
        0=>($"المجموعة {{−{p.A}, {1-p.A}, {2-p.A}, …}}؛ اكتب أصغر عنصر وخطوة الزيادة لمجموعة x=u+kn، n∈ℤ وn≥0.",new long[]{-p.A,1}),
        1=>($"كل مضاعفات {p.A} الصحيحة؛ اكتب k في x=kn، n∈ℤ.",new long[]{p.A}),
        _=>($"متتالية السنوات تبدأ {2000+p.A} وتتكرر كل {p.B} سنوات؛ اكتب u,k في x=u+kn، n∈ℤ وn≥0.",new long[]{2000+p.A,p.B})
    };
    private static long Pow(long x,int n){long r=1;while(n-->0)r*=x;return r;}
    private static long Binomial(int n,int k){long r=1;for(int i=1;i<=k;i++)r=r*(n-i+1)/i;return r;}
    private static (string Rule,int Degree,long[] Coeff) DiffData(P p)
    {
        int n=p.M==0?0:p.M==1?1:p.M==2?2:p.M==3?3:p.M==4?5:2;
        long a=p.O%2==0?p.A:-p.A;
        if(n==0)return ($"{a}",0,new long[]{0});
        if(p.M==5)return ($"{a}x²+{p.B}x−{p.C}",2,new long[]{2*a,a,p.B});
        return ($"{a}x^{n}+{p.C}",n,Enumerable.Range(1,n).Select(k=>a*Binomial(n,k)).ToArray());
    }
    private static (string Prompt,long N,long D) ContextData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;
        return m switch
        {
            0=>($"نموذج تسجيل P(t)={a*10}+{b}t. أوجد P({c}).",a*10+b*c,1),
            1=>($"مستطيل طوله {a*c} cm ونسبة الطول إلى الارتفاع {a}. أوجد المساحة بالسنتيمتر المربع.",a*c*c,1),
            2=>($"لدائرة محيطها {2*a}، أوجد معامل 1/π في مساحتها.",a*a,1),
            3=>($"قيمة آلة v(t)={a*b*100}−{b*100}t؛ ما أكبر زمن غير سالب يعطي قيمة غير سالبة؟",a,1),
            4=>($"G(1)={a}،G(2)={b}،G(3)={c}،G(n+1)=(G(n−2)G(n−1)+{d})/G(n). أوجد G(4).",a*b+d,c),
            _=>($"مسافة مرحلة أولى {a*b} km بسرعة {b}، وثانية {c*d} km بسرعة {d}، وثالثة {e*g} km بسرعة {g}. أوجد الزمن الكلي بالساعات.",a+c+e,1)
        };
    }
    private static string TruthPrompt(P p)=>p.M switch
    {
        0=>"إذا كان لكل مدخل مخرج وحيد فإن العلاقة دالة. صح أم خطأ؟",
        1=>$"الدالة التي تربط {p.A} مدخلات بمخرج واحد لا يمكن أن تكون دالة. صح أم خطأ؟",
        2=>"كل دالة يجب أن تكون شاملة مجموعتها المستهدفة. صح أم خطأ؟",
        3=>"إذا قطع خط رأسي الرسم في نقطتين مختلفتين فالعلاقة ليست دالة في x. صح أم خطأ؟",
        4=>$"عدد الكتب المستعارة في كل يوم خلال {p.A} أيام بيانات منفصلة. صح أم خطأ؟",
        _=>"المسافة بدلالة الزمن في نموذج حركة متصلة لا تقبل سوى قيم الزمن الصحيحة. صح أم خطأ؟"
    };
    private static bool TruthValue(P p)=>p.M is 0 or 3 or 4;
    internal static Item Build(string f,Random random)
    {
        if(!Supports(f))throw new InvalidOperationException("Unsupported unit 02 family");
        var p=new Dictionary<string,int>{{"mode",random.Next(Modes(f))},{"a",random.Next(2,10)},{"b",random.Next(2,10)},{"c",random.Next(2,10)},{"d",random.Next(2,10)},{"e",random.Next(2,10)},{"g",random.Next(2,10)},{"op",random.Next(4)}};
        if(!Read(f,p,out var v))throw new InvalidOperationException("Invalid bounded parameters");
        string prompt;
        if(f==Relation){var(points,b)=RelationData(v);prompt=$"العلاقة {string.Join("، ",points.Select(z=>$"({z.X},{z.Y})"))} والمجموعة المستهدفة {{{string.Join(",",b)}}}. أدخل المجال والمدى ثم F,I,S مفصولة بفواصل منقوطة: المجال;المدى;F;I;S. اكتب عناصر كل مجموعة مفصولة بفواصل، و1 أو 0 للدالة والواحد لواحد والشمول (0 للتصنيفين إذا لم تكن دالة).";}
        else if(f==Equation){var z=EquationData(v);prompt=$"للعلاقة {z.Text} والمجموعة المستهدفة ℝ، أدخل المجال والمدى بترميز الفترات ثم F,I,S؛ افصل الحقول بفواصل منقوطة. استخدم 1 أو 0 للدالة والواحد لواحد والشمول. إن لم تكن دالة اكتب 0 للتصنيفين. استعمل [a,a] للنقطة المفردة وℝ لكل الحقيقية.";}
        else if(f==Evaluation){var z=EvalData(v);prompt=$"إذا f(x)={z.Rule}، أوجد f({z.Input}) بدقة.";}
        else if(f==Substitute){var z=SubData(v);prompt=$"إذا f(x)={z.Rule}، أوجد f({z.Input}) في الصورة Az²+Bz+C؛ أدخل A,B,C بالترتيب.";}
        else if(f==Domain){var z=DomainData(v);prompt=$"أوجد المجال الحقيقي للدالة f(x)={z.Expression} بترميز الفترات والاتحاد، أو ℝ.";}
        else if(f==Piecewise){var z=PieceData(v);prompt=$"الدالة متعددة التعريف f(x): {z.Rule}. أوجد f({z.X}) بالضبط.";}
        else if(f==Interval){prompt=$"اكتب مجموعة الأعداد الحقيقية التي تحقق {IntervalData(v).Rule} بترميز الفترات.";}
        else if(f==Discrete){prompt=DiscreteData(v).Prompt;}
        else if(f==Difference){var z=DiffData(v);prompt=v.M==5?$"f(x)={z.Rule}. بسّط (f(a+h)−f(a))/h حيث h≠0 إلى Aa+Bh+C؛ أدخل A,B,C.":z.Degree==0?$"f(x)={z.Rule}. أوجد (f(a+h)−f(a))/h حيث h≠0.":$"f(x)={z.Rule}. بسّط حاصل الفرق (f(a+h)−f(a))/h حيث h≠0. أدخل معاملات الحدود بالترتيب {string.Join("، ",Enumerable.Range(0,z.Degree).Select(k=>$"a^{z.Degree-1-k}h^{k}"))} مفصولة بفواصل.";}
        else if(f==Context)prompt=ContextData(v).Prompt;
        else prompt=TruthPrompt(v);
        return new(f,prompt,"حدد المدخلات والمخرجات والقيود الأصلية؛ تحقق من التعويض أو شمول الحدود. برّر الرسم والإنشاءات المفتوحة مع المعلم.",AssessmentItemType.ShortAnswer,p);
    }
    internal static string Solve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!Read(f,p,out var v))throw new InvalidOperationException("Invalid unit 02 parameters");
        if(f==Relation){var z=RelationResult(v);return $"{string.Join(",",z.D)};{string.Join(",",z.R)};{z.F};{z.I};{z.S}";}
        if(f==Equation){var z=EquationData(v);return $"{z.D};{z.R};{z.F};{z.I};{z.S}";}
        if(f==Evaluation){var z=EvalData(v);return Num(z.N,z.D);}
        if(f==Substitute)return Vec(SubData(v).Coeff);
        if(f==Domain)return DomainData(v).Set;
        if(f==Piecewise){var z=PieceData(v);return Num(z.N,z.D);}
        if(f==Interval)return IntervalData(v).Set;
        if(f==Discrete)return Vec(DiscreteData(v).Coeff);
        if(f==Difference)return Vec(DiffData(v).Coeff);
        if(f==Context){var z=ContextData(v);return Num(z.N,z.D);}
        return TruthValue(v)?"صحيح":"خطأ";
    }
    internal static bool Verify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!Read(f,p,out var v)||string.IsNullOrWhiteSpace(raw)||raw.Length>512)return false;
        string s=Normalize(raw);var parts=s.Split(';');
        if(f==Relation)
        {
            var(points,b)=RelationData(v);
            bool function=points.All(q=>points.All(r=>q.X!=r.X||q.Y==r.Y));
            bool injective=function&&points.All(q=>points.All(r=>q.Y!=r.Y||q.X==r.X));
            bool onto=function&&b.All(y=>points.Any(q=>q.Y==y));
            return parts.Length==5&&SetEqual(parts[0],points.Select(q=>q.X))&&SetEqual(parts[1],points.Select(q=>q.Y))&&
                Eq(parts[2],function?1:0)&&Eq(parts[3],injective?1:0)&&Eq(parts[4],onto?1:0);
        }
        if(f==Equation)
        {
            var z=EquationData(v);return parts.Length==5&&UaeG11U01L06CompoundInequalities.EquivalentInterval(z.D,parts[0])&&
                UaeG11U01L06CompoundInequalities.EquivalentInterval(z.R,parts[1])&&Eq(parts[2],z.F)&&Eq(parts[3],z.I)&&Eq(parts[4],z.S);
        }
        if(f==Domain)return UaeG11U01L06CompoundInequalities.EquivalentInterval(DomainData(v).Set,s);
        if(f==Interval)return UaeG11U01L06CompoundInequalities.EquivalentInterval(IntervalData(v).Set,s);
        if(f==Evaluation){var z=EvalData(v);return Eq(s,z.N,z.D);}
        if(f==Piecewise){var z=PieceData(v);return Eq(s,z.N,z.D);}
        if(f==Substitute)
        {
            var xs=s.Split(',');if(xs.Length!=3||xs.Any(x=>!Rational(x,out _,out _)))return false;
            int k=v.O%2==0?v.D:-v.D,t=v.M==0?0:v.E;
            // A quadratic identity is determined by three distinct exact points.
            // Compare submitted coefficients to original composition at z=0,1,-1.
            foreach(int z in new[]{0,1,-1})
            {
                Rational(xs[0],out long a,out long b);Rational(xs[1],out long c,out long d);Rational(xs[2],out long e,out long g);
                var input=k*z+t;long y=(long)v.A*input*input-v.B*input+v.C;
                System.Numerics.BigInteger den=(System.Numerics.BigInteger)b*d*g;
                if((System.Numerics.BigInteger)a*d*g*z*z+(System.Numerics.BigInteger)c*b*g*z+(System.Numerics.BigInteger)e*b*d!=y*den)return false;
            }
            return true;
        }
        if(f==Discrete)return Vector(s,DiscreteData(v).Coeff);
        if(f==Difference)
        {
            var z=DiffData(v);var xs=s.Split(',');if(xs.Length!=z.Coeff.Length||xs.Any(x=>!Rational(x,out _,out _)))return false;
            // Compare the submitted polynomial to f(a+h)-f(a) at
            // enough exact distinct ratios a/h, with h=1.
            int degree=z.Degree;long factor=v.O%2==0?v.A:-v.A;
            for(int a=-3;a<=3;a++)
            {
                System.Numerics.BigInteger sum=0,den=1;
                for(int i=0;i<xs.Length;i++)
                {
                    Rational(xs[i],out long n,out long d);
                    long monomial=v.M==5?(i==0?a:1):Pow(a,Math.Max(0,degree-1-i));
                    sum=sum*d+(System.Numerics.BigInteger)n*monomial*den;den*=d;
                }
                long expected=degree==0?0:factor*(Pow(a+1,degree)-Pow(a,degree))+(v.M==5?v.B:0);
                if(sum!=expected*den)return false;
            }
            // In the mixed quadratic case, h=1 alone cannot distinguish
            // the h coefficient from the constant. Check h=2 independently.
            if(v.M==5&&!Vector(s,2*factor,factor,v.B))return false;
            return true;
        }
        if(f==Context){var z=ContextData(v);return Eq(s,z.N,z.D);}
        return TruthValue(v)?s is "صحيح" or "صح":s is "خطأ" or "خطا";
    }
}
