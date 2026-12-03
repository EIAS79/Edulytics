using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    const string PePrefix="uae.g11.unified.u04.l04.";
    private static bool PeSupports(string? f)=>f is not null&&f.StartsWith(PePrefix,StringComparison.Ordinal)&&
        f[PePrefix.Length..] is "cube_factor" or "grouping_factor" or "quadratic_form" or "quadratic_substitution" or "cubic_complex" or "identity" or "physical_root" or "factorability" or "radical_substitution" or "fraction_distance" or "combined_factor";
    private sealed record PeQuestion(string Prompt,string Answer);
    private sealed record PeCubeData(int A,int B,int G,int X,int Y,int GX,int GY,PoTerm[] Raw);
    private static long PeGcd(long a,long b)=>(long)BigInteger.GreatestCommonDivisor(a,b);
    private static bool PeInts(string[] q,int count,out long[] v)
    {
        v=new long[count];if(q.Length!=count)return false;
        for(int i=0;i<count;i++)
        {
            if(!Rational(q[i],out long a,out long b)||b==0||a%b!=0)return false;
            v[i]=a/b;if(v[i] is <-1000000 or >1000000)return false;
        }
        return true;
    }
    private static bool PeSame(IEnumerable<PoTerm> p,IEnumerable<PoTerm> q)
    {
        var a=p.GroupBy(t=>t.K).ToDictionary(t=>t.Key,t=>t.Sum(v=>v.C));
        var b=q.GroupBy(t=>t.K).ToDictionary(t=>t.Key,t=>t.Sum(v=>v.C));
        return a.Keys.Union(b.Keys).All(k=>a.GetValueOrDefault(k)==b.GetValueOrDefault(k));
    }
    private static PoTerm[] PeCollect(IEnumerable<PoTerm> p)=>p.GroupBy(t=>t.K).Select(t=>new PoTerm(t.Sum(v=>v.C),t.Key)).Where(t=>t.C!=0).OrderByDescending(t=>t.K.X+t.K.Y+t.K.Z+t.K.W).ThenByDescending(t=>t.K.X).ThenByDescending(t=>t.K.Y).ThenByDescending(t=>t.K.Z).ThenByDescending(t=>t.K.W).ToArray();
    private static PeCubeData PeCube(PfData d)
    {
        int a=PfNum(d,810,1,4),b=(a+1)*(d.Mode%2==0?1:-1),g=d.Mode%3==0?1:PfNonzero(d,811);
        int x=1+(d.Mode/3)%2,y=1+(d.Mode/6)%2,gx=d.Mode%3,gy=(d.Mode/2)%3;
        return new(a,b,g,x,y,gx,gy,[PoMakeTerm((long)g*a*a*a,3*x+gx,gy),PoMakeTerm((long)g*b*b*b,gx,3*y+gy)]);
    }
    private static PeQuestion PeCubeQuestion(PfData d)
    {
        var e=PeCube(d);string m=PoVars(new(e.GX,e.GY));if(m.Length==0)m="1";
        return new($"حلل {PoPoly(e.Raw)} على الأعداد النسبية في الصورة g·{m}·(A x^{e.X}+B y^{e.Y})(C x^{2*e.X}+D x^{e.X}y^{e.Y}+E y^{2*e.Y}). أدخل g,A,B,C,D,E؛ اجعل المعامل الرئيس لكل عامل غير ثابت موجبًا ومعاملاته صحيحة أولية.",
            PgSlots([e.G,e.A,e.B,e.A*e.A,-e.A*e.B,e.B*e.B]));
    }
    private static bool PeCubeVerify(PfData d,string[] q)
    {
        var e=PeCube(d);if(!PeInts(q,6,out var v))return false;
        long g=v[0],a=v[1],b=v[2],c=v[3],dd=v[4],f=v[5];
        if(g==0||a<=0||b==0||c<=0||f<=0||PeGcd(a,b)!=1||PeGcd(PeGcd(c,dd),f)!=1)return false;
        if(v.Any(t=>Math.Abs(t)>100))return false;
        // Verify the actual submitted factor product, not equality with stored coefficients.
        var left=new[]{PoMakeTerm(a,e.X),PoMakeTerm(b,0,e.Y)};
        var right=new[]{PoMakeTerm(c,2*e.X),PoMakeTerm(dd,e.X,e.Y),PoMakeTerm(f,0,2*e.Y)};
        return dd*dd-4*c*f<0&&PeSame(PoMultiply(PoMultiply(left,right),[PoMakeTerm(g,e.GX,e.GY)]),e.Raw);
    }
    private sealed record PeGroupData(PoTerm[] A,PoTerm[] B,PoTerm[] Product);
    private static PeGroupData PeGroup(PfData d)
    {
        int k=PfNum(d,820,2,5),b=d.Mode%2==0?1:-1,m=1+d.Mode%2,n=1+(d.Mode/2)%2;
        var a=new List<PoTerm>{PoMakeTerm(k,m),PoMakeTerm(b,0,n)};
        var c=new List<PoTerm>{PoMakeTerm(PfNonzero(d,821),0,0,1),PoMakeTerm(PfNonzero(d,822),0,0,0,1)};
        if(d.Mode%3==0||d.Mode%3==2)a.Add(PoMakeTerm(PfNonzero(d,823)));
        if(d.Mode%3==1||d.Mode%3==2)c.Add(PoMakeTerm(PfNonzero(d,824)));
        var aa=a.ToArray();var bb=c.ToArray();return new(aa,bb,PeCollect(PoMultiply(aa,bb)));
    }
    private static string PeTemplate(PoTerm[] t,string prefix)=>"("+string.Join("+",t.Select((v,i)=>prefix+(i+1)+(PoVars(v.K).Length==0?"":"·"+PoVars(v.K))))+")";
    private static PeQuestion PeGroupQuestion(PfData d)
    {
        var e=PeGroup(d);
        return new($"حلل بالتجميع {PoPoly(e.Product)} في الصورة {PeTemplate(e.A,"A")}{PeTemplate(e.B,"B")}. أدخل معاملات A ثم B بالترتيب؛ اجعل معاملات العامل الأول صحيحة أولية ومعامله الأول موجبًا.",
            PgSlots(e.A.Concat(e.B).Select(t=>t.C)));
    }
    private static bool PeGroupVerify(PfData d,string[] q)
    {
        var e=PeGroup(d);int k=e.A.Length;if(!PeInts(q,k+e.B.Length,out var v)||v[0]<=0||v.Any(t=>t==0||Math.Abs(t)>1000))return false;
        long g=0;for(int i=0;i<k;i++)g=PeGcd(g,v[i]);if(g!=1)return false;
        return PeSame(PoMultiply(e.A.Select((t,i)=>new PoTerm(v[i],t.K)),e.B.Select((t,i)=>new PoTerm(v[k+i],t.K))),e.Product);
    }
    private sealed record PeFormData(long[] P,int N,int M,int A,int B,int C);
    private static PeFormData PeForm(PfData d)
    {
        int m=1+d.Mode%5,n=2*m+(d.Mode%4==0?1:0),a=PfNonzero(d,830),b=PfNonzero(d,831),c=PfNonzero(d,832);
        long[] p=new long[n+1];p[n]=a;p[m]=b;p[0]=c;return new(p,n,m,a,b,c);
    }
    private static PeQuestion PeFormQuestion(PfData d)
    {
        var e=PeForm(d);return new($"اكتب {PfPoly(e.P)} في الصورة A u²+B u+C حيث u=x^n. أدخل n,A,B,C؛ إن تعذر ذلك بهذه الصورة الأحادية فأدخل أربعة أصفار.",e.N==2*e.M?$"{e.M},{e.A},{e.B},{e.C}":"0,0,0,0");
    }
    private static bool PeFormVerify(PfData d,string[] q)
    {
        var e=PeForm(d);if(!PeInts(q,4,out var v))return false;
        if(v.All(t=>t==0))return e.N!=2*e.M;
        if(v[0]<1||2*v[0]!=e.N||v[0]!=e.M||v[1]==0)return false;
        long[] p=new long[e.N+1];p[2*(int)v[0]]=v[1];p[(int)v[0]]=v[2];p[0]=v[3];
        return p.SequenceEqual(e.P);
    }
    private sealed record PeQuadData(long[] P,long A,long B,long C,long N1,long D1,long N2,long D2);
    private static PeQuadData PeQuad(PfData d)
    {
        long a=PfNum(d,840,1,7),b=a+PfNum(d,841,1,5),den=1+d.Mode%3;
        long n1=a,n2=b,d1=den,d2=den;
        switch(d.Mode%5){case 1:n1=-a;break;case 2:n1=-b;n2=-a;break;case 3:n1=0;break;case 4:n1=-a;d2=den+1;break;}
        if(n1*d2>n2*d1)(n1,d1,n2,d2)=(n2,d2,n1,d1);
        long A=d1*d2,B=-n1*d2-n2*d1,C=n1*n2;
        return new([C,0,B,0,A],A,B,C,n1,d1,n2,d2);
    }
    private static PeQuestion PeQuadQuestion(PfData d)
    {
        var e=PeQuad(d);return new($"حل {PfPoly(e.P)}=0 في الأعداد المركبة بالتعويض u=x². أدخل قيمتي u تصاعديًا، ثم لكل قيمة أدخل نوع الجذر (1 حقيقي، −1 تخيلي، 0 للصفر) ومربع مقداره |u|. تمثل كل قيمة غير صفرية الجذرين ±√u أو ±i√|u|. ست خانات.",
            string.Join(",",new[]{N(e.N1,e.D1),N(e.N2,e.D2),N(Math.Sign(e.N1)),N(Math.Abs(e.N1),e.D1),N(Math.Sign(e.N2)),N(Math.Abs(e.N2),e.D2)}));
    }
    private static bool PeQuadVerify(PfData d,string[] q)
    {
        var e=PeQuad(d);if(q.Length!=6||!PgReadSlots(q,out var n,out var den))return false;
        if(den.Any(v=>v<=0)||n[0]*den[1]>=n[1]*den[0])return false;
        if(e.A*(n[0]*den[1]+n[1]*den[0])!=-e.B*den[0]*den[1]||e.A*n[0]*n[1]!=e.C*den[0]*den[1])return false;
        for(int i=0;i<2;i++)
        {
            if(n[2+2*i]!=n[i].Sign*den[2+2*i]||n[3+2*i]*den[i]!=BigInteger.Abs(n[i])*den[3+2*i])return false;
        }
        return true;
    }
    private sealed record PeCubicData(long[] P,(long N,long D)[] R);
    private static PeCubicData PeCubic(PfData d)
    {
        long n1=PfNum(d,850,1,5)*(d.Mode%2==0?1:-1),d1=1+(d.Mode/2)%3;
        var r=new List<(long N,long D)>{(n1,d1)};
        long[] p=[-n1*n1*n1,0,0,d1*d1*d1];
        if(d.Mode%3!=0)
        {
            long n2=-Math.Sign(n1)*PfNum(d,851,1,5),d2=1+(d.Mode/3)%3;
            r.Add((n2,d2));p=PfMul(p,[-n2*n2*n2,0,0,d2*d2*d2]);
        }
        return new(p,r.OrderBy(v=>(double)v.N/v.D).ToArray());
    }
    private static PeQuestion PeCubicQuestion(PfData d)
    {
        var e=PeCubic(d);return new($"حل {PfPoly(e.P)}=0 في ℂ. لكل معادلة تكعيبية x³=c الناتجة بعد التحليل، أدخل ثلاث قيم: الجذر الحقيقي r، والجزء الحقيقي للجذرين المركبين، ومربع مقدار الجزء التخيلي الموجب. رتب المجموعات حسب r تصاعديًا؛ {e.R.Length*3} خانات.",
            string.Join(",",e.R.SelectMany(v=>new[]{N(v.N,v.D),N(-v.N,2*v.D),N(3*v.N*v.N,4*v.D*v.D)})));
    }
    private static BigInteger PeEvalScaled(long[] p,BigInteger n,BigInteger d)
    {
        BigInteger y=0;int degree=p.Length-1;
        for(int i=0;i<p.Length;i++)y+=(BigInteger)p[i]*BigInteger.Pow(n,i)*BigInteger.Pow(d,degree-i);
        return y;
    }
    private static bool PeCubicVerify(PfData d,string[] q)
    {
        var e=PeCubic(d);if(q.Length!=e.R.Length*3||!PgReadSlots(q,out var n,out var den)||den.Any(v=>v<=0))return false;
        for(int i=0;i<e.R.Length;i++)
        {
            int k=3*i;
            if(n[k]==0||PeEvalScaled(e.P,n[k],den[k])!=0)return false;
            if(i>0&&n[k-3]*den[k]>=n[k]*den[k-3])return false;
            if(2*n[k+1]*den[k]!=-n[k]*den[k+1]||4*n[k+2]*den[k]*den[k]!=3*n[k]*n[k]*den[k+2])return false;
        }
        return true;
    }
    private sealed record PeIdentityData(PoTerm[] L,PoTerm[] A,PoTerm[] B,PoKey K);
    private static PeIdentityData PeIdentity(PfData d)
    {
        int n=new[]{2,3,4,5,6}[d.Mode%5],a=PfNum(d,860,1,3),b=PfNum(d,861,1,3);
        bool plus=n%2==1&&(d.Mode/2)%2==1;
        PoTerm[] lhs=[PoMakeTerm(PoPow(a,n),n),PoMakeTerm((plus?1:-1)*PoPow(b,n),0,n)];
        PoTerm[] first=[PoMakeTerm(a,1),PoMakeTerm(plus?b:-b,0,1)];
        PoTerm[] second=Enumerable.Range(0,n).Select(i=>PoMakeTerm(PoPow(a,n-1-i)*PoPow(b,i)*(plus&&i%2==1?-1:1),n-1-i,i)).ToArray();
        // Exercise the even sixth-power sum of cubes in squared variables.
        if(n==6&&d.Mode%2==0)
        {
            lhs=[PoMakeTerm(PoPow(a,6),6),PoMakeTerm(PoPow(b,6),0,6)];
            first=[PoMakeTerm(a*a,2),PoMakeTerm(b*b,0,2)];
            second=[PoMakeTerm(PoPow(a,4),4),PoMakeTerm(-a*a*b*b,2,2),PoMakeTerm(PoPow(b,4),0,4)];
        }
        if(d.Mode%4==0)second[0]=new PoTerm(second[0].C+1,second[0].K);
        return new(lhs,first,second,new PoKey(n,0));
    }
    private static PeQuestion PeIdentityQuestion(PfData d)
    {
        var e=PeIdentity(d);var prod=PoMultiply(e.A,e.B);
        bool ok=PeSame(e.L,prod);long c=e.L.Where(t=>t.K==e.K).Sum(t=>t.C)-prod.Where(t=>t.K==e.K).Sum(t=>t.C);
        return new($"هل {PoPoly(e.L)}=({PoPoly(e.A)})({PoPoly(e.B)}) متطابقة؟ وسّع الطرفين. أدخل 1 للصحيحة أو 0 لغير الصحيحة، ثم معامل x^{e.K.X} في (الطرف الأيسر−الطرف الأيمن).",$"{(ok?1:0)},{c}");
    }
    private static bool PeIdentityVerify(PfData d,string[] q)
    {
        var e=PeIdentity(d);if(!PeInts(q,2,out var v))return false;
        var terms=PeCollect(e.L.Concat(PoScale(PoMultiply(e.A,e.B),-1)));
        return v[0]==(terms.Length==0?1:0)&&v[1]==terms.Where(t=>t.K==e.K).Sum(t=>t.C);
    }
    private sealed record PePrimeData(int Mode,int A,int B,int C);
    private static PePrimeData PePrime(PfData d)
    {
        int t=PfNum(d,870,2,5);
        return (d.Mode%3) switch
        {
            0=>new(0,1,(int)PoPow(t,3)+(d.Mode%2==0?0:1),0),
            1=>new(1,2,new[]{3,5,7}[(d.Mode/3)%3],0),
            _=>new(2,t,t+1,t+2)
        };
    }
    private static bool PeIsPrime(PePrimeData e)
    {
        if(e.Mode!=0)return true; // Eisenstein for 2x^6+p y^6; rank-three diagonal quadratic.
        return !Enumerable.Range(1,7).Any(r=>r*r*r==e.B);
    }
    private static PeQuestion PePrimeQuestion(PfData d)
    {
        var e=PePrime(d);string p=e.Mode switch{0=>$"x³−{e.B}y³",1=>$"2x^6+{e.B}y^6",_=>$"{e.A}x²+{e.B}y²+{e.C}z²"};
        return new($"هل {p} كثيرة حدود أولية على الأعداد النسبية؟ أدخل 1 إذا كانت أولية و0 إذا كانت قابلة للتحليل إلى عوامل غير ثابتة؛ اكتب تبريرك للمعلم.",PeIsPrime(e)?"1":"0");
    }
    private sealed record PeModelData(int Mode,int A,int B,int X,int T);
    private static PeModelData PeModel(PfData d)
    {
        int a=PfNum(d,880,2,8),b=a+PfNum(d,881,2,6),x=PfNum(d,882,2,5),k=2+d.Mode%3;
        return (d.Mode%8) switch
        {
            0=>new(0,a,b,x,(a+2*x)*(b+2*x)),
            1=>new(1,k,0,x,(k*k*k-1)*x*x*x),
            2=>new(2,a,b,x,(a+x)*(b+x)),
            3=>new(3,a,0,x,(x+1)*(x+1+a)*(x+1+2*a)),
            4=>new(4,a,b,x,1000),
            5=>new(5,26,30,1+d.Seed%3,636-112*(1+d.Seed%3)+4*(1+d.Seed%3)*(1+d.Seed%3)),
            6=>new(6,0,0,x,8*x*x+30*x+12),
            _=>new(7,a,b,x,0)
        };
    }
    private static PeQuestion PeModelQuestion(PfData d)
    {
        var e=PeModel(d);
        return e.Mode switch
        {
            0=>new($"بركة أبعادها {e.A} و{e.B} مترًا وحولها ممر منتظم؛ المساحة الكلية {e.T} م². أدخل عرض الممر الموجب.",N(e.X)),
            1=>new($"أزيل مكعب من مكعب أكبر ضلعه {e.A} أمثال ضلع الصغير. حجم الباقي {e.T}. أدخل ضلعي الصغير والكبير.",$"{e.X},{e.A*e.X}"),
            2=>new($"مستطيل أبعاده {e.A} و{e.B}؛ زيد البعدان بالمقدار نفسه فأصبحت المساحة {e.T}. أدخل مقدار الزيادة الموجب.",N(e.X)),
            3=>new($"منشور أبعاده x، x+{e.A}، x+{2*e.A} وحجمه {e.T}. أدخل الأبعاد الثلاثة من الأصغر.",$"{e.X+1},{e.X+1+e.A},{e.X+1+2*e.A}"),
            4=>new($"في نموذج تعليمي افتراضي P(t)={e.T}+t(t−{e.X})(t+{e.A}) حيث t≥0، متى P(t)={e.T}؟ أدخل الزمنين المقبولين بالترتيب.",$"0,{e.X}"),
            5=>new($"شكل L خارجي عرضه 26 وارتفاعه 30، عرضه العلوي 14 وارتفاع جزئه السفلي 18. حافة منتظمة عرضها x، ومساحة الداخل {e.T}. أوجد x حيث 0<x<7.",N(e.X)),
            6=>new($"مساحة شكل مركب A(x)=(4x+2)(x+6)+(3x+2)x+(x+2)x={e.T}. أوجد x الموجب.",N(e.X)),
            _=>new($"في نموذج تعليمي افتراضي P(t)=−t^4+({e.X*e.X-e.A})t²+{e.X*e.X*e.A} حيث t≥0، متى P(t)=0؟ أدخل الزمن المقبول.",N(e.X))
        };
    }
    private static bool PeModelVerify(PfData d,string[] q)
    {
        var e=PeModel(d);int count=e.Mode==1||e.Mode==4?2:e.Mode==3?3:1;
        if(!PeInts(q,count,out var v)||v.Any(t=>t<0||t>1000))return false;
        long x=v[0];return e.Mode switch
        {
            0=>x>0&&(e.A+2*x)*(e.B+2*x)==e.T,
            1=>x>0&&v[1]==e.A*x&&v[1]*v[1]*v[1]-x*x*x==e.T,
            2=>x>0&&(e.A+x)*(e.B+x)==e.T,
            3=>x>0&&v[1]==x+e.A&&v[2]==x+2*e.A&&x*v[1]*v[2]==e.T,
            4=>x==0&&v[1]>0&&v[1]*(v[1]-e.X)*(v[1]+e.A)==0,
            5=>x>0&&x<7&&636-112*x+4*x*x==e.T,
            6=>x>0&&8*x*x+30*x+12==e.T,
            _=>x>0&&(e.X*e.X-x*x)*(x*x+e.A)==0
        };
    }
    private sealed record PeRadData(int R,int S,int K);
    private static PeRadData PeRad(PfData d)
    {
        int r=PfNum(d,890,1,4),s=r+1+PfNum(d,891,0,2);if(d.Mode%3==0)s=-s;
        return new(r,s,2+d.Mode%4);
    }
    private static PeQuestion PeRadQuestion(PfData d)
    {
        var e=PeRad(d);int sum=e.R+e.S,prod=e.R*e.S;
        return new($"حل في ℝ المعادلة {e.K}x−({sum})√({e.K}x)+({prod})=0. أدخل الحلول الحقيقية المقبولة تصاعديًا بدقة؛ {(e.S>0?2:1)} قيمة.",N(e.R*e.R,e.K)+(e.S>0?","+N(e.S*e.S,e.K):""));
    }
    private static bool PeRadVerify(PfData d,string[] q)
    {
        var e=PeRad(d);if(q.Length!=(e.S>0?2:1)||!PgReadSlots(q,out var n,out var den)||den.Any(v=>v<=0))return false;
        for(int i=0;i<q.Length;i++)
        {
            if(n[i]<0||i>0&&n[i-1]*den[i]>=n[i]*den[i-1])return false;
            BigInteger u=e.K*n[i]+e.R*e.S*den[i],ud=(e.R+e.S)*den[i];
            if(u.Sign*ud.Sign<0||u*u*den[i]!=e.K*n[i]*ud*ud)return false;
        }
        return true;
    }
    private static PeQuestion PeFractionQuestion(PfData d)
    {
        int b=8+d.Mode%5,c=2+d.Mode%3; // 1/c>1/b.
        return new($"الفرق الموجب بين k و1/{b} يساوي الفرق بين 1 و{c-1}/{c}. إذا كان k موجبًا، أوجد k.",N(b+c,b*c));
    }
    private static bool PeFractionVerify(PfData d,string[] q)
    {
        if(q.Length!=1||!PgReadSlots(q,out var n,out var den)||n[0]<=0||den[0]<=0)return false;
        int b=8+d.Mode%5,c=2+d.Mode%3;
        return BigInteger.Abs(b*n[0]-den[0])*c==b*den[0];
    }
    private static PeQuestion PeGet(string f,PfData d)=>f[PePrefix.Length..] switch
    {
        "cube_factor"=>PeCubeQuestion(d),"grouping_factor"=>PeGroupQuestion(d),"quadratic_form"=>PeFormQuestion(d),"quadratic_substitution"=>PeQuadQuestion(d),"cubic_complex"=>PeCubicQuestion(d),"identity"=>PeIdentityQuestion(d),"physical_root"=>PeModelQuestion(d),"factorability"=>PePrimeQuestion(d),"radical_substitution"=>PeRadQuestion(d),"fraction_distance"=>PeFractionQuestion(d),"combined_factor"=>PeCombinedQuestion(d),_=>throw new InvalidOperationException()
    };
    private static Item PeBuild(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"seed",random.Next(10000)},{"mode",random.Next(21)},{"den",random.Next(1,4)}};
        if(!PeSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();
        var q=PeGet(f,d);return new(f,q.Prompt,q.Answer,AssessmentItemType.ShortAnswer,p);
    }
    private static string PeSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!PeSupports(f)||!PfRead(p,out var d))throw new InvalidOperationException();return PeGet(f,d).Answer;
    }
    private static bool PeVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!PeSupports(f)||!PfRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        var q=CrParts(raw);
        return f[PePrefix.Length..] switch
        {
            "cube_factor"=>PeCubeVerify(d,q),"grouping_factor"=>PeGroupVerify(d,q),"quadratic_form"=>PeFormVerify(d,q),"quadratic_substitution"=>PeQuadVerify(d,q),"cubic_complex"=>PeCubicVerify(d,q),"identity"=>PeIdentityVerify(d,q),"physical_root"=>PeModelVerify(d,q),"factorability"=>PeInts(q,1,out var v)&&v[0]==(PeIsPrime(PePrime(d))?1:0),"radical_substitution"=>PeRadVerify(d,q),"fraction_distance"=>PeFractionVerify(d,q),"combined_factor"=>PeCombinedVerify(d,q),_=>false
        };
    }

    private sealed record PeCombinedData(PoTerm[][] Factors,PoTerm[] Product);
    private static PeCombinedData PeCombined(PfData d)
    {
        int a=PfNum(d,900,2,5),b=PfNum(d,901,1,4);
        PoTerm[] l=[PoMakeTerm(1,1),PoMakeTerm(-a)],m=[PoMakeTerm(1,1),PoMakeTerm(a)];
        PoTerm[] q=[PoMakeTerm(1,2),PoMakeTerm(a*a)],q1=[PoMakeTerm(1,2),PoMakeTerm(a,1),PoMakeTerm(a*a)],q2=[PoMakeTerm(1,2),PoMakeTerm(-a,1),PoMakeTerm(a*a)];
        PoTerm[] r=[PoMakeTerm(1,1),PoMakeTerm(-b)],zero=[PoMakeTerm(1,1)];
        PoTerm[] u=[PoMakeTerm(1,1),PoMakeTerm(-a,0,1)],v=[PoMakeTerm(1,1),PoMakeTerm(a,0,1)];
        PoTerm[] uv1=[PoMakeTerm(1,2),PoMakeTerm(a,1,1),PoMakeTerm(a*a,0,2)],uv2=[PoMakeTerm(1,2),PoMakeTerm(-a,1,1),PoMakeTerm(a*a,0,2)];
        PoTerm[][] factors=(d.Mode%8) switch
        {
            0=>[l,m,q],
            1=>[l,m,q1,q2],
            2=>[zero,l,m,q],
            3=>[r,r,l,q1],
            4=>[l,l,l,m,m,m],
            5=>[l,l,l,q1,q1,q1],
            6=>[u,v,uv1,uv2],
            _=>[zero,zero,r,l,m]
        };
        PoTerm[] p=[PoMakeTerm(1)];foreach(var f in factors)p=PeCollect(PoMultiply(p,f));
        return new(factors,p);
    }
    private static PeQuestion PeCombinedQuestion(PfData d)
    {
        var e=PeCombined(d);
        string form=string.Join("·",e.Factors.Select((f,i)=>PeTemplate(f,"F"+(i+1)+"_")));
        return new($"حلل {PoPoly(e.Product)} تحليلًا كاملًا في الصورة {form}. أدخل معاملات كل عامل بالترتيب؛ اجعل كل عامل أحادي المعامل الرئيس، واحتفظ بتكرار العوامل.",PgSlots(e.Factors.SelectMany(f=>f).Select(t=>t.C)));
    }
    private static bool PeCombinedVerify(PfData d,string[] q)
    {
        var e=PeCombined(d);int k=e.Factors.Sum(f=>f.Length);
        if(!PeInts(q,k,out var v)||v.Any(t=>Math.Abs(t)>100))return false;
        int pos=0;PoTerm[] prod=[PoMakeTerm(1)];
        foreach(var f in e.Factors)
        {
            if(v[pos]!=1)return false;
            var cand=f.Select((t,i)=>new PoTerm(v[pos+i],t.K)).ToArray();pos+=f.Length;
            if(f[0].K.X==2)
            {
                long linear=cand.Length==3?cand[1].C:0,constant=cand[^1].C;
                if(linear*linear-4*constant>=0)return false;
            }
            prod=PeCollect(PoMultiply(prod,cand));
        }
        return PeSame(prod,e.Product);
    }

}
