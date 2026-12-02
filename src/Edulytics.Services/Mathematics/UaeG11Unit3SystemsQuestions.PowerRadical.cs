using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string PrPrefix="uae.g11.unified.u05.l01.";
    private static bool PrSupports(string? f)=>NrSupports(f) || f is not null && f.StartsWith(PrPrefix,StringComparison.Ordinal) && f[PrPrefix.Length..] is "power_profile" or "radical_domain_range" or "radical_inequality_membership" or "radical_equation_set" or "radical_interval";
    private sealed record PrQuestion(string Prompt,string Answer);
    private static (int A,int P,int Q) PrPower(PfData d)
    {
        (int p,int q) = new (int,int)[]{(2,1),(3,1),(4,1),(-2,1),(-3,1),(1,2),(3,2),(2,3),(5,3),(-1,2),(-2,3),(-3,4),(-1,3),(5,4),(1,5),(2,5),(7,3),(-4,5),(-5,1),(6,1),(7,4)}[d.Mode];
        int a=PfNum(d,1401,1,6)*(d.Seed%2==0?1:-1);
        return (a,p,q);
    }
    private static int PrDomain(int p,int q)=>q%2==1?(p>0?0:1):(p>0?2:3);
    private static int PrRange(int a,int p,int q)=>q%2==1&&Math.Abs(p)%2==1?(p>0?0:1):(a>0?(p>0?2:3):(p>0?4:5));
    private static long[] PrPowerAnswer(int a,int p,int q)
    {
        int right=Math.Sign(a*p),left=q%2==0?0:(p%2==0?-right:right);
        return [PrDomain(p,q),PrRange(a,p,q),q%2==0?0:p%2==0?1:2,left,right,p>0?1:0,p<0?1:0];
    }
    private static PrQuestion PrPowerQuestion(PfData d)
    {
        var (a,p,q)=PrPower(d);
        return new($"حلل f(x)={a}x^({p}/{q}). اكتب 7 خانات: رمز المجال، رمز المدى، التناظر، الرتابة يسار الصفر، الرتابة يمينه، وجود مقطع الأصل، وجود خطي التقارب x=0 وy=0. رموز المجال والمدى: 0=ℝ،1=ℝ دون الصفر،2=[0,∞)،3=(0,∞)،4=(−∞,0]،5=(−∞,0). التناظر 0=لا،1=زوجية،2=فردية. الرتابة 1=تزايد،−1=تناقص،0=غير معرّف. الخانتان الأخيرتان 1=نعم،0=لا.",string.Join(",",PrPowerAnswer(a,p,q)));
    }
    private static bool PrPowerVerify(PfData d,string[] q)
    {
        if(!PeInts(q,7,out var v))return false;
        var (a,p,n)=PrPower(d);
        bool negativeAllowed=n%2!=0,zeroAllowed=p>0,opposite=negativeAllowed&&p%2!=0;
        int domain=negativeAllowed?(zeroAllowed?0:1):(zeroAllowed?2:3);
        int range=opposite?(zeroAllowed?0:1):(a>0?(zeroAllowed?2:3):(zeroAllowed?4:5));
        return v[0]==domain&&v[1]==range&&v[2]==(negativeAllowed?(opposite?2:1):0)&&v[4]==Math.Sign(a*p)&&v[3]==(negativeAllowed?(opposite?v[4]:-v[4]):0)&&v[5]==(zeroAllowed?1:0)&&v[6]==(zeroAllowed?0:1);
    }
    private static (int A,int B,int H,int K) PrRad(PfData d)
    {
        int a=PfNum(d,1411,1,5)*(d.Mode%2==0?1:-1),b=PfNum(d,1412,1,4)*(d.Mode%3==0?-1:1);
        return (a,b,PfNum(d,1413,-6,6),PfNum(d,1414,-6,6));
    }
    private static string PrExpr(int a,int b,int h,int k)=>$"{a}√({b}(x-({h})))+({k})";
    private static PrQuestion PrRadQuestion(PfData d)
    {
        var (a,b,h,k)=PrRad(d);
        return new($"لدالة f(x)={PrExpr(a,b,h,k)}، اكتب 5 خانات: بداية المجال h، اتجاه المجال (1 يمين،−1 يسار)، بداية المدى k، اتجاه المدى (1 أعلى،−1 أسفل)، الرتابة (1 تزايد،−1 تناقص).",string.Join(",",new[]{h,Math.Sign(b),k,Math.Sign(a),Math.Sign(a*b)}));
    }
    private static bool PrRadVerify(PfData d,string[] q)
    {
        if(!PeInts(q,5,out var v))return false;
        var (a,b,h,k)=PrRad(d);
        return v[0]==h&&v[2]==k&&(v[1] is 1 or -1)&&(v[3] is 1 or -1)&&b*v[1]>0&&a*v[3]>0&&v[4]==v[1]*v[3];
    }
    private static (int A,int H,int K,int B,int Op,(int X,int Y)[] Points) PrIneq(PfData d)
    {
        var (a,b,h,k)=PrRad(d);
        // Keep exact boundary values by choosing unit radicand coefficient.
        b=Math.Sign(b);int op=d.Mode%4;
        return (a,h,k,b,op,[(h-b,k),(h,k),(h,k+1),(h,k-1),(h+b*4,k+2*a),(h+b*4,k+2*a+1),(h+b*4,k+2*a-1)]);
    }
    private static bool PrAccept(int a,int h,int k,int b,int op,int x,int y)
    {
        int r=b*(x-h);if(r<0)return false;
        int z=y-k;
        // Exact compare z against a√r using signs and squared magnitudes.
        int cmp;
        if(r==0)cmp=Math.Sign(z);
        else if(a>0&&z<=0)cmp=-1;
        else if(a<0&&z>=0)cmp=1;
        else cmp=Math.Sign((long)z*z-(long)a*a*r)*Math.Sign(a);
        return op switch{0=>cmp>0,1=>cmp>=0,2=>cmp<0,_=>cmp<=0};
    }
    private static PrQuestion PrIneqQuestion(PfData d)
    {
        var (a,h,k,b,op,pts)=PrIneq(d);
        string sign=new[]{">","≥","<","≤"}[op];
        return new($"للمتباينة y {sign} {PrExpr(a,b,h,k)} حدد نوع الحد (1 متصل،0 متقطع)، وجانب التظليل (1 أعلى،−1 أسفل)، ثم هل تحقق كل نقطة بالترتيب؟ (1 نعم،0 لا): {string.Join("؛ ",pts.Select(t=>$"({t.X},{t.Y})"))}.",string.Join(",",new[]{op%2,op<2?1:-1}.Concat(pts.Select(t=>PrAccept(a,h,k,b,op,t.X,t.Y)?1:0))));
    }
    private static bool PrIneqVerify(PfData d,string[] q)
    {
        var (a,h,k,b,op,pts)=PrIneq(d);
        if(!PeInts(q,2+pts.Length,out var v)||v[0]!=op%2||v[1]!=(op<2?1:-1))return false;
        return pts.Select((t,i)=>v[i+2]==(PrAccept(a,h,k,b,op,t.X,t.Y)?1:0)).All(x=>x);
    }
    private static (int Mode,int H,int K) PrEq(PfData d)=>(d.Mode%5,PfNum(d,1431,-4,4),PfNum(d,1432,1,4));
    private static PrQuestion PrEqQuestion(PfData d)
    {
        var (mode,h,k)=PrEq(d);int k2=k*k;
        return mode switch
        {
            0=>new($"حل √(x-({h}))={k}. اكتب جميع الجذور الحقيقية.",N(h+k2)),
            1=>new($"حل √(x-({h}))=−{k}. اكتب لا يوجد إن لم توجد حلول.","لا يوجد"),
            2=>new($"حل ∛((x-({h}))²)={k2}. اكتب الجذور تصاعديًا.",$"{h-k*k*k},{h+k*k*k}"),
            3=>new($"حل x-({h})=√({2*k}(x-({h}))−{k2}). اكتب جميع الجذور.",N(h+k)),
            _=>new($"حل √((x-({h}))²)={k}. اكتب الجذور تصاعديًا.",$"{h-k},{h+k}")
        };
    }
    private static bool PrEqVerify(PfData d,string? raw)
    {
        var (mode,h,k)=PrEq(d);
        if(mode==1)return raw?.Trim() is "لا يوجد" or "لا توجد" or "none";
        int count=mode is 2 or 4?2:1;
        if(!PeInts(CrParts(raw),count,out var v))return false;
        if(v.Any(x=>x< -1000||x>1000)||count==2&&v[0]>=v[1])return false;
        foreach(long x in v)
        {
            long t=x-h;
            if(mode==0&&t!=k*k || mode==2&&t*t!=(long)k*k*k*k*k*k || mode==3&&(t<0||t*t!=2*k*t-k*k) || mode==4&&Math.Abs(t)!=k)return false;
        }
        return true;
    }
    private static (int Mode,int H,int K) PrInt(PfData d)=>(d.Mode%6,PfNum(d,1441,-6,6),PfNum(d,1442,1,4));
    private static PrQuestion PrIntervalQuestion(PfData d)
    {
        var (m,h,k)=PrInt(d);int s=k*k;string rule=" اكتب 3 خانات: 0=خالية،1=[a,∞)،2=(−∞,b]،3=[a,b]،4=(−∞,a]∪[b,∞). استعمل 0 للخانات غير المستخدمة (الأولى رمز المجموعة ثم a ثم b؛ للنوع 2 اكتب 0 ثم b).";
        return m switch
        {
            0=>new($"حل √(x-({h}))≥{k}."+rule,$"1,{h+s},0"),
            1=>new($"حل √(({h})-x)≥−{k}."+rule,$"2,0,{h}"),
            2=>new($"حل √(x-({h}))≤{k}."+rule,$"3,{h},{h+s}"),
            3=>new($"حل √(x-({h}))≤−{k}."+rule,"0,0,0"),
            4=>new($"حل ∛(x-({h}))≤{k}."+rule,$"2,0,{h+k*k*k}"),
            _=>new($"حل (x-({h}))^(2/3)≥{s}."+rule,$"4,{h-k*k*k},{h+k*k*k}")
        };
    }
    private static bool PrIntervalVerify(PfData d,string[] q)
    {
        if(!PeInts(q,3,out var v)||v.Any(x=>x< -1000||x>1000))return false;
        var (m,h,k)=PrInt(d);long a=v[1]-h,b=v[2]-h;
        return m switch{0=>v[0]==1&&a>=0&&a==k*k&&v[2]==0,1=>v[0]==2&&v[1]==0&&b==0,2=>v[0]==3&&a==0&&b==k*k,3=>v[0]==0&&v[1]==0&&v[2]==0,4=>v[0]==2&&v[1]==0&&b==k*k*k,_=>v[0]==4&&a<0&&b>0&&a*a==(long)k*k*k*k*k*k&&b*b==(long)k*k*k*k*k*k};
    }
    private static PrQuestion PrGet(string f,PfData d)=>NrSupports(f)?NrGet(f,d):f[PrPrefix.Length..] switch{"power_profile"=>PrPowerQuestion(d),"radical_domain_range"=>PrRadQuestion(d),"radical_inequality_membership"=>PrIneqQuestion(d),"radical_equation_set"=>PrEqQuestion(d),"radical_interval"=>PrIntervalQuestion(d),_=>throw new InvalidOperationException()};
    private static Item PrBuild(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"seed",random.Next(10000)},{"mode",random.Next(21)},{"den",random.Next(1,4)}};
        if(!PrSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();var q=PrGet(f,d);
        return new(f,q.Prompt,q.Answer,AssessmentItemType.ShortAnswer,p);
    }
    private static string PrSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!PrSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();return PrGet(f,d).Answer;
    }
    private static bool PrVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!PrSupports(f)||!PfRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        if(f==PrPrefix+"radical_equation_set")return PrEqVerify(d,raw);
        var q=CrParts(raw);
        if(NrSupports(f))return NrVerify(f,d,q);
        return f[PrPrefix.Length..] switch{"power_profile"=>PrPowerVerify(d,q),"radical_domain_range"=>PrRadVerify(d,q),"radical_inequality_membership"=>PrIneqVerify(d,q),"radical_interval"=>PrIntervalVerify(d,q),_=>false};
    }
    private const string NrPrefix="uae.g11.unified.u05.l02.";
    private static bool NrSupports(string? f)=>f is not null && f.StartsWith(NrPrefix,StringComparison.Ordinal) && f[NrPrefix.Length..] is "nth_root_symbolic" or "nth_root_approximation" or "nth_root_real_count";
    private static (int N,int C,int X,int Y,int Sign,int Outer) NrSymbolic(PfData d)
    {
        int n=2+d.Mode%5,c=PfNum(d,1501,2,4),x=PfNum(d,1502,1,6),y=PfNum(d,1503,1,6);
        int s=n%2==1&&d.Mode%3==1?-1:1,outer=d.Mode%4==0?-1:1;
        return(n,c,x,y,s,outer);
    }
    private static PrQuestion NrSymbolicQuestion(PfData d)
    {
        var(n,c,x,y,s,o)=NrSymbolic(d);long b=(long)BigInteger.Pow(c,n)*s;
        int ax=n%2==0&&x%2==1?1:0,ay=n%2==0&&y%2==1?1:0;
        return new($"بسّط في ℝ: {(o<0?"−":"")}{n}√({b}x^{n*x}y^{n*y}). المتغيرات حقيقية. اكتب خمس خانات: المعامل بإشارته، أس x، أس y، هل نحتاج |x| (1 نعم،0 لا)، وهل نحتاج |y| (1 نعم،0 لا).", $"{o*s*c},{x},{y},{ax},{ay}");
    }
    private static bool NrSymbolicVerify(PfData d,string[] q)
    {
        if(!PeInts(q,5,out var v)||v[0]<-10||v[0]>10||v[1]<0||v[1]>20||v[2]<0||v[2]>20)return false;
        var(n,c,x,y,s,o)=NrSymbolic(d);long a=v[0]*o;
        return a!=0&&(n%2==1||a>0)&&BigInteger.Pow(a,n)==s*BigInteger.Pow(c,n)&&v[1]*n==x*n&&v[2]*n==y*n&&v[3]==(n%2==0&&v[1]%2==1?1:0)&&v[4]==(n%2==0&&v[2]%2==1?1:0);
    }
    private static (int N,int B,int D,int Sign) NrApprox(PfData d)
    {
        int n=2+d.Mode%6,b=PfNum(d,1511,2,899),den=d.Mode%3==0?100:1;
        int sign=d.Mode%2==0?1:-1;return(n,b,den,sign);
    }
    private static PrQuestion NrApproxQuestion(PfData d)
    {
        var(n,b,den,s)=NrApprox(d);
        string expr=n%2==1&&s<0?$"{n}√(−{N(b,den)})":$"{(s<0?"−":"")}{n}√({N(b,den)})";
        long m=(long)Math.Round(1000*Math.Pow((double)b/den,1.0/n),MidpointRounding.AwayFromZero)*s;
        return new($"قرّب {expr} إلى ثلاث منازل عشرية. أدخل القيمة العشرية أو الكسر المكافئ.",N(m,1000));
    }
    private static bool NrApproxVerify(PfData d,string[] q)
    {
        if(q.Length!=1||!PgReadSlots(q,out var nums,out var dens)||dens[0]<=0)return false;
        var(n,b,den,s)=NrApprox(d);BigInteger scaled=nums[0]*1000;
        if(scaled%dens[0]!=0)return false;
        BigInteger m=scaled/dens[0]*s;
        if(m<=0||m>100000)return false;
        // Exact rounding interval: lower midpoint inclusive, upper midpoint exclusive.
        BigInteger target=b*BigInteger.Pow(2000,n);
        return den*BigInteger.Pow(2*m-1,n)<=target&&target<den*BigInteger.Pow(2*m+1,n);
    }
    private static (int N,int B) NrCount(PfData d)
    {
        int n=2+d.Mode%6,c=PfNum(d,1521,2,4);
        int b=d.Mode%3==0?0:(d.Mode%3==1?1:-1)*(int)BigInteger.Pow(c,n);
        return(n,b);
    }
    private static PrQuestion NrCountQuestion(PfData d)
    {
        var(n,b)=NrCount(d);int k=b==0||n%2==1?1:b>0?2:0;
        return new($"كم عدد الحلول الحقيقية المختلفة للمعادلة t^{n}={b}؟",N(k));
    }
    private static bool NrCountVerify(PfData d,string[] q)
    {
        var(n,b)=NrCount(d);return q.Length==1&&Eq(q[0],b==0||n%2==1?1:b>0?2:0);
    }
    private static PrQuestion NrGet(string f,PfData d)=>f[NrPrefix.Length..] switch{"nth_root_symbolic"=>NrSymbolicQuestion(d),"nth_root_approximation"=>NrApproxQuestion(d),"nth_root_real_count"=>NrCountQuestion(d),_=>throw new InvalidOperationException()};
    private static bool NrVerify(string f,PfData d,string[] q)=>f[NrPrefix.Length..] switch{"nth_root_symbolic"=>NrSymbolicVerify(d,q),"nth_root_approximation"=>NrApproxVerify(d,q),"nth_root_real_count"=>NrCountVerify(d,q),_=>false};

}
