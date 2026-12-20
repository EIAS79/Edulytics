using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string ZrPrefix="uae.g11.unified.u04.l06.";
    private const string ZrNextPrefix="uae.g11.unified.u04.l07.";
    private static bool ZrSupports(string? f)=>f is not null && ((f.StartsWith(ZrPrefix,StringComparison.Ordinal) && f[ZrPrefix.Length..] is "rational_candidate_set" or "all_roots_exact" or "polynomial_from_roots" or "descartes_counts") ||
        f==ZrNextPrefix+"rational_actual_set" || f==ZrNextPrefix+"review_ordered_places");
    private sealed record ZrRoot(long A,long B,long M,long D);
    private sealed record ZrQuestion(string Prompt,string Answer);
    private static ZrRoot ZrRat(long a,long d)
    {
        long g=PeGcd(a,d);return new(a/g,0,0,d/g);
    }
    private static ZrRoot[] ZrRoots(PfData d)
    {
        int a=PfNum(d,1201,1,4),b=PfNum(d,1202,1,4),h=PfNum(d,1203,-3,3),j=PfNum(d,1204,1,3);
        ZrRoot r=ZrRat(a,d.Mode%3==0?1:2),s=ZrRat(-b,1);
        ZrRoot z=new(h,j,-1,1),w=z with {B=-j};
        long m=new long[]{2,3,5,7}[d.Mode%4];ZrRoot t=new(h,1,m,1),u=t with {B=-1};
        return (d.Mode%7) switch
        {
            0=>[r,s],
            1=>[r,z,w],
            2=>[r,r,z,w],
            3=>[r,s,t,u],
            4=>[r,s,z,w,t,u],
            5=>[z,w,t,u],
            _=>[r,s,s,z,w]
        };
    }
    private static long[] ZrPrimitive(long[] p)
    {
        long g=0;foreach(long x in p)g=PeGcd(g,x);
        return p.Select(x=>x/g*(p[^1]<0?-1:1)).ToArray();
    }
    private static bool ZrValid(ZrRoot r)
    {
        if(r.A < -12||r.A>12||r.B < -12||r.B>12||r.D<1||r.D>12)return false;
        if(r.B==0)return r.M==0&&PeGcd(r.A,r.D)==1;
        return r.M is 2 or 3 or 5 or 7 or -1 or -2 or -3 or -5 or -7
            && PeGcd(PeGcd(r.A,r.B),r.D)==1;
    }
    private static bool ZrPolynomial(IEnumerable<ZrRoot> input,out long[] result)
    {
        result=[1];var roots=input.ToList();
        if(roots.Any(r=>!ZrValid(r)))return false;
        while(roots.Count>0)
        {
            var r=roots[0];roots.RemoveAt(0);long[] f;
            if(r.B==0)f=[-r.A,r.D];
            else
            {
                int i=roots.FindIndex(x=>x==(r with {B=-r.B}));
                if(i<0)return false;roots.RemoveAt(i);
                f=[r.A*r.A-r.B*r.B*r.M,-2*r.A*r.D,r.D*r.D];
            }
            result=PfMul(result,ZrPrimitive(f));
        }
        result=ZrPrimitive(result);return true;
    }
    private static bool ZrSame(long[] a,long[] b)
        =>a.Length==b.Length&&a[^1]!=0&&b[^1]!=0&&a.Select((v,i)=>(BigInteger)v*b[^1]==(BigInteger)b[i]*a[^1]).All(x=>x);
    private static string ZrRootSlots(IEnumerable<ZrRoot> roots)=>PgSlots(roots.SelectMany(r=>new[]{r.A,r.B,r.M,r.D}));
    private const string ZrNotation="مثّل كل جذر (a+b√m)/d بأربعة أعداد صحيحة a,b,m,d، d موجب، والمقادير مختزلة، وm خال من عوامل مربعة (m=−1 يعني i). للجذر النسبي استعمل b=m=0. افصل الخانات بفاصلة، وكرر الجذر بحسب تكراره.";
    private static long[] ZrPoly(PfData d)
    {
        if(!ZrPolynomial(ZrRoots(d),out var p))throw new InvalidOperationException();
        return p;
    }
    private static IEnumerable<long> ZrDivisors(long n)
    {
        n=Math.Abs(n);for(long i=1;i<=n/i;i++)if(n%i==0){yield return i;if(i!=n/i)yield return n/i;}
    }
    private static (long N,long D)[] ZrCandidates(long[] p)
    {
        var set=new HashSet<(long N,long D)>();
        foreach(long n in ZrDivisors(p[0]))foreach(long den in ZrDivisors(p[^1]))
        {
            long g=PeGcd(n,den);set.Add((n/g,den/g));set.Add((-n/g,den/g));
        }
        return set.OrderBy(x=>(decimal)x.N/x.D).ToArray();
    }
    private static ZrQuestion ZrCandidateQuestion(PfData d)
    {
        var p=ZrPoly(d);return new($"اكتب جميع الأصفار النسبية المحتملة لكثيرة الحدود {PfPoly(p)} وفق نظرية الصفر النسبي. أدخل الكسور المختلفة تصاعديًا، مفصولة بفواصل.",
            string.Join(",",ZrCandidates(p).Select(x=>N(x.N,x.D))));
    }
    private static bool ZrCandidateVerify(PfData d,string[] q)
    {
        var p=ZrPoly(d);if(!PgReadSlots(q,out var nums,out var dens)||q.Length!=ZrCandidates(p).Length)return false;
        for(int i=0;i<q.Length;i++)
        {
            if(nums[i]==0||dens[i]<=0||BigInteger.GreatestCommonDivisor(nums[i],dens[i])!=1||p[0]%nums[i]!=0||p[^1]%dens[i]!=0)return false;
            if(i>0&&nums[i]*dens[i-1]<=nums[i-1]*dens[i])return false;
        }
        return true;
    }
    private static ZrQuestion ZrAllQuestion(PfData d)
    {
        var roots=ZrRoots(d);var p=ZrPoly(d);
        string hint=d.Mode%3==2?$" أحد الأصفار ممثل بالخانات ({ZrRootSlots(roots.Take(1))}).":"";
        return new($"أوجد جميع أصفار f(x)={PfPoly(p)} في الأعداد المركبة، مع التكرار، بالتحليل والقسمة.{hint} {ZrNotation} ترتيب الجذور غير مهم.",ZrRootSlots(roots));
    }
    private static bool ZrAllVerify(PfData d,string[] q)
    {
        long[] p=ZrPoly(d);
        if(!PeInts(q,4*(p.Length-1),out var v))return false;
        var roots=Enumerable.Range(0,v.Length/4).Select(i=>new ZrRoot(v[i*4],v[i*4+1],v[i*4+2],v[i*4+3]));
        return ZrPolynomial(roots,out var candidate)&&ZrSame(candidate,p);
    }
    private static ZrQuestion ZrConstructQuestion(PfData d)
    {
        var roots=ZrRoots(d);var shown=roots.Where(r=>r.B>=0).ToArray();
        // Keep real irrational conjugates implicit only because integer coefficients are required.
        return new($"اكتب كثيرة حدود صحيحة المعاملات بأقل درجة ممكنة، معاملها الرئيس موجب والقاسم المشترك لمعاملاتها 1، تشمل الأصفار التالية (كل أربع خانات تمثل جذرًا): {ZrRootSlots(shown)}. {ZrNotation} أضف المرافق اللازم؛ أدخل معاملات كثيرة الحدود تنازليًا من الرئيس إلى الثابت.",
            PgSlots(ZrPoly(d).Reverse()));
    }
    private static bool ZrConstructVerify(PfData d,string[] q)
    {
        var roots=ZrRoots(d);int degree=roots.Length;
        if(!PeInts(q,degree+1,out var v)||v[0]<=0||v.Any(x=>x < -10000000||x>10000000))return false;
        long g=0;foreach(var n in v)g=PeGcd(g,n);
        if(g!=1)return false;
        // Exact substitution in each quadratic extension, independently of expansion.
        foreach(var r in roots)
        {
            BigInteger a=0,b=0,den=1;
            foreach(long c in v)
            {
                var aa=a*r.A+b*r.B*r.M;var bb=a*r.B+b*r.A;den*=r.D;
                a=aa+c*den;b=bb;
            }
            // Horner over scaled values: start at zero with denominator 1, each step multiplies by (A+B√M)/D.
            if(a!=0||b!=0)
            {
                // A zero of the primitive polynomial must give exact zero in both components.
                return false;
            }
        }
        // Verify multiplicities, not merely distinct root membership.
        return ZrPolynomial(roots,out var p)&&ZrSame(p,v.Reverse().ToArray());
    }
    private static long[] ZrDescPoly(PfData d)
    {
        int n=3+d.Mode%4;
        var p=Enumerable.Range(0,n+1).Select(i=>(long)(i<n&&(i+d.Mode)%5==0?0:PfNonzero(d,1250+i))).ToArray();
        if(d.Mode%5==1){p[0]=0;p[1]=0;}return p;
    }
    private static (int Positive,int Negative,int Zero,int Degree) ZrCounts(long[] p)
    {
        int zero=Array.FindIndex(p,v=>v!=0);
        int Changes(bool negate)
        {
            int prev=0,count=0;
            for(int i=p.Length-1;i>=zero;i--)
            {
                int sign=Math.Sign(p[i])*(negate&&i%2!=0?-1:1);
                if(sign==0)continue;if(prev!=0&&sign!=prev)count++;prev=sign;
            }
            return count;
        }
        return (Changes(false),Changes(true),zero,p.Length-1);
    }
    private static List<long[]> ZrOptions(long[] p)
    {
        var c=ZrCounts(p);var rows=new List<long[]>();
        for(int j=c.Positive;j>=0;j-=2)for(int k=c.Negative;k>=0;k-=2)
        {
            int n=c.Degree-c.Zero-j-k;if(n>=0&&n%2==0)rows.Add([j,k,c.Zero,n]);
        }
        return rows;
    }
    private static ZrQuestion ZrDescQuestion(PfData d)
    {
        var p=ZrDescPoly(d);return new($"باستخدام قاعدة ديكارت ونظرية الجبر الأساسية، اذكر كل توزيعات أعداد الأصفار الممكنة للدالة {PfPoly(p)}. كل توزيع أربع خانات: الموجبة، السالبة، الصفرية مع التكرار، غير الحقيقية. اكتب جميع التوزيعات مفصولة بفواصل دون تكرار.",
            PgSlots(ZrOptions(p).SelectMany(x=>x)));
    }
    private static bool ZrDescVerify(PfData d,string[] q)
    {
        var p=ZrDescPoly(d);var c=ZrCounts(p);
        if(!PeInts(q,4*ZrOptions(p).Count,out var v))return false;
        var seen=new HashSet<(long,long,long,long)>();
        for(int i=0;i<v.Length;i+=4)
        {
            long a=v[i],b=v[i+1],z=v[i+2],n=v[i+3];
            if(a<0||a>c.Positive||b<0||b>c.Negative||z!=c.Zero||n<0||n>c.Degree||n%2!=0||
               (c.Positive-a)%2!=0||(c.Negative-b)%2!=0||a+b+z+n!=c.Degree||!seen.Add((a,b,z,n)))return false;
        }
        return true;
    }
    private static long[] ZrActualPoly(PfData d)
    {
        var p=ZrPoly(d);
        return d.Mode%5==1?new long[]{0}.Concat(p).ToArray():p;
    }
    private static (long N,long D)[] ZrActualSet(long[] p)
    {
        int z=Array.FindIndex(p,v=>v!=0);
        var q=p.Skip(z).ToArray();
        var roots=ZrCandidates(q).Where(r=>PeEvalScaled(q,r.N,r.D)==0).ToList();
        if(z>0)roots.Add((0,1));
        return roots.OrderBy(r=>(decimal)r.N/r.D).ToArray();
    }
    private static ZrQuestion ZrActualQuestion(PfData d)
    {
        var p=ZrActualPoly(d);var roots=ZrActualSet(p);
        return new($"أوجد جميع الأصفار النسبية الفعلية المختلفة للدالة f(x)={PfPoly(p)}. استخرج قوة x إن وجدت، ثم اختبر المرشحين. اكتب الأصفار تصاعديًا مفصولة بفواصل، أو «لا يوجد».",
            roots.Length==0?"لا يوجد":string.Join(",",roots.Select(r=>N(r.N,r.D))));
    }
    private static bool ZrActualVerify(PfData d,string? raw)
    {
        if(string.IsNullOrWhiteSpace(raw))return false;
        var p=ZrActualPoly(d);int count=ZrActualSet(p).Length;
        if(count==0)return raw.Trim() is "لا يوجد" or "لا توجد" or "none";
        var q=CrParts(raw);
        if(q.Length!=count||!PgReadSlots(q,out var nums,out var dens))return false;
        for(int i=0;i<q.Length;i++)
        {
            if(dens[i]<=0||PeEvalScaled(p,nums[i],dens[i])!=0)return false;
            if(i>0&&nums[i]*dens[i-1]<=nums[i-1]*dens[i])return false;
        }
        return true;
    }
    private static ZrQuestion ZrPlacesQuestion(PfData d)
    {
        int n=PfNum(d,1280,5,12);
        return new($"تتنافس {n} فرق؛ بكم طريقة يمكن ترتيب الفرق الثلاثة الأولى دون تكرار؟",N((long)n*(n-1)*(n-2)));
    }
    private static bool ZrPlacesVerify(PfData d,string[] q)
    {
        int n=PfNum(d,1280,5,12);
        return q.Length==1&&Eq(q[0],(long)n*(n-1)*(n-2));
    }
    private static ZrQuestion ZrGet(string f,PfData d)=>f[ZrPrefix.Length..] switch
    {
        "rational_candidate_set"=>ZrCandidateQuestion(d),"all_roots_exact"=>ZrAllQuestion(d),
        "polynomial_from_roots"=>ZrConstructQuestion(d),"descartes_counts"=>ZrDescQuestion(d), "rational_actual_set"=>ZrActualQuestion(d),"review_ordered_places"=>ZrPlacesQuestion(d),_=>throw new InvalidOperationException()
    };
    private static Item ZrBuild(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"seed",random.Next(10000)},{"mode",random.Next(21)},{"den",random.Next(1,4)}};
        if(!ZrSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();var q=ZrGet(f,d);
        return new(f,q.Prompt,q.Answer,AssessmentItemType.ShortAnswer,p);
    }
    private static string ZrSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!ZrSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();return ZrGet(f,d).Answer;
    }
    private static bool ZrVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!ZrSupports(f)||!PfRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        if(f==ZrNextPrefix+"rational_actual_set")return ZrActualVerify(d,raw);
        var q=CrParts(raw);
        return f[ZrPrefix.Length..] switch{"review_ordered_places"=>ZrPlacesVerify(d,q),"rational_candidate_set"=>ZrCandidateVerify(d,q),"all_roots_exact"=>ZrAllVerify(d,q),"polynomial_from_roots"=>ZrConstructVerify(d,q),"descartes_counts"=>ZrDescVerify(d,q),_=>false};
    }
}
