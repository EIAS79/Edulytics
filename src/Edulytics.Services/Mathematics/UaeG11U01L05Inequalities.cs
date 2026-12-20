using System.Globalization;
using System.Text.RegularExpressions;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// Bounded Arabic source shapes; extension of the shared exact question engine.
// T2 4-5 physical 46–52, G1 1-5 physical 55–61.
internal static class UaeG11U01L05Inequalities
{
    internal const string Prefix="uae.g11.unified.u01.l05.";
    internal const string Affine=Prefix+"affine_interval";
    internal const string Graph=Prefix+"number_line_solution";
    internal const string Word=Prefix+"verbal_interval";
    internal const string WordModel=Prefix+"verbal_model";
    internal const string Context=Prefix+"context_boundary";
    internal const string Model=Prefix+"context_model";
    internal const string Points=Prefix+"point_truth_table";
    internal const string Ratio=Prefix+"ratio_bounds";
    internal const string Triangle=Prefix+"triangle_bound";
    internal const string Truth=Prefix+"truth_classification";
    internal sealed record Item(string Family,string Prompt,string Solution,AssessmentItemType ItemType,IReadOnlyDictionary<string,int> Parameters);
    private readonly record struct P(int M,int A,int B,int C,int D,int E,int G,int Op);
    // Lx+K relation Rx+S is obtained by clearing denominators positively.
    private readonly record struct Linear(long L,long K,long R,long S,int Op,string Text);
    private readonly record struct Scenario(Linear Shape,string Prompt,string ModelPrompt,string ModelAnswer,bool Integer);
    internal static bool Supports(string? f)=>f is Affine or Graph or Word or WordModel or Context or Model or Points or Ratio or Triangle or Truth;
    private static int Modes(string f)=>f switch {Affine or Graph=>28,Word or WordModel=>6,Context or Model=>9,Points=>2,Ratio=>1,Triangle=>1,Truth=>4,_=>0};
    private static bool Read(string f,IReadOnlyDictionary<string,int>? p,out P v)
    {
        v=default;
        if(!Supports(f)||p is null||p.Count!=8||!p.TryGetValue("mode",out int m)
            ||!p.TryGetValue("a",out int a)||!p.TryGetValue("b",out int b)
            ||!p.TryGetValue("c",out int c)||!p.TryGetValue("d",out int d)
            ||!p.TryGetValue("e",out int e)||!p.TryGetValue("g",out int g)
            ||!p.TryGetValue("op",out int op))return false;
        if(m<0||m>=Modes(f)||op<0||op>3||new[]{a,b,c,d,e,g}.Any(n=>n<2||n>9))return false;
        v=new(m,a,b,c,d,e,g,op);return true;
    }
    private static string Rel(int r)=>r switch {0=>"<",1=>"≤",2=>">",_=>"≥"};
    private static int Reverse(int r)=>r switch {0=>2,1=>3,2=>0,_=>1};
    private static bool Holds(long difference,int r)=>r switch {0=>difference<0,1=>difference<=0,2=>difference>0,_=>difference>=0};
    private static bool Inclusive(int r)=>r is 1 or 3;
    private static bool Right(int r)=>r is 2 or 3;
    private static string Sign(int n)=>n<0?FormattableString.Invariant($"−{-n}"):FormattableString.Invariant($"+{n}");
    private static Linear Shape(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;string r=Rel(o);
        return m switch {
            0=>new(1,-b,0,c,o,$"x−{b} {r} {c}"),
            1=>new(-1,b,0,-c,o,$"{b}−x {r} −{c}"),
            2=>new(a,0,0,-c,o,$"{a}x {r} −{c}"),
            3=>new(-a,0,0,b*c,o,$"−{a}x {r} {b*c}"),
            4=>new(-1,0,0,-a*b,o,$"−x/{a} {r} −{b}"),
            5=>new(1,-a*b,0,-c*a,o,$"x/{a}−{b} {r} −{c}"),
            6=>new(a,-b,0,c,o,$"{a}x−{b} {r} {c}"),
            7=>new(-a,-b,0,-c,o,$"−{a}x−{b} {r} −{c}"),
            8=>new(0,-c,a*b,-a*d,o,$"−{c} {r} {a}({b}x−{d})"),
            9=>new(-a*b,a*c,d*e,d*g,o,$"−{a}({b}x−{c}) {r} {d}({e}x+{g})"),
            10=>new(a*e,0,-b,c,o,$"{a}x {r} (−{b}x+{c})/{e}"),
            11=>new(a*e,-b*e,(a+1)*d,c*d,o,$"({a}x−{b})/{d} {r} ({a+1}x+{c})/{e}"),
            12=>new(10*a+b,-c,0,10*d,o,FormattableString.Invariant($"{a}.{b}x−0.{c} {r} {d}.0")),
            13=>new(a,b,a,c,o,$"{a}x+{b} {r} {a}x+{c}"),
            14=>new(10*a,-10*b-g*e,0,c*e,o,$"({a}x−{b})/0.{e}−{g} {r} {c}"),
            15=>new(a*e,0,b,-c,o,$"{a}x {r} (−{b}x+{c})/(−{e})"),
            16=>new(a,-b,e,c,o,$"{a}x−{b} {r} {e}x+{c}"),
            17=>new(e,0,1,b,o,$"x {r} (x+{b})/{e}"),
            18=>new(a,-b,e,e*c,o,$"({a}x−{b})/{e} {r} x+{c}"),
            19=>new(-a*e,0,-1,c,o,$"−{a}x {r} ({c}−x)/{e}"),
            20=>new(1,a*b,c,-a*d,o,$"x/{a}+{b} {r} {c}x/{a}−{d}"),
            21=>new(a,b+e*d,0,g*d,o,$"({a}x+{b})/{d}+{e} {r} {g}"),
            22=>new(-a,-b-e*g,0,-e*c,o,$"({a}x+{b})/(−{e})−{g} {r} −{c}"),
            23=>new(a*b,-a*c,d*e,d*g,o,$"−{a}(−{b}x+{c}) {r} {d}({e}x+{g})"),
            24=>new(-(10*a+b),0,0,(g%2==0?-1:1)*(10*c+d),o,$"−{a}.{b}x {r} {(g%2==0?"−":"")}{c}.{d}"),
            25=>new(-a*b,-a*c,0,-d,o,$"−{a}({b}x+{c}) {r} −{d}"),
            26=>new(-a*e,0,-b,c,o,$"−{a}x {r} (−{b}x+{c})/{e}"),
            _=>new(-a*e,0,b,c,o,$"−{a}x {r} ({b}x+{c})/{e}")
        };
    }
    private static Linear WordShape(P p)
    {
        var(m,a,b,c,d,e,g,o)=p; string w=o switch {0=>"أقل من",1=>"لا يزيد على",2=>"أكبر من",_=>"لا يقل عن"};
        return m switch {
            0=>new(a,-b,0,c,o,$"الفرق بين {a} أمثال عدد و{b} {w} {c}."),
            1=>new(a,0,0,-b*c,o,$"حاصل قسمة {a} أمثال عدد على {b} {w} −{c}."),
            2=>new(a,-b,1,0,o,$"الفرق بين {a} أمثال عدد و{b} {w} العدد نفسه."),
            3=>new(1,b,0,-a*c,o,$"مجموع عدد و{b} مقسومًا على {a} {w} −{c}."),
            4=>new(a*d,b*d,(a+1)*e,c*e,o,$"حاصل قسمة مجموع {a} أمثال عدد و{b} على {e} {w} حاصل قسمة مجموع {a+1} أمثال العدد و{c} على {d}."),
            _=>new(1,b*a,c*a,-d*a,o,$"مجموع حاصل قسمة عدد على {a} و{b} {w} الفرق بين {c} أمثال العدد و{d}.")
        };
    }
    private static Scenario ContextShape(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;
        return m switch {
            0=>new(new(b,10*a,0,10*a+b*c+d,1,""),$"حمولة قصوى {10*a+b*c+d} kg، معدات {10*a} kg، وزن الصندوق {b} kg. ما أكبر عدد صحيح غير سالب من الصناديق؟",$"اكتب نموذج الحمولة بصيغة F+Bn≤C، وأدخل F,B,C بالترتيب.",$"{10*a},{b},{10*a+b*c+d}",true),
            1=>new(new(25,75*(70+2*a),0,100*(71+2*a),3,""),FormattableString.Invariant($"درجة الجزء الأول {(70+2*a)/10m:0.0} من 10 ووزنه 75%، ووزن الجزء الثاني 25%. ما أقل درجة للجزء الثاني للحصول على متوسط لا يقل عن {(71+2*a)/10m:0.0}؟"),"اكتب معاملات نموذج متوسط الدرجات بعد ضرب الدرجات في عشرة: A+B(10x)≥C؛ أدخل A,B,C.",$"{75*(70+2*a)},25,{100*(71+2*a)}",false),
            2=>new(new(60*a,-a*(10*b+5*d),0,60*a*c,3,""),$"سرعة السير {a} km/h، وتوقف {10*b} دقيقة للاستراحة و{5*d} دقيقة للتصوير. ما أقل زمن إجمالي بالساعات لقطع {a*c} km؟","اكتب النموذج بعد ضرب الطرفين في 60 والتوزيع بصيغة Ax+B≥C؛ أدخل A,B,C.",$"{60*a},{-a*(10*b+5*d)},{60*a*c}",false),
            3=>new(new(b,10*a,0,10*a+b*c+d,3,""),$"دخل ثابت {10*a} درهمًا وعمولة {b} دراهم لكل عقد. ما أقل عدد صحيح من العقود لبلوغ {10*a+b*c+d} درهمًا؟","اكتب نموذج الدخل بصيغة F+Bn≥C؛ أدخل F,B,C.",$"{10*a},{b},{10*a+b*c+d}",true),
            4=>new(new(b,100*a,b-1,100*(a+c),2,""),FormattableString.Invariant($"عرض A: {10*a} دراهم و{b/10m:0.0} لكل km؛ عرض B: {10*(a+c)} دراهم و{(b-1)/10m:0.0} لكل km. متى يكون B أرخص؟ اكتب متباينة في x."),"بعد ضرب الأسعار في 10، اكتب Ax+B>Cx+D؛ أدخل A,B,C,D.",$"{b},{100*a},{b-1},{100*(a+c)}",false),
            5=>new(new(4,2*(b+c),8,0,3,""),$"مربع ضلعه x>0، مستطيل بعداه x+{b} وx+{c}. محيط المستطيل لا يقل عن ضعف محيط المربع. ما أكبر طول للضلع x؟","اكتب النموذج بعد التوزيع Ax+B≥Cx؛ أدخل A,B,C.",$"4,{2*(b+c)},8",false),
            6=>new(new(3,3*a,0,3*a+c,3,""),$"المسافة اليومية الآن {a} km. يريد عداء بلوغ مسافة سباق {3*a+c} km بثلاثة أمثال مسافته اليومية. ما أقل زيادة يومية؟","اكتب النموذج بعد التوزيع Ax+B≥C؛ أدخل A,B,C.",$"3,{3*a},{3*a+c}",false),
            7=>new(new(b,100*a,0,100*a+10*c,0,""),FormattableString.Invariant($"اشتراك {10*a} درهمًا، و{b/10m:0.0} درهم لكل دقيقة إضافية. ما أكبر عدد صحيح غير سالب من الدقائق إذا بقيت التكلفة أقل من {10*a+c} درهمًا؟"),"اضرب الأسعار في 10 واكتب F+Bn<C؛ أدخل F,B,C.",$"{100*a},{b},{100*a+10*c}",true),
            _=>new(new(b,100*a,0,100*(a+c),3,""),FormattableString.Invariant($"دخل ثابت {a} دراهم و{b/100m:0.00} درهم لكل عملية. ما أقل عدد صحيح من العمليات لبلوغ {a+c} دراهم؟"),"اضرب الأسعار في 100 واكتب F+Bn≥C؛ أدخل F,B,C.",$"{100*a},{b},{100*(a+c)}",true)
        };
    }
    private static string WordModelAnswer(P p)
    {
        var z=WordShape(p);
        return $"{z.L},{z.K},{z.R},{z.S},{Rel(z.Op)}";
    }
    private static string Interval(Linear z)
    {
        long a=z.L-z.R,b=z.S-z.K;
        if(a==0)return Holds(-b,z.Op)?"جميع الأعداد الحقيقية":"لا حل";
        return $"x {Rel(a<0?Reverse(z.Op):z.Op)} {Frac(b,a)}";
    }
    private static string GraphAnswer(Linear z)
    {
        long a=z.L-z.R;
        if(a==0)return Interval(z);
        int op=a<0?Reverse(z.Op):z.Op;
        return $"{Interval(z)};{(Inclusive(op)?"مغلقة":"مفتوحة")};{(Right(op)?"يمين":"يسار")}";
    }
    private static bool VerifyInterval(Linear z,string s)
    {
        // Independent verification of the full ray: original equality at the
        // proposed boundary, original truth at that point and on BOTH sides.
        long slope=z.L-z.R;
        if(slope==0)
            return Holds(z.K-z.S,z.Op)
                ?s is "جميعالأعدادالحقيقية" or "R" or "ℝ"
                :s is "لاحل" or "لايوجدحل" or "∅" or "{}";
        var m=Regex.Match(s,@"^x(<=|>=|≤|≥|<|>)(.+)$",RegexOptions.CultureInvariant);
        if(!m.Success||!Rational(m.Groups[2].Value,out long n,out long d))return false;
        if(d<0){d=-d;n=-n;}
        int op=m.Groups[1].Value switch {"<"=>0,"≤" or "<="=>1,">"=>2,_=>3};
        long At(long num)=>z.L*num+z.K*d-z.R*num-z.S*d;
        return At(n)==0 && Holds(At(n),z.Op)==Inclusive(op) &&
            Holds(At(n-d),z.Op)==!Right(op) && Holds(At(n+d),z.Op)==Right(op);
    }
    private static bool VerifyGraph(Linear z,string s)
    {
        if(z.L==z.R)return VerifyInterval(z,s);
        var parts=s.Split(';');if(parts.Length!=3||!VerifyInterval(z,parts[0]))return false;
        var m=Regex.Match(parts[0],@"^x(<=|>=|≤|≥|<|>)",RegexOptions.CultureInvariant);
        if(!m.Success)return false;
        string op=m.Groups[1].Value;
        return parts[1]==(op is "≤" or "≥" or "<=" or ">="?"مغلقة":"مفتوحة") &&
            parts[2]==(op is ">" or "≥" or ">="?"يمين":"يسار");
    }
    private static string ContextAnswer(P p)
    {
        var z=ContextShape(p);long n=z.Shape.S-z.Shape.K,d=z.Shape.L-z.Shape.R;
        if(p.M==4)return Interval(z.Shape);
        if(p.M==1)d*=10; // x is the actual grade, not its scaled integer.
        if(!z.Integer)return Frac(n,d);
        long q=n/d;
        return (z.Shape.Op switch {0=>(n+d-1)/d-1,1=>q,2=>q+1,_=>(n+d-1)/d}).ToString(CultureInfo.InvariantCulture);
    }
    private static bool VerifyContext(P p,string s)
    {
        var z=ContextShape(p);if(p.M==4)return VerifyInterval(z.Shape,s);
        if(!Rational(s,out long n,out long d))return false;
        if(d<0){n=-n;d=-d;}
        if(n<0)return false;
        long Delta(long num,long den)=> (z.Shape.L-z.Shape.R)*num*(p.M==1?10:1)+(z.Shape.K-z.Shape.S)*den;
        if(!z.Integer)return Delta(n,d)==0 && (p.M!=1||n<=10*d);
        if(n%d!=0)return false;
        long v=n/d;
        return Holds(Delta(v,1),z.Shape.Op) &&
            (Right(z.Shape.Op)?(v==0||!Holds(Delta(v-1,1),z.Shape.Op)):!Holds(Delta(v+1,1),z.Shape.Op));
    }
    private static (int X,int Y)[] PointSet(P p)
    {
        int a=p.A,b=p.B;
        return [(0,b),(2,b-a-1),(-2,b+a+1),(4,b-2*a),(0,b-2)];
    }
    private static string PointAnswer(P p)
    {
        return string.Join(",",PointSet(p).Select(q=>Holds(2L*q.Y+(long)p.A*q.X-2L*p.B,p.M==0?3:2)?"T":"F"));
    }
    private static string RatioAnswer(P p)
    {
        // -a<x<b and 1/c<y<d: sharp open quotient endpoints.
        return $"{-p.A*p.C},{p.B*p.C},{(p.B-p.A)*p.C}";
    }
    private static (long N,long D) TriangleEndpoint(P p)
    {
        long n=p.D-p.B;
        return n>0?(n,2L*p.A-1):n<0?(-n,2L*p.C-1):(0,1);
    }
    private static Linear TriangleShape(P p)
    {
        var q=TriangleEndpoint(p);return new(q.D,0,0,q.N,2,"");
    }
    private static string TruthAnswer(P p)=>p.M switch {0=>"دائمًا",1=>"أحيانًا",2=>"أبدًا",_=>"دائمًا"};
    private static string TruthPrompt(P p)=>p.M switch {
        0=>$"إذا كان t<−{p.A}، فإن −{p.B}|t|<−{p.B}t. هل هذا دائمًا أم أحيانًا أم أبدًا؟",
        1=>$"إذا كان t عددًا حقيقيًا، فإن −{p.A}|t|<−{p.A}t. هل هذا دائمًا أم أحيانًا أم أبدًا؟",
        2=>$"إذا كان t<−{p.C}، فإن −{p.D}|t|>−{p.D}t. هل هذا دائمًا أم أحيانًا أم أبدًا؟",
        _=>$"إذا كان a<b، فإن −{p.E}a+{p.G}>−{p.E}b+{p.G}. هل هذا دائمًا أم أحيانًا أم أبدًا؟"
    };
    internal static Item Build(string f,Random random)
    {
        if(!Supports(f))throw new InvalidOperationException("Unknown G11 inequality family");
        var p=new Dictionary<string,int>{{"mode",random.Next(Modes(f))},{"a",random.Next(2,10)},{"b",random.Next(2,10)},{"c",random.Next(2,10)},{"d",random.Next(2,10)},{"e",random.Next(2,10)},{"g",random.Next(2,10)},{"op",random.Next(4)}};
        if(!Read(f,p,out P v))throw new InvalidOperationException("Invalid G11 inequality parameters");
        var z=ContextShape(v);
        string prompt=f switch {
            Affine=>"حل المتباينة "+Shape(v).Text+". اكتب متباينة الحل في x أو جميع الأعداد الحقيقية أو لا حل.",
            Graph=>"حل "+Shape(v).Text+". اكتب متباينة الحل؛ مفتوحة أو مغلقة؛ يمين أو يسار. إذا اختفى المتغير اكتب جميع الأعداد الحقيقية أو لا حل.",
            Word=>"اكتب متباينة وحلها، ثم أدخل متباينة الحل في x: "+WordShape(v).Text,
            WordModel=>"حوّل العبارة إلى Ax+B مقارنة Cx+D، بعد ضرب الطرفين في حاصل ضرب المقامات الموجبة إن وجدت، دون نقل الحدود. أدخل A,B,C,D ثم الرمز، مفصولة بفواصل: "+WordShape(v).Text,
            Context=>z.Prompt,
            Model=>z.Prompt+" "+z.ModelPrompt,
            Points=>$"صنّف النقاط بالترتيب بالنسبة إلى y {Rel(v.M==0?3:2)} −{v.A}x/2+{v.B}: "+string.Join("، ",PointSet(v).Select(q=>$"({q.X},{q.Y})"))+". اكتب T للصواب وF للخطأ، مفصولة بفواصل.",
            Ratio=>$"إذا −{v.A}<x<{v.B} و1/{v.C}<y<{v.D}، أوجد الحد الأدنى غير المشمول والأعلى غير المشمول للنسبة x/y ثم مجموعهما، مفصولة بفواصل.",
            Triangle=>$"أضلاع مثلث هي {v.A}x+{v.B}، {v.C}x+{v.D}، {v.A+v.C-1}x. أوجد مجال x الذي يحقق مثلثًا غير منعدم. اكتب متباينة في x.",
            _=>TruthPrompt(v)
        };
        return new(f,prompt,"حدد المتغير والقيد، ثم استخدم خواص المتباينات. اعكس الرمز عند الضرب أو القسمة في سالب؛ تحقق من الحد والقيم على جانبيه ومن مجال المسألة.",AssessmentItemType.ShortAnswer,p);
    }
    internal static string Solve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!Read(f,p,out P v))throw new InvalidOperationException("Invalid G11 inequality parameters");
        return f switch {Affine=>Interval(Shape(v)),Graph=>GraphAnswer(Shape(v)),Word=>Interval(WordShape(v)),WordModel=>WordModelAnswer(v),Context=>ContextAnswer(v),Model=>ContextShape(v).ModelAnswer,Points=>PointAnswer(v),Ratio=>RatioAnswer(v),Triangle=>Interval(TriangleShape(v)),_=>TruthAnswer(v)};
    }
    internal static bool Verify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!Read(f,p,out P v)||string.IsNullOrWhiteSpace(raw)||raw.Length>256)return false;
        string s=Normalize(raw);
        if(f==Affine||f==Word)return VerifyInterval(f==Affine?Shape(v):WordShape(v),s);
        if(f==Graph)return VerifyGraph(Shape(v),s);
        if(f==WordModel)
        {
            var vals=s.Split(',');if(vals.Length!=5)return false;
            var z=WordShape(v);long[] expected=[z.L,z.K,z.R,z.S];
            for(int i=0;i<4;i++)if(!Rational(vals[i],out long n,out long d)||n!=expected[i]*d)return false;
            string op=vals[4].Replace("<=","≤").Replace(">=","≥");
            return op==Rel(z.Op);
        }
        if(f==Context)return VerifyContext(v,s);
        if(f==Triangle)
        {
            if(!VerifyInterval(TriangleShape(v),s))return false;
            // Directly verify side positivity and triangle conditions either side of the endpoint.
            var(n,d)=TriangleEndpoint(v);
            bool Valid(long x,long y)
            {
                long a=v.A*x+v.B*y,b=v.C*x+v.D*y,c=(v.A+v.C-1)*x;
                return a>0&&b>0&&c>0&&a+b>c&&a+c>b&&b+c>a;
            }
            return !Valid(n,d)&&Valid(n+d,d)&&!Valid(n-d,d);
        }
        if(f==Points)
        {
            var a=s.ToUpperInvariant().Split(',');var q=PointSet(v);
            if(a.Length!=q.Length)return false;
            for(int i=0;i<q.Length;i++)
            {
                bool truth=Holds(2L*q[i].Y+(long)v.A*q[i].X-2L*v.B,v.M==0?3:2);
                if(a[i]!=(truth?"T":"F"))return false;
            }
            return true;
        }
        if(f==Ratio)
        {
            var vals=s.Split(',');if(vals.Length!=3)return false;
            long[] expected=[-v.A*v.C,v.B*v.C,(v.B-v.A)*v.C];
            for(int i=0;i<3;i++)if(!Rational(vals[i],out long n,out long d)||n!=expected[i]*d)return false;
            return true;
        }
        if(f==Model)
        {
            var vals=s.Split(',');var expected=ContextShape(v).ModelAnswer.Split(',');
            if(vals.Length!=expected.Length)return false;
            for(int i=0;i<vals.Length;i++)if(!Rational(vals[i],out long n,out long d)||n!=long.Parse(expected[i],CultureInfo.InvariantCulture)*d)return false;
            return true;
        }
        return v.M switch {0 or 3=>s is "دائمًا" or "دائما",1=>s is "أحيانًا" or "أحيانا" or "احيانا",_=>s is "أبدًا" or "أبدا" or "ابدا" or "غيرصحيحةمطلقا"};
    }
}
