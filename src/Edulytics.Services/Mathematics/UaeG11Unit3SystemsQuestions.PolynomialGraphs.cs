using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    const string PgPrefix = "uae.g11.unified.u04.l03.";
    private static bool PgSupports(string? f) => f is not null && f.StartsWith(PgPrefix, StringComparison.Ordinal) &&
        f[PgPrefix.Length..] is "graph_analysis" or "root_multiplicity" or "regression" or "construct_polynomial" or "power_transform" or "degree_leading" or "turning_points" or "root_location" or "graphical_equation" or "ratio_end" or "interval_comparison" or "review_five_number" or "review_stddev" or "log_regression";
    private sealed record PgQuestion(string Prompt, string Answer);
    private sealed record PgFact(long[] P, int[] Roots, int[] Multiplicities, int Extra, int Leading);
    private static long PgValue(long[] p, long x)
    {
        long y=0; for(int i=p.Length-1;i>=0;i--) y=y*x+p[i]; return y;
    }
    private static PgFact PgFactor(PfData d)
    {
        int a=-PfNum(d,600,1,4), b=PfNum(d,601,1,4);
        int[] rs=d.Mode%3==0?[a,0,b]:[a,b];
        int[] ms=rs.Select((r,i)=>1+(d.Mode+i)%3).ToArray();
        int extra=(d.Mode/3)%2, k=PfNonzero(d,605);
        long[] p=[k];
        for(int i=0;i<rs.Length;i++) p=PfMul(p,PfPower([-rs[i],1],ms[i]));
        if(extra==1)p=PfMul(p,[1,0,1]);
        return new(p,rs,ms,extra,k);
    }
    private static string PgFactorPrompt(PgFact e)
    {
        return string.Join(" × ",e.Roots.Select((x,i)=>"("+PfPoly([-x,1])+")"+(e.Multiplicities[i]>1?"^"+e.Multiplicities[i]:"")));
    }
    private static string PgSlots(IEnumerable<long> x)=>string.Join(",",x.Select(v=>N(v)));
    private static int PgLeft(long[] p)=>Math.Sign(p[^1])*(p.Length%2==0?-1:1);
    private static PgQuestion PgRoots(PfData d,bool graph)
    {
        var e=PgFactor(d);
        string prefix=graph?"حدد ملامح الرسم":"حلل وحدد الأصفار";
        string prompt=$"{prefix} للدالة f(x)={PfPoly(e.P)}. أدخل الدرجة، وأقصى عدد لنقاط الدوران، وعدد الأصفار الحقيقية المختلفة، ثم {e.Roots.Length} أزواج (الصفر، تكراره) مرتبة تصاعديًا، ثم إشارتي النهايتين يسارًا ويمينًا (1 للموجبة، −1 للسالبة).";
        var slots=new List<long>{e.P.Length-1,e.P.Length-2,e.Roots.Length};
        for(int i=0;i<e.Roots.Length;i++){slots.Add(e.Roots[i]);slots.Add(e.Multiplicities[i]);}
        slots.Add(PgLeft(e.P));slots.Add(Math.Sign(e.P[^1]));
        return new(prompt,PgSlots(slots));
    }
    private static PgQuestion PgConstruct(PfData d)
    {
        var e=PgFactor(d);
        string req=string.Join("؛ ",e.Roots.Select((r,i)=>$"الصفر {r} بتكرار {e.Multiplicities[i]}"));
        string extra=e.Extra==0?"":" واضرب أيضًا في العامل x²+1";
        return new($"أنشئ كثيرة حدود تحقق {req}، ومعاملها الرئيس {e.Leading}{extra}. اكتب معاملات كثيرة الحدود تنازليًا ({e.P.Length} خانة)، وضع صفرًا للقوى الغائبة.",PgSlots(e.P.Reverse()));
    }
    private static PgQuestion PgTransform(PfData d)
    {
        int n=2+d.Mode%4,h=PfNum(d,620,-4,4),k=PfNum(d,621,-6,6),a=PfNonzero(d,622);
        return new($"انطلق من y=x^{n}. للدالة f(x)=({a})({PfPoly([-h,1])})^{n}+({k})، أدخل n والإزاحة الأفقية h والرأسية k والمعامل الرأسي a، ثم إشارتي الطرفين الأيسر والأيمن (1 أو −1).", $"{n},{h},{k},{a},{Math.Sign(a)*(n%2==0?1:-1)},{Math.Sign(a)}");
    }
    private static PgQuestion PgDegree(PfData d)
    {
        int n=2+d.Mode%7,a=PfNonzero(d,630),b=PfNonzero(d,631),k=PfNonzero(d,632);
        if(d.Mode%5==0)return new($"هل {a}x^{n}+({b})xy+({k}) كثيرة حدود في متغير واحد؟ أدخل 0،0،0 إن لم تكن، أو 1 ثم الدرجة والمعامل الرئيس.","0,0,0");
        if(d.Mode%5==1)return new($"هل {a}x^{n}+({b})/x+({k}) كثيرة حدود في متغير واحد؟ أدخل 0،0،0 إن لم تكن، أو 1 ثم الدرجة والمعامل الرئيس.","0,0,0");
        if(d.Mode%5==2)return new($"بعد التوزيع، هل ({a}x+({b}))(x+({k})) كثيرة حدود في متغير واحد؟ أدخل 1 ثم الدرجة والمعامل الرئيس أو 0،0،0.",$"1,2,{a}");
        return new($"هل {k}+({b})x+({a})x^{n} كثيرة حدود في متغير واحد؟ أدخل 1 ثم الدرجة والمعامل الرئيس أو 0،0،0.",$"1,{n},{a}");
    }
    private static PgQuestion PgTurns(PfData d)
    {
        int a=PfNonzero(d,640),h=PfNum(d,641,-3,3),k=PfNum(d,642,-5,5),r=PfNum(d,643,1,3);
        if(d.Mode%3==0)
            return new($"ارسم f(x)=({a})({PfPoly([-h,1])})²+({k}). أدخل إحداثيي نقطة الدوران x,y ونوعها (1 عظمى، −1 صغرى).",$"{h},{k},{-Math.Sign(a)}");
        if(d.Mode%3==1)return new($"ارسم f(x)=({a})[({PfPoly([-h,1])})³−{3*r*r}({PfPoly([-h,1])})]+({k}). أدخل إحداثيي كل نقطة دوران ونوعها (1 عظمى، −1 صغرى) مرتبة من اليسار إلى اليمين؛ ست قيم.",$"{h-r},{k+2*a*r*r*r},{Math.Sign(a)},{h+r},{k-2*a*r*r*r},{-Math.Sign(a)}");
        return new($"ارسم f(x)=({a})[({PfPoly([-h,1])})²−{r*r}]²+({k}). أدخل إحداثيي كل نقطة دوران ونوعها (1 عظمى، −1 صغرى)، مرتبة من اليسار إلى اليمين؛ تسع قيم.",$"{h-r},{k},{-Math.Sign(a)},{h},{a*r*r*r*r+k},{Math.Sign(a)},{h+r},{k},{-Math.Sign(a)}");
    }
    private sealed record PgRadicalData(long[] P,int H,int M,int? IntegerRoot,int Degree);
    private static PgRadicalData PgRadical(PfData d)
    {
        int h=PfNum(d,650,-4,4),m=new[]{2,3,5,6,7,8}[d.Mode%6],mode=d.Mode%7;
        long[] p=[h*h-m,-2*h,1];
        int? r=null;
        if(mode==1||mode==3||mode==4||mode==5){r=h+4+PfNum(d,651,0,2);p=PfMul(p,[-r.Value,1]);}
        if(mode==2||mode==4||mode==6)p=PfMul(p,[1,0,1]);
        if(mode==3)p=PfMul(p,[-r!.Value,1]);
        if(mode==5)p=PfMul(p,[1,0,1]);
        if(mode==6)p=PfMul(PfMul(p,[1,0,1]),[1,0,1]);
        return new(p,h,m,r,p.Length-1);
    }
    private static PgQuestion PgBracket(PfData d)
    {
        var e=PgRadical(d);int h=e.H,n=(int)Math.Sqrt(e.M);
        string a=$"{h-n-1},{h-n},{h+n},{h+n+1}";
        if(e.IntegerRoot is int r)a+=","+r+","+r;
        return new($"حدد لكل صفر حقيقي لـ f(x)={PfPoly(e.P)} العددين الصحيحين المتتاليين المحيطين به. للصفر الصحيح أدخل العدد مرتين. رتب الأزواج من اليسار إلى اليمين؛ {(e.IntegerRoot.HasValue?6:4)} خانات.",a);
    }
    private static bool PgBracketVerify(PfData d,string[] q)
    {
        var e=PgRadical(d);int count=e.IntegerRoot.HasValue?3:2;
        if(q.Length!=2*count)return false;
        long prev=long.MinValue;
        for(int i=0;i<count;i++)
        {
            if(!Rational(q[2*i],out long a,out long ad)||ad==0||a%ad!=0||!Rational(q[2*i+1],out long b,out long bd)||bd==0||b%bd!=0)return false;
            a/=ad;b/=bd;
            if(a is <-12 or >12||b is <-12 or >12||a<prev||b<a||b-a>1)return false;
            // Direct polynomial evaluation verifies a zero or an open sign-change bracket.
            long va=PgValue(e.P,a),vb=PgValue(e.P,b);
            if(a==b){if(va!=0)return false;}else if(va==0||vb==0||Math.Sign(va)==Math.Sign(vb))return false;
            if(i>0&&a==prev&&a==b&&Eq(q[2*i-2],a))return false;
            prev=b;
        }
        // Every generated noninteger root belongs to a distinct open bracket; the optional integer root is separate.
        return true;
    }
    private static long PgRoundedRadical(int m)
    {
        long n=(long)Math.Sqrt(10000L*m);
        return (2*n+1)*(2*n+1)<40000L*m?n+1:n;
    }
    private static PgQuestion PgGraphEq(PfData d)
    {
        var e=PgRadical(d);int k=PfNum(d,662,-8,8);
        var p=e.P.ToArray();p[0]+=k;
        long x=PgRoundedRadical(e.M);
        string a=N(100L*e.H-x,100)+","+N(100L*e.H+x,100);
        if(e.IntegerRoot is int r)a+=","+r;
        return new($"حل بيانيًا {PfPoly(p)}={k}. ارسم الطرفين أو الفرق، ثم أدخل جميع الحلول الحقيقية المختلفة مرتبة تصاعديًا لأقرب جزء من مئة. اكتب الأعداد العشرية.",a);
    }
    private static bool PgGraphEqVerify(PfData d,string[] q)
    {
        var e=PgRadical(d);
        if(q.Length!=(e.IntegerRoot.HasValue?3:2))return false;
        for(int i=0;i<2;i++)
        {
            if(!Rational(q[i],out long a,out long b)||b==0||a is <-10000000 or >10000000)return false;
            BigInteger v=(BigInteger)a*100;
            if(v%b!=0)return false;v/=b;
            BigInteger z=i==0?100L*e.H-v:v-100L*e.H;
            if(z<=0)return false;
            // Independently check the exact half-cent rounding interval for sqrt(M).
            BigInteger low=2*z-1,high=2*z+1,target=40000L*e.M;
            if(low*low>target||high*high<=target)return false;
        }
        return !e.IntegerRoot.HasValue||Eq(q[2],e.IntegerRoot.Value);
    }
    private sealed record PgRegression(long[] Coeff,long[] X,long[] Y,int Degree,int Target);
    private static PgRegression PgReg(PfData d)
    {
        // Sixth-difference residual has zero moments through degree 5.
        int n=1+d.Mode%4;long[] p=Enumerable.Range(0,n+1).Select(i=>(long)PfNonzero(d,680+i)).ToArray();
        long[] xs=[-3,-2,-1,0,1,2,3], noise=[1,-6,15,-20,15,-6,1];
        int v=PfNum(d,690,1,3),target=PfNum(d,691,-2,2);
        long[] ys=xs.Select((x,i)=>PgValue(p,x)+v*noise[i]).ToArray();
        return new(p,xs,ys,n,target);
    }
    private static PgQuestion PgRegressionQuestion(PfData d)
    {
        var z=PgReg(d);
        long s=z.Y.Sum(),ss=z.Y.Sum(x=>x*x),err=z.X.Select((x,i)=>z.Y[i]-PgValue(z.Coeff,x)).Sum(x=>x*x);
        long den=z.Y.Length*ss-s*s,num=den-z.Y.Length*err;
        return new($"أوجد انحدار كثيرة حدود من الدرجة {z.Degree} بطريقة المربعات الصغرى للبيانات x=[{PgSlots(z.X)}]، y=[{PgSlots(z.Y)}]. أدخل معاملات النموذج تنازليًا، ثم القيمة المتوقعة عند x={z.Target}، ثم معامل التحديد R² في صورة كسر دقيق.",PgSlots(z.Coeff.Reverse().Concat(new[]{PgValue(z.Coeff,z.Target)}))+","+N(num,den));
    }
    private static PgQuestion PgGet(string f,PfData d)=>f[PgPrefix.Length..] switch
    {
        "graph_analysis"=>PgRoots(d,true),"root_multiplicity"=>PgRoots(d,false),
        "construct_polynomial"=>PgConstruct(d),"power_transform"=>PgTransform(d),
        "degree_leading"=>PgDegree(d),"turning_points"=>PgTurns(d),
        "root_location"=>PgBracket(d),"graphical_equation"=>PgGraphEq(d),
        "regression"=>PgRegressionQuestion(d),"log_regression"=>PgLogQuestion(d),"ratio_end"=>PgRatio(d),"interval_comparison"=>PgInterval(d),"review_five_number"=>PgFive(d),"review_stddev"=>PgStd(d),_=>throw new InvalidOperationException()
    };
    private static Item PgBuild(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"seed",random.Next(10000)},{"mode",random.Next(21)},{"den",random.Next(1,4)}};
        if(!PgSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();
        var q=PgGet(f,d);return new(f,q.Prompt,q.Answer,AssessmentItemType.ShortAnswer,p);
    }
    private static string PgSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!PgSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();
        return PgGet(f,d).Answer;
    }
    private static bool PgReadSlots(string[] q,out BigInteger[] n,out BigInteger[] den)
    {
        n=new BigInteger[q.Length];den=new BigInteger[q.Length];
        for(int i=0;i<q.Length;i++){if(!Rational(q[i],out long a,out long b)||b==0)return false;n[i]=a;den[i]=b;}
        return true;
    }
    private static bool PgRegressionVerify(PfData d,string[] q,bool log=false)
    {
        var z=log?PgLogReg(d):PgReg(d);int k=z.Degree+1;
        if(q.Length!=k+2||!PgReadSlots(q,out var nums,out var ds))return false;
        BigInteger scale=1;for(int i=0;i<k;i++)scale*=ds[i];
        var c=Enumerable.Range(0,k).Select(i=>nums[k-1-i]*(scale/ds[k-1-i])).ToArray();
        BigInteger Pred(long x){BigInteger v=0;for(int i=k-1;i>=0;i--)v=v*x+c[i];return v;}
        var residual=z.X.Select((x,i)=>z.Y[i]*scale-Pred(x)).ToArray();
        // Verify all normal equations, not equality with generator coefficients.
        for(int j=0;j<k;j++)
        {
            BigInteger moment=0;for(int i=0;i<z.X.Length;i++)moment+=residual[i]*BigInteger.Pow(z.X[i],j);
            if(moment!=0)return false;
        }
        if(nums[k]*scale!=Pred(z.Target)*ds[k])return false;
        BigInteger err=residual.Aggregate(BigInteger.Zero,(s,v)=>s+v*v);
        long sum=z.Y.Sum(),sq=z.Y.Sum(v=>v*v);
        BigInteger sst=(z.Y.Length*sq-sum*sum)*scale*scale;
        return sst!=0&&nums[k+1]*sst==(sst-z.Y.Length*err)*ds[k+1];
    }
    private static bool PgVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!PgSupports(f)||!PfRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        var q=CrParts(raw);
        if(f==PgPrefix+"regression"||f==PgPrefix+"log_regression")return PgRegressionVerify(d,q,f.EndsWith("log_regression",StringComparison.Ordinal));
        if(f==PgPrefix+"graph_analysis"||f==PgPrefix+"root_multiplicity")return PgRootVerify(d,q);
        if(f==PgPrefix+"root_location")return PgBracketVerify(d,q);
        if(f==PgPrefix+"graphical_equation")return PgGraphEqVerify(d,q);
        if(f==PgPrefix+"construct_polynomial")
        {
            var e=PgFactor(d);
            if(q.Length!=e.P.Length||!PgReadSlots(q,out var n,out var den))return false;
            for(int i=0;i<q.Length;i++)if(n[i]!=e.P[^(i+1)]*den[i])return false;
            return true;
        }
        string[] expected=PgGet(f,d).Answer.Split(',');
        if(q.Length!=expected.Length)return false;
        for(int i=0;i<q.Length;i++)if(!Rational(expected[i],out long n,out long den)||!Eq(q[i],n,den))return false;
        return true;
    }
    private static PgQuestion PgRatio(PfData d)
    {
        int n=3+d.Mode%5,m=1+d.Mode%2,a=PfNonzero(d,700),b=PfNonzero(d,701);
        int delta=n-m,s=Math.Sign(a)*Math.Sign(b);
        return new($"إذا كانت درجة f هي {n} ومعاملها الرئيس {a}، ودرجة g هي {m} ومعاملها الرئيس {b}، فحدد فرق الدرجتين وإشارتي نهايتي f/g يسارًا ويمينًا (1 موجب، −1 سالب).",$"{delta},{s*(delta%2==0?1:-1)},{s}");
    }
    private static PgQuestion PgInterval(PfData d)
    {
        int h=PfNum(d,710,1,6),u=PfNum(d,711,1,5),slot=1+d.Mode%4;
        string pole=$"({PfPoly([u,1])})/({PfPoly([-h,1])})";
        var options=new List<string>{$"x²+{u}",$"{u}x",$"(x−{u})/(x+1)"};
        options.Insert(slot-1,pole);
        return new($"على المجال {h}<x≤{h+1}، أي دالة غير محدودة أعلى؟ "+string.Join("؛ ",options.Select((v,i)=>$"{i+1}: {v}"))+". أدخل رقمها.",N(slot));
    }
    private static long[] PgReviewData(PfData d)
    {
        int a=PfNum(d,720,5,30);
        return Enumerable.Range(0,8).Select(i=>(long)(a+PfNum(d,721+i,0,20))).OrderBy(x=>x).ToArray();
    }
    private static PgQuestion PgFive(PfData d)
    {
        var x=PgReviewData(d);
        return new($"للبيانات {PgSlots(x.Reverse())}، أدخل الملخص الخماسي: أصغر قيمة، Q1، الوسيط، Q3، أكبر قيمة. استخدم وسيطي النصفين.",string.Join(",",new[]{N(x[0]),N(x[1]+x[2],2),N(x[3]+x[4],2),N(x[5]+x[6],2),N(x[7])}));
    }
    private static PgQuestion PgStd(PfData d)
    {
        var x=PgReviewData(d);long n=x.Length,sum=x.Sum(),sq=x.Sum(v=>v*v);
        long vn=n*sq-sum*sum,vd=n*n;
        long rounded=(long)Math.Round(100*Math.Sqrt((double)vn/vd),MidpointRounding.AwayFromZero);
        return new($"للبيانات {PgSlots(x)}، أوجد التباين السكاني بدقة، ثم الانحراف المعياري السكاني لأقرب جزء من مئة. أدخل القيمتين.",N(vn,vd)+","+N(rounded,100));
    }
    private static PgRegression PgLogReg(PfData d)
    {
        long[] k=[0,1,2,3,4,5,6],p=[PfNum(d,730,10,30),PfNonzero(d,731)],noise=[1,-6,15,-20,15,-6,1];
        long[] y=k.Select((v,i)=>PgValue(p,v)+noise[i]).ToArray();
        return new(p,k,y,1,PfNum(d,732,1,5));
    }
    private static PgQuestion PgLogQuestion(PfData d)
    {
        var z=PgLogReg(d);long sum=z.Y.Sum(),ss=z.Y.Sum(x=>x*x),err=z.X.Select((x,i)=>z.Y[i]-PgValue(z.Coeff,x)).Sum(x=>x*x);
        long den=z.Y.Length*ss-sum*sum,num=den-z.Y.Length*err;
        return new($"أوجد انحدار y=a+b log₂(x) للبيانات x=[{PgSlots(z.X.Select(k=>1L<<(int)k))}]، y=[{PgSlots(z.Y)}]. أدخل b ثم a ثم القيمة المتوقعة عند x={1L<<z.Target} ثم R² بدقة. جميع المدخلات موجبة.",PgSlots(z.Coeff.Reverse().Concat(new[]{PgValue(z.Coeff,z.Target)}))+","+N(num,den));
    }
    private static bool PgDivideLinear(ref long[] p,long r)
    {
        if(p.Length<2)return false;
        long[] q=new long[p.Length-1];q[^1]=p[^1];
        for(int i=q.Length-2;i>=0;i--)q[i]=p[i+1]+r*q[i+1];
        if(p[0]+r*q[0]!=0)return false;
        p=q;return true;
    }
    private static bool PgRootVerify(PfData d,string[] q)
    {
        var e=PgFactor(d);int k=e.Roots.Length;
        if(q.Length!=5+2*k)return false;
        if(!Eq(q[0],e.P.Length-1)||!Eq(q[1],e.P.Length-2)||!Eq(q[2],k))return false;
        long[] p=e.P.ToArray();long previous=long.MinValue;
        for(int i=0;i<k;i++)
        {
            if(!Rational(q[3+2*i],out long r,out long rd)||rd==0||r%rd!=0)return false;
            r/=rd;if(r<=previous||r is <-20 or >20)return false;previous=r;
            if(!Rational(q[4+2*i],out long m,out long md)||md==0||m%md!=0)return false;
            m/=md;if(m is <1 or >8)return false;
            for(int j=0;j<m;j++)if(!PgDivideLinear(ref p,r))return false;
            if(PgValue(p,r)==0)return false;
        }
        // Remaining factor has no real zeros: nonzero constant or strictly negative discriminant.
        if(p.Length!=1 && !(p.Length==3 && p[1]*p[1]-4*p[0]*p[2]<0))return false;
        return Eq(q[^2],PgLeft(e.P))&&Eq(q[^1],Math.Sign(e.P[^1]));
    }
}
