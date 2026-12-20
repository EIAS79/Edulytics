using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// G11-019 extension: reuse the shared half-plane, rational point, and
// intersection primitives from the G11-018 partial. Stage D is pending.
internal static partial class UaeG11Unit3SystemsQuestions
{
    const string OP="uae.g11.unified.u03.l03.";
    const string OB=OP+"bounded_extrema", OU=OP+"unbounded_extrema",
        OT=OP+"parameter_range", OI=OP+"integer_context", OC=OP+"nonlinear_extrema";
    private sealed record OptParams(int A,int B,int M,int K,int C,int D,int U,int V,int Mode);
    private static bool OptSupports(string? f)=>f is OB or OU or OT or OI or OC;
    private static bool ReadOpt(string f,IReadOnlyDictionary<string,int> p,out OptParams z)
    {
        z=new(0,0,1,1,8,2,1,2,0);
        string[] keys=["a","b","m","k","c","d","u","v","mode"];
        if(!OptSupports(f)||p.Count!=keys.Length||keys.Any(k=>!p.ContainsKey(k)))return false;
        z=new(p["a"],p["b"],p["m"],p["k"],p["c"],p["d"],p["u"],p["v"],p["mode"]);
        if(z.A is <-3 or >3||z.B is <-3 or >3||z.M is <1 or >4||z.K is <1 or >4||
            z.C is <8 or >24||z.D is <1 or >12||z.M*z.D>=z.C||
            z.U is <-8 or >8||z.V is <-8 or >8||z.U==0&&z.V==0||z.Mode is <0 or >5)return false;
        if(f is OT or OI)return z.U>0&&z.V>0;
        if(f==OC)return z.U>0&&z.U<z.V;
        return true;
    }
    private static long OptNum(Pt p,int u,int v)=>(long)u*p.X+(long)v*p.Y;
    private static int OptCmp(Pt a,Pt b,int u,int v)=>
        ((BigInteger)OptNum(a,u,v)*b.Den).CompareTo((BigInteger)OptNum(b,u,v)*a.Den);
    private static Pt OptPick(Pt[] points,int u,int v,bool max)
    {
        if(points.Length==0)throw new InvalidOperationException("No feasible vertex.");
        Pt best=points[0];
        foreach(var p in points)if(max?OptCmp(p,best,u,v)>0:OptCmp(p,best,u,v)<0)best=p;
        return best;
    }
    private static string OptValue(Pt p,int u,int v)=>N(OptNum(p,u,v),p.Den);
    private static bool OptEqValue(string s,Pt p,int u,int v)=>Eq(s,OptNum(p,u,v),p.Den);
    private static string OptCoord(Pt p)=>N(p.X,p.Den)+","+N(p.Y,p.Den);
    private static bool OptAt(string x,string y,Pt p)=>Eq(x,p.X,p.Den)&&Eq(y,p.Y,p.Den);
    private static string OptConstraints(IEnumerable<Half> h)=>string.Join("، ",h.Select(HText));
    private static string OptGoal(int u,int v)=>$"({u})x+({v})y";
    private static IParams OptI(OptParams z)=>new(z.A,z.B,z.M,z.K,z.C,z.D,z.Mode%2,0,0,0,1,1);
    private static Half[] OptBoundedLines(OptParams z)
    {
        if(z.Mode<4)return Halves(OptI(z),true);
        return [new(1,-1,z.A-z.B,false),new(-1,-1,-z.A-z.B,false),
            new(1,1,z.A+z.B+z.C,false),new(-1,1,z.B+z.C-z.A,false)];
    }
    private static Pt[] OptBoundedFormula(OptParams z)=>z.Mode<4?FormulaVertices(OptI(z)):
        [new(z.A,z.B,1),new(2L*z.A+z.C,2L*z.B+z.C,2),new(z.A,z.B+z.C,1),
            new(2L*z.A-z.C,2L*z.B+z.C,2)];
    private static string OptBoundedPrompt(OptParams z)
    {
        string h=z.Mode<4?OptConstraints(OptBoundedLines(z)):
            $"y≥|x−({z.A})|+({z.B})، y≤−|x−({z.A})|+({z.B+z.C})";
        return $"مثّل القيود {h}. للدالة f={OptGoal(z.U,z.V)} أوجد الصغرى والعظمى. أدخل: الصغرى،العظمى،x,y لرأس يحقق الصغرى،x,y لرأس يحقق العظمى،عدد الرؤوس الصغرى،عدد الرؤوس العظمى. القيم الكسرية دقيقة؛ عند تعدد الرؤوس اختر أي رأس أمثل وفسر الضلع للمعلم.";
    }
    private static string OptBoundedAnswer(OptParams z,Pt[] v)
    {
        var lo=OptPick(v,z.U,z.V,false);var hi=OptPick(v,z.U,z.V,true);
        return string.Join(",",OptValue(lo,z.U,z.V),OptValue(hi,z.U,z.V),OptCoord(lo),OptCoord(hi),
            N(v.Count(p=>OptCmp(p,lo,z.U,z.V)==0)),N(v.Count(p=>OptCmp(p,hi,z.U,z.V)==0)));
    }
    private static bool OptBoundedVerify(OptParams z,string s)
    {
        string[] q=s.Split(',');if(q.Length!=8)return false;
        // The verifier enumerates original boundary intersections instead of
        // using the generator's triangular/diamond coordinate formulas.
        var v=EnumerateIntersections(OptBoundedLines(z));
        if(v.Length<3)return false;
        var lo=OptPick(v,z.U,z.V,false);var hi=OptPick(v,z.U,z.V,true);
        return OptEqValue(q[0],lo,z.U,z.V)&&OptEqValue(q[1],hi,z.U,z.V)&&
            v.Any(p=>OptAt(q[2],q[3],p)&&OptCmp(p,lo,z.U,z.V)==0)&&
            v.Any(p=>OptAt(q[4],q[5],p)&&OptCmp(p,hi,z.U,z.V)==0)&&
            Eq(q[6],v.Count(p=>OptCmp(p,lo,z.U,z.V)==0))&&Eq(q[7],v.Count(p=>OptCmp(p,hi,z.U,z.V)==0));
    }
    private static Half[] OptUnboundedLines(OptParams z)=>(z.Mode%4) switch
    {
        0=>[new(-1,0,-z.A,false),new(0,-1,-z.B,false)],
        1=>[new(-1,0,-z.A,false),new(1,0,z.A+z.D,false),new(0,-1,-z.B,false)],
        2=>[new(1,-1,z.A-z.B,false),new(-1,-1,-z.A-z.B,false)],
        _=>[new(-1,0,-z.A,false),new(1,-1,-z.B,false),new(-1,1,z.B+z.D,false)]
    };
    private static Pt[] OptUnboundedVertices(OptParams z)=>(z.Mode%4) switch
    {
        0 or 2=>[new(z.A,z.B,1)],
        1=>[new(z.A,z.B,1),new(z.A+z.D,z.B,1)],
        _=>[new(z.A,z.A+z.B,1),new(z.A,z.A+z.B+z.D,1)]
    };
    private static (int X,int Y)[] OptUnboundedRays(OptParams z)=>(z.Mode%4) switch
    {
        0=>[(1,0),(0,1)],1=>[(0,1)],2=>[(1,1),(-1,1)],_=>[(1,1)]
    };
    private static (int X,int Y)[] OptIndependentRays(Half[] h)
    {
        var candidates=new List<(int X,int Y)>{(1,0),(-1,0),(0,1),(0,-1)};
        foreach(var l in h){candidates.Add((l.B,-l.A));candidates.Add((-l.B,l.A));}
        return candidates.Where(r=>(r.X!=0||r.Y!=0)&&h.All(l=>l.A*r.X+l.B*r.Y<=0)).ToArray();
    }
    private static string OptUnboundedAnswer(OptParams z)
    {
        var v=OptUnboundedVertices(z);var rays=OptUnboundedRays(z);
        bool noLo=rays.Any(r=>z.U*r.X+z.V*r.Y<0),noHi=rays.Any(r=>z.U*r.X+z.V*r.Y>0);
        var lo=OptPick(v,z.U,z.V,false);var hi=OptPick(v,z.U,z.V,true);
        return (noLo?"0,0,0,0":"1,"+OptValue(lo,z.U,z.V)+","+OptCoord(lo))+","+
            (noHi?"0,0,0,0":"1,"+OptValue(hi,z.U,z.V)+","+OptCoord(hi));
    }
    private static bool OptUnboundedVerify(OptParams z,string s)
    {
        var q=s.Split(',');if(q.Length!=8)return false;
        var h=OptUnboundedLines(z);var v=EnumerateIntersections(h);if(v.Length==0)return false;
        var rays=OptIndependentRays(h);
        bool Check(int offset,bool max)
        {
            bool unbounded=rays.Any(r=>max?z.U*r.X+z.V*r.Y>0:z.U*r.X+z.V*r.Y<0);
            if(unbounded)return Enumerable.Range(offset,4).All(i=>Eq(q[i],0));
            var best=OptPick(v,z.U,z.V,max);
            return Eq(q[offset],1)&&OptEqValue(q[offset+1],best,z.U,z.V)&&
                v.Any(p=>OptAt(q[offset+2],q[offset+3],p)&&OptCmp(p,best,z.U,z.V)==0);
        }
        return Check(0,false)&&Check(4,true);
    }
    private static Half[] OptParamLines(OptParams z)=>
        [new(0,-1,-z.B,false),new(-1,1,z.B-z.A,false),new(1,1,z.A+z.B+2*z.D,false)];
    private static Pt OptParamTarget(OptParams z)=>z.Mode switch
    {
        0 or 5=>new(z.A,z.B,1),1 or 2=>new(z.A+z.D,z.B+z.D,1),
        _=>new(z.A+2*z.D,z.B,1)
    };
    private static string OptParamGoal(OptParams z)=>z.Mode switch
    {
        0 or 1=>$"−{z.U}x+ty",2 or 3=>$"{z.U}x−ty",
        4=>$"tx+{z.V}y",_=>$"tx−{z.V}y"
    };
    private static (long C,long T) OptAffine(OptParams z,Pt p)=>z.Mode switch
    {
        0 or 1=>(-z.U*p.X,p.Y),2 or 3=>(z.U*p.X,-p.Y),
        4=>(z.V*p.Y,p.X),_=>(-z.V*p.Y,p.X)
    };
    private static string OptParamAnswer(OptParams z)=>z.Mode switch
    {
        0=>"-1,"+N(z.U),1=>"1,"+N(z.U),2=>"-1,"+N(-z.U),
        3=>"1,"+N(-z.U),4=>"1,"+N(z.V),_=>"-1,0"
    };
    private static bool OptParamVerify(OptParams z,string s)
    {
        var q=s.Split(',');if(q.Length!=2)return false;
        var target=OptParamTarget(z);var a=OptAffine(z,target);var v=EnumerateIntersections(OptParamLines(z));
        if(v.Length!=3||!v.Any(p=>SamePoint(p,target)))return false;
        long ln=0,ld=1,un=0,ud=1;bool lower=false,upper=false;
        foreach(var p in v)
        {
            var b=OptAffine(z,p);
            long l=a.T*p.Den-b.T*target.Den,r=b.C*target.Den-a.C*p.Den;
            if(l==0){if(r>0)return false;continue;}
            if(l>0){if(!lower||(BigInteger)r*ld>(BigInteger)ln*l){ln=r;ld=l;}lower=true;}
            else{l=-l;r=-r;if(!upper||(BigInteger)r*ud<(BigInteger)un*l){un=r;ud=l;}upper=true;}
        }
        return lower&&!upper?Eq(q[0],1)&&Eq(q[1],ln,ld):
            upper&&!lower&&Eq(q[0],-1)&&Eq(q[1],un,ud);
    }
    private static bool OptContextMin(OptParams z)=>z.Mode%2==1;
    private static int OptContextBound(OptParams z)=>z.C+z.D+10;
    private static Half[] OptContextLines(OptParams z)=>OptContextMin(z)
        ?[new(-1,0,-Math.Abs(z.A)-1,false),new(0,-1,-Math.Abs(z.B)-1,false),
            new(-1,-1,-z.D-4,false),new(-z.M,-z.K,-z.C,false)]
        :[new(-1,0,0,false),new(0,-1,0,false),new(1,1,z.D+4,false),new(z.M,z.K,z.C,false)];
    private static int OptCeil(int a,int b)=>a<=0?0:(a+b-1)/b;
    private static string OptContextAnswer(OptParams z)
    {
        bool min=OptContextMin(z);long best=min?long.MaxValue:long.MinValue;int bx=0,by=0;
        int bound=OptContextBound(z);
        for(int x=min?Math.Abs(z.A)+1:0;x<=bound;x++)
        {
            int y=min?Math.Max(Math.Abs(z.B)+1,Math.Max(z.D+4-x,OptCeil(z.C-z.M*x,z.K))):
                Math.Min(z.D+4-x,FloorDiv(z.C-z.M*x,z.K));
            if(y<0)continue;
            long value=(long)z.U*x+(long)z.V*y;
            if(min?value<best:value>best){best=value;bx=x;by=y;}
        }
        return N(bx)+","+N(by)+","+N(best);
    }
    private static bool OptContextVerify(OptParams z,string s)
    {
        var q=s.Split(',');if(q.Length!=3||!Rational(q[0],out long xn,out long xd)||
            !Rational(q[1],out long yn,out long yd)||xd==0||yd==0||xn%xd!=0||yn%yd!=0)return false;
        long x=xn/xd,y=yn/yd;int bound=OptContextBound(z);
        if(x<0||y<0||x>bound||y>bound)return false;
        var h=OptContextLines(z);if(!h.All(l=>Holds(l,new Pt(x,y,1))))return false;
        long value=z.U*x+z.V*y;if(!Eq(q[2],value))return false;
        // All positive-cost minima have x,y<=bound: a larger coordinate can
        // be reduced to bound while preserving every lower resource constraint.
        bool min=OptContextMin(z);
        for(int i=0;i<=bound;i++)for(int k=0;k<=bound;k++)
            if(h.All(l=>Holds(l,new Pt(i,k,1)))&&(min?z.U*i+z.V*k<value:z.U*i+z.V*k>value))return false;
        return true;
    }
    private static int OptRadius(OptParams z)=>z.M+1;
    private static bool OptCurveReverse(OptParams z)=>z.Mode%2==1;
    private static (int U,int V) OptCurveGoal(OptParams z)=>OptCurveReverse(z)?(-z.U,z.V):(z.U,-z.V);
    private static Pt OptCurveCritical(OptParams z)
    {
        long d=2L*z.V,r=OptRadius(z);return new(z.U*d,(long)z.U*z.U-r*r*d*d,d*d);
    }
    private static Pt OptCurveKink(OptParams z)
    {
        int r=OptRadius(z);return new(OptCurveReverse(z)?r-1:1-r,2*r-1,1);
    }
    private static string OptCurveAnswer(OptParams z)
    {
        var (u,v)=OptCurveGoal(z);var p=OptCurveCritical(z);var k=OptCurveKink(z);
        var lo=OptCurveReverse(z)?p:k;var hi=OptCurveReverse(z)?k:p;
        return OptValue(lo,u,v)+","+OptValue(hi,u,v)+","+OptCoord(lo)+","+OptCoord(hi);
    }
    private static Pt[] OptCurveCandidates(OptParams z)
    {
        int r=OptRadius(z),slope=OptCurveReverse(z)?1:-1;var (u,v)=OptCurveGoal(z);
        var list=new List<Pt>();
        // Enumerate endpoints, the line/parabola intersection, and the
        // stationary x on both quadratic boundaries. Filter to the domain.
        var xs=new (long N,long D)[]{(-r,1),(r,1),(slope*(r-1),1),(-u,2L*v),(u,2L*v)};
        foreach(var (nn,dd) in xs)
        {
            long n=nn,d=dd;if(d<0){n=-n;d=-d;}if(d==0||Math.Abs(n)>r*d)continue;
            long sq=d*d,lower=n*n-(long)r*r*sq,upper=Math.Min((long)r*r*sq-n*n,(long)r*sq+slope*n*d);
            if(lower>upper)continue;
            foreach(long yy in new[]{lower,upper}){Pt p=new(n*d,yy,sq);if(!list.Any(o=>SamePoint(o,p)))list.Add(p);}
        }
        return list.ToArray();
    }
    private static bool OptCurveVerify(OptParams z,string s)
    {
        string[] q=s.Split(',');if(q.Length!=6)return false;
        var (u,v)=OptCurveGoal(z);var p=OptCurveCandidates(z);var lo=OptPick(p,u,v,false);var hi=OptPick(p,u,v,true);
        return OptEqValue(q[0],lo,u,v)&&OptEqValue(q[1],hi,u,v)&&
            p.Any(x=>OptAt(q[2],q[3],x)&&OptCmp(x,lo,u,v)==0)&&
            p.Any(x=>OptAt(q[4],q[5],x)&&OptCmp(x,hi,u,v)==0);
    }
    private static Item OptBuild(string f,Random random)
    {
        int a=random.Next(-3,4),b=random.Next(-3,4),m=random.Next(1,5),k=random.Next(1,5),
            c=random.Next(8,25),d=random.Next(1,Math.Min(12,(c-1)/m)+1),
            u=random.Next(-6,7),v=random.Next(-6,7),mode=random.Next(6);
        if(u==0&&v==0)u=1;
        if(f==OB&&mode is 2 or 3){u=mode==2?m:-m;v=mode==2?k:-k;}
        if(f==OB&&mode==5){u=m;v=m;}
        if(f==OU&&mode>=4){u=mode==4?2:-2;v=0;}
        if(f is OT or OI){u=random.Next(1,9);v=random.Next(1,9);}
        if(f==OC){u=random.Next(1,5);v=random.Next(u+1,9);}
        var p=new Dictionary<string,int>{{"a",a},{"b",b},{"m",m},{"k",k},{"c",c},{"d",d},{"u",u},{"v",v},{"mode",mode}};
        if(!ReadOpt(f,p,out var z))throw new InvalidOperationException("Invalid optimization parameters.");
        string prompt=f switch
        {
            OB=>OptBoundedPrompt(z),
            OU=>$"مثّل القيود {OptConstraints(OptUnboundedLines(z))}. للهدف f={OptGoal(u,v)} اكتب الصغرى ثم العظمى؛ لكل منهما أدخل 1,القيمة,x,y لرأس أمثل إن وجدت قيمة منتهية، أو 0,0,0,0 إذا لم توجد. افصل القيم بفواصل؛ فسّر امتداد الحل للمعلم.",
            OT=>$"تحت القيود {OptConstraints(OptParamLines(z))} أوجد جميع قيم t التي تجعل الهدف f={OptParamGoal(z)} يحقق العظمى عند ({OptCoord(OptParamTarget(z))}). اكتب 1 لشرط t≥الحد أو −1 لشرط t≤الحد، ثم الحد نفسه مفصولًا بفاصلة.",
            OI=>OptContextMin(z)?$"لنوبتين من الموظفين حد أدنى {Math.Abs(a)+1} للأولى و{Math.Abs(b)+1} للثانية، والإجمالي لا يقل عن {d+4}، وإنتاجية الفرد {m} و{k} وحدة، والمطلوب على الأقل {c} وحدة. تكلفة الفرد {u} و{v} دراهم. أوجد أقل تكلفة بأعداد صحيحة، وأدخل x,y,التكلفة.":
                $"يصنع مصنع نوعين من المنتجات؛ الحد الإجمالي {d+4} وحدة، وموارد النوعين {m} و{k} لكل وحدة والحد المتاح {c}. ربح الوحدة {u} و{v} دراهم. أوجد أكبر ربح بأعداد صحيحة، وأدخل x,y,الربح.",
            OC=>$"تحت القيود y≥x²−{OptRadius(z)*OptRadius(z)}، y≤{OptRadius(z)*OptRadius(z)}−x²، y≤{OptRadius(z)}{(OptCurveReverse(z)?"+":"−")}x، أوجد الصغرى والعظمى للدالة f={OptGoal(OptCurveGoal(z).U,OptCurveGoal(z).V)}. أدخل الصغرى،العظمى،x,y للصغرى،x,y للعظمى بقيم دقيقة. افحص النقاط الحرجة على الأقواس.",
            _=>throw new InvalidOperationException()
        };
        return new(f,prompt,"تحقق من جميع القيود ودالة الهدف. قارن قيم الرؤوس وافحص اتجاهات الامتداد؛ وفي الحدود المنحنية افحص النقاط الحرجة. اشرح الرسم والنمذجة للمعلم.",AssessmentItemType.ShortAnswer,p);
    }
    private static string OptSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!ReadOpt(f,p,out var z))throw new InvalidOperationException("Invalid optimization parameters.");
        return f switch{OB=>OptBoundedAnswer(z,OptBoundedFormula(z)),OU=>OptUnboundedAnswer(z),
            OT=>OptParamAnswer(z),OI=>OptContextAnswer(z),OC=>OptCurveAnswer(z),_=>throw new InvalidOperationException()};
    }
    private static bool OptVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!ReadOpt(f,p,out var z)||string.IsNullOrWhiteSpace(raw)||raw.Length>512)return false;
        string s=Normalize(raw);return f switch{OB=>OptBoundedVerify(z,s),OU=>OptUnboundedVerify(z,s),
            OT=>OptParamVerify(z,s),OI=>OptContextVerify(z,s),OC=>OptCurveVerify(z,s),_=>false};
    }
}
