using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string RtPrefix="uae.g11.unified.u04.l05.";
    private static bool RtSupports(string? f)=>f is not null && f.StartsWith(RtPrefix,StringComparison.Ordinal) && f[RtPrefix.Length..] is "synthetic_evaluation" or "candidate_factorization" or "parameter_remainder" or "synthetic_bounds";
    private sealed record RtQuestion(string Prompt,string Answer);
    private sealed record RtEvalData(long[] P,int Den,long[] C,long[] D);
    private static RtEvalData RtEval(PfData d)
    {
        int n=2+d.Mode%7, count=1+d.Mode%3, den=d.Mode%5==4?100:d.Den;
        long[] p=Enumerable.Range(0,n+1).Select(i=>(long)(i<n && (i+d.Mode)%4==0?0:PfNonzero(d,1000+i))).ToArray();
        long[] c=Enumerable.Range(0,count).Select(i=>(long)PfNum(d,1020+i,-5,5)).ToArray();
        long[] ds=Enumerable.Range(0,count).Select(i=>(long)(d.Mode%4==3?2+i%2:1)).ToArray();
        return new(p,den,c,ds);
    }
    private static RtQuestion RtEvalQuestion(PfData d)
    {
        var e=RtEval(d);
        return new($"باستخدام التعويض التركيبي للدالة f(x)={PfPoly(e.P,e.Den)}، أوجد قيم f(c) بالترتيب عند c={string.Join("، ",e.C.Select((c,i)=>N(c,e.D[i])))}. أدخل البواقي الدقيقة بالترتيب.",
            string.Join(",",e.C.Select((c,i)=>N((long)PeEvalScaled(e.P,c,e.D[i]),e.Den*(long)BigInteger.Pow(e.D[i],e.P.Length-1)))));
    }
    private static bool RtEvalVerify(PfData d,string[] q)
    {
        var e=RtEval(d);
        if(q.Length!=e.C.Length || !PgReadSlots(q,out var nums,out var dens))return false;
        for(int i=0;i<q.Length;i++)
            if(nums[i]*e.Den*BigInteger.Pow(e.D[i],e.P.Length-1)!=dens[i]*PeEvalScaled(e.P,e.C[i],e.D[i]))return false;
        return true;
    }
    private static bool RtDivide(long[] p,long[] f,out long[] quotient)
    {
        quotient=[];
        if(f.Length<2||p.Length<f.Length||f[^1]==0)return false;
        long[] a=p.ToArray(),b=new long[p.Length-f.Length+1];
        for(int j=b.Length-1;j>=0;j--)
        {
            long v=a[j+f.Length-1];
            if(v%f[^1]!=0)return false;
            b[j]=v/f[^1];
            for(int i=0;i<f.Length;i++)a[i+j]-=b[j]*f[i];
        }
        if(a.Any(v=>v!=0))return false;
        quotient=b;return true;
    }
    private sealed record RtFactorData(long[] P,long[][] Candidates,int Power);
    private static RtFactorData RtFactor(PfData d)
    {
        int a=PfNum(d,1050,1,4),b=PfNum(d,1051,1,4),r=2*PfNum(d,1052,1,3)+1;
        long[] l=[-a,1],m=[b,1],n=[-r,2],h=[a+1,0,1],bad=[-a-b-9,1],bad2=[a+b+10,1];
        var e=(d.Mode%7) switch
        {
            0=>(PfMul(PfMul(l,m),n),new[]{l}),
            1=>(PfMul(PfMul(l,m),h),new[]{l,bad}),
            2=>(PfMul(PfMul(l,m),n),new[]{bad,bad2}),
            3=>(PfMul(PfMul(l,m),n),new[]{n,m}),
            4=>(PfMul(PfMul(l,m),h),new[]{PfMul(l,m)}),
            5=>(PfMul(PfMul(l,l),PfMul(m,h)),new[]{l,m}),
            _=>(PfMul(PfMul(l,m),n),new[]{m})
        };
        return new(e.Item1,e.Item2,d.Mode%7==6?2+d.Mode%3:1);
    }
    private static (long[] Flags,long[] Q) RtFactorAnswer(RtFactorData e)
    {
        long[] q=e.P;var flags=new List<long>();
        foreach(var f in e.Candidates)
        {
            bool yes=RtDivide(q,f,out var next);flags.Add(yes?1:0);if(yes)q=next;
        }
        return (flags.ToArray(),q);
    }
    private static string RtForm(long[] p,int power)
    {
        if(power==1)return PfPoly(p);
        return System.Text.RegularExpressions.Regex.Replace(PfPoly(p),@"x(?:\^(\d+))?",m=>"x^("+((m.Groups[1].Success?int.Parse(m.Groups[1].Value):1)==1?"n":m.Groups[1].Value+"n")+")");
    }
    private static RtQuestion RtFactorQuestion(PfData d)
    {
        var e=RtFactor(d);var a=RtFactorAnswer(e);
        string intro=e.Power==1?"":"حيث n عدد صحيح موجب، ضع u=x^n. ";
        return new($"{intro}للدالة {RtForm(e.P,e.Power)} اختبر العوامل بالترتيب {string.Join("، ",e.Candidates.Select(f=>"("+RtForm(f,e.Power)+")"))}. أدخل 1 للعامل و0 لغير العامل، ثم معاملات خارج القسمة بعد حذف العوامل المقبولة من الدرجة {e.P.Length-1} إلى الثابت (بما في ذلك الأصفار البادئة){(e.Power==1?"":" في u")}.",
            PgSlots(a.Flags.Concat(Enumerable.Repeat(0L,e.P.Length-a.Q.Length)).Concat(a.Q.Reverse())));
    }
    private static bool RtFactorVerify(PfData d,string[] q)
    {
        var e=RtFactor(d);int k=e.Candidates.Length;
        if(!PeInts(q,k+e.P.Length,out var v))return false;
        long[] remainder=e.P,divisor=[1];
        for(int i=0;i<k;i++)
        {
            bool divides=RtDivide(remainder,e.Candidates[i],out var next);
            if(v[i]!=(divides?1:0))return false;
            if(divides){remainder=next;divisor=PfMul(divisor,e.Candidates[i]);}
        }
        var a=v.Skip(k).Reverse().ToArray();
        if(a.Any(x=>Math.Abs(x)>1000000))return false;
        var prod=PfMul(divisor,a);
        return Enumerable.Range(0,prod.Length).All(i=>prod[i]==(i<e.P.Length?e.P[i]:0));
    }
    private sealed record RtParamData(string Prompt,long[] P,long[] W,long C,long R,long[] K,int Kind);
    private static RtParamData RtParam(PfData d)
    {
        int mode=d.Mode%7,a=PfNum(d,1090,1,4),b=PfNum(d,1091,1,4)+5;
        if(mode==5)
        {
            long r=d.Mode%2==0?0:3;long[] p=[a*b+r,a+b,1];
            return new($"أوجد قيم k بحيث يكون باقي قسمة {PfPoly(p)} على x+k مساويًا {r}. أدخل القيم تصاعديًا.",p,[],0,r,[a,b],1);
        }
        if(mode==6)
        {
            long[] roots=[-a,1,b];long s=roots.Sum(),t=roots[0]*roots[1]+roots[0]*roots[2]+roots[1]*roots[2],p=roots[0]*roots[1]*roots[2];
            return new($"إذا كان x−d عاملًا للدالة f(x)=({s+1})x²−dx+({-t}−d²)x+({p})، أوجد جميع قيم d الحقيقية تصاعديًا.",[p,-t,s,-1],[],0,0,roots,2);
        }
        int n=2+mode,c=mode%2==0?a:-a,k=PfNonzero(d,1092),j=mode%3,r0=mode%2==0?0:3;
        long[] v=Enumerable.Range(0,n+1).Select(i=>(long)PfNonzero(d,1100+i)).ToArray(),w=new long[n+1];w[j]=1;
        v[j]=0;v[0]+=r0-PgValue(v,c)-k*PgValue(w,c);
        return new($"أوجد k حتى يكون باقي قسمة ({PfPoly(v)})+k({PfPoly(w)}) على ({PfPoly([-c,1])}) مساويًا {r0}.",v,w,c,r0,[k],0);
    }
    private static RtQuestion RtParamQuestion(PfData d){var e=RtParam(d);return new(e.Prompt,PgSlots(e.K));}
    private static bool RtParamVerify(PfData d,string[] q)
    {
        var e=RtParam(d);
        if(q.Length!=e.K.Length||!PgReadSlots(q,out var nums,out var dens))return false;
        for(int i=0;i<q.Length;i++)
        {
            if(i>0&&nums[i]*dens[i-1]<=nums[i-1]*dens[i])return false;
            if(e.Kind==0)
            {
                if((BigInteger)PgValue(e.P,e.C)*dens[i]+(BigInteger)PgValue(e.W,e.C)*nums[i]!=e.R*dens[i])return false;
            }
            else
            {
                var a=e.Kind==1?-nums[i]:nums[i];
                if(PeEvalScaled(e.P,a,dens[i])!=(BigInteger)e.R*BigInteger.Pow(dens[i],e.P.Length-1))return false;
            }
        }
        return true;
    }
    private sealed record RtBoundData(long[] P,int C);
    private static RtBoundData RtBound(PfData d)
    {
        int a=PfNum(d,1140,1,4),b=PfNum(d,1141,1,4);long[] p=PfMul([-a,1],[b,1]);
        if(d.Mode%3!=0)p=PfMul(p,[0,1]);
        if(d.Mode%3==2)p=PfMul(p,[1,0,1]);
        int c=(d.Mode%4) switch{0=>a+1,1=>-b-1,2=>0,_=>a-1};
        return new(p,c);
    }
    private static long RtSign(long[] row,int c)=>c>0&&row.All(v=>v>=0)?1:c<0&&row.Select((v,i)=>i%2==0?v>=0:v<=0).All(v=>v)?-1:0;
    private static RtQuestion RtBoundQuestion(PfData d)
    {
        var e=RtBound(d);var row=e.P.Reverse().ToArray();
        for(int i=1;i<row.Length;i++)row[i]+=e.C*row[i-1];
        return new($"اقسم f(x)={PfPoly(e.P)} تركيبيًا عند c={e.C}. أدخل الصف الأخير بالترتيب من المعامل الرئيس إلى الباقي، ثم 1 إذا ثبت حد أعلى، أو −1 إذا ثبت حد أدنى، أو 0 إذا لم يثبت أي منهما بهذه القاعدة.",PgSlots(row.Append(RtSign(row,e.C))));
    }
    private static bool RtBoundVerify(PfData d,string[] q)
    {
        var e=RtBound(d);if(!PeInts(q,e.P.Length+1,out var v))return false;
        var row=v.Take(e.P.Length).ToArray();
        if(row[0]!=e.P[^1])return false;
        for(int i=1;i<row.Length;i++)if((BigInteger)row[i]-(BigInteger)e.C*row[i-1]!=e.P[^(i+1)])return false;
        return v[^1]==RtSign(row,e.C);
    }
    private static RtQuestion RtGet(string f,PfData d)=>f[RtPrefix.Length..] switch
    {
        "synthetic_evaluation"=>RtEvalQuestion(d),"candidate_factorization"=>RtFactorQuestion(d),"parameter_remainder"=>RtParamQuestion(d),"synthetic_bounds"=>RtBoundQuestion(d),_=>throw new InvalidOperationException()
    };
    private static Item RtBuild(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"seed",random.Next(10000)},{"mode",random.Next(21)},{"den",random.Next(1,4)}};
        if(!RtSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();
        var e=RtGet(f,d);return new(f,e.Prompt,e.Answer,AssessmentItemType.ShortAnswer,p);
    }
    private static string RtSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!RtSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();return RtGet(f,d).Answer;
    }
    private static bool RtVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!RtSupports(f)||!PfRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        var q=CrParts(raw);
        return f[RtPrefix.Length..] switch{"synthetic_evaluation"=>RtEvalVerify(d,q),"candidate_factorization"=>RtFactorVerify(d,q),"parameter_remainder"=>RtParamVerify(d,q),"synthetic_bounds"=>RtBoundVerify(d,q),_=>false};
    }
}
