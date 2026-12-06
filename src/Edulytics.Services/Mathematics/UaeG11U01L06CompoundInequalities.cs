using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// Arabic source-scoped extension of the shared exact engine. No production routing.
// Exact rational sets, independent original-predicate membership verification.
internal static class UaeG11U01L06CompoundInequalities
{
    internal const string Prefix="uae.g11.unified.u01.l06.";
    internal const string Compound=Prefix+"compound_interval";
    internal const string Absolute=Prefix+"absolute_interval";
    internal const string Graph=Prefix+"graph_absolute_model";
    internal const string Distance=Prefix+"distance_model";
    internal const string Band=Prefix+"distance_band_model";
    internal const string Tolerance=Prefix+"tolerance_interval";
    internal const string ToleranceModel=Prefix+"tolerance_model";
    internal const string Formula=Prefix+"formula_tolerance_model";
    internal const string Range=Prefix+"context_range";
    internal const string Baggage=Prefix+"baggage_interval";
    internal const string Fee=Prefix+"baggage_fee";
    internal const string Angle=Prefix+"angle_order";
    internal const string Difference=Prefix+"absolute_difference";
    internal const string Truth=Prefix+"compound_truth";
    internal sealed record Item(string Family,string Prompt,string Solution,AssessmentItemType ItemType,IReadOnlyDictionary<string,int> Parameters);
    private readonly record struct P(int M,int A,int B,int C,int D,int E,int G,int O);
    private readonly record struct Q : IComparable<Q>
    {
        public BigInteger N { get; }
        public BigInteger D { get; }
        public Q(BigInteger n,BigInteger d)
        {
            if(d.IsZero)throw new ArgumentException("zero denominator");
            if(d.Sign<0){n=-n;d=-d;}
            var g=BigInteger.GreatestCommonDivisor(BigInteger.Abs(n),d);
            N=n/g;D=d/g;
        }
        public static Q Of(long n,long d=1)=>new(n,d);
        public int CompareTo(Q other)=>(N*other.D).CompareTo(other.N*D);
        public static Q operator +(Q x,Q y)=>new(x.N*y.D+y.N*x.D,x.D*y.D);
        public static Q operator -(Q x,Q y)=>new(x.N*y.D-y.N*x.D,x.D*y.D);
        public static Q operator *(Q x,Q y)=>new(x.N*y.N,x.D*y.D);
        public static Q operator /(Q x,Q y)=>new(x.N*y.D,x.D*y.N);
        public Q Abs()=>new(BigInteger.Abs(N),D);
        public override string ToString()=>D.IsOne?N.ToString(CultureInfo.InvariantCulture):FormattableString.Invariant($"{N}/{D}");
    }
    private sealed record I(Q? L,Q? H,bool LC,bool HC)
    {
        internal bool Contains(Q x)=>(L is null||x.CompareTo(L.Value)>0||(LC&&x==L.Value)) &&
            (H is null||x.CompareTo(H.Value)<0||(HC&&x==H.Value));
    }
    private sealed record Shape(string Text,Q[] Roots,Func<Q,bool> Original);
    private static int Modes(string f)=>f switch {Compound=>11,Absolute=>10,Graph=>2,Distance=>3,Band=>1,Tolerance or ToleranceModel=>3,Formula=>1,Range=>2,Baggage=>4,Fee=>1,Angle=>1,Difference=>1,Truth=>5,_=>0};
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
    private static string Rel(int o)=>o switch {0=>"<",1=>"≤",2=>">",_=>"≥"};
    private static int Flip(int o)=>o switch {0=>2,1=>3,2=>0,_=>1};
    private static bool Holds(BigInteger n,int o)=>o switch {0=>n.Sign<0,1=>n.Sign<=0,2=>n.Sign>0,_=>n.Sign>=0};
    private static bool Compare(Q a,Q b,int o)=>Holds(a.N*b.D-b.N*a.D,o);
    private static string Plus(int n)=>n<0?FormattableString.Invariant($"−{-n}"):FormattableString.Invariant($"+{n}");
    private static string Linear(int a,int b)=>(a==0?"":a==1?"x":a==-1?"−x":FormattableString.Invariant($"{a}x"))+(a==0?b.ToString(CultureInfo.InvariantCulture):b==0?"":Plus(b));
    private static Q Val(int a,int b,Q x)=>Q.Of(a)*x+Q.Of(b);
    private static Shape Atom(int a,int b,int c,int d,int o,string? text=null)
    {
        return new(text??$"{Linear(a,b)} {Rel(o)} {Linear(c,d)}",a==c?[]:[Q.Of(d-b,a-c)],x=>Compare(Val(a,b,x),Val(c,d,x),o));
    }
    private static Shape Combine(Shape a,Shape b,bool and,string? text=null)=>new(text??$"{a.Text} {(and?"و":"أو")} {b.Text}",a.Roots.Concat(b.Roots).ToArray(),x=>and?a.Original(x)&&b.Original(x):a.Original(x)||b.Original(x));
    private static Shape Chain(int a,int b,int c,int d,int o,int z,bool reverse=false)
    {
        var left=Atom(0,c,a,b,o);var right=Atom(a,b,0,d,z);
        return Combine(left,right,true,reverse?$"{d} {Rel(Flip(z))} {Linear(a,b)} {Rel(Flip(o))} {c}":$"{c} {Rel(o)} {Linear(a,b)} {Rel(z)} {d}");
    }
    private static Shape CompoundShape(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;int lo=o%2,hi=g%2;
        return m switch
        {
            0=>Chain(a,-b,-c,d+e,lo,hi),
            1=>Chain(a,b,-d-g,c,lo,hi,true),
            2=>Combine(Atom(1,b,0,-c,lo),Atom(a,-d,0,e,2+hi),false),
            3=>Combine(Atom(a,0,0,a*b,2+lo),Atom(-c,d,0,d+c*e,2+hi),false),
            4=>Combine(Atom(1,-b,0,-b-d,2+lo),Atom(a,b,0,a*c+b,hi),false),
            5=>Combine(Atom(1,-b,0,-b-c,2+lo,$"x−{b} {Rel(2+lo)} −{b}−{c}"),Atom(1,d,0,d+e,2+hi),false),
            6=>Combine(Atom(1,b+d,2,b,2+lo),Atom(2,b,1,-c,2+hi),true,$"x+{b+d} {Rel(2+lo)} 2x+{b} {Rel(2+hi)} x−{c}"),
            7=>Combine(Atom(1,b+d,2,b,lo),Atom(2,b,0,-c,hi),true,$"x+{b+d} {Rel(lo)} 2x+{b} {Rel(hi)} −{c}"),
            8=>Combine(Atom(2,b,3,-3*c,lo),Atom(3,-3*c,2,2*d,hi),true,$"2x+{b} {Rel(lo)} 3(x−{c}) {Rel(hi)} 2(x+{d})"),
            9=>Combine(Atom(a+1,b,1,b+c,2+lo),Atom(1,-d,2,-e,2+hi),false),
            _=>Combine(Atom(a+2,b,a,-c,2+lo),Atom(1,d,-3,e+g,hi),true)
        };
    }
    private static Shape AbsShape(int a,int b,int k,int h,int c,int o,string? text=null)
    {
        var roots=new List<Q>{Q.Of(-b,a)};
        if(k!=0)
        {
            roots.Add(Q.Of(c-h-k*b,k*a));
            roots.Add(Q.Of(h-c-k*b,k*a));
        }
        return new(text??$"{(k==1?"":k==-1?"−":k.ToString(CultureInfo.InvariantCulture))}|{Linear(a,b)}|{(h==0?"":Plus(h))} {Rel(o)} {c}",roots.ToArray(),x=>Compare(Q.Of(k)*Val(a,b,x).Abs()+Q.Of(h),Q.Of(c),o));
    }
    private static Shape AbsoluteShape(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;
        return m switch
        {
            0=>AbsShape(1,0,1,0,b,o),
            1=>AbsShape(1,0,1,0,-b+(g%2==0?b:0),o),
            2=>AbsShape(a,-b,1,0,c+d,o),
            3=>AbsShape(a,b,1,0,c+d,o),
            4=>AbsShape(a,0,1,0,a*c,o),
            5=>AbsShape(-a,0,1,0,a*c,o),
            6=>AbsShape(-a,-b,1,0,c+d,o),
            7=>AbsShape(-a,0,-1,0,c,o),
            8=>AbsShape(a,g%2==0?-b:b,d,-e,d*c-e,o),
            _=>AbsShape(a,g%2==0?-b:b,1,0,c*d,o,$"|{Linear(a,g%2==0?-b:b)}|/{d} {Rel(o)} {c}")
        };
    }
    private static Shape DifferenceShape(P p)
    {
        int a=p.A,b=p.B,c=p.C;
        // |x−a|−|x+a|>x+c. Include the two breakpoints and
        // roots of all affine pieces (including candidates outside their piece).
        return new($"|x−{a}|−|x+{a}|>x+{c}",[Q.Of(-a),Q.Of(a),Q.Of(2*a-c),Q.Of(-c,3),Q.Of(-2*a-c)],
            x=>Compare((x-Q.Of(a)).Abs()-(x+Q.Of(a)).Abs(),x+Q.Of(c),2));
    }
    private static (Q Center,Q Radius,int Op) ModelParts(string f,P p)
    {
        int sign=p.G%2==0?-1:1;
        if(f==Graph)return (Q.Of(sign*p.A,2),Q.Of(p.B+p.C,2),p.M==0?p.O%2:2+p.O%2);
        if(f==Distance)return (Q.Of(sign*p.A),p.M==1?Q.Of(p.B,p.D):Q.Of(p.B),p.M==0?3:p.M==1?1:2);
        return p.M switch {0=>(Q.Of(100*p.A+50),Q.Of(10*p.B),1),1=>(Q.Of((20+p.A)*p.B+500,10),Q.Of(p.C),1),_=>(Q.Of(3000+10*p.A,100),Q.Of(p.B,100),1)};
    }
    private static Shape CenterShape(Q center,Q radius,int op)=>new("",[center-radius,center+radius],x=>Compare((x-center).Abs(),radius,op));
    private static Shape RangeShape(P p)
    {
        int cents=100*p.A+10*p.D+p.E;
        Q lo=p.M==0?Q.Of(cents*p.B,100):Q.Of(100+p.A*5);
        Q hi=p.M==0?Q.Of(cents*(p.B+p.C),100):Q.Of(100+p.A*5+p.B*p.C);
        return new("",[lo,hi],x=>x.CompareTo(lo)>=0&&x.CompareTo(hi)<=0);
    }
    private static (int L,int M,int H,int Fee1,int Fee2) BaggageParts(P p)=>(20+p.A,30+p.A+p.B,45+p.A+p.B+p.C,5*p.D,10*p.E);
    private static Shape BaggageShape(P p)
    {
        var(l,m,h,f1,f2)=BaggageParts(p);
        return p.M switch {0=>new("",[Q.Of(0),Q.Of(l)],x=>x.CompareTo(Q.Of(0))>=0&&x.CompareTo(Q.Of(l))<=0),
            1=>new("",[Q.Of(l),Q.Of(m)],x=>x.CompareTo(Q.Of(l))>0&&x.CompareTo(Q.Of(m))<=0),
            2=>new("",[Q.Of(m),Q.Of(h)],x=>x.CompareTo(Q.Of(m))>0&&x.CompareTo(Q.Of(h))<=0),
            _=>new("",[Q.Of(h)],x=>x.CompareTo(Q.Of(h))>0)};
    }
    private static Shape SetShape(string f,P p)=>f switch
    {
        Compound=>CompoundShape(p),Absolute=>AbsoluteShape(p),Difference=>DifferenceShape(p),Range=>RangeShape(p),Baggage=>BaggageShape(p),
        Tolerance=>CenterShape(ModelParts(f,p).Center,ModelParts(f,p).Radius,1),
        _=>throw new ArgumentException("not a set family")
    };
    private static List<Q> Roots(IEnumerable<Q> roots)=>roots.Distinct().OrderBy(x=>x).ToList();
    private static Q Probe(Q? l,Q? h)=>l is null?(h is null?Q.Of(0):h.Value-Q.Of(1)):h is null?l.Value+Q.Of(1):(l.Value+h.Value)/Q.Of(2);
    // Solver builds disjoint canonical intervals from the truth of each cell.
    private static List<I> SolveSet(Shape s)
    {
        var roots=Roots(s.Roots);var pieces=new List<I>();
        for(int i=0;i<=roots.Count;i++)
        {
            Q? l=i==0?null:roots[i-1],h=i==roots.Count?null:roots[i];
            if(s.Original(Probe(l,h)))pieces.Add(new(l,h,false,false));
            if(h is Q point&&s.Original(point))pieces.Add(new(point,point,true,true));
        }
        var result=new List<I>();
        foreach(var x in pieces)
        {
            if(result.Count>0)
            {
                var prev=result[^1];
                if(prev.H==x.L&&(prev.HC||x.LC)){result[^1]=new(prev.L,x.H,prev.LC,x.HC);continue;}
            }
            result.Add(x);
        }
        return result;
    }
    private static string FormatSet(List<I> xs)=>xs.Count==0?"∅":xs.Count==1&&xs[0].L is null&&xs[0].H is null?"ℝ":
        string.Join(" ∪ ",xs.Select(x=>$"{(x.LC?"[":"(")}{(x.L is Q l?l.ToString():"−∞")},{(x.H is Q h?h.ToString():"∞")}{(x.HC?"]":")")}"));
    private static bool ParseQ(string s,out Q q)
    {
        q=default;
        if(!Rational(s,out long n,out long d)||d==0)return false;
        q=new Q(n,d);return true;
    }
    private static bool ParseSet(string s,out List<I> list)
    {
        list=[];
        if(s is "∅" or "{}" or "لاحل" or "لايوجدحل")return true;
        if(s is "ℝ" or "R" or "جميعالأعدادالحقيقية"){list.Add(new(null,null,false,false));return true;}
        s=s.Replace("أو","∪").Replace("union","∪",StringComparison.OrdinalIgnoreCase);
        var parts=s.Split('∪');if(parts.Length>8)return false;
        foreach(string part in parts)
        {
            if(part.Length<3)return false;
            if(part[0]=='{'&&part[^1]=='}')
            {
                if(!ParseQ(part[1..^1],out var pt))return false;
                list.Add(new(pt,pt,true,true));continue;
            }
            if(part[0] is not ('[' or '(')||part[^1] is not (']' or ')'))return false;
            var pair=part[1..^1].Split(',');if(pair.Length!=2)return false;
            bool lc=part[0]=='[',hc=part[^1]==']';Q? l=null,h=null;
            if(pair[0] is "-∞" or "-inf"){if(lc)return false;}
            else {if(!ParseQ(pair[0],out Q v))return false;l=v;}
            if(pair[1] is "∞" or "+∞" or "inf" or "+inf"){if(hc)return false;}
            else {if(!ParseQ(pair[1],out Q v))return false;h=v;}
            if(l is Q a&&h is Q b&&(a.CompareTo(b)>0||(a==b&&!(lc&&hc))))return false;
            list.Add(new(l,h,lc,hc));
        }
        return true;
    }
    // Independent completeness oracle: refine the original breakpoints with
    // every proposed endpoint, then evaluate the ORIGINAL predicate at all
    // points and between adjacent points. No comparison to solver text/set.
    private static bool VerifySet(Shape s,string answer)
    {
        if(!ParseSet(answer,out var proposed))return false;
        var roots=Roots(s.Roots.Concat(proposed.SelectMany(i=>new[]{i.L,i.H}.Where(x=>x.HasValue).Select(x=>x!.Value))));
        bool Check(Q q)=>proposed.Any(i=>i.Contains(q))==s.Original(q);
        for(int i=0;i<=roots.Count;i++)
        {
            Q? l=i==0?null:roots[i-1],h=i==roots.Count?null:roots[i];
            if(!Check(Probe(l,h))||(h is Q p&&!Check(p)))return false;
        }
        return true;
    }
    // Shared exact set-equivalence entry point for domains/ranges of later lessons.
    internal static bool VerifyIntervalPredicate(IEnumerable<(long N,long D)> breakpoints,Func<BigInteger,BigInteger,bool> original,string proposed)
    {
        var roots=breakpoints.Select(q=>Q.Of(q.N,q.D)).ToArray();
        return VerifySet(new Shape("",roots,x=>original(x.N,x.D)),Normalize(proposed));
    }
    internal static bool EquivalentInterval(string expected,string proposed)
    {
        if(!ParseSet(Normalize(expected),out var reference))return false;
        var roots=reference.SelectMany(i=>new[]{i.L,i.H}.Where(x=>x.HasValue).Select(x=>x!.Value)).ToArray();
        return VerifySet(new Shape("",roots,x=>reference.Any(i=>i.Contains(x))),Normalize(proposed));
    }
    private static string CenterText(Q c)=>c.N.IsZero?"x":c.N.Sign<0?$"x+{c.Abs()}":$"x−{c}";
    private static string ModelAnswer(string f,P p)
    {
        var(c,r,o)=ModelParts(f,p);return $"|{CenterText(c)}|{Rel(o)}{r}";
    }
    private static bool VerifyModel(string f,P p,string s)
    {
        s=s.Replace("<=","≤").Replace(">=","≥");
        var m=Regex.Match(s,@"^\|x(?<shift>[+-][^|]+)?\|(?<op>[<>≤≥])(?<r>.+)$",RegexOptions.CultureInvariant);
        if(!m.Success||!ParseQ(m.Groups["r"].Value,out Q radius))return false;
        Q shift=Q.Of(0);if(m.Groups["shift"].Success&&!ParseQ(m.Groups["shift"].Value,out shift))return false;
        var(c,r,o)=ModelParts(f,p);
        return shift==Q.Of(0)-c&&radius==r&&m.Groups["op"].Value==Rel(o);
    }
    private static string TruthAnswer(P p)=>p.M switch {0 or 1=>"خطأ",2 or 3=>"صحيح",_=>"B"};
    private static string TruthPrompt(P p)=>p.M switch
    {
        0=>$"كل تقاطع محدود. مثال للفحص: x>{p.A} وx≥{p.B}. هل الادعاء صحيح أم خطأ؟",
        1=>$"كل اتحاد يستبعد جزءًا من خط الأعداد. مثال للفحص: x≤{p.A} أو x≥−{p.B}. هل الادعاء صحيح أم خطأ؟",
        2=>$"إذا x>{p.A} وx≤{p.A+p.B} فلا بد من تحقق الشرطين. هل هذا صحيح أم خطأ؟",
        3=>$"إذا اتفق المركز، فإن هامش {p.A} أصغر من هامش {p.A+p.B} ويعطي مجالًا محتوى في الأكبر. صحيح أم خطأ؟",
        _=>$"أي اختيار لا حلول له؟ A: x>{p.A} وx>−{p.B}؛ B: x<−{p.A} وx>{p.B}؛ C: x≥{p.A} وx<{p.A+p.C}؛ D: x>−{p.C} وx≤{p.D}. اكتب A أو B أو C أو D."
    };
    private static string ModelPrompt(string f,P p)
    {
        var(c,r,o)=ModelParts(f,p);
        if(f==Graph)return $"على خط الأعداد الحدان {c-r} و{c+r} {(o%2==1?"مشمولان":"غير مشمولين")}، والتظليل {(o>=2?"خارج":"داخل")} الفترة. اكتب متباينة قيمة مطلقة في x.";
        if(f==Distance)return $"اكتب متباينة قيمة مطلقة للأعداد التي تبعد عن {c} {(o==3?"على الأقل":o==1?"على الأكثر":"أكثر من")} {r} وحدة.";
        if(p.M==0)return $"رسوم أو إيجار اسمي {c} درهمًا بهامش لا يزيد على {r}. {(f==ToleranceModel?"اكتب متباينة القيمة المطلقة في x.":"اكتب مدى المبلغ بترميز الفترات.")}";
        if(p.M==1)return FormattableString.Invariant($"نموذج قياس طوله المقدّر {(20+p.A)/10m:0.0}f+50، وعند f={p.B} يكون خطؤه على الأكثر {r}. {(f==ToleranceModel?"اكتب متباينة القيمة المطلقة في x بعد التعويض.":"أوجد مجال الطول بترميز الفترات.")}");
        return $"قطعة معايرة طولها الاسمي {c} cm وهامشها {r} cm. {(f==ToleranceModel?"اكتب متباينة القيمة المطلقة في x.":"أوجد مجال الطول بترميز الفترات.")}";
    }
    private static string BaggagePrompt(P p,string f)
    {
        var(l,m,h,f1,f2)=BaggageParts(p);string table=$"حد الوزن المجاني {l} kg. إذا زاد الوزن على الحد بما لا يزيد على {m-l} kg فالرسم {f1} AED؛ وإذا زاد بأكثر من {m-l} وحتى {h-l} kg فالرسم {f2} AED؛ والزيادة فوق {h-l} kg غير مقبولة. الأوزان غير سالبة." ;
        if(f==Fee)return table+$" ما الرسم لحقيبة وزنها {l+(p.G%(m-l))+1} kg؟ اكتب العدد.";
        return table+$" اكتب مجال {(p.M==0?"المجاني":p.M==1?$"الرسم {f1}":p.M==2?$"الرسم {f2}":"غير المقبول")} بترميز الفترات.";
    }
    internal static Item Build(string f,Random random)
    {
        if(!Supports(f))throw new InvalidOperationException("Unknown compound inequality family");
        var p=new Dictionary<string,int>{{"mode",random.Next(Modes(f))},{"a",random.Next(2,10)},{"b",random.Next(2,10)},{"c",random.Next(2,10)},{"d",random.Next(2,10)},{"e",random.Next(2,10)},{"g",random.Next(2,10)},{"op",random.Next(4)}};
        if(!Read(f,p,out P v))throw new InvalidOperationException("Invalid bounded parameters");
        string prompt=f switch
        {
            Compound or Absolute or Difference=>$"حل {SetShape(f,v).Text}، واكتب مجموعة الحل بترميز الفترات والاتحاد، أو ∅ أو ℝ.",
            Graph or Distance or Tolerance or ToleranceModel=>ModelPrompt(f,v),
            Band=>$"اكتب قيد المسافة من {v.A} بحيث لا تقل عن {v.B} ولا تزيد على {v.B+v.C}. استخدم قيمة مطلقة ومتباينة مزدوجة في x.",
            Formula=>FormattableString.Invariant($"نموذج تقدير h={(20+v.A)/10m:0.0}f+{10*v.B} وخطؤه على الأكثر {v.C}. اكتب معاملات نموذج |h−(Af+B)|≤C: أدخل A,B,C بالترتيب."),
            Range=>v.M==0?FormattableString.Invariant($"سعر اللتر {(100*v.A+10*v.D+v.E)/100m:0.00} AED، والكمية بين {v.B} و{v.B+v.C} لترًا شاملًا. اكتب مدى التكلفة بالفترات."):$"جدول قياسات: فئة A بين {100+v.A*5} و{100+v.A*5+v.B*v.C} kg، وفئة B بين {120+v.D} و{140+v.E}. اكتب مدى الفئة A بالفترات.",
            Baggage or Fee=>BaggagePrompt(v,f),
            Angle=>$"في مثلث، قياس زاوية خارجية θ ومقابلتاها α={v.A*4}° وβ={v.B*5}°. اكتب الرمز بين θ وα ثم بين θ وβ مفصولين بفاصلة.",
            _=>TruthPrompt(v)
        };
        return new(f,prompt,"حدد القيد الأصلي والحدود؛ تحقق من شمول كل حد ومن قيمة داخل كل منطقة وخارجها. في «و» خذ التقاطع، وفي «أو» خذ الاتحاد؛ علّل الإنشاء أو الرسم الحر مع المعلم.",AssessmentItemType.ShortAnswer,p);
    }
    internal static string Solve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!Read(f,p,out P v))throw new InvalidOperationException("Invalid G11 compound parameters");
        return f switch
        {
            Compound or Absolute or Difference or Range or Baggage or Tolerance=>FormatSet(SolveSet(SetShape(f,v))),
            Graph or Distance or ToleranceModel=>ModelAnswer(f,v),
            Band=>$"{v.B}≤|x−{v.A}|≤{v.B+v.C}",
            Formula=>$"{Q.Of(20+v.A,10)},{10*v.B},{v.C}",
            Fee=>BaggageParts(v).Fee1.ToString(CultureInfo.InvariantCulture),
            Angle=>">,>",
            _=>TruthAnswer(v)
        };
    }
    private static bool EqualQ(string s,Q expected)=>ParseQ(s,out Q v)&&v==expected;
    internal static bool Verify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!Read(f,p,out P v)||string.IsNullOrWhiteSpace(raw)||raw.Length>512)return false;
        string s=Normalize(raw);
        if(f is Compound or Absolute or Difference or Range or Baggage or Tolerance)return VerifySet(SetShape(f,v),s);
        if(f is Graph or Distance or ToleranceModel)return VerifyModel(f,v,s);
        if(f==Band)
        {
            var m=Regex.Match(s.Replace("<=","≤"),@"^([^≤]+)≤\|x-(.+)\|≤([^≤]+)$",RegexOptions.CultureInvariant);
            return m.Success&&EqualQ(m.Groups[1].Value,Q.Of(v.B))&&EqualQ(m.Groups[2].Value,Q.Of(v.A))&&EqualQ(m.Groups[3].Value,Q.Of(v.B+v.C));
        }
        if(f==Formula)
        {
            var a=s.Split(',');return a.Length==3&&EqualQ(a[0],Q.Of(20+v.A,10))&&EqualQ(a[1],Q.Of(10*v.B))&&EqualQ(a[2],Q.Of(v.C));
        }
        if(f==Fee)return EqualQ(s,Q.Of(BaggageParts(v).Fee1));
        if(f==Angle)return s==">,>";
        return v.M switch {0 or 1=>s is "خطأ" or "خاطئة",2 or 3=>s is "صحيح" or "صحيحة",_=>s.ToUpperInvariant()=="B"};
    }
}
