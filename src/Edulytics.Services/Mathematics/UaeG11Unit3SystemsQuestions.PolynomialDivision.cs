using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;
namespace Edulytics.Services.Mathematics;
internal static partial class UaeG11Unit3SystemsQuestions
{
    const string PdPrefix="uae.g11.unified.u04.l02.";
    private static bool PdSupports(string? f)=>f?.StartsWith(PdPrefix,StringComparison.Ordinal)==true && f[PdPrefix.Length..] is "quotient_remainder" or "monomial_division" or "synthetic_table" or "context_division" or "difference_powers" or "successive_synthetic";
    private sealed record PdQuestion(string Prompt,string Answer);
    private static long[] PdProduct(long[] a,long[] b)
    {
        var c=new long[a.Length+b.Length-1];
        for(int i=0;i<a.Length;i++)for(int j=0;j<b.Length;j++)c[i+j]+=a[i]*b[j];
        return c;
    }
    private static string PdSlots(IEnumerable<long> a,long den=1)=>string.Join(",",a.Select(x=>N(x,den)));
    private static (long[] P,long[] D,long[] Q,long[] R,int Den) PdData(PfData d,bool syn)
    {
        int deg=syn?1:1+d.Mode%3,qn=2+(d.Mode/3)%4;
        long[] dv=new long[deg+1],q=new long[qn],r=new long[deg];
        for(int i=0;i<deg;i++)dv[i]=PfNonzero(d,500+i);
        dv[deg]=d.Mode%4==0?1:PfNonzero(d,504);
        for(int i=0;i<qn;i++)q[i]=i<qn-1&&d.Mode%5==0?0:PfNonzero(d,510+i);
        for(int i=0;i<deg;i++)r[i]=d.Mode%4==0?0:PfNum(d,520+i,-5,5);
        var p=PdProduct(dv,q);
        for(int i=0;i<deg;i++)p[i]+=r[i];
        return(p,dv,q,r,d.Den);
    }
    private static PdQuestion PdDivision(PfData d,bool syn)
    {
        var t=PdData(d,syn);
        return new($"اقسم ({PfPoly(t.P,t.Den)}) على ({PfPoly(t.D)}). استعمل {(syn?"القسمة التركيبية بعد التطبيع عند الحاجة":"القسمة المطولة")}. أدخل معاملات الخارج تنازليًا ({t.Q.Length} خانات) ثم معاملات الباقي تنازليًا ({t.R.Length} خانات). ضع صفرًا للقوى الغائبة.",PdSlots(t.Q.Reverse().Concat(t.R.Reverse()),t.Den));
    }
    private static PdQuestion PdMono(PfData d)
    {
        int k=PfNonzero(d,540),a=1+d.Mode%3,b=1+d.Mode%2;
        long[] c=[PfNonzero(d,541),PfNonzero(d,542),PfNonzero(d,543)];
        int[] x=[a+2,a+1,a-1],y=[b+1,b,b+2];
        string Term(long n,int u,int v)=>$"({n})x^{u}y^{v}";
        return new($"بسّط ({string.Join("+",c.Select((n,i)=>Term(n,x[i],y[i])))})/({k}x^{a}y^{b})، حيث x,y≠0. أدخل معاملات الحدود بالترتيب للأجزاء x²y ، x ، y²/x.",PdSlots(c,k));
    }
    private static PdQuestion PdContext(PfData d)
    {
        int u=PfNum(d,550,3,12),v=PfNum(d,551,2,8),w=PfNum(d,552,10,40);
        return (d.Mode%6) switch
        {
            0=>new($"توفر b مصابيح ({u}b−b²) وحدة طاقة، b>0. أوجد معاملات المتوسط على صورة mb+c، بالترتيب m,c.",$"-1,{u}"),
            1=>new($"ينتج w عاملًا (−w²+{u}w+{v*100}) قطعة. المتوسط على صورة aw+b+c/w. أدخل a,b,c.",$"-1,{u},{v*100}"),
            2=>new($"مساحة غلاف ارتفاعه {v}x هي {v*u}x²+{2*v*w}x. مجموع عرض الوجهين والظهر {u}x. ما عرض كل طية متساوية؟",$"{w}"),
            3=>new($"P=(x+{u})(x²+{v}x+{w}) وI=x+{u}. أوجد معاملات الجهد P/I من الدرجة الثانية إلى الثابت.",$"1,{v},{w}"),
            4=>new($"اضرب n في {u-1} ثم أضف n و{u*v} واقسم على n+{v}، حيث n≠−{v}. ما الناتج؟",$"{u}"),
            _=>new($"نموذج الاشتراكات N={u*100}a²/(a²+{v*v}) حيث a بمئات الدراهم. أوجد خارج القسمة والباقي ثم عدد الاشتراكات عند إنفاق {v*100} درهم. أدخل القيم الثلاث.",$"{u*100},{-u*100*v*v},{u*50}")
        };
    }
    private static PdQuestion PdDifference(PfData d)
    {
        int n=2+d.Mode%5;
        return new($"بسّط (x^{n}−y^{n})/(x−y)، x≠y. أدخل معاملات الحدود x^{n-1}, x^{n-2}y, …, y^{n-1} بالترتيب.",string.Join(",",Enumerable.Repeat("1",n)));
    }
    private static PdQuestion PdSuccessive(PfData d)
    {
        int a=-PfNum(d,560,2,6),b=PfNum(d,561,1,3),c=PfNum(d,562,4,8);
        long[] dv=PdProduct(PdProduct([-a,1],[-b,1]),[-c,1]);
        long[] q=[PfNonzero(d,563),PfNonzero(d,564),PfNonzero(d,565),PfNonzero(d,566)];
        return new($"اقسم ({PfPoly(PdProduct(dv,q))}) على ({PfPoly(dv)}) باستعمال القسمة التركيبية المتتالية عند الجذور {a}،{b}،{c}. أدخل معاملات الخارج تنازليًا والباقي النهائي.",PdSlots(q.Reverse().Concat(new long[]{0})));
    }
    private static PdQuestion PdGet(string f,PfData d)=>f[PdPrefix.Length..] switch
    {
        "quotient_remainder"=>PdDivision(d,false),"synthetic_table"=>PdDivision(d,true),
        "monomial_division"=>PdMono(d),"context_division"=>PdContext(d),
        "difference_powers"=>PdDifference(d),"successive_synthetic"=>PdSuccessive(d),_=>throw new InvalidOperationException()
    };
    private static string PdSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!PdSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();
        return PdGet(f,d).Answer;
    }
    private static Item PdBuild(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"seed",random.Next(10000)},{"mode",random.Next(21)},{"den",random.Next(1,4)}};
        if(!PdSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();
        var q=PdGet(f,d);return new(f,q.Prompt,q.Answer,AssessmentItemType.ShortAnswer,p);
    }
    private static bool PdVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!PdSupports(f)||!PfRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        string[] actual=CrParts(raw);
        if(f==PdPrefix+"quotient_remainder"||f==PdPrefix+"synthetic_table")
        {
            var t=PdData(d,f.EndsWith("synthetic_table",StringComparison.Ordinal));
            int qn=t.Q.Length,rn=t.R.Length;
            if(actual.Length!=qn+rn)return false;
            long[] ns=new long[actual.Length],ds=new long[actual.Length];
            BigInteger scale=1;
            for(int i=0;i<actual.Length;i++){if(!Rational(actual[i],out ns[i],out ds[i])||ds[i]==0)return false;scale*=ds[i];}
            for(int k=0;k<t.P.Length;k++)
            {
                BigInteger sum=0;
                for(int j=0;j<qn;j++)
                {
                    int pow=qn-1-j,di=k-pow;
                    if(di>=0&&di<t.D.Length)sum+=(BigInteger)t.D[di]*ns[j]*(scale/ds[j]);
                }
                if(k<rn){int j=qn+rn-1-k;sum+=(BigInteger)ns[j]*(scale/ds[j]);}
                if(sum*t.Den!=(BigInteger)t.P[k]*scale)return false;
            }
            return true;
        }
        var expected=PdGet(f,d).Answer.Split(',');
        if(actual.Length!=expected.Length)return false;
        for(int i=0;i<actual.Length;i++)if(!Rational(expected[i],out long n,out long den)||!Eq(actual[i],n,den))return false;
        return true;
    }
}
