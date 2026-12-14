using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    const string PfPrefix="uae.g11.unified.u03.l09.";
    private static bool PfSupports(string? f)=>f is PfPrefix+"decomposition" or PfPrefix+"parameter_coefficients" or PfPrefix+"graph_features" or PfPrefix+"end_behavior" or PfPrefix+"identity_check" or PfPrefix+"rectangular_system" or PfPrefix+"trig_simplify" or PfPrefix+"sine_model" or PfPrefix+"circle_standard" or PfPrefix+"rational_sum";
    private sealed record PfData(int Seed,int Mode,int Den);
    private sealed record PfFactor(long[] P,int Power);
    private sealed record PfExercise(PfFactor[] Factors,long[] Denominator,long[] Numerator,long[][] Basis,int[] Coeff,int QCount);
    private static bool PfRead(IReadOnlyDictionary<string,int> p,out PfData d)
    {
        d=new(0,0,1);
        if(p.Count!=3||!p.TryGetValue("seed",out int s)||!p.TryGetValue("mode",out int m)||!p.TryGetValue("den",out int den)||s is <0 or >9999||m is <0 or >20||den is <1 or >3)return false;
        d=new(s,m,den);return true;
    }
    private static int PfNum(PfData d,int salt,int lo,int hi)=>CrNum(new CrData(d.Seed,d.Mode,d.Den),salt,lo,hi);
    private static int PfNonzero(PfData d,int salt)=>PfNum(d,salt,1,5)*(PfNum(d,salt+100,0,1)==0?-1:1);
    private static long[] PfMul(long[] a,long[] b)
    {
        var p=new long[a.Length+b.Length-1];
        for(int i=0;i<a.Length;i++)for(int j=0;j<b.Length;j++)p[i+j]+=a[i]*b[j];
        return p;
    }
    private static long[] PfShift(long[] a,int n)=>new long[n].Concat(a).ToArray();
    private static long[] PfPower(long[] a,int n)
    {
        long[] p=[1];for(int i=0;i<n;i++)p=PfMul(p,a);return p;
    }
    private static long[] PfProduct(PfFactor[] factors,int index=-1,int remove=0)
    {
        long[] p=[1];
        for(int i=0;i<factors.Length;i++)p=PfMul(p,PfPower(factors[i].P,factors[i].Power-(i==index?remove:0)));
        return p;
    }
    private static string PfPoly(long[] p,int den=1)
    {
        var parts=new List<string>();
        for(int i=p.Length-1;i>=0;i--)
        {
            long c=p[i];if(c==0)continue;
            string term=(i==0||Math.Abs(c)!=den?(i>0&&Math.Abs(c)%den!=0?"("+N(Math.Abs(c),den)+")":N(Math.Abs(c),den)):"")+(i==0?"":i==1?"x":"x^"+i);
            parts.Add((c<0?"−":parts.Count>0?"+":"")+term);
        }
        return parts.Count==0?"0":string.Concat(parts);
    }
    private static PfExercise PfMake(PfData d)
    {
        int u=PfNum(d,1,1,4),v=PfNum(d,2,1,4),w=PfNum(d,3,1,4);
        long[] l=[-u,1],m=[v,1],z=[0,1],q=[w,0,1],t=[w+2,1,1];
        PfFactor L=new(l,1),M=new(m,1),Z=new(z,1),Q=new(q,1),L2=new(l,2),M2=new(m,2),Q2=new(q,2);
        (PfFactor[] factors,int qc)=d.Mode switch
        {
            0=>(new[]{L,M},0),1=>(new[]{new PfFactor([-u,2],1),M},0),2=>(new[]{L,M},1),
            3=>(new[]{L,Z},3),4=>(new[]{Z,M2},0),5=>(new[]{Q2},0),6=>(new[]{Z,Q2},0),
            7=>(new[]{L2,M2},0),8=>(new[]{Z,L,M},0),9=>(new[]{new PfFactor([v,2,4],1),L},0),
            10=>(new[]{new PfFactor(t,2)},0),11=>(new[]{Z,L2,M,Q},2),12=>(new[]{Z,L2,M2},0),
            13=>(new[]{L,M,Z},2),14=>(new[]{Z,L2},2),15=>(new[]{Q,M},0),
            16=>(new[]{new PfFactor(z,2),Q},0),17=>(new[]{Z,L,M2},0),18=>(new[]{L,M},2),
            19=>(new[]{Z,L,M},1),_=>(new[]{new PfFactor([0,4],1),L2},0)
        };
        long[] denom=PfProduct(factors);var bases=new List<long[]>();
        for(int i=qc-1;i>=0;i--)bases.Add(PfShift(denom,i));
        for(int i=0;i<factors.Length;i++)for(int k=1;k<=factors[i].Power;k++)
        {
            var b=PfProduct(factors,i,k);
            for(int j=factors[i].P.Length-2;j>=0;j--)bases.Add(PfShift(b,j));
        }
        int[] coeff=Enumerable.Range(0,bases.Count).Select(i=>PfNonzero(d,20+i)).ToArray();
        long[] numerator=new long[bases.Max(b=>b.Length)];
        for(int i=0;i<bases.Count;i++)for(int j=0;j<bases[i].Length;j++)numerator[j]+=coeff[i]*bases[i][j];
        while(numerator.Length>1&&numerator[^1]==0)Array.Resize(ref numerator,numerator.Length-1);
        return new(factors,denom,numerator,bases.ToArray(),coeff,qc);
    }
    private static string PfTemplate(PfExercise e)
    {
        int index=0;var parts=new List<string>();
        if(e.QCount>0)parts.Add(string.Join("+",Enumerable.Range(0,e.QCount).Select(j=>$"q{j}"+(e.QCount-j-1>0?"x^"+(e.QCount-j-1):""))));
        foreach(var f in e.Factors)for(int k=1;k<=f.Power;k++)
        {
            string num=f.P.Length==2?$"a{++index}":$"(a{++index}x+a{++index})";
            parts.Add(num+"/("+PfPoly(f.P)+")"+(k>1?"^"+k:""));
        }
        return string.Join(" + ",parts);
    }
    private static bool PfRecombine(string[] q,PfExercise e,int den)
    {
        if(q.Length!=e.Basis.Length)return false;
        var nums=new long[q.Length];var ds=new long[q.Length];BigInteger scale=1;
        for(int i=0;i<q.Length;i++){if(!Rational(q[i],out nums[i],out ds[i])||ds[i]==0)return false;scale*=ds[i];}
        int n=Math.Max(e.Numerator.Length,e.Basis.Max(b=>b.Length));
        for(int j=0;j<n;j++)
        {
            BigInteger s=0;
            for(int i=0;i<q.Length;i++)if(j<e.Basis[i].Length)s+=(BigInteger)e.Basis[i][j]*nums[i]*(scale/ds[i]);
            if(s*den!=(BigInteger)(j<e.Numerator.Length?e.Numerator[j]:0)*scale)return false;
        }
        return true;
    }
    private static string PfParamPrompt(PfData d)
    {
        int u=PfNum(d,200,2,5),v=PfNum(d,201,2,5),k=PfNum(d,202,2,5),s=PfNum(d,203,1,4);
        return (d.Mode%3) switch
        {0=>$"حلل (rx+t)/[(x−{u})(x+{v})]=A/(x−{u})+B/(x+{v}). اكتب A=ar+bt، B=cr+dt. أدخل a,b,c,d.",
         1=>$"حلل ({k}x²+rx+{s}t)/[x(x+{v})]={k}+A/x+B/(x+{v}). اكتب A=ar+bt+c، B=dr+et+f. أدخل a,b,c,d,e,f.",
         _=>$"حلل (rx+t)/[x²(x+{v})]=A/x+B/x²+C/(x+{v}). اكتب A=ar+bt، B=cr+dt، C=er+ft. أدخل a,b,c,d,e,f."};
    }
    private static string PfParamAnswer(PfData d)
    {
        int u=PfNum(d,200,2,5),v=PfNum(d,201,2,5),k=PfNum(d,202,2,5),s=PfNum(d,203,1,4);
        return (d.Mode%3) switch
        {0=>string.Join(",",new[]{N(u,u+v),N(1,u+v),N(v,u+v),N(-1,u+v)}),
         1=>string.Join(",",new[]{"0",N(s,v),"0","1",N(-s,v),N(-k*v)}),
         _=>string.Join(",",new[]{N(1,v),N(-1,v*v),"0",N(1,v),N(-1,v),N(1,v*v)})};
    }
    private static (int U,int V,int Slope,int Intercept,int A,int B) PfGraph(PfData d)=>(PfNum(d,210,1,5),PfNum(d,211,1,5),d.Mode%2==0?0:PfNonzero(d,212),PfNum(d,213,-5,5),PfNonzero(d,214),PfNonzero(d,215));
    private static string PfTrigPrompt(int m)=>new[]{
        "بسّط csc θ·cos θ·tan θ","بسّط sec²θ−1","بسّط tan θ/sin θ",
        "بسّط sec θ·sin θ·cot θ","بسّط csc²θ−1","بسّط cot θ/cos θ"}[m%6];
    private static (int A,int F1,int F2,int F3) PfSine(PfData d)
    {
        int f=PfNum(d,230,2,16)*10;return(PfNum(d,231,1,8),f,2*f,4*f);
    }
    private static (int U,int V,int A,int B,int C) PfSum(PfData d)=>(PfNum(d,240,1,5),PfNum(d,241,1,5),PfNonzero(d,242),PfNonzero(d,243),PfNonzero(d,244));
    private static string PfPrompt(string f,PfData d)
    {
        string k=f[PfPrefix.Length..];
        if(k is "decomposition" or "identity_check")
        {
            var e=PfMake(d);string lhs=$"({PfPoly(e.Numerator,d.Den)})/({PfPoly(e.Denominator)})";
            if(k=="identity_check")
            {
                var c=e.Coeff.ToArray();int valid=d.Mode%2==0?1:0;if(valid==0)c[0]++;
                return $"هل التحليل {lhs} = {PfTemplate(e)} صحيح عند إعطاء المعاملات بالترتيب {string.Join("،",c.Select(v=>N(v,d.Den)))}؟ أدخل 1 للصواب أو 0 للخطأ، ثم جميع المعاملات الصحيحة بالترتيب.";
            }
            return $"حلل {lhs} إلى كسور جزئية. رتّب المعاملات وفق القالب {PfTemplate(e)}. أدخل معاملات خارج القسمة من أعلى درجة إلى الثابت أولًا إن وجد، ثم معاملات البسوط حسب القالب من اليسار إلى اليمين؛ لكل بسط خطي معامل x ثم الثابت. لا تسقط المعامل الصفري.";
        }
        if(k=="parameter_coefficients")return PfParamPrompt(d);
        if(k=="graph_features")
        {
            var g=PfGraph(d);string h=PfPoly([g.Intercept,g.Slope]);
            return $"f(x)={h}+({g.A})/(x−{g.U})+({g.B})/(x+{g.V}). أدخل القطبين تصاعديًا، ثم ميل وثابت خط التقارب y=mx+b، ثم إشارة الفرع عند الاقتراب من كل قطب من اليمين بالترتيب (1 موجب، −1 سالب).";
        }
        if(k=="end_behavior")
        {
            int u=PfNum(d,250,1,5),v=PfNum(d,251,1,5),a=PfNonzero(d,252),b=PfNonzero(d,253),q=d.Mode%3==0?0:PfNonzero(d,254);
            return $"باستخدام التحليل، أوجد نهاية f(x)={q}+({a})/(x−{u})+({b})/(x+{v})² عندما x→+∞.";
        }
        if(k=="rectangular_system")
        {
            int[] x=CrVector(new CrData(d.Seed,d.Mode,d.Den),3,260);int b=x.Sum(),c=2*x[0]-x[1]+x[2];
            return $"حل النظام x+y+z={b}، 2x−y+z={c}. اكتب z=t، x=p+qt، y=r+st. أدخل p,q,r,s ثم 0 لعدم الحل أو 1 لحل وحيد أو 2 لحلول غير منتهية.";
        }
        if(k=="trig_simplify")return PfTrigPrompt(d.Mode)+" ضمن المجال الأصلي. أدخل 1 للثابت 1؛ 2 لـ tan²θ؛ 3 لـ secθ؛ 4 لـ cot²θ؛ 5 لـ cscθ.";
        if(k=="sine_model"){var s=PfSine(d);return $"نموذج جيبي بسعة {N(s.A,10)} وترددات {s.F1}،{s.F2}،{s.F3} هرتز. لكل تردد y=A sin(kπt)، أدخل A,k,T بالترتيب؛ تسع قيم، والفترة T بالثواني.";}
        if(k=="circle_standard"){int x=PfNum(d,270,-9,9),y=PfNum(d,271,-9,9),r=PfNum(d,272,2,12);return $"دائرة مركزها ({x},{y}) وقطرها {2*r}. اكتب (x−h)²+(y−k)²=R، وأدخل h,k,R.";}
        if(k=="rational_sum"){var s=PfSum(d);return $"اجمع {s.A}/[(x−{s.U})(x+{s.V})]+({s.B}x+({s.C}))/(x+{s.V}). اكتب البسط على المقام المشترك المعطى، وأدخل معاملات x² ثم x ثم الثابت، ثم القيمتين المستبعدتين تصاعديًا.";}
        throw new InvalidOperationException();
    }
    private static string PfSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!PfSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException("Invalid partial-fraction parameters");
        string k=f[PfPrefix.Length..];
        if(k is "decomposition" or "identity_check"){var e=PfMake(d);string co=string.Join(",",e.Coeff.Select(v=>N(v,d.Den)));return k=="identity_check"?(d.Mode%2==0?"1,":"0,")+co:co;}
        if(k=="parameter_coefficients")return PfParamAnswer(d);
        if(k=="graph_features"){var g=PfGraph(d);return $"{-g.V},{g.U},{g.Slope},{g.Intercept},{Math.Sign(g.B)},{Math.Sign(g.A)}";}
        if(k=="end_behavior")return N(d.Mode%3==0?0:PfNonzero(d,254));
        if(k=="rectangular_system"){int[] x=CrVector(new CrData(d.Seed,d.Mode,d.Den),3,260);int b=x.Sum(),c=2*x[0]-x[1]+x[2];return $"{N(b+c,3)},-2/3,{N(2*b-c,3)},-1/3,2";}
        if(k=="trig_simplify")return N(new[]{1,2,3,1,4,5}[d.Mode%6]);
        if(k=="sine_model"){var s=PfSine(d);return string.Join(",",new[]{s.F1,s.F2,s.F3}.SelectMany(v=>new[]{N(s.A,10),N(2*v),N(1,v)}));}
        if(k=="circle_standard"){int r=PfNum(d,272,2,12);return $"{PfNum(d,270,-9,9)},{PfNum(d,271,-9,9)},{r*r}";}
        if(k=="rational_sum"){var s=PfSum(d);return $"{s.B},{s.C-s.B*s.U},{s.A-s.C*s.U},{-s.V},{s.U}";}
        throw new InvalidOperationException();
    }
    private static Item PfBuild(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"seed",random.Next(10000)},{"mode",random.Next(21)},{"den",random.Next(1,4)}};
        if(!PfRead(p,out var d)||!PfSupports(f))throw new InvalidOperationException();
        return new(f,PfPrompt(f,d),PfSolve(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static bool PfVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!PfSupports(f)||!PfRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        string k=f[PfPrefix.Length..];string[] q=CrParts(raw);
        if(k=="decomposition")return PfRecombine(q,PfMake(d),d.Den);
        if(k=="identity_check")
        {
            var e=PfMake(d);if(q.Length!=e.Basis.Length+1)return false;
            return Eq(q[0],d.Mode%2==0?1:0)&&PfRecombine(q[1..],e,d.Den);
        }
        string[] expected=PfSolve(f,p).Split(',');if(q.Length!=expected.Length)return false;
        for(int i=0;i<q.Length;i++)if(!Rational(expected[i],out long n,out long den)||!Eq(q[i],n,den))return false;
        return true;
    }
}
