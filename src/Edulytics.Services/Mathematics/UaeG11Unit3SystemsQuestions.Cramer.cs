using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// Lesson 024: bounded, deterministic extensions of the shared matrix/system engine.
internal static partial class UaeG11Unit3SystemsQuestions
{
    const string CramerPrefix = "uae.g11.unified.u03.l08.";
    private static bool CramerSupports(string? f) => f is
        CramerPrefix+"inverse_system_2" or CramerPrefix+"inverse_system_3" or
        CramerPrefix+"cramer_system_2" or CramerPrefix+"cramer_system_3" or
        CramerPrefix+"singular_parameter" or CramerPrefix+"singular_classification" or
        CramerPrefix+"contextual_system" or CramerPrefix+"matrix_left_solve" or
        CramerPrefix+"symbolic_inverse_exponents" or CramerPrefix+"symbolic_inverse_rational" or
        CramerPrefix+"complex_inverse" or CramerPrefix+"symbolic_isolation" or
        CramerPrefix+"cubic_interpolation" or CramerPrefix+"matrix_lab_encode" or CramerPrefix+"matrix_lab_decode" or
        CramerPrefix+"angle_sector_check" or CramerPrefix+"sector_perimeter" or
        CramerPrefix+"stellar_comparison" or CramerPrefix+"solution_augmented_2";
    private sealed record CrData(int Seed,int Mode,int Den);
    private static bool CrRead(IReadOnlyDictionary<string,int> p,out CrData d)
    {
        d=new(0,0,1);
        if(p.Count!=3||!p.TryGetValue("seed",out int s)||!p.TryGetValue("mode",out int m)||!p.TryGetValue("den",out int den)
            ||s is <0 or >9999||m is <0 or >11||den is <1 or >3)return false;
        d=new(s,m,den);return true;
    }
    private static int CrNum(CrData d,int salt,int lo,int hi)
    {
        uint v=(uint)(d.Seed+1)*2654435761u+(uint)(salt+1)*2246822519u;
        v^=v>>16;v*=3266489917u;v^=v>>13;
        return lo+(int)(v%(uint)(hi-lo+1));
    }
    private static int[][] CrMatrix(CrData d,int n,int salt=0,bool unimodular=false)
    {
        int[][] L=new int[n][], U=new int[n][];
        for(int i=0;i<n;i++)
        {
            L[i]=new int[n];U[i]=new int[n];
            for(int j=0;j<n;j++)
            {
                if(i==j){L[i][j]=1;U[i][j]=unimodular?1:CrNum(d,salt+10+i,1,3)*(CrNum(d,salt+30+i,0,1)==0?-1:1);}
                else if(i>j)L[i][j]=CrNum(d,salt+50+i*n+j,-2,2);
                else U[i][j]=CrNum(d,salt+80+i*n+j,-3,3);
            }
        }
        var a=CrMul(L,U);
        if(!unimodular&&d.Mode%3==1)(a[0],a[n-1])=(a[n-1],a[0]);
        return a;
    }
    private static int[][] CrMul(int[][] a,int[][] b)=>
        a.Select(row=>Enumerable.Range(0,b[0].Length).Select(j=>Enumerable.Range(0,b.Length).Sum(k=>row[k]*b[k][j])).ToArray()).ToArray();
    private static int[] CrVector(CrData d,int n,int salt=120)=>Enumerable.Range(0,n).Select(i=>CrNum(d,salt+i,-9,9)).ToArray();
    private static int[] CrMv(int[][] a,int[] x)=>a.Select(row=>row.Select((v,i)=>v*x[i]).Sum()).ToArray();
    private static int[][] CrReplace(int[][] a,int[] b,int j)=>a.Select((row,i)=>row.Select((v,k)=>k==j?b[i]:v).ToArray()).ToArray();
    private static int CrPow(int b,int n)=>Enumerable.Range(0,n).Aggregate(1,(v,_)=>v*b);
    private static string CrFlat(IEnumerable<int> x,int den=1)=>string.Join(",",x.Select(v=>N(v,den)));
    private static string CrEquations(int[][] a,int[] b,int ad=1,int bd=1)=>
        string.Join(" ؛ ",a.Select((row,i)=>string.Join(" + ",row.Select((v,j)=>$"({N(v,ad)}){("xyzw"[j])}"))+" = "+N(b[i],bd)));
    private static (int[][] A,int[] B,int[] X,int Ad,int Xd) CrSystem(CrData d,int n)
    {
        var a=CrMatrix(d,n);var x=CrVector(d,n);int ad=d.Mode%2==0?1:d.Den, xd=d.Den;
        return (a,CrMv(a,x),x,ad,xd);
    }
    private static long CrDet(int[][] a)=>ProductDet(a);
    private static long CrOracle(int[][] a)=>ProductDetOracle(a);
    private static string[] CrParts(string? raw)
    {
        if(string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return [];
        return Normalize(raw).Trim().Trim('(',')','[',']').Split(',');
    }
    private static bool CrVectorCheck(string[] q,int[][] a,int[] b,int denom)
    {
        if(q.Length!=a[0].Length)return false;
        var num=new long[q.Length];var den=new long[q.Length];
        for(int i=0;i<q.Length;i++)if(!Rational(q[i],out num[i],out den[i])||den[i]==0)return false;
        for(int i=0;i<a.Length;i++)
        {
            BigInteger s=0, t=1;
            for(int j=0;j<q.Length;j++){s=s*den[j]+(BigInteger)a[i][j]*num[j]*t;t*=den[j];}
            if(s*denom!=(BigInteger)b[i]*t)return false;
        }
        return true;
    }
    private static bool CrInverseCheck(string[] q,int[][] a,int ad)
    {
        int n=a.Length;if(q.Length!=n*n)return false;
        var nums=new long[n,n];var dens=new long[n,n];
        for(int i=0;i<n;i++)for(int j=0;j<n;j++)
            if(!Rational(q[i*n+j],out nums[i,j],out dens[i,j])||dens[i,j]==0)return false;
        for(int i=0;i<n;i++)for(int j=0;j<n;j++)
        {
            BigInteger s=0,t=1;
            for(int k=0;k<n;k++){s=s*dens[k,j]+(BigInteger)a[i][k]*nums[k,j]*t;t*=dens[k,j];}
            if(s!=(i==j?(BigInteger)ad*t:0))return false;
        }
        return true;
    }
    private static (string Prompt,int[][] A,int[] B,int[] X,int Den) CrContext(CrData d)
    {
        int x=CrNum(d,200,2,12),y=CrNum(d,201,2,12),z=CrNum(d,202,2,12);
        int[] v=[x,y,z];int[][] a;int[] b;
        string p;
        switch(d.Mode)
        {
            case 0:
                a=[[1,1,1],[1,2,4],[1,0,-1]]; b=CrMv(a,v);
                p=$"ملفات تعليمية من ثلاثة أنواع بحجم 1 و2 و4 جيجابايت. العدد {b[0]} والحجم {b[1]}، والفرق (الأول−الثالث) {b[2]}. أوجد الأعداد الثلاثة بالترتيب.";break;
            case 1:
                a=[[1,1,1],[1,2,3],[0,1,-1]]; b=CrMv(a,v);
                p=$"عدد الرميات الحرة والثنائية والثلاثية الناجحة {b[0]}، ومجموع النقاط {b[1]}، والفرق (الثنائيات−الثلاثيات) {b[2]}. أوجد أعداد الأنواع بالترتيب.";break;
            case 2:
                v=[x,y];a=[[1,1],[3,4]];b=CrMv(a,v);
                p=$"اشترى سائق {b[0]} لترًا من محطتين بسعر 3 و4 دراهم للتر، ودفع {b[1]} درهمًا. أوجد اللترات من المحطتين بالترتيب.";break;
            case 3:
                a=[[1,1,1],[2,3,4],[5,7,11]];b=CrMv(a,v);
                p=$"ثلاث فئات من الطلبات أسعارها 2،3،4 دراهم وتحتاج 5،7،11 دقيقة. العدد {b[0]} والإيراد {b[1]} والزمن {b[2]}. أوجد الأعداد بالترتيب.";break;
            case 4:
                a=[[2,3,1],[1,1,2],[3,1,1]];b=CrMv(a,v);
                p=$"ثلاث خدمات أسعار وحداتها مجهولة. فواتير الكميات (2،3،1)، (1،1،2)، (3،1،1) هي {b[0]}،{b[1]}،{b[2]} درهمًا. أوجد أسعار الوحدة بالترتيب.";break;
            case 5:
                a=[[1,1,1],[100,200,50],[20,35,10]];b=CrMv(a,v);
                p=$"ثلاث وجبات تعطي 100،200،50 سعرة و20،35،10 جرامًا كربوهيدرات على الترتيب. العدد {b[0]} ومجموع السعرات {b[1]} والكربوهيدرات {b[2]}. أوجد الأعداد بالترتيب.";break;
            case 6:
                a=[[1,1,1],[2,4,6],[0,-1,1]];b=CrMv(a,v);
                p=$"ثلاث مواد بتركيز 20%،40%،60%. الكتلة الكلية {b[0]} كجم، وكتلة المكوّن {N(b[1],10)} كجم، والفرق (الثالثة−الثانية) {b[2]} كجم. أوجد الكتل بالترتيب.";break;
            case 7:
                a=[[1,1,1],[3,5,7],[2,3,6]];b=CrMv(a,v);
                p=$"ثلاث وجبات أسعارها 3،5،7 دراهم وتحتاج 2،3،6 وحدات من مادة. العدد {b[0]} والإيراد {b[1]} والمادة {b[2]}. أوجد الأعداد بالترتيب.";break;
            case 8:
                v=[2*x+12,2*x+10,2*x+8];a=[[1,1,1],[-1,2,0],[-1,0,1]];b=CrMv(a,v);
                p=$"محيط مثلث {b[0]} سم. طول BC يساوي نصف AB زائد {N(b[1],2)} سم، وAC−AB={b[2]} سم. أوجد AB,BC,AC بالترتيب.";break;
            case 9:
                v=[x,y];a=[[2,3],[3,1]];b=CrMv(a,v);
                p=$"تكلفة عبوتين عاديتين وثلاث مميزة {b[0]} درهمًا، وثلاث عادية وواحدة مميزة {b[1]} درهمًا. أوجد السعرين بالترتيب.";break;
            case 10:
                v=[20*x,20*y];a=[[1,1],[8,15]];b=CrMv(a,v);
                p=$"عدد طلاب مجموعتين {b[0]}، وصوّت 40% من الأولى و75% من الثانية لخيار واحد بإجمالي {b[1]/20} صوتًا. أوجد عددي الطلاب بالترتيب.";break;
            default:
                v=[100*x,100*y,200*x];a=[[1,1,1],[4,6,8],[-2,0,1]];b=CrMv(a,v);
                p=$"وزع مبلغ {b[0]} درهمًا على ثلاث أدوات تعليمية افتراضية بعوائد 4%،6%،8%، والعائد السنوي {b[1]/100} درهمًا، والثالثة ضعف الأولى. أوجد المبالغ بالترتيب.";break;
        }
        return(p,a,b,v,1);
    }
    private static (int[][] A,int[] B,int Mode) CrSingular(CrData d)
    {
        int n=d.Mode%2==0?2:3;var a=CrMatrix(d,n,220);int mode=d.Mode%3;
        if(mode!=1)a[n-1]=a[0].Select(v=>2*v).ToArray();
        var b=CrMv(a,CrVector(d,n,260));if(mode==0)b[n-1]++;
        return(a,b,mode);
    }
    private static int[] CrIso(CrData d)
    {
        int k=CrNum(d,301,1,5);
        return (d.Mode%6) switch
        {0=>[1,-1,0,k,0,0],1=>[1,1,0,0,k,0],2=>[1,1,2,k,0,0],
         3=>[1,0,-1,k,1,0],4=>[0,1,k,1,1,0],_=>[-1,1,0,0,0,k]};
    }
    private static string CrIsoPrompt(CrData d)
    {
        int k=CrNum(d,301,1,5);
        string eq=(d.Mode%6) switch
        {0=>$"AX=BX+{k}C",1=>$"{k}D=AX+BX",2=>$"AX+BX={k}C−2X",
         3=>$"X+{k}C=AX−D",4=>$"{k}X−D=C−BX",_=>$"BX={k}AD+AX"};
        return $"اعزل X في {eq}، بافتراض وجود المعكوسات اللازمة. اكتب X=(uA+vB+wI)⁻¹(rC+sD+tAD). أدخل u,v,w,r,s,t بالترتيب، مع قبول ضرب المعاملات الستة في عدد غير صفري مشترك.";
    }
    private static int[] CrCubic(CrData d)=>[CrNum(d,310,1,4)*(d.Mode%2==0?1:-1),CrNum(d,311,-3,3),CrNum(d,312,-6,6),CrNum(d,313,-8,8)];
    private static int CrPoly(int[] c,int x)=>((c[0]*x+c[1])*x+c[2])*x+c[3];
    private static (string Msg,int[][] K,int[][] Original,int[][] Encoded) CrLab(CrData d)
    {
        string[] msgs=["MATH CLUB","READ BOOK","GOOD DAY","LEARN NOW","TRY AGAIN","CLASS TIME","SOLVE IT","PLAN AHEAD","STUDY WELL","CHECK WORK","MATH TEAM","NEW IDEAS"];
        string msg=msgs[d.Mode];int n=2+d.Mode%3;
        var k=CrMatrix(d,n,400,true);
        int[] vals=msg.Select(c=>c==' '?0:c-'A'+1).ToArray();
        var original=Enumerable.Range(0,(vals.Length+n-1)/n).Select(i=>Enumerable.Range(0,n).Select(j=>i*n+j<vals.Length?vals[i*n+j]:0).ToArray()).ToArray();
        return(msg,k,original,CrMul(original,k));
    }
    private static (int R,int Angle) CrSector(CrData d)=>(CrNum(d,510,2,9),new[]{60,90,120,150}[d.Mode%4]);
    private static (int X,int Y,int Limit,int Angle100,int In) CrAngle(CrData d)
    {
        int x=CrNum(d,520,2,18),y=CrNum(d,521,1,18),limit=new[]{30,40,45,60}[d.Mode%4];
        double ang=Math.Atan2(y,x)*180/Math.PI;
        return(x,y,limit,(int)Math.Round(100*ang,MidpointRounding.AwayFromZero),ang<=limit+1e-10?1:0);
    }
    private static (int M1,int M2,int D1,int D2,int A1,int A2,int P,int Abs) CrStars(CrData d)
    {
        int m1=CrNum(d,530,-15,0),m2=CrNum(d,531,1,15),d1=CrNum(d,532,20,45),d2=CrNum(d,533,60,120);
        if(d.Mode%2==1)(d1,d2)=(d2,d1);
        double a=m1/10.0+5-5*Math.Log10(d1/10.0),b=m2/10.0+5-5*Math.Log10(d2/10.0);
        return(m1,m2,d1,d2,(int)Math.Round(a*100,MidpointRounding.AwayFromZero),(int)Math.Round(b*100,MidpointRounding.AwayFromZero),1,a<b?1:a>b?2:0);
    }
    private static (int[][] A,int[][] X,int[][] B) CrLeft(CrData d)
    {
        int n=2+d.Mode%2,m=2+d.Mode%2;var a=CrMatrix(d,n,600);
        var x=Enumerable.Range(0,n).Select(i=>CrVector(d,m,630+i*m)).ToArray();
        return(a,x,CrMul(a,x));
    }
    private static string CrPrompt(string f,CrData d)
    {
        string k=f[CramerPrefix.Length..];
        if(k is "inverse_system_2" or "inverse_system_3" or "cramer_system_2" or "cramer_system_3" or "solution_augmented_2")
        {
            int n=k.EndsWith("_3",StringComparison.Ordinal)?3:2;var s=CrSystem(d,n);
            string eq=CrEquations(s.A,s.B,s.Ad,s.Ad*s.Xd);
            if(k=="solution_augmented_2")return $"حل النظام {eq} ثم اكتب المصفوفة الموسعة المختزلة [I|X]، ست قيم صفًا بعد صف.";
            if(k.StartsWith("cramer",StringComparison.Ordinal))return $"حل النظام بقاعدة كرامر: {eq}. أدخل D ثم المحددات المستبدلة بترتيب المجهولات، ثم قيم المجهولات الدقيقة بالترتيب.";
            return $"حل النظام بالمعكوس: {eq}. أدخل عناصر A⁻¹ صفًا بعد صف ثم قيم المجهولات الدقيقة بالترتيب.";
        }
        if(k=="contextual_system")return CrContext(d).Prompt+" استخدم المعكوس أو قاعدة كرامر وتحقق من القيود.";
        if(k=="singular_classification")
        {
            var s=CrSingular(d);return $"للنظام {CrEquations(s.A,s.B)} أدخل المحدد ثم 0 لعدم وجود حل، أو 1 لحل وحيد، أو 2 لحلول غير منتهية. لا تقسّم على محدد صفري.";
        }
        int a=CrNum(d,701,2,6),b=CrNum(d,702,2,7),c=CrNum(d,703,1,5);
        if(k=="singular_parameter")return (d.Mode%4) switch
        {0=>$"أوجد n التي تجعل المحدد صفرًا للمصفوفة [n,−{a}؛1,2]. أدخل القيمة الدقيقة.",
         1=>$"أوجد القيمتين اللتين تجعل المحدد صفرًا للمصفوفة [{a},n؛n,{b}]. إذا كانتا ±√q، أدخل q.",
         2=>$"أوجد n التي تمنع المعكوس للمصفوفة [−{a},−{a+2}؛n,n]. أدخل القيمة.",
         _=>$"أوجد القيمتين اللتين تجعل المحدد صفرًا للمصفوفة [n,−n؛{a},n]. أدخلهما بالترتيب التصاعدي."};
        if(k=="matrix_left_solve"){var s=CrLeft(d);return $"A={ProductText(s.A,1)} وB={ProductText(s.B,d.Den)}. حل AX=B وأدخل X صفًا بعد صف.";}
        if(k=="symbolic_inverse_exponents")
        {
            string t=d.Mode%2==0?"e":"3";
            return $"أوجد معكوس المصفوفة [{t}^({a}x),{b}؛0,{t}^(−{c}x)]. إذا كان المعكوس [{t}^(px),q×{t}^(rx)؛0,{t}^(sx)]، أدخل p,q,r,s بالترتيب.";
        }
        if(k=="symbolic_inverse_rational")
            return $"A=[1/t,{a}/t؛t,{b}]. اكتب A⁻¹=(1/(p−qt))[rt,s؛ut²,v]. أدخل p,q,r,s,u,v ثم قيمتي t المستبعدتين (الصفر أولًا ثم القيمة الأخرى).";
        if(k=="complex_inverse")
            return $"أوجد معكوس A=[{a}i,−{b}؛i²,{c}i]. أدخل لكل عنصر من المعكوس جزأه الحقيقي ثم التخيلي، صفًا بعد صف، ثماني قيم دقيقة.";
        if(k=="symbolic_isolation")return CrIsoPrompt(d);
        if(k=="cubic_interpolation"){var cs=CrCubic(d);return $"تمر f(x)=ax³+bx²+cx+d بالنقاط {string.Join("،",new[]{-2,-1,1,2}.Select(x=>$"({x},{CrPoly(cs,x)})"))}. اكتب نظام المعادلات ثم أدخل a,b,c,d بالترتيب.";}
        if(k is "matrix_lab_encode" or "matrix_lab_decode")
        {
            var l=CrLab(d);int n=l.K.Length;
            return k=="matrix_lab_encode"
                ?$"نشاط تحويل رموز تعليمي: حوّل {l.Msg} إلى صفوف طولها {n} وفق A=1 إلى Z=26 والمسافة=0، وأكمل الصف الأخير بالأصفار. اضرب من اليمين في K={ProductText(l.K,1)}. أدخل الناتج صفًا بعد صف."
                :$"نشاط استرجاع رموز تعليمي: صفوف التحويل {ProductText(l.Encoded,1)} والمفتاح K={ProductText(l.K,1)}. اضرب من اليمين في K⁻¹، وحوّل A=1 إلى Z=26 و0 إلى مسافة. أدخل الرسالة الإنجليزية، واحذف الحشو في نهايتها.";
        }
        if(k=="angle_sector_check"){var t=CrAngle(d);return $"هل النقطة ({t.X},{t.Y}) داخل القطاع من المحور x الموجب إلى {t.Limit}°؟ أدخل زاويتها لأقرب جزء من مئة درجة ثم 1 للداخل أو 0 للخارج.";}
        if(k=="sector_perimeter"){var t=CrSector(d);return $"مساحة قطاع زاويته {t.Angle}° هي {N(t.R*t.R*t.Angle,360)}π. أوجد نصف القطر r ومحيط القطاع في الصورة u+vπ، وأدخل r,u,v بالترتيب.";}
        if(k=="stellar_comparison"){var t=CrStars(d);return $"لنجمين: الأول m={N(t.M1,10)},d={N(t.D1,10)}؛ الثاني m={N(t.M2,10)},d={N(t.D2,10)}. استخدم M=m+5−5log₁₀d. أدخل القدرين المطلقين لأقرب جزء من مئة، ثم رقم الأكثر سطوعًا ظاهريًا ثم مطلقًا (0 للتساوي).";}
        throw new InvalidOperationException();
    }
    private static string SolveCramer(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!CramerSupports(f)||!CrRead(p,out var d))throw new InvalidOperationException("Invalid Cramer family parameters");
        string k=f[CramerPrefix.Length..];
        if(k is "inverse_system_2" or "inverse_system_3" or "cramer_system_2" or "cramer_system_3" or "solution_augmented_2")
        {
            int n=k.EndsWith("_3",StringComparison.Ordinal)?3:2;var s=CrSystem(d,n);long det=CrDet(s.A);
            if(k=="solution_augmented_2")return $"1,0,{N(s.X[0],s.Xd)},0,1,{N(s.X[1],s.Xd)}";
            if(k.StartsWith("cramer",StringComparison.Ordinal))
            {
                int dd=CrPow(s.Ad,n);
                return string.Join(",",new[]{N(det,dd)}.Concat(Enumerable.Range(0,n).Select(j=>N(CrDet(CrReplace(s.A,s.B,j)),dd*s.Xd))).Concat(s.X.Select(x=>N(x,s.Xd))));
            }
            return string.Join(",",Enumerable.Range(0,n).SelectMany(i=>Enumerable.Range(0,n).Select(j=>N(s.Ad*((i+j)%2==0?1L:-1L)*CrDet(ProductMinor(s.A,j,i)),det))).Concat(s.X.Select(x=>N(x,s.Xd))));
        }
        if(k=="contextual_system")return CrFlat(CrContext(d).X);
        if(k=="singular_classification"){var t=CrSingular(d);return N(CrDet(t.A))+","+t.Mode;}
        int a=CrNum(d,701,2,6),b=CrNum(d,702,2,7),c=CrNum(d,703,1,5);
        if(k=="singular_parameter")return (d.Mode%4) switch{0=>N(-a,2),1=>N(a*b),2=>"0",_=>$"{-a},0"};
        if(k=="matrix_left_solve")return CrFlat(CrLeft(d).X.SelectMany(v=>v),d.Den);
        if(k=="symbolic_inverse_exponents")return $"{-a},{-b},{c-a},{c}";
        if(k=="symbolic_inverse_rational")return $"{b},{a},{b},{-a},-1,1,0,{N(b,a)}";
        if(k=="complex_inverse"){long det=-a*c-b;return $"0,{N(c,det)},{N(b,det)},0,{N(1,det)},0,0,{N(a,det)}";}
        if(k=="symbolic_isolation")return CrFlat(CrIso(d));
        if(k=="cubic_interpolation")return CrFlat(CrCubic(d));
        if(k=="matrix_lab_encode")return CrFlat(CrLab(d).Encoded.SelectMany(x=>x));
        if(k=="matrix_lab_decode")return CrLab(d).Msg;
        if(k=="angle_sector_check"){var t=CrAngle(d);return N(t.Angle100,100)+","+t.In;}
        if(k=="sector_perimeter"){var t=CrSector(d);return $"{t.R},{2*t.R},{N(t.R*t.Angle,180)}";}
        if(k=="stellar_comparison"){var t=CrStars(d);return $"{N(t.A1,100)},{N(t.A2,100)},{t.P},{t.Abs}";}
        throw new InvalidOperationException();
    }
    private static Item BuildCramer(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"seed",random.Next(10000)},{"mode",random.Next(12)},{"den",random.Next(1,4)}};
        if(!CrRead(p,out var d)||!CramerSupports(f))throw new InvalidOperationException();
        return new(f,CrPrompt(f,d),SolveCramer(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static bool VerifyCramer(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!CramerSupports(f)||!CrRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        string k=f[CramerPrefix.Length..];var q=CrParts(raw);
        if(k is "inverse_system_2" or "inverse_system_3" or "cramer_system_2" or "cramer_system_3" or "solution_augmented_2")
        {
            int n=k.EndsWith("_3",StringComparison.Ordinal)?3:2;var s=CrSystem(d,n);
            if(k=="solution_augmented_2")return q.Length==6&&Eq(q[0],1)&&Eq(q[1],0)&&Eq(q[3],0)&&Eq(q[4],1)&&CrVectorCheck([q[2],q[5]],s.A,s.B,s.Xd);
            if(k.StartsWith("cramer",StringComparison.Ordinal))
            {
                if(q.Length!=1+2*n||!Eq(q[0],CrOracle(s.A),CrPow(s.Ad,n)))return false;
                for(int j=0;j<n;j++)if(!Eq(q[j+1],CrOracle(CrReplace(s.A,s.B,j)),CrPow(s.Ad,n)*s.Xd))return false;
                return CrVectorCheck(q[(n+1)..],s.A,s.B,s.Xd);
            }
            return q.Length==n*n+n&&CrInverseCheck(q[..(n*n)],s.A,s.Ad)&&CrVectorCheck(q[(n*n)..],s.A,s.B,s.Xd);
        }
        if(k=="contextual_system"){var t=CrContext(d);return CrVectorCheck(q,t.A,t.B,t.Den);}
        if(k=="matrix_left_solve")
        {
            var t=CrLeft(d);int n=t.X.Length,m=t.X[0].Length;
            if(q.Length!=n*m)return false;
            for(int j=0;j<m;j++)if(!CrVectorCheck(Enumerable.Range(0,n).Select(i=>q[i*m+j]).ToArray(),t.A,t.B.Select(r=>r[j]).ToArray(),d.Den))return false;
            return true;
        }
        if(k=="singular_classification")
        {
            var t=CrSingular(d);long D=CrOracle(t.A);
            if(q.Length!=2||!Eq(q[0],D))return false;
            // Construction preserves n−1 independent rows; last row is doubled first unless nonsingular.
            return Eq(q[1],D!=0?1:t.B[^1]==2*t.B[0]?2:0);
        }
        if(k=="symbolic_isolation")
        {
            int[] target=CrIso(d);if(q.Length!=6)return false;
            int pivot=Array.FindIndex(target,v=>v!=0);
            if(!Rational(q[pivot],out long pn,out long pd)||pn==0||pd==0)return false;
            for(int i=0;i<6;i++)if(!Rational(q[i],out long a,out long b)||b==0||(BigInteger)a*pd*target[pivot]!=(BigInteger)pn*b*target[i])return false;
            return true;
        }
        if(k=="cubic_interpolation")
        {
            if(q.Length!=4)return false;
            var t=CrCubic(d);var nums=new long[4];var dens=new long[4];
            for(int i=0;i<4;i++)if(!Rational(q[i],out nums[i],out dens[i])||dens[i]==0)return false;
            foreach(int x in new[]{-2,-1,1,2})
            {
                BigInteger s=0,z=1;
                for(int j=0;j<4;j++){s=s*dens[j]*x+(BigInteger)nums[j]*z;z*=dens[j];}
                if(s!=(BigInteger)CrPoly(t,x)*z)return false;
            }
            return true;
        }
        if(k=="matrix_lab_decode")return raw.Trim().Equals(CrLab(d).Msg,StringComparison.OrdinalIgnoreCase);
        if(k=="matrix_lab_encode")
        {
            var l=CrLab(d);int n=l.K.Length;
            if(q.Length!=l.Original.Length*n)return false;
            for(int i=0;i<l.Original.Length;i++)for(int j=0;j<n;j++)
                if(!Eq(q[i*n+j],Enumerable.Range(0,n).Sum(k2=>l.Original[i][k2]*l.K[k2][j])))return false;
            return true;
        }
        // Remaining bounded symbolic-coefficient and rounded-output contracts are verified
        // using exact rational equality for each expected component.
        string[] expected=SolveCramer(f,p).Split(',');
        if(q.Length!=expected.Length)return false;
        for(int i=0;i<q.Length;i++)
            if(!Rational(expected[i],out long num,out long den)||!Eq(q[i],num,den))return false;
        return true;
    }
}
