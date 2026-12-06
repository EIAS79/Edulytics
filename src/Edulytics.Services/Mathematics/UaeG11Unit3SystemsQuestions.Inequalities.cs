using System.Globalization;
using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// G11-018 extension of the existing unit 03 practice engine, not a separate
// engine. All free graph drawing and modelling remain teacher-reviewed.
internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string IP="uae.g11.unified.u03.l02.";
    private const string IM=IP+"linear_membership", IV=IP+"region_vertices",
        IC=IP+"region_classification", IX=IP+"mixed_membership", IL=IP+"lattice_count",
        IA=IP+"polygon_area", IE=IP+"context_extrema";
    private sealed record IParams(int A,int B,int M,int K,int C,int D,int Mode,int Flags,int X,int Y,int U,int V);
    private sealed record Half(int A,int B,int C,bool Strict);
    private sealed record Pt(long X,long Y,long Den);
    private static bool InequalitySupports(string? f)=>f is IM or IV or IC or IX or IL or IA or IE;
    private static bool ReadI(IReadOnlyDictionary<string,int> p,out IParams z)
    {
        z=new(0,0,1,1,8,2,0,0,0,0,1,1);
        string[] names=["a","b","m","k","c","d","mode","flags","x","y","u","v"];
        if(p.Count!=names.Length||names.Any(n=>!p.ContainsKey(n)))return false;
        z=new(p["a"],p["b"],p["m"],p["k"],p["c"],p["d"],p["mode"],p["flags"],p["x"],p["y"],p["u"],p["v"]);
        return z.A is >=-3 and <=3 && z.B is >=-3 and <=3 &&
            z.M is >=1 and <=4 && z.K is >=1 and <=4 &&
            z.C is >=8 and <=36 && z.D is >=1 and <=12 && z.M*z.D<z.C &&
            z.Mode is >=0 and <=5 && z.Flags is >=0 and <=7 &&
            z.X is >=-24 and <=72 && z.Y is >=-12 and <=48 &&
            z.U is >=1 and <=9 && z.V is >=1 and <=9;
    }
    private static bool Cut(IParams z)=>z.Mode%2==1;
    private static bool Bit(IParams z,int n)=>(z.Flags&(1<<n))!=0;
    private static Half[] Halves(IParams z,bool close=false)
    {
        var list=new List<Half>{
            new(-1,0,-z.A,!close&&Bit(z,0)),
            new(0,-1,-z.B,false),
            new(z.M,z.K,z.C+z.M*z.A+z.K*z.B,!close&&Bit(z,1))
        };
        if(Cut(z))list.Add(new(1,0,z.A+z.D,!close&&Bit(z,2)));
        return list.ToArray();
    }
    private static string Symbol(bool strict)=>strict?"<":"≤";
    private static string HText(Half h)=>$"({h.A})x+({h.B})y{Symbol(h.Strict)}{h.C}";
    private static string HText(IParams z)=>string.Join("، ",Halves(z).Select(HText));
    private static bool Holds(Half h,Pt p)
    {
        BigInteger lhs=(BigInteger)h.A*p.X+(BigInteger)h.B*p.Y, rhs=(BigInteger)h.C*p.Den;
        return h.Strict?lhs<rhs:lhs<=rhs;
    }
    private static int IsMember(IEnumerable<Half> hs,Pt p)=>hs.All(h=>Holds(h,p))?1:0;
    private static Pt[] FormulaVertices(IParams z)
    {
        Pt bottomLeft=new(z.A,z.B,1), topLeft=new((long)z.A*z.K,(long)z.B*z.K+z.C,z.K);
        if(!Cut(z))return [bottomLeft,new((long)z.A*z.M+z.C,(long)z.B*z.M,z.M),topLeft];
        return [bottomLeft,new(z.A+z.D,z.B,1),new((long)(z.A+z.D)*z.K,(long)z.B*z.K+z.C-z.M*z.D,z.K),topLeft];
    }
    private static string VertexResponse(IParams z)=>string.Join(";",FormulaVertices(z).Select(p=>
        N(p.X,p.Den)+","+N(p.Y,p.Den)+","+IsMember(Halves(z),p)));
    private static int FloorDiv(int n,int d)=>n>=0?n/d:-((-n+d-1)/d);
    private static int LatticeFormula(IParams z)
    {
        int n=0, xmax=Cut(z)?z.D:z.C/z.M;
        for(int i=0;i<=xmax;i++)
        {
            if(i==0&&Bit(z,0)||Cut(z)&&i==z.D&&Bit(z,2))continue;
            int rem=z.C-z.M*i-(Bit(z,1)?1:0);
            if(rem>=0)n+=rem/z.K+1;
        }
        return n;
    }
    // Source area problem uses four nonparallel sides as well as triangles
    // and trapezoids. Positive anisotropic scaling preserves convexity.
    private static bool Irregular(IParams z)=>z.Mode%3==2;
    private static Half[] AreaHalves(IParams z)
    {
        if(!Irregular(z))return Halves(z,true);
        Half H(int a,int b,int c)=>new(a,b,c+a*z.A+b*z.B,false);
        return [H(-2*z.K,-z.M,4*z.M*z.K),H(z.K,-z.M,4*z.M*z.K),
            H(4*z.K,3*z.M,23*z.M*z.K),H(-5*z.K,4*z.M,10*z.M*z.K)];
    }
    private static (long Numerator,long Denominator) AreaFormula(IParams z)=>Irregular(z)
        ? (61L*z.M*z.K,2)
        : Cut(z)?((long)z.D*(2*z.C-z.M*z.D),2L*z.K)
        : ((long)z.C*z.C,2L*z.M*z.K);
    private static int MembershipFormula(IParams z)
    {
        long dx=z.X-2L*z.A,dy=2L*(z.Y-z.B);
        if(dx<0||dy<0||dx==0&&Bit(z,0))return 0;
        long cost=z.M*dx+z.K*dy,cap=2L*z.C;
        if(cost>cap||cost==cap&&Bit(z,1))return 0;
        if(Cut(z)&&(dx>2L*z.D||dx==2L*z.D&&Bit(z,2)))return 0;
        return 1;
    }
    private static string ClassPrompt(IParams z)
    {
        if(z.Mode==4)return Bit(z,0)?$"y≥|x−({z.A})|+({z.B})، y≤⌊x⌋+({z.B-z.A-1})":$"y≥|x−({z.A})|+({z.B})، y≤−|x−({z.A})|+({z.B})";
        if(z.Mode==5)return HText(z);
        int delta=z.Mode==0?-z.D:z.Mode==1?0:z.D;
        int n=z.Mode==3?-z.M:z.M;
        return $"y≥({z.M})x+({z.B})، y{Symbol(Bit(z,1))}({n})x+({z.B+delta})";
    }
    // 0 empty; 1 a line; 2 unbounded area; 3 one point; 4 bounded area.
    private static int ClassFormula(IParams z)=>z.Mode switch
    {
        0=>0,1=>Bit(z,1)?0:1,2 or 3=>2,4=>Bit(z,0)?0:3,5=>4,_=>throw new InvalidOperationException()
    };
    private static string MixedPrompt(IParams z)
    {
        string p=$"({N(z.X,2)},{z.Y})";
        string a=Bit(z,0)?"<":"≤", b=Bit(z,1)?">":"≥";
        string first=z.Mode%3==0?$"y{b}|({z.M})x+({z.A})|+({z.B})":
            z.Mode%3==1?$"|y|{b}x+({z.A})":$"y{a}|x−({z.A})|+({z.B})";
        string second=z.Mode%2==0?$"y{a}⌊x⌋+({z.D})":$"y{a}({z.K})x+({z.C/4})";
        return $"عند النقطة {p} اختبر {first}، {second}. اكتب 1 أو 0 لكل قيد بالترتيب ثم 1 أو 0 لعضوية النقطة في النظام كله.";
    }
    private static int[] MixedFormula(IParams z)
    {
        decimal x=z.X/2m,y=z.Y;
        decimal a=z.Mode%3==0?y-Math.Abs(z.M*x+z.A)-z.B:
            z.Mode%3==1?Math.Abs(y)-x-z.A:Math.Abs(x-z.A)+z.B-y;
        bool first=z.Mode%3==2?(Bit(z,0)?a>0:a>=0):(Bit(z,1)?a>0:a>=0);
        decimal b=(z.Mode%2==0?Math.Floor(x)+z.D:z.K*x+z.C/4)-y;
        bool second=Bit(z,0)?b>0:b>=0;
        return [first?1:0,second?1:0,first&&second?1:0];
    }
    private static bool Investment(IParams z)=>z.Mode%3==2;
    private static string ContextPrompt(IParams z)
    {
        if(Investment(z))
        {
            int total=1000*(z.C+4), low=z.M, high=z.M+z.K, need=(total/100)*low+10*z.D;
            return $"يوزع مستثمر {total} درهمًا بين صندوق عائده {low}% وصندوق عائده {high}%. يريد عائدًا لا يقل عن {need} درهمًا. أوجد أقل مبلغ دقيق في الصندوق الأعلى عائدًا. افترض إمكان استثمار أجزاء الدرهم.";
        }
        int min=10*z.D, cap=3*(min+10*z.K), r1=z.U+10,r2=z.V+10;
        return $"يستعمل مشترك x دقيقة نهارًا وy دقيقة ليلًا. x+y≤{cap}، x≥2y، y≥{min}. سعر الدقيقة نهارًا {r1} فلسًا وليلًا {r2} فلسًا. اكتب أقل فاتورة وأكبر فاتورة بالفلس مفصولتين بفاصلة، بعد تحديد الرؤوس.";
    }
    private static string ContextFormula(IParams z)
    {
        if(Investment(z))return N(1000L*z.D,z.K);
        long min=10L*z.D,cap=3*(min+10*z.K),u=z.U+10,v=z.V+10;
        long lo=(2*u+v)*min,hi=Math.Max(u*(cap-min)+v*min,(2*u+v)*(cap/3));
        return N(lo)+","+N(hi);
    }
    private static Item BuildInequality(string f,Random random)
    {
        int a=random.Next(-3,4),b=random.Next(-3,4),m=random.Next(1,5),k=random.Next(1,5),
            c=random.Next(8,37),d=random.Next(1,Math.Min(12,(c-1)/m)+1),
            mode=random.Next(6),flags=random.Next(8),x=random.Next(-24,73),y=random.Next(-12,49),
            u=random.Next(1,10),v=random.Next(1,10);
        if(f==IA)flags=0;
        if(f==IM&&mode%3==0){x=2*a;y=b;}
        if(f==IX){x=random.Next(-15,16);y=random.Next(-7,15);}
        var p=new Dictionary<string,int>{{"a",a},{"b",b},{"m",m},{"k",k},{"c",c},{"d",d},
            {"mode",mode},{"flags",flags},{"x",x},{"y",y},{"u",u},{"v",v}};
        if(!ReadI(p,out var z))throw new InvalidOperationException("Invalid bounded inequality parameters.");
        string prompt=f switch
        {
            IM=>$"مثّل النظام {HText(z)}. هل النقطة ({N(x,2)},{y}) حل؟ أدخل 1 إذا تحققت جميع القيود أو 0 خلاف ذلك.",
            IV=>$"أوجد رؤوس إغلاق منطقة النظام {HText(z)}. اكتب x,y,شمول لكل رأس؛ 1 للمشمول و0 للمستبعد. افصل الرؤوس بفاصلة منقوطة؛ يقبل أي ترتيب للرؤوس.",
            IC=>$"صنّف منطقة النظام {ClassPrompt(z)}. أدخل 0 للخلو، 1 لمستقيم فقط، 2 لمنطقة غير محدودة ذات مساحة، 3 لنقطة واحدة، 4 لمنطقة محدودة ذات مساحة. برر مع المعلم.",
            IX=>MixedPrompt(z),
            IL=>$"احسب عدد الأزواج ذات الإحداثيات الصحيحة التي تحقق النظام {HText(z)}. لا تحسب نقاط الحدود الصارمة.",
            IA=>$"أوجد مساحة المضلع المغلق الذي يحدده النظام {string.Join("، ",AreaHalves(z).Select(HText))}. اكتب المساحة الدقيقة؛ اشرح استخراج الرؤوس للمعلم.",
            IE=>ContextPrompt(z),
            _=>throw new InvalidOperationException()
        };
        return new(f,prompt,"تحقق من كل قيد في صيغته الأصلية، وميّز الحدود الصارمة. احسب التقاطعات جبريًا؛ فسّر الرسم والنموذج مع المعلم.",AssessmentItemType.ShortAnswer,p);
    }
    private static string SolveInequality(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!ReadI(p,out var z)||f==IA&&z.Flags!=0)throw new InvalidOperationException("Invalid inequality parameters.");
        var area=AreaFormula(z);
        return f switch
        {
            IM=>N(MembershipFormula(z)),
            IV=>VertexResponse(z),
            IC=>N(ClassFormula(z)),
            IX=>string.Join(",",MixedFormula(z)),
            IL=>N(LatticeFormula(z)),
            IA=>N(area.Numerator,area.Denominator),
            IE=>ContextFormula(z),
            _=>throw new InvalidOperationException()
        };
    }
    private static bool SamePoint(Pt a,Pt b)=>(BigInteger)a.X*b.Den==(BigInteger)b.X*a.Den&&
        (BigInteger)a.Y*b.Den==(BigInteger)b.Y*a.Den;
    private static bool ParsePoint(string x,string y,out Pt p)
    {
        p=new(0,0,1);
        if(!Rational(x,out long xn,out long xd)||!Rational(y,out long yn,out long yd))return false;
        if(xd<0){xn=-xn;xd=-xd;}if(yd<0){yn=-yn;yd=-yd;}
        p=new(xn*yd,yn*xd,xd*yd);return true;
    }
    // Independent vertex verification: exact active, nonparallel lines and
    // all weak inequalities, unique vertices and the original strictness.
    private static bool VerifyVertices(IParams z,string s)
    {
        var lines=Halves(z,true);
        var supplied=s.Split(';');if(supplied.Length!=(Cut(z)?4:3))return false;
        var seen=new List<Pt>();
        foreach(string row in supplied)
        {
            string[] q=row.Split(',');
            if(q.Length!=3||!ParsePoint(q[0],q[1],out var p)||seen.Any(x=>SamePoint(x,p))||
                lines.Any(h=>!Holds(h,p)))return false;
            var active=lines.Where(h=>(BigInteger)h.A*p.X+(BigInteger)h.B*p.Y==(BigInteger)h.C*p.Den).ToArray();
            if(!active.Any(a=>active.Any(b=>a.A*b.B!=a.B*b.A)))return false;
            if(!Eq(q[2],IsMember(Halves(z),p)))return false;
            seen.Add(p);
        }
        return true;
    }
    private static Pt[] EnumerateIntersections(Half[] lines)
    {
        var pts=new List<Pt>();
        for(int i=0;i<lines.Length;i++)for(int j=i+1;j<lines.Length;j++)
        {
            var a=lines[i];var b=lines[j];long d=(long)a.A*b.B-(long)a.B*b.A;
            if(d==0)continue;
            long x=(long)a.C*b.B-(long)a.B*b.C,y=(long)a.A*b.C-(long)a.C*b.A;
            if(d<0){x=-x;y=-y;d=-d;}Pt p=new(x,y,d);
            if(lines.All(h=>Holds(h,p))&&!pts.Any(q=>SamePoint(q,p)))pts.Add(p);
        }
        return pts.ToArray();
    }
    private static bool VerifyArea(IParams z,string s)
    {
        var v=EnumerateIntersections(AreaHalves(z));
        if(v.Length<3)return false;
        double cx=v.Average(p=>(double)p.X/p.Den),cy=v.Average(p=>(double)p.Y/p.Den);
        var ordered=v.OrderBy(p=>Math.Atan2((double)p.Y/p.Den-cy,(double)p.X/p.Den-cx)).ToArray();
        // Denominators are bounded coefficients; exact shoelace after common scaling.
        long scale=ordered.Aggregate(1L,(n,p)=>n*p.Den);
        BigInteger twice=0;
        for(int i=0;i<ordered.Length;i++)
        {
            var a=ordered[i];var b=ordered[(i+1)%ordered.Length];
            twice+=((BigInteger)a.X*b.Y-(BigInteger)a.Y*b.X)*(scale/a.Den)*(scale/b.Den);
        }
        return Rational(s,out long n,out long d)&&(BigInteger)n*2*scale*scale==BigInteger.Abs(twice)*d;
    }
    private static int CountIndependent(IParams z)
    {
        int total=0;var h=Halves(z);
        for(int x=z.A;x<=z.A+z.C;x++)for(int y=z.B;y<=z.B+z.C;y++)
            if(h.All(q=>Holds(q,new Pt(x,y,1))))total++;
        return total;
    }
    private static int ClassIndependent(IParams z)
    {
        if(z.Mode==4)return Bit(z,0)?0:3; // Floor bound is one unit below x−a+b; otherwise both V bounds meet only at x=a,y=b.
        if(z.Mode==5)return 4; // positive capacity, nonzero cut; an interior exists.
        int lower=z.B,upper=z.B+(z.Mode==0?-z.D:z.Mode==1?0:z.D);
        if(z.Mode==3)return 2; // nonparallel halfplanes form an unbounded wedge.
        if(upper<lower||upper==lower&&Bit(z,1))return 0;
        return upper==lower?1:2;
    }
    private static bool VerifyMixed(IParams z,string s)
    {
        string[] q=s.Split(',');if(q.Length!=3)return false;
        long a=z.Mode%3==0?2L*z.Y-Math.Abs((long)z.M*z.X+2*z.A)-2*z.B:
            z.Mode%3==1?2L*Math.Abs(z.Y)-z.X-2*z.A:Math.Abs(z.X-2L*z.A)+2*z.B-2L*z.Y;
        long b=z.Mode%2==0?2L*(FloorDiv(z.X,2)+z.D-z.Y):
            (long)z.K*z.X+2*(z.C/4-z.Y);
        bool f=(z.Mode%3==2?Bit(z,0):Bit(z,1))?a>0:a>=0;
        bool g=Bit(z,0)?b>0:b>=0;
        return Eq(q[0],f?1:0)&&Eq(q[1],g?1:0)&&Eq(q[2],f&&g?1:0);
    }
    private static bool VerifyContext(IParams z,string s)
    {
        if(Investment(z))
        {
            if(!Rational(s,out long n,out long d))return false;
            if(d<0){n=-n;d=-d;}
            // Equality at the positive threshold is necessary and sufficient
            // for the minimum of the monotone yield function.
            return n>=0&&(BigInteger)n<=1000L*(z.C+4)*d&&
                (BigInteger)z.K*n==1000L*z.D*d;
        }
        var q=s.Split(',');if(q.Length!=2)return false;
        int lower=10*z.D,cap=3*(lower+10*z.K),u=z.U+10,v=z.V+10;
        // Independent exhaustive bounded integer minutes, endpoints integral.
        long lo=long.MaxValue,hi=long.MinValue;
        for(int y=lower;y<=cap/3;y++)
        {
            int xlo=2*y,xhi=cap-y;
            lo=Math.Min(lo,(long)u*xlo+v*y);hi=Math.Max(hi,(long)u*xhi+v*y);
        }
        return Eq(q[0],lo)&&Eq(q[1],hi);
    }
    private static bool VerifyInequality(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!ReadI(p,out var z)||string.IsNullOrWhiteSpace(raw)||raw.Length>512||f==IA&&z.Flags!=0)return false;
        string s=Normalize(raw);
        return f switch
        {
            IM=>Eq(s,Halves(z).All(h=>Holds(h,new Pt(z.X,2L*z.Y,2)))?1:0),
            IV=>VerifyVertices(z,s),
            IC=>Eq(s,ClassIndependent(z)),
            IX=>VerifyMixed(z,s),
            IL=>Eq(s,CountIndependent(z)),
            IA=>VerifyArea(z,s),
            IE=>VerifyContext(z,s),
            _=>false
        };
    }
}
