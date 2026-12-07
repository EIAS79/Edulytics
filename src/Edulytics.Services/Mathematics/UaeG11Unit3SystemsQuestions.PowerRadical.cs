using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string PrPrefix="uae.g11.unified.u05.l01.";
    private static bool PrSupports(string? f)=>RiSupports(f) || RgSupports(f) || RsSupports(f) || RfSupports(f) || RqSupports(f) || ReSupports(f) || RoSupports(f) || NrSupports(f) || f is not null && f.StartsWith(PrPrefix,StringComparison.Ordinal) && f[PrPrefix.Length..] is "power_profile" or "radical_domain_range" or "radical_inequality_membership" or "radical_equation_set" or "radical_interval";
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
    private static PrQuestion PrGet(string f,PfData d)=>RiSupports(f)?RiGet(f,d):RgSupports(f)?RgGet(f,d):RsSupports(f)?RsGet(f,d):RfSupports(f)?RfGet(f,d):RqSupports(f)?RqGet(f,d):ReSupports(f)?ReGet(f,d):RoSupports(f)?RoGet(f,d):NrSupports(f)?NrGet(f,d):f[PrPrefix.Length..] switch{"power_profile"=>PrPowerQuestion(d),"radical_domain_range"=>PrRadQuestion(d),"radical_inequality_membership"=>PrIneqQuestion(d),"radical_equation_set"=>PrEqQuestion(d),"radical_interval"=>PrIntervalQuestion(d),_=>throw new InvalidOperationException()};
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
        if(RiSupports(f))return RiVerify(f,d,q);
        if(RgSupports(f))return RgVerify(f,d,q);
        if(RsSupports(f))return RsVerify(f,d,q);
        if(RfSupports(f))return RfVerify(f,d,q);
        if(RqSupports(f))return RqVerify(f,d,raw);
        if(ReSupports(f))return ReVerify(f,d,q);
        if(RoSupports(f))return RoVerify(f,d,q);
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

    private const string RoPrefix="uae.g11.unified.u05.l03.";
    private static bool RoSupports(string? f)=>f is not null && f.StartsWith(RoPrefix,StringComparison.Ordinal) && f[RoPrefix.Length..] is "nth_radical_normal_form" or "radical_sum_product" or "rationalize_nth_denominator" or "rationalize_conjugate";
    private static (int N,int C,int B,int X,int Y,int Rx,int Ry) RoNormal(PfData d)
    {
        int n=2+d.Mode%4,c=PfNum(d,1601,2,6),b=new[]{2,3,5,7}[d.Seed%4];
        return(n,c,b,PfNum(d,1602,0,4),PfNum(d,1603,0,4),PfNum(d,1604,0,n-1),PfNum(d,1605,0,n-1));
    }
    private static bool RoPowerFree(long b,int n)
    {
        if(b<1||b>1000000)return false;
        for(long p=2;p<=b/p;p++)
        {
            int k=0;while(b%p==0){b/=p;k++;if(k>=n)return false;}
        }
        return true;
    }
    private static PrQuestion RoNormalQuestion(PfData d)
    {
        var(n,c,b,x,y,rx,ry)=RoNormal(d);
        long rad=(long)BigInteger.Pow(c,n)*b;
        return new($"بسّط الجذر من الرتبة {n} للمقدار {rad}x^{n*x+rx}y^{n*y+ry}، حيث x,y>0. اكتب ست خانات C,B,X,Y,Rx,Ry بحيث الناتج Cx^X y^Y مضروبًا في الجذر من الرتبة {n} للمقدار Bx^Rx y^Ry، في أبسط صورة.",$"{c},{b},{x},{y},{rx},{ry}");
    }
    private static bool RoNormalVerify(PfData d,string[] q)
    {
        if(!PeInts(q,6,out var v)||v[0]<1||v[0]>1000||v[2]<0||v[2]>100||v[3]<0||v[3]>100)return false;
        var(n,c,b,x,y,rx,ry)=RoNormal(d);
        return RoPowerFree(v[1],n)&&v[4]>=0&&v[4]<n&&v[5]>=0&&v[5]<n&&
            BigInteger.Pow(v[0],n)*v[1]==BigInteger.Pow(c,n)*b&&n*v[2]+v[4]==n*x+rx&&n*v[3]+v[5]==n*y+ry;
    }
    private static (int A,int B,int C,int D,int E,int F) RoCoefficients(PfData d)
        =>(PfNonzero(d,1611),PfNonzero(d,1612),PfNonzero(d,1613),PfNonzero(d,1614),PfNonzero(d,1615),PfNonzero(d,1616));
    private static PrQuestion RoSumQuestion(PfData d)
    {
        var(a,b,c,e,f,g)=RoCoefficients(d);string rule=" اكتب معاملات 1،√2،√3،√6 بهذا الترتيب، وأدخل صفرًا للحد الغائب.";
        if(d.Mode%2==0)
            return new($"بسّط ({a})√8+({b})√18+({c})√12+({e})√27+({f})√24+({g})."+rule,$"{g},{2*a+3*b},{2*c+3*e},{2*f}");
        return new($"بسّط (({a})√2+({b})√3)(({c})√2+({e})√3)."+rule,$"{2*a*c+3*b*e},0,0,{a*e+b*c}");
    }
    private static bool RoSumVerify(PfData d,string[] q)
    {
        if(!PeInts(q,4,out var v)||v.Any(x=>x<-10000||x>10000))return false;
        var(a,b,c,e,f,g)=RoCoefficients(d);
        // Accumulate in the independent basis {1,√2,√3,√6}; normalize each product using prime parity.
        var z=new long[4];
        void Add(long coeff,int rad)
        {
            int k=0;while(rad%4==0){coeff*=2;rad/=4;}while(rad%9==0){coeff*=3;rad/=9;}
            if(rad%2==0)k|=1;if(rad%3==0)k|=2;z[k]+=coeff;
        }
        if(d.Mode%2==0){Add(a,8);Add(b,18);Add(c,12);Add(e,27);Add(f,24);Add(g,1);}
        else foreach(var t in new[]{(a,2),(b,3)})foreach(var u in new[]{(c,2),(e,3)})Add((long)t.Item1*u.Item1,t.Item2*u.Item2);
        return z.SequenceEqual(v);
    }
    private static (int N,int P,int R,int K) RoDen(PfData d)
    {
        int n=2+d.Mode%5,p=new[]{2,3,5}[d.Seed%3],r=PfNum(d,1621,1,n-1),k=PfNum(d,1622,1,12);
        return(n,p,r,k);
    }
    private static PrQuestion RoDenQuestion(PfData d)
    {
        var(n,p,r,k)=RoDen(d);long b=(long)BigInteger.Pow(p,n-r),g=PeGcd(k,p);
        return new($"أنطق مقام {k}/({n}√({BigInteger.Pow(p,r)})). اكتب ثلاث خانات A,B,C بحيث الناتج (A/C) مضروبًا في الجذر من الرتبة {n} للعدد B، مع A,C موجبين متباينين أوليًا وB خاليًا من القوى الكاملة.",$"{k/g},{b},{p/g}");
    }
    private static bool RoDenVerify(PfData d,string[] q)
    {
        if(!PeInts(q,3,out var v)||v[0]<1||v[0]>10000||v[2]<1||v[2]>10000||PeGcd(v[0],v[2])!=1)return false;
        var(n,p,r,k)=RoDen(d);
        return RoPowerFree(v[1],n)&&BigInteger.Pow(v[0],n)*v[1]*BigInteger.Pow(p,r)==BigInteger.Pow(v[2],n)*BigInteger.Pow(k,n);
    }
    private static (int A,int B,int C,int E,int D) RoConj(PfData d)
        =>(PfNum(d,1631,-5,5),PfNum(d,1632,-5,5),PfNonzero(d,1633),PfNonzero(d,1634),new[]{2,3,5,7}[d.Mode%4]);
    private static PrQuestion RoConjQuestion(PfData d)
    {
        var(a,b,c,e,r)=RoConj(d);long den=c*c-e*e*r;
        return new($"أنطق مقام (({a})+({b})√{r})/(({c})+({e})√{r}). اكتب معاملي الناتج U,V بحيث يساوي U+V√{r}، ككسرين مختزلين أو عددين صحيحين.",$"{N(a*c-b*e*r,den)},{N(b*c-a*e,den)}");
    }
    private static bool RoConjVerify(PfData d,string[] q)
    {
        if(q.Length!=2||!PgReadSlots(q,out var nums,out var ds)||ds.Any(x=>x<=0))return false;
        var(a,b,c,e,r)=RoConj(d);var u=nums[0]*ds[1];var v=nums[1]*ds[0];var den=ds[0]*ds[1];
        // Re-multiply the submitted value by the original denominator and match both basis coefficients.
        return c*u+e*r*v==a*den&&e*u+c*v==b*den;
    }
    private static PrQuestion RoGet(string f,PfData d)=>f[RoPrefix.Length..] switch{"nth_radical_normal_form"=>RoNormalQuestion(d),"radical_sum_product"=>RoSumQuestion(d),"rationalize_nth_denominator"=>RoDenQuestion(d),"rationalize_conjugate"=>RoConjQuestion(d),_=>throw new InvalidOperationException()};
    private static bool RoVerify(string f,PfData d,string[] q)=>f[RoPrefix.Length..] switch{"nth_radical_normal_form"=>RoNormalVerify(d,q),"radical_sum_product"=>RoSumVerify(d,q),"rationalize_nth_denominator"=>RoDenVerify(d,q),"rationalize_conjugate"=>RoConjVerify(d,q),_=>false};

    private const string RePrefix="uae.g11.unified.u05.l04.";
    private static bool ReSupports(string? f)=>f is not null && f.StartsWith(RePrefix,StringComparison.Ordinal) && f[RePrefix.Length..] is "rational_exponent_conversion" or "rational_exponent_laws" or "rational_power_exact" or "rational_exponent_normal_form";
    private static (int P,int Q) ReExp(PfData d,int salt)
    {
        int p=PfNum(d,salt,1,9)*(d.Mode%4==0?-1:1),q=PfNum(d,salt+1,2,7);
        return (p,q);
    }
    private static (long P,long Q) ReReduce(long p,long q)
    {
        if(q<0){p=-p;q=-q;} long g=PeGcd(p,q);return(p/g,q/g);
    }
    private static PrQuestion ReConversionQuestion(PfData d)
    {
        var(p,q)=ReExp(d,1701);var(a,b)=ReReduce(p,q);
        string expr=d.Mode%2==0?$"x^({p}/{q})":$"{(p<0?"1/":"")}({q}√(x^{Math.Abs(p)}))";
        return new($"حوّل {expr} حيث x>0 إلى الصيغة الأخرى. أدخل البسط الموقّع والمقام الموجب للأس النسبي المختزل (حتى في الصيغة الجذرية؛ المقام هو رتبة الجذر والبسط يحدد القوة والمقلوب).",$"{a},{b}");
    }
    private static bool ReConversionVerify(PfData d,string[] q)
    {
        if(!PeInts(q,2,out var v)||v[0]<-100||v[0]>100||v[1]<1||v[1]>100||PeGcd(v[0],v[1])!=1)return false;
        var(a,b)=ReExp(d,1701);return v[0]*b==a*v[1];
    }
    private static (int P,int Q,int R,int S,int Op) ReLaw(PfData d)
    {
        var(p,q)=ReExp(d,1711);var(r,s)=ReExp(d,1713);
        if(d.Mode%5==1)r=-r;return(p,q,r,s,d.Mode%3);
    }
    private static PrQuestion ReLawQuestion(PfData d)
    {
        var(p,q,r,s,op)=ReLaw(d);
        long a=op==0?p*s+r*q:op==1?p*s-r*q:p*r,b=q*s;
        var(n,m)=ReReduce(a,b);
        string e=op==0?$"x^({p}/{q})·x^({r}/{s})":op==1?$"x^({p}/{q})/x^({r}/{s})":$"(x^({p}/{q}))^({r}/{s})";
        return new($"بسّط {e} حيث x>0. أدخل الأس النهائي في خانتين: البسط الموقّع، ثم المقام الموجب بعد الاختزال.",$"{n},{m}");
    }
    private static bool ReLawVerify(PfData d,string[] q)
    {
        if(!PeInts(q,2,out var v)||v[0]<-200||v[0]>200||v[1]<1||v[1]>100||PeGcd(v[0],v[1])!=1)return false;
        var(p,b,r,s,op)=ReLaw(d);
        return v[0]*b*s==v[1]*(op==0?p*s+r*b:op==1?p*s-r*b:p*r);
    }
    private static (int B,int N,int M,int Mode) ReExact(PfData d)
    {
        int mode=d.Mode%3,n=mode==1?3+2*(d.Seed%2):mode==2?2:PfNum(d,1721,2,6);
        int b=PfNum(d,1722,2,5),m=mode==2?new[]{1,3,5,-1,-3}[d.Seed%5]:PfNum(d,1723,1,5)*(d.Mode%2==0?1:-1);
        return(b,n,m,mode);
    }
    private static PrQuestion ReExactQuestion(PfData d)
    {
        var(b,n,m,mode)=ReExact(d);long baseValue=(long)BigInteger.Pow(b,n)*(mode==0?1:-1);
        var mag=(long)BigInteger.Pow(b,Math.Abs(m));long a=m<0?1:mag,den=m<0?mag:1;
        string ans;
        if(mode==2){int sign=((m%4+4)%4)==1?1:-1;ans=$"0,{N(sign*a,den)}";}
        else {int sign=mode==1&&m%2!=0?-1:1;ans=$"{N(sign*a,den)},0";}
        return new($"احسب ({baseValue})^({m}/{n}). استخدم الجذر الحقيقي للرتبة الفردية والجذر التربيعي الرئيسي المركب للرتبة الزوجية السالبة هنا. أدخل الجزء الحقيقي ثم معامل i كعددين نسبيين.",ans);
    }
    private static bool ReExactVerify(PfData d,string[] q)
    {
        if(q.Length!=2||!PgReadSlots(q,out var nums,out var ds)||ds.Any(x=>x<=0))return false;
        var(b,n,m,mode)=ReExact(d);
        var mag=BigInteger.Pow(b,Math.Abs(m));BigInteger a=m<0?1:mag,den=m<0?mag:1;
        if(mode==2){int sign=((m%4+4)%4)==1?1:-1;return nums[0]==0&&nums[1]*den==sign*a*ds[1];}
        int s=mode==1&&m%2!=0?-1:1;return nums[1]==0&&nums[0]*den==s*a*ds[0];
    }
    private static (int P,int Q) ReNormal(PfData d)=>(PfNum(d,1731,1,11),PfNum(d,1732,2,7));
    private static PrQuestion ReNormalQuestion(PfData d)
    {
        var(p,q)=ReNormal(d);int k=(p+q-1)/q;var(a,b)=ReReduce(k*q-p,q);
        return new($"بسّط x^(−{p}/{q}) حيث x>0 على صورة x^(a/b)/x^k، حيث 0≤a/b<1 مختزل وk عدد صحيح موجب. أدخل a ثم b ثم k.",$"{a},{b},{k}");
    }
    private static bool ReNormalVerify(PfData d,string[] q)
    {
        if(!PeInts(q,3,out var v)||v[0]<0||v[1]<1||v[1]>100||v[0]>=v[1]||v[2]<1||v[2]>100||PeGcd(v[0],v[1])!=1)return false;
        var(p,b)=ReNormal(d);return (v[2]*v[1]-v[0])*b==p*v[1];
    }
    private static PrQuestion ReGet(string f,PfData d)=>f[RePrefix.Length..] switch{"rational_exponent_conversion"=>ReConversionQuestion(d),"rational_exponent_laws"=>ReLawQuestion(d),"rational_power_exact"=>ReExactQuestion(d),"rational_exponent_normal_form"=>ReNormalQuestion(d),_=>throw new InvalidOperationException()};
    private static bool ReVerify(string f,PfData d,string[] q)=>f[RePrefix.Length..] switch{"rational_exponent_conversion"=>ReConversionVerify(d,q),"rational_exponent_laws"=>ReLawVerify(d,q),"rational_power_exact"=>ReExactVerify(d,q),"rational_exponent_normal_form"=>ReNormalVerify(d,q),_=>false};

    private const string RqPrefix="uae.g11.unified.u05.l05.";
    private static bool RqSupports(string? f)=>f is not null && f.StartsWith(RqPrefix,StringComparison.Ordinal) && f[RqPrefix.Length..] is "affine_nth_root_equation" or "multiple_radical_equation" or "radical_interval_complete";
    private static (int N,int A,int B,int C,int K,int M) RqAffine(PfData d)
    {
        int n=2+d.Mode%4,a=PfNum(d,1801,1,7),b=PfNum(d,1802,-9,9),c=PfNum(d,1803,1,4),m=d.Mode%5==1?-1:1;
        int k=m*PfNum(d,1804,1,5);
        return(n,a,b,c,k,m);
    }
    private static PrQuestion RqAffineQuestion(PfData d)
    {
        var(n,a,b,c,k,m)=RqAffine(d);long den=(long)BigInteger.Pow(c,n),num=(long)BigInteger.Pow(k,n)-b*den;
        string ans=n%2==0&&k<0?"لا يوجد":N(num,a*den);
        return new($"حل في الأعداد الحقيقية {c}·{n}√({a}x+({b}))={k}. أدخل الحل الدقيق ككسر أو اكتب لا يوجد.",ans);
    }
    private static bool RqAffineVerify(PfData d,string? raw)
    {
        var(n,a,b,c,k,m)=RqAffine(d);
        if(n%2==0&&k<0)return raw?.Trim() is "لا يوجد" or "لا توجد" or "none";
        var q=CrParts(raw);if(q.Length!=1||!PgReadSlots(q,out var nums,out var ds)||ds[0]<=0)return false;
        return (a*nums[0]+b*ds[0])*BigInteger.Pow(c,n)==BigInteger.Pow(k,n)*ds[0];
    }
    private static (int H,int P,int Q,int Mode) RqMulti(PfData d)
        =>(PfNum(d,1811,-5,7),PfNum(d,1812,1,4),PfNum(d,1813,1,4),d.Mode%4);
    private static PrQuestion RqMultiQuestion(PfData d)
    {
        var(h,p,q,m)=RqMulti(d);int k=p+q;
        return m switch
        {
            0=>new($"حل √(x−({h-p*p}))+√(x−({h-q*q}))={k}.",N(h)),
            1=>new($"حل √(x−({h-p*p}))=−{p+q}−√(x−({h-q*q})).","لا يوجد"),
            2=>new($"حل √(x−({h-p*p}))=√(2x−({2*h-p*p})).",N(h)),
            _=>new($"حل √(x−({h-p*p}))={p+q}−√(x−({h-q*q})).",N(h))
        };
    }
    private static bool RqMultiVerify(PfData d,string? raw)
    {
        var(h,p,q,m)=RqMulti(d);
        if(m==1)return raw?.Trim() is "لا يوجد" or "لا توجد" or "none";
        var cells=CrParts(raw);if(cells.Length!=1||!PgReadSlots(cells,out var ns,out var ds)||ds[0]<=0)return false;
        BigInteger a=ns[0]-(h-p*p)*ds[0],b=m==2?2*ns[0]-(2*h-p*p)*ds[0]:ns[0]-(h-q*q)*ds[0];
        if(a<0||b<0)return false;
        if(m==2)return a==b;
        BigInteger t=(p+q)*(p+q)*ds[0]-a-b;
        return t>=0&&t*t==4*a*b;
    }
    private static (int A,int H,int K,int Op) RqInterval(PfData d)
    {
        int a=PfNum(d,1821,1,4)*(d.Mode%2==0?1:-1),h=PfNum(d,1822,-6,6),k=PfNum(d,1823,1,4);
        if(d.Mode%7==0)k=-k;
        if(d.Mode%7==1)k=0;
        return(a,h,k,d.Mode%4);
    }
    private static (int Type,long Lo,long Hi,int Lc,int Hc) RqIntervalExpected(int a,int h,int k,int op)
    {
        // Type 0 empty, 1 lower ray, 2 upper ray, 3 bounded; endpoints stored with denominator |a|.
        long e=(long)h*Math.Abs(a),t=e+(long)k*k*Math.Sign(a);
        bool greater=op>=2,weak=op%2==1;
        if(k<0)return greater?(a>0?(1,e,0,1,0):(2,0,e,0,1)):(0,0,0,0,0);
        if(k==0)
        {
            if(greater)return a>0?(1,e,0,weak?1:0,0):(2,0,e,0,weak?1:0);
            return weak?(3,e,e,1,1):(0,0,0,0,0);
        }
        if(greater)return a>0?(1,t,0,weak?1:0,0):(2,0,t,0,weak?1:0);
        return a>0?(3,e,t,1,weak?1:0):(3,t,e,weak?1:0,1);
    }
    private static PrQuestion RqIntervalQuestion(PfData d)
    {
        var(a,h,k,op)=RqInterval(d);var(t,lo,hi,lc,hc)=RqIntervalExpected(a,h,k,op);
        string symbol=new[]{"<","≤",">","≥"}[op];
        return new($"حل √({a}(x−({h}))) {symbol} {k}. أدخل خمس خانات: نوع المجموعة (0 خالية،1 شعاع يمين،2 شعاع يسار،3 فترة)، الحد الأدنى، الحد الأعلى، شمول الأدنى (1 أو0)، شمول الأعلى. ضع صفرًا لكل خانة لا تنطبق؛ الحدود قد تكون كسورًا.",$"{t},{N(lo,Math.Abs(a))},{N(hi,Math.Abs(a))},{lc},{hc}");
    }
    private static bool RqIntervalVerify(PfData d,string[] q)
    {
        if(q.Length!=5||!PgReadSlots(q,out var ns,out var ds)||ds.Any(x=>x<=0))return false;
        var(a,h,k,op)=RqInterval(d);var(t,lo,hi,lc,hc)=RqIntervalExpected(a,h,k,op);
        return ns[0]==t*ds[0]&&ns[1]*Math.Abs(a)==lo*ds[1]&&ns[2]*Math.Abs(a)==hi*ds[2]&&ns[3]==lc*ds[3]&&ns[4]==hc*ds[4];
    }
    private static PrQuestion RqGet(string f,PfData d)=>f[RqPrefix.Length..] switch{"affine_nth_root_equation"=>RqAffineQuestion(d),"multiple_radical_equation"=>RqMultiQuestion(d),"radical_interval_complete"=>RqIntervalQuestion(d),_=>throw new InvalidOperationException()};
    private static bool RqVerify(string f,PfData d,string? raw)=>f[RqPrefix.Length..] switch{"affine_nth_root_equation"=>RqAffineVerify(d,raw),"multiple_radical_equation"=>RqMultiVerify(d,raw),"radical_interval_complete"=>RqIntervalVerify(d,CrParts(raw)),_=>false};

    private const string RfPrefix="uae.g11.unified.u06.l01.";
    private static bool RfSupports(string? f)=>f is not null && f.StartsWith(RfPrefix,StringComparison.Ordinal) && f[RfPrefix.Length..] is "factor_normal_form" or "operation_normal_form" or "monomial_normal_form";
    private sealed record RfData(int[] Roots,int[] A,int[] B,int[] C,int[] D,int U,int V,int W,int Z,int Op,bool Mono);
    private static RfData RfMake(string f,PfData d)
    {
        bool mono=f==RfPrefix+"monomial_normal_form",single=f==RfPrefix+"factor_normal_form";
        int r=mono?3:4;
        int[] roots=[-PfNum(d,1901,2,7),0,PfNum(d,1902,1,4),PfNum(d,1902,1,4)+PfNum(d,1903,1,4)];
        int[] a=Enumerable.Range(0,r).Select(i=>PfNum(d,1910+i,0,2)).ToArray(),b=Enumerable.Range(0,r).Select(i=>PfNum(d,1920+i,0,2)).ToArray(),c=Enumerable.Range(0,r).Select(i=>single?0:PfNum(d,1930+i,0,2)).ToArray(),e=Enumerable.Range(0,r).Select(i=>single?0:PfNum(d,1940+i,0,2)).ToArray();
        a[0]=1+d.Mode%2;b[0]=1;b[1]=Math.Max(1,b[1]);
        if(!single){c[1]=Math.Max(1,c[1]);e[r-1]=Math.Max(1,e[r-1]);}
        return new(roots,a,b,c,e,PfNonzero(d,1950),PfNum(d,1951,1,5),single?1:PfNonzero(d,1952),single?1:PfNum(d,1953,1,5),single?0:1+d.Mode%3,mono);
    }
    private static long[] RfPoly(int[] roots,int[] exp,int coef)
    {
        long[] p=[coef];for(int i=0;i<exp.Length;i++)p=PfMul(p,PfPower([-roots[i],1],exp[i]));return p;
    }
    private static string RfTerm(RfData d,int[] exp,int coef)
    {
        if(!d.Mono)return PfPoly(RfPoly(d.Roots,exp,coef));
        string[] v=["x","y","z"];return (coef==1&&exp.Any(e=>e>0)?"":coef.ToString())+string.Concat(exp.Select((e,i)=>e==0?"":v[i]+(e==1?"":"^"+e)));
    }
    private static int[] RfNet(RfData d)=>d.A.Select((v,i)=>v-d.B[i]+(d.Op==0?0:d.Op==1?d.C[i]-d.D[i]:d.D[i]-d.C[i])).ToArray();
    private static int[] RfFlags(RfData d)=>d.B.Select((v,i)=>v>0||d.Op!=0&&d.D[i]>0||d.Op>=2&&d.C[i]>0?1:0).ToArray();
    private static (long N,long D) RfCoefficient(RfData d)=>d.Op switch{0=>(d.U,d.V),1=>((long)d.U*d.W,(long)d.V*d.Z),_=>((long)d.U*d.Z,(long)d.V*d.W)};
    private static PrQuestion RfGet(string f,PfData p)
    {
        var d=RfMake(f,p);var(n,den)=RfCoefficient(d);
        string a=$"({RfTerm(d,d.A,d.U)})/({RfTerm(d,d.B,d.V)})",b=$"({RfTerm(d,d.C,d.W)})/({RfTerm(d,d.D,d.Z)})";
        string e=d.Op switch{0=>a,1=>$"[{a}] × [{b}]",2=>$"[{a}] ÷ [{b}]",_=>$"الكسر المركب [{a}]/[{b}]"};
        string basis=d.Mono?"x، y، z":string.Join("، ",d.Roots.Select(r=>r==0?"x":r>0?$"(x−{r})":$"(x+{-r})"));
        string restrictions=d.Mono?"x، y، z":string.Join("، ",d.Roots);
        return new($"بسّط {e} على المجال الحقيقي الأصلي. أدخل المعامل النسبي المختزل، ثم الأسس الصحيحة الموقعة للعوامل بالترتيب {basis} (الأس السالب يدل على المقام)، ثم أعلام الاستبعاد 1 أو0 بالترتيب {restrictions}.",string.Join(",",new[]{N(n,den)}.Concat(RfNet(d).Select(x=>x.ToString())).Concat(RfFlags(d).Select(x=>x.ToString()))));
    }
    private static bool RfVerify(string f,PfData p,string[] q)
    {
        var d=RfMake(f,p);int r=d.A.Length;
        if(q.Length!=1+2*r||!Rational(q[0],out long n,out long den)||den==0||n==0)return false;
        if(!PeInts(q.Skip(1).ToArray(),2*r,out var v)||v.Take(r).Any(x=>x< -8||x>8)||v.Skip(r).Any(x=>x is not (0 or 1)))return false;
        // Exact coefficient identity, exponent balance and original exclusions; a cancelled factor stays excluded.
        var(c,k)=RfCoefficient(d);if((BigInteger)n*k!=(BigInteger)den*c)return false;
        for(int i=0;i<r;i++)
        {
            long lhs=v[i]+d.B[i]+(d.Op==1?d.D[i]:d.Op>=2?d.C[i]:0);
            long rhs=d.A[i]+(d.Op==1?d.C[i]:d.Op>=2?d.D[i]:0);
            if(lhs!=rhs)return false;
            bool invalid=d.B[i]>0||(d.Op!=0&&d.D[i]>0)||(d.Op>=2&&d.C[i]>0);
            if(v[r+i]!=(invalid?1:0))return false;
        }
        return true;
    }

    private const string RsPrefix="uae.g11.unified.u06.l02.";
    private static bool RsSupports(string? f)=>f is not null && f.StartsWith(RsPrefix,StringComparison.Ordinal) && f[RsPrefix.Length..] is "lcd_factor" or "sum_polynomial" or "sum_monomial" or "complex_sum";
    private static long RsGcd(long a,long b){a=Math.Abs(a);b=Math.Abs(b);while(b!=0)(a,b)=(b,a%b);return a;}
    private static int RsLcm(int a,int b)=>a/(int)RsGcd(a,b)*b;
    private static long[] RsAdd(long[] a,long[] b)
    {
        long[] c=new long[Math.Max(a.Length,b.Length)];for(int i=0;i<c.Length;i++)c[i]=(i<a.Length?a[i]:0)+(i<b.Length?b[i]:0);return c;
    }
    private static string RsJoin(IEnumerable<long> a)=>string.Join(",",a);
    private sealed record RsData(int[] Roots,int[] A,int[] B,int[] C,int U,int V,int W,int P,int Q,int R);
    private static RsData RsMake(PfData d)
    {
        int[] roots=[-PfNum(d,2001,1,6),0,PfNum(d,2002,1,5)];
        int[] a=Enumerable.Range(0,3).Select(i=>PfNum(d,2010+i,0,2)).ToArray(),b=Enumerable.Range(0,3).Select(i=>PfNum(d,2020+i,0,2)).ToArray(),c=Enumerable.Range(0,3).Select(i=>PfNum(d,2030+i,0,2)).ToArray();
        a[0]=1+d.Mode%2;b[1]=Math.Max(1,b[1]);c[2]=Math.Max(1,c[2]);
        return new(roots,a,b,c,PfNum(d,2040,2,6),PfNum(d,2041,2,6),PfNum(d,2042,2,6),PfNonzero(d,2043),PfNonzero(d,2044),PfNonzero(d,2045));
    }
    private static int[] RsMax(params int[][] a)=>Enumerable.Range(0,3).Select(i=>a.Max(v=>v[i])).ToArray();
    private static int[] RsSub(int[] a,int[] b)=>a.Select((v,i)=>v-b[i]).ToArray();
    private static string RsMon(int c,int[] e)=>(c==1&&e.Any(v=>v!=0)?"":c.ToString())+string.Concat(e.Select((v,i)=>v==0?"":new[]{"x","y","z"}[i]+(v==1?"":"^"+v)));
    private static string RsBasis(RsData d)=>string.Join("، ",d.Roots.Select(r=>r==0?"x":r>0?$"(x−{r})":$"(x+{-r})"));
    private static long[] RsPad(long[] a,int n)=>Enumerable.Range(0,n).Select(i=>i<a.Length?a[i]:0L).ToArray();
    private static (string Prompt,long[] Slots) RsTask(string f,PfData p)
    {
        var d=RsMake(p);int[] a=d.A,b=d.B,c=d.C;int u=d.U,v=d.V,w=d.W;
        bool mono=f==RsPrefix+"sum_monomial";
        if(f==RsPrefix+"lcd_factor"||mono&&p.Mode%3==0)
        {
            int k=RsLcm(RsLcm(u,v),w);int[] e=RsMax(a,b,c);
            string terms=mono?string.Join("، ",new[]{RsMon(u,a),RsMon(v,b),RsMon(w,c)}):string.Join("، ",new[]{PfPoly(RfPoly(d.Roots,a,u)),PfPoly(RfPoly(d.Roots,b,v)),PfPoly(RfPoly(d.Roots,c,w))});
            return ($"أوجد المضاعف المشترك الأصغر ذي المعامل الرئيس الموجب لـ {terms}. أدخل المعامل ثم أسس العوامل بالترتيب {(mono?"x، y، z":RsBasis(d))}.",new[]{(long)k}.Concat(e.Select(x=>(long)x)).ToArray());
        }
        if(f==RsPrefix+"complex_sum")
        {
            int r=d.Roots[0],s=d.Roots[2],m=Math.Abs(d.P)+1,n=Math.Abs(d.Q)+1,k=Math.Abs(d.R)+1;
            // [m/(x-r)+n/(x-s)] / [k/(x-r)-k/(x-s)]: cleared denominator constant nonzero.
            long aa=m+n,bb=-(long)m*s-(long)n*r,dd=(long)k*(r-s);long g=RsGcd(RsGcd(aa,bb),dd);if(dd<0)g=-g;
            return ($"بسّط [{m}/(x+{-r})+{n}/(x−{s})]/[{k}/(x+{-r})−{k}/(x−{s})]. اكتب الناتج (Ax+B)/C حيث C موجب وgcd(A,B,C)=1. أدخل A،B،C، ثم القيمتين المستبعدتين بالترتيب التصاعدي.",[aa/g,bb/g,dd/g,r,s]);
        }
        bool three=p.Mode%3==2;int lcd=three?RsLcm(RsLcm(u,v),w):RsLcm(u,v);int[] e0=three?RsMax(a,b,c):RsMax(a,b);
        int[] na=RsSub(e0,a),nb=RsSub(e0,b),nc=three?RsSub(e0,c):[0,0,0];
        string Term(int k,int z,int[] e,int i)=>$"{(k<0?"−":"+")} {Math.Abs(k)}{(i==0?"":i==1?"x":"y")}/({(mono?RsMon(z,e):PfPoly(RfPoly(d.Roots,e,z)))})";
        if(mono)
        {
            // Fixed basis of the three expanded numerator monomials, including coefficients of coincident terms.
            int[] n1=na,n2=nb.ToArray(),n3=nc.ToArray();n2[0]++;n3[1]++;
            var es=three?new[]{n1,n2,n3}:new[]{n1,n2};long[] raw=three?new[]{(long)d.P*(lcd/u),(long)d.Q*(lcd/v),(long)d.R*(lcd/w)}:new[]{(long)d.P*(lcd/u),(long)d.Q*(lcd/v)};
            var unique=es.Select((e,i)=>(e,i)).GroupBy(x=>string.Join(",",x.e)).ToArray();
            long[] coeff=unique.Select(g=>g.Sum(x=>raw[x.i])).ToArray();
            string eq=Term(d.P,u,a,0)+Term(d.Q,v,b,1)+(three?Term(d.R,w,c,2):"");
            return ($"اجمع أو اطرح {eq} بالمقام المشترك الأصغر {RsMon(lcd,e0)} قبل الاختصار. أدخل معاملات البسط للأحاديات بالترتيب {string.Join("، ",unique.Select(g=>RsMon(1,g.First().e)))} ثم أعلام الاستبعاد للمتغيرات x،y،z (1 مستبعد،0 غير مستبعد).",coeff.Concat(e0.Select(x=>x>0?1L:0L)).ToArray());
        }
        long[] pa=RfPoly(d.Roots,na,d.P*(lcd/u)),pb=PfMul(RfPoly(d.Roots,nb,d.Q*(lcd/v)),[0,1]);
        long[] num=RsAdd(pa,pb);if(three)num=RsAdd(num,RfPoly(d.Roots,nc,d.R*(lcd/w)));
        int count=e0.Sum()+2;
        string formula=Term(d.P,u,a,0)+Term(d.Q,v,b,1)+(three?Term(d.R,w,c,0):"");
        return ($"بسّط {formula} باستعمال المقام المشترك الأصغر {PfPoly(RfPoly(d.Roots,e0,lcd))}. قبل الاختصار أدخل {count} معاملات البسط بدءًا من الحد الثابت وتصاعديًا في القوى (أضف أصفارًا)، ثم أعلام الاستبعاد 1 أو0 للقيم {string.Join("، ",d.Roots)}.",RsPad(num,count).Concat(e0.Select(x=>x>0?1L:0L)).ToArray());
    }
    private static PrQuestion RsGet(string f,PfData d)
    {
        var t=RsTask(f,d);return new(t.Prompt,RsJoin(t.Slots));
    }
    private static bool RsVerify(string f,PfData d,string[] q)
    {
        var t=RsTask(f,d);return PeInts(q,t.Slots.Length,out var v)&&v.SequenceEqual(t.Slots);
    }

    private const string RgPrefix="uae.g11.unified.u06.l03.";
    private static bool RgSupports(string? f)=>f is not null && f.StartsWith(RgPrefix,StringComparison.Ordinal) && f[RgPrefix.Length..] is "reciprocal_profile" or "rational_factor_features" or "rational_equation_set" or "polynomial_asymptote";
    private static (int A,int H,int K,int T) RgRec(PfData d)=>(PfNonzero(d,2101),PfNum(d,2102,-6,6),PfNum(d,2103,-6,6),PfNum(d,2104,1,5));
    private static PrQuestion RgRecGet(PfData d)
    {
        var(a,h,k,t)=RgRec(d);
        return new($"للدالة f(x)={a}/(x−({h}))+({k})، أدخل القيمة المستبعدة من المجال، والقيمة المستبعدة من المدى، وقيمة f({h+t}) بالترتيب. القيمتان الأوليان هما إحداثيا خطي التقارب الرأسي والأفقي.",$"{h},{k},{N(a+k*t,t)}");
    }
    private static bool RgRecVerify(PfData d,string[] q)
    {
        var(a,h,k,t)=RgRec(d);
        return q.Length==3&&Eq(q[0],h)&&Eq(q[1],k)&&Eq(q[2],a+k*t,t);
    }
    private static (int[] Roots,int[] P,int[] Q,int C) RgFactors(PfData d)
    {
        int[] r=[-PfNum(d,2111,2,6),0,PfNum(d,2112,1,5)];
        int[] p=Enumerable.Range(0,3).Select(i=>PfNum(d,2113+i,0,2)).ToArray(),q=Enumerable.Range(0,3).Select(i=>PfNum(d,2116+i,0,2)).ToArray();
        q[0]=1+d.Mode%2;p[0]=d.Mode%3;q[1]=0;p[1]=1;q[2]=1;p[2]=d.Mode%2;
        return(r,p,q,PfNonzero(d,2119));
    }
    private static PrQuestion RgFactorGet(PfData d)
    {
        var(r,p,q,c)=RgFactors(d);
        int[] flags=Enumerable.Range(0,3).Select(i=>q[i]>0?(p[i]<q[i]?2:3):p[i]>0?1:0).ToArray();
        return new($"حلل f(x)=({PfPoly(RfPoly(r,p,c))})/({PfPoly(RfPoly(r,q,1))}). لكل قيمة بالترتيب {string.Join("، ",r)} أدخل 0 إذا كانت عادية، 1 إذا كانت صفرًا في المجال، 2 إذا كانت تقاربًا رأسيًا، 3 إذا كانت فجوة. حتى إذا كانت قيمة الصيغة المختصرة صفرًا، تبقى الفجوة غير مشمولة.",string.Join(",",flags));
    }
    private static bool RgFactorVerify(PfData d,string[] q)
    {
        var(r,p,e,c)=RgFactors(d);
        if(!PeInts(q,3,out var v))return false;
        for(int i=0;i<3;i++)
        {
            bool excluded=e[i]>0, pole=excluded&&e[i]>p[i], hole=excluded&&!pole, zero=!excluded&&p[i]>0;
            if(v[i]!=(pole?2:hole?3:zero?1:0))return false;
        }
        return true;
    }
    private static (int H,int R,int S,int C,int Mode) RgEquation(PfData d)
    {
        int h=PfNum(d,2121,-5,5),r=h+PfNum(d,2122,1,4),s=h-PfNum(d,2123,1,4),c=PfNonzero(d,2124),m=d.Mode%4;
        return(h,r,s,c,m);
    }
    private static PrQuestion RgEquationGet(PfData d)
    {
        var(h,r,s,c,m)=RgEquation(d);int[] roots=m==0?[r,s]:m==1?[h,r]:m==2?[h,h]:[r,r];
        long[] den=[-h,1],p=RsAdd(RfPoly(roots,[1,1],1),[-(long)c*h,c]);
        int[] solutions=roots.Where(x=>x!=h).Distinct().OrderBy(x=>x).ToArray();
        return new($"حل ({PfPoly(p)})/(x−({h}))={c} في ℝ. أدخل عدد الحلول المختلفة ثم الحلين بالترتيب التصاعدي. ضع صفرًا لكل خانة حل لا تنطبق؛ ارفض الحل الدخيل.",$"{solutions.Length},{(solutions.Length>0?solutions[0]:0)},{(solutions.Length>1?solutions[1]:0)}");
    }
    private static bool RgEquationVerify(PfData d,string[] q)
    {
        if(!PeInts(q,3,out var v)||v[0]<0||v[0]>2)return false;
        var(h,r,s,c,m)=RgEquation(d);long a=m==1||m==2?h:r,b=m==0?s:m==2?h:r;
        int count=(a!=h?1:0)+(b!=h&&b!=a?1:0);
        if(v[0]!=count||count==0&&(v[1]!=0||v[2]!=0)||count==1&&v[2]!=0||count==2&&v[1]>=v[2])return false;
        for(int i=1;i<=count;i++){if(v[i]==h||((BigInteger)v[i]-a)*((BigInteger)v[i]-b)!=0)return false;}
        return true;
    }
    private static (long[] P,long[] Q,long[] Poly) RgAsym(PfData d)
    {
        int h=PfNum(d,2131,-6,6),b=PfNonzero(d,2132),k=PfNonzero(d,2133),t=PfNonzero(d,2134),r=PfNonzero(d,2135);
        long[] den=[-h,1],poly=(d.Mode%4) switch{0=>[0],1=>[k],2=>[k,b],_=>[k,b,t]};
        return(RsAdd(PfMul(den,poly),[r]),den,poly);
    }
    private static PrQuestion RgAsymGet(PfData d)
    {
        var(p,q,poly)=RgAsym(d);long[] a=RsPad(poly,3);
        return new($"للدالة ({PfPoly(p)})/({PfPoly(q)})، أوجد كثيرة الحدود y=Ax²+Bx+C التي يقترب منها الرسم عندما |x| يكبر (قد تكون صفرًا أو ثابتًا أو خطًا). أدخل A،B،C ثم القيمة المستبعدة من المجال.",$"{a[2]},{a[1]},{a[0]},{-q[0]}");
    }
    private static bool RgAsymVerify(PfData d,string[] q)
    {
        if(!PeInts(q,4,out var v)||v.Any(x=>x< -100||x>100))return false;
        var(p,den,poly)=RgAsym(d);
        if(v[3]!=-den[0])return false;
        long[] prod=PfMul(den,[v[2],v[1],v[0]]);
        for(int i=1;i<Math.Max(p.Length,prod.Length);i++)
            if((i<p.Length?p[i]:0)!=(i<prod.Length?prod[i]:0))return false;
        return true;
    }
    private static PrQuestion RgGet(string f,PfData d)=>f[RgPrefix.Length..] switch{"reciprocal_profile"=>RgRecGet(d),"rational_factor_features"=>RgFactorGet(d),"rational_equation_set"=>RgEquationGet(d),"polynomial_asymptote"=>RgAsymGet(d),_=>throw new InvalidOperationException()};
    private static bool RgVerify(string f,PfData d,string[] q)=>f[RgPrefix.Length..] switch{"reciprocal_profile"=>RgRecVerify(d,q),"rational_factor_features"=>RgFactorVerify(d,q),"rational_equation_set"=>RgEquationVerify(d,q),"polynomial_asymptote"=>RgAsymVerify(d,q),_=>false};

    private const string RiPrefix="uae.g11.unified.u06.l04.";
    private static bool RiSupports(string? f)=>f==RiPrefix+"nonlinear_sign_chart";
    private sealed record RiData(int[] Roots,int[] P,int[] Q,int C,int Op,bool NoRoots);
    private static RiData RiMake(PfData d)
    {
        int[] roots=[-PfNum(d,2141,1,6),0,PfNum(d,2142,1,6)];
        int[] p=Enumerable.Range(0,3).Select(i=>PfNum(d,2150+i,0,3)).ToArray(),q=Enumerable.Range(0,3).Select(i=>d.Mode%3==0?0:PfNum(d,2160+i,0,2)).ToArray();
        for(int i=0;i<3;i++)if(p[i]==0&&q[i]==0)p[i]=1;
        if(d.Mode%3==1){p[1]=Math.Max(p[1],1);q[1]=1;}
        return new(roots,p,q,PfNonzero(d,2170),d.Mode%4,d.Mode%7==6);
    }
    private static bool RiWanted(int sign,int op)=>op switch{0=>sign<0,1=>sign<=0,2=>sign>0,_=>sign>=0};
    private static int RiIntervalSign(RiData d,int i)
    {
        int sign=Math.Sign(d.C);
        for(int j=i;j<3;j++)if((d.P[j]+d.Q[j])%2!=0)sign=-sign;
        return sign;
    }
    private static PrQuestion RiGet(string f,PfData seed)
    {
        var d=RiMake(seed);string symbol=new[]{"<","≤",">","≥"}[d.Op];
        if(d.NoRoots)
        {
            return new($"حل {d.C}(x²+1) {symbol} 0. أدخل 1 إذا كان الحل ℝ، و0 إذا كانت مجموعة الحل خالية.",RiWanted(Math.Sign(d.C),d.Op)?"1":"0");
        }
        string p=PfPoly(RfPoly(d.Roots,d.P,d.C)),q=PfPoly(RfPoly(d.Roots,d.Q,1));
        string e=d.Q.All(x=>x==0)?p:$"({p})/({q})";
        long[] flags=Enumerable.Range(0,4).Select(i=>RiWanted(RiIntervalSign(d,i),d.Op)?1L:0L).Concat(Enumerable.Range(0,3).Select(i=>d.Q[i]==0&&d.P[i]>0&&RiWanted(0,d.Op)?1L:0L)).ToArray();
        return new($"حل {e} {symbol} 0 في ℝ. النقاط الحرجة بالترتيب {string.Join("، ",d.Roots)}. أدخل سبع خانات 1 أو0: أولًا شمول الفترات المفتوحة الأربع من اليسار إلى اليمين، ثم شمول النقاط الحرجة الثلاث من اليسار إلى اليمين. نقطة عدم التعريف لا تشمل.",string.Join(",",flags));
    }
    private static bool RiVerify(string f,PfData seed,string[] slots)
    {
        var d=RiMake(seed);
        if(d.NoRoots)return PeInts(slots,1,out var one)&&one[0]==(RiWanted(Math.Sign(d.C),d.Op)?1:0);
        if(!PeInts(slots,7,out var v)||v.Any(x=>x is not (0 or 1)))return false;
        // Independently evaluate exact doubled test coordinates in each open interval.
        int[] t=[2*d.Roots[0]-2,d.Roots[0]+d.Roots[1],d.Roots[1]+d.Roots[2],2*d.Roots[2]+2];
        for(int i=0;i<4;i++)
        {
            BigInteger n=d.C,den=1;
            for(int j=0;j<3;j++){n*=BigInteger.Pow(t[i]-2*d.Roots[j],d.P[j]);den*=BigInteger.Pow(t[i]-2*d.Roots[j],d.Q[j]);}
            if(den==0||v[i]!=(RiWanted(n.Sign*den.Sign,d.Op)?1:0))return false;
        }
        // The first four cells describe open intervals; critical-point flags begin at index 4.
        for(int i=0;i<3;i++)if(v[4+i]!=(d.Q[i]==0&&d.P[i]>0&&RiWanted(0,d.Op)?1:0))return false;
        return true;
    }

}
