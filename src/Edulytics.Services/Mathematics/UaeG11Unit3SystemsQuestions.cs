using System.Globalization;
using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// Lesson-scoped extension of the shared exact practice engine. Stage D pending.
internal static partial class UaeG11Unit3SystemsQuestions
{
    const string Prefix="uae.g11.unified.u03.l01.";
    internal sealed record Item(string Family,string Prompt,string Solution,AssessmentItemType ItemType,IReadOnlyDictionary<string,int> Parameters);
    private sealed record Data(int A,int B,int C,int D,int E,int F,int G,int H,int I,int X,int Y,int S,int T,int Mode);
    internal static bool Supports(string? f)=>SharedCalculusStatisticsSupports(f) || ELRSupports(f) || ELXSupports(f) || ELPowSupports(f) || NLRegSupports(f) || GeomSupports(f) || ELSupports(f) || CNLogSupports(f) || LogPropSupports(f) || LogSupports(f) || ExpSupports(f) || PrSupports(f) || ZrSupports(f) || RtSupports(f) || PeSupports(f) || PgSupports(f) || PdSupports(f) || PoSupports(f) || PfSupports(f) || CramerSupports(f) || MatrixProductTaskSupports(f) || MatrixProductSupports(f) || MatrixOpsSupports(f) || MatrixFundSupports(f) || RowSupports(f) || OptSupports(f) || InequalitySupports(f) || (f is not null && f.StartsWith(Prefix,StringComparison.Ordinal) &&
        f[Prefix.Length..] is "system_solution" or "system_classification" or "system_approximate" or "system_membership" or "system_break_even" or "system_parameter");
    private static bool Read(IReadOnlyDictionary<string,int> p,out Data v)
    {
        v=new(0,0,0,0,0,0,0,0,0,0,0,0,0,0);
        string[] keys=["a","b","c","d","e","f","g","h","i","x","y","s","t","mode"];
        if(keys.Any(k=>!p.ContainsKey(k)||p[k]<-10000||p[k]>10000))return false;
        v=new(p["a"],p["b"],p["c"],p["d"],p["e"],p["f"],p["g"],p["h"],p["i"],p["x"],p["y"],p["s"],p["t"],p["mode"]);
        return v.S is 1 or 2 or 10 && v.T is 1 or 2 or 10 && v.Mode is >=0 and <=5;
    }
    private static long Det(Data z)=>(long)z.A*z.E-(long)z.B*z.D;
    private static long Nx(Data z)=>(long)z.C*z.E-(long)z.B*z.F;
    private static long Ny(Data z)=>(long)z.A*z.F-(long)z.C*z.D;
    private static int Class(Data z)=>Det(z)!=0?1:Nx(z)==0&&Ny(z)==0?2:0;
    private static string N(long n,long d=1)
    {
        if(d==0)throw new InvalidOperationException("zero denominator");
        if(d<0){n=-n;d=-d;}
        long a=Math.Abs(n),b=d;
        while(b!=0){long r=a%b;a=b;b=r;}
        n/=a;d/=a;
        return d==1?n.ToString(CultureInfo.InvariantCulture):FormattableString.Invariant($"{n}/{d}");
    }
    private static string R(long n,long d)
    {
        long sign=Math.Sign(n)*Math.Sign(d), m=Math.Abs(n)*100, q=Math.Abs(d);
        long k=m/q+(2*(m%q)>=q?1:0);
        return (sign*k/100m).ToString("0.00",CultureInfo.InvariantCulture);
    }
    private static string C(int n,int s)=>s==10?(n/10m).ToString("0.0",CultureInfo.InvariantCulture):N(n,s);
    private static string Equation(int a,int b,int c,int s)=>$"({C(a,s)})x + ({C(b,s)})y = {C(c,s)}";
    private static int Member(int a,int b,int c,Data z)=>(long)a*z.X+(long)b*z.Y==c?1:0;
    private static long Profit(Data z,long n)=>(long)(z.E-z.B)*n-z.A+z.D;
    private static bool Valid(string f,Data z)=>f switch
    {
        Prefix+"system_solution" or Prefix+"system_approximate"=>Det(z)!=0,
        Prefix+"system_classification"=>(z.A!=0||z.B!=0)&&(z.D!=0||z.E!=0),
        Prefix+"system_membership"=>(z.A!=0||z.B!=0)&&(z.D!=0||z.E!=0)&&(z.G!=0||z.H!=0),
        Prefix+"system_break_even"=>z.A>=0&&z.D<=0&&z.E>z.B&&z.X>=0,
        Prefix+"system_parameter"=>z.A>=2&&z.A<=20,
        _=>false
    };
    internal static Item Build(string f,Random random)
    {
        if(SharedCalculusStatisticsSupports(f))return SharedCalculusStatisticsBuild(f,random);
        if(NLRegSupports(f))return NLRegBuild(f,random);
        if(GeomSupports(f))return GeomBuild(f,random);
        if(ELRSupports(f))return ELRBuild(f,random);
        if(ELXSupports(f))return ELXBuild(f,random);
        if(ELPowSupports(f))return ELPowBuild(f,random);
        if(ELSupports(f))return ELBuild(f,random);
        if(CNLogSupports(f))return CNLogBuild(f,random);
        if(LogPropSupports(f))return LogPropBuild(f,random);
        if(LogSupports(f))return LogBuild(f,random);
        if(ExpSupports(f))return ExpBuild(f,random);
        if(PrSupports(f))return PrBuild(f,random);
        if(ZrSupports(f))return ZrBuild(f,random);
        if(RtSupports(f))return RtBuild(f,random);
        if(PeSupports(f))return PeBuild(f,random);
        if(PgSupports(f))return PgBuild(f,random);
        if(PdSupports(f))return PdBuild(f,random);
        if(PoSupports(f))return PoBuild(f,random);
        if(PfSupports(f))return PfBuild(f,random);
        if(CramerSupports(f))return BuildCramer(f,random);
        if(MatrixProductTaskSupports(f))return BuildMatrixProductTask(f,random);
        if(MatrixProductSupports(f))return BuildMatrixProduct(f,random);
        if(MatrixOpsSupports(f))return BuildMatrixOps(f,random);
        if(MatrixFundSupports(f))return BuildMatrixFund(f,random);
        if(RowSupports(f))return BuildRow(f,random);
        if(OptSupports(f))return OptBuild(f,random);
        if(InequalitySupports(f))return BuildInequality(f,random);
        if(!Supports(f))throw new InvalidOperationException("Unsupported systems family");
        int a=random.Next(2,8), b=random.Next(1,6), d=random.Next(1,6), e=-random.Next(2,7);
        int c=random.Next(-15,16), g=random.Next(1,5), h=random.Next(1,5), k=random.Next(-12,13);
        int x=random.Next(-5,6),y=random.Next(-5,6),i=g*x+h*y;
        int mode=random.Next(6),s=mode%3==0?1:mode%3==1?2:10,t=mode%2==0?1:10;
        if(f==Prefix+"system_classification"&&mode%3!=1){d=2*a;e=2*b;k=2*c+(mode%3==0?1:0);}
        if(f==Prefix+"system_membership"){c=a*x+b*y;k=d*x+e*y+(mode%2);i=g*x+h*y+(mode%3==0?1:0);}
        if(f==Prefix+"system_break_even"){a=random.Next(100,501);b=random.Next(10,46);d=-random.Next(0,101);e=b+random.Next(5,26);x=random.Next(20,101);}
        if(f==Prefix+"system_parameter")a=random.Next(2,11);
        var p=new Dictionary<string,int>{{"a",a},{"b",b},{"c",c},{"d",d},{"e",e},{"f",k},{"g",g},{"h",h},{"i",i},{"x",x},{"y",y},{"s",s},{"t",t},{"mode",mode}};
        string eq=Equation(a,b,c,s)+" ؛ "+Equation(d,e,k,t);
        string prompt=f switch
        {
            Prefix+"system_solution"=>$"حل النظام: {eq}. استخدم {((mode%3) switch {0=>"التعويض",1=>"الحذف",_=>"جدولاً أو تمثيلاً بيانياً ثم تحقق جبرياً"})}. أدخل x,y ككسرين دقيقين أو قيمتين مكافئتين.",
            Prefix+"system_classification"=>$"صنف النظام: {eq}. أدخل 0 إذا لم يوجد حل، 1 إذا وجد حل واحد، 2 إذا وجدت حلول غير منتهية.",
            Prefix+"system_approximate"=>$"حل النظام: {eq}. قرب x وy إلى أقرب جزء من مئة، وأدخلهما بالترتيب.",
            Prefix+"system_membership"=>$"للنقطة ({x},{y}) والمعادلات {eq} ؛ {Equation(g,h,i,1)}، أدخل 1 إذا حققت النقطة المعادلة و0 إن لم تحققها، ثم 1 أو 0 لكونها حلاً للنظام كله (أربع قيم).",
            Prefix+"system_break_even"=>$"التكلفة C={a}+{b}x والإيراد R={d}+{e}x بالدرهم. أدخل نقطة التعادل الدقيقة x، ثم أصغر عدد صحيح من الوحدات لا يحقق خسارة، ثم الربح عند بيع {x} وحدة.",
            Prefix+"system_parameter"=>$"إذا كان (b−1,b−2) حلاً للنظام −6ax+3ay=−{3*a}a و2bx−by={a*a}، أدخل قيمة b السالبة ثم الموجبة ثم قيمة a اللازمة عند b السالبة. فسر حالة b الموجبة للمعلم.",
            _=>throw new InvalidOperationException()
        };
        return new(f,prompt,Solve(f,p),AssessmentItemType.ShortAnswer,p);
    }
    internal static string Solve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(SharedCalculusStatisticsSupports(f))return SharedCalculusStatisticsSolve(f,p);
        if(NLRegSupports(f))return NLRegSolve(f,p);
        if(GeomSupports(f))return GeomSolve(f,p);
        if(ELRSupports(f))return ELRSolve(f,p);
        if(ELXSupports(f))return ELXSolve(f,p);
        if(ELPowSupports(f))return ELPowSolve(f,p);
        if(ELSupports(f))return ELSolve(f,p);
        if(CNLogSupports(f))return CNLogSolve(f,p);
        if(LogPropSupports(f))return LogPropSolve(f,p);
        if(LogSupports(f))return LogSolve(f,p);
        if(ExpSupports(f))return ExpSolve(f,p);
        if(PrSupports(f))return PrSolve(f,p);
        if(ZrSupports(f))return ZrSolve(f,p);
        if(RtSupports(f))return RtSolve(f,p);
        if(PeSupports(f))return PeSolve(f,p);
        if(PgSupports(f))return PgSolve(f,p);
        if(PdSupports(f))return PdSolve(f,p);
        if(PoSupports(f))return PoSolve(f,p);
        if(PfSupports(f))return PfSolve(f,p);
        if(CramerSupports(f))return SolveCramer(f,p);
        if(MatrixProductTaskSupports(f))return SolveMatrixProductTask(f,p);
        if(MatrixProductSupports(f))return SolveMatrixProduct(f,p);
        if(MatrixOpsSupports(f))return SolveMatrixOps(f,p);
        if(MatrixFundSupports(f))return SolveMatrixFund(f,p);
        if(RowSupports(f))return SolveRow(f,p);
        if(OptSupports(f))return OptSolve(f,p);
        if(InequalitySupports(f))return SolveInequality(f,p);
        if(!Read(p,out var z)||!Valid(f,z))throw new InvalidOperationException("Invalid systems parameters");
        return f switch
        {
            Prefix+"system_solution"=>N(Nx(z),Det(z))+","+N(Ny(z),Det(z)),
            Prefix+"system_approximate"=>R(Nx(z),Det(z))+","+R(Ny(z),Det(z)),
            Prefix+"system_classification"=>N(Class(z)),
            Prefix+"system_membership"=>string.Join(",",new[]{Member(z.A,z.B,z.C,z),Member(z.D,z.E,z.F,z),Member(z.G,z.H,z.I,z),Member(z.A,z.B,z.C,z)*Member(z.D,z.E,z.F,z)*Member(z.G,z.H,z.I,z)}),
            Prefix+"system_break_even"=>N(z.A-z.D,z.E-z.B)+","+N(((long)z.A-z.D+z.E-z.B-1)/(z.E-z.B))+","+N(Profit(z,z.X)),
            Prefix+"system_parameter"=>$"{-z.A},{z.A},0",
            _=>throw new InvalidOperationException()
        };
    }
    private static bool Eq(string s,long n,long d=1)=>Rational(s,out long a,out long b)&&(BigInteger)a*d==(BigInteger)n*b;
    internal static bool Verify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(SharedCalculusStatisticsSupports(f))return SharedCalculusStatisticsVerify(f,p,raw);
        if(NLRegSupports(f))return NLRegVerify(f,p,raw);
        if(GeomSupports(f))return GeomVerify(f,p,raw);
        if(ELRSupports(f))return ELRVerify(f,p,raw);
        if(ELXSupports(f))return ELXVerify(f,p,raw);
        if(ELPowSupports(f))return ELPowVerify(f,p,raw);
        if(ELSupports(f))return ELVerify(f,p,raw);
        if(CNLogSupports(f))return CNLogVerify(f,p,raw);
        if(LogPropSupports(f))return LogPropVerify(f,p,raw);
        if(LogSupports(f))return LogVerify(f,p,raw);
        if(ExpSupports(f))return ExpVerify(f,p,raw);
        if(PrSupports(f))return PrVerify(f,p,raw);
        if(ZrSupports(f))return ZrVerify(f,p,raw);
        if(RtSupports(f))return RtVerify(f,p,raw);
        if(PeSupports(f))return PeVerify(f,p,raw);
        if(PgSupports(f))return PgVerify(f,p,raw);
        if(PdSupports(f))return PdVerify(f,p,raw);
        if(PoSupports(f))return PoVerify(f,p,raw);
        if(PfSupports(f))return PfVerify(f,p,raw);
        if(CramerSupports(f))return VerifyCramer(f,p,raw);
        if(MatrixProductTaskSupports(f))return VerifyMatrixProductTask(f,p,raw);
        if(MatrixProductSupports(f))return VerifyMatrixProduct(f,p,raw);
        if(MatrixOpsSupports(f))return VerifyMatrixOps(f,p,raw);
        if(MatrixFundSupports(f))return VerifyMatrixFund(f,p,raw);
        if(RowSupports(f))return VerifyRow(f,p,raw);
        if(OptSupports(f))return OptVerify(f,p,raw);
        if(InequalitySupports(f))return VerifyInequality(f,p,raw);
        if(!Read(p,out var z)||!Valid(f,z)||string.IsNullOrWhiteSpace(raw)||raw.Length>512)return false;
        string[] q=Normalize(raw).Trim('(',')').Split(',');
        if(f==Prefix+"system_solution")
        {
            if(q.Length!=2||!Rational(q[0],out long xn,out long xd)||!Rational(q[1],out long yn,out long yd))return false;
            return (BigInteger)z.A*xn*yd+(BigInteger)z.B*yn*xd==(BigInteger)z.C*xd*yd &&
                   (BigInteger)z.D*xn*yd+(BigInteger)z.E*yn*xd==(BigInteger)z.F*xd*yd;
        }
        if(f==Prefix+"system_approximate")
        {
            if(q.Length!=2)return false;
            long det=Det(z),nx=Nx(z),ny=Ny(z);
            return Eq(q[0],(long)(100m*Math.Round((decimal)nx/det,2,MidpointRounding.AwayFromZero)),100)&&
                   Eq(q[1],(long)(100m*Math.Round((decimal)ny/det,2,MidpointRounding.AwayFromZero)),100);
        }
        if(f==Prefix+"system_classification")
        {
            int expected=(long)z.A*z.E!=(long)z.B*z.D?1:
                (long)z.A*z.F==(long)z.D*z.C&&(long)z.B*z.F==(long)z.E*z.C?2:0;
            return q.Length==1&&Eq(q[0],expected);
        }
        if(f==Prefix+"system_membership")
        {
            int a=Member(z.A,z.B,z.C,z),b=Member(z.D,z.E,z.F,z),c=Member(z.G,z.H,z.I,z);
            return q.Length==4&&Eq(q[0],a)&&Eq(q[1],b)&&Eq(q[2],c)&&Eq(q[3],a*b*c);
        }
        if(f==Prefix+"system_break_even")
        {
            if(q.Length!=3||!Rational(q[1],out long n,out long d)||n%d!=0)return false;
            long k=n/d;
            return k>=0&&k<=100000&&Eq(q[0],z.A-z.D,z.E-z.B)&&Profit(z,k)>=0&&(k==0||Profit(z,k-1)<0)&&Eq(q[2],Profit(z,z.X));
        }
        return f==Prefix+"system_parameter"&&q.Length==3&&Eq(q[0],-z.A)&&Eq(q[1],z.A)&&Eq(q[2],0);
    }
}
