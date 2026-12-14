using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    const string PoPrefix="uae.g11.unified.u04.l01.";
    private static bool PoSupports(string? f)=>f is PoPrefix+"monomial_exact" or PoPrefix+"degree_classification" or PoPrefix+"sparse_operations" or PoPrefix+"context_linear" or PoPrefix+"scientific_time" or PoPrefix+"power_reasoning" or PoPrefix+"mean_median_ratio" or PoPrefix+"factor_grouping" or PoPrefix+"dimensional_analysis";
    private readonly record struct PoKey(int X,int Y,int Z=0,int W=0)
    {
        public PoKey Plus(PoKey b)=>new(X+b.X,Y+b.Y,Z+b.Z,W+b.W);
        public PoKey Times(int k)=>new(X*k,Y*k,Z*k,W*k);
        public int[] Values=>[X,Y,Z,W];
    }
    private sealed record PoTerm(long C,PoKey K);
    private sealed record PoQuestion(string Prompt,string Answer);
    private static long PoPow(long x,int n){long p=1;for(int i=0;i<n;i++)p*=x;return p;}
    private static string PoVars(PoKey k)
    {
        return string.Concat(k.Values.Select((v,i)=>v==0?"":("xyzw"[i]).ToString()+(v==1?"":"^("+v+")")));
    }
    private static string PoMon(long c,PoKey k,int den=1)
    {
        string v=PoVars(k);return (c==den&&v.Length>0?"":c<0||den!=1?"("+N(c,den)+")":N(c,den))+v;
    }
    private static string PoPoly(IEnumerable<PoTerm> p,int den=1)
    {
        var ss=new List<string>();
        foreach(var t in p)
        {
            if(t.C==0)continue;
            string v=PoVars(t.K),co=PoMon(Math.Abs(t.C),t.K,den);
            ss.Add((t.C<0?"−":ss.Count>0?"+":"")+co);
        }
        return ss.Count==0?"0":string.Concat(ss);
    }
    private static PoTerm PoMakeTerm(long c,int x=0,int y=0,int z=0,int w=0)=>new(c,new(x,y,z,w));
    private static PoTerm[] PoScale(IEnumerable<PoTerm> p,long c)=>p.Select(t=>new PoTerm(t.C*c,t.K)).ToArray();
    private static PoTerm[] PoMultiply(IEnumerable<PoTerm> p,IEnumerable<PoTerm> q)=>p.SelectMany(a=>q.Select(b=>new PoTerm(a.C*b.C,a.K.Plus(b.K)))).ToArray();
    private static string PoExponents(long n,long den,PoKey k)=>string.Join(",",new[]{N(n,den)}.Concat(k.Values.Select(v=>N(Math.Max(0,v)))).Concat(k.Values.Select(v=>N(Math.Max(0,-v)))));
    private static PoQuestion PoMonomial(PfData d)
    {
        long a=PfNonzero(d,320),b=PfNonzero(d,321),c=PfNonzero(d,322);
        PoKey e=new(PfNum(d,330,-5,5),PfNum(d,331,-5,5),d.Mode%3==0?PfNum(d,332,-3,3):0);
        PoKey f=new(PfNum(d,333,-4,4),PfNum(d,334,-4,4),d.Mode%3==0?PfNum(d,335,0,3):0);
        PoKey h=new(PfNum(d,336,1,4),PfNum(d,337,-3,4));
        int k=new[]{-3,-2,2,3,4}[d.Mode%5];long n=a,den=1;PoKey z=e;string expr;
        switch(d.Mode%7)
        {
            case 0:expr=$"({PoMon(a,e)})({PoMon(b,f)})";n=a*b;z=e.Plus(f);break;
            case 1:expr=$"({PoMon(a,e)})/({PoMon(b,f)})";den=b;z=e.Plus(f.Times(-1));break;
            case 2:
                expr=$"[({PoMon(a,e)})/({PoMon(b,f)})]^({k})";
                n=PoPow(a,Math.Abs(k));den=PoPow(b,Math.Abs(k));if(k<0)(n,den)=(den,n);
                z=e.Plus(f.Times(-1)).Times(k);break;
            case 3:
                expr=$"({PoMon(a,e)})^({k})";n=PoPow(a,Math.Abs(k));if(k<0)(n,den)=(den,n);
                z=e.Times(k);break;
            case 4:
                expr=$"({PoMon(a,e)})²({PoMon(b,f)})";n=a*a*b;z=e.Times(2).Plus(f);break;
            case 5:
                expr=$"[({PoMon(a,e)})({PoMon(b,f)})]/({PoMon(c,h)})";n=a*b;den=c;z=e.Plus(f).Plus(h.Times(-1));break;
            default:
                int u=PfNum(d,338,2,7),v=PfNum(d,339,2,5);expr=$"(x^{u})^{v}";n=1;z=new(u*v,0);break;
        }
        return new($"بسّط {expr} دون أسس سالبة، وافترض أن المتغيرات غير صفرية. أدخل المعامل المختزل، ثم أسس x,y,z,w في البسط، ثم أسسها في المقام بالترتيب. تسع قيم؛ صفر للمتغير الغائب.",PoExponents(n,den,z));
    }
    private static PoQuestion PoDegree(PfData d)
    {
        int u=PfNum(d,340,1,5),v=PfNum(d,341,1,5),w=PfNum(d,342,1,4);string p;int degree;
        switch(d.Mode%7)
        {
            case 0:p=$"{u}x+{v}y";degree=1;break;
            case 1:p=$"({u}/{v})x^{w}+{v}y";degree=w;break;
            case 2:p=$"{u}x^{v}y^{w}+{v}x+{u}";degree=v+w;break;
            case 3:p=$"x^{v}+√x";degree=-1;break;
            case 4:p=$"{u}x/y+{v}x²";degree=-1;break;
            case 5:p=$"x^(−{v})+{u}";degree=-1;break;
            default:p=$"{u}";degree=0;break;
        }
        return new($"هل {p} كثيرة حدود في المتغيرات الظاهرة؟ أدخل درجتها الكلية إذا كانت كثيرة حدود، أو −1 إذا لم تكن.",N(degree));
    }
    private static (string Prompt,PoTerm[] Raw,int Den) PoSparse(PfData d)
    {
        int a=PfNonzero(d,350),b=PfNonzero(d,351),c=PfNonzero(d,352),e=PfNonzero(d,353),f=PfNonzero(d,354),g=PfNonzero(d,355);
        PoTerm[] P=[PoMakeTerm(a,2),PoMakeTerm(b,1),PoMakeTerm(c)],Q=[PoMakeTerm(e,2),PoMakeTerm(f,1),PoMakeTerm(g)],raw;int den=1;string expr;
        string S(PoTerm[] x,int nd=1)=>"("+PoPoly(x,nd)+")";
        switch(d.Mode%16)
        {
            case 0:expr=S(P)+"+"+S(Q);raw=P.Concat(Q).ToArray();break;
            case 1:expr=S(P)+"−"+S(Q);raw=P.Concat(PoScale(Q,-1)).ToArray();break;
            case 2:
                P=[PoMakeTerm(a,1),PoMakeTerm(b,0,1)];Q=[PoMakeTerm(c,1),PoMakeTerm(e,0,1)];expr=S(P)+"+"+S(Q);raw=P.Concat(Q).ToArray();break;
            case 3:
                P=[PoMakeTerm(a,2)];Q=[PoMakeTerm(b,1,1),PoMakeTerm(c,1,2),PoMakeTerm(e,2,3)];expr=S(P)+S(Q);raw=PoMultiply(P,Q);break;
            case 4:
                P=[PoMakeTerm(a,1)];Q=[PoMakeTerm(b,0,1),PoMakeTerm(c)];expr=S(P)+S(Q);raw=PoMultiply(P,Q);break;
            case 5:
                P=[PoMakeTerm(a,1),PoMakeTerm(b)];Q=[PoMakeTerm(c,1),PoMakeTerm(e)];expr=S(P)+S(Q);raw=PoMultiply(P,Q);break;
            case 6:
                P=[PoMakeTerm(a,1),PoMakeTerm(b,0,1)];Q=[PoMakeTerm(c,3),PoMakeTerm(e,1,1),PoMakeTerm(f,0,2)];expr=S(P)+S(Q);raw=PoMultiply(P,Q);break;
            case 7:
                Q=[PoMakeTerm(e,3),PoMakeTerm(f,1),PoMakeTerm(g)];int u=PfNonzero(d,356),v=PfNonzero(d,357);expr=$"({u})"+S(P)+$"−({v})"+S(Q);raw=PoScale(P,u).Concat(PoScale(Q,-v)).ToArray();break;
            case 8:
                P=[PoMakeTerm(a,1,1)];Q=[PoMakeTerm(b,1),PoMakeTerm(c,0,1)];
                PoTerm[] r=[PoMakeTerm(e,0,2)],t=[PoMakeTerm(f,2),PoMakeTerm(g)];expr=S(P)+S(Q)+"+"+S(r)+S(t);raw=PoMultiply(P,Q).Concat(PoMultiply(r,t)).ToArray();break;
            case 9:
                P=[PoMakeTerm(a,0,0,1),PoMakeTerm(b,0,0,0,1)];Q=[PoMakeTerm(c,0,0,1),PoMakeTerm(e,0,0,0,1)];PoTerm[] k=[PoMakeTerm(f,1),PoMakeTerm(g,0,1)];
                expr=S(P)+S(Q)+S(k);raw=PoMultiply(PoMultiply(P,Q),k);break;
            case 10:
                P=[PoMakeTerm(a,1),PoMakeTerm(b,d.Mode%2==0?0:1,d.Mode%2==0?1:0)];if(d.Mode%2==1)P=[PoMakeTerm(a,1),PoMakeTerm(b)];
                expr=S(P)+"³";raw=PoMultiply(PoMultiply(P,P),P);break;
            case 11:
                P=[PoMakeTerm(a,-3,2)];Q=[PoMakeTerm(b,3,1),PoMakeTerm(c,2,-1),PoMakeTerm(e,1,-2)];expr=S(P)+S(Q);raw=PoMultiply(P,Q);break;
            case 12:
                den=d.Den;P=[PoMakeTerm(a,2)];Q=[PoMakeTerm(b,1),PoMakeTerm(c,0,1),PoMakeTerm(e,1,2)];expr=S(P,den)+S(Q);raw=PoMultiply(P,Q);break;
            case 13:
                P=[PoMakeTerm(a,3),PoMakeTerm(b,0,1)];Q=[PoMakeTerm(a,3),PoMakeTerm(-b,0,1)];expr=S(P)+S(Q);raw=PoMultiply(P,Q);break;
            case 14:
                P=[PoMakeTerm(a,2),PoMakeTerm(b)];Q=[PoMakeTerm(c,3),PoMakeTerm(e)];expr=S(P)+S(Q);raw=PoMultiply(P,Q);break;
            default:
                den=1000;P=[PoMakeTerm(a*37,2),PoMakeTerm(b*127,1),PoMakeTerm(c*1001)];Q=[PoMakeTerm(e*29,2),PoMakeTerm(f*131,1),PoMakeTerm(g*901)];
                int sign=d.Mode%2==0?1:-1;expr="في نموذجين افتراضيين بالآلاف: "+S(P,den)+(sign==1?"+":"−")+S(Q,den);raw=P.Concat(PoScale(Q,sign)).ToArray();break;
        }
        return (expr,raw,den);
    }
    private static string PoSlot(PoKey k)
    {
        string num=PoVars(new(Math.Max(k.X,0),Math.Max(k.Y,0),Math.Max(k.Z,0),Math.Max(k.W,0)));
        string den=PoVars(new(Math.Max(-k.X,0),Math.Max(-k.Y,0),Math.Max(-k.Z,0),Math.Max(-k.W,0)));
        if(num.Length==0)num="1";return den.Length==0?num:num+"/("+den+")";
    }
    private static PoQuestion PoSparseQuestion(PfData d)
    {
        var z=PoSparse(d);
        var terms=z.Raw.GroupBy(t=>t.K).OrderByDescending(g=>g.Key.X+g.Key.Y+g.Key.Z+g.Key.W).ThenByDescending(g=>g.Key.X).ThenByDescending(g=>g.Key.Y).ThenByDescending(g=>g.Key.Z).ThenByDescending(g=>g.Key.W).ToArray();
        return new($"بسّط {z.Prompt}. افترض أن المتغيرات غير صفرية إذا ظهرت أسس سالبة. أدخل معاملات الحدود بالترتيب {string.Join("،",terms.Select(g=>PoSlot(g.Key)))}؛ صفر للحد الذي يختفي.",string.Join(",",terms.Select(g=>N(g.Sum(t=>t.C),z.Den))));
    }
    private static PoQuestion PoContext(PfData d)
    {
        int total=PfNum(d,370,8,90),a=PfNum(d,371,5,20),b=a+PfNum(d,372,1,12),den=1;string p;
        switch(d.Mode%4)
        {
            case 0:p=$"رحلة مدتها {total} ساعة: السرعة {a} كم/س أول x ساعة و{b} كم/س لبقية الوقت. اكتب المسافة.";break;
            case 1:den=2;p=$"تمرين مدته {total} دقيقة؛ معدل الحرق الأول {N(a,den)} سعرة/دقيقة خلال x دقيقة، والثاني {N(b,den)} في الباقي. اكتب السعرات.";break;
            case 2:total*=100;den=1000;p=$"مبلغ افتراضي {total} درهم، عائد الجزء x هو {N(a,10)}% والباقي {N(b,10)}%. اكتب العائد.";break;
            default:p=$"مهمة مجموعها {total} ساعة عمل؛ الأول يعمل x ساعة بأجر {a} درهم/ساعة والثاني في الباقي بأجر {b}. اكتب التكلفة.";break;
        }
        return new(p+" إذا كان الناتج mx+c فأدخل m,c بدقة.",N(a-b,den)+","+N((long)b*total,den));
    }
    private static PoQuestion PoScientific(PfData d)
    {
        int a=PfNum(d,380,1,9),b=PfNum(d,381,2,6),n=PfNum(d,382,11,23),m=8,exp=n-m,num=a;if(num<b){num*=10;exp--;}
        return new($"في نموذج تعليمي المسافة {a}×10^{n} متر والسرعة {b}×10^{m} م/ث. اكتب زمن الانتقال بالصيغة العلمية c×10^k ثانية. أدخل c,k.",N(num,b)+","+exp);
    }
    private static PoQuestion PoPower(PfData d)
    {
        int k=PfNum(d,390,2,8),b=PfNum(d,391,2,6),m=PfNum(d,392,2,5),c=PfNum(d,393,1,6);
        switch(d.Mode%4)
        {
            case 0:return new($"إذا {b}^(x+{(m-1)*k+c})={b}^({m}x+{c}) فأوجد x.",N(k));
            case 1:return new($"إذا a>0,a≠1 وكان a^{m*k+c}=a^({m}x)·a^{c} فأوجد x.",N(k));
            case 2:return new("إذا x>1 وزاد y>0 فهل x^(−y) تزداد (1)، تتناقص (−1)، أم ثابتة (0)؟","-1");
            default:return new($"هل 0^(−{k}) معرف؟ أدخل 1 لنعم أو 0 للا.","0");
        }
    }
    private static PoQuestion PoMean(PfData d)
    {
        int k=PfNum(d,400,2,5);
        return new($"الأعداد 0,b,c مع 0<b<c؛ متوسطها الحسابي يساوي {k} أمثال الوسيط. أوجد c/b.",N(3*k-1));
    }
    private static PoQuestion PoFactor(PfData d)
    {
        int a=PfNum(d,410,2,7),b=PfNonzero(d,411),c=PfNum(d,412,2,7),e=PfNonzero(d,413);
        // Ensure primitive factors; the displayed leading coefficients are positive.
        int Gcd(int x,int y){x=Math.Abs(x);y=Math.Abs(y);while(y!=0){int t=x%y;x=y;y=t;}return x;}
        int h=Gcd(a,b);a/=h;b/=h;h=Gcd(c,e);c/=h;e/=h;
        PoTerm[] p=[PoMakeTerm(a,1),PoMakeTerm(b,0,1)],q=[PoMakeTerm(c,0,0,1),PoMakeTerm(e)];
        if(d.Mode%2==1)q=[PoMakeTerm(c,1),PoMakeTerm(e)];
        var raw=PoMultiply(p,q);string rhs=d.Mode%2==0?"(Ax+By)(Cz+D)":"(Ax+By)(Cx+D)";
        return new($"حلل بالتجميع {PoPoly(raw)} إلى الصورة {rhs}. اجعل A,C موجبين والعاملين بدائيين، وأدخل A,B,C,D.",$"{a},{b},{c},{e}");
    }
    private static PoQuestion PoDimension(PfData d)
    {
        int x=PfNum(d,420,2,12),v=PfNum(d,421,2,9);
        switch(d.Mode%5)
        {
            case 0:
                int mph=10+x*5;long rounded=(long)Math.Round(mph*1609.344/3600*100,MidpointRounding.AwayFromZero);
                return new($"حوّل {mph} mi/h إلى m/s باستعمال 1 mi=1609.344 m،1 h=3600 s. قرّب إلى أقرب جزء من مئة.",N(rounded,100));
            case 1:return new($"سرعة {v*6} km/h لمدة {x} min. احسب المسافة بالمتر.",N(v*100*x));
            case 2:return new($"قطع راكب {v*x} km بسرعة {v} km/h. احسب الزمن بالدقائق.",N(x*60));
            case 3:return new($"حوّل {v*18} km/h إلى m/s بدقة.",N(v*5));
            default:return new($"احسب المسافة بالمتر وفق d=(1/2)(9.8 m/s²)({x} s)².",N(49L*x*x,10));
        }
    }
    private static PoQuestion PoGet(string f,PfData d)=>f[PoPrefix.Length..] switch
    {
        "monomial_exact"=>PoMonomial(d),"degree_classification"=>PoDegree(d),"sparse_operations"=>PoSparseQuestion(d),
        "context_linear"=>PoContext(d),"scientific_time"=>PoScientific(d),"power_reasoning"=>PoPower(d),
        "mean_median_ratio"=>PoMean(d),"factor_grouping"=>PoFactor(d),"dimensional_analysis"=>PoDimension(d),
        _=>throw new InvalidOperationException()
    };
    private static string PoSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!PoSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException("Invalid polynomial operations parameters");
        return PoGet(f,d).Answer;
    }
    private static Item PoBuild(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"seed",random.Next(10000)},{"mode",random.Next(21)},{"den",random.Next(1,4)}};
        if(!PoSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();
        var q=PoGet(f,d);return new(f,q.Prompt,q.Answer,AssessmentItemType.ShortAnswer,p);
    }
    private static bool PoVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!PoSupports(f)||!PfRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        string[] actual=CrParts(raw),expected=PoGet(f,d).Answer.Split(',');
        if(actual.Length!=expected.Length)return false;
        for(int i=0;i<actual.Length;i++)
            if(!Rational(expected[i],out long n,out long den)||!Eq(actual[i],n,den))return false;
        return true;
    }
}
