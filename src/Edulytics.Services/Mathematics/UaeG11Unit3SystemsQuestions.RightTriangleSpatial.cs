using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string GmPrefix="uae.g11.unified.u08.l01.";
    private const string GmExact=GmPrefix+"geometric_mean_exact";
    private const string GmAltitude=GmPrefix+"altitude_projection_lengths";
    private const string GmSimilarity=GmPrefix+"right_triangle_similarity";
    private const string PyPrefix="uae.g11.unified.u08.l02.";
    private const string PyDistance=PyPrefix+"distance_3d";
    private const string PyMidpoint=PyPrefix+"midpoint_3d";
    private const string PyBox=PyPrefix+"box_vertices_3d";
    private const string GmSight=GmPrefix+"indirect_right_angle_height",GmLeg=GmPrefix+"projection_from_leg_and_segment",GmAlgebra=GmPrefix+"geometric_mean_algebra",GmRadPair=GmPrefix+"radical_pair_geometric_mean",GmPolySides=GmPrefix+"regular_polygon_sides_from_angle";
    private static bool GmExtra(string? f)=>f is GmSight or GmLeg or GmAlgebra or GmRadPair or GmPolySides;
    private static bool GeomSupports(string? f)=>f is GmExact or GmAltitude or GmSimilarity or PyDistance or PyMidpoint or PyBox || GmExtra(f) || PyExtraSupports(f) || SpSupports(f) || G11RtSupports(f);
    private static bool GeomValid(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!GeomSupports(f))return false;
        if(G11RtSupports(f))return G11RtValid(p);
        if(SpSupports(f))return SpValid(p);
        if(PyExtraSupports(f))return PyExtraValid(f,p);
        if(f==GmExact||f==GmAltitude||GmExtra(f))
            return p.Count==4 && new[]{"a","b","scale","mode"}.All(p.ContainsKey)
                && p["a"] is >=1 and <=30 && p["b"] is >=1 and <=30
                && p["scale"] is 1 or 2 or 5 or 10 && p["mode"]>=0 && p["mode"]<=(f==GmAlgebra?3:2);
        if(f==GmSimilarity)return p.Count==1&&p.TryGetValue("offset",out int o)&&o is >=0 and <=22;
        return p.Count==6&&new[]{"ax","ay","az","bx","by","bz"}.All(k=>p.TryGetValue(k,out int n)&&n is >=-15 and <=15)
            && (f!=PyBox || (p["ax"]!=p["bx"]&&p["ay"]!=p["by"]&&p["az"]!=p["bz"]));
    }
    private static string GeomRatio(long n,long d)=>LogPropRat(n,d);
    private static string GeomRadical(long n,long d=1)
    {
        if(n==0)return "0";
        long square=1,inside=n*d;
        for(long i=2;i*i<=inside;i++)while(inside%(i*i)==0){inside/=i*i;square*=i;}
        long g=(long)BigInteger.GreatestCommonDivisor(square,d);square/=g;d/=g;
        if(inside==1)return GeomRatio(square,d);
        string a=(square==1?"":square.ToString(CultureInfo.InvariantCulture))+"\u221a"+inside.ToString(CultureInfo.InvariantCulture);
        return d==1?a:$"{a}/{d}";
    }
    private static bool GeomExactPositiveRoot(string text,long n,long d=1)
    {
        if(n<0||d<=0)return false;
        string v=CNLogNorm(text).Replace("sqrt(","\u221a(");
        // Positive rational, decimal, or c*sqrt(k)/q. Compare squares exactly.
        if(decimal.TryParse(v,NumberStyles.AllowDecimalPoint|NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out decimal dec)
            && dec>=0&&dec<=100000m&&dec*1000000m==decimal.Truncate(dec*1000000m))
        {
            BigInteger x=(BigInteger)(dec*1000000m);
            return x*x*d==(BigInteger)n*1000000*1000000;
        }
        if(LogPropParse(v,out long x1,out long y1))return x1>=0&&(BigInteger)x1*x1*d==(BigInteger)n*y1*y1;
        var m=Regex.Match(v,@"^([0-9]{0,6})\*?\u221a(?:\(([0-9]{1,8})\)|([0-9]{1,8}))(?:/([0-9]{1,6}))?$",RegexOptions.CultureInvariant);
        if(!m.Success)return false;
        long c=m.Groups[1].Value.Length==0?1:long.Parse(m.Groups[1].Value,CultureInfo.InvariantCulture);
        long k=long.Parse(m.Groups[2].Success?m.Groups[2].Value:m.Groups[3].Value,CultureInfo.InvariantCulture);
        long q=m.Groups[4].Success?long.Parse(m.Groups[4].Value,CultureInfo.InvariantCulture):1;
        return c>=0&&q>0&&(BigInteger)c*c*k*d==(BigInteger)n*q*q;
    }
    private static string GeomTriplet(int a,int b,int c)=>$"({a},{b},{c})";
    private static string[] GeomSlots(string raw)=>CNLogNorm(raw).Trim('(',')','[',']').Split(',');
    private static string GeomBoxAnswer(IReadOnlyDictionary<string,int> p)
    {
        var list=new List<string>();
        foreach(int x in new[]{p["ax"],p["bx"]})
        foreach(int y in new[]{p["ay"],p["by"]})
        foreach(int z in new[]{p["az"],p["bz"]})list.Add(GeomTriplet(x,y,z));
        return string.Join(";",list);
    }
    private static string GeomPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        const string exact=" \u0627\u0643\u062a\u0628 \u0627\u0644\u0642\u064a\u0645\u0629 \u0627\u0644\u062f\u0642\u064a\u0642\u0629 (\u0639\u062f\u062f \u0623\u0648 \u0643\u0633\u0631 \u0623\u0648 \u062c\u0630\u0631 \u0645\u062b\u0644 2\u221a3/5)\u060c \u062f\u0648\u0646 \u062a\u0642\u0631\u064a\u0628.";
        if(G11RtSupports(f))return G11RtPrompt(f,p);
        if(SpSupports(f))return SpPrompt(f,p);
        if(PyExtraSupports(f))return PyExtraPrompt(f,p);
        if(GmExtra(f))return GmExtraPrompt(f,p)+exact;
        if(f==GmExact)
            return $"\u0623\u0648\u062c\u062f \u0627\u0644\u0648\u0633\u0637 \u0627\u0644\u0647\u0646\u062f\u0633\u064a \u0627\u0644\u0645\u0648\u062c\u0628 \u0644\u0644\u0639\u062f\u062f\u064a\u0646 {GeomRatio(p["a"],p["scale"])} \u0648{GeomRatio(p["b"],p["scale"])}."+exact;
        if(f==GmAltitude)
        {
            int a=p["a"],b=p["b"],s=p["scale"];
            string prefix="\u0645\u062b\u0644\u062b ABC \u0642\u0627\u0626\u0645 \u0639\u0646\u062f C\u060c \u0648CD \u0639\u0645\u0648\u062f\u064a \u0639\u0644\u0649 \u0627\u0644\u0648\u062a\u0631 AB.";
            return p["mode"] switch {
              0=>prefix+$" AD={GeomRatio(a,s)} \u0648DB={GeomRatio(b,s)}. \u0623\u0648\u062c\u062f CD \u062b\u0645 AC \u062b\u0645 BC.",
              1=>prefix+$" AD={GeomRatio(a,s)} \u0648CD={GeomRadical(a*b,s*s)}. \u0623\u0648\u062c\u062f DB \u062b\u0645 AC \u062b\u0645 BC.",
              _=>prefix+$" AB={GeomRatio(a+b,s)} \u0648AC={GeomRadical(a*(a+b),s*s)}. \u0623\u0648\u062c\u062f AD \u062b\u0645 CD \u062b\u0645 BC."
            }+exact+" \u0627\u0641\u0635\u0644 \u0627\u0644\u0642\u064a\u0645 \u0628\u0641\u0648\u0627\u0635\u0644 \u0628\u0627\u0644\u062a\u0631\u062a\u064a\u0628 \u0627\u0644\u0645\u0637\u0644\u0648\u0628.";
        }
        if(f==GmSimilarity)
        {
            int o=p["offset"];char a=(char)('A'+o),b=(char)(a+1),c=(char)(a+2),d=(char)(a+3);
            return $"\u0627\u0644\u0645\u062b\u0644\u062b {a}{c}{b} \u0642\u0627\u0626\u0645 \u0639\u0646\u062f {c}\u060c \u0648{c}{d} \u0639\u0645\u0648\u062f\u064a \u0639\u0644\u0649 \u0627\u0644\u0648\u062a\u0631 {a}{b}. \u0627\u0643\u062a\u0628 \u062a\u0631\u062a\u064a\u0628 \u0631\u0624\u0648\u0633 \u0627\u0644\u0645\u062b\u0644\u062b \u0627\u0644\u0635\u063a\u064a\u0631 \u0627\u0644\u0645\u062c\u0627\u0648\u0631 \u0644\u0644\u0631\u0623\u0633 {a}\u060c \u062b\u0645 \u062a\u0631\u062a\u064a\u0628 \u0631\u0624\u0648\u0633 \u0627\u0644\u0645\u062b\u0644\u062b \u0627\u0644\u0635\u063a\u064a\u0631 \u0627\u0644\u0645\u062c\u0627\u0648\u0631 \u0644\u0644\u0631\u0623\u0633 {b}\u060c \u0628\u062d\u064a\u062b \u062a\u062a\u0648\u0627\u0641\u0642 \u0627\u0644\u0631\u0624\u0648\u0633 \u0645\u0639 \u0627\u0644\u062a\u0631\u062a\u064a\u0628 {a}{c}{b}. \u0627\u0641\u0635\u0644 \u0627\u0644\u0645\u062b\u0644\u062b\u064a\u0646 \u0628\u0641\u0627\u0635\u0644\u0629.";
        }
        string A=GeomTriplet(p["ax"],p["ay"],p["az"]),B=GeomTriplet(p["bx"],p["by"],p["bz"]);
        if(f==PyDistance)return $"\u0623\u0648\u062c\u062f \u0627\u0644\u0645\u0633\u0627\u0641\u0629 \u0628\u064a\u0646 \u0627\u0644\u0646\u0642\u0637\u062a\u064a\u0646 A{A} \u0648B{B} \u0641\u064a \u0627\u0644\u0641\u0636\u0627\u0621."+exact;
        if(f==PyMidpoint)return $"\u0623\u0648\u062c\u062f \u0646\u0642\u0637\u0629 \u0645\u0646\u062a\u0635\u0641 \u0627\u0644\u0642\u0637\u0639\u0629 \u0627\u0644\u0648\u0627\u0635\u0644\u0629 \u0628\u064a\u0646 A{A} \u0648B{B}. \u0627\u0643\u062a\u0628 \u0627\u0644\u0625\u062d\u062f\u0627\u062b\u064a\u0627\u062a \u0627\u0644\u062b\u0644\u0627\u062b\u0629 \u0645\u0641\u0635\u0648\u0644\u0629 \u0628\u0641\u0648\u0627\u0635\u0644.";
        return $"\u0645\u062a\u0648\u0627\u0632\u064a \u0645\u0633\u062a\u0637\u064a\u0644\u0627\u062a \u0623\u0636\u0644\u0627\u0639\u0647 \u0645\u0648\u0627\u0632\u064a\u0629 \u0644\u0644\u0645\u062d\u0627\u0648\u0631 \u0648\u0631\u0623\u0633\u0627\u0647 \u0627\u0644\u0645\u062a\u0642\u0627\u0628\u0644\u0627\u0646 A{A} \u0648B{B}. \u0627\u0643\u062a\u0628 \u0625\u062d\u062f\u0627\u062b\u064a\u0627\u062a \u0631\u0624\u0648\u0633\u0647 \u0627\u0644\u062b\u0645\u0627\u0646\u064a\u0629\u060c \u0643\u0644 \u0631\u0623\u0633 \u0628\u0635\u064a\u063a\u0629 (x,y,z)\u060c \u0648\u0627\u0641\u0635\u0644 \u0627\u0644\u0631\u0624\u0648\u0633 \u0628\u0641\u0627\u0635\u0644\u0629 \u0645\u0646\u0642\u0648\u0637\u0629.";
    }
    private static Item GeomBuild(string f,Random random)
    {
        Dictionary<string,int> p;
        if(G11RtSupports(f))p=new(){{"a",random.Next(2,21)},{"b",random.Next(2,21)},{"m",random.Next(0,6)},{"t",random.Next(16,75)}};
        else if(SpSupports(f))p=new(){{"a",random.Next(2,21)},{"b",random.Next(2,10)},{"s",random.Next(1,5)},{"m",random.Next(0,6)}};
        else if(PyExtraSupports(f))p=PyExtraParameters(f,random);
        else if(f==GmExact||f==GmAltitude||GmExtra(f))
            p=new(){{"a",random.Next(1,31)},{"b",random.Next(1,31)},{"scale",new[]{1,2,5,10}[random.Next(4)]},{"mode",random.Next(f==GmAlgebra?4:3)}};
        else if(f==GmSimilarity)p=new(){{"offset",random.Next(23)}};
        else
        {
            int NextOther(int n){int a;do a=random.Next(-15,16);while(a==n);return a;}
            int x=random.Next(-15,16),y=random.Next(-15,16),z=random.Next(-15,16);
            p=new(){{"ax",x},{"ay",y},{"az",z},{"bx",NextOther(x)},{"by",NextOther(y)},{"bz",NextOther(z)}};
        }
        return new(f,GeomPrompt(f,p),GeomSolve(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string GeomSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!GeomValid(f,p))throw new InvalidOperationException("Invalid bounded geometry parameters.");
        if(G11RtSupports(f))return G11RtSolve(f,p);
        if(SpSupports(f))return SpSolve(f,p);
        if(PyExtraSupports(f))return PyExtraSolve(f,p);
        if(GmExtra(f))return GmExtraSolve(f,p);
        if(f==GmExact||f==GmAltitude)
        {
            long a=p["a"],b=p["b"],s=p["scale"];
            if(f==GmExact)return GeomRadical(a*b,s*s);
            string h=GeomRadical(a*b,s*s),l=GeomRadical(a*(a+b),s*s),r=GeomRadical(b*(a+b),s*s);
            return p["mode"] switch{0=>$"{h},{l},{r}",1=>$"{GeomRatio(b,s)},{l},{r}",_=>$"{GeomRatio(a,s)},{h},{r}"};
        }
        if(f==GmSimilarity)
        {
            char a=(char)('A'+p["offset"]),b=(char)(a+1),c=(char)(a+2),d=(char)(a+3);
            return $"{a}{d}{c},{c}{d}{b}";
        }
        if(f==PyBox)return GeomBoxAnswer(p);
        if(f==PyMidpoint)return string.Join(",",new[]{"x","y","z"}.Select(k=>GeomRatio(p["a"+k]+p["b"+k],2)));
        long n=new[]{"x","y","z"}.Sum(k=>(long)(p["b"+k]-p["a"+k])*(p["b"+k]-p["a"+k]));
        return GeomRadical(n);
    }
    private static bool GeomVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!GeomValid(f,p)||string.IsNullOrWhiteSpace(raw)||raw.Length>512)return false;
        if(G11RtSupports(f))return G11RtVerify(f,p,raw);
        if(SpSupports(f))return SpVerify(f,p,raw);
        if(PyExtraSupports(f))return PyExtraVerify(f,p,raw);
        if(GmExtra(f))return GmExtraVerify(f,p,raw);
        if(f==GmExact||f==GmAltitude)
        {
            long a=p["a"],b=p["b"],s=p["scale"];
            if(f==GmExact)return GeomExactPositiveRoot(raw,a*b,s*s);
            string[] z=CNLogNorm(raw).Split(',');if(z.Length!=3)return false;
            // Independent coordinate derivation: C=(AD,h), A=(0,0), B=(AD+DB,0).
            // Orthogonal AC and BC imply h^2=AD*DB, then compute both squared distances.
            long h2=a*b,ac2=a*a+h2,bc2=b*b+h2;
            long[] squared=p["mode"] switch{0=>[h2,ac2,bc2],1=>[b*b,ac2,bc2],_=>[a*a,h2,bc2]};
            return z.Select((v,i)=>GeomExactPositiveRoot(v,squared[i],s*s)).All(v=>v);
        }
        if(f==GmSimilarity)
        {
            char a=(char)('a'+p["offset"]),b=(char)(a+1),c=(char)(a+2),d=(char)(a+3);
            var z=GeomSlots(raw.Replace("\u25b3",""));
            return z.Length==2&&z[0]==$"{a}{d}{c}"&&z[1]==$"{c}{d}{b}";
        }
        if(f==PyDistance)
        {
            long x=p["ax"]-p["bx"],y=p["ay"]-p["by"],z=p["az"]-p["bz"];
            return GeomExactPositiveRoot(raw,x*x+y*y+z*z);
        }
        if(f==PyMidpoint)
        {
            var z=GeomSlots(raw);if(z.Length!=3)return false;
            string[] keys=["x","y","z"];
            for(int i=0;i<3;i++)
            {
                if(!LogPropParse(z[i],out long n,out long d))
                {
                    if(!decimal.TryParse(z[i],NumberStyles.AllowLeadingSign|NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out decimal dec)||Math.Abs(dec)>15||dec*2!=decimal.Truncate(dec*2))return false;
                    n=(long)(dec*2);d=2;
                }
                if(2*n!=(p["a"+keys[i]]+p["b"+keys[i]])*d)return false;
            }
            return true;
        }
        var vertices=CNLogNorm(raw).Replace("\u061b",";").Split(';');
        if(vertices.Length!=8)return false;
        var seen=new HashSet<(int,int,int)>();
        foreach(string v in vertices)
        {
            var z=GeomSlots(v);
            if(z.Length!=3||!int.TryParse(z[0],out int x)||!int.TryParse(z[1],out int y)||!int.TryParse(z[2],out int w)
              ||(x!=p["ax"]&&x!=p["bx"])||(y!=p["ay"]&&y!=p["by"])||(w!=p["az"]&&w!=p["bz"])||!seen.Add((x,y,w)))return false;
        }
        return true;
    }

    private static string GmExtraPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        long a=p["a"],b=p["b"],s=p["scale"]; int mode=p["mode"];
        if(f==GmSight)
            return mode==0?$"راصد على ارتفاع {GeomRatio(a,s)} م وعلى بعد أفقي {GeomRatio(b,s)} م من جسم رأسي. خطا الرؤية إلى القمة والقاعدة متعامدان. أوجد الارتفاع الكلي.":
            $"جزآ الوتر الرأسي فوق مستوى الرصد وتحته هما {GeomRatio(a,s)} و{GeomRatio(b,s)} م. خطا الرؤية متعامدان. أوجد المسافة الأفقية.";
        if(f==GmPolySides)
            return $"قياس الزاوية الداخلية لمضلع منتظم {180-360/GmPolygonN(b)}°. أوجد عدد أضلاعه.";
        if(f==GmLeg)
            return mode switch {0=>$"مثلث ABC قائم عند C، وCD عمودي على AB. AD={GeomRatio(a,s)} وAC={GeomRadical(a*(a+b),s*s)}. أوجد DB ثم CD ثم BC، مفصولة بفواصل.",1=>$"مثلث ABC قائم عند C، وCD عمودي على AB. AD={GeomRatio(a,s)} وAC={GeomRadical(a*(a+b),s*s)}. أوجد الوتر AB.",_=>$"مثلث ABC قائم عند C، وCD عمودي على AB. DB={GeomRatio(b,s)} وAC={GeomRadical(a*(a+b),s*s)}. أوجد AD ثم CD ثم BC، مفصولة بفواصل."};
        if(f==GmRadPair)
            return $"أوجد الوسط الهندسي الموجب للعددين {GeomRadical(a*a*b,s*s)} و{GeomRadical(4*a*a*b,s*s)}.";
        return mode switch{
            0=>$"الوسط الهندسي لعدد موجب x و{xFactor(b)}x يساوي {GeomRatio(a*b,s)}. أوجد x.",
            1=>$"ارتفاع مثلث قائم {GeomRadical(a*b,s*s)} يقسم وتره إلى {GeomRatio(a,s)} و(t+{GeomRatio(b,2*s)}). أوجد t.",
            2=>$"ارتفاع مثلث قائم {GeomRadical(a*(a+b),s*s)} يقسم وتره إلى t و(t+{GeomRatio(b,s)}). أوجد t>0.",_=>$"ارتفاع مثلث قائم (w+{GeomRatio(a,2*s)}) يقسم وتره إلى {GeomRatio(a,s)} و{GeomRatio(a,s)}. أوجد w إذا كان الارتفاع موجبًا."};
    }
    private static long xFactor(long b)=>b*b;
    private static int GmPolygonN(long b)=>new[]{3,4,5,6,8,9,10,12,15,18,20,24,30,36}[(int)(b%14)];
    private static string GmExtraSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        long a=p["a"],b=p["b"],s=p["scale"];int mode=p["mode"];
        if(f==GmSight)return mode==0?GeomRatio(a*a+b*b,a*s):GeomRadical(a*b,s*s);
        if(f==GmPolySides)return GmPolygonN(b).ToString(CultureInfo.InvariantCulture);
        if(f==GmLeg)return mode==1?GeomRatio(a+b,s):$"{GeomRatio(mode==0?b:a,s)},{GeomRadical(a*b,s*s)},{GeomRadical(b*(a+b),s*s)}";
        if(f==GmRadPair)return GeomRadical(2*a*a*b,s*s);
        return mode==1?GeomRatio(b,2*s):mode==3?GeomRatio(a,2*s):GeomRatio(a,s);
    }
    private static bool GmExtraVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        long a=p["a"],b=p["b"],s=p["scale"];int mode=p["mode"];
        if(f==GmSight)
        {
            if(mode!=0)return GeomExactPositiveRoot(raw,a*b,s*s);
            return LogPropParse(CNLogNorm(raw),out long num,out long den)&&num>0&&
                (BigInteger)a*num*s==((BigInteger)a*a+b*b)*den;
        }
        if(f==GmPolySides)
            return LogPropParse(CNLogNorm(raw),out long num,out long den)&&num>=3*den&&num%den==0&&num*(360/GmPolygonN(b))==360*den;
        if(f==GmLeg)
        {
            if(mode==1)return GeomExactPositiveRoot(raw,(a+b)*(a+b),s*s);
            string[] z=CNLogNorm(raw).Split(',');
            long h2=a*(a+b)-a*a;
            return z.Length==3&&GeomExactPositiveRoot(z[0],mode==0?b*b:a*a,s*s)&&GeomExactPositiveRoot(z[1],h2,s*s)&&GeomExactPositiveRoot(z[2],b*b+h2,s*s);
        }
        if(f==GmRadPair)return GeomExactPositiveRoot(raw,2*a*a*b,s*s);
        if(!LogPropParse(CNLogNorm(raw),out long x,out long y)||x<=0)return false;
        BigInteger xx=x,yy=y;
        return mode switch{0=>xx*xx*b*b*s*s==(BigInteger)a*a*b*b*yy*yy,
            1=>a*(2*xx*s+b*yy)==2*(BigInteger)a*b*yy,
            2=>xx*s*(xx*s+b*yy)==(BigInteger)a*(a+b)*yy*yy,_=>(2*xx*s+a*yy)*(2*xx*s+a*yy)==4*(BigInteger)a*a*yy*yy};
    }

    private const string PyExact=PyPrefix+"exact_fractional_length", PyCoord=PyPrefix+"coordinate_triangle_classification",
        PyShift=PyPrefix+"shifted_leg_equation", PyParallel=PyPrefix+"parallel_line_distance",
        PyArea=PyPrefix+"perimeter_and_area", PyInterval=PyPrefix+"acute_triangle_interval",
        PyRadLinear=PyPrefix+"radical_linear_equation", PyScaledDistance=PyPrefix+"scaled_distance_3d",
        PyScaledMid=PyPrefix+"scaled_midpoint_3d", PyClass=PyPrefix+"fraction_radical_triangle_classification";
    private static bool PyExtraSupports(string? f)=>f is PyExact or PyCoord or PyShift or PyParallel or PyArea or PyInterval or PyRadLinear or PyScaledDistance or PyScaledMid or PyClass;
    private static bool PySpatial(string f)=>f is PyScaledDistance or PyScaledMid;
    private static int PyK(int mode,int i)=>mode==0?1:i==0?3:i==1?1:2;
    private static bool PyExtraValid(string f,IReadOnlyDictionary<string,int> p)
    {
        if(PySpatial(f))return p.Count==8&&new[]{"ax","ay","az","bx","by","bz"}.All(k=>p.TryGetValue(k,out int n)&&n is >=-9 and <=9)
            && p.TryGetValue("s",out int s)&&s is >=1 and <=5&&p.TryGetValue("m",out int m)&&m is 0 or 1
            && (p["ax"]!=p["bx"]||p["ay"]!=p["by"]||p["az"]!=p["bz"]);
        return p.Count==4&&p.TryGetValue("a",out int a)&&a is >=2 and <=12&&p.TryGetValue("b",out int b)&&b is >=2 and <=12
            &&p.TryGetValue("s",out int d)&&d is >=1 and <=5&&p.TryGetValue("m",out int mode)&&mode is >=0 and <=3&&(f!=PyShift||mode%2!=0||b>a);
    }
    private static Dictionary<string,int> PyExtraParameters(string f,Random rng)
    {
        if(PySpatial(f))
        {
            Dictionary<string,int> p;
            do{p=new(){{"ax",rng.Next(-9,10)},{"ay",rng.Next(-9,10)},{"az",rng.Next(-9,10)},
                {"bx",rng.Next(-9,10)},{"by",rng.Next(-9,10)},{"bz",rng.Next(-9,10)},{"s",rng.Next(1,6)},{"m",rng.Next(2)}};}while(!PyExtraValid(f,p));
            return p;
        }
        Dictionary<string,int> q;do{q=new(){{"a",rng.Next(2,13)},{"b",rng.Next(2,13)},{"s",rng.Next(1,6)},{"m",rng.Next(4)}};}while(!PyExtraValid(f,q));return q;
    }
    private static string PySignedRoot(long a,int k,long den)=>a<0?"-"+GeomRadical(a*a*k,den*den):GeomRadical(a*a*k,den*den);
    private static bool PySignedMatches(string raw,long a,int k,long den)
    {
        string v=CNLogNorm(raw);
        if(a<0)return v.StartsWith("-",StringComparison.Ordinal)&&GeomExactPositiveRoot(v[1..],a*a*k,den*den);
        return GeomExactPositiveRoot(v,a*a*k,den*den);
    }
    private static (long X,long Y,long Z) PySides(long a,long b,int mode)
        =>mode switch{0=>(a,a,2*a),1=>(3*a,4*a,5*a),2=>(3*a,4*a,4*a),_=>(3*a,4*a,6*a)};
    private static string PyExtraPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        const string exact=" اكتب القيمة الدقيقة دون تقريب؛ استخدم الكسور والجذور المبسطة.";
        int s=p["s"],m=p["m"];
        if(PySpatial(f))
        {
            string T(string k)=>"("+string.Join(",",new[]{"x","y","z"}.Select((z,i)=>PySignedRoot(p[k+z],PyK(m,i),s)))+")";
            return $"النقطتان A{T("a")} وB{T("b")} في الفضاء. "+(f==PyScaledDistance?"أوجد المسافة بينهما.":"أوجد إحداثيات نقطة المنتصف، مفصولة بفواصل.")+exact;
        }
        long a=p["a"],b=p["b"];
        if(f==PyExact)
        {
            return m switch{
                0=>$"مثلث قائم ساقاه {GeomRatio(a,s)} و{GeomRatio(b,s)}. أوجد الوتر."+exact,
                1=>$"مثلث قائم وتره {GeomRatio(a+b,s)} وساقه {GeomRatio(a,s)}. أوجد الساق الأخرى."+exact,
                2=>$"مثلث قائم متساوي الساقين طول ساقه {GeomRatio(a,s)}. أوجد الوتر."+exact,
                _=>$"قطر مربع طوله {GeomRatio(a,s)}. أوجد طول ضلعه."+exact};
        }
        if(f==PyCoord)
        {
            long x=m switch{0=>0,1=>a,2=>-a,_=>a/2},y=m==3?3*a:2*a;
            return $"صنف المثلث ذو الرؤوس A(0,0)، B({2*a},0)، C({x},{y}). اكتب 1 حاد، 2 قائم، 3 منفرج.";
        }
        if(f==PyShift)
            return m%2==0?$"مثلث قائم ساقاه {b} و(x-{a})، ووتره x. أوجد x، إذا x>{a}."+exact:
                $"مثلث قائم ساقاه x و{GeomRadical(2*a+1)}، ووتره x+1. أوجد x>0."+exact;
        if(f==PyParallel)return m switch{0=>$"أوجد المسافة بين المستقيمين {a}x+{b}y={s} و{a}x+{b}y={s+2*a}."+exact,
            1=>$"أوجد المسافة بين y=({GeomRatio(-a,b)})x+({GeomRatio(s,b)}) و{a}x+{b}y={s+2*a}."+exact,
            2=>$"أوجد المسافة بين y=({GeomRatio(-a,b)})x+({GeomRatio(s,b)}) وy=({GeomRatio(-a,b)})x+({GeomRatio(s+2*a,b)})."+exact,
            _=>$"أوجد المسافة بين {a}x+{b}y={s} وy=({GeomRatio(-a,b)})x+({GeomRatio(s+2*a,b)})."+exact};
        if(f==PyArea)return (m%3) switch{0=>$"مثلث قائم ساقاه {3*a} و{4*a}. أوجد المحيط ثم المساحة، مفصولين بفاصلة.",
            1=>$"مثلث متساوي الساقين قاعدته {6*a} وطولا ساقيه {5*a}. أوجد المحيط ثم المساحة، مفصولين بفاصلة.",
            _=>$"شبه منحرف قائم قاعدتاه {6*a} و{3*a} وارتفاعه {4*a}. أوجد المحيط ثم المساحة، مفصولين بفاصلة."};
        if(f==PyInterval)return $"أطوال مثلث هي {3*a} و{4*a} وx، وx هو أحد أطول أضلاعه. اكتب طرفي مجال x الذي يجعل المثلث حادًا (الطرف الأدنى مشمول والأعلى غير مشمول)، مفصولين بفاصلة.";
        if(f==PyRadLinear)return m switch{0=>$"حل المعادلة {a}√{b}·x={a*s*b}."+exact,
            1=>$"حل المعادلة {a}√{b}·x={a*s}√{b}."+exact,
            2=>$"حل المعادلة {a}x/√{b}={a*s}."+exact,
            _=>$"حل المعادلة {a}√{b}·x={a*s}."+exact};
        var (u,v,w)=PySides(a,b,m);
        string L(long q)=>s%2==0?GeomRadical(q,s*s):GeomRatio(q,s);
        return $"هل الأطوال {L(u)} و{L(v)} و{L(w)} تشكل مثلثًا؟ اكتب 0 لا، 1 حاد، 2 قائم، 3 منفرج.";
    }
    private static string PyExtraSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        int s=p["s"],m=p["m"];
        if(PySpatial(f))
        {
            string[] keys=["x","y","z"];
            if(f==PyScaledMid)return string.Join(",",keys.Select((k,i)=>PySignedRoot(p["a"+k]+p["b"+k],PyK(m,i),2*s)));
            long n=keys.Select((k,i)=>(long)(p["a"+k]-p["b"+k])*(p["a"+k]-p["b"+k])*PyK(m,i)).Sum();
            return GeomRadical(n,s*s);
        }
        long a=p["a"],b=p["b"];
        if(f==PyExact)return m switch{0=>GeomRadical(a*a+b*b,s*s),1=>GeomRadical((a+b)*(a+b)-a*a,s*s),2=>GeomRadical(2*a*a,s*s),_=>GeomRadical(a*a,2*s*s)};
        if(f==PyCoord)return (m==0?2:m==2?3:1).ToString(CultureInfo.InvariantCulture);
        if(f==PyShift)return m%2==0?GeomRatio(a*a+b*b,2*a):a.ToString(CultureInfo.InvariantCulture);
        if(f==PyParallel)return GeomRadical(4*a*a,a*a+b*b);
        if(f==PyArea)return (m%3) switch{0=>$"{12*a},{6*a*a}",1=>$"{16*a},{12*a*a}",_=>$"{18*a},{18*a*a}"};
        if(f==PyInterval)return $"{4*a},{5*a}";
        if(f==PyRadLinear)return m switch{0 or 2=>GeomRadical((long)s*s*b),1=>s.ToString(CultureInfo.InvariantCulture),_=>GeomRadical((long)s*s,b)};
        var (u,v,w)=PySides(a,b,m);
        double x=s%2==0?Math.Sqrt(u):u,y=s%2==0?Math.Sqrt(v):v,z=s%2==0?Math.Sqrt(w):w;
        return (x+y<=z?0:Math.Abs(x*x+y*y-z*z)<1e-8?2:x*x+y*y>z*z?1:3).ToString(CultureInfo.InvariantCulture);
    }
    private static bool PyExtraVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        int s=p["s"],m=p["m"];
        if(PySpatial(f))
        {
            string[] keys=["x","y","z"];
            if(f==PyScaledMid){var z=GeomSlots(raw);return z.Length==3&&z.Select((v,i)=>PySignedMatches(v,p["a"+keys[i]]+p["b"+keys[i]],PyK(m,i),2*s)).All(x=>x);}
            long n=0;for(int i=0;i<3;i++){long x=p["a"+keys[i]],y=p["b"+keys[i]];n+=(x*x-2*x*y+y*y)*PyK(m,i);}
            return GeomExactPositiveRoot(raw,n,s*s);
        }
        long a=p["a"],b=p["b"];
        if(f==PyExact)return m switch{0=>GeomExactPositiveRoot(raw,a*a+b*b,s*s),1=>GeomExactPositiveRoot(raw,b*(2*a+b),s*s),2=>GeomExactPositiveRoot(raw,2*a*a,s*s),_=>GeomExactPositiveRoot(raw,a*a,2*s*s)};
        if(f==PyParallel)return GeomExactPositiveRoot(raw,4*a*a,a*a+b*b);
        if(f==PyRadLinear)return m switch{0 or 2=>GeomExactPositiveRoot(raw,(long)s*s*b),1=>GeomExactPositiveRoot(raw,(long)s*s),_=>GeomExactPositiveRoot(raw,(long)s*s,b)};
        if(f==PyShift)
        {
            if(!LogPropParse(CNLogNorm(raw),out long x,out long y)||x<=0||y<=0)return false;
            BigInteger xx=x,yy=y;
            return m%2==0?xx>a*yy&&xx*xx==(xx-a*yy)*(xx-a*yy)+b*b*yy*yy:
                (xx+yy)*(xx+yy)==xx*xx+(2*a+1)*yy*yy;
        }
        if(f==PyCoord)
        {
            long x=m switch{0=>0,1=>a,2=>-a,_=>a/2},y=m==3?3*a:2*a;
            long d1=2*a*x,d2=2*a*(2*a-x),d3=x*(x-2*a)+y*y;
            int k=Math.Min(d1,Math.Min(d2,d3))<0?3:Math.Min(d1,Math.Min(d2,d3))==0?2:1;
            return CNLogNorm(raw)==k.ToString(CultureInfo.InvariantCulture);
        }
        if(f==PyArea||f==PyInterval)
        {
            var z=GeomSlots(raw);if(z.Length!=2)return false;
            long n1,n2;
            if(f==PyInterval){n1=4*a;n2=5*a;}
            else if(m%3==0){n1=3*a+4*a+5*a;n2=3*a*4*a/2;}
            else if(m%3==1){n1=6*a+2*5*a;n2=6*a*4*a/2;}
            else {n1=6*a+3*a+4*a+5*a;n2=(6*a+3*a)*4*a/2;}
            return GeomExactPositiveRoot(z[0],n1*n1)&&GeomExactPositiveRoot(z[1],n2*n2);
        }
        var (u,v,w)=PySides(a,b,m);
        long U=s%2==0?u:u*u,V=s%2==0?v:v*v,W=s%2==0?w:w*w;
        int result=W>=U+V&&((BigInteger)W-U-V)*((BigInteger)W-U-V)>=4*(BigInteger)U*V?0:U+V==W?2:U+V>W?1:3;
        return CNLogNorm(raw)==result.ToString(CultureInfo.InvariantCulture);
    }

    private const string SpPrefix="uae.g11.unified.u08.l03.",SpExact=SpPrefix+"special_triangle_exact_lengths",
        SpEqui=SpPrefix+"equilateral_square_exact",SpCoord=SpPrefix+"special_triangle_coordinate",
        SpHex=SpPrefix+"regular_hexagon_exact_area",SpAngle=SpPrefix+"triangle_angle_ratio",SpChain=SpPrefix+"successive_isosceles_hypotenuse";
    private static bool SpSupports(string? f)=>f is SpExact or SpEqui or SpCoord or SpHex or SpAngle or SpChain;
    private static bool SpValid(IReadOnlyDictionary<string,int> p)=>p.Count==4&&p.TryGetValue("a",out int a)&&a is >=2 and <=20
        &&p.TryGetValue("b",out int b)&&b is >=2 and <=9&&p.TryGetValue("s",out int s)&&s is >=1 and <=4&&p.TryGetValue("m",out int m)&&m is >=0 and <=5;
    private static int[] SpRatios(int m)=>m<3?[1,1,2]:[1,3,4];
    private static long SpGiven(long a,long b,int s)=>a*a*(s%2==0?b:1);
    private static string SpPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        long a=p["a"],b=p["b"];int s=p["s"],m=p["m"];
        const string exact=" اكتب القيمة الدقيقة دون تقريب؛ افصل القيم المطلوبة بفاصلة.";
        if(f==SpExact)
        {
            int from=m%3;string[] names=m<3?["الساق الأولى","الساق الثانية","الوتر"]:["الساق القصيرة","الساق الطويلة","الوتر"];
            return $"مثلث {(m<3?"45°–45°–90°":"30°–60°–90°")}، طول {names[from]}={GeomRadical(SpGiven(a,b,s))}. أوجد {string.Join(" ثم ",names.Where((_,i)=>i!=from))}."+exact;
        }
        if(f==SpEqui)return (m%4) switch{0=>$"مثلث متساوي الأضلاع ضلعه {a}؛ أوجد ارتفاعه."+exact,
            1=>$"مثلث متساوي الأضلاع ارتفاعه {a}؛ أوجد طول ضلعه."+exact,
            2=>$"مربع ضلعه {a}؛ أوجد طول قطره."+exact,
            _=>$"مربع قطره {a}؛ أوجد طول ضلعه."+exact};
        if(f==SpCoord)
        {
            string sign=m%2==0?"يمين":"يسار";string type=m<3?"45°–45°–90°":"30°–60°–90°";
            string given=m<3?"الساق":m%3==0?"الساق القصيرة":"الساق الطويلة";
            return $"مثلث ABC من نوع {type} قائم عند A(0,−{a})، وB(0,{b-a})، وAB {given}. تقع C على {sign} A وعلى المستقيم الأفقي المار بها. أوجد إحداثيي C."+exact;
        }
        if(f==SpHex)return m%2==0?$"سداسي منتظم ضلعه {a}؛ أوجد مساحته الدقيقة."+exact:$"مثلث متساوي الأضلاع ضلعه {a}؛ أوجد مساحته الدقيقة."+exact;
        if(f==SpAngle)return $"نسب قياسات زوايا مثلث {a}:{b}:{s}؛ أوجد القياسات بالدرجات بالترتيب."+exact;
        return $"سلسلة من {m+1} مثلثات 45°–45°–90°. وتر الأول {a}، وتصبح إحدى ساقي كل مثلث وتر التالي. أوجد ساق المثلث الأخير."+exact;
    }
    private static string SpSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        long a=p["a"],b=p["b"];int s=p["s"],m=p["m"];
        if(f==SpExact){var r=SpRatios(m);int from=m%3;return string.Join(",",Enumerable.Range(0,3).Where(i=>i!=from).Select(i=>GeomRadical(SpGiven(a,b,s)*r[i],r[from])));}
        if(f==SpEqui)return (m%4) switch{0=>GeomRadical(3*a*a,4),1=>GeomRadical(4*a*a,3),2=>GeomRadical(2*a*a),_=>GeomRadical(a*a,2)};
        if(f==SpCoord)
        {
            string v=m<3?GeomRadical(b*b):m%3==0?GeomRadical(3*b*b):GeomRadical(b*b,3);
            return (m%2==0?v:"-"+v)+","+(-a).ToString(CultureInfo.InvariantCulture);
        }
        if(f==SpHex)return m%2==0?GeomRadical(27*a*a*a*a,4):GeomRadical(3*a*a*a*a,16);
        if(f==SpAngle)return string.Join(",",new[]{a,b,(long)s}.Select(v=>GeomRatio(180*v,a+b+s)));
        return GeomRadical(a*a,1L<<(m+1));
    }
    private static bool SpVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        long a=p["a"],b=p["b"];int s=p["s"],m=p["m"];
        if(f==SpExact)
        {
            // Recover squared scale from the known side, then check both unknown side constraints.
            var z=GeomSlots(raw);if(z.Length!=2)return false;int from=m%3;int[] r=m<3?[2,2,4]:[1,3,4];
            var targets=Enumerable.Range(0,3).Where(i=>i!=from).ToArray();
            return GeomExactPositiveRoot(z[0],SpGiven(a,b,s)*r[targets[0]],r[from])&&GeomExactPositiveRoot(z[1],SpGiven(a,b,s)*r[targets[1]],r[from]);
        }
        if(f==SpEqui)return (m%4) switch{0=>GeomExactPositiveRoot(raw,3*a*a,4),1=>GeomExactPositiveRoot(raw,4*a*a,3),2=>GeomExactPositiveRoot(raw,2*a*a),_=>GeomExactPositiveRoot(raw,a*a,2)};
        if(f==SpCoord)
        {
            var z=GeomSlots(raw);if(z.Length!=2||!PySignedMatches(z[1],-a,1,1))return false;
            string v=CNLogNorm(z[0]);bool neg=v.StartsWith("-",StringComparison.Ordinal);if(neg!=(m%2!=0))return false;if(neg)v=v[1..];
            return m<3?GeomExactPositiveRoot(v,b*b):m%3==0?GeomExactPositiveRoot(v,3*b*b):GeomExactPositiveRoot(v,b*b,3);
        }
        if(f==SpHex)return m%2==0?GeomExactPositiveRoot(raw,27*a*a*a*a,4):GeomExactPositiveRoot(raw,3*a*a*a*a,16);
        if(f==SpAngle)
        {
            var z=GeomSlots(raw);if(z.Length!=3)return false;long[] ratio=[a,b,s];
            for(int i=0;i<3;i++)if(!LogPropParse(z[i],out long n,out long d)||n<=0||d<=0||(BigInteger)n*(a+b+s)!=(BigInteger)180*ratio[i]*d)return false;
            return true;
        }
        return GeomExactPositiveRoot(raw,a*a,1L<<(m+1));
    }

    private const string G11RtPrefix="uae.g11.unified.u08.l04.",G11RtSix=G11RtPrefix+"six_ratios_exact",
      G11RtSide=G11RtPrefix+"arbitrary_angle_side_rounded",G11RtSolveFamily=G11RtPrefix+"solve_right_triangle_rounded",
      G11RtSpecial=G11RtPrefix+"special_angle_six_exact",G11RtInverse=G11RtPrefix+"inverse_angle_rounded",G11RtArea=G11RtPrefix+"right_triangle_area_perimeter_rounded",
      G11RtTwo=G11RtPrefix+"two_angle_triples",G11RtFive=G11RtPrefix+"remaining_five_ratios",G11RtApprox=G11RtPrefix+"six_ratios_rounded",G11RtOne=G11RtPrefix+"single_ratio_exact_or_rounded",G11RtSpecialInv=G11RtPrefix+"special_angle_from_ratio",G11RtCompare=G11RtPrefix+"special_ratio_comparison",G11RtMulti=G11RtPrefix+"compound_right_triangle",G11RtComplete=G11RtPrefix+"solve_from_varied_givens",G11RtIso=G11RtPrefix+"isosceles_area_perimeter",G11RtSym=G11RtPrefix+"symbolic_right_triangle_system",G11RtMid=G11RtPrefix+"midpoint_two_angles",G11RtExtreme=G11RtPrefix+"extreme_acute_ratio",G11RtVertical=G11RtPrefix+"vertical_observation",G11RtContext=G11RtPrefix+"right_triangle_context_outputs",G11RtAlgebra=G11RtPrefix+"special_triangle_algebra",G11RtMissing=G11RtPrefix+"six_ratios_missing_side",G11RtPair=G11RtPrefix+"two_selected_ratios";
    private static bool G11RtSupports(string? f)=>f is G11RtSix or G11RtSide or G11RtSolveFamily or G11RtSpecial or G11RtInverse or G11RtArea or G11RtTwo or G11RtFive or G11RtApprox or G11RtOne or G11RtSpecialInv or G11RtCompare or G11RtMulti or G11RtComplete or G11RtIso or G11RtSym or G11RtMid or G11RtExtreme or G11RtVertical or G11RtContext or G11RtAlgebra or G11RtMissing or G11RtPair || G11ElSupports(f) || G11SineSupports(f) || G11CosSupports(f) || G11CosReviewSupports(f) || G11AmSupports(f) || G11AmMoreSupports(f) || G11AmFinalSupports(f) || G11GtSupports(f) || G11GtMoreSupports(f) || G11PdSupports(f) || G11SgSupports(f) || G11OgSupports(f) || G11StSupports(f) || G11IvSupports(f) || G11IdSupports(f) || G11PrSupports(f) || G11SdSupports(f) || G11DhSupports(f) || G11TeSupports(f) || G11RfSupports(f) || G11TlSupports(f) || G11RotSupports(f) || G11CompSupports(f) || G11SymSupports(f) || G11DilSupports(f) || G11ViewsSupports(f) || G11PrSaSupports(f) || G11PySaSupports(f) || G11PrVolSupports(f) || G11PCVSupports(f) || G11SphereSupports(f) || G11SphericalSupports(f) || G11SolidSimilaritySupports(f) || G11ParabolaSupports(f) || G11CircleContextSupports(f) || G11EllipseSupports(f) || G11L85Supports(f) || G11L86Supports(f) || G11L87Supports(f) || G11L88Supports(f) || G11L89Supports(f) || G11L90Supports(f) || G11L91Supports(f) || G11L92Supports(f) || G11L93Supports(f) || G11L94Supports(f) || G11L95Supports(f) || G11L96Supports(f) || G11L97Supports(f) || G11L98Supports(f) || G11L99Supports(f) || G11L100Supports(f) || G11L101Supports(f) || G11L102Supports(f) || G11L103Supports(f) || G11L104Supports(f) || G11L105Supports(f) || G11L106Supports(f) || G11L107Supports(f) || G11L108Supports(f) || G11L109Supports(f) || G11L111Supports(f) || G11L112Supports(f) || G11L113Supports(f) || G11L115Supports(f) || G11L117Supports(f) || G11L119Supports(f) || G11L120Supports(f) || G11L121Supports(f) || G11L122Supports(f) || G11L124Supports(f);
    private static bool G11RtValid(IReadOnlyDictionary<string,int> p)=>p.Count==4&&p.TryGetValue("a",out int a)&&a is >=2 and <=20
        &&p.TryGetValue("b",out int b)&&b is >=2 and <=20&&p.TryGetValue("m",out int m)&&m is >=0 and <=5&&p.TryGetValue("t",out int t)&&t is >=16 and <=74;
    private static readonly string[] G11RtNames=["sin","cos","tan","csc","sec","cot"];
    private static (long N,long D)[] G11RtRatioSquares(long a,long b)=>[(a,a+b),(b,a+b),(a,b),(a+b,a),(a+b,b),(b,a)];
    private static (long N,long D) G11RtSpecialSquare(int t,int m)
    {
        long a=t==30?1:t==45?2:3,b=4-a;return G11RtRatioSquares(a,b)[m];
    }
    private static (int K,int Target) G11RtSideIndices(int m)=>m switch{0=>(0,1),1=>(0,2),2=>(1,0),3=>(1,2),4=>(2,0),_=>(2,1)};
    private static double[] G11RtFactors(int t)=>[Math.Sin(t*Math.PI/180),Math.Cos(t*Math.PI/180),1.0];
    private static string G11RtRounded(double x)=>Math.Round(x,2,MidpointRounding.AwayFromZero).ToString("0.00",CultureInfo.InvariantCulture);
    private static bool G11RtRoundMatches(string raw,double x)
    {
        if(!decimal.TryParse(CNLogNorm(raw),NumberStyles.AllowDecimalPoint|NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out decimal v)||v<-100000||v>100000||v*100!=decimal.Truncate(v*100))return false;
        return Math.Abs((double)v-Math.Round(x,2,MidpointRounding.AwayFromZero))<1e-8;
    }
    private static string G11RtPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11PCVSupports(f))return G11PCVPrompt(f,p);
        if(G11SphereSupports(f))return G11SpherePrompt(f,p);
        if(G11SphericalSupports(f))return G11SphericalPrompt(f,p);
        if(G11SolidSimilaritySupports(f))return G11SolidSimilarityPrompt(f,p);
        if(G11ParabolaSupports(f))return G11ParabolaPrompt(f,p);
        if(G11CircleContextSupports(f))return G11CircleContextPrompt(f,p);
        if(G11EllipseSupports(f))return G11EllipsePrompt(f,p);
        if(G11L85Supports(f))return G11L85Prompt(f,p);
        if(G11L86Supports(f))return G11L86Prompt(f,p);
        if(G11L87Supports(f))return G11L87Prompt(f,p);
        if(G11L88Supports(f))return G11L88Prompt(f,p);
        if(G11L89Supports(f))return G11L89Prompt(f,p);
        if(G11L90Supports(f))return G11L90Prompt(f,p);
        if(G11L91Supports(f))return G11L91Prompt(f,p);
        if(G11L92Supports(f))return G11L92Prompt(f,p);
        if(G11L93Supports(f))return G11L93Prompt(f,p);
        if(G11L94Supports(f))return G11L94Prompt(f,p);
        if(G11L95Supports(f))return G11L95Prompt(f,p);
        if(G11L96Supports(f))return G11L96Prompt(f,p);
        if(G11L97Supports(f))return G11L97Prompt(f,p);
        if(G11L98Supports(f))return G11L98Prompt(f,p);
        if(G11L99Supports(f))return G11L99Prompt(f,p);
        if(G11L100Supports(f))return G11L100Prompt(f,p);
        if(G11L101Supports(f))return G11L101Prompt(f,p);
        if(G11L102Supports(f))return G11L102Prompt(f,p);
        if(G11L103Supports(f))return G11L103Prompt(f,p);
        if(G11L104Supports(f))return G11L104Prompt(f,p);
        if(G11L105Supports(f))return G11L105Prompt(f,p);
        if(G11L106Supports(f))return G11L106Prompt(f,p);
        if(G11L107Supports(f))return G11L107Prompt(f,p);
        if(G11L108Supports(f))return G11L108Prompt(f,p);
        if(G11L109Supports(f))return G11L109Prompt(f,p);
        if(G11L111Supports(f))return G11L111Prompt(f,p);
        if(G11L112Supports(f))return G11L112Prompt(f,p);
        if(G11L113Supports(f))return G11L113Prompt(f,p);
        if(G11L115Supports(f))return G11L115Prompt(f,p);
        if(G11L117Supports(f))return G11L117Prompt(f,p);
        if(G11L119Supports(f))return G11L119Prompt(f,p);
        if(G11L120Supports(f))return G11L120Prompt(f,p);
        if(G11L121Supports(f))return G11L121Prompt(f,p);
        if(G11L122Supports(f))return G11L122Prompt(f,p);
        if(G11L124Supports(f))return G11L124Prompt(f,p);
        if(G11PrVolSupports(f))return G11PrVolPrompt(f,p);
        if(G11PySaSupports(f))return G11PySaPrompt(f,p);
        if(G11PrSaSupports(f))return G11PrSaPrompt(f,p);
        if(G11ViewsSupports(f))return G11ViewsPrompt(f,p);
        if(G11DilSupports(f))return G11DilPrompt(f,p);
        if(G11SymSupports(f))return G11SymPrompt(f,p);
        if(G11CompSupports(f))return G11CompPrompt(f,p);
        if(G11RotSupports(f))return G11RotPrompt(f,p);
        if(G11TlSupports(f))return G11TlPrompt(f,p);
        if(G11RfSupports(f))return G11RfPrompt(f,p);
        if(G11TeSupports(f))return G11TePrompt(f,p);
        if(G11DhSupports(f))return G11DhPrompt(f,p);
        if(G11SdSupports(f))return G11SdPrompt(f,p);
        if(G11PrSupports(f))return G11PrPrompt(f,p);
        if(G11IdSupports(f))return G11IdPrompt(f,p);
        if(G11IvSupports(f))return G11IvPrompt(f,p);
        if(G11StSupports(f))return G11StPrompt(f,p);
        if(G11OgSupports(f))return G11OgPrompt(f,p);
        if(G11SgSupports(f))return G11SgPrompt(f,p);
        if(G11PdSupports(f))return G11PdPrompt(f,p);
        if(G11GtMoreSupports(f))return G11GtMorePrompt(f,p);
        if(G11GtSupports(f))return G11GtPrompt(f,p);
        if(G11AmFinalSupports(f))return G11AmFinalPrompt(f,p);
        if(G11AmMoreSupports(f))return G11AmMorePrompt(f,p);
        if(G11AmSupports(f))return G11AmPrompt(f,p);
        if(G11CosReviewSupports(f))return G11CosReviewPrompt(f,p);
        if(G11CosSupports(f))return G11CosPrompt(f,p);
        if(G11SineSupports(f))return G11SinePrompt(f,p);
        if(G11ElSupports(f))return G11ElPrompt(f,p);
        if(G11RtExtra(f))return G11RtExtraPrompt(f,p);
        long a=p["a"],b=p["b"];int m=p["m"],t=p["t"];
        if(f==G11RtSix)
        {
            long A=a*a,B=b*b*(m%2==0?1:2);var ratios=G11RtRatioSquares(A,B);
            return $"زاوية حادة θ في مثلث قائم؛ {(m<3?$"المقابل={GeomRadical(A)}، المجاور={GeomRadical(B)}":$"{G11RtNames[m]} θ={GeomRadical(ratios[m].N,ratios[m].D)}")}. أوجد النسب الست بالترتيب sin,cos,tan,csc,sec,cot. اكتب القيم الدقيقة مفصولة بفواصل.";
        }
        if(f==G11RtSpecial){int theta=new[]{30,45,60}[t%3];return $"أوجد القيمة الدقيقة لـ {G11RtNames[m]} {theta}° دون آلة حاسبة.";}
        if(f==G11RtSide){var(k,target)=G11RtSideIndices(m);string[] labels=["المقابل","المجاور","الوتر"];return $"زاوية حادة {t}° في مثلث قائم، طول {labels[k]}={a}. أوجد {labels[target]} لأقرب جزء من مائة.";}
        if(f==G11RtInverse)
        {
            var r=G11RtRatioSquares(a*a,b*b)[m%3];return $"زاوية حادة θ تحقق {G11RtNames[m%3]} θ={GeomRadical(r.N,r.D)}. أوجد θ بالدرجات لأقرب جزء من مائة.";
        }
        if(f==G11RtArea)return $"مثلث قائم زاويته الحادة {t}° و{(m%2==0?"المجاور":"المقابل")} {a}. أوجد المحيط ثم المساحة لأقرب جزء من مائة، مفصولين بفاصلة.";
        return m%2==0?$"مثلث قائم ساقاه a={a} وb={b}. أوجد الوتر، ثم الزاوية المقابلة لـ a، ثم الزاوية المقابلة لـ b، لأقرب جزء من مائة. افصل القيم بفواصل.":
            $"مثلث قائم وتره {a} وزاويته الحادة {t}°. أوجد المقابل ثم المجاور ثم الزاوية الأخرى، لأقرب جزء من مائة. افصل القيم بفواصل.";
    }
    private static string G11RtSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11PCVSupports(f))return G11PCVSolve(f,p);
        if(G11SphereSupports(f))return G11SphereSolve(f,p);
        if(G11SphericalSupports(f))return G11SphericalSolve(f,p);
        if(G11SolidSimilaritySupports(f))return G11SolidSimilaritySolve(f,p);
        if(G11ParabolaSupports(f))return G11ParabolaSolve(f,p);
        if(G11CircleContextSupports(f))return G11CircleContextSolve(f,p);
        if(G11EllipseSupports(f))return G11EllipseSolve(f,p);
        if(G11L85Supports(f))return G11L85Solve(f,p);
        if(G11L86Supports(f))return G11L86Solve(f,p);
        if(G11L87Supports(f))return G11L87Solve(f,p);
        if(G11L88Supports(f))return G11L88Solve(f,p);
        if(G11L89Supports(f))return G11L89Solve(f,p);
        if(G11L90Supports(f))return G11L90Solve(f,p);
        if(G11L91Supports(f))return G11L91Solve(f,p);
        if(G11L92Supports(f))return G11L92Solve(f,p);
        if(G11L93Supports(f))return G11L93Solve(f,p);
        if(G11L94Supports(f))return G11L94Solve(f,p);
        if(G11L95Supports(f))return G11L95Solve(f,p);
        if(G11L96Supports(f))return G11L96Solve(f,p);
        if(G11L97Supports(f))return G11L97Solve(f,p);
        if(G11L98Supports(f))return G11L98Solve(f,p);
        if(G11L99Supports(f))return G11L99Solve(f,p);
        if(G11L100Supports(f))return G11L100Solve(f,p);
        if(G11L101Supports(f))return G11L101Solve(f,p);
        if(G11L102Supports(f))return G11L102Solve(f,p);
        if(G11L103Supports(f))return G11L103Solve(f,p);
        if(G11L104Supports(f))return G11L104Solve(f,p);
        if(G11L105Supports(f))return G11L105Solve(f,p);
        if(G11L106Supports(f))return G11L106Solve(f,p);
        if(G11L107Supports(f))return G11L107Solve(f,p);
        if(G11L108Supports(f))return G11L108Solve(f,p);
        if(G11L109Supports(f))return G11L109Solve(f,p);
        if(G11L111Supports(f))return G11L111Solve(f,p);
        if(G11L112Supports(f))return G11L112Solve(f,p);
        if(G11L113Supports(f))return G11L113Solve(f,p);
        if(G11L115Supports(f))return G11L115Solve(f,p);
        if(G11L117Supports(f))return G11L117Solve(f,p);
        if(G11L119Supports(f))return G11L119Solve(f,p);
        if(G11L120Supports(f))return G11L120Solve(f,p);
        if(G11L121Supports(f))return G11L121Solve(f,p);
        if(G11L122Supports(f))return G11L122Solve(f,p);
        if(G11L124Supports(f))return G11L124Solve(f,p);
        if(G11PrVolSupports(f))return G11PrVolSolve(f,p);
        if(G11PySaSupports(f))return G11PySaSolve(f,p);
        if(G11PrSaSupports(f))return G11PrSaSolve(f,p);
        if(G11ViewsSupports(f))return G11ViewsSolve(f,p);
        if(G11DilSupports(f))return G11DilSolve(f,p);
        if(G11SymSupports(f))return G11SymSolve(f,p);
        if(G11CompSupports(f))return G11CompSolve(f,p);
        if(G11RotSupports(f))return G11RotSolve(f,p);
        if(G11TlSupports(f))return G11TlSolve(f,p);
        if(G11RfSupports(f))return G11RfSolve(f,p);
        if(G11TeSupports(f))return G11TeSolve(f,p);
        if(G11DhSupports(f))return G11DhSolve(f,p);
        if(G11SdSupports(f))return G11SdSolve(f,p);
        if(G11PrSupports(f))return G11PrSolve(f,p);
        if(G11IdSupports(f))return G11IdSolve(f,p);
        if(G11IvSupports(f))return G11IvSolve(f,p);
        if(G11StSupports(f))return G11StSolve(f,p);
        if(G11OgSupports(f))return G11OgSolve(f,p);
        if(G11SgSupports(f))return G11SgSolve(f,p);
        if(G11PdSupports(f))return G11PdSolve(f,p);
        if(G11GtMoreSupports(f))return G11GtMoreSolve(f,p);
        if(G11GtSupports(f))return G11GtSolve(f,p);
        if(G11AmFinalSupports(f))return G11AmFinalSolve(f,p);
        if(G11AmMoreSupports(f))return G11AmMoreSolve(f,p);
        if(G11AmSupports(f))return G11AmSolve(f,p);
        if(G11CosReviewSupports(f))return G11CosReviewSolve(f,p);
        if(G11CosSupports(f))return G11CosSolve(f,p);
        if(G11SineSupports(f))return G11SineSolve(f,p);
        if(G11ElSupports(f))return G11ElSolve(f,p);
        if(G11RtExtra(f))return G11RtExtraSolve(f,p);
        long a=p["a"],b=p["b"];int m=p["m"],t=p["t"];
        if(f==G11RtSix)return string.Join(",",G11RtRatioSquares(a*a,b*b*(m%2==0?1:2)).Select(r=>GeomRadical(r.N,r.D)));
        if(f==G11RtSpecial){var r=G11RtSpecialSquare(new[]{30,45,60}[t%3],m);return GeomRadical(r.N,r.D);}
        double[] r0=G11RtFactors(t);
        if(f==G11RtSide){var(k,target)=G11RtSideIndices(m);return G11RtRounded(a*r0[target]/r0[k]);}
        if(f==G11RtInverse)return G11RtRounded(Math.Atan2(a,b)*180/Math.PI);
        if(f==G11RtArea){double x=m%2==0?a*Math.Tan(t*Math.PI/180):a/Math.Tan(t*Math.PI/180),h=a/r0[m%2==0?1:0];return $"{G11RtRounded(a+x+h)},{G11RtRounded(a*x/2)}";}
        if(m%2==0){double h=Math.Sqrt(a*a+b*b),theta=Math.Atan2(a,b)*180/Math.PI;return $"{G11RtRounded(h)},{G11RtRounded(theta)},{G11RtRounded(90-theta)}";}
        return $"{G11RtRounded(a*r0[0])},{G11RtRounded(a*r0[1])},{G11RtRounded(90-t)}";
    }
    private static bool G11RtVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11PCVSupports(f))return G11PCVVerify(f,p,raw);
        if(G11SphereSupports(f))return G11SphereVerify(f,p,raw);
        if(G11SphericalSupports(f))return G11SphericalVerify(f,p,raw);
        if(G11SolidSimilaritySupports(f))return G11SolidSimilarityVerify(f,p,raw);
        if(G11ParabolaSupports(f))return G11ParabolaVerify(f,p,raw);
        if(G11CircleContextSupports(f))return G11CircleContextVerify(f,p,raw);
        if(G11EllipseSupports(f))return G11EllipseVerify(f,p,raw);
        if(G11L85Supports(f))return G11L85Verify(f,p,raw);
        if(G11L86Supports(f))return G11L86Verify(f,p,raw);
        if(G11L87Supports(f))return G11L87Verify(f,p,raw);
        if(G11L88Supports(f))return G11L88Verify(f,p,raw);
        if(G11L89Supports(f))return G11L89Verify(f,p,raw);
        if(G11L90Supports(f))return G11L90Verify(f,p,raw);
        if(G11L91Supports(f))return G11L91Verify(f,p,raw);
        if(G11L92Supports(f))return G11L92Verify(f,p,raw);
        if(G11L93Supports(f))return G11L93Verify(f,p,raw);
        if(G11L94Supports(f))return G11L94Verify(f,p,raw);
        if(G11L95Supports(f))return G11L95Verify(f,p,raw);
        if(G11L96Supports(f))return G11L96Verify(f,p,raw);
        if(G11L97Supports(f))return G11L97Verify(f,p,raw);
        if(G11L98Supports(f))return G11L98Verify(f,p,raw);
        if(G11L99Supports(f))return G11L99Verify(f,p,raw);
        if(G11L100Supports(f))return G11L100Verify(f,p,raw);
        if(G11L101Supports(f))return G11L101Verify(f,p,raw);
        if(G11L102Supports(f))return G11L102Verify(f,p,raw);
        if(G11L103Supports(f))return G11L103Verify(f,p,raw);
        if(G11L104Supports(f))return G11L104Verify(f,p,raw);
        if(G11L105Supports(f))return G11L105Verify(f,p,raw);
        if(G11L106Supports(f))return G11L106Verify(f,p,raw);
        if(G11L107Supports(f))return G11L107Verify(f,p,raw);
        if(G11L108Supports(f))return G11L108Verify(f,p,raw);
        if(G11L109Supports(f))return G11L109Verify(f,p,raw);
        if(G11L111Supports(f))return G11L111Verify(f,p,raw);
        if(G11L112Supports(f))return G11L112Verify(f,p,raw);
        if(G11L113Supports(f))return G11L113Verify(f,p,raw);
        if(G11L115Supports(f))return G11L115Verify(f,p,raw);
        if(G11L117Supports(f))return G11L117Verify(f,p,raw);
        if(G11L119Supports(f))return G11L119Verify(f,p,raw);
        if(G11L120Supports(f))return G11L120Verify(f,p,raw);
        if(G11L121Supports(f))return G11L121Verify(f,p,raw);
        if(G11L122Supports(f))return G11L122Verify(f,p,raw);
        if(G11L124Supports(f))return G11L124Verify(f,p,raw);
        if(G11PrVolSupports(f))return G11PrVolVerify(f,p,raw);
        if(G11PySaSupports(f))return G11PySaVerify(f,p,raw);
        if(G11PrSaSupports(f))return G11PrSaVerify(f,p,raw);
        if(G11ViewsSupports(f))return G11ViewsVerify(f,p,raw);
        if(G11DilSupports(f))return G11DilVerify(f,p,raw);
        if(G11SymSupports(f))return G11SymVerify(f,p,raw);
        if(G11CompSupports(f))return G11CompVerify(f,p,raw);
        if(G11RotSupports(f))return G11RotVerify(f,p,raw);
        if(G11TlSupports(f))return G11TlVerify(f,p,raw);
        if(G11RfSupports(f))return G11RfVerify(f,p,raw);
        if(G11TeSupports(f))return G11TeVerify(f,p,raw);
        if(G11DhSupports(f))return G11DhVerify(f,p,raw);
        if(G11SdSupports(f))return G11SdVerify(f,p,raw);
        if(G11PrSupports(f))return G11PrVerify(f,p,raw);
        if(G11IdSupports(f))return G11IdVerify(f,p,raw);
        if(G11IvSupports(f))return G11IvVerify(f,p,raw);
        if(G11StSupports(f))return G11StVerify(f,p,raw);
        if(G11OgSupports(f))return G11OgVerify(f,p,raw);
        if(G11SgSupports(f))return G11SgVerify(f,p,raw);
        if(G11PdSupports(f))return G11PdVerify(f,p,raw);
        if(G11GtMoreSupports(f))return G11GtMoreVerify(f,p,raw);
        if(G11GtSupports(f))return G11GtVerify(f,p,raw);
        if(G11AmFinalSupports(f))return G11AmFinalVerify(f,p,raw);
        if(G11AmMoreSupports(f))return G11AmMoreVerify(f,p,raw);
        if(G11AmSupports(f))return G11AmVerify(f,p,raw);
        if(G11CosReviewSupports(f))return G11CosReviewVerify(f,p,raw);
        if(G11CosSupports(f))return G11CosVerify(f,p,raw);
        if(G11SineSupports(f))return G11SineVerify(f,p,raw);
        if(G11ElSupports(f))return G11ElVerify(f,p,raw);
        if(G11RtExtra(f))return G11RtExtraVerify(f,p,raw);
        long a=p["a"],b=p["b"];int m=p["m"],t=p["t"];
        if(f==G11RtSix)
        {
            long A=a*a,B=b*b*(m%2==0?1:2),C=A+B;var z=G11RtSlots(raw);return z.Length==6&&
            GeomExactPositiveRoot(z[0],A,C)&&GeomExactPositiveRoot(z[1],B,C)&&GeomExactPositiveRoot(z[2],A,B)&&
            GeomExactPositiveRoot(z[3],C,A)&&GeomExactPositiveRoot(z[4],C,B)&&GeomExactPositiveRoot(z[5],B,A);
        }
        if(f==G11RtSpecial){var r=G11RtSpecialSquare(new[]{30,45,60}[t%3],m);return GeomExactPositiveRoot(raw,r.N,r.D);}
        double rad=t*Math.PI/180;
        if(f==G11RtSide){double v=m switch{0=>a/Math.Tan(rad),1=>a/Math.Sin(rad),2=>a*Math.Tan(rad),3=>a/Math.Cos(rad),4=>a*Math.Sin(rad),_=>a*Math.Cos(rad)};return G11RtRoundMatches(raw,v);}
        if(f==G11RtInverse)
        {
            double h=Math.Sqrt(a*a+b*b);
            double v=(m%3) switch{0=>Math.Asin(a/h),1=>Math.Acos(b/h),_=>Math.Atan((double)a/b)};
            return G11RtRoundMatches(raw,v*180/Math.PI);
        }
        var slots=G11RtSlots(raw);
        if(f==G11RtArea){double x=m%2==0?a*Math.Sin(rad)/Math.Cos(rad):a*Math.Cos(rad)/Math.Sin(rad);return slots.Length==2&&G11RtRoundMatches(slots[0],a+x+Math.Sqrt(a*a+x*x))&&G11RtRoundMatches(slots[1],a*x/2);}
        if(slots.Length!=3)return false;
        if(m%2==0){double h=Math.Sqrt(a*a+b*b);return G11RtRoundMatches(slots[0],h)&&G11RtRoundMatches(slots[1],Math.Asin(a/h)*180/Math.PI)&&G11RtRoundMatches(slots[2],Math.Asin(b/h)*180/Math.PI);}
        return G11RtRoundMatches(slots[0],a*Math.Cos(Math.PI/2-rad))&&G11RtRoundMatches(slots[1],a*Math.Sin(Math.PI/2-rad))&&G11RtRoundMatches(slots[2],90-t);
    }

    private static bool G11RtExtra(string f)=>f is G11RtTwo or G11RtFive or G11RtApprox or G11RtOne or G11RtSpecialInv or G11RtCompare or G11RtMulti or G11RtComplete or G11RtIso or G11RtSym or G11RtMid or G11RtExtreme or G11RtVertical or G11RtContext or G11RtAlgebra or G11RtMissing or G11RtPair;
    private static (long N,long D)[] G11RtTwoSquares(long a,long b)=>[(a,a+b),(b,a+b),(a,b),(b,a+b),(a,a+b),(b,a)];
    private static double[] G11RtApproxRatios(int t)
    {
        double x=t*Math.PI/180,s=Math.Sin(x),c=Math.Cos(x),z=Math.Tan(x);
        return [s,c,z,1/s,1/c,1/z];
    }
    private static string G11RtExtraPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11RtFurther(f))return G11RtFurtherPrompt(f,p);
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];
        long A=(long)a*a,B=(long)b*b*(m%2==0?1:2);
        var r=G11RtRatioSquares(A,B);
        string exact=" اكتب القيم الدقيقة مفصولة بفواصل.";
        string approx=" اكتب القيم لأقرب جزء من مائة، مفصولة بفواصل.";
        if(f==G11RtTwo)return $"مثلث ABC قائم عند B، المقابل للزاوية A={GeomRadical(A)} والمجاور لها={GeomRadical(B)}. أوجد sin A,cos A,tan A,sin C,cos C,tan C بالترتيب."+exact+(t%2==0?"":" ثم اكتب القيم الست نفسها مقربة لأقرب جزء من مائة بعد القيم الدقيقة.");
        if(f==G11RtFive)return $"زاوية حادة θ تحقق {G11RtNames[m]} θ={GeomRadical(r[m].N,r[m].D)}. أوجد النسب الأخرى بالترتيب {string.Join(",",G11RtNames.Where((_,i)=>i!=m))}."+exact;
        if(f==G11RtApprox)return $"زاوية حادة θ={t}°. أوجد sin,cos,tan,csc,sec,cot للزاوية بالترتيب."+approx;
        if(f==G11RtOne)return $"في مثلث قائم المقابل={GeomRadical(A)} والمجاور={GeomRadical(B)}. أوجد {G11RtNames[m]} θ"+(t%3==0?" بدقة.":t%3==1?" لأقرب جزء من مائة.":" بدقة ثم لأقرب جزء من مائة؛ افصل القيمتين بفاصلة.");
        int angle=new[]{30,45,60}[t%3];var sr=G11RtSpecialSquare(angle,m);
        if(f==G11RtSpecialInv)return $"أوجد قياس الزاوية الحادة θ بالدرجات إذا {G11RtNames[m]} θ={GeomRadical(sr.N,sr.D)}، دون حاسبة.";
        if(f==G11RtCompare)return $"قارن {G11RtNames[m]} {angle}° و{G11RtNames[(m+1)%6]} {new[]{30,45,60}[b%3]}°؛ اكتب < أو = أو >.";
        if(f==G11RtIso)return $"مثلث متساوي الساقين قاعدته {2*a} وزاويتا القاعدة {t}°. أوجد المحيط ثم المساحة."+approx;
        if(f==G11RtComplete)return m switch {
            0=>$"مثلث قائم وتره {a+b} وساقه المقابلة للزاوية A طولها {a}. أوجد الساق الأخرى ثم A ثم الزاوية المتممة."+approx,
            1=>$"مثلث قائم ساقه المقابلة للزاوية {t}° طولها {a}. أوجد المجاور ثم الوتر ثم الزاوية الحادة الأخرى."+approx,
            2=>$"مثلث قائم ساقه المجاورة للزاوية {t}° طولها {a}. أوجد المقابل ثم الوتر ثم الزاوية الحادة الأخرى."+approx,
            3=>$"مثلث قائم وتره {a} وزاويته الحادة {t}°. أوجد المقابل ثم المجاور."+approx,
            4=>$"مثلث قائم ساقاه {a} و{b}. أوجد الزاويتين المقابلتين للساقين بالترتيب."+approx,
            _=>$"مثلث قائم tan A={a}/{b}، والساق المقابلة لـA طولها {2*a}. أوجد المجاور ثم الوتر ثم A ثم الزاوية الحادة الأخرى."+approx};
        int lo=20+t%20,hi=lo+15;
        return m switch{
            0=>$"من نقطة مرتفعة {a} م، شوهدت نقطتان في الجهة نفسها بزاويتي انخفاض {lo}° و{hi}°. أوجد فرق المسافتين الأفقيتين."+approx,
            1=>$"من نقطتين على الجهة نفسها من برج، يفصل بينهما {a} م، زاويتا الارتفاع {lo}° من الأبعد و{hi}° من الأقرب. أوجد ارتفاع البرج."+approx,
            2=>$"من نقطة واحدة تُرى علامتان رأسيتان تفصل بينهما {a} م بزاويتي ارتفاع {hi}° للعليا و{lo}° للسفلى. أوجد ارتفاع العليا فوق مستوى الراصد."+approx,
            3=>$"ارتفاع راصد {a} م فوق أرض أفقية؛ زاوية انخفاض قاعدة برج {hi}° وزاوية انخفاض قمته {lo}°. أوجد بعد البرج ثم ارتفاعه."+approx,
            4=>$"مستطيل عرضه {a} ويصنع قطره زاوية {t}° مع العرض. أوجد المساحة."+approx,
            _=>$"عين راصد على ارتفاع {(b/10.0).ToString("F1",CultureInfo.InvariantCulture)} م، على بعد أفقي {a} م من برج، وزاوية ارتفاع القمة {t}°. أوجد ارتفاع البرج."+approx};
    }
    private static double[] G11RtCompleteValues(int a,int b,int m,int t)
    {
        double u=t*Math.PI/180,ang;
        return m switch {
            0=>[Math.Sqrt((a+b)*(a+b)-a*a),ang=Math.Asin((double)a/(a+b))*180/Math.PI,90-ang],
            1=>[a/Math.Tan(u),a/Math.Sin(u),90-t],
            2=>[a*Math.Tan(u),a/Math.Cos(u),90-t],
            3=>[a*Math.Sin(u),a*Math.Cos(u)],
            4=>[ang=Math.Atan2(a,b)*180/Math.PI,90-ang],
            _=>[2*b,2*Math.Sqrt(a*a+b*b),ang=Math.Atan2(a,b)*180/Math.PI,90-ang]};
    }
    private static double[] G11RtMultiValues(int a,int b,int m,int t)
    {
        int lo=20+t%20,hi=lo+15;double u=Math.Tan(lo*Math.PI/180),v=Math.Tan(hi*Math.PI/180),z=Math.Tan(t*Math.PI/180);
        return m switch {0=>[a/u-a/v],1=>[a*u*v/(v-u)],2=>[a*v/(v-u)],3=>[a/v,a-a*u/v],4=>[a*a*z],_=>[b/10.0+a*z]};
    }
    private static string G11RtExtraSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11RtFurther(f))return G11RtFurtherSolve(f,p);
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];long A=(long)a*a,B=(long)b*b*(m%2==0?1:2);
        var r=G11RtRatioSquares(A,B);
        if(f==G11RtTwo){var z=G11RtTwoSquares(A,B);return string.Join(",",z.Select(x=>GeomRadical(x.N,x.D)).Concat(t%2==0?Enumerable.Empty<string>():z.Select(x=>G11RtRounded(Math.Sqrt((double)x.N/x.D)))));}
        if(f==G11RtFive)return string.Join(",",r.Where((_,i)=>i!=m).Select(x=>GeomRadical(x.N,x.D)));
        if(f==G11RtOne){string exactValue=GeomRadical(r[m].N,r[m].D),roundedValue=G11RtRounded(Math.Sqrt((double)r[m].N/r[m].D));return t%3==0?exactValue:t%3==1?roundedValue:exactValue+","+roundedValue;}
        if(f==G11RtSpecialInv)return new[]{30,45,60}[t%3].ToString(CultureInfo.InvariantCulture);
        if(f==G11RtCompare){var x=G11RtSpecialSquare(new[]{30,45,60}[t%3],m);var y=G11RtSpecialSquare(new[]{30,45,60}[b%3],(m+1)%6);long z=x.N*y.D-y.N*x.D;return z<0?"<":z>0?">":"=";}
        double u=t*Math.PI/180;
        double[] values=f==G11RtApprox?G11RtApproxRatios(t):f==G11RtComplete?G11RtCompleteValues(a,b,m,t):f==G11RtIso?[2*a+2*a/Math.Cos(u),a*a*Math.Tan(u)]:G11RtMultiValues(a,b,m,t);
        return string.Join(",",values.Select(G11RtRounded));
    }
    private static bool G11RtExtraVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11RtFurther(f))return G11RtFurtherVerify(f,p,raw);
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];long A=(long)a*a,B=(long)b*b*(m%2==0?1:2),C=A+B;
        if(f==G11RtTwo||f==G11RtFive||f==G11RtOne)
        {
            (long N,long D)[] q=f==G11RtTwo?[(A,C),(B,C),(A,B),(B,C),(A,C),(B,A)]:[(A,C),(B,C),(A,B),(C,A),(C,B),(B,A)];
            if(f==G11RtOne){double v=Math.Sqrt((double)q[m].N/q[m].D);if(t%3==0)return GeomExactPositiveRoot(raw,q[m].N,q[m].D);if(t%3==1)return G11RtRoundMatches(raw,v);var exactAndRounded=G11RtSlots(raw);return exactAndRounded.Length==2&&GeomExactPositiveRoot(exactAndRounded[0],q[m].N,q[m].D)&&G11RtRoundMatches(exactAndRounded[1],v);}
            var z=G11RtSlots(raw);var indices=Enumerable.Range(0,6).Where(i=>f==G11RtTwo||i!=m).ToArray();
            int count=indices.Length;bool dual=f==G11RtTwo&&t%2!=0;return z.Length==(dual?2*count:count)&&indices.Select((i,j)=>GeomExactPositiveRoot(z[j],q[i].N,q[i].D)).All(v=>v)&&(!dual||indices.Select((i,j)=>G11RtRoundMatches(z[count+j],Math.Sqrt((double)q[i].N/q[i].D))).All(v=>v));
        }
        if(f==G11RtSpecialInv)
        {
            var r=G11RtSpecialSquare(new[]{30,45,60}[t%3],m);
            if(!int.TryParse(CNLogNorm(raw),out int theta)||theta is not (30 or 45 or 60))return false;
            var z=G11RtSpecialSquare(theta,m);return r.N*z.D==z.N*r.D;
        }
        if(f==G11RtCompare)
        {
            var x=G11RtSpecialSquare(new[]{30,45,60}[t%3],m);var y=G11RtSpecialSquare(new[]{30,45,60}[b%3],(m+1)%6);
            return CNLogNorm(raw)==(x.N*y.D<y.N*x.D?"<":x.N*y.D>y.N*x.D?">":"=");
        }
        double u=t*Math.PI/180,sin=Math.Sin(u),cos=Math.Cos(u),tan=sin/cos;
        double[] expected;
        if(f==G11RtApprox)expected=[sin,cos,tan,1/sin,1/cos,cos/sin];
        else if(f==G11RtIso){double h=a*tan;expected=[2*a+2*Math.Sqrt(a*a+h*h),a*h];}
        else if(f==G11RtComplete)
        {
            double theta=m==0?Math.Acos(Math.Sqrt((a+b)*(a+b)-a*a)/(a+b))*180/Math.PI:Math.Atan((double)a/b)*180/Math.PI;
            expected=m switch{0=>[Math.Sqrt((a+b)*(a+b)-a*a),theta,90-theta],1=>[a*cos/sin,a/sin,90-t],2=>[a*sin/cos,a/cos,90-t],3=>[a*sin,a*cos],4=>[theta,90-theta],_=>[2*b,Math.Sqrt(4.0*a*a+4.0*b*b),theta,90-theta]};
        }
        else
        {
            int lo=20+t%20,hi=lo+15;double x=Math.Tan(lo*Math.PI/180),y=Math.Tan(hi*Math.PI/180);
            expected=m switch{0=>[a*(y-x)/(x*y)],1=>[a/(1/x-1/y)],2=>[a+a*x/(y-x)],3=>[a/y,a*(1-x/y)],4=>[a*a*sin/cos],_=>[a*sin/cos+b/10.0]};
        }
        var slots=G11RtSlots(raw);return slots.Length==expected.Length&&slots.Select((v,i)=>G11RtRoundMatches(v,expected[i])).All(v=>v);
    }

    private static bool G11RtFurther(string f)=>f is G11RtSym or G11RtMid or G11RtExtreme or G11RtVertical or G11RtContext or G11RtAlgebra or G11RtMissing or G11RtPair;
    private static string G11RtFurtherPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11RtFinalMode(f))return G11RtFinalPrompt(f,p);
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];
        if(f==G11RtSym)
        {
            // Angles A,C rounded to whole degrees; 3-4-5 legs scaled by a. y=a is positive.
            return $"مثلث ABC زواياه مقربة لأقرب درجة: A=(x+{53-b})°، B=(2x+{90-2*b})°، C=(x+{37-b})°. أطوال BC=2y+{2*a} وAB=y+{2*a} وAC=3y+{2*a}. أوجد x ثم y ثم BC وAB وAC. افصل القيم بفواصل.";
        }
        if(f==G11RtMid)return $"مثلث ABC قائم عند B، AB={2*b} وBC={a}. نقطة D منتصف AB. أوجد ∠BAC ثم ∠DCB لأقرب جزء من مائة درجة، مفصولتين بفاصلة.";
        if(f==G11RtExtreme)
        {
            int u=Math.Min(a,b),v=Math.Max(a,b);
            return $"مثلث قائم ساقاه {u} و{v}. أوجد {(m%2==0?"جيب تمام أصغر":"ظل أكبر")} زاوية حادة بدقة.";
        }
        int lo=20+t%20,hi=lo+15;
        if(m%2==0)return $"راصدان فوق هدف على مستوى أفقي واحد، يفصل بينهما رأسيًا {a} م، وزاويتا الانخفاض من الأعلى {hi}° ومن الأسفل {lo}°. أوجد البعد الأفقي لأقرب جزء من مائة.";
        return $"غواص على عمق {a} م، يرى نقطة على القاع بزاوية انخفاض {hi}°. بعد هبوط رأسي يراها من نقطة ارتفاعها {b} م فوق القاع بزاوية {lo}°. أوجد عمق القاع لأقرب جزء من مائة.";
    }
    private static string G11RtFurtherSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11RtFinalMode(f))return G11RtFinalSolve(f,p);
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];
        if(f==G11RtSym)return $"{b},{a},{4*a},{3*a},{5*a}";
        if(f==G11RtMid)return $"{G11RtRounded(Math.Atan2(a,2*b)*180/Math.PI)},{G11RtRounded(Math.Atan2(b,a)*180/Math.PI)}";
        if(f==G11RtExtreme){long u=Math.Min(a,b),v=Math.Max(a,b);return m%2==0?GeomRadical(v*v,u*u+v*v):GeomRatio(v,u);}
        double x=Math.Tan((20+t%20)*Math.PI/180),y=Math.Tan((35+t%20)*Math.PI/180);
        return G11RtRounded(m%2==0?a/(y-x):a+b*y/x);
    }
    private static bool G11RtFurtherVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11RtFinalMode(f))return G11RtFinalVerify(f,p,raw);
        long a=p["a"],b=p["b"];int m=p["m"],t=p["t"];
        if(f==G11RtSym)
        {
            var z=G11RtSlots(raw);if(z.Length!=5)return false;
            var vals=new long[5];
            for(int i=0;i<5;i++)if(!LogPropParse(z[i],out long nn,out long dd)||dd==0||nn%dd!=0||(vals[i]=nn/dd)<=0)return false;
            long angleParameter=vals[0],sideParameter=vals[1],opp=vals[2],adj=vals[3],hyp=vals[4];
            return 4*angleParameter+180-4*b==180&&opp==2*sideParameter+2*a&&adj==sideParameter+2*a&&hyp==3*sideParameter+2*a&&opp*opp+adj*adj==hyp*hyp;
        }
        if(f==G11RtMid)
        {
            var z=G11RtSlots(raw);
            return z.Length==2&&G11RtRoundMatches(z[0],Math.Asin(a/Math.Sqrt(a*a+4*b*b))*180/Math.PI)&&G11RtRoundMatches(z[1],Math.Asin(b/Math.Sqrt(a*a+b*b))*180/Math.PI);
        }
        if(f==G11RtExtreme){long u=Math.Min(a,b),v=Math.Max(a,b);return m%2==0?GeomExactPositiveRoot(raw,v*v,u*u+v*v):GeomExactPositiveRoot(raw,v*v,u*u);}
        double x=(20+t%20)*Math.PI/180,y=(35+t%20)*Math.PI/180;
        return G11RtRoundMatches(raw,m%2==0?a*Math.Cos(x)*Math.Cos(y)/Math.Sin(y-x):a+b*Math.Sin(y)*Math.Cos(x)/(Math.Cos(y)*Math.Sin(x)));
    }

    private static string[] G11RtSlots(string raw)
    {
        string v=CNLogNorm(raw).Replace('،',',').Replace('٫','.');
        if(v.Length>=2&&v[0]=='['&&v[^1]==']')v=v[1..^1];
        else if(v.Length>=2&&v[0]=='('&&v[^1]==')')
        {
            int depth=0;bool outer=true;
            for(int i=0;i<v.Length;i++){if(v[i]=='(')depth++;else if(v[i]==')')depth--;if(depth==0&&i<v.Length-1){outer=false;break;}}
            if(outer)v=v[1..^1];
        }
        return v.Split(new[] { ',', ';', '؛' }, StringSplitOptions.None);
    }
    private static bool G11RtFinalMode(string f)=>f is G11RtContext or G11RtAlgebra or G11RtMissing or G11RtPair;
    private static string G11RtFinalPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];
        if(f==G11RtMissing)
        {
            long A=a*a,B=b*b,C=A+B;
            return $"مثلث قائم للزاوية الحادة θ؛ {(m%3==0?$"المقابل={a} والمجاور={b}":m%3==1?$"المقابل={a} والوتر={GeomRadical(C)}":$"المجاور={b} والوتر={GeomRadical(C)}")}. أوجد النسب الست بالترتيب sin,cos,tan,csc,sec,cot بدقة وافصل القيم بفواصل.";
        }
        if(f==G11RtPair)return $"مثلث قائم، tan θ={a}/{b}. أوجد cot θ ثم sin θ بدقة، مفصولتين بفاصلة.";
        if(f==G11RtAlgebra)return m%2==0?
            $"مثلث 30°–60°–90° وتره 4x+2 وساقه الطويلة (3x-{a-1})√3. أوجد x الذي يعطي أطوالًا موجبة.":
            $"مثلث 45°–45°–90° ساقاه {2*a}x+1 وx²+{a*a+1}. أوجد x الذي يعطي أطوالًا موجبة.";
        string rounded=" اكتب النتائج لأقرب جزء من مائة (والعدد الصحيح للفات عند الطلب)، مفصولة بفواصل.";
        return m switch{
            0=>$"عدد الرايات {b}، كل راية مثلث متساوي الساقين قاعدته {2*a} سم وزاويتا القاعدة {t}°. يباع الشريط بلفائف طولها 1 م بسعر 6 دراهم للفة. أوجد الطول الكلي بالمتر ثم عدد اللفائف الكاملة ثم التكلفة."+rounded,
            1=>$"مثلث ABC قائم عند C، وCD ارتفاع على AB. AD={a} و∠B={t}°. أوجد DB ثم AC."+rounded,
            2=>$"مثلث قائم مساحته {6*a*a}، وإحدى ساقيه {4*a}. أوجد الوتر بدقة.",
            3=>$"مستطيل عرضه {a} ويصنع قطره زاوية {t}° مع طوله. أوجد مساحته."+rounded,
            4=>$"منحدران امتدادهما الأفقي {a} م، وزاويتا ارتفاعهما {20+t%20}° و{35+t%20}°. أوجد فرق الارتفاع ثم فرق طولي السطحين."+rounded,
            _=>$"راصد على ارتفاع {a} م ينظر إلى نقطتين في الجهة نفسها، ويصنع خطا النظر زاويتين مع الرأسي {20+t%20}° و{35+t%20}°. أوجد طول خط النظر الأبعد ثم المسافة الأفقية بين النقطتين."+rounded};
    }
    private static string G11RtFinalSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];
        if(f==G11RtMissing)return string.Join(",",G11RtRatioSquares(a*a,b*b).Select(x=>GeomRadical(x.N,x.D)));
        if(f==G11RtPair)return GeomRatio(b,a)+","+GeomRadical(a*a,a*a+b*b);
        if(f==G11RtAlgebra)return a.ToString(CultureInfo.InvariantCulture);
        if(m==2)return (5*a).ToString(CultureInfo.InvariantCulture);
        double rad=t*Math.PI/180,lo=(20+t%20)*Math.PI/180,hi=(35+t%20)*Math.PI/180;
        double total=b*(2*a+2*a/Math.Cos(rad))/100;
        double[] z=m switch{0=>[total,Math.Ceiling(total-1e-10),6*Math.Ceiling(total-1e-10)],1=>[a/Math.Pow(Math.Tan(rad),2),a/Math.Sin(rad)],3=>[a*a/Math.Tan(rad)],4=>[a*(Math.Tan(hi)-Math.Tan(lo)),a*(1/Math.Cos(hi)-1/Math.Cos(lo))],_=>[a/Math.Cos(hi),a*(Math.Tan(hi)-Math.Tan(lo))]};
        return string.Join(",",z.Select(G11RtRounded));
    }
    private static bool G11RtFinalVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        long a=p["a"],b=p["b"];int m=p["m"],t=p["t"];
        var slots=G11RtSlots(raw);
        if(f==G11RtMissing){long A=a*a,B=b*b,C=A+B;return slots.Length==6&&GeomExactPositiveRoot(slots[0],A,C)&&GeomExactPositiveRoot(slots[1],B,C)&&GeomExactPositiveRoot(slots[2],A,B)&&GeomExactPositiveRoot(slots[3],C,A)&&GeomExactPositiveRoot(slots[4],C,B)&&GeomExactPositiveRoot(slots[5],B,A);}
        if(f==G11RtPair)return slots.Length==2&&GeomExactPositiveRoot(slots[0],b*b,a*a)&&GeomExactPositiveRoot(slots[1],a*a,a*a+b*b);
        if(f==G11RtAlgebra){if(!LogPropParse(raw,out long n,out long d)||d<=0||n<=0||n%d!=0||n/d>1000)return false;long x=n/d;return m%2==0?3*x-(a-1)==2*x+1:2*a*x+1==x*x+a*a+1;}
        if(m==2)return GeomExactPositiveRoot(raw,25*a*a);
        double rad=t*Math.PI/180,lo=(20+t%20)*Math.PI/180,hi=(35+t%20)*Math.PI/180;
        double s=Math.Sin(rad),c=Math.Cos(rad),u=Math.Sin(lo)/Math.Cos(lo),v=Math.Sin(hi)/Math.Cos(hi);
        double total=b*(2*a+2*Math.Sqrt(a*a+(a*s/c)*(a*s/c)))/100;
        double[] expected=m switch{0=>[total,Math.Ceiling(total-1e-10),6*Math.Ceiling(total-1e-10)],1=>[a*c*c/(s*s),Math.Sqrt(a*a+(a*c/s)*(a*c/s))],3=>[a*a*c/s],4=>[a*(v-u),Math.Sqrt(a*a+(a*v)*(a*v))-Math.Sqrt(a*a+(a*u)*(a*u))],_=>[Math.Sqrt(a*a+(a*v)*(a*v)),a*(v-u)]};
        return slots.Length==expected.Length&&slots.Select((v0,i)=>G11RtRoundMatches(v0,expected[i])).All(v0=>v0);
    }

    private const string G11ElSight="uae.g11.unified.u08.l05.line_of_sight_context",G11ElCentroid="uae.g11.unified.u08.l05.centroid_coordinates_exact";
    private static bool G11ElSupports(string? f)=>f is G11ElSight or G11ElCentroid;
    private static string G11ElPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],lo=20+t%20,hi=lo+15;
        if(f==G11ElCentroid)return $"مثلث رؤوسه ({a-10},{b-10})، ({a-7},{b-10})، ({a+m-13},{b-10+t%7+1}). أوجد إحداثيي مركز المثلث بدقة، مفصولين بفاصلة.";
        string eye=(b/10.0).ToString("F1",CultureInfo.InvariantCulture),round=" قرّب القيم لأقرب جزء من مائة، وافصل المطلوبات بفاصلة.";
        return m switch{
            0=>$"ارتفاع برج {a+5} م، عين الراصد على ارتفاع {eye} م، زاوية ارتفاع القمة {t}°. أوجد البعد الأفقي."+round,
            1=>$"موضعان على الجهة نفسها من هدف رأسي، بينهما {a} م، زاويتا الارتفاع من الأبعد {lo}° والأقرب {hi}°، وارتفاع العين {eye} م. أوجد {(t%2==0?"ارتفاع الهدف عن الأرض":"طول خط النظر من الموضع الأبعد")}."+round,
            2=>$"مسار مستقيم يصنع زاوية {t}° مع الأرض، يبعد عن حاجز ارتفاعه {b} م مسافة أفقية {a} م. أوجد ارتفاع المسار عند الحاجز ثم قارن الارتفاع بارتفاع الحاجز باستخدام < أو = أو >."+round,
            3=>$"فنارتان بين قاعدتيهما {2*(a+b)} م، ارتفاعاهما {a} و{b} م، وزاويتا انخفاض شعاعيهما {lo}° و{hi}° باتجاه الأخرى. أوجد بعد نقطتي التقاطع عن قاعدة كل منهما، ثم رقم الشعاع الأقرب إلى منتصف المسافة (1 أو 2 أو 0 للتساوي)."+round,
            4=>$"هدف مركزه على ارتفاع 3 م، يبعد أفقيًا {a+b+3} م عن نقطتي رصد ارتفاعهما {((3+a/10.0).ToString("F1",CultureInfo.InvariantCulture))} و{((3-b/10.0).ToString("F1",CultureInfo.InvariantCulture))} م. أوجد زاوية الانخفاض من الأولى ثم الارتفاع من الثانية بالدرجات."+round,
            _=>$"عامل على عمود ارتفاعه {a} م، وزميل على الأرض على بعد {b} م إلى يساره، وشاحنة إلى يمينه. زاوية الارتفاع من الشاحنة {t}°. أوجد المسافة بين الزميل والشاحنة."+round};
    }
    private static string G11ElPromptSign(double v)=>Math.Abs(v)<1e-10?"=":v<0?"<":">";
    private static string G11ElSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];double u=t*Math.PI/180,lo=(20+t%20)*Math.PI/180,hi=(35+t%20)*Math.PI/180;
        if(f==G11ElCentroid)return GeomRatio(3*a+m-30,3)+","+GeomRatio(3*b-30+t%7+1,3);
        double x=a*Math.Tan(lo)/(Math.Tan(hi)-Math.Tan(lo)),h=x*Math.Tan(hi),d1=a/Math.Tan(lo),d2=b/Math.Tan(hi);
        return m switch{
            0=>G11RtRounded((a+5-b/10.0)/Math.Tan(u)),
            1=>G11RtRounded(t%2==0?h+b/10.0:(x+a)/Math.Cos(lo)),
            2=>G11RtRounded(a*Math.Tan(u))+","+G11ElPromptSign(a*Math.Tan(u)-b),
            3=>G11RtRounded(d1)+","+G11RtRounded(d2)+","+(Math.Abs(Math.Abs(d1-a-b)-Math.Abs(d2-a-b))<1e-10?"0":Math.Abs(d1-a-b)<Math.Abs(d2-a-b)?"1":"2"),
            4=>G11RtRounded(Math.Atan2(a/10.0,a+b+3)*180/Math.PI)+","+G11RtRounded(Math.Atan2(b/10.0,a+b+3)*180/Math.PI),
            _=>G11RtRounded(b+a/Math.Tan(u))};
    }
    private static bool G11ElVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        long a=p["a"],b=p["b"];int m=p["m"],t=p["t"];var z=G11RtSlots(raw);
        if(f==G11ElCentroid)
        {
            if(z.Length!=2||!LogPropParse(z[0],out long x,out long dx)||!LogPropParse(z[1],out long y,out long dy)||dx<=0||dy<=0)return false;
            return (BigInteger)3*x==(BigInteger)(3*a+m-30)*dx&&(BigInteger)3*y==(BigInteger)(3*b-30+t%7+1)*dy;
        }
        double u=t*Math.PI/180,lo=(20+t%20)*Math.PI/180,hi=(35+t%20)*Math.PI/180;
        double l=Math.Sin(lo)/Math.Cos(lo),r=Math.Sin(hi)/Math.Cos(hi),v=Math.Sin(u)/Math.Cos(u);
        if(m==0)return G11RtRoundMatches(raw,(a+5-b/10.0)/v);
        if(m==1){double h=a*l*r/(r-l);return G11RtRoundMatches(raw,t%2==0?h+b/10.0:h/Math.Sin(lo));}
        if(m==2)return z.Length==2&&G11RtRoundMatches(z[0],a*v)&&z[1]==G11ElPromptSign(a*v-b);
        if(m==3){double d=a/l,e=b/r,da=Math.Abs(d-a-b),db=Math.Abs(e-a-b);return z.Length==3&&G11RtRoundMatches(z[0],d)&&G11RtRoundMatches(z[1],e)&&z[2]==(Math.Abs(da-db)<1e-10?"0":da<db?"1":"2");}
        if(m==4)return z.Length==2&&G11RtRoundMatches(z[0],Math.Atan((a/10.0)/(a+b+3))*180/Math.PI)&&G11RtRoundMatches(z[1],Math.Atan((b/10.0)/(a+b+3))*180/Math.PI);
        return G11RtRoundMatches(raw,b+a*Math.Cos(u)/Math.Sin(u));
    }

    private const string G11SineAas="uae.g11.unified.u08.l06.aas_complete",G11SineSsa="uae.g11.unified.u08.l06.ssa_complete",G11SineAp="uae.g11.unified.u08.l06.regular_polygon_apothem";
    private static bool G11SineSupports(string? f)=>f is G11SineAas or G11SineSsa or G11SineAp;
    private static string G11SinePrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];
        if(f==G11SineAas)return $"مثلث ABC، A={t}° وB={20+b}° وa={a}. أوجد C ثم b ثم c لأقرب جزء من مائة، مفصولة بفواصل.";
        if(f==G11SineAp)return $"مضلع منتظم له {b+1} ضلعًا ونصف قطر دائرته المحيطة {a}. أوجد نصف الزاوية المركزية بالدرجات ثم طول العمود ثم المساحة لأقرب جزء من مائة، مفصولة بفواصل.";
        int A=m switch {0=>30,1=>90,2=>120,_=>t};
        return $"مثلث ABC، A={A}° وa={a} وb={b}. اكتب عدد المثلثات الممكنة، ثم لكل حل B,C,c (بالترتيب التصاعدي لـB)، لأقرب جزء من مائة، مفصولة بفواصل. إذا لم يوجد حل فاكتب 0 فقط.";
    }
    private static string G11SineSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        double a=p["a"],b=p["b"],t=p["t"],rad=Math.PI/180;int m=p["m"];
        if(f==G11SineAas){double B=20+b,C=180-t-B;return string.Join(",",new[]{C,a*Math.Sin(B*rad)/Math.Sin(t*rad),a*Math.Sin(C*rad)/Math.Sin(t*rad)}.Select(G11RtRounded));}
        if(f==G11SineAp){double n=b+1,h=180/n;return string.Join(",",new[]{h,a*Math.Cos(h*rad),n*a*a*Math.Sin(2*h*rad)/2}.Select(G11RtRounded));}
        double A=m switch {0=>30,1=>90,2=>120,_=>t},r=b*Math.Sin(A*rad)/a;
        var ans=new List<double>();
        if(r<=1+1e-12)
        {
            double B=Math.Asin(Math.Abs(r-1)<1e-12?1:Math.Min(1,r))/rad;
            foreach(double x in new[]{B,180-B}.DistinctBy(v=>Math.Round(v,9)))
            {double C=180-A-x;if(C>1e-9)ans.AddRange(new[]{x,C,a*Math.Sin(C*rad)/Math.Sin(A*rad)});}
        }
        return (ans.Count/3).ToString(CultureInfo.InvariantCulture)+(ans.Count==0?"":","+string.Join(",",ans.Select(G11RtRounded)));
    }
    private static bool G11SineVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        double a=p["a"],b=p["b"],t=p["t"],rad=Math.PI/180;int m=p["m"];var z=G11RtSlots(raw);
        if(f==G11SineAas){double B=b+20,C=180-t-B;return z.Length==3&&G11RtRoundMatches(z[0],C)&&G11RtRoundMatches(z[1],a*Math.Sin(B*rad)/Math.Sin(t*rad))&&G11RtRoundMatches(z[2],a*Math.Sin((t+B)*rad)/Math.Sin(t*rad));}
        if(f==G11SineAp){double n=b+1,h=Math.PI/n,apothem=a*Math.Cos(h),side=2*a*Math.Sin(h);return z.Length==3&&G11RtRoundMatches(z[0],180/n)&&G11RtRoundMatches(z[1],apothem)&&G11RtRoundMatches(z[2],n*side*apothem/2);}
        // Independent geometric quadratic: c=b cos A +/- sqrt(a^2-b^2 sin^2 A).
        double A=m switch {0=>30,1=>90,2=>120,_=>t},u=b*Math.Cos(A*rad),v=a*a-b*b*Math.Pow(Math.Sin(A*rad),2);
        var sols=new List<(double B,double C,double c)>();
        if(v>=-1e-9){double d=Math.Sqrt(Math.Abs(v)<1e-9?0:Math.Max(0,v));foreach(double c in new[]{u+d,u-d}.DistinctBy(x=>Math.Round(x,8))){if(c<=1e-9)continue;double C=Math.Atan2(c*Math.Sin(A*rad),b-c*Math.Cos(A*rad))/rad;double B=180-A-C;if(B>1e-9&&C>1e-9)sols.Add((B,C,c));}}
        sols=sols.OrderBy(x=>x.B).ToList();
        if(z.Length!=1+3*sols.Count||!G11RtRoundMatches(z[0],sols.Count))return false;
        for(int i=0;i<sols.Count;i++){var x=sols[i];if(!G11RtRoundMatches(z[1+3*i],x.B)||!G11RtRoundMatches(z[2+3*i],x.C)||!G11RtRoundMatches(z[3+3*i],x.c))return false;}
        return true;
    }

    private const string G11CosSas="uae.g11.unified.u08.l07.sas_complete",G11CosSss="uae.g11.unified.u08.l07.sss_complete",G11CosContext="uae.g11.unified.u08.l07.cosine_context";
    private static bool G11CosSupports(string? f)=>f is G11CosSas or G11CosSss or G11CosContext;
    private static string G11CosPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int b=p["a"],c=p["b"],m=p["m"],t=p["t"],A=m%2==0?t:180-t, a=Math.Max(b,c)+Math.Min(b,c)-1;
        string round=" لأقرب جزء من مائة؛ افصل القيم بفواصل.";
        if(f==G11CosSas)return $"مثلث ABC، b={b} وc={c} وA={A}°. أوجد a ثم B ثم C"+round;
        if(f==G11CosSss)return $"مثلث ABC، a={a} وb={b} وc={c}. أوجد A ثم B ثم C بالدرجات"+round;
        return m switch{
          0=>$"متوازي أضلاع ضلعاه {b} و{c} سم وزاوية حادة {t}°. أوجد القطر الأكبر"+round,
          1=>$"مثلث أضلاعه {a} و{b} و{c} م. أوجد مساحته"+round,
          2=>$"قطعة أرض مثلثة ضلعان فيها {b} و{c} م والزاوية المحصورة {A}°. أوجد المحيط ثم المساحة"+round,
          3=>$"مثلث أضلاعه {a} و{b} و{c} م. أوجد الزوايا الثلاث المقابلة بالترتيب ثم المساحة"+round,
          4=>$"مسار ذهاب من قطعتين طولهما {b} و{c} كم وزاويته الداخلية {A}°. سرعة الذهاب 30 كم/س والعودة المباشرة بسرعة 36 كم/س. أوجد الزمن الكلي بالدقائق"+round,
          _=>$"مثلث أضلاعه {a} و{b} و{c} م. أوجد محيطه"+round};
    }
    private static double G11CosAngle(double a,double b,double c)=>Math.Acos(Math.Clamp((b*b+c*c-a*a)/(2*b*c),-1,1))*180/Math.PI;
    private static string G11CosSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        double b=p["a"],c=p["b"],t=p["t"],A=p["m"]%2==0?t:180-t,rad=Math.PI/180;
        int m=p["m"];double a=f==G11CosSss||f==G11CosContext&&(m==1||m==3||m==5)?b+c-1:Math.Sqrt(b*b+c*c-2*b*c*Math.Cos(A*rad));
        double x=G11CosAngle(a,b,c),y=G11CosAngle(b,a,c),z=180-x-y,K=b*c*Math.Sin(x*rad)/2;
        double[] r=f==G11CosSas?[a,y,z]:f==G11CosSss?[x,y,z]:m switch{
            0=>[Math.Sqrt(b*b+c*c+2*b*c*Math.Cos(t*rad))],
            1=>[K],2=>[a+b+c,K],3=>[x,y,z,K],4=>[60*((b+c)/30+a/36)],_=>[a+b+c]};
        return string.Join(",",r.Select(G11RtRounded));
    }
    private static bool G11CosVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        double b=p["a"],c=p["b"],t=p["t"],rad=Math.PI/180,A=p["m"]%2==0?t:180-t;int m=p["m"];
        double a=f==G11CosSss||f==G11CosContext&&(m==1||m==3||m==5)?b+c-1:Math.Sqrt((b-c)*(b-c)+4*b*c*Math.Pow(Math.Sin(A*rad/2),2));
        double s=(a+b+c)/2,K=Math.Sqrt(s*(s-a)*(s-b)*(s-c));
        // Area-based atan2 obtains angles independently from the acos solver.
        double x=Math.Atan2(4*K,b*b+c*c-a*a)/rad,y=Math.Atan2(4*K,a*a+c*c-b*b)/rad,z=Math.Atan2(4*K,a*a+b*b-c*c)/rad;
        double[] r=f==G11CosSas?[a,y,z]:f==G11CosSss?[x,y,z]:m switch{
           0=>[Math.Sqrt((b+c)*(b+c)-4*b*c*Math.Pow(Math.Sin(t*rad/2),2))],1=>[K],2=>[a+b+c,K],3=>[x,y,z,K],4=>[2*(b+c)+5*a/3],_=>[a+b+c]};
        var slots=G11RtSlots(raw);return slots.Length==r.Length&&slots.Select((v,i)=>G11RtRoundMatches(v,r[i])).All(v=>v);
    }

    private const string G11CrPrefix="uae.g11.unified.u08.l07.";
    private static bool G11CosReviewSupports(string? f)=>f is not null&&f.StartsWith(G11CrPrefix,StringComparison.Ordinal)&&f[G11CrPrefix.Length..] is "review_positive_integer_sum" or "review_log_change_base" or "review_two_denominator_equation" or "review_signed_coordinate_ratios" or "review_five_number_summary" or "review_revenue_price" or "review_conic_standard";
    private static string G11CrName(string f)=>f[G11CrPrefix.Length..];
    private static long G11CrX(int a,int m)=>m%2==0?a:-a;
    private static long G11CrY(int b,int m)=>m%3==0?-b:b;
    private static int[] G11CrData(int a,int b)=>[a,a+b,a+2*b,a+3*b,a+4*b,a+5*b,a+6*b,a+8*b,a+11*b];
    private static string G11CosReviewPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],u=a+1,v=2*b+1,h=a-10,k=b-10;
        int price=20+2*a,qty=10+b,discount=5,more=2+b;
        return G11CrName(f) switch{
            "review_positive_integer_sum"=>$"إذا كان c,d عددين صحيحين موجبين و{a}c+d={a*b+1}، أوجد مجموع جميع قيم c الممكنة.",
            "review_log_change_base"=>$"إذا كان {a}^y={b+21}، فاكتب y=log(U)/log(V). أدخل U ثم V مفصولين بفاصلة.",
            "review_two_denominator_equation"=>$"حل {a*(v-2)}/(x−1)+2={u*v}/x في ℝ؛ اكتب الحلين بالترتيب التصاعدي بدقة (كسور أو أعداد صحيحة).",
            "review_signed_coordinate_ratios"=>$"ضلع انتهاء θ يمر بالنقطة ({G11CrX(a,m)},{G11CrY(b,m)}). أوجد sin,cos,tan,csc,sec,cot بالترتيب بدقة دون تقريب، مفصولة بفواصل.",
            "review_five_number_summary"=>$"البيانات التالية: {string.Join("،",G11CrData(a,b).Reverse())}. اكتب الحد الأدنى وQ1 والوسيط وQ3 والحد الأعلى بالترتيب؛ استبعد الوسيط عند تقسيم النصفين.",
            "review_revenue_price"=>$"الإيراد الأول {price*qty} درهم. بعد تخفيض سعر الوحدة {discount} دراهم وبيع {more} وحدة إضافية، أصبح الإيراد {(price-discount)*(qty+more)} درهم. أوجد السعر الأول الموجب.",
            _=>(m%3) switch{
                0=>$"اكتب x²+y²+({-2*h})x+({-2*k})y+({h*h+k*k-t*t})=0 بالصورة (x−H)²+(y−K)²=R². أدخل H,K,R.",
                1=>$"اكتب 4x²−9y²+({-8*h})x+({18*k})y+({4*h*h-9*k*k-36})=0 بالصورة (x−H)²/U−(y−K)²/V=1. أدخل H,K,U,V.",
                _=>$"اكتب y²+({-2*k})y−4x+({k*k+4*h})=0 بالصورة (y−K)²=4(x−H). أدخل H,K."}};
    }
    private static string G11CrSignedRoot(long n,long d,long sign)=>(sign<0?"-":"")+GeomRadical(n,d);
    private static string G11CosReviewSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        long a=p["a"],b=p["b"],u=a+1,v=2*b+1;int m=p["m"],t=p["t"],h=(int)a-10,k=(int)b-10;
        long x=G11CrX((int)a,m),y=G11CrY((int)b,m),r=x*x+y*y;
        return G11CrName(f) switch{
            "review_positive_integer_sum"=>(b*(b+1)/2).ToString(CultureInfo.InvariantCulture),
            "review_log_change_base"=>$"{b+21},{a}",
            "review_two_denominator_equation"=>u*2<v?$"{u},{GeomRatio(v,2)}":$"{GeomRatio(v,2)},{u}",
            "review_signed_coordinate_ratios"=>string.Join(",",new[]{G11CrSignedRoot(y*y,r,y),G11CrSignedRoot(x*x,r,x),G11CrSignedRoot(y*y,x*x,x*y),G11CrSignedRoot(r,y*y,y),G11CrSignedRoot(r,x*x,x),G11CrSignedRoot(x*x,y*y,x*y)}),
            "review_five_number_summary"=>string.Join(",",new[]{a.ToString(CultureInfo.InvariantCulture),GeomRatio(2*a+3*b,2),(a+4*b).ToString(CultureInfo.InvariantCulture),GeomRatio(2*a+14*b,2),(a+11*b).ToString(CultureInfo.InvariantCulture)}),
            "review_revenue_price"=>(20+2*a).ToString(CultureInfo.InvariantCulture),
            _=>(m%3) switch{0=>$"{h},{k},{t}",1=>$"{h},{k},9,4",_=>$"{h},{k}"}};
    }
    private static bool G11CrMatchSigned(string raw,long n,long d,long sign)
    {
        string z=CNLogNorm(raw);bool neg=z.StartsWith("-",StringComparison.Ordinal);if(neg)z=z[1..];else if(z.StartsWith("+",StringComparison.Ordinal))z=z[1..];
        return neg==(sign<0)&&GeomExactPositiveRoot(z,n,d);
    }
    private static bool G11CosReviewVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        long a=p["a"],b=p["b"],u=a+1,v=2*b+1;int m=p["m"],t=p["t"],h=(int)a-10,k=(int)b-10;var z=G11RtSlots(raw);
        bool M(long n,long d,string s)=>UaeG10TrigScalar.Matches(n,d,s);
        switch(G11CrName(f)){
            case "review_positive_integer_sum":long total=0;for(long c=1;a*c<a*b+1;c++)total+=c;return M(total,1,raw);
            case "review_log_change_base":return z.Length==2&&M(b+21,1,z[0])&&M(a,1,z[1]);
            case "review_two_denominator_equation":
                if(z.Length!=2||!LogPropParse(z[0],out long n1,out long d1)||!LogPropParse(z[1],out long n2,out long d2)||d1<=0||d2<=0)return false;
                bool Eq(long n,long d)=>n!=0&&n!=d&&(BigInteger)a*(v-2)*n*d+2*(BigInteger)n*(n-d)==(BigInteger)u*v*(n-d)*d;
                return (BigInteger)n1*d2<(BigInteger)n2*d1&&Eq(n1,d1)&&Eq(n2,d2);
            case "review_signed_coordinate_ratios":
                long x=G11CrX((int)a,m),y=G11CrY((int)b,m),r=x*x+y*y;
                return z.Length==6&&G11CrMatchSigned(z[0],y*y,r,y)&&G11CrMatchSigned(z[1],x*x,r,x)&&G11CrMatchSigned(z[2],y*y,x*x,x*y)&&G11CrMatchSigned(z[3],r,y*y,y)&&G11CrMatchSigned(z[4],r,x*x,x)&&G11CrMatchSigned(z[5],x*x,y*y,x*y);
            case "review_five_number_summary":
                var data=G11CrData((int)a,(int)b).OrderBy(v=>v).ToArray();
                return z.Length==5&&M(data[0],1,z[0])&&M(data[1]+data[2],2,z[1])&&M(data[4],1,z[2])&&M(data[6]+data[7],2,z[3])&&M(data[8],1,z[4]);
            case "review_revenue_price":
                long price=20+2*a,qty=10+b,more=2+b,rev=price*qty,next=(price-5)*(qty+more);
                if(!LogPropParse(raw,out long N,out long D)||D<=0||(BigInteger)N<=5*(BigInteger)D)return false;
                return ((BigInteger)N-5*D)*((BigInteger)rev*D+more*N)==(BigInteger)next*N*D;
            default:
                return (m%3) switch{0=>z.Length==3&&M(h,1,z[0])&&M(k,1,z[1])&&M(t,1,z[2]),1=>z.Length==4&&M(h,1,z[0])&&M(k,1,z[1])&&M(9,1,z[2])&&M(4,1,z[3]),_=>z.Length==2&&M(h,1,z[0])&&M(k,1,z[1])};
        }
    }

    private const string G11AmPrefix="uae.g11.unified.u09.l01.";
    private static bool G11AmSupports(string? f)=>f is not null&&f.StartsWith(G11AmPrefix,StringComparison.Ordinal)&&f[G11AmPrefix.Length..] is "degree_dms" or "coterminal_pair" or "arc_sector_outputs" or "angular_linear_motion" or "complement_supplement" or "review_normal_manufacturing";
    private static string G11AmName(string f)=>f[G11AmPrefix.Length..];
    private static string G11AmPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],v=15*(b-10),seconds=(a*137+b*36)%3600;
        double dec=t+seconds/3600.0;
        return G11AmName(f) switch{
            "degree_dms"=>m%2==0?$"حوّل {dec.ToString("F8",CultureInfo.InvariantCulture)}° إلى درجات ودقائق وثوان لأقرب ثانية؛ أدخل D,M,S.":$"حوّل {t}° {seconds/60}′ {seconds%60}″ إلى درجات عشرية لأقرب جزء من ألف.",
            "coterminal_pair"=>m%2==0?$"للزاوية {v}°، اكتب قياسًا في (0,360] وقياسًا في [-360,0) يشتركان في ضلع الانتهاء، مفصولين بفاصلة.":$"للزاوية ({v}/180)π rad، اكتب معامل π لزاوية في (0,2π] ولزاوية في [-2π,0)، مفصولين بفاصلة.",
            "arc_sector_outputs"=>m switch{
                0=>$"نصف قطر دائرة {a}، وزاوية القطاع {15*b}°. اكتب معامل π لطول القوس ثم مساحته.",
                1=>$"نصف قطر دائرة {a}، وطول القوس {b%(6*a)+1}. أوجد الزاوية بالراديان بدقة ثم بالدرجات لأقرب جزء من مائة.",
                2=>$"قطاع زاويته ({b}/12)π rad ومساحته {a*b}. أوجد نصف القطر لأقرب جزء من مائة.",
                3=>$"قطاع حلقي نصفا قطريه {a+b} و{a} وزاويته {15*b}°. اكتب معامل π لمساحته.",
                4=>$"متوازي أضلاع ضلعاه {a} و{b} وزاويته {t}°. أوجد المساحة ثم المساحة عند نصف الزاوية ثم ضعفها لأقرب جزء من مائة.",
                _=>$"حوّل {a} راديان إلى درجات لأقرب جزء من مائة."},
            "angular_linear_motion"=>m switch{
                0=>$"عجلة نصف قطرها {a} سم وتدور {b} دورة/دقيقة. اكتب معامل π للسرعة الزاوية ثم معامل π للسرعة الخطية بالسم/دقيقة.",
                1=>$"ω={a}π راديان/ثانية. أوجد معدل الدوران دورة/دقيقة.",
                2=>$"سرعة خطية {a*b} م/دقيقة ومعدل دوران {b} دورة/دقيقة. أوجد نصف القطر لأقرب جزء من مائة.",
                3=>$"عجلة قطرها {a*2} سم وتدور {b} دورة/ثانية. أوجد السرعة الخطية بالكيلومتر/ساعة لأقرب جزء من مائة.",
                4=>$"عقرب دقائق يدور {a}π راديان. أوجد الزمن بالدقائق.",
                _=>$"عجلتان متحدتا المركز نصفا قطريهما {a+b} و{a} سم وتدوران {b} دورة/دقيقة. اكتب معامل π لفرق السرعة الخطية بالسم/دقيقة."},
            "complement_supplement"=>$"زاوية قياسها {t}°. أوجد المتممة ثم المكملة بالدرجات.",
            _=>$"متغير طبيعي بمتوسط {100+a} وانحراف معياري {b}. من {100*t} قطعة، كم تتوقع أكبر من المتوسط، وبين μ−σ وμ+2σ، وأكبر من μ+2σ؟ استخدم Φ(−1)=0.1587 وΦ(2)=0.9772. قرّب العدد لأقرب صحيح؛ افصل القيم بفواصل."};
    }
    private static string G11AmSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        long a=p["a"],b=p["b"],t=p["t"];int m=p["m"],v=15*((int)b-10),u=(v%360+360)%360,sec=(int)((a*137+b*36)%3600);double rad=Math.PI/180;
        string R(double z)=>G11RtRounded(z);string Q(long n,long d)=>UaeG10TrigScalar.Rational(n,d);
        return G11AmName(f) switch{
            "degree_dms"=>m%2==0?$"{t},{sec/60},{sec%60}":Math.Round(t+sec/3600.0,3,MidpointRounding.AwayFromZero).ToString("0.000",CultureInfo.InvariantCulture),
            "coterminal_pair"=>m%2==0?$"{(u==0?360:u)},{u-360}":Q(u==0?360:u,180)+","+Q(u-360,180),
            "arc_sector_outputs"=>m switch{0=>Q(a*b,12)+","+Q(a*a*b,24),1=>Q(b%(6*a)+1,a)+","+R((b%(6*a)+1)/(double)a/rad),2=>R(Math.Sqrt(24*a/Math.PI)),3=>Q(((a+b)*(a+b)-a*a)*b,24),4=>string.Join(",",new[]{a*b*Math.Sin(t*rad),a*b*Math.Sin(t*rad/2),a*b*Math.Sin(2*t*rad)}.Select(R)),_=>R(a/rad)},
            "angular_linear_motion"=>m switch{0=>$"{2*b},{2*a*b}",1=>(30*a).ToString(CultureInfo.InvariantCulture),2=>R(a/(2*Math.PI)),3=>R(2*Math.PI*a*b*.036),4=>(30*a).ToString(CultureInfo.InvariantCulture),_ =>(2*b*b).ToString(CultureInfo.InvariantCulture)},
            "complement_supplement"=>$"{90-t},{180-t}",
            _=>string.Join(",",new[]{50*t,(8185*t+50)/100,(228*t+50)/100})};
    }
    private static bool G11AmVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        long a=p["a"],b=p["b"],t=p["t"];int m=p["m"],v=15*((int)b-10),sec=(int)((a*137+b*36)%3600);
        var z=G11RtSlots(raw);bool M(long n,long d,string s)=>UaeG10TrigScalar.Matches(n,d,s);
        switch(G11AmName(f)){
            case "degree_dms":
                if(m%2==0)return z.Length==3&&M(t,1,z[0])&&M(sec/60,1,z[1])&&M(sec%60,1,z[2]);
                long num=(long)Math.Round((t*3600+sec)*1000d/3600,MidpointRounding.AwayFromZero);return M(num,1000,raw);
            case "coterminal_pair":
                if(z.Length!=2||!LogPropParse(z[0],out long n1,out long d1)||!LogPropParse(z[1],out long n2,out long d2)||d1<=0||d2<=0)return false;
                long scale=m%2==0?1:180;
                return n1>0&&n2<0&&(BigInteger)n1*scale<=360*(BigInteger)d1&&(BigInteger)n2*scale>=-360*(BigInteger)d2&&((BigInteger)n1*scale-v*(BigInteger)d1)%(360*(BigInteger)d1)==0&&((BigInteger)n2*scale-v*(BigInteger)d2)%(360*(BigInteger)d2)==0;
            case "arc_sector_outputs":
                if(m==0)return z.Length==2&&M(a*b,12,z[0])&&M(a*a*b,24,z[1]);
                if(m==1)return z.Length==2&&M(b%(6*a)+1,a,z[0])&&G11RtRoundMatches(z[1],180d*(b%(6*a)+1)/(Math.PI*a));
                if(m==2)return G11RtRoundMatches(raw,Math.Sqrt((a*b)*2/(b*Math.PI/12)));
                if(m==3)return M((2*a*b+b*b)*b,24,raw);
                if(m==4)return z.Length==3&&G11RtRoundMatches(z[0],a*b*Math.Sin(t*Math.PI/180))&&G11RtRoundMatches(z[1],a*b*Math.Sin(t*Math.PI/360))&&G11RtRoundMatches(z[2],a*b*Math.Sin(t*Math.PI/90));
                return G11RtRoundMatches(raw,180d*a/Math.PI);
            case "angular_linear_motion":
                if(m==0)return z.Length==2&&M(2*b,1,z[0])&&M(2*a*b,1,z[1]);
                if(m==1||m==4)return M(30*a,1,raw);
                if(m==2)return G11RtRoundMatches(raw,a*b/(2*Math.PI*b));
                if(m==3)return G11RtRoundMatches(raw,(2*a*Math.PI)*b*3600/100000);
                return M(2*b*b,1,raw);
            case "complement_supplement":return z.Length==2&&M(90-t,1,z[0])&&M(180-t,1,z[1]);
            default:return z.Length==3&&M(50*t,1,z[0])&&M((8185*t+50)/100,1,z[1])&&M((228*t+50)/100,1,z[2]);
        }
    }

    private static bool G11AmMoreSupports(string? f)=>f is not null&&f.StartsWith(G11AmPrefix,StringComparison.Ordinal)&&G11AmName(f) is "quadrant_axes" or "radian_complement_supplement" or "compound_arc_sector" or "clock_and_motion_context" or "review_cancel_quadratic_linear" or "review_growth_cost" or "review_reciprocal_trig" or "review_exponential_rate" or "vertical_line";
    private static string G11AmMorePrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];
        return G11AmName(f) switch{
            "quadrant_axes"=>m%2==0?$"أوجد معاملي π لطرفي المجال المفتوح للربع {a%4+1} في دورة واحدة.":$"اكتب معاملات π للزوايا الربعية الأربع ابتداءً من المحور السيني الموجب بالترتيب.",
            "radian_complement_supplement"=>$"زاوية قياسها ({(m-1)*a}/60)π. أدخل معامل π للمتممة ثم المكملة؛ اكتب N عندما لا توجد زاوية غير سالبة تحقق المطلوب (أو عندما يكون القياس الأصلي سالبًا).",
            "compound_arc_sector"=>m switch{
                0=>$"عجلة تدور {360*b+180}°. نصفا قطري مساري مقعدين {a} و{a+b}. أدخل معامل π لمسافة الأول ثم فرق المسافتين.",
                1=>$"لوحة دائرية قطرها {2*a} مقسمة إلى {b+4} قطاعات متساوية. أوجد معامل π لمساحة القطاع الواحد.",
                2=>$"مضمار نصف دائري، نصف قطر الحد الداخلي للحارة الأولى {a} وعرض الحارة {b}/10. أدخل معامل π لطول الحد الخارجي للحارة الرابعة ثم فرق الحدين الداخليين للحارتين السابعة والثالثة.",
                3=>$"بكرة ترفع خيطًا دون انزلاق؛ نصف قطرها {a} بوصة وتدور {180*b}°. أوجد الارتفاع بالقدم لأقرب جزء من مائة.",
                4=>$"قطاعان منفصلان داخل دائرة نصف قطرها {a} وزاويتاهما {t}° و{b}°. أدخل معامل π لمجموع المساحتين.",
                _=>$"قطاعان بزاوية مركزية واحدة ونصفي قطر {a} و{2*a}. مساحة الأكبر {4*b}. أوجد مساحة الأصغر ثم معامل تغير المحيط والمساحة عند مضاعفة نصف القطر."},
            "clock_and_motion_context"=>m switch{
                0=>$"قطران لقرصين بالسنتيمتر {a} و{b}، ومعدلا دوران {t} و{2*t} دورة/ثانية. أدخل معاملات π للسرعتين الزاويتين ثم الخطيتين ثم نسبة الخطية الثانية للأولى.",
                1=>$"إطار قطره {a*4} سم يدور من {10*b} إلى {20*b} دورة/دقيقة. أدخل معاملي π للسرعتين الزاويتين ثم السرعتين الخطيتين بالكيلومتر/ساعة لأقرب جزء من مائة.",
                2=>$"أطوال عقارب الساعات والدقائق والثواني {a} و{a+1} و{a+2} سم. أدخل معاملات π للسرعات الزاوية بالراديان/ساعة ثم معاملات π للسرعات الخطية بالسم/ساعة.",
                3=>$"عداد سرعة خطي؛ فرق السرعتين {a} ميل/ساعة يقابله {b}°. أوجد زيادة السرعة عند تغير الزاوية {t}° بدقة.",
                4=>$"ساعة شمسية تدور 15°/ساعة؛ بعد {a} ساعات أوجد معامل π لزاوية الدوران ثم معامل π لطول قوس نقطة تبعد {b} سم عن المحور.",
                _=>$"عجلة تدور {b} دورة/دقيقة. أوجد معامل π لدورانها في ثانية ثم معامل π لفرق المسافة بين مقعدين فرق نصفي قطريهما {a} سم."},
            "review_cancel_quadratic_linear"=>$"حل (x+{a})(x+{b})−(x−{a})(x−{b})={t}. أدخل x بدقة.",
            "review_growth_cost"=>$"سعر سلعة {10*a} درهم ويزداد بنسبة {b}% سنويًا. أوجد السعر بعد {m+1} سنوات لأقرب فلس.",
            "review_reciprocal_trig"=>$"إذا cot θ={a}/{b}، أوجد tan θ بدقة.",
            "vertical_line"=>$"مستقيم يصنع π/2 مع محور x ويمر بالنقطة ({a},{b}). معادلته x=c؛ أدخل c.",
            _=>$"قيم رصيد حساب عند t=0,1,2,3 هي {string.Join(",",Enumerable.Range(0,4).Select(k=>(100*a*Math.Pow(1+b/100d,k)).ToString("F6",CultureInfo.InvariantCulture)))}. قدر نموذج A·B^t ثم A·e^(kt). أدخل A وB وk ونسبة النمو السنوي المئوية؛ قرّب A وB والنسبة لأقرب جزء من مائة وk لأقرب جزء من عشرة آلاف."};
    }
    private static string G11AmMoreSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        long a=p["a"],b=p["b"],t=p["t"];int m=p["m"];
        string Q(long n,long d)=>UaeG10TrigScalar.Rational(n,d);
        string R(double v)=>G11RtRounded(v);
        long q=(m-1)*a;
        return G11AmName(f) switch{
            "quadrant_axes"=>m%2==0?Q(a%4,2)+","+Q(a%4+1,2):"0,1/2,1,3/2",
            "radian_complement_supplement"=>(q<0||q>30?"N":Q(30-q,60))+","+(q<0||q>60?"N":Q(60-q,60)),
            "compound_arc_sector"=>m switch{0=>$"{a*(2*b+1)},{b*(2*b+1)}",1=>Q(a*a,b+4),2=>Q(10*a+4*b,10)+","+Q(4*b,10),3=>R(a*b*Math.PI/12),4=>Q(a*a*(t+b),360),_=>$"{b},2,4"},
            "clock_and_motion_context"=>m switch{0=>$"{2*t},{4*t},{a*t},{2*b*t},"+Q(2*b,a),1=>$"{20*b},{40*b},"+R(4*a*10*b*Math.PI*.0006)+","+R(4*a*20*b*Math.PI*.0006),2=>"1/6,2,120,"+Q(a,6)+$",{2*(a+1)},{120*(a+2)}",3=>Q(a*t,b),4=>Q(a,12)+","+Q(a*b,12),_=>Q(b,30)+","+Q(a*b,30)},
            "review_cancel_quadratic_linear"=>Q(t,2*(a+b)),
            "review_growth_cost"=>R(10*a*Math.Pow(1+b/100d,m+1)),
            "review_reciprocal_trig"=>Q(b,a),
            "vertical_line"=>a.ToString(CultureInfo.InvariantCulture),
            _=>R(100*a)+","+R(1+b/100d)+","+Math.Log(1+b/100d).ToString("F4",CultureInfo.InvariantCulture)+","+R(b)};
    }
    private static bool G11AmMoreVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        long a=p["a"],b=p["b"],t=p["t"];int m=p["m"];var z=G11RtSlots(raw);
        bool E(int i,long n,long d=1)=>i<z.Length&&UaeG10TrigScalar.Matches(n,d,z[i]);
        bool R(int i,double v)=>i<z.Length&&G11RtRoundMatches(z[i],v);
        bool N(int i)=>i<z.Length&&z[i].Trim().Equals("N",StringComparison.OrdinalIgnoreCase);
        long q=(m-1)*a;
        return G11AmName(f) switch{
            "quadrant_axes"=>m%2==0?z.Length==2&&E(0,a%4,2)&&E(1,a%4+1,2):z.Length==4&&E(0,0)&&E(1,1,2)&&E(2,1)&&E(3,3,2),
            "radian_complement_supplement"=>z.Length==2&&(q<0||q>30?N(0):E(0,30-q,60))&&(q<0||q>60?N(1):E(1,60-q,60)),
            "compound_arc_sector"=>m switch{0=>z.Length==2&&E(0,a*(360*b+180),180)&&E(1,b*(360*b+180),180),1=>z.Length==1&&E(0,a*a,b+4),2=>z.Length==2&&E(0,10*a+4*b,10)&&E(1,4*b,10),3=>z.Length==1&&R(0,a/12d*b*Math.PI),4=>z.Length==1&&E(0,a*a*t+a*a*b,360),_=>z.Length==3&&E(0,4*b,4)&&E(1,2)&&E(2,4)},
            "clock_and_motion_context"=>m switch{0=>z.Length==5&&E(0,2*t)&&E(1,4*t)&&E(2,a*t)&&E(3,2*b*t)&&E(4,2*b,a),1=>z.Length==4&&E(0,20*b)&&E(1,40*b)&&R(2,4*a*Math.PI*10*b*60/100000)&&R(3,4*a*Math.PI*20*b*60/100000),2=>z.Length==6&&E(0,1,6)&&E(1,2)&&E(2,120)&&E(3,a,6)&&E(4,2*(a+1))&&E(5,120*(a+2)),3=>z.Length==1&&E(0,a*t,b),4=>z.Length==2&&E(0,a*15,180)&&E(1,a*b*15,180),_=>z.Length==2&&E(0,2*b,60)&&E(1,2*a*b,60)},
            "review_cancel_quadratic_linear"=>z.Length==1&&E(0,t,2*(a+b)),
            "review_growth_cost"=>z.Length==1&&R(0,10*a*Enumerable.Repeat(1+b/100d,m+1).Aggregate(1d,(x,y)=>x*y)),
            "review_reciprocal_trig"=>z.Length==1&&E(0,b,a),
            "vertical_line"=>z.Length==1&&E(0,a),
            _=>z.Length==4&&R(0,100*a)&&R(1,1+b/100d)&&double.TryParse(z[2],NumberStyles.Float,CultureInfo.InvariantCulture,out double k)&&Math.Abs(k-Math.Round(Math.Log(1+b/100d),4))<1e-8&&R(3,b)};
    }

    private static bool G11AmFinalSupports(string? f)=>f is not null&&f.StartsWith(G11AmPrefix,StringComparison.Ordinal)&&G11AmName(f) is "arc_sector_composite" or "motion_time_composite" or "angle_turn_outputs";
    private static string G11AmFinalPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];
        return G11AmName(f) switch{
          "arc_sector_composite"=>m switch{
            0=>$"دائرتان متحدتا المركز نصفا قطريهما {a} و{a+b}. قطاع داخلي زاويته 90° وقطاع حلقي منفصل زاويته {t}°. أوجد معامل π للمساحة الكلية.",
            1=>$"دائرتان متحدتا المركز. القوس الخارجي طوله ({a+b})π والزاوية المركزية π وفرق نصفي القطر {b}. أوجد معامل π للقوس الداخلي.",
            2=>$"مرش ماء يصل إلى مسافة {a} م ويدور دورة كاملة. أوجد معامل π لمساحة الدائرة.",
            3=>$"مدينتان على خط طول واحد فرق عرضهما {t}°، ونصف قطر الأرض {6300+a} كم. أوجد المسافة السطحية لأقرب جزء من مائة كم.",
            4=>$"قطاع حلقي نصفا قطريه {a} و{a+b} وزاويته {t}°. أوجد معامل π للمساحة.",
            _=>$"قطاعان في دائرة نصف قطرها {a} زاويتاهما {t}° و{b}°. أوجد معامل π لمجموع المساحتين."},
          "motion_time_composite"=>m switch{
            0=>$"عقرب ثوان طوله {a} سم. قطع طرفه خلال دقيقة مسافة 2π×{a+b} سم بدل المسافة الصحيحة. أوجد عدد الدقائق التي تسبق بها الساعة خلال يوم بدقة.",
            1=>$"ثلاث بكرات: أنصاف أقطارها {a}، {a+1}، {a+2} سم، ومعدلات دورانها {b}، {b}، {b+1} دورة/دقيقة. اختر رقم الأسرع ثم معامل π لسرعتها بالسم/دقيقة.",
            2=>$"عداد خطي؛ فرق سرعة {a} ميل/ساعة يقابله {b}°. أوجد الزيادة لكل درجة ثم الزيادة عند {t}° بدقة.",
            3=>$"ثلاث عجلات تدور {b} دورة/ث، وأنصاف أقطارها {a}، {a+1}، {a+2} سم. أوجد معاملات π للسرعات الخطية بالسم/ث.",
            4=>$"عجلة مشاهدة قطرها {2*a} م تكمل دورة في {b} دقائق. أوجد زاوية دورانها بالدرجات في دقيقة، ثم معامل π للمسافة في دقيقتين، ثم زمن قطع مسافة {a}π م بالدقائق.",
            _=>$"ساعة شمسية تدور 15°/ساعة. أوجد زمن دوران π/2 بالساعات، ثم معامل π لدورانها بعد {a} ساعات، ثم معامل π للقوس إذا كان نصف القطر {b} سم."},
          _=>m switch{
            0=>$"عجلة لها {a+4} خانات متساوية. أوجد أقل زاوية دوران بعد دورة كاملة واحدة للوصول إلى الخانة التالية، بالدرجات ثم معامل π.",
            1=>$"زاوية سالبة −{t}°. أي من 360−{t} (اختيار 1) أو {t}−360 (اختيار 2) مشترك معها في ضلع الانتهاء؟",
            _=>$"عبّر عن {a}/{a+b} دورة بالدرجات ثم معامل π بالراديان."}};
    }
    private static string G11AmFinalSolve(string f,IReadOnlyDictionary<string,int> p)
    {
      long a=p["a"],b=p["b"],t=p["t"];int m=p["m"];
      string Q(long n,long d)=>UaeG10TrigScalar.Rational(n,d);
      return G11AmName(f) switch{
        "arc_sector_composite"=>m switch{0=>Q(90*a*a+t*((a+b)*(a+b)-a*a),360),1=>a.ToString(CultureInfo.InvariantCulture),2=>(a*a).ToString(CultureInfo.InvariantCulture),3=>G11RtRounded((6300+a)*t*Math.PI/180),4=>Q(((a+b)*(a+b)-a*a)*t,360),_=>Q(a*a*(t+b),360)},
        "motion_time_composite"=>m switch{0=>Q(1440*b,a),1=>$"3,{2*(a+2)*(b+1)}",2=>Q(a,b)+","+Q(a*t,b),3=>$"{2*a*b},{2*(a+1)*b},{2*(a+2)*b}",4=>Q(360,b)+","+Q(4*a,b)+","+Q(b,2),_=>"6,"+Q(a,12)+","+Q(a*b,12)},
        _=>m switch{0=>Q(360*(a+5),a+4)+","+Q(2*(a+5),a+4),1=>"1",_=>Q(360*a,a+b)+","+Q(2*a,a+b)}};
    }
    private static bool G11AmFinalVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
      long a=p["a"],b=p["b"],t=p["t"];int m=p["m"];var z=G11RtSlots(raw);
      bool E(int i,long n,long d=1)=>i<z.Length&&UaeG10TrigScalar.Matches(n,d,z[i]);
      return G11AmName(f) switch{
        "arc_sector_composite"=>z.Length==1&&(m switch{0=>E(0,90*a*a+t*(2*a*b+b*b),360),1=>E(0,(a+b)-b),2=>E(0,a*a),3=>G11RtRoundMatches(z[0],(6300+a)*Math.PI*t/180d),4=>E(0,(2*a*b+b*b)*t,360),_=>E(0,a*a*t+a*a*b,360)}),
        "motion_time_composite"=>m switch{0=>z.Length==1&&E(0,1440*((a+b)-a),a),1=>z.Length==2&&E(0,3)&&E(1,2*(a+2)*(b+1)),2=>z.Length==2&&E(0,a,b)&&E(1,a*t,b),3=>z.Length==3&&E(0,2*a*b)&&E(1,2*(a+1)*b)&&E(2,2*(a+2)*b),4=>z.Length==3&&E(0,360,b)&&E(1,4*a,b)&&E(2,a*b,2*a),_=>z.Length==3&&E(0,90,15)&&E(1,15*a,180)&&E(2,15*a*b,180)},
        _=>m switch{0=>z.Length==2&&E(0,360*(a+4)+360,a+4)&&E(1,2*(a+4)+2,a+4),1=>z.Length==1&&E(0,1),_=>z.Length==2&&E(0,360*a,a+b)&&E(1,2*a,a+b)}};
    }

    private const string G11GtPrefix="uae.g11.unified.u09.l02.";
    private static bool G11GtSupports(string? f)=>f is not null&&f.StartsWith(G11GtPrefix,StringComparison.Ordinal)&&f[G11GtPrefix.Length..] is "axis_six_ratios" or "given_ratio_signed_five" or "exact_general_special_ratio" or "radius_angle_coordinates" or "cofunction_angle" or "parity_reciprocal" or "trig_context_outputs" or "reciprocal_periods" or "review_complex_square" or "review_log_integer";
    private static string G11GtName(string f)=>f[G11GtPrefix.Length..];
    private static readonly int[] G11GtAngles=[0,30,45,60,90,120,135,150,180,210,225,240,270,300,315,330];
    private static (long X,long Y,long R) G11GtPoint(int a,int b,int m)=>(m%2==0?a:-a,m%3==0?-b:b,a*a+b*b);
    private static (long N,long D,long S)[] G11GtSquares(long x,long y,long r)=>[(y*y,r,y),(x*x,r,x),(y*y,x*x,x*y),(r,y*y,y),(r,x*x,x),(x*x,y*y,x*y)];
    private static (long N,long D,long S)[] G11GtSpecial(int t)
    {
        int u=(t%360+360)%360,alpha=Math.Min(u%180,180-u%180);long s=alpha switch{0=>0,30=>1,45=>2,60=>3,_=>4},c=4-s;
        long sy=u<=180?1:-1,sx=u<=90||u>=270?1:-1;
        return [(s,4,sy),(c,4,sx),(s,c,sx*sy),(4,s,sy),(4,c,sx),(c,s,sx*sy)];
    }
    private static string G11GtRender((long N,long D,long S) q)=>q.D==0?"N":q.N==0?"0":G11CrSignedRoot(q.N,q.D,q.S);
    private static bool G11GtMatch(string raw,(long N,long D,long S) q)=>q.D==0?raw.Trim().Equals("N",StringComparison.OrdinalIgnoreCase):q.N==0?UaeG10TrigScalar.Matches(0,1,raw):G11CrMatchSigned(raw,q.N,q.D,q.S);
    private static string G11GtPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],u=G11GtAngles[(a+b+t)%16],ang=u+360*(m-2);
        var q=G11GtPoint(a,b,m);var ratios=G11GtSquares(q.X,q.Y,q.R);
        return G11GtName(f) switch{
          "review_complex_square"=>$"بسّط ({-a}+{b}i)². أدخل الجزء الحقيقي ثم معامل i.",
          "review_log_integer"=>$"أوجد log بالأساس {2+a%5} للعدد {(m%2==0?((int)Math.Pow(2+a%5,1+m/2)).ToString(CultureInfo.InvariantCulture):"1/"+((int)Math.Pow(2+a%5,1+m/2)).ToString(CultureInfo.InvariantCulture))}.",
          "axis_six_ratios"=>$"ضلع انتهاء θ يمر بالنقطة ({(m%2==0?(m%4==0?a:-a):0)},{(m%2==1?(m%4==1?b:-b):0)}). أدخل sin,cos,tan,csc,sec,cot بالترتيب، N لغير المعرّفة.",
          "given_ratio_signed_five"=>$"إذا {G11RtNames[m]} θ={G11GtRender(ratios[m])} {(a%2==0?$"وsinθ{(q.Y>0?">":"<")}0 وcosθ{(q.X>0?">":"<")}0":$"والربع {(q.X>0?(q.Y>0?1:4):(q.Y>0?2:3))}")}، أدخل النسب الخمس الأخرى بالترتيب sin,cos,tan,csc,sec,cot مع حذف المعطاة.",
          "exact_general_special_ratio"=>$"أوجد {G11RtNames[m]} θ بدقة، حيث θ={(a%2==0?ang+"°":"("+GeomRatio(ang,180)+")π rad")}. أدخل N إن لم تكن معرّفة.",
          "radius_angle_coordinates"=>$"دائرة مركزها الأصل ونصف قطرها {a}، أوجد x ثم y للنقطة عند θ={u}° بدقة.",
          "cofunction_angle"=>m==2?"أكمل tan45°=sin α حيث 0≤α≤90°. أدخل α.":$"أكمل {G11RtNames[m]}({t}°) باستعمال الدالة المتممة {(m==0?"cos":m==1?"sin":m==2?"cot":m==3?"sec":m==4?"csc":"tan")}(α)، حيث α=90°−θ. أدخل α.",
          "parity_reciprocal"=>m<3?$"إذا {G11RtNames[m]}(−θ)={G11GtRender(G11GtSquares(q.X,-q.Y,q.R)[m])}، أوجد {G11RtNames[m]} θ ثم {G11RtNames[m+3]} θ بدقة.":$"إذا {G11RtNames[m]} θ={G11GtRender(ratios[m])}، أوجد {G11RtNames[m-3]} θ ثم {G11RtNames[m-3]}(−θ) بدقة.",
          "trig_context_outputs"=>m switch{
            0=>$"محور ارتفاعه {a+b} م وذراع طوله {a} م عند زاوية {u}°. أوجد الارتفاع لأقرب جزء من مائة.",
            1=>$"قطعة طولها {a} م تميل بزاوية {t+90}° من الأفقي. أوجد المسافة الأفقية الموجبة لأقرب جزء من مائة.",
            2=>$"في نموذج x=v cosθ·t، v={a}، θ={t}°، الزمن {b}. أوجد x لأقرب جزء من مائة.",
            3=>$"دالة دورية h(t)={a+b}+{a}sin(2πt/{b}). أوجد القيمة العظمى ثم الصغرى ثم زمن أول عظمى بعد الصفر بدقة.",
            4=>$"نموذج R=v²sin(2θ)/9.8، v={a} وθ={t}°. أوجد R لأقرب جزء من مائة.",
            _=>$"رشاش مداه {a} م وحداه عند {t}° و{180-t}°. أوجد العرض الأفقي لأقرب جزء من مائة."},
          _=>$"أدخل معامل π للدورة الأساسية لـ {G11RtNames[m]} θ ثم للدالة {G11RtNames[m]}({b}θ)."};
    }
    private static string G11GtSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],u=G11GtAngles[(a+b+t)%16];var q=G11GtPoint(a,b,m);var v=G11GtSquares(q.X,q.Y,q.R);var sp=G11GtSpecial(u);double rad=Math.PI/180;
        string Q(long n,long d)=>UaeG10TrigScalar.Rational(n,d);int k=m is 2 or 5?1:2;
        return G11GtName(f) switch{
          "review_complex_square"=>$"{a*a-b*b},{-2*a*b}",
          "review_log_integer"=>((m%2==0?1:-1)*(1+m/2)).ToString(CultureInfo.InvariantCulture),
          "axis_six_ratios"=>string.Join(",",G11GtSpecial((m%4)*90).Select(G11GtRender)),
          "given_ratio_signed_five"=>string.Join(",",v.Where((_,i)=>i!=m).Select(G11GtRender)),
          "exact_general_special_ratio"=>G11GtRender(sp[m]),
          "radius_angle_coordinates"=>G11GtRender((a*a*sp[1].N,sp[1].D,sp[1].S))+","+G11GtRender((a*a*sp[0].N,sp[0].D,sp[0].S)),
          "cofunction_angle"=>(m==2?90:90-t).ToString(CultureInfo.InvariantCulture),
          "parity_reciprocal"=>m<3?G11GtRender(v[m])+","+G11GtRender(v[m+3]):G11GtRender(v[m-3])+","+G11GtRender(G11GtSquares(q.X,-q.Y,q.R)[m-3]),
          "trig_context_outputs"=>m switch{0=>G11RtRounded(a+b+a*Math.Sin(u*rad)),1=>G11RtRounded(Math.Abs(a*Math.Cos((t+90)*rad))),2=>G11RtRounded(a*b*Math.Cos(t*rad)),3=>$"{2*a+b},{b},"+Q(b,4),4=>G11RtRounded(a*a*Math.Sin(2*t*rad)/9.8),_=>G11RtRounded(2*a*Math.Cos(t*rad))},
          _=>Q(k,1)+","+Q(k,b)};
    }
    private static bool G11GtVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],u=G11GtAngles[(a+b+t)%16];var q=G11GtPoint(a,b,m);var v=G11GtSquares(q.X,q.Y,q.R);var sp=G11GtSpecial(u);var z=G11RtSlots(raw);
        bool E(int i,long n,long d=1)=>i<z.Length&&UaeG10TrigScalar.Matches(n,d,z[i]);int k=m is 2 or 5?1:2;
        switch(G11GtName(f)){
          case "review_complex_square":return z.Length==2&&E(0,a*a-b*b)&&E(1,-2*a*b);
          case "review_log_integer":return z.Length==1&&E(0,(m%2==0?1:-1)*(1+m/2));
          case "axis_six_ratios":var ax=G11GtSpecial((m%4)*90);return z.Length==6&&z.Select((s,i)=>G11GtMatch(s,ax[i])).All(x=>x);
          case "given_ratio_signed_five":var five=v.Where((_,i)=>i!=m).ToArray();return z.Length==5&&z.Select((s,i)=>G11GtMatch(s,five[i])).All(x=>x);
          case "exact_general_special_ratio":return z.Length==1&&G11GtMatch(raw,sp[m]);
          case "radius_angle_coordinates":return z.Length==2&&G11GtMatch(z[0],(a*a*sp[1].N,sp[1].D,sp[1].S))&&G11GtMatch(z[1],(a*a*sp[0].N,sp[0].D,sp[0].S));
          case "cofunction_angle":return z.Length==1&&E(0,m==2?90:90-t);
          case "parity_reciprocal":return z.Length==2&&(m<3?G11GtMatch(z[0],v[m])&&G11GtMatch(z[1],v[m+3]):G11GtMatch(z[0],v[m-3])&&G11GtMatch(z[1],(v[m-3].N,v[m-3].D,m==4?v[m-3].S:-v[m-3].S)));
          case "trig_context_outputs":
            if(m==3)return z.Length==3&&E(0,2*a+b)&&E(1,b)&&E(2,b,4);
            return z.Length==1&&G11RtRoundMatches(raw,m switch{0=>a+b+a*Math.Sin(u*Math.PI/180),1=>a*Math.Sin(t*Math.PI/180),2=>a*b*Math.Sin((90-t)*Math.PI/180),4=>a*a*2*Math.Sin(t*Math.PI/180)*Math.Cos(t*Math.PI/180)/9.8,_=>a*(Math.Cos(t*Math.PI/180)-Math.Cos((180-t)*Math.PI/180))});
          default:return z.Length==2&&E(0,k)&&E(1,k,b);
        }
    }

    private static bool G11GtMoreSupports(string? f)=>f is not null&&f.StartsWith(G11GtPrefix,StringComparison.Ordinal)&&G11GtName(f) is "projectile_model_inverse" or "periodic_model_table" or "review_sum_difference_product" or "review_nested_midpoint" or "review_fraction_operations" or "review_arithmetic_sum_formula" or "review_circle_diameter" or "review_rational_sum_domain" or "review_exponential_precision" or "review_affine_proportion" or "trig_indirect_context" or "line_through_origin_ratios" or "parameter_periodic_set" or "review_tangent_angle_ratio";
    private static string G11GtMorePrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];
        double g=m%2==0?9.8:32;
        string round=" لأقرب جزء من مائة، مفصولة بفواصل.";
        return G11GtName(f) switch{
          "projectile_model_inverse"=>$"في نموذج رياضي R=v²sin(2θ)/{g.ToString(CultureInfo.InvariantCulture)}. أوجد R عند v={a+10} وθ={t}°، ثم v عندما R={b} وθ={t}°، ثم الزاوية الحادة الأصغر عندما v={a+b+30} وR={b}"+round,
          "periodic_model_table"=>m switch{
            0=>$"h(s)={a}cos(2πs/{t}). أوجد h عند الأزمنة 0، T/4، T/2، 3T/4، T، 5T/4، حيث T={t}.",
            1=>$"نموذج موسمي h(s)={a+b}+{a}sin(2π(s−T/4)/T)، حيث T={t}. أوجد h عند 0، T/4، T/2، 3T/4.",
            2 or 3=>$"h(t)={a+b}+{a}sin(2π(t−{t})/{4*t}). أوجد القيمة العظمى، الصغرى، أول زمن للعظمى بعد الصفر، وأول زمن للصغرى بعد الصفر.",
            _=>$"عند θ={G11GtAngles[(a+b+t)%16]}°، أوجد sinθ، sin2θ، sin4θ لأقرب جزء من مائة، ثم معاملات π للدورات الأساسية الثلاث بالترتيب."},
          "review_sum_difference_product"=>$"مجموع عددين {2*a+b} والفرق بينهما {b}. أوجد حاصل ضربهما.",
          "review_nested_midpoint"=>$"D منتصف BC وE منتصف BD وA منتصف DC. إذا AE={a}، أوجد BC.",
          "review_fraction_operations"=>$"أي أصغر: 1+1/{a} (1)، 1−1/{a} (2)، 1×1/{a} (3)، 1÷(1/{a}) (4)، 1/{a}−1 (5)؟ أدخل رقم الاختيار.",
          "review_arithmetic_sum_formula"=>$"متتالية حسابية حدها الأول {a} وفرقها {2*b}. اكتب مجموع أول n حدًا بالصورة Un²+Vn؛ أدخل U ثم V.",
          "review_circle_diameter"=>$"نهايتا قطر دائرة ({a},{b}) و({-a},{b+2*t}). اكتب المعادلة (x−H)²+(y−K)²=S؛ أدخل H,K,S.",
          "review_rational_sum_domain"=>G11GtRationalPrompt(a,b,t,m),
          "review_exponential_precision"=>$"حل {a}^(x+{m})={b+21} لأقرب جزء من عشرة آلاف.",
          "trig_indirect_context"=>(m%4) switch{0=>$"قطعة طولها {a} م تصنع زاوية {90+t}° من الأفقي الموجب. أوجد زاوية المرجع ثم البعد الأفقي الموجب لأقرب جزء من مائة.",1=>$"هدف ارتفاعه {a} م ومسار إليه يصنع زاوية {180-t}° من الأفقي الموجب. أوجد زاوية المرجع ثم البعد الأفقي لأقرب جزء من مائة.",2=>$"مدى رشاش {a} م وزاويته {90+t}°. أوجد المسافة الأفقية إلى يساره لأقرب جزء من مائة.",_=>$"عجلة نصف قطرها {a} م وأدنى نقطة ترتفع {b} م. تبدأ من أدنى نقطة وتدور {180+t}° عكس عقارب الساعة. أوجد الارتفاع النهائي لأقرب جزء من مائة."},
          "line_through_origin_ratios"=>G11GtLinePrompt(a,b,m),
          "parameter_periodic_set"=>m%2==0?$"حل cos(n+({t}/180)π)=0 لكل n حقيقي. اكتب n=(U+Vk)π، k∈ℤ؛ 0≤U<V. أدخل U,V.":$"حدد متى تكون csc(n−({t}/180)π) غير معرّفة. اكتب n=(U+Vk)π، k∈ℤ؛ 0≤U<V. أدخل U,V.",
          "review_tangent_angle_ratio"=>$"مماسان من نقطة خارجية يصنعان زاوية x°، والزاوية المركزية الصغرى بين نقطتي التماس تساوي {m+2}x°. أوجد x بدقة.",
          _=>m<=1?$"حل (x+{a})/{b}=(x+{t})/{b+1} بدقة.":m<=3?$"حل (x+{a})/(x−{b})=({b+1})/{b} بدقة.":$"حل {a}/(x+{b})={2*a}/(x+{b+t}) بدقة."};
    }
    private static string G11GtMoreSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        long a=p["a"],b=p["b"],t=p["t"];int m=p["m"];
        double g=m%2==0?9.8:32,rad=Math.PI/180,si=Math.Sin(2*t*rad);
        string R(double v)=>G11RtRounded(v);string Q(long n,long d)=>UaeG10TrigScalar.Rational(n,d);
        return G11GtName(f) switch{
          "projectile_model_inverse"=>string.Join(",",new[]{(a+10)*(a+10)*si/g,Math.Sqrt(b*g/si),Math.Asin(b*g/((a+b+30)*(a+b+30)))/rad/2}.Select(R)),
          "periodic_model_table"=>m switch{0=>$"{a},0,{-a},0,{a},0",1=>$"{b},{a+b},{2*a+b},{a+b}",2 or 3=>$"{2*a+b},{b},{2*t},{4*t}",_=>string.Join(",",new[]{1,2,4}.Select(k=>R(Math.Sin(k*G11GtAngles[(int)((a+b+t)%16)]*rad))))+",2,1,1/2"},
          "review_sum_difference_product"=>(a*(a+b)).ToString(CultureInfo.InvariantCulture),
          "review_nested_midpoint"=>(2*a).ToString(CultureInfo.InvariantCulture),
          "review_fraction_operations"=>"5",
          "review_arithmetic_sum_formula"=>$"{b},{a-b}",
          "review_circle_diameter"=>$"0,{b+t},{a*a+t*t}",
          "review_rational_sum_domain"=>G11GtRationalSolve(a,b,t,m),
          "review_exponential_precision"=>(Math.Log(b+21,a)-m).ToString("F4",CultureInfo.InvariantCulture),
          "trig_indirect_context"=>(m%4) switch{0=>$"{90-t},"+R(a*Math.Sin(t*rad)),1=>$"{t},"+R(a/Math.Tan(t*rad)),2=>R(a*Math.Sin(t*rad)),_=>R(b+a+a*Math.Cos(t*rad))},
          "line_through_origin_ratios"=>G11GtLineAnswer((int)a,(int)b,m),
          "parameter_periodic_set"=>Q(m%2==0?90-t:t,180)+",1",
          "review_tangent_angle_ratio"=>Q(180,m+3),
          _=>Q(m<=1?b*t-(b+1)*a:m<=3?b*(a+b+1):t-b,1)};
    }
    private static bool G11GtMoreVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        long a=p["a"],b=p["b"],t=p["t"];int m=p["m"];var z=G11RtSlots(raw);
        double g=m%2==0?9.8:32,rad=Math.PI/180,si=2*Math.Sin(t*rad)*Math.Cos(t*rad);
        bool E(int i,long n,long d=1)=>i<z.Length&&UaeG10TrigScalar.Matches(n,d,z[i]);
        bool R(int i,double v)=>i<z.Length&&G11RtRoundMatches(z[i],v);
        switch(G11GtName(f)){
          case "projectile_model_inverse":return z.Length==3&&R(0,(a+10)*(a+10)*si/g)&&R(1,Math.Sqrt(b*g/si))&&R(2,Math.Asin(b*g/Math.Pow(a+b+30,2))*90/Math.PI);
          case "periodic_model_table":
            if(m==0)return z.Length==6&&E(0,a)&&E(1,0)&&E(2,-a)&&E(3,0)&&E(4,a)&&E(5,0);
            if(m==1)return z.Length==4&&E(0,b)&&E(1,a+b)&&E(2,2*a+b)&&E(3,a+b);
            if(m<=3)return z.Length==4&&E(0,2*a+b)&&E(1,b)&&E(2,2*t)&&E(3,4*t);
            int theta=G11GtAngles[(int)((a+b+t)%16)];return z.Length==6&&R(0,Math.Sin(theta*rad))&&R(1,Math.Sin(2*theta*rad))&&R(2,Math.Sin(4*theta*rad))&&E(3,2)&&E(4,1)&&E(5,1,2);
          case "review_sum_difference_product":return z.Length==1&&E(0,((2*a+b)*(2*a+b)-b*b)/4);
          case "review_nested_midpoint":return z.Length==1&&E(0,2*a);
          case "review_fraction_operations":return z.Length==1&&E(0,5);
          case "review_arithmetic_sum_formula":return z.Length==2&&E(0,b)&&E(1,a-b);
          case "review_circle_diameter":return z.Length==3&&E(0,0)&&E(1,b+t)&&E(2,a*a+t*t);
          case "review_rational_sum_domain":
            long scale=m>=4?3:1,sign=m%2==0?1:-1;
            long F(long x)=>(m is 2 or 3?b*x:b)*(x-t)+sign*scale*(m is 2 or 3?a:m>=4?2*x:x)*(x+a);
            long f0=F(0),f1=F(1),fm=F(-1);
            return z.Length==6&&E(0,(f1+fm-2*f0)/2)&&E(1,(f1-fm)/2)&&E(2,f0)&&E(3,-a-b)&&E(4,-a)&&E(5,t);
          case "review_exponential_precision":
            return z.Length==1&&double.TryParse(CNLogNorm(raw),NumberStyles.Float,CultureInfo.InvariantCulture,out double v)&&Math.Abs(v-Math.Round(Math.Log(b+21)/Math.Log(a)-m,4))<1e-8;
          case "trig_indirect_context":return (m%4) switch{0=>z.Length==2&&E(0,90-t)&&R(1,Math.Abs(a*Math.Cos((90+t)*rad))),1=>z.Length==2&&E(0,t)&&R(1,a*Math.Cos(t*rad)/Math.Sin(t*rad)),2=>z.Length==1&&R(0,Math.Abs(a*Math.Cos((90+t)*rad))),_=>z.Length==1&&R(0,b+a+a*Math.Sin((90+t)*rad))};
          case "line_through_origin_ratios":var q=G11GtPoint((int)b,(int)a,m);var rr=G11GtSquares(q.X,q.Y,q.R);return z.Length==6&&z.Select((s0,i)=>G11GtMatch(s0,rr[i])).All(ok=>ok);
          case "parameter_periodic_set":return z.Length==2&&E(0,m%2==0?90-t:t,180)&&E(1,1);
          case "review_tangent_angle_ratio":return z.Length==1&&E(0,180,m+3);
          default:
            if(z.Length!=1||!LogPropParse(z[0],out long n,out long d)||d<=0)return false;
            BigInteger X=n,D=d;
            return m<=1?(X+a*D)*(b+1)==(X+t*D)*b:m<=3?X!=b*D&&b*(X+a*D)==(b+1)*(X-b*D):X!=-b*D&&X!=-(b+t)*D&&X+(b+t)*D==2*(X+b*D);
        }
    }

    private static string G11GtRationalPrompt(long a,long b,long t,int m)
    {
        long h=a+b,scale=m>=4?3:1;string s=m%2==0?"+":"−";
        string first=m is 2 or 3?$"{b}x":b.ToString(CultureInfo.InvariantCulture),second=m is 2 or 3?a.ToString(CultureInfo.InvariantCulture):m>=4?"2x":"x";
        return $"بسّط {first}/({scale}x²+{scale*(a+h)}x+{scale*a*h}) {s} {second}/(x²+({h-t})x−{h*t}). اكتب البسط على المقام المشترك {scale}(x+{a})(x+{h})(x−{t}) بالصورة Ux²+Vx+W دون اختزال، ثم القيم المستبعدة تصاعديًا. أدخل U,V,W والقيم الثلاث.";
    }
    private static string G11GtRationalSolve(long a,long b,long t,int m)
    {
        long scale=m>=4?3:1,s=m%2==0?1:-1;
        long u=m is 2 or 3?b:s*scale*(m>=4?2:1),v=m is 2 or 3?-b*t+s*scale*a:b+u*a,w=m is 2 or 3?s*scale*a*a:-b*t;
        return $"{u},{v},{w},{-a-b},{-a},{t}";
    }
    private static string G11GtLinePrompt(int a,int b,int m)
    {
        var q=G11GtPoint(b,a,m);
        int quad=q.X>0?(q.Y>0?1:4):(q.Y>0?2:3);
        return $"ضلع انتهاء θ على المستقيم y=({GeomRatio(q.Y,q.X)})x في الربع {quad}. أوجد sin,cos,tan,csc,sec,cot بدقة.";
    }
    private static string G11GtLineAnswer(int a,int b,int m)
    {
        var q=G11GtPoint(b,a,m);
        return string.Join(",",G11GtSquares(q.X,q.Y,q.R).Select(G11GtRender));
    }

    private const string G11PdPrefix="uae.g11.unified.u09.l03.";
    private static bool G11PdSupports(string? f)=>f is not null&&f.StartsWith(G11PdPrefix,StringComparison.Ordinal)&&f[G11PdPrefix.Length..] is "unit_circle_pair" or "period_from_rate" or "exact_sin_cos_combination" or "unit_circle_inverse_angle" or "review_binomial_probability" or "review_distinct_mean_max" or "review_nonlinear_system" or "review_absolute_complex_fraction";
    private static string G11PdName(string f)=>f[G11PdPrefix.Length..];
    private static long G11PdPow(long a,int n){long r=1;for(int i=0;i<n;i++)r*=a;return r;}
    private static long G11PdChoose(int n,int k){long r=1;for(int i=1;i<=k;i++)r=r*(n-i+1)/i;return r;}
    private static string G11PdPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],u=G11GtAngles[(a+b+t)%16],n=4+t%5,k=1+b%(n-1),c=2*b-1;
        var q=G11GtPoint(a,b,m);var x=G11GtSquares(q.X,q.Y,q.R);var sp=G11GtSpecial(u);
        string expr=m switch{0=>$"{a}cos45°−{b}cos30°",1=>t%2==0?$"{a}sin30°sin60°":$"{a}cos45°cos210°",2=>$"{a}sin240°−{b}cos330°",3=>t%2==0?$"cos(−120°)+({a}/{b})sin540°":"cos270°·sin270°",4=>$"{a}(sin45°)²+{b}(cos45°)²",_=>$"{a}cos30°cos150°/sin315°"};
        return G11PdName(f) switch{
          "unit_circle_pair"=>$"النقطة P=({G11GtRender(x[1])},{G11GtRender(x[0])}) على دائرة الوحدة. أوجد cosθ ثم sinθ بدقة.",
          "period_from_rate"=>(m%3) switch{0=>$"عجلة تدور {a} دورة/ثانية. أوجد الفترة بالثواني بدقة.",1=>$"عجلة تدور {a} دورة/دقيقة. أوجد الفترة بالثواني بدقة.",_=>$"أرجوحة تستغرق {b}/2 ثانية من أعلى نقطة عند أحد الطرفين إلى أدنى نقطة. أوجد زمن الذهاب والعودة إلى الطرف نفسه، ثم فترة الارتفاع بالثواني."},
          "exact_sin_cos_combination"=>$"أوجد القيمة الدقيقة لـ {expr} بالصورة U+V√2+W√3+Z√6. أدخل U,V,W,Z بالترتيب (أصفار عند غياب الحدود).",
          "unit_circle_inverse_angle"=>$"النقطة P=({G11GtRender(sp[1])},{G11GtRender(sp[0])}) على دائرة الوحدة. أوجد θ بالدرجات في {(m%2==0?"[0,360)":"[-360,0)")}.",
          "review_binomial_probability"=>(m%3) switch{0=>$"عدد المحاولات المستقلة {n} واحتمال النجاح {a}/{a+b}. أوجد احتمال فشل {k} محاولات بالضبط، في صورة كسر دقيق.",1=>$"عدد المحاولات المستقلة {n} واحتمال النجاح {a}/{a+b}. أوجد احتمال {k} نجاحات على الأقل، في صورة كسر دقيق.",_=>$"عدد المحاولات {n} واحتمال النجاح {a}/{a+b}. أوجد العدد المتوقع للنجاحات بدقة."},
          "review_distinct_mean_max"=>$"متوسط ثلاثة أعداد صحيحة موجبة مختلفة {a+b}. أوجد أكبر قيمة ممكنة لأحدها.",
          "review_nonlinear_system"=>m%2==0?$"حل النظام y=x+{t} وy=x²+({a-b+1})x+({t-a*b}). أدخل x,y لكل حل بالترتيب التصاعدي لـ x.":$"حل {c}x+y²={c*b} و{c}x²+y²={c*b*b}. أدخل x,y لكل حل مرتبًا حسب x ثم y.",
          _=>$"بسّط {a+t}/|{t}−{t*a+(m%2==0?b:-b)}/{a}| بدقة."};
    }
    private static string G11PdSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],u=G11GtAngles[(a+b+t)%16],n=4+t%5,k=1+b%(n-1),c=2*b-1;
        var q=G11GtPoint(a,b,m);var x=G11GtSquares(q.X,q.Y,q.R);string Q(long v,long w)=>UaeG10TrigScalar.Rational(v,w);
        long Weight(int i)=>G11PdChoose(n,i)*G11PdPow(a,i)*G11PdPow(b,n-i);
        return G11PdName(f) switch{
          "unit_circle_pair"=>G11GtRender(x[1])+","+G11GtRender(x[0]),
          "period_from_rate"=>(m%3) switch{0=>Q(1,a),1=>Q(60,a),_=>$"{2*b},{b}"},
          "exact_sin_cos_combination"=>m switch{0=>"0,"+Q(a,2)+","+Q(-b,2)+",0",1=>t%2==0?"0,0,"+Q(a,4)+",0":"0,0,0,"+Q(-a,4),2=>"0,0,"+Q(-a-b,2)+",0",3=>t%2==0?"-1/2,0,0,0":"0,0,0,0",4=>Q(a+b,2)+",0,0,0",_=>"0,"+Q(3*a,4)+",0,0"},
          "unit_circle_inverse_angle"=>(m%2==0?u:u-360).ToString(CultureInfo.InvariantCulture),
          "review_binomial_probability"=>(m%3) switch{0=>Q(Weight(n-k),G11PdPow(a+b,n)),1=>Q(Enumerable.Range(k,n-k+1).Sum(Weight),G11PdPow(a+b,n)),_=>Q(n*a,a+b)},
          "review_distinct_mean_max"=>(3*(a+b)-3).ToString(CultureInfo.InvariantCulture),
          "review_nonlinear_system"=>m%2==0?$"{-a},{t-a},{b},{t+b}":$"{1-b},{-c},{1-b},{c},{b},0",
          _=>Q((a+t)*a,b)};
    }
    private static bool G11PdVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],u=G11GtAngles[(a+b+t)%16],n=4+t%5,k=1+b%(n-1),c=2*b-1;
        var q=G11GtPoint(a,b,m);var x=G11GtSquares(q.X,q.Y,q.R);var z=G11RtSlots(raw);
        bool E(int i,long v,long w=1)=>i<z.Length&&UaeG10TrigScalar.Matches(v,w,z[i]);
        switch(G11PdName(f)){
          case "unit_circle_pair":return z.Length==2&&G11GtMatch(z[0],x[1])&&G11GtMatch(z[1],x[0]);
          case "period_from_rate":return (m%3) switch{0=>z.Length==1&&E(0,1,a),1=>z.Length==1&&E(0,60,a),_=>z.Length==2&&E(0,4*b,2)&&E(1,2*b,2)};
          case "exact_sin_cos_combination":
            if(z.Length!=4)return false;
            return m switch{0=>E(0,0)&&E(1,a,2)&&E(2,-b,2)&&E(3,0),1=>E(0,0)&&E(1,0)&&(t%2==0?E(2,a,4)&&E(3,0):E(2,0)&&E(3,-a,4)),2=>E(0,0)&&E(1,0)&&E(2,-(a+b),2)&&E(3,0),3=>E(0,t%2==0?-1:0,2)&&E(1,0)&&E(2,0)&&E(3,0),4=>E(0,a+b,2)&&E(1,0)&&E(2,0)&&E(3,0),_=>E(0,0)&&E(1,3*a,4)&&E(2,0)&&E(3,0)};
          case "unit_circle_inverse_angle":
            if(z.Length!=1||!LogPropParse(z[0],out long an,out long ad)||ad<=0||an%ad!=0)return false;
            double v=an/(double)ad,rad=Math.PI/180;
            return (m%2==0?v>=0&&v<360:v>=-360&&v<0)&&Math.Abs(Math.Sin(v*rad)-Math.Sin(u*rad))<1e-10&&Math.Abs(Math.Cos(v*rad)-Math.Cos(u*rad))<1e-10;
          case "review_binomial_probability":
            if(z.Length!=1)return false;
            // Independent weighted Pascal recurrence, not a call to the answer generator.
            long[] w=new long[n+1];w[0]=1;
            for(int j=1;j<=n;j++)for(int i=j;i>=0;i--)w[i]=(i>0?w[i-1]*a:0)+w[i]*b;
            long total=w.Sum();
            long numerator=(m%3) switch{0=>w[n-k],1=>w.Skip(k).Sum(),_=>w.Select((z0,i)=>z0*i).Sum()};
            // Binomial denominators can exceed the bounded trigonometry scalar parser.
            // Compare exact rational answers by cross multiplication without rounding.
            string[] fraction=z[0].Split('/');
            if(fraction.Length==2&&z[0].Length<=64&&
                BigInteger.TryParse(fraction[0],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var suppliedNumerator)&&
                BigInteger.TryParse(fraction[1],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var suppliedDenominator))
                return suppliedDenominator>0&&suppliedNumerator*total==(BigInteger)numerator*suppliedDenominator;
            return E(0,numerator,total);
          case "review_distinct_mean_max":return z.Length==1&&E(0,3L*(a+b)-1-2);
          case "review_nonlinear_system":
            if(z.Length!=(m%2==0?4:6))return false;
            long[] vs=new long[z.Length];
            for(int j=0;j<z.Length;j++){if(!LogPropParse(z[j],out long vn,out long vd)||vd<=0||vn%vd!=0)return false;vs[j]=vn/vd;if(vs[j] is <-100000 or >100000)return false;}
            for(int j=0;j<vs.Length;j+=2){
                long xx=vs[j],yy=vs[j+1];
                if(j>0&&(xx<vs[j-2]||xx==vs[j-2]&&yy<=vs[j-1]))return false;
                if(m%2==0){if(yy!=xx+t||yy!=xx*xx+(a-b+1)*xx+t-a*b)return false;}
                else if(c*xx+yy*yy!=c*b||c*xx*xx+yy*yy!=c*b*b)return false;
            }
            return true;
          default:return z.Length==1&&E(0,(a+t)*a,Math.Abs(t*a-(t*a+(m%2==0?b:-b))));
        }
    }

    private const string G11SgPrefix="uae.g11.unified.u09.l04.";
    private static bool G11SgSupports(string? f)=>f is not null&&f.StartsWith(G11SgPrefix,StringComparison.Ordinal)&&f[G11SgPrefix.Length..] is "sinusoid_profile" or "sinusoid_from_extrema" or "sinusoid_frequency_model" or "sinusoid_common_period" or "sinusoid_zero_count" or "review_ellipse_equation";
    private static string G11SgName(string f)=>f[G11SgPrefix.Length..];
    private static string G11SgPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],c=m%2==0?a:-a,d=t%9-4,h=m%3-1;
        string fn=m<3?"sin":"cos";
        return G11SgName(f) switch{
          "sinusoid_profile"=>$"للدالة y={c}{fn}({b}x+({h})π/2)+({d})، أدخل السعة، معامل π للدور، معامل π لإزاحة الطور، خط المنتصف، الصغرى، الكبرى بالترتيب. استخدم الكسور الدقيقة.",
          "sinusoid_from_extrema"=>$"نموذج جيبي قيمته العظمى {t+a} عند t={b}، والصغرى {t-a} عند t={b+a}. بافتراض قمة وقاع متتاليين، اكتب y=D+A cos(Bπ(t−H)). أدخل A,D,B,H والدور بالترتيب.",
          "sinusoid_frequency_model"=>$"موجة جيبية سعتها {a}/2 وترددها {b} Hz تبدأ {(m%2==0?"من خط المنتصف صعودًا":"عند القمة")}. في الصيغة y=A{(m%2==0?"sin":"cos")}(Bπt) أدخل A,B,T بالثواني.",
          "sinusoid_common_period"=>$"لدالتين غير صفريتين f(x)=sin({a}x) وg(x)=cos({b}x)، أوجد معامل π لأصغر دور مشترك موجب للدالتين.",
          "sinusoid_zero_count"=>$"كم صفرًا للدالة {(m%2==0?"cos":"sin")}({a}x) على المجال المغلق [0,2π]؟",
          _=>$"قطع ناقص مركزه ({t%9-4},{m-2}) وبؤرته تبعد {a} عن المركز أفقيًا ورأسه المرافق يبعد {b} رأسيًا. اكتب المعادلة (x−H)²/U+(y−K)²/V=1 بإدخال H,K,U,V."};
    }
    private static string G11SgSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],d=t%9-4,h=m%3-1;
        string Q(long n,long v)=>UaeG10TrigScalar.Rational(n,v);
        int gcd(int x,int y){while(y!=0){int z=x%y;x=y;y=z;}return x;}
        return G11SgName(f) switch{
          "sinusoid_profile"=>$"{a},{Q(2,b)},{Q(-h,2*b)},{d},{d-a},{d+a}",
          "sinusoid_from_extrema"=>$"{a},{t},{Q(1,a)},{b},{2*a}",
          "sinusoid_frequency_model"=>$"{Q(a,2)},{2*b},{Q(1,b)}",
          "sinusoid_common_period"=>Q(2,gcd(a,b)),
          "sinusoid_zero_count"=>(2*a+(m%2==0?0:1)).ToString(CultureInfo.InvariantCulture),
          _=>$"{t%9-4},{m-2},{a*a+b*b},{b*b}"};
    }
    private static bool G11SgVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],d=t%9-4,h=m%3-1;var z=G11RtSlots(raw);
        bool E(int i,long n,long v=1)=>i<z.Length&&UaeG10TrigScalar.Matches(n,v,z[i]);
        switch(G11SgName(f)){
          case "sinusoid_profile":return z.Length==6&&E(0,a)&&E(1,2,b)&&E(2,-h,2*b)&&E(3,d)&&E(4,d-a)&&E(5,d+a);
          case "sinusoid_from_extrema":return z.Length==5&&E(0,a)&&E(1,t)&&E(2,1,a)&&E(3,b)&&E(4,2*a);
          case "sinusoid_frequency_model":return z.Length==3&&E(0,a,2)&&E(1,2*b)&&E(2,1,b);
          case "sinusoid_common_period":
            int divisor=Enumerable.Range(1,Math.Min(a,b)).Where(i=>a%i==0&&b%i==0).Max();
            return z.Length==1&&E(0,2,divisor);
          case "sinusoid_zero_count":return z.Length==1&&E(0,Enumerable.Range(0,2*a+1).Count(i=>m%2!=0||i<2*a));
          default:return z.Length==4&&E(0,t%9-4)&&E(1,m-2)&&E(2,a*a+b*b)&&E(3,b*b);
        }
    }

    private const string G11OgPrefix="uae.g11.unified.u09.l05.";
    private static bool G11OgSupports(string? f)=>f is not null&&f.StartsWith(G11OgPrefix,StringComparison.Ordinal)&&f[G11OgPrefix.Length..] is "reciprocal_graph_profile" or "variable_envelope" or "damped_motion_model" or "reciprocal_distance_tension" or "reciprocal_trig_equation";
    private static string G11OgName(string f)=>f[G11OgPrefix.Length..];
    private static string G11OgFun(int m)=>(m%4) switch{0=>"tan",1=>"cot",2=>"sec",_=>"csc"};
    private static double G11OgEnvelope(int m,int a,double x)=>m switch{0=>a*x,1=>a*x*x,2=>a/x,3=>a*Math.Pow(2,x),4=>a*Math.Abs(x),_=>a*Math.Log(x)};
    private static string G11OgPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],c=m%2==0?a:-a,h=t%5-2,d=t%7-3,k=2+a%4,x=1+t%4;
        string fn=G11OgFun(m),env=m switch{0=>$"{a}x",1=>$"{a}x²",2=>$"{a}/x",3=>$"{a}·2^x",4=>$"{a}|x|",_=>$"{a}ln x"};
        string form=m switch{0=>$"cotθ={k}secθ",1=>"sinθ=cotθ",2=>$"{k+1}cosθ=cscθ",3=>$"tan(θ/2)={k}sinθ",4=>$"{k}cscθ=secθ",_=>$"tanθ={k}sec(θ/2)"};
        return G11OgName(f) switch{
          "reciprocal_graph_profile"=>$"للدالة y={c}{fn}({b}(x−({h})π/4))+({d})، أدخل معامل π للدور ومعاملي π لخطي التقارب المحيطين بالفرع الذي يبدأ عند x=({h})π/4 أو يتمركز حوله بحسب نوع الدالة، ثم قيمة y في منتصف الفرع. "+(m%4>=2?"أضف حدي فجوة المدى (الأصغر ثم الأكبر).":"المدى ℝ؛ لا سعة."),
          "variable_envelope"=>$"للدالة y=({env})sin({b}x)، أدخل قيمة الحد السفلي −|f(x)| والحد العلوي |f(x)| ثم قيمة y عند x={x} راديان، لأقرب جزء من مائة.",
          "damped_motion_model"=>$"اهتزاز يبدأ عند الإزاحة الموجبة العظمى K={a}/2، ثابت التضاؤل c={b}/10، وتردد الطور {t} Hz. اكتب y=K e^(−ct)cos(Bπt). أدخل K,c,B ثم الزمن بالثواني لأقرب جزء من مائة الذي يضمن |y|≤K/{m+2}.",
          "reciprocal_distance_tension"=>(m%3) switch{0=>$"ارتفاع ثابت {a*10} م وزاوية ارتفاع {t}°. أوجد طول خط النظر لأقرب جزء من مائة.",1=>$"بعد أفقي {a} م وزاوية ارتفاع {t}°. أوجد طول خط النظر لأقرب جزء من مائة.",_=>$"وزن جسم {a*100} N معلق بحبلين متناظرين بينهما زاوية {2*t}°. أوجد شد كل حبل لأقرب جزء من مائة."},
          _=>$"حل {form} في 0<θ<180°؛ أدخل جميع الحلول بالدرجات تصاعديًا لأقرب جزء من مائة، مفصولة بفواصل."};
    }
    private static double[] G11OgRoots(int a,int m)
    {
        int k=2+a%4;double rad=180/Math.PI;
        if(m==0){double u=Math.Asin((Math.Sqrt(k*k+4)-k)/2)*rad;return new[]{u,180-u};}
        if(m==1)return new[]{Math.Acos((Math.Sqrt(5)-1)/2)*rad};
        if(m==2){double u=Math.Asin(2.0/(k+1))*rad/2;return new[]{u,90-u};}
        if(m==3)return new[]{Math.Acos(1.0/k-1)*rad};
        if(m==4)return new[]{Math.Atan(k)*rad};
        double l=0,r=Math.PI/2;
        for(int i=0;i<80;i++){double x=(l+r)/2;if(Math.Tan(x)*Math.Cos(x/2)<k)l=x;else r=x;}
        return new[]{(l+r)/2*rad};
    }
    private static string G11OgSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],c=m%2==0?a:-a,h=t%5-2,d=t%7-3,x=1+t%4;
        string Q(long n,long v)=>UaeG10TrigScalar.Rational(n,v);
        int off=m%2==0?2:0; // tan/sec central branch; cot/csc starts at phase shift.
        double e=G11OgEnvelope(m,a,x),r=t*Math.PI/180;
        string profile=$"{Q(m%4>=2?2:1,b)},{Q(h*b-off,4*b)},{Q(h*b+4-off,4*b)},{(m%4>=2?d+c:d)}"+(m%4>=2?$",{d-a},{d+a}":"");
        return G11OgName(f) switch{
          "reciprocal_graph_profile"=>profile,
          "variable_envelope"=>string.Join(",",new[]{-Math.Abs(e),Math.Abs(e),e*Math.Sin(b*x)}.Select(G11RtRounded)),
          "damped_motion_model"=>$"{Q(a,2)},{Q(b,10)},{2*t},{G11RtRounded(Math.Log(m+2)/(b/10.0))}",
          "reciprocal_distance_tension"=>G11RtRounded((m%3) switch{0=>10*a/Math.Sin(r),1=>a/Math.Cos(r),_=>50*a/Math.Cos(r)}),
          _=>string.Join(",",G11OgRoots(a,m).Select(G11RtRounded))};
    }
    private static bool G11OgVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],c=m%2==0?a:-a,h=t%5-2,d=t%7-3,x=1+t%4,k=2+a%4;
        var z=G11RtSlots(raw);
        bool E(int i,long n,long v=1)=>i<z.Length&&UaeG10TrigScalar.Matches(n,v,z[i]);
        bool R(int i,double v)=>i<z.Length&&G11RtRoundMatches(z[i],v);
        switch(G11OgName(f)){
          case "reciprocal_graph_profile":
            bool boundedGap=m%4>=2;
            if(z.Length!=(boundedGap?6:4)||!E(0,boundedGap?2:1,b))return false;
            int left=m%2==0?h*b-2:h*b;
            return E(1,left,4*b)&&E(2,left+4,4*b)&&E(3,boundedGap?d+c:d)&&(!boundedGap||E(4,d-a)&&E(5,d+a));
          case "variable_envelope":
            double e=m switch{0=>a*x,1=>a*Math.Pow(x,2),2=>a/(double)x,3=>a*Math.Pow(2,x),4=>a*Math.Abs(x),_=>a*Math.Log(x)};
            return z.Length==3&&R(0,-Math.Abs(e))&&R(1,Math.Abs(e))&&R(2,e*Math.Sin(b*x));
          case "damped_motion_model":
            return z.Length==4&&E(0,a,2)&&E(1,b,10)&&E(2,2*t)&&R(3,10*Math.Log(m+2)/b);
          case "reciprocal_distance_tension":
            double rad=t*Math.PI/180;
            return z.Length==1&&R(0,(m%3) switch{0=>10*a/Math.Sin(rad),1=>a/Math.Sin(Math.PI/2-rad),_=>a*100/(2*Math.Cos(rad))});
          default:
            // Independent bracketed solution of transformed equations, with excluded points and expected count.
            int n=m is 0 or 2?2:1;if(z.Length!=n)return false;
            double l=0,r=Math.PI/2;
            if(m==3){l=Math.PI/2;r=Math.PI;}
            if(m==2)r=Math.PI/4;
            double H(double u)=>m switch{0=>k*Math.Sin(u)-Math.Cos(u)*Math.Cos(u),1=>Math.Sin(u)*Math.Sin(u)-Math.Cos(u),2=>(k+1)*Math.Sin(u)*Math.Cos(u)-1,3=>1-k*(1+Math.Cos(u)),4=>Math.Sin(u)-k*Math.Cos(u),_=>Math.Sin(u)*Math.Cos(u/2)-k*Math.Cos(u)};
            for(int i=0;i<80;i++){double u=(l+r)/2;if(H(u)<0)l=u;else r=u;}
            double th=(l+r)/2*180/Math.PI;
            return R(0,th)&&(n==1||R(1,m==0?180-th:90-th));
        }
    }

    private const string G11StPrefix="uae.g11.unified.u09.l06.";
    private static bool G11StSupports(string? f)=>f is not null&&f.StartsWith(G11StPrefix,StringComparison.Ordinal)&&f[G11StPrefix.Length..] is "translation_profile_and_equation" or "translated_extremum" or "translation_equivalence" or "review_arithmetic_budget_limit" or "review_binomial_fourth" or "translated_model_value";
    private static string G11StName(string f)=>f[G11StPrefix.Length..];
    private static long G11StSum(long a,long d,long n)=>n*(2*a+(n-1)*d)/2;
    private static string G11StPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],h=(m%2==0?1:-1)*t,k=m-2,sg=m%2==0?1:-1;
        string fn=m<3?"sin":"cos",unit=m%2==0?"sin":"cos";
        return G11StName(f) switch{
          "translation_profile_and_equation"=>m<4?$"للدالة y={sg*a}{fn}(({b}/2)(x−({h}°)))+({k})، أدخل السعة، الدور بالدرجات، الإزاحة الأفقية بالدرجات، خط المنتصف، الصغرى، الكبرى.":$"انقل y={unit}x أفقيًا بمقدار {h} وحدة ورأسيًا بمقدار {k} وحدة. اكتبها y={unit}(x−H)+K بإدخال H,K.",
          "translated_extremum"=>m==5?$"هل لـ y={a}tan({b}(x−π/4))+({k}) قيمة عظمى؟ أدخل 0 إذا لا، أو 1 إذا نعم.":$"للدالة y={sg*a}{fn}({b}(x−π/4))+({k})، أوجد معامل π لأصغر x≥0 عند قيمة عظمى، ثم القيمة العظمى.",
          "translation_equivalence"=>(m%3) switch{0=>$"هل y={a}sin({b}x−π/2)+{k} وy=−{a}cos({b}x)+{k} متطابقتان؟ 1 نعم، 0 لا.",1=>$"هل y={a}tan({b}x+π)+{k} وy={a}tan({b}x)+{k} متطابقتان حيث تعرفان؟ 1 نعم، 0 لا.",_=>$"هل y={a}sin({b}x+π/2)+{k} وy=−{a}cos({b}x)+{k} متطابقتان؟ 1 نعم، 0 لا."},
          "review_arithmetic_budget_limit"=>$"الغرامة في اليوم الأول {100*a} درهم، وتزيد {100*b} درهم كل يوم. ما أقصى عدد أيام صحيح إذا لم يتجاوز مجموعها {100*(a*t+b*t)} درهم؟",
          "review_binomial_fourth"=>$"وسع ({a}x−{b}y)^4. أدخل معاملات x⁴,x³y,x²y²,xy³,y⁴ بالترتيب.",
          _=>m<3?$"ارتفاع دوري يتغير بين {t-a} و{t+a}، دوره {4*b} ثانية، ويبدأ من خط المنتصف صعودًا. في y=D+A sin(Bπt)، أدخل A,D,B ثم الارتفاع عند t={b*(m+1)} ثانية.":$"ارتفاع دوري يتغير بين {t-a} و{t+a}، دوره {4*b} ثانية، ويبدأ من القمة. في y=D+A cos(Bπt)، أدخل A,D,B ثم الارتفاع عند t={b*(m-2)} ثانية."};
    }
    private static string G11StMaxX(int b,int m)
    {
        // Phase measured in units of π; choose the first nonnegative representative.
        long n=b+(m<3?(m%2==0?2:6):(m%2==0?0:4)),d=4*b,period=8;
        return UaeG10TrigScalar.Rational(n%period,d);
    }
    private static string G11StSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        long a=p["a"],b=p["b"],m=p["m"],t=p["t"],k=m-2,h=(m%2==0?1:-1)*t;
        string Q(long n,long d)=>UaeG10TrigScalar.Rational(n,d);
        switch(G11StName(f)){
          case "translation_profile_and_equation":return m<4?$"{a},{Q(720,b)},{h},{k},{k-a},{k+a}":$"{h},{k}";
          case "translated_extremum":return m==5?"0":G11StMaxX((int)b,(int)m)+","+(k+a).ToString(CultureInfo.InvariantCulture);
          case "translation_equivalence":return m%3==2?"0":"1";
          case "review_arithmetic_budget_limit":long n=0;while(G11StSum(a,b,n+1)<=(a+b)*t)n++;return n.ToString(CultureInfo.InvariantCulture);
          case "review_binomial_fourth":return $"{a*a*a*a},{-4*a*a*a*b},{6*a*a*b*b},{-4*a*b*b*b},{b*b*b*b}";
          default:long v=m<3?new[]{1,0,-1}[(int)m]:new[]{0,-1,0}[(int)m-3];return $"{a},{t},{Q(1,2*b)},{t+a*v}";
        }
    }
    private static bool G11StVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        long a=p["a"],b=p["b"],m=p["m"],t=p["t"],k=m-2,h=(m%2==0?1:-1)*t;var z=G11RtSlots(raw);
        bool E(int i,long n,long d=1)=>i<z.Length&&UaeG10TrigScalar.Matches(n,d,z[i]);
        switch(G11StName(f)){
          case "translation_profile_and_equation":return m<4?z.Length==6&&E(0,a)&&E(1,720,b)&&E(2,h)&&E(3,k)&&E(4,k-a)&&E(5,k+a):z.Length==2&&E(0,h)&&E(1,k);
          case "translated_extremum":
            if(m==5)return z.Length==1&&E(0,0);
            if(z.Length!=2||!E(1,k+a)||!LogPropParse(z[0],out long xn,out long xd)||xd<=0)return false;
            double x=xn/(double)xd,theta=Math.PI*b*(x-.25);
            double v0=(m%2==0?1:-1)*(m<3?Math.Sin(theta):Math.Cos(theta));
            return x>=0&&x<2.0/b&&Math.Abs(v0-1)<1e-10;
          case "translation_equivalence":return z.Length==1&&E(0,m%3==2?0:1);
          case "review_arithmetic_budget_limit":
            if(z.Length!=1||!LogPropParse(z[0],out long nn,out long nd)||nd<=0||nn%nd!=0)return false;
            long q=nn/nd;if(q<0||q>10000)return false;
            return q*(2*a+(q-1)*b)<=2*(a+b)*t&&(q+1)*(2*a+q*b)>2*(a+b)*t;
          case "review_binomial_fourth":return z.Length==5&&E(0,a*a*a*a)&&E(1,-4*a*a*a*b)&&E(2,6*a*a*b*b)&&E(3,-4*a*b*b*b)&&E(4,b*b*b*b);
          default:
            if(z.Length!=4||!E(0,a)||!E(1,t)||!E(2,1,2*b))return false;
            double arg=Math.PI*(m<3?m+1:m-2)/2.0;
            return E(3,t+a*(long)Math.Round(m<3?Math.Sin(arg):Math.Cos(arg)));
        }
    }

    private const string G11IvPrefix="uae.g11.unified.u09.l07.";
    private static bool G11IvSupports(string? f)=>f is not null&&f.StartsWith(G11IvPrefix,StringComparison.Ordinal)&&f[G11IvPrefix.Length..] is "principal_exact_pair" or "principal_composition" or "cross_inverse_composition" or "symbolic_inverse_composition" or "inverse_graph_profile" or "viewing_angle_context" or "reciprocal_solution_set" or "inverse_identity" or "inverse_compound_angle" or "review_score_threshold" or "composition_domain_range";
    private static string G11IvName(string f)=>f[G11IvPrefix.Length..];
    private static readonly string[] G11IvNames=["arcsin","arccos","arctan"];
    private static readonly string[] G11IvPlain=["sin","cos","tan"];
    private static int G11IvAngle(int fn,int idx)=>fn==0?new[]{-90,-60,-45,-30,0,30,45,60,90}[idx%9]:fn==1?new[]{0,30,45,60,90,120,135,150,180}[idx%9]:new[]{-60,-45,-30,0,30,45,60}[idx%7];
    private static int G11IvFold(int fn,int ang){int u=(ang%360+360)%360;return fn==0?(u<=90?u:u<=270?180-u:u-360):fn==1?(u<=180?u:360-u):((u+90)%180)-90;}
    private static readonly string[] G11IvSymbol=["tan(arccos x)","csc(arccos x)","sin(arccos x)","cos(arcsin x)","csc(arcsin x)","sec(arcsin x)","cot(arccos x)","cot(arcsin x)","tan(arcsin x)"];
    // Codes 1=1, 2=x, 3=sqrt(1-x²). Domains 1=[-1,1],2=(-1,1),3=[-1,1]\{0}.
    private static (int N,int D,int R) G11IvSymbolAnswer(int j)=>j switch{0=>(3,2,3),1=>(1,3,2),2 or 3=>(3,1,1),4=>(1,2,3),5=>(1,3,2),6 or 8=>(2,3,2),_=>(3,2,3)};
    private static int[] G11IvRoots(int m)=>m switch{0=>[90],1=>[0,360],2=>[180],3=>[],4=>[135,315],_=>[120,240]};
    private static string G11IvPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],j=m%3,angle=G11IvAngle(j,a+b+t),u=G11GtAngles[(a+t)%16]+360*(m-2),sign=m%2==0?1:-1,h=m-2,k=b%5-2;
        var q=G11GtPoint(a,b,m);var x=G11GtSquares(q.X,q.Y,q.R);var sp=G11GtSpecial(angle);string name=G11IvNames[j];
        string arg=a%5==0&&j<2?"3/2":G11GtRender(sp[j]);
        string expr=m switch{0=>$"sin(arctan({GeomRatio(q.Y,Math.Abs(q.X))}))",1=>$"cos(arctan({GeomRatio(q.Y,Math.Abs(q.X))}))",2=>$"cos(arcsin({G11GtRender(x[0])}))",3=>$"sin(arccos({G11GtRender(x[1])}))",4=>$"tan(arcsin({G11GtRender(x[0])}))",_=>$"cot(arccos({G11GtRender(x[1])}))"};
        return G11IvName(f) switch{
          "principal_exact_pair"=>$"أوجد {name}({arg})؛ أدخل القياس بالدرجات ثم معامل π بالراديان، أو N وحدها إذا غير معرّفة.",
          "principal_composition"=>$"أوجد {name}({G11IvPlain[j]}({u}°))؛ أدخل الدرجات ثم معامل π، أو N وحدها إذا غير معرّفة.",
          "cross_inverse_composition"=>$"أوجد {expr} بدقة.",
          "symbolic_inverse_composition"=>$"بسّط {G11IvSymbol[(a+b+t)%9]} جبريًا بالصورة P/Q. رموز P,Q: 1=1، 2=x، 3=√(1−x²). رمز المجال: 1=[−1,1]، 2=(−1,1)، 3=[−1,1] عدا0. أدخل رموز البسط والمقام والمجال.",
          "inverse_graph_profile"=>j<2?$"للدالة y={name}({a}(x−({h})))+({k})π، أدخل طرفي المجال ثم معاملي π لطرفي المدى بالترتيب.":$"للدالة y=arctan({a}(x−({h})))+({k})π، أدخل إحداثي x عند y={k}π، ثم معاملي π لخطي التقارب الأفقي.",
          "inverse_identity"=>$"أوجد {G11IvPlain[j]}({name}({(m%2==0?a:-a)}/{a+b})) بدقة.",
          "inverse_compound_angle"=>G11IvCompoundPrompt(a,b,m,t),
          "review_score_threshold"=>$"اختباران متساويا الوزن من {a+b+20} سؤالًا لكل منهما. أجاب طالب عن {a+b} سؤالًا صحيحًا في الأول. كم سؤالًا صحيحًا يحتاج في الثاني ليصل مجموع الصحيح إلى {2*(a+b)+10} على الأقل؟",
          "composition_domain_range"=>$"حدد مجال ومدى y={new[]{"cos(arctan x)","sin(arccos x)","arctan(sin x)","arcsin(cos x)","cos(arcsin x)","tan(arccos x)"}[m]}. رمز المجال: 1=ℝ،2=[−1,1]،3=[−1,1] عدا0. رمز المدى: 1=(0,1]،2=[0,1]،3=[−π/4,π/4]،4=[−π/2,π/2]،5=ℝ. أدخل رمزي المجال والمدى.",
          "viewing_angle_context"=>$"أسفل شاشة على ارتفاع {a} وأعلاها {a+b} فوق مستوى العين. احسب المسافة الأفقية التي تعطي أكبر زاوية رؤية، ثم الزاوية بالدرجات، كلاهما لأقرب جزء من مائة.",
          _=>$"حل {new[]{"csc θ=1","sec θ=1","sec θ=−1","csc θ=1/3","cot θ=−1","sec θ=−2"}[m]} في [0,2π]. أدخل عدد الحلول ثم معاملات π لجميع الحلول مرتبة، أو 0 إن لم يوجد حل."};
    }
    private static (long N,long D,long S) G11IvCross(int a,int b,int m)
    {
        var q=G11GtPoint(a,b,m);long xx=q.X*q.X,yy=q.Y*q.Y,rr=q.R;
        return m switch{0=>(yy,rr,q.Y),1=>(xx,rr,1),2=>(xx,rr,1),3=>(yy,rr,1),4=>(yy,xx,q.Y),_=>(xx,yy,q.X)};
    }
    private static string G11IvSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],j=m%3,angle=G11IvAngle(j,a+b+t),u=G11GtAngles[(a+t)%16]+360*(m-2),h=m-2,k=b%5-2;
        string Q(long n,long d)=>UaeG10TrigScalar.Rational(n,d);int v=G11IvFold(j,u);var s=G11IvSymbolAnswer((a+b+t)%9);
        double d0=Math.Sqrt(a*(a+b));var roots=G11IvRoots(m);
        return G11IvName(f) switch{
          "principal_exact_pair"=>a%5==0&&j<2?"N":$"{angle},{Q(angle,180)}",
          "principal_composition"=>j==2&&(u%180+180)%180==90?"N":$"{v},{Q(v,180)}",
          "cross_inverse_composition"=>G11GtRender(G11IvCross(a,b,m)),
          "symbolic_inverse_composition"=>$"{s.N},{s.D},{s.R}",
          "inverse_graph_profile"=>j==0?$"{Q(h*a-1,a)},{Q(h*a+1,a)},{Q(2*k-1,2)},{Q(2*k+1,2)}":j==1?$"{Q(h*a-1,a)},{Q(h*a+1,a)},{k},{k+1}":$"{h},{Q(2*k-1,2)},{Q(2*k+1,2)}",
          "inverse_identity"=>Q(m%2==0?a:-a,a+b),
          "inverse_compound_angle"=>G11IvCompoundAnswer(a,b,m,t),
          "review_score_threshold"=>(a+b+10).ToString(CultureInfo.InvariantCulture),
          "composition_domain_range"=>new[]{"1,1","2,2","1,3","1,4","2,2","3,5"}[m],
          "viewing_angle_context"=>G11RtRounded(d0)+","+G11RtRounded((Math.Atan((a+b)/d0)-Math.Atan(a/d0))*180/Math.PI),
          _=>roots.Length.ToString(CultureInfo.InvariantCulture)+(roots.Length==0?"":","+string.Join(",",roots.Select(r=>Q(r,180))))};
    }
    private static bool G11IvVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"],j=m%3,angle=G11IvAngle(j,a+b+t),u=G11GtAngles[(a+t)%16]+360*(m-2),h=m-2,k=b%5-2;var z=G11RtSlots(raw);
        bool E(int i,long n,long d=1)=>i<z.Length&&UaeG10TrigScalar.Matches(n,d,z[i]);
        bool N()=>z.Length==1&&z[0].Trim().Equals("N",StringComparison.OrdinalIgnoreCase);
        switch(G11IvName(f)){
          case "principal_exact_pair":return a%5==0&&j<2?N():z.Length==2&&E(0,angle)&&E(1,angle,180);
          case "principal_composition":
            if(j==2&&(u%180+180)%180==90)return N();
            double r=u*Math.PI/180,rad=j==0?Math.Asin(Math.Sin(r)):j==1?Math.Acos(Math.Cos(r)):Math.Atan(Math.Tan(r));
            int deg=(int)Math.Round(rad*180/Math.PI);return z.Length==2&&E(0,deg)&&E(1,deg,180);
          case "cross_inverse_composition":return z.Length==1&&G11GtMatch(z[0],G11IvCross(a,b,m));
          case "symbolic_inverse_composition":var s=G11IvSymbolAnswer((a+b+t)%9);return z.Length==3&&E(0,s.N)&&E(1,s.D)&&E(2,s.R);
          case "inverse_graph_profile":return j==2?z.Length==3&&E(0,h)&&E(1,2*k-1,2)&&E(2,2*k+1,2):z.Length==4&&E(0,h*a-1,a)&&E(1,h*a+1,a)&&(j==0?E(2,2*k-1,2)&&E(3,2*k+1,2):E(2,k)&&E(3,k+1));
          case "inverse_identity":return z.Length==1&&E(0,m%2==0?a:-a,a+b);
          case "inverse_compound_angle":return G11IvCompoundCheck(a,b,m,t,z);
          case "review_score_threshold":return z.Length==1&&E(0,2*(a+b)+10-(a+b));
          case "composition_domain_range":return z.Length==2&&E(0,new[]{1,2,1,1,2,3}[m])&&E(1,new[]{1,2,3,4,2,5}[m]);
          case "viewing_angle_context":double d=Math.Sqrt(a*(a+b));return z.Length==2&&G11RtRoundMatches(z[0],d)&&G11RtRoundMatches(z[1],Math.Atan(b*d/(d*d+a*(a+b)))*180/Math.PI);
          default:var roots=G11IvRoots(m);return z.Length==roots.Length+1&&E(0,roots.Length)&&roots.Select((v,i)=>E(i+1,v,180)).All(ok=>ok);
        }
    }

    private static string G11IvCompoundPrompt(int a,int b,int m,int t)
    {
        int sg=t%2==0?1:-1,ss=a%2==0?1:-1;
        string n=m%2==0?"sin":"cos";
        return $"أوجد {n}(arctan({sg})+arcsin({ss}/2)) بدقة بالصورة U√2+V√6. أدخل U,V.";
    }
    private static string G11IvCompoundAnswer(int a,int b,int m,int t)
    {
        int sg=t%2==0?1:-1,ss=a%2==0?1:-1;
        return m%2==0?UaeG10TrigScalar.Rational(ss,4)+","+UaeG10TrigScalar.Rational(sg,4):UaeG10TrigScalar.Rational(-sg*ss,4)+",1/4";
    }
    private static bool G11IvCompoundCheck(int a,int b,int m,int t,string[] z)
    {
        if(z.Length!=2||!LogPropParse(z[0],out long n0,out long d0)||!LogPropParse(z[1],out long n1,out long d1)||d0<=0||d1<=0)return false;
        int sg=t%2==0?1:-1,ss=a%2==0?1:-1;
        return m%2==0?UaeG10TrigScalar.Matches(ss,4,z[0])&&UaeG10TrigScalar.Matches(sg,4,z[1]):UaeG10TrigScalar.Matches(-sg*ss,4,z[0])&&UaeG10TrigScalar.Matches(1,4,z[1]);
    }

    private const string G11IdPrefix="uae.g11.unified.u10.l01.";
    private static bool G11IdSupports(string? f)=>f is not null&&f.StartsWith(G11IdPrefix,StringComparison.Ordinal)&&f[G11IdPrefix.Length..] is "signed_ratio_target" or "signed_ratio_pair" or "cofunction_shift_value" or "symbolic_identity_choice" or "identity_context_value" or "review_probability_add_count" or "review_subset_relation";
    private static string G11IdName(string f)=>f[G11IdPrefix.Length..];
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11IdBank=[
        ("secθ","1/cosθ","1/sinθ","cosθ"),
        ("sinθ/cosθ","tanθ","cotθ","secθ"),
        ("sec²θ−1","tan²θ","cot²θ","sin²θ"),
        ("cos(π/2−θ)","sinθ","−sinθ","cosθ"),
        ("tan(−θ)","−tanθ","tanθ","−cotθ"),
        ("sin²(−θ)+cos²(−θ)","1","−1","cos²θ"),
        ("sin²θ+cos²θ+cot²θ","csc²θ","sec²θ","cot²θ"),
        ("(sec²θ−tan²θ)/cos(−θ)","secθ","cscθ","cosθ"),
        ("sec²θ/(1+tan²θ)","1","sec²θ","−1"),
        ("1/(1−sinθ)","sec²θ+tanθ secθ","sec²θ−tanθ secθ","csc²θ"),
        ("cosθ/(1+secθ)","cos²θ/(1+cosθ)","cos²θ/(1−cosθ)","cosθ/(1−cosθ)"),
        ("1−1/csc²θ","1/(1+tan²θ)","tan²θ","1/(1+cot²θ)"),
        ("sin(−θ)/tan(−θ)","cosθ","−cosθ","sinθ"),
        ("sec²θ/(1+cot²θ)","tan²θ","cot²θ","1"),
        ("sin(90°−θ)/(1+cot²(90°−θ))","cos³θ","sin³θ","cosθ"),
        ("sinθ/(1+secθ)","sinθ cosθ/(1+cosθ)","sinθ/(1+cosθ)","tanθ"),
        ("cscθ (أي صيغة تساويها لكل قيم المجال المشترك؟)","sec(π/2−θ)","√(1+cot²θ)","1/cosθ"),
        ("sin(90°−θ)/tan(90°−θ)","sinθ","cosθ","−sinθ"),
        ("(sec²θ−1)/(1+tan²θ)","sin²θ","cos²θ","tan²θ"),
        ("sinθ(1+cot²θ)","cscθ","secθ","sinθ"),
        ("tan(−θ)","sin(−θ)/cos(−θ)","tanθ","sec(−θ)−1"),
        ("tanθ=sinθ/cosθ (اسم المتطابقة)","متطابقة القسمة","متطابقة التتام","متطابقة فيثاغورس"),
        ("مساواة صحيحة لكل قيمة في المجال المشترك (المصطلح)","متطابقة","معادلة ذات حل وحيد","متباينة"),
        ("secθ=1/cosθ (اسم المتطابقة)","متطابقة المقلوب","متطابقة الفردية","متطابقة القسمة"),
        ("sin²θ+cos²θ=1 (اسم المتطابقة)","متطابقة فيثاغورس","متطابقة التتام","متطابقة المقلوب"),
        ("cosθ secθ cotθ","cotθ","tanθ","cscθ"),
        ("1−tanθ sinθ cosθ","cos²θ","sin²θ","sec²θ"),
        ("tanθ cscθ","secθ","cotθ","cscθ"),
        ("sinθ+cosθ cotθ","cscθ","secθ","sinθ"),
        ("cosθ(1+tan²θ)","secθ","cosθ","cscθ"),
        ("cosθ/(secθ+tanθ)","1−sinθ","1+sinθ","sin²θ"),
        ("secθ/(cotθ+tanθ)","sinθ","cosθ","tanθ"),
        ("(cot²θ−csc²θ)/(tan²θ−sec²θ)","1","−1","tan²θ"),
        ("(cotθ+1)²−2cotθ","csc²θ","sec²θ","cot²θ"),
        ("cosθ cscθ cotθ","(1−sin²θ)/sin²θ","(1+sin²θ)/sin²θ","(1−sin²θ)/sinθ"),
        ("1/(1+cosθ)","csc²θ−cotθ cscθ","csc²θ+cotθ cscθ","sec²θ"),
        ("5/(secθ+tanθ)","5(secθ−tanθ)","5(secθ+tanθ)","5cosθ"),
        ("cosθ cotθ/(secθ+tanθ)+sinθ/(secθ−tanθ)","cotθ(1−sinθ)+tanθ(1+sinθ)","cotθ(1+sinθ)+tanθ(1−sinθ)","tanθ+cotθ"),
        ("5/(secθ+1)","5cotθ cscθ(1−cosθ)","5cotθ cscθ(1+cosθ)","5secθ"),
        ("cot²θ−tan²θ","(1−2sin²θ)/(sin²θ(1−sin²θ))","1/(sin²θ(1−sin²θ))","sin²θ/(1−sin²θ)"),
        ("−gx²/(2v₀²cos²θ)+x sinθ/cosθ","−gx²(1+tan²θ)/(2v₀²)+x tanθ","−gx² tan²θ/(2v₀²)+x tanθ","−gx²(1−tan²θ)/(2v₀²)+x tanθ"),
        ("ln|sinθ|−ln|cosθ|","ln|tanθ|","ln|cotθ|","ln|sinθ cosθ|"),
        ("ln|secθ|−ln|cosθ|","ln(sec²θ)","ln(cos²θ)","0"),
        ("ln(cot²θ+1)+ln|secθ|","ln(csc²θ |secθ|)","ln(sec²θ |cscθ|)","ln(cot²θ |secθ|)"),
        ("ln(sec²θ−tan²θ)−ln(1−cos²θ)","ln(csc²θ)","ln(sec²θ)","ln(sin²θ)"),
        ("(1−sin²θ)/(sin²θ−cos²θ)","cos²θ/(1−2cos²θ)","csc²θ−tan²θ","tan²θ"),
        ("sinθ","tanθ cosθ","cotθ cosθ","cosθ secθ"),
        ("cosθ","cotθ sinθ","tanθ sinθ","sinθ cscθ"),
        ("tanθ","sinθ/cosθ","cosθ/sinθ","cosθ secθ"),
        ("(x²−4)/(x+2)+((x+1)²−4)/(x+3)+((x+2)²−4)/(x+4)","3x−3","3x+3","3x−6"),
        ("tanθ إذا sinθ=m و0<θ<π/2","m/√(1−m²)","√(1−m²)/m","m/(1−m²)"),
        ("E=Icosθ/R²؛ اعزل cosθ","ER²/I","EI/R²","I/(ER²)"),
        ("tanθ sinθ","secθ−cosθ","cscθ−sinθ","secθ+cosθ"),
        ("secθ cscθ−cotθ","tanθ","cotθ","sinθ"),
        ("secθ−tanθ sinθ","cosθ","secθ","sinθ"),
        ("sin²θ cosθ−sin(π/2−θ)","−cos³θ","−sin³θ","cos³θ"),
        ("−csc(π/2−θ)−tan²θ secθ","−sec³θ","−secθ","−csc³θ"),
        ("sinθ cosθ/(1−sinθ)−(1+sinθ)/cosθ","−cosθ","cosθ","−sinθ"),
        ("cosθ/(1+sinθ)+(1+sinθ)/cosθ","2secθ","2cscθ","secθ"),
        ("cscθ/(1+secθ)+cscθ/(1−secθ)","−2cot²θ cscθ","2cot²θ cscθ","−2tan²θ cscθ"),
        ("cos²θ/(1−sinθ)","1+sinθ","1−sinθ","1+cosθ"),
        ("cscθ secθ−tanθ","cotθ","tanθ","cscθ"),
        ("cscθ−cosθ cotθ","sinθ","cosθ","cscθ"),
        ("secθ cotθ−sinθ","cos²θ cscθ","sin²θ secθ","cosθ cscθ"),
        ("(tanθ+sinθ secθ)/(cscθ tanθ)","2sinθ","2cosθ","2tanθ"),
        ("(1−sin²θ)/(csc²θ−1)","sin²θ","cos²θ","tan²θ"),
        ("(cscθ cosθ+cotθ)/(secθ cotθ)","2cosθ","2sinθ","2secθ"),
        ("(secθ cscθ−tanθ)/(secθ cscθ)","cos²θ","sin²θ","sec²θ"),
        ("sec²θ/(cot²θ+1)","tan²θ","cot²θ","sec²θ"),
        ("cotθ−csc²θ cotθ","−cot³θ","−tan³θ","cot³θ"),
        ("cotθ−cos³θ cscθ","cosθ sinθ","cos²θ","sinθ"),
        ("cosθ/(secθ+1)+cosθ/(secθ−1)","2cot²θ","2tan²θ","cot²θ"),
        ("(1−cosθ)/tanθ+sinθ/(1+cosθ)","sinθ","cosθ","tanθ"),
        ("1/(secθ+1)+1/(secθ−1)","2cosθ csc²θ","2sinθ sec²θ","2cotθ"),
        ("sinθ/(cscθ+1)+sinθ/(cscθ−1)","2tan²θ","2cot²θ","tan²θ"),
        ("sinθ/(cscθ−cotθ)","1+cosθ","1−cosθ","1+sinθ"),
        ("cscθ/(1−sinθ)","sec²θ(cscθ+1)","sec²θ(cscθ−1)","csc²θ(secθ+1)"),
        ("cotθ/(secθ−tanθ)","cscθ+1","cscθ−1","secθ+1"),
        ("cotθ/(1+sinθ)","secθ(cscθ−1)","secθ(cscθ+1)","cscθ(secθ−1)"),
        ("3tanθ/(1−cosθ)","3cscθ(secθ+1)","3cscθ(secθ−1)","3secθ(cscθ+1)"),
        ("2sinθ/(cotθ+cscθ)","2(1−cosθ)","2(1+cosθ)","2(1−sinθ)"),
        ("sinθ/(1−secθ)","−cotθ(1+cosθ)","cotθ(1+cosθ)","−cotθ(1−cosθ)"),
        ("cot²θ cosθ/(cscθ−1)","cotθ(1+sinθ)","cotθ(1−sinθ)","tanθ(1+sinθ)"),
        ("sinθ tanθ/(cosθ+1)","secθ−1","secθ+1","cscθ−1"),
        ("tanθ−cscθ secθ","−cotθ","cotθ","−tanθ"),
        ("cosθ+tanθ sinθ","secθ","cscθ","cosθ"),
        ("cscθ tan²θ−sec²θ cscθ","−cscθ","cscθ","−secθ"),
        ("secθ cscθ−cosθ cscθ","tanθ","cotθ","secθ"),
        ("sinθ cscθ/cotθ","tanθ","cotθ","secθ"),
        ("(tan²θ csc²θ−1)/sec²θ","sin²θ","cos²θ","tan²θ"),
        ("secθ(1−cos²θ)/sinθ","tanθ","cotθ","sinθ"),
        ("tanθ cos²θ","sinθ cosθ","sin²θ","cos²θ"),
        ("csc²θ−cot²θ","1","−1","sin²θ"),
        ("cosθ cscθ/tanθ","cot²θ","tan²θ","cotθ"),
        ("secθ tan²θ+secθ","sec³θ","sec²θ","csc³θ"),
        ("cos(π/2−θ)cotθ","cosθ","sinθ","cotθ"),
        ("cotθ secθ","cscθ","secθ","tanθ"),
        ("sinθ(1+cot²θ)","cscθ","secθ","sinθ"),
        ("sin(π/2−θ)secθ","1","−1","tanθ"),
        ("cos(−θ)/sin(−θ)","−cotθ","cotθ","−tanθ"),
        ("(1−sin²θ)/sin²θ","cot²θ","tan²θ","sec²θ"),
        ("tanθ cscθ","secθ","cscθ","cotθ"),
        ("1/sin²θ−cos²θ/sin²θ","1","−1","cot²θ"),
        ("3(csc²θ−cot²θ)","3","1","−3"),
        ("(1+sinθ)(1−sinθ)","cos²θ","sin²θ","1"),
        ("3−3sin²θ","3cos²θ","3sin²θ","cos²θ"),
        ("tan(π/2−θ)secθ/(1−csc²θ)","−sinθ sec²θ","−cosθ csc²θ","sinθ sec²θ"),
        ("(cos(π/2−θ)−1)/(1+sin(−θ))","−1","1","tanθ"),
        ("(secθ sinθ+cos(π/2−θ))/(1+secθ)","sinθ","cosθ","tanθ"),
        ("cotθ cosθ/(tan(−θ)sin(π/2−θ))","−cot²θ","cot²θ","−tan²θ"),
        ("sec²θ−tan²θ","1","−1","tan²θ")
    ];
    private static int G11IdIndex(int a,int b,int m,int t)=>(a*13+b*7+m+t)%G11IdBank.Length;
    private static (int J,int K,int L) G11IdIndices(int a,int b,int m,int t)
    {
        int j=m,k=(j+1+t%5)%6,l=(k+1+a%5)%6;
        if(l==j)l=(l+1)%6;
        if(l==k)l=(l+1)%6;
        if(l==j)l=(l+1)%6;
        return(j,k,l);
    }
    private static string G11IdPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];
        var q=G11GtPoint(a,b,m);var r=G11GtSquares(q.X,q.Y,q.R);var j=G11IdIndices(a,b,m,t);
        int qd=q.X>0?(q.Y>0?1:4):(q.Y>0?2:3),i=G11IdIndex(a,b,m,t),rot=(a+b+t)%3;var z=G11IdBank[i];var choices=new[]{z.Answer,z.D1,z.D2};
        int cof=new[]{1,0,5,4,3,2}[m],sg=(m is 0 or 2 or 3 or 5)?-1:1;
        string raw=G11GtRender(r[cof]);
        return G11IdName(f) switch{
          "signed_ratio_target"=>$"إذا {G11RtNames[j.J]}θ={G11GtRender(r[j.J])} وكانت θ في الربع {qd}، أوجد {G11RtNames[j.K]}θ بدقة.",
          "signed_ratio_pair"=>$"إذا {G11RtNames[j.J]}θ={G11GtRender(r[j.J])} وكانت θ في الربع {qd}، أوجد {G11RtNames[j.K]}θ ثم {G11RtNames[j.L]}θ بدقة.",
          "cofunction_shift_value"=>$"إذا {G11RtNames[cof]}θ={raw}، أوجد {G11RtNames[m]}(θ−π/2) بدقة.",
          "symbolic_identity_choice"=>$"اختر الإجابة المكافئة أو المصطلح الصحيح لـ {z.Expr} على المجال المشترك؛ 1: {choices[(3-rot)%3]}؛ 2: {choices[(4-rot)%3]}؛ 3: {choices[(5-rot)%3]}. أدخل رقم الاختيار.",
          "review_probability_add_count"=>$"وعاء فيه {a*b} كرة صفراء و{3*a*b} كرة غير صفراء. كم صفراء نضيف حتى يصبح احتمال الصفراء ضعف احتماله الأصلي؟",
          "review_subset_relation"=>$"A={{{a},{a+b}}}، B={{{a},{(m%2==0?a+b:a+b+1)},{a+b+2}}}. هل A مجموعة جزئية من B؟ أدخل 1 لنعم أو 0 للا.",
          _=>m switch{
            0=>$"في نموذج I=I₀−I₀/csc²θ، إذا θ=60° فأوجد I/I₀ بدقة.",
            1=>$"في نموذج B=F cscθ/(Iℓ)، حيث B={a}, I={b}, ℓ={t}, sinθ=1/2، أوجد F.",
            2=>$"إذا e=W secθ/(AS)، حيث e=1/2، A={a}, S={b}, cosθ=1/2، أوجد W.",
            3=>$"إذا mg sinθ−μN=0 وN=mg cosθ وtanθ={a}/{b}، أوجد μ.",
            4=>$"إذا secθ=I/(ER²)، وI={a*b}, R={b}, cosθ=1/2، أوجد E بدقة.",
            _=>$"في نموذج h=({a}+{b})/(1+tan²θ)، حيث cosθ=1/2، أوجد h بدقة."}};
    }
    private static string G11IdSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];var q=G11GtPoint(a,b,m);var r=G11GtSquares(q.X,q.Y,q.R);var j=G11IdIndices(a,b,m,t);
        int cof=new[]{1,0,5,4,3,2}[m],sg=(m is 0 or 2 or 3 or 5)?-1:1;
        var v=r[cof];string Q(long n,long d)=>UaeG10TrigScalar.Rational(n,d);
        return G11IdName(f) switch{
          "signed_ratio_target"=>G11GtRender(r[j.K]),
          "signed_ratio_pair"=>G11GtRender(r[j.K])+","+G11GtRender(r[j.L]),
          "cofunction_shift_value"=>G11GtRender((v.N,v.D,sg*v.S)),
          "symbolic_identity_choice"=>((a+b+t)%3+1).ToString(CultureInfo.InvariantCulture),
          "review_probability_add_count"=>(2*a*b).ToString(CultureInfo.InvariantCulture),
          "review_subset_relation"=>(m%2==0?"1":"0"),
          _=>m switch{0=>"1/4",1=>Q((long)a*b*t,2),2=>Q(a*b,4),3=>Q(a,b),4=>Q(a,2*b),_=>Q(a+b,4)}};
    }
    private static bool G11IdVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        int a=p["a"],b=p["b"],m=p["m"],t=p["t"];var q=G11GtPoint(a,b,m);var r=G11GtSquares(q.X,q.Y,q.R);var j=G11IdIndices(a,b,m,t);var z=G11RtSlots(raw);
        bool E(long n,long d=1)=>z.Length==1&&UaeG10TrigScalar.Matches(n,d,z[0]);
        int cof=new[]{1,0,5,4,3,2}[m],sg=(m is 0 or 2 or 3 or 5)?-1:1;var v=r[cof];
        switch(G11IdName(f)){
          case "signed_ratio_target":return z.Length==1&&G11GtMatch(z[0],r[j.K]);
          case "signed_ratio_pair":return z.Length==2&&G11GtMatch(z[0],r[j.K])&&G11GtMatch(z[1],r[j.L]);
          case "cofunction_shift_value":return z.Length==1&&G11GtMatch(z[0],(v.N,v.D,sg*v.S));
          case "symbolic_identity_choice":
            int rot=(a+b+t)%3;
            for(int i=1;i<=3;i++)if(E(i))return (i-1+3-rot)%3==0;
            return false;
          case "review_probability_add_count":return z.Length==1&&LogPropParse(z[0],out long yn,out long yd)&&yd>0&&yn>=0&&yn%yd==0&&2*(a*b+yn/yd)==4*a*b+yn/yd;
          case "review_subset_relation":var setB=new HashSet<int>{a,m%2==0?a+b:a+b+1,a+b+2};return E(new[]{a,a+b}.All(setB.Contains)?1:0);
          default:return m switch{0=>E(1,4),1=>E((long)a*b*t,2),2=>E((long)a*b,4),3=>E(a,b),4=>E((long)a*b,2L*b*b),_=>E(a+b,4)};
        }
    }

    private const string G11PrPrefix="uae.g11.unified.u10.l02.";
    private static bool G11PrSupports(string? f)=>f==G11PrPrefix+"proof_step_choice";
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11PrBank=[
        ("بسّط 2((csc²θ−1)/csc²θ)","2(cos²θ)","−(2(cos²θ))","(2(cos²θ))+1"),
        ("بسّط 2(sec²θ cot²θ−1)","2(cot²θ)","−(2(cot²θ))","(2(cot²θ))+1"),
        ("بسّط 2(secθ cscθ tanθ−1)","2(tan²θ)","−(2(tan²θ))","(2(tan²θ))+1"),
        ("بسّط 2(1/(cscθ+cotθ)+1/(cscθ−cotθ))","2(2cscθ)","−(2(2cscθ))","(2(2cscθ))+1"),
        ("بسّط 2(cosθ/(1+sinθ)+cosθ/(1−sinθ))","2(2secθ)","−(2(2secθ))","(2(2secθ))+1"),
        ("بسّط 2(sinθ/(1−cosθ))","2(cscθ+cotθ)","−(2(cscθ+cotθ))","(2(cscθ+cotθ))+1"),
        ("بسّط 2(tanθ/(secθ+1))","2(cscθ−cotθ)","−(2(cscθ−cotθ))","(2(cscθ−cotθ))+1"),
        ("بسّط 2(cotθ secθ csc²θ−cot³θ secθ)","2(cscθ)","−(2(cscθ))","(2(cscθ))+1"),
        ("بسّط 2(sin²θ tan²θ csc²θ+cos²θ tan²θ csc²θ)","2(sec²θ)","−(2(sec²θ))","(2(sec²θ))+1"),
        ("بسّط 2(tan²θ/(1+secθ))","2((1−cosθ)/cosθ)","−(2((1−cosθ)/cosθ))","(2((1−cosθ)/cosθ))+1"),
        ("بسّط 2(sec⁴θ−sec²θ)","2(tan⁴θ+tan²θ)","−(2(tan⁴θ+tan²θ))","(2(tan⁴θ+tan²θ))+1"),
        ("بسّط 2(cosθ/(secθ−1))","2((cosθ+1)/tan²θ)","−(2((cosθ+1)/tan²θ))","(2((cosθ+1)/tan²θ))+1"),
        ("بسّط 2((cotθ tan²θ+cotθ)/secθ)","2(cscθ)","−(2(cscθ))","(2(cscθ))+1"),
        ("هل (cosθ+1)/tan²θ=cosθ/(secθ+1) متطابقة؟","لا؛ توجد قيمة مضادة في المجال","نعم لكل θ في المجال","نعم لأن الطرفين مربعان"),
        ("هل (cosθ+1)/sec²θ=cosθ/(secθ−1) متطابقة؟","لا؛ توجد قيمة مضادة في المجال","نعم لكل θ في المجال","نعم لأن الطرفين مربعان"),
        ("بسّط 2((sec²θ−1)cos²θ)","2(sin²θ)","−(2(sin²θ))","(2(sin²θ))+1"),
        ("بسّط 3(sec²θ(1−cos²θ))","3(tan²θ)","−(3(tan²θ))","(3(tan²θ))+1"),
        ("بسّط sinθ−sinθ cos²θ","sin³θ","−(sin³θ)","(sin³θ)+1"),
        ("بسّط 2(cscθ−cosθ cotθ)","2(sinθ)","−(2(sinθ))","(2(sinθ))+1"),
        ("بسّط 3(cot²θ csc²θ−cot²θ)","3(cot⁴θ)","−(3(cot⁴θ))","(3(cot⁴θ))+1"),
        ("بسّط tanθ csc²θ−tanθ","cotθ","−(cotθ)","(cotθ)+1"),
        ("بسّط 2(secθ/sinθ−sinθ/cosθ)","2(cotθ)","−(2(cotθ))","(2(cotθ))+1"),
        ("بسّط 3(sinθ/(1−cosθ)+(1−cosθ)/sinθ)","3(2cscθ)","−(3(2cscθ))","(3(2cscθ))+1"),
        ("بسّط cosθ/(1+sinθ)+tanθ","secθ","−(secθ)","(secθ)+1"),
        ("بسّط 2(sinθ/(1−cotθ)+cosθ/(1−tanθ))","2(sinθ+cosθ)","−(2(sinθ+cosθ))","(2(sinθ+cosθ))+1"),
        ("بسّط 3(1/(1−tan²θ)+1/(1−cot²θ))","3(1)","−(3(1))","(3(1))+1"),
        ("بسّط 1/(cscθ+1)+1/(cscθ−1)","2sec²θ sinθ","−(2sec²θ sinθ)","(2sec²θ sinθ)+1"),
        ("بسّط 2((cscθ−cotθ)(cscθ+cotθ))","2(1)","−(2(1))","(2(1))+1"),
        ("بسّط 3(cos⁴θ−sin⁴θ)","3(cos²θ−sin²θ)","−(3(cos²θ−sin²θ))","(3(cos²θ−sin²θ))+1"),
        ("بسّط 1/(1−sinθ)+1/(1+sinθ)","2sec²θ","−(2sec²θ)","(2sec²θ)+1"),
        ("بسّط 2(cosθ/(1+sinθ)+cosθ/(1−sinθ))","2(2secθ)","−(2(2secθ))","(2(2secθ))+1"),
        ("بسّط 3(csc⁴θ−cot⁴θ)","3(2cot²θ+1)","−(3(2cot²θ+1))","(3(2cot²θ+1))+1"),
        ("بسّط (csc²θ+2cscθ−3)/(csc²θ−1)","(cscθ+3)/(cscθ+1)","−((cscθ+3)/(cscθ+1))","((cscθ+3)/(cscθ+1))+1"),
        ("بسّط 3((cscθ+cotθ)(1−cosθ))","3(sinθ)","−(3(sinθ))","(3(sinθ))+1"),
        ("بسّط tan²θ−sin²θ","sin²θ tan²θ","−(sin²θ tan²θ)","(sin²θ tan²θ)+1"),
        ("بسّط 2((1−tan²θ)/(1−cot²θ))","2((cos²θ−1)/cos²θ)","−(2((cos²θ−1)/cos²θ))","(2((cos²θ−1)/cos²θ))+1"),
        ("بسّط 3((1+cscθ)/secθ)","3(cosθ+cotθ)","−(3(cosθ+cotθ))","(3(cosθ+cotθ))+1"),
        ("بسّط (cscθ−cotθ)²","(1−cosθ)/(1+cosθ)","−((1−cosθ)/(1+cosθ))","((1−cosθ)/(1+cosθ))+1"),
        ("بسّط 2((1+tan²θ)/(1−tan²θ))","2(1/(2cos²θ−1))","−(2(1/(2cos²θ−1)))","(2(1/(2cos²θ−1)))+1"),
        ("بسّط 3(tan²θ cos²θ)","3(1−cos²θ)","−(3(1−cos²θ))","(3(1−cos²θ))+1"),
        ("بسّط secθ−cosθ","tanθ sinθ","−(tanθ sinθ)","(tanθ sinθ)+1"),
        ("بسّط 2(1−tan⁴θ)","2(2sec²θ−sec⁴θ)","−(2(2sec²θ−sec⁴θ))","(2(2sec²θ−sec⁴θ))+1"),
        ("بسّط 3((cscθ−cotθ)²)","3((1−cosθ)/(1+cosθ))","−(3((1−cosθ)/(1+cosθ)))","(3((1−cosθ)/(1+cosθ)))+1"),
        ("بسّط (1+tanθ)/(sinθ+cosθ)","secθ","−(secθ)","(secθ)+1"),
        ("بسّط 2((2+cscθ secθ)/(cscθ secθ))","2((sinθ+cosθ)²)","−(2((sinθ+cosθ)²))","(2((sinθ+cosθ)²))+1"),
        ("بسّط 2((tanθ+1)/(tanθ−1))","2((1+cotθ)/(1−cotθ))","−(2((1+cotθ)/(1−cotθ)))","(2((1+cotθ)/(1−cotθ)))+1"),
        ("بسّط 3(secθ+tanθ)","3(1/(secθ−tanθ))","−(3(1/(secθ−tanθ)))","(3(1/(secθ−tanθ)))+1"),
        ("بسّط sec²θ−2secθ tanθ+tan²θ","(1−sinθ)/(1+sinθ)","−((1−sinθ)/(1+sinθ))","((1−sinθ)/(1+sinθ))+1"),
        ("بسّط 2((cot²θ−1)/(1+cot²θ))","2(1−2sin²θ)","−(2(1−2sin²θ))","(2(1−2sin²θ))+1"),
        ("بسّط (cotθ−tanθ)/(tanθ+cotθ)","cos²θ−sin²θ","−(cos²θ−sin²θ)","(cos²θ−sin²θ)+1"),
        ("بسّط 2(√(sinθ tanθ/secθ))","2(|sinθ|)","−(2(|sinθ|))","(2(|sinθ|))+1"),
        ("بسّط 3(√((secθ−1)/(secθ+1)))","3(|(secθ−1)/tanθ|)","−(3(|(secθ−1)/tanθ|))","(3(|(secθ−1)/tanθ|))+1"),
        ("بسّط ln|cscθ+cotθ|+ln|cscθ−cotθ|","0","2","−2"),
        ("بسّط 2(ln|cotθ|+ln|tanθ cosθ|)","2(ln|cosθ|)","−(2(ln|cosθ|))","(2(ln|cosθ|))+1"),
        ("بسّط 3(sec⁴θ−tan⁴θ)","3(sec²θ+tan²θ)","−(3(sec²θ+tan²θ))","(3(sec²θ+tan²θ))+1"),
        ("بسّط sin⁴θ−cos⁴θ−1","−2cos²θ","−(−2cos²θ)","(−2cos²θ)+1"),
        ("بسّط 2(sec⁴θ−tan⁴θ−sec²θ)","2(sec²θ sin²θ)","−(2(sec²θ sin²θ))","(2(sec²θ sin²θ))+1"),
        ("بسّط 3(sec⁶θ−tan⁶θ)","3(3sec²θ tan²θ+1)","−(3(3sec²θ tan²θ+1))","(3(3sec²θ tan²θ+1))+1"),
        ("بسّط sec⁴θ","1+2tan²θ+tan⁴θ","−(1+2tan²θ+tan⁴θ)","(1+2tan²θ+tan⁴θ)+1"),
        ("بسّط 2(sec²θ csc²θ)","2(sec²θ+csc²θ)","−(2(sec²θ+csc²θ))","(2(sec²θ+csc²θ))+1"),
        ("بسّط cosh²x−sinh²x","1","2","−2"),
        ("بسّط 2(sinh(−x))","2(−sinh x)","−(2(−sinh x))","(2(−sinh x))+1"),
        ("بسّط 3(1−tanh²x)","3(sech²x)","−(3(sech²x))","(3(sech²x))+1"),
        ("بسّط cosh(−x)","cosh x","−(cosh x)","(cosh x)+1"),
        ("بسّط 2(secθ/cosθ−tanθ secθ/cscθ)","2(1)","−(2(1))","(2(1))+1"),
        ("بسّط (tanθ+secθ)(1−sinθ)","cosθ","−(cosθ)","(cosθ)+1"),
        ("هل (tanθ−secθ)/(tanθ+secθ)=(tan²θ−1)/sec²θ متطابقة؟","لا؛ توجد قيمة مضادة في المجال","نعم لكل θ في المجال","نعم لأن الطرفين مربعان"),
        ("هل secθ−cos²θ cscθ=tanθ secθ متطابقة؟","لا؛ توجد قيمة مضادة في المجال","نعم لكل θ في المجال","نعم لأن الطرفين مربعان"),
        ("هل secθ cosθ/cot²θ−1/(tan²θ−sin²θ tan²θ)=−1 متطابقة؟","لا؛ توجد قيمة مضادة في المجال","نعم لكل θ في المجال","نعم لأن الطرفين مربعان"),
        ("tan²θ/sec²θ","sin²θ","cos²θ","tan²θ"),
        ("بسّط 2(2p(1−sin²θ)secθ)","2(2p cosθ)","−(2(2p cosθ))","(2(2p cosθ))+1"),
        ("بسّط 2(I₀−I₀/(1+cot²θ))","2(I₀cos²θ)","−(2(I₀cos²θ))","(2(I₀cos²θ))+1"),
        ("cosθ cscθ","cotθ","(cotθ)+1","(cotθ)−1"),
        ("tanθ cotθ","1","(1)+1","(1)−1"),
        ("sinθ cotθ","cosθ","(cosθ)+1","(cosθ)−1"),
        ("cosθ cscθ/tanθ","cot²θ","(cot²θ)+1","(cot²θ)−1"),
        ("sinθ cscθ/cotθ","tanθ","(tanθ)+1","(tanθ)−1"),
        ("(1−cos²θ)/sin²θ","1","(1)+1","(1)−1"),
        ("(secθ+cscθ)/(1+tanθ)","cscθ","(cscθ)+1","(cscθ)−1"),
        ("(1−sin²θ)/cosθ","cosθ","(cosθ)+1","(cosθ)−1"),
        ("sinθ+cotθ cosθ","cscθ","(cscθ)+1","(cscθ)−1"),
        ("بسّط 3(sin²θ/(1−cosθ))","3(1+cosθ)","−(3(1+cosθ))","(3(1+cosθ))+1"),
        ("بسّط 3(cot²θ−cos²θ)","3(cot²θ cos²θ)","−(3(cot²θ cos²θ))","(3(cot²θ cos²θ))+1"),
        ("بسّط 3(cosθ cscθ/tanθ)","3(cot²θ)","−(3(cot²θ))","(3(cot²θ))+1"),
        ("بسّط 3(tan²θ(cot²θ−cos²θ))","3(cos²θ)","−(3(cos²θ))","(3(cos²θ))+1"),
        ("بسّط 3(1−tan⁴θ)","3(2sec²θ−sec⁴θ)","−(3(2sec²θ−sec⁴θ))","(3(2sec²θ−sec⁴θ))+1"),
        ("بسّط 3(csc²θ−cot²θ)","3(cotθ tanθ)","−(3(cotθ tanθ))","(3(cotθ tanθ))+1"),
        ("بسّط 2(cotθ+tanθ)","2(sec²θ/tanθ)","−(2(sec²θ/tanθ))","(2(sec²θ/tanθ))+1"),
        ("بسّط 3(cos²θ)","3((1+sinθ)(1−sinθ))","−(3((1+sinθ)(1−sinθ)))","(3((1+sinθ)(1−sinθ)))+1"),
        ("بسّط secθ/(tanθ+cotθ)","sinθ","−(sinθ)","(sinθ)+1"),
        ("بسّط 2(tan²θ)","2((1−cos²θ)/cos²θ)","−(2((1−cos²θ)/cos²θ))","(2((1−cos²θ)/cos²θ))+1"),
        ("بسّط 3(tan²θ csc²θ)","3(1+tan²θ)","−(3(1+tan²θ))","(3(1+tan²θ))+1"),
        ("بسّط tan²θ","(secθ+1)(secθ−1)","−((secθ+1)(secθ−1))","((secθ+1)(secθ−1))+1"),
        ("بسّط 2((tan²θ+1)/tan²θ)","2(csc²θ)","−(2(csc²θ))","(2(csc²θ))+1"),
        ("بسّط 3(cos²θ+tan²θ cos²θ)","3(1)","−(3(1))","(3(1))+1"),
        ("بسّط cotθ(cotθ+tanθ)","csc²θ","−(csc²θ)","(csc²θ)+1"),
        ("بسّط 2(1+sec²θ sin²θ)","2(sec²θ)","−(2(sec²θ))","(2(sec²θ))+1"),
        ("بسّط 3(sinθ secθ cotθ)","3(1)","−(3(1))","(3(1))+1"),
        ("بسّط (1−cosθ)/(1+cosθ)","(cscθ−cotθ)²","−((cscθ−cotθ)²)","((cscθ−cotθ)²)+1"),
        ("بسّط 2((1−2cos²θ)/(sinθ cosθ))","2(tanθ−cotθ)","−(2(tanθ−cotθ))","(2(tanθ−cotθ))+1"),
        ("بسّط 3(secθ/cscθ)","3(tanθ)","−(3(tanθ))","(3(tanθ))+1"),
        ("بسّط sinθ cotθ","cosθ","−(cosθ)","(cosθ)+1"),
        ("بسّط 2((sinθ−1)(tanθ+secθ))","2(−cosθ)","−(2(−cosθ))","(2(−cosθ))+1"),
        ("بسّط 3(cosθ cos(−θ)−sinθ sin(−θ))","3(1)","−(3(1))","(3(1))+1"),
        ("بسّط 2(secθ−tanθ)","2((1−sinθ)/cosθ)","−(2((1−sinθ)/cosθ))","(2((1−sinθ)/cosθ))+1"),
        ("بسّط 3((1+tanθ)/(sinθ+cosθ))","3(secθ)","−(3(secθ))","(3(secθ))+1"),
        ("بسّط secθ cscθ","tanθ+cotθ","−(tanθ+cotθ)","(tanθ+cotθ)+1"),
        ("بسّط 2((2sin²θ−1)/(sinθ−cosθ))","2(sinθ+cosθ)","−(2(sinθ+cosθ))","(2(sinθ+cosθ))+1"),
        ("بسّط 3((2+secθ cscθ)/(secθ cscθ))","3((sinθ+cosθ)²)","−(3((sinθ+cosθ)²))","(3((sinθ+cosθ)²))+1"),
        ("بسّط cosθ/(1−sinθ)","(1+sinθ)/cosθ","−((1+sinθ)/cosθ)","((1+sinθ)/cosθ)+1"),
        ("بسّط 2(cot²θ/(cscθ+1))","2(cscθ−1)","−(2(cscθ−1))","(2(cscθ−1))+1"),
        ("بسّط 3(cosθ cotθ)","3(cscθ−sinθ)","−(3(cscθ−sinθ))","(3(cscθ−sinθ))+1"),
        ("بسّط sinθ cosθ tanθ+cos²θ","1","2","−2"),
        ("بسّط 2((cscθ−cotθ)²)","2((1−cosθ)/(1+cosθ))","−(2((1−cosθ)/(1+cosθ)))","(2((1−cosθ)/(1+cosθ)))+1"),
        ("بسّط 3(cot²θ+sinθ cscθ)","3(csc²θ)","−(3(csc²θ))","(3(csc²θ))+1"),
        ("بسّط (secθ−cscθ)/(cscθ secθ)","sinθ−cosθ","−(sinθ−cosθ)","(sinθ−cosθ)+1"),
        ("بسّط 2(sin²θ+cos²θ)","2(sec²θ−tan²θ)","−(2(sec²θ−tan²θ))","(2(sec²θ−tan²θ))+1"),
        ("بسّط 3(secθ−cosθ)","3(tanθ sinθ)","−(3(tanθ sinθ))","(3(tanθ sinθ))+1"),
        ("بسّط (3sinθ+2cosθ)/(sinθ cosθ)","3secθ+2cscθ","−(3secθ+2cscθ)","(3secθ+2cscθ)+1"),
        ("بسّط g tanθ/(ω² sinθ)","g secθ/ω²","−(g secθ/ω²)","(g secθ/ω²)+1"),
        ("tanθ إذا sinθ=1/4 وθ حادة","1/√15","√15","1/4"),
        ("cot(−θ)tan(−θ)","1","(1)+1","(1)−1"),
        ("sinθ csc(−θ)","−1","(−1)+1","(−1)−1"),
        ("sin²(−θ)+cos²(−θ)","1","(1)+1","(1)−1"),
        ("sec(−θ)cos(−θ)","1","(1)+1","(1)−1"),
        ("sec²(−θ)−tan²(−θ)","1","(1)+1","(1)−1"),
        ("cot(−θ)cot(π/2−θ)","−1","(−1)+1","(−1)−1"),
        ("tan(π/2−θ)cscθ/csc²θ","cosθ","(cosθ)+1","(cosθ)−1"),
        ("(1+tanθ)/(1+cotθ)","tanθ","(tanθ)+1","(tanθ)−1"),
        ("(sec²θ+csc²θ)−(tan²θ+cot²θ)","2","(2)+1","(2)−1"),
        ("(sec²θ−tan²θ)/(cos²θ+sin²θ)","1","(1)+1","(1)−1"),
        ("tanθ cosθ","sinθ","(sinθ)+1","(sinθ)−1"),
        ("cotθ tanθ","1","(1)+1","(1)−1"),
        ("secθ sin(π/2−θ)","1","(1)+1","(1)−1"),
        ("(1+tan²θ)/csc²θ","tan²θ","(tan²θ)+1","(tan²θ)−1"),
        ("بسّط −gx²/(2v₀²cos²θ)+x sinθ/cosθ","−gx²(1+tan²θ)/(2v₀²)+x tanθ","−(−gx²(1+tan²θ)/(2v₀²)+x tanθ)","(−gx²(1+tan²θ)/(2v₀²)+x tanθ)+1"),
        ("sin²θ","1−cos²θ","1+cos²θ","cos²θ"),
        ("tan²θ/sec²θ","sin²θ","cos²θ","tan²θ"),
        ("x/√(1+9x²) إذا x=tanθ/3 وcosθ>0","sinθ/3","cosθ/3","tanθ/3"),
        ("√(1−cos²θ)","|sinθ|","sinθ لكل θ","cosθ"),
        ("بسّط 2(sinθ/(1+cosθ)+(1+cosθ)/sinθ)","2(2cscθ)","−(2(2cscθ))","(2(2cscθ))+1"),
        ("بسّط 2(sinθ/(1−cosθ)+sinθ/(1+cosθ))","2(2cscθ)","−(2(2cscθ))","(2(2cscθ))+1"),
        ("بسّط 2(cosθ/secθ+sinθ/cscθ)","2(1)","−(2(1))","(2(1))+1"),
        ("بسّط 2(cotθ/(1+cscθ)+(1+cscθ)/cotθ)","2(2secθ)","−(2(2secθ))","(2(2secθ))+1"),
        ("بسّط 2(cosθ/(1−sinθ))","2((1+sinθ)/cosθ)","−(2((1+sinθ)/cosθ))","(2((1+sinθ)/cosθ))+1"),
        ("بسّط 2(cot²θ/(1+cscθ))","2(cscθ−1)","−(2(cscθ−1))","(2(cscθ−1))+1"),
        ("بسّط 2(secθ/tanθ+cscθ/cotθ)","2(secθ+cscθ)","−(2(secθ+cscθ))","(2(secθ+cscθ))+1"),
        ("بسّط 2((secθ+cscθ)/(1+tanθ))","2(cscθ)","−(2(cscθ))","(2(cscθ))+1"),
        ("بسّط 2(cotθ cscθ+secθ)","2(csc²θ secθ)","−(2(csc²θ secθ))","(2(csc²θ secθ))+1"),
        ("بسّط 2(sinθ/(sinθ+cosθ))","2(tanθ/(1+tanθ))","−(2(tanθ/(1+tanθ)))","(2(tanθ/(1+tanθ)))+1"),
        ("بسّط 2(cos⁴θ−sin⁴θ)","2((1−tan²θ)/sec²θ)","−(2((1−tan²θ)/sec²θ))","(2((1−tan²θ)/sec²θ))+1"),
        ("بسّط 2((1+cosθ)/sinθ)","2(sinθ/(1−cosθ))","−(2(sinθ/(1−cosθ)))","(2(sinθ/(1−cosθ)))+1"),
        ("بسّط 2((1+sinθ)/sinθ)","2(cot²θ/(cscθ−1))","−(2(cot²θ/(cscθ−1)))","(2(cot²θ/(cscθ−1)))+1"),
        ("بسّط 2((1+tanθ)/(1+cotθ))","2(sinθ/cosθ)","−(2(sinθ/cosθ))","(2(sinθ/cosθ))+1"),
        ("بسّط 2(1/sec²θ+1/csc²θ)","2(1)","−(2(1))","(2(1))+1"),
        ("بسّط 2(cosθ/(1+sinθ)−cosθ/(1−sinθ))","2(−2tanθ)","−(2(−2tanθ))","(2(−2tanθ))+1"),
        ("بسّط 2(csc²θ−sin²θ−cos²θ−cot²θ)","2(0)","−(2(0))","(2(0))+1"),
        ("بسّط 2(sinθ+cosθ/tanθ)","2(cscθ)","−(2(cscθ))","(2(cscθ))+1"),
        ("بسّط 2(cosθ/(1+sinθ))","2(secθ−tanθ)","−(2(secθ−tanθ))","(2(secθ−tanθ))+1"),
        ("بسّط 2(cscθ/sinθ+cotθ/cosθ)","2(cot²θ+cscθ+1)","−(2(cot²θ+cscθ+1))","(2(cot²θ+cscθ+1))+1"),
        ("بسّط 2((1+sinθ)/sinθ+sinθ/(1−sinθ))","2(cscθ/(1−sinθ))","−(2(cscθ/(1−sinθ)))","(2(cscθ/(1−sinθ)))+1"),
        ("بسّط 2((csc²θ−1)/csc²θ+(sec²θ−1)/sec²θ)","2(1)","−(2(1))","(2(1))+1"),
        ("بسّط 2(cosθ/(1+sinθ)+(1−sinθ)/cosθ)","2(2cosθ/(1+sinθ))","−(2(2cosθ/(1+sinθ)))","(2(2cosθ/(1+sinθ)))+1"),
        ("بسّط 2(1/(1+cosθ)+1/(1−cosθ))","2(2csc²θ)","−(2(2csc²θ))","(2(2csc²θ))+1"),
        ("بسّط 2(−sec²θ sin²θ)","2((cos²θ−1)/cos²θ)","−(2((cos²θ−1)/cos²θ))","(2((cos²θ−1)/cos²θ))+1"),
        ("بسّط 2(sin⁴θ−cos⁴θ)","2(2sin²θ−1)","−(2(2sin²θ−1))","(2(2sin²θ−1))+1"),
        ("بسّط 2((cosθ+1)/sinθ)","2(cotθ+cscθ)","−(2(cotθ+cscθ))","(2(cotθ+cscθ))+1"),
        ("بسّط 2(tanθ cosθ+cotθ sinθ)","2(sinθ+cosθ)","−(2(sinθ+cosθ))","(2(sinθ+cosθ))+1"),
        ("بسّط 2(cosθ/cotθ+sinθ/tanθ)","2(sinθ+cosθ)","−(2(sinθ+cosθ))","(2(sinθ+cosθ))+1"),
        ("بسّط 2(sec²θ−1)","2(sin²θ/(1−sin²θ))","−(2(sin²θ/(1−sin²θ)))","(2(sin²θ/(1−sin²θ)))+1"),
        ("بسّط 2(sinθ(cotθ+tanθ))","2(secθ)","−(2(secθ))","(2(secθ))+1"),
        ("بسّط 2(cos²θ/(1−sinθ))","2(cosθ/(secθ−tanθ))","−(2(cosθ/(secθ−tanθ)))","(2(cosθ/(secθ−tanθ)))+1"),
        ("بسّط 2((tanθ+cotθ)²)","2(csc²θ sec²θ)","−(2(csc²θ sec²θ))","(2(csc²θ sec²θ))+1"),
        ("بسّط 2((1+secθ)/secθ)","2(sin²θ/(1−cosθ))","−(2(sin²θ/(1−cosθ)))","(2(sin²θ/(1−cosθ)))+1"),
        ("بسّط 2(sinθ/(1−cosθ))","2(cscθ+cotθ)","−(2(cscθ+cotθ))","(2(cscθ+cotθ))+1"),
        ("بسّط 2(sin(270°−θ))","2(−cosθ)","−(2(−cosθ))","(2(−cosθ))+1"),
        ("بسّط 2(cos(90°+θ))","2(−sinθ)","−(2(−sinθ))","(2(−sinθ))+1"),
        ("بسّط 2(cos(90°−θ))","2(sinθ)","−(2(sinθ))","(2(sinθ))+1"),
        ("بسّط 2(sin(90°−θ))","2(cosθ)","−(2(cosθ))","(2(cosθ))+1"),
        ("بسّط 3(secθ−cosθ)","3(sin²θ/cosθ)","−(3(sin²θ/cosθ))","(3(sin²θ/cosθ))+1"),
        ("هل sinθ=√(1−cos²θ) متطابقة؟","لا؛ توجد قيمة مضادة في المجال","نعم لكل θ في المجال","نعم لأن الطرفين مربعان"),
        ("بسّط 2(1/(1+sinθ)+1/(1−sinθ))","2(2sec²θ)","−(2(2sec²θ))","(2(2sec²θ))+1")
    ];
    private static int G11PrIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11PrBank.Length;
    private static int G11PrRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11PrPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        var z=G11PrBank[G11PrIndex(p)];int r=G11PrRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر خطوة أو نتيجة البرهان الصحيحة على المجال المشترك: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11PrSolve(string f,IReadOnlyDictionary<string,int> p)=>(G11PrRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11PrVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var z=G11RtSlots(raw);int r=G11PrRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private const string G11SdPrefix="uae.g11.unified.u10.l03.";
    private static bool G11SdSupports(string? f)=>f==G11SdPrefix+"proof_step_choice";
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11SdBank=[
        ("نموذج تيار i(t)=4sin(75°t). احسب i(1) بدقة مع تفكيك الزاوية.","4((√6+√2)/4) أمبير","0 أمبير","4 أمبير"),
        ("نموذج تيار i(t)=5sin(195°t). احسب i(1) بدقة مع تفكيك الزاوية.","5(−((√6−√2)/4)) أمبير","0 أمبير","5 أمبير"),
        ("حوّل إلى نسبة واحدة ثم احسب القيمة الدقيقة: (tan 24° + tan 21°)/(1 − tan 24° tan 21°)","1","0","2"),
        ("بسّط sin 2x sin 3x−cos 2x cos 3x","−cos 5x","−(−cos 5x)","(−cos 5x)+1"),
        ("حوّل إلى نسبة واحدة ثم احسب القيمة الدقيقة: cos 105° cos 45° + sin 105° sin 45°","1/2","0","2"),
        ("بسّط (tan 4x−tan 6x)/(1+tan 4x tan 6x)","−tan 2x","−(−tan 2x)","(−tan 2x)+1"),
        ("أعد كتابة sin(arctan 1+arcsin x) بدلالة x دون دوال مثلثية، وحدد المجال.","(√(1−x²)+x)/√2؛ −1≤x≤1","x","−((√(1−x²)+x)/√2)"),
        ("أعد كتابة cos(arcsin 3x+arccos x) بدلالة x دون دوال مثلثية، وحدد المجال.","x√(1−9x²)−3x√(1−x²)؛ |x|≤1/3","x","−(x√(1−9x²)−3x√(1−x²))"),
        ("أعد كتابة sin(arctan x−arccos(√3/2)) بدلالة x دون دوال مثلثية، وحدد المجال.","(√3 x−1)/(2√(1+x²))؛ x حقيقي","x","−((√3 x−1)/(2√(1+x²)))"),
        ("بسّط sin(π/2−x)","cos x","−(cos x)","(cos x)+1"),
        ("بسّط cos(π/2−x)","sin x","−(sin x)","(sin x)+1"),
        ("بسّط csc(π/2−x)","sec x","−(sec x)","(sec x)+1"),
        ("بسّط sin(x+3π/2)","−cos x","−(−cos x)","(−cos x)+1"),
        ("بسّط tan(x−π)","tan x","−(tan x)","(tan x)+1"),
        ("بسّط cos(2π−x)","cos x","−(cos x)","(cos x)+1"),
        ("بسّط sin(x+π/2)","cos x","−(cos x)","(cos x)+1"),
        ("بعد التبسيط: cos(π/3+x)+cos(π/3−x)=√3/2","cos x=√3/2","sin x=2","cos x=2"),
        ("بعد التبسيط: cos(x+π)+sin(x−π)=0","cos x+sin x=0","sin x=2","cos x=2"),
        ("وسّع 3sin(x+-90°) إلى دالتي الجيب وجيب التمام.","3[0 sin x + −(1) cos x]","3sin x","3(sin x+1)"),
        ("اجمع y₁=8sin(x+45°) وy₂=8sin(x+225°). صف التداخل وارسم.","0 (تداخل هدام)","مجموع السعتين دون مراعاة الطور","موجة ذات تردد مضاعف"),
        ("متوسط درجتي الحرارة الدورية f=30sin x+54 وg=26sin x+34: اكتب المتوسط وفسّر.","28sin x+44؛ متوسط النموذجين عند كل x.","56sin x+88","2sin x+10"),
        ("نموذج تيار i(t)=24sin(165°t). احسب i(1) بدقة مع تفكيك الزاوية.","24((√6−√2)/4) أمبير","0 أمبير","24 أمبير"),
        ("حوّل إلى نسبة واحدة ثم احسب القيمة الدقيقة: (tan 53° − tan 23°)/(1 + tan 53° tan 23°)","√3/3","0","2"),
        ("حوّل إلى نسبة واحدة ثم احسب القيمة الدقيقة: cos 75° cos 15° + sin 75° sin 15°","1/2","0","2"),
        ("حوّل إلى نسبة واحدة ثم احسب القيمة الدقيقة: sin 30° cos 60° + cos 30° sin 60°","1","0","2"),
        ("حوّل إلى نسبة واحدة ثم احسب القيمة الدقيقة: sin 75° cos 30° − cos 75° sin 30°","√2/2","0","2"),
        ("حوّل إلى نسبة واحدة ثم احسب القيمة الدقيقة: cos 35° cos 25° − sin 35° sin 25°","1/2","0","2"),
        ("حوّل إلى نسبة واحدة ثم احسب القيمة الدقيقة: (tan 28° + tan 17°)/(1 − tan 28° tan 17°)","1","0","2"),
        ("بسّط (tan 3x−tan x)/(1+tan 3x tan x)","tan 2x","−(tan 2x)","(tan 2x)+1"),
        ("بسّط cos π cos x+sin π sin x","−cos x","−(−cos x)","(−cos x)+1"),
        ("بسّط sin 2y cos y+cos 2y sin y","sin 3y","−(sin 3y)","(sin 3y)+1"),
        ("بسّط cos 3x sin x−sin 3x cos x","−sin 2x","−(−sin 2x)","(−sin 2x)+1"),
        ("بسّط cos x cos 3x+sin x sin 3x","cos 2x","−(cos 2x)","(cos 2x)+1"),
        ("بسّط (tan 4x+tan x)/(tan 4x tan x−1)","−tan 5x","−(−tan 5x)","(−tan 5x)+1"),
        ("بسّط 5cos(x+π/2)","−5sin x","−(−5sin x)","(−5sin x)+1"),
        ("أعد كتابة sin(arcsin x+arccos x) بدلالة x دون دوال مثلثية، وحدد المجال.","1؛ |x|≤1","x","−(1)"),
        ("أعد كتابة cos(arcsin x+arccos(3x)) بدلالة x دون دوال مثلثية، وحدد المجال.","3x√(1−x²)−x√(1−9x²)؛ |x|≤1/3","x","−(3x√(1−x²)−x√(1−9x²))"),
        ("أعد كتابة cos(arcsin x−arctan 1) بدلالة x دون دوال مثلثية، وحدد المجال.","(√(1−x²)+x)/√2؛ |x|≤1","x","−((√(1−x²)+x)/√2)"),
        ("أعد كتابة sin(arcsin(1/2)−arctan x) بدلالة x دون دوال مثلثية، وحدد المجال.","(1−√3 x)/(2√(1+x²))؛ x حقيقي","x","−((1−√3 x)/(2√(1+x²)))"),
        ("أعد كتابة cos(arctan 1−arccos x) بدلالة x دون دوال مثلثية، وحدد المجال.","(x+√(1−x²))/√2؛ |x|≤1","x","−((x+√(1−x²))/√2)"),
        ("أعد كتابة tan(arccos x+arctan x) بدلالة x دون دوال مثلثية، وحدد المجال.","(√(1−x²)+x²)/(x−x√(1−x²))؛ |x|≤1 وx≠0","x","−((√(1−x²)+x²)/(x−x√(1−x²)))"),
        ("أعد كتابة tan(arcsin(√2/2)−arccos x) بدلالة x دون دوال مثلثية، وحدد المجال.","(x−√(1−x²))/(x+√(1−x²))؛ |x|≤1 وx≠−√2/2","x","−((x−√(1−x²))/(x+√(1−x²)))"),
        ("أعد كتابة tan(arcsin x+π/4) بدلالة x دون دوال مثلثية، وحدد المجال.","(x+√(1−x²))/(√(1−x²)−x)؛ |x|≤1 وx≠√2/2","x","−((x+√(1−x²))/(√(1−x²)−x))"),
        ("بسّط tan(π/2−x)","cot x","−(cot x)","(cot x)+1"),
        ("بسّط sec(π/2−x)","csc x","−(csc x)","(csc x)+1"),
        ("بسّط cot(π/2−x)","tan x","−(tan x)","(tan x)+1"),
        ("بسّط cos(π−x)","−cos x","−(−cos x)","(−cos x)+1"),
        ("بسّط cos(4π+x)","cos x","−(cos x)","(cos x)+1"),
        ("بسّط sin(π−x)","sin x","−(sin x)","(sin x)+1"),
        ("بسّط sin(90°+x)","cos x","−(cos x)","(cos x)+1"),
        ("بسّط cos(270°−x)","−sin x","−(−sin x)","(−sin x)+1"),
        ("بعد التبسيط: cos(π/2+x)+sin(π/2+x)=0","cos x−sin x=0","sin x=2","cos x=2"),
        ("بعد التبسيط: cos(π+x)+cos(π+x)=−1","cos x=1/2","sin x=2","cos x=2"),
        ("بعد التبسيط: cos(π/6+x)−sin(π/3+x)=0","−sin x=0","sin x=2","cos x=2"),
        ("بعد التبسيط: sin(π/6+x)+sin(π/6−x)=−1/2","cos x=−1/2","sin x=2","cos x=2"),
        ("بعد التبسيط: sin(3π/2+x)+sin(3π/2+x)=0","cos x=0","sin x=2","cos x=2"),
        ("بعد التبسيط: tan(π+x)+tan(π+x)=−2","tan x=−1","sin x=2","cos x=2"),
        ("بسّط tan x−tan y","sin(x−y)/(cos x cos y)","−(sin(x−y)/(cos x cos y))","(sin(x−y)/(cos x cos y))+1"),
        ("بسّط cot a−tan b","cos(a+b)/(sin a cos b)","−(cos(a+b)/(sin a cos b))","(cos(a+b)/(sin a cos b))+1"),
        ("بسّط (tan u−tan v)/(tan u+tan v)","sin(u−v)/sin(u+v)","−(sin(u−v)/sin(u+v))","(sin(u−v)/sin(u+v))+1"),
        ("بسّط sin(a+b)+sin(a−b)","2sin a cos b","−(2sin a cos b)","(2sin a cos b)+1"),
        ("بسّط cos(x+y) إذا x+y+z=π","−cos z","−(−cos z)","(−cos z)+1"),
        ("بسّط sin z إذا x+y+z=π","sin x cos y+cos x sin y","−(sin x cos y+cos x sin y)","(sin x cos y+cos x sin y)+1"),
        ("بسّط tan x+tan y+tan z إذا x+y+z=π","tan x tan y tan z","−(tan x tan y tan z)","(tan x tan y tan z)+1"),
        ("ارسم ثم أثبت تبسيط (sin(x+4π)+sin(x−4π))/2","sin x","0","−1"),
        ("ارسم ثم أثبت تبسيط cos²(x+π/4)+cos²(x−π/4)","1","0","−1"),
        ("أوجد خارج القسمة للدالة sin x عند زيادة h ثم قارن رسومه لـ h=1,0.5,0.1. ما النهاية عند h→0؟","sin x(cos h−1)/h+cos x sin h/h؛ النهاية cos x.","sin x","−cos x"),
        ("أثبت m=tan θ لمستقيم غير رأسي، واستنتج زاوية الميل بين مستقيمين m₁=1/√3 وm₂=1.","tan(θ₂−θ₁)=(m₂−m₁)/(1+m₁m₂)؛ الفرق 15°.","45°","75°"),
        ("بسّط tan(a+b)","(tan a+tan b)/(1−tan a tan b)","−((tan a+tan b)/(1−tan a tan b))","((tan a+tan b)/(1−tan a tan b))+1"),
        ("بسّط tan(a−b)","(tan a−tan b)/(1+tan a tan b)","−((tan a−tan b)/(1+tan a tan b))","((tan a−tan b)/(1+tan a tan b))+1"),
        ("بسّط sin(a+b)","sin a cos b+cos a sin b","−(sin a cos b+cos a sin b)","(sin a cos b+cos a sin b)+1"),
        ("بسّط sin(a−b)","sin a cos b−cos a sin b","−(sin a cos b−cos a sin b)","(sin a cos b−cos a sin b)+1"),
        ("بسّط sin(x+y+z)","(sin x cos y+cos x sin y)cos z+(cos x cos y−sin x sin y)sin z","−((sin x cos y+cos x sin y)cos z+(cos x cos y−sin x sin y)sin z)","((sin x cos y+cos x sin y)cos z+(cos x cos y−sin x sin y)sin z)+1"),
        ("بعد التبسيط: sin 4x cos 2x=cos 4x sin 2x","sin 2x=0","sin x=2","cos x=2"),
        ("بسّط (sin(x+h)−sin x)/h","sin x(cos h−1)/h+cos x sin h/h","−(sin x(cos h−1)/h+cos x sin h/h)","(sin x(cos h−1)/h+cos x sin h/h)+1"),
        ("بسّط (cos(x+h)−cos x)/h","cos x(cos h−1)/h−sin x sin h/h","−(cos x(cos h−1)/h−sin x sin h/h)","(cos x(cos h−1)/h−sin x sin h/h)+1"),
        ("بسّط tan(x+π)","tan x","−(tan x)","(tan x)+1"),
        ("بسّط cos x/(1−sin²x)","sec x","−(sec x)","(sec x)+1"),
        ("بسّط sec x/sin x−sin x/cos x","cot x","−(cot x)","(cot x)+1"),
        ("احسب arcsin(−1/2) في المجال الرئيسي.","−π/6","0","π/2"),
        ("احسب arctan(1) في المجال الرئيسي.","π/4","0","π/2"),
        ("احسب tan(arcsin(5/13)) في المجال الرئيسي.","5/12","0","π/2"),
        ("رصيد 2000 بفائدة اسمية 3% مركبة ربعياً؛ صيغة A(t)","2000(1+0.03/4)^(4t)","2000(1+0.03)^t","2000+60t"),
        ("بسّط cos x(cot²x+1)/csc x","cot x","−(cot x)","(cot x)+1"),
        ("قارن زاوية نقطة على دائرة الوحدة وإحداثيها الأفقي.","x=cos θ","لا يتغير الرسم","تتضاعف السعة"),
        ("قارن cos(π−θ) وcos θ عند تدوير النقطة.","cos(π−θ)=−cos θ","لا يتغير الرسم","تتضاعف السعة"),
        ("بدّل π−θ إلى π+θ.","cos(π+θ)=−cos θ","لا يتغير الرسم","تتضاعف السعة"),
        ("حوّل رسم sin x إلى cos x.","إزاحة π/2 يساراً","لا يتغير الرسم","تتضاعف السعة"),
        ("حوّل cos(x−π) إلى sin x.","إزاحة π/2 يساراً","لا يتغير الرسم","تتضاعف السعة"),
        ("ما أثر الانعكاس الرأسي لجيب التمام؟","−cos x=cos(x+π)","لا يتغير الرسم","تتضاعف السعة"),
        ("بسّط cos(90°−x)","sin x","−(sin x)","(sin x)+1"),
        ("بسّط cos(3π/2−x)","−sin x","−(−sin x)","(−sin x)+1"),
        ("بسّط cos x","−sin(x−π/2)","−(−sin(x−π/2))","(−sin(x−π/2))+1"),
        ("بسّط cot x","−tan(x+90°)","−(−tan(x+90°))","(−tan(x+90°))+1"),
        ("بسّط sec x","−sec(x−180°)","−(−sec(x−180°))","(−sec(x−180°))+1"),
        ("بسّط csc x","−sec(x+π/2)","−(−sec(x+π/2))","(−sec(x+π/2))+1"),
        ("أوجد a الموجب بحيث sin(ax)=2sin x cos x","a=2","a=3","a=4"),
        ("أوجد a الموجب بحيث cos(4ax)=cos²x−sin²x","a=1/2","a=3","a=4"),
        ("أوجد a الموجب بحيث a sin²x=1−cos 2x","a=2","a=3","a=4"),
        ("أوجد a الموجب بحيث 1+cos(6ax)=2cos²x","a=1/3","a=3","a=4"),
        ("نموذج تيار i(t)=6sin(75°t). احسب i(1) بدقة مع تفكيك الزاوية.","6((√6+√2)/4) أمبير","0 أمبير","6 أمبير"),
        ("بسّط cos(90°−x)","sin x","−(sin x)","(sin x)+1"),
        ("بسّط sin(x+π/2)","cos x","−(cos x)","(cos x)+1"),
        ("بسّط sin(90°−x)","cos x","−(cos x)","(cos x)+1"),
        ("بسّط cos(90°+x)","−sin x","−(−sin x)","(−sin x)+1"),
        ("sec(255°)","1/(−((√6−√2)/4))","0","غير معرّف"),
        ("csc(5/12π)","1/((√6+√2)/4)","0","غير معرّف"),
        ("cot(13/12π)","1/(2−√3)","0","غير معرّف"),
        ("اجمع y₁=12sin(x+30°) وy₂=12sin(x+210°). صف التداخل وارسم.","0 (تداخل هدام)","مجموع السعتين دون مراعاة الطور","موجة ذات تردد مضاعف"),
        ("بسّط sin(90°+x)","cos x","−(cos x)","(cos x)+1"),
        ("بسّط cos(3π/2−x)","−sin x","−(−sin x)","(−sin x)+1"),
        ("بسّط tan(x+π/2)","−cot x","−(−cot x)","(−cot x)+1"),
        ("بسّط sin(x+π)","−sin x","−(−sin x)","(−sin x)+1"),
        ("بسّط cos(π/2+x)","−sin x","−(−sin x)","(−sin x)+1"),
        ("بسّط cos(60°+x)","sin(30°−x)","−(sin(30°−x))","(sin(30°−x))+1"),
        ("بسّط cos(180°+x)","−cos x","−(−cos x)","(−cos x)+1"),
        ("بسّط tan(x+45°)","(tan x+1)/(1−tan x)","−((tan x+1)/(1−tan x))","((tan x+1)/(1−tan x))+1"),
        ("نموذج تيار i(t)=3sin(105°t). احسب i(1) بدقة مع تفكيك الزاوية.","3((√6+√2)/4) أمبير","0 أمبير","3 أمبير"),
        ("متوسط درجتي الحرارة الدورية f=30sin x+54 وg=26sin x+34: اكتب المتوسط وفسّر.","28sin x+44؛ متوسط النموذجين عند كل x.","56sin x+88","2sin x+10"),
        ("بسّط (sin a+tan b cos a)/(cos a−tan b sin a)","tan(a+b)","−(tan(a+b))","(tan(a+b))+1"),
        ("زاوية مركبة من مثلثين قائمين؛ a=30° وb=45°. أوجد sin(a+b) وcos(a+b) والزاوية؛ هل المثلث قائم؟","(√6+√2)/4؛ (√6−√2)/4؛ 75°؛ ليست هذه الزاوية قائمة.","90°","15°"),
        ("في نموذج منشور n=sin((a+b)/2)/sin(b/2)، إذا b=60° فأعد الكتابة بدلالة a/2، ثم احسب عند a=30°.","n=√3 sin(a/2)+cos(a/2)؛ n=√2.","2","1"),
        ("قارن sin(a+b) مع sin a+sin b عند a=30° وb=60°، ثم ارسم عند b=a−15°. هل cos(a+b)=cos a+cos b؟","1 مقابل (1+√3)/2؛ ليست متطابقة. كذلك cos(0+0)=1 لا يساوي 2.","متطابقتان","المجموع يساوي صفرًا"),
        ("بسّط (tan a+tan b)/(sec a sec b)","sin(a+b)","−(sin(a+b))","(sin(a+b))+1"),
        ("بسّط (1−tan a tan b)/(sec a sec b)","cos(a+b)","−(cos(a+b))","(cos(a+b))+1"),
        ("بسّط sec a sec b/(1+tan a tan b)","sec(a−b)","−(sec(a−b))","(sec(a−b))+1"),
        ("بسّط sin(a+b)sin(a−b)","sin²a−sin²b","−(sin²a−sin²b)","(sin²a−sin²b)+1"),
        ("بسّط sin(π/3−x)cos(π/3+x)−cos(π/3−x)sin(π/3+x)","−sin 2x","−(−sin 2x)","(−sin 2x)+1"),
        ("بسّط cot(a+b)","(cot a cot b−1)/(cot a+cot b)","−((cot a cot b−1)/(cot a+cot b))","((cot a cot b−1)/(cot a+cot b))+1"),
        ("اجمع y₁=5sin(x+15°) وy₂=5sin(x+15°). صف التداخل وارسم.","10sin(x+15°) (تداخل بناء)","مجموع السعتين دون مراعاة الطور","موجة ذات تردد مضاعف"),
        ("أوجد مربع المسافة بين نقطتين على دائرة الوحدة زاويتاهما a,b بدلالة فرق الزاويتين.","2−2cos(a−b)","2+2cos(a−b)","cos(a+b)"),
        ("بسّط tan A+tan B+tan C لمثلث ذي ظلال معرفة","tan A tan B tan C","−(tan A tan B tan C)","(tan A tan B tan C)+1"),
        ("متوسط سبعة أعداد 2 ومجموع ثلاثة منها −8؛ مجموع الباقية؟","22","6","14"),
        ("متتابعة تبدأ 3،8؛ كل حد تالٍ ضعف السابق مضافاً إليه الأسبق. أوجد الحد السادس.","268","191","111"),
        ("12 أصفر و8 أخضر؛ احتمال أصفر ثم أخضر دون إرجاع","24/95","6/25","12/19"),
        ("بسّط sin x/tan x+cos x/cot x","cos x+sin x","−(cos x+sin x)","(cos x+sin x)+1"),
        ("بسّط sec x(sec x−cos x)","tan²x","−(tan²x)","(tan²x)+1"),
        ("بسّط sin x csc x−cos²x","sin²x","−(sin²x)","(sin²x)+1"),
        ("بسّط cos²x sec x csc x","cot x","−(cot x)","(cot x)+1"),
        ("بسّط cos x+sin x tan x","sec x","−(sec x)","(sec x)+1"),
        ("cot(15°)","1/(2−√3)","0","غير معرّف"),
        ("بسّط cos30° cos x+sin30° sin x","sin60° cos x+cos60° sin x","−(sin60° cos x+cos60° sin x)","(sin60° cos x+cos60° sin x)+1"),
        ("بسّط sin(x+π/2)","cos x","−(cos x)","(cos x)+1"),
        ("بسّط cos(x+π)","−cos x","−(−cos x)","(−cos x)+1"),
        ("بسّط tan(x−π)","tan x","−(tan x)","(tan x)+1"),
        ("بسّط cos(π/2−x)","sin x","−(sin x)","(sin x)+1"),
        ("بسّط sin 2x cos x+cos 2x sin x","sin 3x","−(sin 3x)","(sin 3x)+1"),
        ("بسّط cos 2x cos x−sin 2x sin x","cos 3x","−(cos 3x)","(cos 3x)+1"),
        ("بسّط sin(x+π)+sin x","0","1","2"),
        ("بسّط cos(x+π/2)","−sin x","−(−sin x)","(−sin x)+1"),
        ("اجمع y₁=7sin(x+60°) وy₂=7sin(x+240°). صف التداخل وارسم.","0 (تداخل هدام)","مجموع السعتين دون مراعاة الطور","موجة ذات تردد مضاعف"),
        ("بسّط sin(π/2+x)","cos x","−(cos x)","(cos x)+1"),
        ("حوّل إلى نسبة واحدة ثم احسب القيمة الدقيقة: (tan 37° + tan 8°)/(1 − tan 37° tan 8°)","1","0","2"),
        ("حوّل إلى نسبة واحدة ثم احسب القيمة الدقيقة: cos 75° cos 30° + sin 75° sin 30°","√2/2","0","2"),
        ("بسّط sin(90°+x)","cos x","−(cos x)","(cos x)+1"),
        ("بسّط cos(180°−x)","−cos x","−(−cos x)","(−cos x)+1"),
        ("بسّط tan(x+π)","tan x","−(tan x)","(tan x)+1"),
        ("بسّط sin(π/2−x)","cos x","−(cos x)","(cos x)+1"),
        ("بسّط cos(x+π/2)","−sin x","−(−sin x)","(−sin x)+1"),
        ("أكمل صيغة sin(a+b).","sin a cos b+cos a sin b","sin a+sin b","sin a cos b−cos a sin b"),
        ("حدّد القانون المناسب لحساب sin(a−b).","قانون فرق الجيب","قانون ضعف الزاوية","قانون فيثاغورس"),
        ("حدّد القانون المناسب لحساب sin(a−b).","قانون فرق الجيب","قانون ضعف الزاوية","قانون فيثاغورس"),
        ("حدّد القانون المناسب لحساب sin(a−b).","قانون فرق الجيب","قانون ضعف الزاوية","قانون فيثاغورس"),
        ("بسّط sin(x+π/2)","cos x","−(cos x)","(cos x)+1"),
        ("حوّل إلى نسبة واحدة ثم احسب القيمة الدقيقة: (tan 40° + tan 5°)/(1 − tan 40° tan 5°)","1","0","2")
    ];
    private static int G11SdIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11SdBank.Length;
    private static int G11SdRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11SdPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        var z=G11SdBank[G11SdIndex(p)];int r=G11SdRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر خطوة أو نتيجة البرهان الصحيحة على المجال المشترك: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11SdSolve(string f,IReadOnlyDictionary<string,int> p)=>(G11SdRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11SdVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var z=G11RtSlots(raw);int r=G11SdRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private const string G11DhPrefix="uae.g11.unified.u10.l04.";
    private static bool G11DhSupports(string? f)=>f==G11DhPrefix+"proof_step_choice";
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11DhBank=[
        ("حل sin2x=sin x في [0,2π).","0، π/3، π، 5π/3","لا حلول","جميع قيم الفترة"),
        ("حل cos2x=−sin²x في [0,2π).","π/2، 3π/2","لا حلول","جميع قيم الفترة"),
        ("حل tan2x=2tan x في [0,2π).","0، π","لا حلول","جميع قيم الفترة"),
        ("بسّط sin⁴x","(3−4cos2x+cos4x)/8","−((3−4cos2x+cos4x)/8)","((3−4cos2x+cos4x)/8)+1"),
        ("بسّط cos⁴x","(3+4cos2x+cos4x)/8","−((3+4cos2x+cos4x)/8)","((3+4cos2x+cos4x)/8)+1"),
        ("بسّط sin³x","(3sin x−sin3x)/4","−((3sin x−sin3x)/4)","((3sin x−sin3x)/4)+1"),
        ("حل cos²x−cos2x=1/2 في [0,2π).","π/4، 3π/4، 5π/4، 7π/4","لا حلول","جميع قيم الفترة"),
        ("حل cos⁴x−sin⁴x=1/2 في [0,2π).","π/6، 5π/6، 7π/6، 11π/6","لا حلول","جميع قيم الفترة"),
        ("حل sin²2x=sin²x في [0,2π).","0، π/3، 2π/3، π، 4π/3، 5π/3","لا حلول","جميع قيم الفترة"),
        ("أوجد cos(112.5°) بدقة من نصف الزاوية 225.0°.","−√((1+(−(√2/2)))/2)","2","−2"),
        ("أوجد sin(75°) بدقة من نصف الزاوية 150°.","√((1−(−(√3/2)))/2)","2","−2"),
        ("أوجد tan(105°) بدقة من نصف الزاوية 210°.","−√((1−(−(√3/2)))/(1+(−(√3/2))))","2","−2"),
        ("حل sin²x=2cos²(x/2) في [0,2π).","π/2، π، 3π/2","لا حلول","جميع قيم الفترة"),
        ("حل 2sin²(x/2)+cos x=1+sin x في [0,2π).","0، π","لا حلول","جميع قيم الفترة"),
        ("حل 2tan(x/2)+2cos x tan(x/2)=1 في [0,2π).","π/6، 5π/6","لا حلول","جميع قيم الفترة"),
        ("بسّط cos(6x)sin(2x)","(sin(8x)−sin(4x))/2","−((sin(8x)−sin(4x))/2)","((sin(8x)−sin(4x))/2)+1"),
        ("بسّط sin(5x)cos(1x)","(sin(6x)+sin(4x))/2","−((sin(6x)+sin(4x))/2)","((sin(6x)+sin(4x))/2)+1"),
        ("بسّط sin(8x)sin(3x)","(cos(5x)−cos(11x))/2","−((cos(5x)−cos(11x))/2)","((cos(5x)−cos(11x))/2)+1"),
        ("احسب sin75°+sin15° باستعمال تحويل المجموع إلى ضرب.","√6/2","√2/2","√3/2"),
        ("احسب 4cos37.5°cos127.5° باستعمال تحويل الضرب إلى مجموع.","−(√6+√2)/2","√6","0"),
        ("احسب cos105°−cos15° بتحويل الفرق إلى ضرب.","−√6/2","√6/2","0"),
        ("حل cos4x+cos2x=0 في [0,2π).","π/6، π/2، 5π/6، 7π/6، 3π/2، 11π/6","لا حلول","جميع قيم الفترة"),
        ("حل sin x+sin3x=0 في [0,2π).","0، π/2، π، 3π/2","لا حلول","جميع قيم الفترة"),
        ("حل cos3x−cos5x=0 في [0,2π).","kπ/4، k=0,…,7","لا حلول","جميع قيم الفترة"),
        ("حل sin2x=cos x في [0,2π).","π/6، π/2، 5π/6، 3π/2","لا حلول","جميع قيم الفترة"),
        ("حل cos2x=cos x في [0,2π).","0، 2π/3، 4π/3","لا حلول","جميع قيم الفترة"),
        ("حل cos2x−sin x=0 في [0,2π).","π/6، 5π/6، 3π/2","لا حلول","جميع قيم الفترة"),
        ("حل tan2x−tan2x tan²x=2 في [0,2π).","لا حلول","x=0","جميع قيم الفترة"),
        ("حل sin2x csc x=1 في [0,2π).","π/3، 5π/3","لا حلول","جميع قيم الفترة"),
        ("حل cos2x+4cos x=−3 في [0,2π).","π","لا حلول","جميع قيم الفترة"),
        ("حل 1−sin²x−cos2x=1/2 في [0,2π).","π/4، 3π/4، 5π/4، 7π/4","لا حلول","جميع قيم الفترة"),
        ("حل cos²x−(3/2)cos2x=0 في [0,2π).","π/6، 5π/6، 7π/6، 11π/6","لا حلول","جميع قيم الفترة"),
        ("حل sin²x−1=cos²x في [0,2π).","π/2، 3π/2","لا حلول","جميع قيم الفترة"),
        ("حل cos²x−sin x=1 في [0,2π).","0، π، 3π/2","لا حلول","جميع قيم الفترة"),
        ("حل sin(x/2)+cos x=1 في [0,2π).","0، π/3، 5π/3","لا حلول","جميع قيم الفترة"),
        ("حل tan(x/2)=sin x/2 في [0,2π).","0","لا حلول","جميع قيم الفترة"),
        ("حل 2sin(x/2)=sin x في [0,2π).","0","لا حلول","جميع قيم الفترة"),
        ("حل 1−sin²(x/2)−cos(x/2)=−1/4 في [0,2π).","2π/3","لا حلول","جميع قيم الفترة"),
        ("حل cos x−cos3x=0 في [0,2π).","0، π/2، π، 3π/2","لا حلول","جميع قيم الفترة"),
        ("حل 2cos4x+2cos2x=0 في [0,2π).","π/6، π/2، 5π/6، 7π/6، 3π/2، 11π/6","لا حلول","جميع قيم الفترة"),
        ("حل sin3x+sin5x=0 في [0,2π).","kπ/4، k=0,…,7","لا حلول","جميع قيم الفترة"),
        ("حل sin2x−sin x=0 في [0,2π).","0، π/3، π، 5π/3","لا حلول","جميع قيم الفترة"),
        ("حل 3cos6x−3cos4x=0 في [0,2π).","kπ/5، k=0,…,9","لا حلول","جميع قيم الفترة"),
        ("حل 4sin x+4sin3x=0 في [0,2π).","0، π/2، π، 3π/2","لا حلول","جميع قيم الفترة"),
        ("في نموذج المدى d=v²sin2θ/g، v=28 م/ث وg=9.8 م/ث². (أ) أوجد زاويتي الإطلاق بين 0° و90° لمدى 40 م. (ب) اكتب النموذج بدلالة sinθ وcosθ.","أ: 15° و75°؛ ب: d=2v²sinθ cosθ/g.","30° و60°","45°"),
        ("80sin2θ=40؛ 0°<θ<90°","15° و75°","30° و60°","45°"),
        ("بسّط cos³x","(3cos x+cos3x)/4","−((3cos x+cos3x)/4)","((3cos x+cos3x)/4)+1"),
        ("بسّط tan³x","sin x(1−cos2x)/(cos x(1+cos2x))","−(sin x(1−cos2x)/(cos x(1+cos2x)))","(sin x(1−cos2x)/(cos x(1+cos2x)))+1"),
        ("بسّط sec⁴x","4/(1+cos2x)²","−(4/(1+cos2x)²)","(4/(1+cos2x)²)+1"),
        ("بسّط cot³x","cos x(1+cos2x)/(sin x(1−cos2x))","−(cos x(1+cos2x)/(sin x(1−cos2x)))","(cos x(1+cos2x)/(sin x(1−cos2x)))+1"),
        ("بسّط cos⁴x−sin⁴x","cos2x","−(cos2x)","(cos2x)+1"),
        ("بسّط sin²x cos³x","(1−cos2x)(3cos x+cos3x)/8","−((1−cos2x)(3cos x+cos3x)/8)","((1−cos2x)(3cos x+cos3x)/8)+1"),
        ("بسّط sin²x−cos²x","−cos2x","−(−cos2x)","(−cos2x)+1"),
        ("بسّط sin⁴x/cos²x","(3−4cos2x+cos4x)/(4(1+cos2x))","−((3−4cos2x+cos4x)/(4(1+cos2x)))","((3−4cos2x+cos4x)/(4(1+cos2x)))+1"),
        ("بسّط √((1+cos6x)/2)","|cos3x|","−(|cos3x|)","(|cos3x|)+1"),
        ("بسّط √((1−cos16x)/2)","|sin8x|","−(|sin8x|)","(|sin8x|)+1"),
        ("في نموذج مخروط اضطراب sin(θ/2)=1/M، حيث M>1 و0<θ<π، اعزل M بدلالة cosθ. ثم احسب إذا cosθ=1/2.","M=√(2/(1−cosθ))؛ M=2.","M=1/2","M=√(2/(1+cosθ))"),
        ("أوجد sin(22.5°) بدقة من نصف الزاوية 45.0°.","√((1−(√2/2))/2)","2","−2"),
        ("أوجد cos(15°) بدقة من نصف الزاوية 30°.","√((1+(√3/2))/2)","2","−2"),
        ("أوجد tan(157.5°) بدقة من نصف الزاوية 315.0°.","−√((1−(√2/2))/(1+(√2/2)))","2","−2"),
        ("أوجد sin(165°) بدقة من نصف الزاوية 330°.","√((1−(√3/2))/2)","2","−2"),
        ("بسّط cos(4x)cos(1x)","(cos(3x)+cos(5x))/2","−((cos(3x)+cos(5x))/2)","((cos(3x)+cos(5x))/2)+1"),
        ("بسّط cos(10x)sin(3x)","(sin(13x)−sin(7x))/2","−((sin(13x)−sin(7x))/2)","((sin(13x)−sin(7x))/2)+1"),
        ("بسّط sin(4x)cos(2x)","(sin(6x)+sin(2x))/2","−((sin(6x)+sin(2x))/2)","((sin(6x)+sin(2x))/2)+1"),
        ("بسّط sin(9x)sin(2x)","(cos(7x)−cos(11x))/2","−((cos(7x)−cos(11x))/2)","((cos(7x)−cos(11x))/2)+1"),
        ("احسب بدقة 2sin105°sin15°","1/2","3","−4"),
        ("احسب بدقة cos105°+cos15°","√2/2","3","−4"),
        ("احسب بدقة 2sin172.5°sin127.5°","√2/2−1/2","3","−4"),
        ("احسب بدقة sin142.5°cos352.5°","(√2+1)/4","3","−4"),
        ("احسب بدقة sin75°+sin195°","√2/2","3","−4"),
        ("احسب بدقة 2cos105°+2cos195°","−√6","3","−4"),
        ("احسب بدقة 3sin255°−3sin15°","−3√6/2","3","−4"),
        ("احسب بدقة cos255°+cos75°","0","3","−4"),
        ("بسّط cos(5x)cos(3x)","(cos(2x)+cos(8x))/2","−((cos(2x)+cos(8x))/2)","((cos(2x)+cos(8x))/2)+1"),
        ("بسّط sin(2x)sin(4x)","(cos(-2x)−cos(6x))/2","−((cos(-2x)−cos(6x))/2)","((cos(-2x)−cos(6x))/2)+1"),
        ("بسّط sin(3x)cos(5x)","(sin(8x)+sin(-2x))/2","−((sin(8x)+sin(-2x))/2)","((sin(8x)+sin(-2x))/2)+1"),
        ("بسّط cos(6x)sin(2x)","(sin(8x)−sin(4x))/2","−((sin(8x)−sin(4x))/2)","((sin(8x)−sin(4x))/2)+1"),
        ("في نموذج إحداثي يظهر tan(45°+L/2)، اكتب بدلالة sin L وcos L واحسب عند L=60°.","(1+sin L)/cos L؛ 2+√3.","2−√3","1/2"),
        ("بسّط cos2x","cos²x−sin²x","−(cos²x−sin²x)","(cos²x−sin²x)+1"),
        ("بسّط cos2x","2cos²x−1","−(2cos²x−1)","(2cos²x−1)+1"),
        ("بسّط tan2x","2tan x/(1−tan²x)","−(2tan x/(1−tan²x))","(2tan x/(1−tan²x))+1"),
        ("بسّط tan(x/2)","sin x/(1+cos x)","−(sin x/(1+cos x))","(sin x/(1+cos x))+1"),
        ("بسّط 2cos²5x−1","cos10x","−(cos10x)","(cos10x)+1"),
        ("بسّط cos²2x−sin²2x","cos4x","−(cos4x)","(cos4x)+1"),
        ("بسّط sin⁶x","(10−15cos2x+6cos4x−cos6x)/32","−((10−15cos2x+6cos4x−cos6x)/32)","((10−15cos2x+6cos4x−cos6x)/32)+1"),
        ("بسّط sin⁸x","(35−56cos2x+28cos4x−8cos6x+cos8x)/128","−((35−56cos2x+28cos4x−8cos6x+cos8x)/128)","((35−56cos2x+28cos4x−8cos6x+cos8x)/128)+1"),
        ("بسّط cos⁷x","(35cos x+21cos3x+7cos5x+cos7x)/64","−((35cos x+21cos3x+7cos5x+cos7x)/64)","((35cos x+21cos3x+7cos5x+cos7x)/64)+1"),
        ("بسّط sin⁴x cos⁴x","(3−4cos4x+cos8x)/128","−((3−4cos4x+cos8x)/128)","((3−4cos4x+cos8x)/128)+1"),
        ("بسّط sin2x cos x−cos2x sin x","sin x","−(sin x)","(sin x)+1"),
        ("بسّط sin4x","4sin x cos x−8sin³x cos x","−(4sin x cos x−8sin³x cos x)","(4sin x cos x−8sin³x cos x)+1"),
        ("بسّط cos4x","1−8sin²x cos²x","−(1−8sin²x cos²x)","(1−8sin²x cos²x)+1"),
        ("بسّط cos²x","(1+cos2x)/2","−((1+cos2x)/2)","((1+cos2x)/2)+1"),
        ("بسّط tan²x","(1−cos2x)/(1+cos2x)","−((1−cos2x)/(1+cos2x))","((1−cos2x)/(1+cos2x))+1"),
        ("بسّط cos a cos b","(cos(a−b)+cos(a+b))/2","−((cos(a−b)+cos(a+b))/2)","((cos(a−b)+cos(a+b))/2)+1"),
        ("بسّط sin a cos b","(sin(a+b)+sin(a−b))/2","−((sin(a+b)+sin(a−b))/2)","((sin(a+b)+sin(a−b))/2)+1"),
        ("بسّط cos a sin b","(sin(a+b)−sin(a−b))/2","−((sin(a+b)−sin(a−b))/2)","((sin(a+b)−sin(a−b))/2)+1"),
        ("بسّط cos a+cos b","2cos((a+b)/2)cos((a−b)/2)","−(2cos((a+b)/2)cos((a−b)/2))","(2cos((a+b)/2)cos((a−b)/2))+1"),
        ("بسّط sin a−sin b","2cos((a+b)/2)sin((a−b)/2)","−(2cos((a+b)/2)sin((a−b)/2))","(2cos((a+b)/2)sin((a−b)/2))+1"),
        ("بسّط cos a−cos b","−2sin((a+b)/2)sin((a−b)/2)","−(−2sin((a+b)/2)sin((a−b)/2))","(−2sin((a+b)/2)sin((a−b)/2))+1"),
        ("ارسم f(x)=4sin(x+π/4)cos(x−π/4) وg(x)=cos²(x−π/3)−sin²(x−π/3). بسّط كلاً منهما.","f=2sin2x+2؛ g=cos(2x−2π/3).","f=sin x؛ g=sin2x","f=0؛ g=1"),
        ("ربع θ/2 إذا θ في الربع 1 ضمن [0,2π)","الأول","الثالث","الرابع"),
        ("ربع θ/2 إذا θ في الربع 2 ضمن [0,2π)","الأول","الثالث","الرابع"),
        ("ربع θ/2 إذا θ في الربع 3 ضمن [0,2π)","الثاني","الثالث","الرابع"),
        ("إذا cos x=3/5، بيّن طريقة إيجاد cos8x دون تقريب.","cos2x=−7/25؛ cos4x=−527/625؛ cos8x=2(527/625)²−1.","8cos x","cos²x"),
        ("أوجد cos(75°) بدقة من نصف الزاوية 150°.","√((1+(−(√3/2)))/2)","2","−2"),
        ("أوجد cos(285°) بدقة من نصف الزاوية 570°.","√((1+(−(√3/2)))/2)","2","−2"),
        ("أوجد sin(150°) بدقة من نصف الزاوية 300°.","√((1−(1/2))/2)","2","−2"),
        ("أوجد sin(195°) بدقة من نصف الزاوية 390°.","−√((1−(√3/2))/2)","2","−2"),
        ("أوجد cos(-210°) بدقة من نصف الزاوية -420°.","−√((1+(1/2))/2)","2","−2"),
        ("أوجد sin(-105°) بدقة من نصف الزاوية -210°.","−√((1−(−(√3/2)))/2)","2","−2"),
        ("احسب csc(−60°) بدقة.","−2√3/3","2√3/3","−1/2"),
        ("أوجد tan(240°) بدقة من نصف الزاوية 480°.","√((1−(−1/2))/(1+(−1/2)))","2","−2"),
        ("أوجد sin(855°) بدقة من نصف الزاوية 1710°.","√((1−(0))/2)","2","−2"),
        ("أوجد cos(-3780°) بدقة من نصف الزاوية -7560°.","−√((1+(1))/2)","2","−2"),
        ("نموذج طول نهار H=12+4sin(πd/180−π/6). احسب اليوم الأول الذي يصل H فيه إلى14 ضمن 0≤d≤180.","d=60","30","90"),
        ("سعة 2/3 ودور π وقيمة عظمى عند x=0","y=(2/3)cos2x","y=(2/3)cos(x/2)","y=3cos2x"),
        ("جذور 3cos2x","π/4+kπ/2","kπ","π/2+kπ"),
        ("إذا cosθ=-8/17 والزاوية في الربع 3، فما cos(θ/2)؟","−√(9/34)","√(9/34)","0"),
        ("أوجد cos(67.5°) بدقة من نصف الزاوية 135.0°.","√((1+(−(√2/2)))/2)","2","−2"),
        ("إذا cosθ=-12/13 والزاوية في الربع 2، فما cos(θ/2)؟","√(1/26)","−√(1/26)","0"),
        ("بسّط sin²θ/(2sin2θ)","tanθ/4","−(tanθ/4)","(tanθ/4)+1"),
        ("أوجد sin(135°) بدقة من نصف الزاوية 270°.","√((1−(0))/2)","2","−2"),
        ("أوجد cos(157.5°) بدقة من نصف الزاوية 315.0°.","−√((1+(√2/2))/2)","2","−2"),
        ("بسّط cos2x/(1+sin2x)","(cot x−1)/(cot x+1)","−((cot x−1)/(cot x+1))","((cot x−1)/(cot x+1))+1"),
        ("بسّط 4cos²x−sin²2x","4cos⁴x","−(4cos⁴x)","(4cos⁴x)+1"),
        ("إذا cosθ=12/13 والزاوية في الربع 1، فما cos(θ/2)؟","√(25/26)","−√(25/26)","0"),
        ("إذا cosθ=-8/17 والزاوية في الربع 2، فما cos(θ/2)؟","√(9/34)","−√(9/34)","0"),
        ("إذا cosθ=-12/13 والزاوية في الربع 2، فما cos(θ/2)؟","√(1/26)","−√(1/26)","0"),
        ("إذا cosθ=12/13 والزاوية في الربع 4، فما cos(θ/2)؟","−√(25/26)","√(25/26)","0"),
        ("إذا cosθ=-15/17 والزاوية في الربع 2، فما cos(θ/2)؟","√(1/17)","−√(1/17)","0"),
        ("إذا cosθ=-5/13 والزاوية في الربع 3، فما cos(θ/2)؟","−√(4/13)","√(4/13)","0"),
        ("إذا cosθ=-5/13 والزاوية في الربع 2، فما cos(θ/2)؟","√(4/13)","−√(4/13)","0"),
        ("إذا cosθ=-8/17 والزاوية في الربع 3، فما cos(θ/2)؟","−√(9/34)","√(9/34)","0"),
        ("إذا cosθ=8/17 والزاوية في الربع 4، فما cos(θ/2)؟","−√(25/34)","√(25/34)","0"),
        ("إذا cosθ=5/13 والزاوية في الربع 4، فما cos(θ/2)؟","−√(9/13)","√(9/13)","0"),
        ("إذا cosθ=-12/13 والزاوية في الربع 3، فما cos(θ/2)؟","−√(1/26)","√(1/26)","0"),
        ("إذا cosθ=-8/17 والزاوية في الربع 2، فما cos(θ/2)؟","√(9/34)","−√(9/34)","0"),
        ("أوجد sin(22.5°) بدقة من نصف الزاوية 45.0°.","√((1−(√2/2))/2)","2","−2"),
        ("أوجد cos(15°) بدقة من نصف الزاوية 30°.","√((1+(√3/2))/2)","2","−2"),
        ("2sinθ cosθ","sin2θ","cos2θ","2sinθ"),
        ("بسّط (1−cos2x)/sin2x","tan x","−(tan x)","(tan x)+1"),
        ("بسّط (sin x+cos x)²","1+sin2x","−(1+sin2x)","(1+sin2x)+1"),
        ("أوجد sin(75°) بدقة من نصف الزاوية 150°.","√((1−(−(√3/2)))/2)","2","−2"),
        ("أوجد sin(67.5°) بدقة من نصف الزاوية 135.0°.","√((1−(−(√2/2)))/2)","2","−2"),
        ("أوجد cos(105°) بدقة من نصف الزاوية 210°.","−√((1+(−(√3/2)))/2)","2","−2"),
        ("أوجد tan(165°) بدقة من نصف الزاوية 330°.","−√((1−(√3/2))/(1+(√3/2)))","2","−2"),
        ("أوجد tan(75°) بدقة من نصف الزاوية 150°.","√((1−(−(√3/2)))/(1+(−(√3/2))))","2","−2"),
        ("أوجد tan(22.5°) بدقة من نصف الزاوية 45.0°.","√((1−(√2/2))/(1+(√2/2)))","2","−2"),
        ("بسّط tan(45°+L/2) واحسب عند L=30° بدقة.","(1+sin L)/cos L؛ √3.","1/√3","2+√3"),
        ("بسّط I²R sin²u","I²R(1−cos2u)/2","−(I²R(1−cos2u)/2)","(I²R(1−cos2u)/2)+1"),
        ("بسّط 2/(cot x−tan x)","tan2x","−(tan2x)","(tan2x)+1"),
        ("بسّط (sec x+sin x)/sec x","1+(sin2x)/2","−(1+(sin2x)/2)","(1+(sin2x)/2)+1"),
        ("بسّط sin(x/2)cos(x/2)","sin x/2","−(sin x/2)","(sin x/2)+1"),
        ("بسّط sin x/(1+cos x)","tan(x/2)","−(tan(x/2))","(tan(x/2))+1"),
        ("في نموذج المدى d=v²sin2θ/g، أثبت أن الزاويتين 45°+a و45°−a تعطيان المدى نفسه.","sin(90°±2a)=cos2a.","sin2a","−cos2a"),
        ("طالب حسب sin15° فقال 1/2. طالب آخر أعطى (√6−√2)/4. من الصحيح؟","(√6−√2)/4","1/2","(√6+√2)/4"),
        ("بسّط sin x/(1+cos x)","tan(x/2)","−(tan(x/2))","(tan(x/2))+1"),
        ("زاويتان متكاملتان، إحداهما ثلاثة أمثال الأخرى. ما الكبرى؟","135°","45°","90°"),
        ("أي مقياس يتأثر أكثر بقيمة دخل مرتفعة شاذة: المتوسط أم الوسيط أم المنوال؟","المتوسط","الوسيط","المنوال"),
        ("حديقة دائرية محيطها 100 متر. أوجد نصف قطرها بدقة.","50/π م","100/π م","50π م"),
        ("أوجد sin(135°) بدقة من نصف الزاوية 270°.","√((1−(0))/2)","2","−2"),
        ("أوجد cos(105°) بدقة من نصف الزاوية 210°.","−√((1+(−(√3/2)))/2)","2","−2"),
        ("أوجد sin(285°) بدقة من نصف الزاوية 570°.","−√((1−(−(√3/2)))/2)","2","−2"),
        ("أوجد cos(-30°) بدقة من نصف الزاوية -60°.","√((1+(1/2))/2)","2","−2"),
        ("أوجد sin(-240°) بدقة من نصف الزاوية -480°.","√((1−(−1/2))/2)","2","−2"),
        ("أوجد cos(-120°) بدقة من نصف الزاوية -240°.","−√((1+(−1/2))/2)","2","−2"),
        ("بسّط cot x+sec x","(cos²x+sin x)/(sin x cos x)","−((cos²x+sin x)/(sin x cos x))","((cos²x+sin x)/(sin x cos x))+1"),
        ("بسّط sin²x+tan²x","1−cos²x+sec²x−1","−(1−cos²x+sec²x−1)","(1−cos²x+sec²x−1)+1"),
        ("بسّط cos2x","cos²x−sin²x","−(cos²x−sin²x)","(cos²x−sin²x)+1"),
        ("بسّط cos²(x/2)","(1+cos x)/2","−((1+cos x)/2)","((1+cos x)/2)+1"),
        ("بسّط (1−cos2x)/2","sin²x","−(sin²x)","(sin²x)+1"),
        ("بسّط cos a cos b","(cos(a−b)+cos(a+b))/2","−((cos(a−b)+cos(a+b))/2)","((cos(a−b)+cos(a+b))/2)+1"),
        ("أوجد sin(22.5°) بدقة من نصف الزاوية 45.0°.","√((1−(√2/2))/2)","2","−2"),
        ("أوجد cos(67.5°) بدقة من نصف الزاوية 135.0°.","√((1+(−(√2/2)))/2)","2","−2"),
        ("أوجد tan(157.5°) بدقة من نصف الزاوية 315.0°.","−√((1−(√2/2))/(1+(√2/2)))","2","−2"),
        ("بسّط sin⁴x","(3−4cos2x+cos4x)/8","−((3−4cos2x+cos4x)/8)","((3−4cos2x+cos4x)/8)+1"),
        ("بسّط cos²x","(1+cos2x)/2","−((1+cos2x)/2)","((1+cos2x)/2)+1"),
        ("بسّط sin(7x)cos(3x)","(sin(10x)+sin(4x))/2","−((sin(10x)+sin(4x))/2)","((sin(10x)+sin(4x))/2)+1"),
        ("بسّط cos(7x)+cos(3x)","2cos(5x)cos(2x)","−(2cos(5x)cos(2x))","(2cos(5x)cos(2x))+1"),
        ("أوجد sin(22.5°) بدقة من نصف الزاوية 45.0°.","√((1−(√2/2))/2)","2","−2"),
        ("أوجد cos(112.5°) بدقة من نصف الزاوية 225.0°.","−√((1+(−(√2/2)))/2)","2","−2"),
        ("بسّط cos(7x)sin(3x)","(sin(10x)−sin(4x))/2","−((sin(10x)−sin(4x))/2)","((sin(10x)−sin(4x))/2)+1"),
        ("إذا cosθ=5/13 والزاوية في الربع 1، فما cos(θ/2)؟","√(9/13)","−√(9/13)","0"),
        ("إذا cosθ=-8/17 والزاوية في الربع 2، فما cos(θ/2)؟","√(9/34)","−√(9/34)","0"),
        ("إذا cosθ=12/13 والزاوية في الربع 4، فما cos(θ/2)؟","−√(25/26)","√(25/26)","0"),
        ("أوجد sin(22.5°) بدقة من نصف الزاوية 45.0°.","√((1−(√2/2))/2)","2","−2"),
        ("أوجد cos(67.5°) بدقة من نصف الزاوية 135.0°.","√((1+(−(√2/2)))/2)","2","−2"),
        ("أوجد tan(157.5°) بدقة من نصف الزاوية 315.0°.","−√((1−(√2/2))/(1+(√2/2)))","2","−2"),
        ("أوجد sin(22.5°) بدقة من نصف الزاوية 45.0°.","√((1−(√2/2))/2)","2","−2"),
        ("أوجد cos(67.5°) بدقة من نصف الزاوية 135.0°.","√((1+(−(√2/2)))/2)","2","−2"),
        ("بسّط sin2x","2sin x cos x","−(2sin x cos x)","(2sin x cos x)+1"),
        ("إذا cosθ=5/13 والزاوية في الربع 4، فما cos(θ/2)؟","−√(9/13)","√(9/13)","0"),
        ("بسّط sin(5x)cos(2x)","(sin(7x)+sin(3x))/2","−((sin(7x)+sin(3x))/2)","((sin(7x)+sin(3x))/2)+1"),
        ("حل cos2x=cos x في [0,2π).","0، 2π/3، 4π/3","لا حلول","جميع قيم الفترة"),
        ("d=18²sin80°/9.8؛ قرب إلى منزلتين","32.56 م","16.28 م","66.12 م"),
        ("إذا cosθ=1/2 وsin(θ/2)=1/M، فما M؟","2","1/2","√2")
    ];
    private static int G11DhIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11DhBank.Length;
    private static int G11DhRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11DhPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        var z=G11DhBank[G11DhIndex(p)];int r=G11DhRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر خطوة أو نتيجة البرهان الصحيحة على المجال المشترك: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11DhSolve(string f,IReadOnlyDictionary<string,int> p)=>(G11DhRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11DhVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var z=G11RtSlots(raw);int r=G11DhRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private const string G11TePrefix="uae.g11.unified.u10.l05.";
    private static bool G11TeSupports(string? f)=>f==G11TePrefix+"proof_step_choice"||G11TeRootSupports(f);
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11TeBank=[
        ("حل 3tan x−1=2tan x لجميع القيم الحقيقية.","π/4+πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 5sin x=3sin x+1 لجميع القيم الحقيقية.","π/6+2πk أو 5π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 4sin²x+1=2 لجميع القيم الحقيقية.","π/6+2πk أو 5π/6+2πk أو 7π/6+2πk أو 11π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2cot²x+1=3 لجميع القيم الحقيقية.","π/4+πk أو 3π/4+πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x sin x=2cos x [0,2π).","π/2، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل cos⁴x+2cos²x−3=0 [0,2π).","0، π","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin x cos x=cos x [0,2π).","π/6، π/2، 5π/6، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل 2cos²x+2cos x−1=cos x [0,2π).","π/3، π، 5π/3","لا حلول","جميع القيم الحقيقية"),
        ("في نموذج مدى مثالي d=v²sin2θ/g، v=28، g=9.8. حدّد مجال زاوية الإطلاق الذي يحقق d≥65 (0°≤θ≤90°).","[27.17°,62.83°]","[0°,90°]","لا توجد زاوية"),
        ("في نموذج مدى مثالي d=v²sin2θ/g، v=32، g=9.8. حدّد مجال زاوية الإطلاق الذي يحقق d≥65 (0°≤θ≤90°).","[19.23°,70.77°]","[0°,90°]","لا توجد زاوية"),
        ("في نموذج مدى مثالي d=v²sin2θ/g، v=28، g=9.8. حدّد مجال زاوية الإطلاق الذي يحقق d≥50 (0°≤θ≤90°).","[19.34°,70.66°]","[0°,90°]","لا توجد زاوية"),
        ("حل 2cos²x+sin x−1=0 [0,2π).","π/2، 7π/6، 11π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل 1−cos x=sin²x [0,2π).","0، π/2، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل cot²x csc²x+2csc²x−cot²x=2 [0,2π).","π/2، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل csc x−cot x=−1 [0,2π).","3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل sec x−1=tan x [0,2π).","0","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x=sin x+1 [0,2π).","0، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل 7sin x+3=sin x لجميع القيم الحقيقية.","7π/6+2πk أو 11π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 5tan x−8=4tan x−7 لجميع القيم الحقيقية.","π/4+πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 3−8sec x=5−7sec x لجميع القيم الحقيقية.","2π/3+2πk أو 4π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 5csc x=3csc x+4 لجميع القيم الحقيقية.","π/6+2πk أو 5π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 6cot x−√3=5cot x لجميع القيم الحقيقية.","π/6+πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 8cos x=6cos x+1 لجميع القيم الحقيقية.","π/3+2πk أو 5π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 7=sec²x+3 لجميع القيم الحقيقية.","π/3+2πk أو 2π/3+2πk أو 4π/3+2πk أو 5π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 3=4cos²x+1 لجميع القيم الحقيقية.","π/4+2πk أو 3π/4+2πk أو 5π/4+2πk أو 7π/4+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 5+cot²x=6 لجميع القيم الحقيقية.","π/4+πk أو 3π/4+πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 15=3csc²x+3 لجميع القيم الحقيقية.","π/6+2πk أو 5π/6+2πk أو 7π/6+2πk أو 11π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 3tan²x−2=1 لجميع القيم الحقيقية.","π/4+πk أو 3π/4+πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 8+sin²x=9 لجميع القيم الحقيقية.","π/2+2πk أو 3π/2+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin⁴x+3sin²x−4=0 [0,2π).","π/2، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل −sin x=−2sin x cos x [0,2π).","0، π/3، π، 5π/3","لا حلول","جميع القيم الحقيقية"),
        ("حل 2cot x=2cot x sin²x [0,2π).","π/2، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل csc²x−csc x+4=6 [0,2π).","π/6، 5π/6، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل cos³x+cos²x−cos x=1 [0,2π).","0، π","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin²x=sin x+1 [0,2π).","π/2، 7π/6، 11π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل 1=cot²x+csc x [0,2π).","π/2، 7π/6، 11π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل sec x=tan x+1 [0,2π).","0","لا حلول","جميع القيم الحقيقية"),
        ("حل tan²x=1−sec x [0,2π).","0، 2π/3، 4π/3","لا حلول","جميع القيم الحقيقية"),
        ("حل csc x+cot x=1 [0,2π).","π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل 2−2cos²x=sin x+1 [0,2π).","π/2، 7π/6، 11π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x−2=sin x−2 [0,2π).","π/4، 5π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin x=2−2cos x [0,2π).","0، π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل cot²x csc²x−cot²x=1 [0,2π).","π/4، 3π/4، 5π/4، 7π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل sec²x−1+tan x−tan x=1 [0,2π).","π/4، 3π/4، 5π/4، 7π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل sec²x tan²x+3sec²x−2tan²x=3 [0,2π).","0، π","لا حلول","جميع القيم الحقيقية"),
        ("حل tan²x/sec x+cos x=2 [0,2π).","π/3، 5π/3","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x/(1+sin x)+(1+sin x)/cos x=4 [0,2π).","π/3، 5π/3","لا حلول","جميع القيم الحقيقية"),
        ("حل (sin x+cos x)/tan x+(1−sin x)/sin x=cos x [0,2π).","لا حلول","x=π/7","جميع القيم الحقيقية"),
        ("حل cot x cos x+1=1/(sec x−1)+sin x/tan²x [0,2π).","π/3، 5π/3","لا حلول","جميع القيم الحقيقية"),
        ("في نموذج المدى بالقدم d=v²sin2θ/32، إذا v=40 ft/s، أوجد مجال الزوايا عندما d≥25 ft، ثم عندما d≥40 ft.","الأول [15°,75°]؛ الثاني [26.57°,63.43°].","لا يوجد حل","جميع القيم الحقيقية"),
        ("في نموذج ارتفاع h=v²sin²θ/(2g)، g=9.8، θ=50° وh=4م. أوجد السرعة v وزمن بلوغ القمة t=v sinθ/g.","v≈11.56 م/ث؛ t≈0.90 ث.","لا يوجد حل","جميع القيم الحقيقية"),
        ("مركبتا متجه PR هما PV=PR sinθ وPH=PR cosθ. متى تتساويان إذا PR>0 والزاوية حادة؟","45°","30°","60°"),
        ("حل بيانياً 3cos x=e^x+1 في [0.00,6.28) بالراديان إلى أقرب جزء من مئة.","0.49","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل بيانياً sin x+cos x=2x في [0.00,6.28) بالراديان إلى أقرب جزء من مئة.","0.70","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل بيانياً x²=2cos x+x في [0.00,6.28) بالراديان إلى أقرب جزء من مئة.","1.34","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل بيانياً x ln(x+1)+3x cos x=2 في [0.00,6.28) بالراديان إلى أقرب جزء من مئة.","0.71، 1.37، 4.30","لا يوجد حل","جميع القيم الحقيقية"),
        ("نموذج حرارة T=10cos(π(x−7)/6)+65، x بالشهور ويناير x=1. (أ) T(1). (ب) الأشهر التي فيها T>70. (ج) العظمى ووقت حدوثها.","أ:55°؛ ب: 5<x<9، الأشهر الصحيحة 6،7،8؛ ج:75° عند x=7.","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل sin²x cos x−cos x=0 [0,2π).","π/2، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل cos²x−sin²x−1=0 [0,2π).","0، π","لا حلول","جميع القيم الحقيقية"),
        ("حل csc²x−2cot x=0 [0,2π).","π/4، 5π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل tan³x−tan x=0 [0,2π).","0، π/4، 3π/4، π، 5π/4، 7π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل 4tan x=2sec²x [0,4π).","π/4، 5π/4، 9π/4، 13π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin²x+1=−3sin x [0,4π).","7π/6، 3π/2، 11π/6، 19π/6، 7π/2، 23π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل csc x cot²x=csc x [0,4π).","π/4، 3π/4، 5π/4، 7π/4، 9π/4، 11π/4، 13π/4، 15π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل sec x+4=2sec x+2 [0,4π).","π/3، 5π/3، 7π/3، 11π/3","لا حلول","جميع القيم الحقيقية"),
        ("دائرة نصف قطرها 6 سم. (أ) قوس طوله 8π سم، احسب الزاوية المركزية. (ب) مساحة قطعة دائرية A=r²(α−sinα)/2. أوجد α إذا A=9π سم²، 0<α<2π.","أ:4π/3؛ ب:α≈2.31 راديان.","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة 1>2sin x في [0,2π).","[0,π/6) ∪ (5π/6,2π)","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة 0<2cos x−1 في [0,2π).","[0,π/3) ∪ (5π/3,2π)","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة cos(π/2−x)≥1/2 في [0,2π).","[π/6,5π/6]","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة sin(x−π/2)≤tan x cot x في [0,2π).","(0,π/2) ∪ (π/2,π) ∪ (π,3π/2) ∪ (3π/2,2π)","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة cos x≤−1/2 في [0,2π).","[2π/3,4π/3]","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة 2sin x−1<0 في [0,2π).","[0,π/6) ∪ (5π/6,2π)","لا يوجد حل","جميع القيم الحقيقية"),
        ("في نموذج الانكسار n₁sin i=n₂sin r، n₁=1 وi=35°. (أ) أوجد r عند n₂=1.25،1.4،1.6،1.8. (ب) ما أثر رفع i إلى 70°؟","أ: 1.25: 27.31°, 1.4: 24.19°, 1.6: 21.01°, 1.8: 18.58°؛ ب: زاوية الانكسار تزيد لكل وسط، لكنها لا تتضاعف بالضرورة.","لا يوجد حل","جميع القيم الحقيقية"),
        ("طالب حل tan²x−tan x=0 فكتب x=π/4+kπ فقط. ما الخطأ والحل العام؟","أهمل العامل tan x=0؛ الحل x=kπ أو π/4+kπ.","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل 8sin⁵x−6sin³x=0 [0,2π).","0، π/3، 2π/3، π، 4π/3، 5π/3","لا حلول","جميع القيم الحقيقية"),
        ("حل 4cos²x−4sin²x cos²x+3sin²x=3 [0,2π).","π/6، π/2، 5π/6، 7π/6، 3π/2، 11π/6","لا حلول","جميع القيم الحقيقية"),
        ("هل حلّا csc x=2 وcot²x+1=4 متساويان؟","لا؛ الثانية تعني csc x=±2، والأولى موجبة فقط.","لا يوجد حل","جميع القيم الحقيقية"),
        ("نموذج أعداد حيوان P(t)=20000+6000cos(πt/6). أوجد السعة والدور وارسم.","السعة6000؛ الدور12 سنة؛ المتوسط20000.","لا يوجد حل","جميع القيم الحقيقية"),
        ("إذا f=2x²−3x+2 وg=5x+1، أوجد f−g.","2x²−8x+1","لا يوجد حل","جميع القيم الحقيقية"),
        ("إذا f=2x²−3x+2 وg=5x+1، أوجد fg.","10x³−13x²+7x+2","لا يوجد حل","جميع القيم الحقيقية"),
        ("إذا f=2x²−3x+2 وg=5x+1، أوجد f/g.","(2x²−3x+2)/(5x+1)، x≠−1/5","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل 4x/(m−nx)=3 بدلالة m,n الموجبين.","x=3m/(4+3n)","لا يوجد حل","جميع القيم الحقيقية"),
        ("إذا cos x=−0.6، أوجد sin(x−π/2).","0.6","−0.6","0"),
        ("حل sin x+cos x tan²x=0 لجميع القيم الحقيقية.","0+2πk أو 3π/4+2πk أو π+2πk أو 7π/4+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2cos x=1 لجميع القيم الحقيقية.","π/3+2πk أو 5π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل المتباينة sin3x<sin x في [0,2π).","(π/4,3π/4) ∪ (π,5π/4) ∪ (7π/4,2π)","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة 3cos x≥sin2x في [0,2π).","[0,π/2] ∪ [3π/2,2π)","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة sec x<2cos x في [0,2π).","[0,π/4) ∪ (π/2,3π/4) ∪ (5π/4,3π/2) ∪ (7π/4,2π)","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة csc2x>1 في [0,2π).","(0,π/4) ∪ (π/4,π/2) ∪ (π,5π/4) ∪ (5π/4,3π/2)","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة 2tan2x<0 في [0,2π).","(π/4,π/2) ∪ (3π/4,π) ∪ (5π/4,3π/2) ∪ (7π/4,2π)","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة tan x≥sin x في [0,2π).","[0,π/2) ∪ [π,3π/2)","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة sin2x≥cos x في [0,2π).","[π/6,π/2] ∪ [5π/6,3π/2]","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل 3sec x+4=sec x [0,2π).","2π/3، 4π/3","لا حلول","جميع القيم الحقيقية"),
        ("حل 3tan x+2=tan x+4 [0,2π).","π/4، 5π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل 4cos²x+1=2 [0,2π).","π/3، 2π/3، 4π/3، 5π/3","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x−1=sin x [0,2π).","0، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x tan x−sin²x=0 لجميع القيم الحقيقية.","0+2πk أو π+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 4sin²x+2=2sin²x+4 لجميع القيم الحقيقية.","π/2+2πk أو 3π/2+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x+cos x=0 لجميع القيم الحقيقية.","3π/4+πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sec x+tan x=0 لجميع القيم الحقيقية.","لا حلول","x=π/7","جميع القيم الحقيقية"),
        ("حل 5−5cos²x=1+sin²x لجميع القيم الحقيقية.","π/6+2πk أو 5π/6+2πk أو 7π/6+2πk أو 11π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("في نموذج مدى مثالي d=v²sin2θ/g، v=70، g=32. حدّد مجال زاوية الإطلاق الذي يحقق d≥120 (0°≤θ≤90°).","[25.80°,64.20°]","[0°,90°]","لا توجد زاوية"),
        ("عجلة ارتفاعها h(t)=60−50cos(πt/20) بالمتر. أوجد h(0) وأول زمن للارتفاع الأقصى.","10م؛ 20 ثانية.","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل sin x cos x−cos x/2=0 [0°,180°].","30°، 90°، 150°","لا حلول","جميع القيم الحقيقية"),
        ("حل sin2x=cos x [0,2π].","π/6، π/2، 5π/6، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x−1=0 لجميع القيم الحقيقية.","0+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos2x+cos x=0 لجميع القيم الحقيقية.","60°+360°k أو 180°+360°k أو 300°+360°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin x=1 لجميع القيم الحقيقية.","π/6+2πk أو 5π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("عجلة h(t)=25−20cos(2πt/60) متر؛ أول زمن موجب للوصول إلى 35م؟","20.00 ث.","0 ث","60 ث"),
        ("عجلة h(t)=25−20cos(2πt/60) متر؛ أول زمن موجب للوصول إلى 45م؟","30.00 ث.","0 ث","60 ث"),
        ("حل 2sin²x−sin x−3=0 [0,2π].","3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x=1−cos x [0°,360°).","0°، 90°","لا حلول","جميع القيم الحقيقية"),
        ("حل sin²x+2cos²x=3 لجميع القيم الحقيقية.","لا حلول","x=π/7","جميع القيم الحقيقية"),
        ("حل cos²x+2=3−sin²x","جميع الأعداد الحقيقية","لا حلول","x=0 فقط"),
        ("حل sec²x−tan⁴x=1 لجميع القيم الحقيقية.","0°+180°k أو 45°+180°k أو 135°+180°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x cot x−cos²x=0 لجميع القيم الحقيقية.","π/2+2πk أو 3π/2+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x/cot x+2sin²x=0 لجميع القيم الحقيقية.","7π/6+2πk أو 11π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin x−1=0 [0°,360°].","30°، 150°","لا حلول","جميع القيم الحقيقية"),
        ("حل cos²x−2cos x+1=0 [0°,360°].","0°، 360°","لا حلول","جميع القيم الحقيقية"),
        ("حل cos2x−cos x=0 [0°,360°].","0°، 120°، 240°، 360°","لا حلول","جميع القيم الحقيقية"),
        ("حل 2cos x=−1 [0°,360°].","120°، 240°","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x=√3/2 [0°,360°].","30°، 330°","لا حلول","جميع القيم الحقيقية"),
        ("حل sin2x=√3/2 [0°,360°].","30°، 60°، 210°، 240°","لا حلول","جميع القيم الحقيقية"),
        ("حل cos2x=2−3sin x [0°,360°].","30°، 90°، 150°","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x−cos x=1 [0°,360°].","90°، 180°","لا حلول","جميع القيم الحقيقية"),
        ("حل 4sin²x=3 لجميع القيم الحقيقية.","π/3+2πk أو 2π/3+2πk أو 4π/3+2πk أو 5π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 4cos²x=1 لجميع القيم الحقيقية.","π/3+2πk أو 2π/3+2πk أو 4π/3+2πk أو 5π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos2x sin x=−1 لجميع القيم الحقيقية.","π/2+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin(x/2)+cos(x/2)=√2 لجميع القيم الحقيقية.","π/2+4πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos2x−4cos x=−3 لجميع القيم الحقيقية.","0+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin(x/2)+cos x=1 لجميع القيم الحقيقية.","0+4πk أو π/3+4πk أو 5π/3+4πk أو 2π+4πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos2x−sin²x+2=0 لجميع القيم الحقيقية.","90°+360°k أو 270°+360°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin²x+sin x=0 لجميع القيم الحقيقية.","0°+360°k أو 180°+360°k أو 270°+360°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin²x−1=0 لجميع القيم الحقيقية.","45°+360°k أو 135°+360°k أو 225°+360°k أو 315°+360°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x+2cos x sin x=0 لجميع القيم الحقيقية.","90°+360°k أو 210°+360°k أو 270°+360°k أو 330°+360°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos2x sin x=1 لجميع القيم الحقيقية.","270°+360°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x tan x+tan x=0 لجميع القيم الحقيقية.","0°+180°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("طول النهار d=12+4sin(2πt/360)، t أيام من الاعتدال. (أ) متى d=10؟ (ب) متى d≥10 ضمن [0,360)؟","أ: t=210،330. ب: [0,210] ∪ [330,360).","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل sin²2x+cos²x=0 لجميع القيم الحقيقية.","π/2+2πk أو 3π/2+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل tan²x−2tan x+1=0 لجميع القيم الحقيقية.","π/4+πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos²x−3cos x=−2 لجميع القيم الحقيقية.","0+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin2x+cos x=0 لجميع القيم الحقيقية.","π/2+2πk أو 7π/6+2πk أو 3π/2+2πk أو 11π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل tan x=−1 لجميع القيم الحقيقية.","3π/4+πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos6x=1 لجميع القيم الحقيقية.","0+π/3k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x−1=−cos2x لجميع القيم الحقيقية.","0+2πk أو π/6+2πk أو 5π/6+2πk أو π+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2cos²x=−cos x لجميع القيم الحقيقية.","π/2+2πk أو 2π/3+2πk أو 4π/3+2πk أو 3π/2+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos²x=3/4 [0°,360°].","30°، 150°، 210°، 330°","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin²x=1 [90°,270°).","135°، 225°","لا حلول","جميع القيم الحقيقية"),
        ("حل sin2x+cos x=0 [0,2π].","π/2، 7π/6، 3π/2، 11π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل sin²x=3cos²x [0,π/2].","π/3","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin x+1=0 [180°,360°).","210°، 330°","لا حلول","جميع القيم الحقيقية"),
        ("حل 4sin²x−3=0 [180°,360°).","240°، 300°","لا حلول","جميع القيم الحقيقية"),
        ("حل cos2x−3cos x=1 لجميع القيم الحقيقية.","2π/3+2πk أو 4π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin²x=1−cos x لجميع القيم الحقيقية.","0+2πk أو 2π/3+2πk أو 4π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos²x−3/2=−(5/2)cos x لجميع القيم الحقيقية.","π/3+2πk أو 5π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 4cos x−2cos x=−1 لجميع القيم الحقيقية.","2π/3+2πk أو 4π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x+cos x=0 لجميع القيم الحقيقية.","135°+180°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل tan x+sin x=0 لجميع القيم الحقيقية.","0°+180°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin²x=2sin x+3 لجميع القيم الحقيقية.","270°+360°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 4sin²x=−4sin x−1 لجميع القيم الحقيقية.","210°+360°k أو 330°+360°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin²x=−3sin x+2 لجميع القيم الحقيقية.","π/6+2πk أو 5π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2cos²x−3sin x=3 لجميع القيم الحقيقية.","7π/6+2πk أو 3π/2+2πk أو 11π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin²x+cos2x=−cos x لجميع القيم الحقيقية.","π/2+2πk أو π+2πk أو 3π/2+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2cos²x=cos x لجميع القيم الحقيقية.","π/3+2πk أو π/2+2πk أو 3π/2+2πk أو 5π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x sin2x−2sin x−2=0 لجميع القيم الحقيقية.","3π/2+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin²x+(1−√2)sin x=√2/2 لجميع القيم الحقيقية.","π/4+2πk أو 3π/4+2πk أو 7π/6+2πk أو 11π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin2x+1=sin x+cos x لجميع القيم الحقيقية.","0°+360°k أو 90°+360°k أو 135°+360°k أو 315°+360°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 1−sin²x+cos x=3/4 لجميع القيم الحقيقية.","60°+360°k أو 300°+360°k، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin x=−sin2x لجميع القيم الحقيقية.","0+πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x tan x−2cos²x=−1 لجميع القيم الحقيقية.","π/6+2πk أو 5π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("برج ارتفاعه 450م وظله 1200م. احسب زاوية ارتفاع الشمس.","20.56°","45°","90°"),
        ("عمق مدّ h(t)=8+3sin(π(t−2)/6)، t بالساعات من منتصف الليل. ما أقصى عمق ومتى ضمن [0,24]؟","11م عند t=5،17 ساعة.","لا يوجد حل","جميع القيم الحقيقية"),
        ("في نموذج سنيل n₁sin i=n₂sin r، n₁=1,n₂=2.4,i=30°. احسب r وفسّر استخدام القياسات لتقدير n₂.","r≈12.02°؛ n₂=n₁sin i/sin r عند sin r≠0.","لا يوجد حل","جميع القيم الحقيقية"),
        ("إزاحة وتر D=0.8sin(4x)sin(100t) مم. عند x=π/8، أوجد أول t>0 بحيث D=0.4 مم.","t=π/600 ث≈0.00524 ث.","π/100 ث","π/300 ث"),
        ("حل sin x≥1/2 في [0,2π) باستعمال جدول ورسم وتحليل، ثم حل cos x≥√2/2 و2sin x≤√3 و−sin x≥0 وcos x<1/2.","الأساسية [π/6,5π/6]؛ (i) [0,π/4]∪[7π/4,2π)؛ (ii) [0,π/3]∪[2π/3,2π)؛ (iii) {0}∪[π,2π)؛ (iv) (π/3,5π/3).","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل المتباينة sin2x<sin x في [0,2π).","(π/3,π) ∪ (5π/3,2π)","لا يوجد حل","جميع القيم الحقيقية"),
        ("استثمار 3000 بفائدة سنوية مركبة 5%. احسب الرصيد بعد خمس سنوات وزمن المضاعفة.","3828.84؛ 14.21 سنة.","لا يوجد حل","جميع القيم الحقيقية"),
        ("احتمال الحصول على العدد 5 ثلاث مرات عند رمي مكعب عادل ثلاث مرات؟","1/216","1/6","1/36"),
        ("نمط نقاط صفان، في الخطوة n يوجد n+2 نقطة في كل صف. اكتب عدد النقاط.","2(n+2)","2n","n(n+2)"),
        ("عوامة فرق أعلى وأدنى ارتفاع 6م والدور 12ث، تبدأ عند التوازن وتتحرك صعوداً. اكتب نموذجاً وارسمه واحسب h(15).","h=3sin(πt/6)؛ h(15)=3م.","لا يوجد حل","جميع القيم الحقيقية"),
        ("متتالية حسابية فيها a₁=5,aₙ=45,Sₙ=275. أوجد أول ثلاثة حدود.","5،9،13","لا يوجد حل","جميع القيم الحقيقية"),
        ("متتالية حسابية فيها a₁=-8,aₙ=58,Sₙ=300. أوجد أول ثلاثة حدود.","-8،-2،4","لا يوجد حل","جميع القيم الحقيقية"),
        ("متتالية حسابية n=9,aₙ=43,Sₙ=207. أوجد أول ثلاثة حدود.","3،8،13","لا يوجد حل","جميع القيم الحقيقية"),
        ("متتالية حسابية n=7,aₙ=0,Sₙ=42. أوجد أول ثلاثة حدود.","12،10،8","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل 2sin x=1 لجميع القيم الحقيقية.","π/6+2πk أو 5π/6+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل 4cos²x=1 لجميع القيم الحقيقية.","π/3+2πk أو 2π/3+2πk أو 4π/3+2πk أو 5π/3+2πk، k∈ℤ","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x cos x=2cos x [0,2π).","π/2، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل cos⁴x−1=0 [0,2π).","0، π","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x=1+cos x [0,2π).","π/2، π","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin²x=sin x+1 [0,2π).","π/2، 7π/6، 11π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل sec x=tan x+1 [0,2π).","0","لا حلول","جميع القيم الحقيقية"),
        ("حل tan²x=1 [0,2π).","π/4، 3π/4، 5π/4، 7π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل 2cos x+1=0 [0,2π).","2π/3، 4π/3","لا حلول","جميع القيم الحقيقية"),
        ("حل sin2x=sin x [0,2π).","0، π/3، π، 5π/3","لا حلول","جميع القيم الحقيقية"),
        ("حل المتباينة sin x≥1/2 في [0,2π).","[π/6,5π/6]","لا يوجد حل","جميع القيم الحقيقية"),
        ("حل cos x=2 [0,2π).","لا حلول","x=π/7","جميع القيم الحقيقية"),
        ("حل 4sin²x=1 [0,2π).","π/6، 5π/6، 7π/6، 11π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x sin x=cos x [0,2π).","π/2، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin²x=sin x+1 [0,2π).","π/2، 7π/6، 11π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل sec x=tan x+1 [0,2π).","0","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x=1+cos x [0,2π).","π/2، π","لا حلول","جميع القيم الحقيقية"),
        ("حل tan x=1 [0,2π).","π/4، 5π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x=2 [0,2π).","لا حلول","x=π/7","جميع القيم الحقيقية"),
        ("حل sin x=−1/2 [0,2π).","7π/6، 11π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x=1/2 [0,2π).","π/3، 5π/3","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x cos x=cos x/2 [0,2π).","π/6، π/2، 5π/6، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل cos²x+2cos x+1=0 [0,2π).","π","لا حلول","جميع القيم الحقيقية"),
        ("حل tan²x=1 [0,2π).","π/4، 3π/4، 5π/4، 7π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x=1+cos x [0,2π).","π/2، π","لا حلول","جميع القيم الحقيقية"),
        ("حل sin x=1/2 [0,2π).","π/6، 5π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x=−1 [0,2π).","π","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin²x=sin x+1 [0,2π).","π/2، 7π/6، 11π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل tan x=1 [0,2π).","π/4، 5π/4","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x=2 [0,2π).","لا حلول","x=π/7","جميع القيم الحقيقية"),
        ("حل sin2x=cos x [0,2π).","π/6، π/2، 5π/6، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل 2sin x=1 [0,2π).","π/6، 5π/6","لا حلول","جميع القيم الحقيقية"),
        ("حل cos x(sin x−1/2)=0 [0,2π).","π/6، π/2، 5π/6، 3π/2","لا حلول","جميع القيم الحقيقية"),
        ("حل المتباينة cos x<1/2 في [0,2π).","(π/3,5π/3)","لا يوجد حل","جميع القيم الحقيقية")
    ];
    private static int G11TeIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11TeBank.Length;
    private static int G11TeRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11TePrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11TeRootSupports(f))return G11TeRootPrompt(p);var z=G11TeBank[G11TeIndex(p)];int r=G11TeRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر خطوة أو نتيجة البرهان الصحيحة على المجال المشترك: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11TeSolve(string f,IReadOnlyDictionary<string,int> p)=>G11TeRootSupports(f)?G11TeRootSolve(p):(G11TeRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11TeVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11TeRootSupports(f))return G11TeRootVerify(p,raw);var z=G11RtSlots(raw);int r=G11TeRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private static bool G11TeRootSupports(string? f)=>f==G11TePrefix+"bounded_root_set_degrees";
    private static (int Mode,int Angle,int Cycles,int Scale) G11TeRootData(IReadOnlyDictionary<string,int> p)=>(p["m"]%6,new[]{30,45,60}[p["a"]%3],1+p["b"]%3,1+p["t"]%3);
    private static string G11TeRootPrompt(IReadOnlyDictionary<string,int> p)
    {
        var (m,a,c,k)=G11TeRootData(p);
        var e=m switch{0=>$"sin({k}x)=sin({a}°)",1=>$"cos({k}x)=cos({a}°)",2=>$"tan({k}x)=tan({a}°)",3=>$"sin²({k}x)=sin²({a}°)",4=>$"cos({k}x)(sin({k}x)-sin({a}°))=0",_=>$"cos²({k}x)=cos²({a}°)"};
        return $"حل {e} في [0,{360*c}°). أدخل جميع قياسات x بالدرجات، مفصولة بفواصل، بالكسور الدقيقة عند الحاجة.";
    }
    private static string G11TeRootSolve(IReadOnlyDictionary<string,int> p)
    {
        var(m,a,c,k)=G11TeRootData(p);
        int[] residues=m switch{0=>[a,180-a],1=>[a,360-a],2=>[a,a+180],3=>[a,180-a,180+a,360-a],4=>[a,90,180-a,270],_=>[a,180-a,180+a,360-a]};
        return string.Join(",",Enumerable.Range(0,c*k).SelectMany(j=>residues.Select(v=>(N:(long)v+360L*j,D:(long)k))).OrderBy(v=>(double)v.N/v.D).Select(v=>LogPropRat(v.N,v.D)));
    }
    private static bool G11TeRootVerify(IReadOnlyDictionary<string,int> p,string raw)
    {
        var(m,a,c,k)=G11TeRootData(p);
        var z=G11RtSlots(raw);int expected=(m<3?2:4)*c*k;
        if(z.Length!=expected)return false;
        var seen=new HashSet<long>();
        foreach(string s in z)
        {
            if(!LogPropParse(s,out long n,out long d)||d<=0||n<0)return false;
            var u=(System.Numerics.BigInteger)n*k;
            if(u%d!=0||u>=(System.Numerics.BigInteger)360*c*k*d)return false;
            long v=(long)(u/d);long r=v%360;
            long t=r%180;
            bool valid=m switch{0=>r==a||r==180-a,1=>r==a||r==360-a,2=>t==a,3=>t==a||t==180-a,4=>r==90||r==270||r==a||r==180-a,_=>t==a||t==180-a};
            if(!valid||!seen.Add(v))return false;
        }
        return true;
    }

    private const string G11RfPrefix="uae.g11.unified.u11.l01.";
    private static bool G11RfSupports(string? f)=>f==G11RfPrefix+"proof_step_choice"||G11RfCoord(f);
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11RfBank=[
        ("مبنيان A(0,3) وB(11,5) على جانب طريق y=0. حدد نقطة P على الطريق لتقليل AP+PB.","(33/8,0)","(11,0)","(0,0)"),
        ("مبنيان A(0,4) وB(13,6) على جانب طريق y=0. حدد نقطة P على الطريق لتقليل AP+PB.","(26/5,0)","(13,0)","(0,0)"),
        ("مبنيان A(0,5) وB(15,7) على جانب طريق y=0. حدد نقطة P على الطريق لتقليل AP+PB.","(25/4,0)","(15,0)","(0,0)"),
        ("A(1,2)→A′(1,−2) وB(3,5)→B′(3,−5). ما التحويل؟","انعكاس حول x","انعكاس حول y","إزاحة"),
        ("لماذا A(−3,2) وA′(3,2) وB(−1,4) وB′(1,4) صورتان حول y؟","القطع أفقية ومنتصفها على y","القطع رأسية","المسافات غير متساوية"),
        ("إذا كان ABCD ينعكس إلى EFGH بالترتيب، ما صورة الضلع CD؟","GH","EF","FG"),
        ("انعكس P(3,−5) حول x ثم y. أوجد P″.","(−3,5)","(3,5)","(−3,−5)"),
        ("مثلث رؤوسه (1,2),(4,2),(2,5)، وصورته (1,−2),(4,−2),(2,−5). حدد التحويل.","انعكاس حول x","إزاحة رأسية ثابتة","انعكاس حول y"),
        ("A(1,3)→A′(3,1) وB(2,5)→B′(5,2). حدد المرآة.","y=x","x=0","y=0"),
        ("A(1,2) وA′(7,2)، B(2,4) وB′(6,4). ما خط الانعكاس؟","x=4","y=4","x=0"),
        ("انعكاس متتالٍ حول x=2 ثم x=7. ما الإزاحة المكافئة؟","(10,0)","(5,0)","(−10,0)"),
        ("مثلث رؤوسه (1,1),(4,1),(2,3). أي صورة انعكاس حول y؟","(−1,1),(−4,1),(−2,3)","(1,−1),(4,−1),(2,−3)","(2,1),(5,1),(3,3)"),
        ("ما نتيجة انعكاس نقطة مرتين حول المستقيم نفسه؟","النقطة الأصلية","دوران 90°","إزاحة غير صفرية"),
        ("سداسي ABCDEF وصورته A′B′C′D′E′F′. ما صورة الزاوية BCD؟","B′C′D′","A′B′C′","C′D′E′"),
        ("A(2,1)→A′(2,7)، B(5,2)→B′(5,6). أين خط الانعكاس؟","y=4","x=4","y=0"),
        ("تحويل يحفظ المسافة ويعكس ترتيب الرؤوس حول مستقيم ثابت. حدده.","انعكاس","إزاحة","تمدد بمعامل 2"),
        ("انعكس A(2,3) حول y، ثم أزيح إلى (4,1). ما متجه الإزاحة؟","(6,−2)","(2,−2)","(−6,2)"),
        ("إذا كان متوسط 2x و4x و12 يساوي 10، أوجد x.","3","لا توجد نتيجة","المعطيات غير كافية"),
        ("مثلث فيه A=38°، B=67°، a=10. حل المثلث لأقرب عُشر.","C=75°، b=15.0، c=15.7","لا توجد نتيجة","المعطيات غير كافية"),
        ("أوجد المسافة بين (−2,1) و(4,9).","10","14","100"),
        ("إذا sin θ=5/13 وθ حادة، أوجد cos θ.","12/13","لا توجد نتيجة","المعطيات غير كافية"),
        ("إذا tan θ=3/4 وθ حادة، أوجد cot θ.","4/3","لا توجد نتيجة","المعطيات غير كافية"),
        ("إذا cos θ=8/17 وθ حادة، أوجد sin θ.","15/17","لا توجد نتيجة","المعطيات غير كافية"),
        ("إذا csc θ=13/5 وθ حادة، أوجد tan θ.","5/12","لا توجد نتيجة","المعطيات غير كافية"),
        ("مثلث فيه A=39°، B=66°، a=11. حل المثلث لأقرب عُشر.","C=75°، b=16.0، c=16.9","لا توجد نتيجة","المعطيات غير كافية"),
        ("مثلث فيه A=40°، B=65°، a=12. حل المثلث لأقرب عُشر.","C=75°، b=16.9، c=18.0","لا توجد نتيجة","المعطيات غير كافية"),
        ("في مثلث LMN، N=(0,0)، P=(2,3) على NL، R=(−1,2) على NM وPR∥LM، LP:PN=2:1. أوجد L وM.","L(6,9)، M(−3,6)","لا توجد نتيجة","المعطيات غير كافية"),
        ("حل sin θ=0.6 في 0°≤θ<360° لأقرب عُشر.","36.9°، 143.1°","لا توجد نتيجة","المعطيات غير كافية"),
        ("حل cos θ=0.8 في 0°≤θ<360° لأقرب عُشر.","36.9°، 323.1°","لا توجد نتيجة","المعطيات غير كافية"),
        ("حل tan θ=0.5 في 0°≤θ<360° لأقرب عُشر.","26.6°، 206.6°","لا توجد نتيجة","المعطيات غير كافية"),
        ("متجه من (1,−2) إلى (4,2)؛ أوجد المقدار والاتجاه من المحور x الموجب لأقرب عُشر.","5.0، 53.1°","لا توجد نتيجة","المعطيات غير كافية"),
        ("متجه من (1,−2) إلى (5,3)؛ أوجد المقدار والاتجاه من المحور x الموجب لأقرب عُشر.","6.4، 51.3°","لا توجد نتيجة","المعطيات غير كافية"),
        ("متجه من (1,−2) إلى (6,4)؛ أوجد المقدار والاتجاه من المحور x الموجب لأقرب عُشر.","7.8، 50.2°","لا توجد نتيجة","المعطيات غير كافية"),
        ("متجه من (1,−2) إلى (7,5)؛ أوجد المقدار والاتجاه من المحور x الموجب لأقرب عُشر.","9.2، 49.4°","لا توجد نتيجة","المعطيات غير كافية"),
        ("انعكاس مركزي حول الأصل للنقطة (2,3)","(−2,−3)","(−2,3)","(2,−3)"),
        ("ما اسم الخط الذي يكون المنصف العمودي للقطعة بين كل نقطة وصورتها؟","خط الانعكاس","متجه الإزاحة","مركز الدوران"),
        ("أي تحويل يقلب التوجيه مع حفظ المسافات؟","الانعكاس","الإزاحة","التمدد بمعامل 2"),
        ("صورتا لوحة غير متناظرة تحققان A(−2,1)→A′(2,1) وB(−4,3)→B′(4,3). حدد خط الانعكاس.","x=0","y=0","y=x"),
        ("مبنيان A(0,6) وB(17,8) على جانب طريق y=0. حدد نقطة P على الطريق لتقليل AP+PB.","(51/7,0)","(17,0)","(0,0)")
    ];
    private static int G11RfIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11RfBank.Length;
    private static int G11RfRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11RfPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11RfCoord(f))return G11RfCoordPrompt(f,p);
        var z=G11RfBank[G11RfIndex(p)];int r=G11RfRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر الإجابة الصحيحة: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11RfSolve(string f,IReadOnlyDictionary<string,int> p)=>G11RfCoord(f)?G11RfCoordSolve(f,p):(G11RfRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11RfVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11RfCoord(f))return G11RfCoordVerify(f,p,raw);
        var z=G11RtSlots(raw);int r=G11RfRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private static bool G11RfCoord(string? f)=>f==G11RfPrefix+"point_coordinates"||f==G11RfPrefix+"polygon_coordinates";
    private static (int X,int Y)[] G11RfPoints(string f,IReadOnlyDictionary<string,int> p)
    {
        int x=p["a"]-11,y=p["b"]-11;
        return f.EndsWith("polygon_coordinates",StringComparison.Ordinal)?[(x,y),(x+3,y+1),(x+1,y+4)]:[(x,y)];
    }
    private static (int X,int Y) G11RfTransform(int x,int y,IReadOnlyDictionary<string,int> p,bool inverse)
    {
        int m=p["m"]%6,k=p["t"]%9-4;
        return m switch{0=>(-x,y),1=>(x,-y),2=>(2*k-x,y),3=>(x,2*k-y),4=>(y,x),_=>(-y,-x)};
    }
    private static string G11RfDescription(IReadOnlyDictionary<string,int> p)
    {
        int m=p["m"]%6,k=p["t"]%9-4;
        return m switch{0=>"الانعكاس حول محور y",1=>"الانعكاس حول محور x",2=>$"الانعكاس حول x={k}",3=>$"الانعكاس حول y={k}",4=>"الانعكاس حول y=x",_=>"الانعكاس حول y=-x"};
    }
    private static string G11RfCoordPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        var pp=G11RfPoints(f,p);var description=G11RfDescription(p);bool inverse=p["t"]%2==0;
        if(inverse)pp=pp.Select(z=>G11RfTransform(z.X,z.Y,p,false)).ToArray();
        return $"أوجد {(inverse?"الأصل قبل":"الصورة بعد")} {description} للنقاط بالترتيب {string.Join("؛ ",pp.Select(z=>$"({z.X},{z.Y})"))}. أدخل x ثم y لكل نقطة، مفصولة بفواصل.";
    }
    private static string G11RfCoordSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        var pp=G11RfPoints(f,p);
        if(p["t"]%2!=0)pp=pp.Select(z=>G11RfTransform(z.X,z.Y,p,false)).ToArray();
        return string.Join(",",pp.SelectMany(z=>new[]{z.X,z.Y}).Select(z=>z.ToString(CultureInfo.InvariantCulture)));
    }
    private static bool G11RfCoordVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var pp=G11RfPoints(f,p);var z=G11RtSlots(raw);
        if(z.Length!=2*pp.Length)return false;
        for(int j=0;j<pp.Length;j++)
        {
            if(!LogPropParse(z[2*j],out long nx,out long dx)||!LogPropParse(z[2*j+1],out long ny,out long dy)||dx<=0||dy<=0||nx%dx!=0||ny%dy!=0)return false;
            long xx=nx/dx,yy=ny/dy;if(xx < -1000||xx>1000||yy < -1000||yy>1000)return false;
            if(p["t"]%2==0){var image=G11RfTransform(pp[j].X,pp[j].Y,p,false);var candidate=G11RfTransform((int)xx,(int)yy,p,false);if(image!=candidate)return false;}
            else {var original=G11RfTransform((int)xx,(int)yy,p,true);if(original!=pp[j])return false;}
        }
        return true;
    }

    private const string G11TlPrefix="uae.g11.unified.u11.l02.";
    private static bool G11TlSupports(string? f)=>f==G11TlPrefix+"proof_step_choice"||G11TlCoord(f);
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11TlBank=[
        ("الأصل A(-2,1) والصورة A(-4,2). أوجد متجه الإزاحة واكتب القاعدة.","(-2,1)؛ (x,y)→(x+(-2),y+(1))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(-1,2) والصورة A(-2,4). أوجد متجه الإزاحة واكتب القاعدة.","(-1,2)؛ (x,y)→(x+(-1),y+(2))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(0,-2) والصورة A(0,-4). أوجد متجه الإزاحة واكتب القاعدة.","(0,-2)؛ (x,y)→(x+(0),y+(-2))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(1,-1) والصورة A(2,-2). أوجد متجه الإزاحة واكتب القاعدة.","(1,-1)؛ (x,y)→(x+(1),y+(-1))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(-2,1)، B(1,2)، C(-1,5) والصورة A(-4,2)، B(-1,3)، C(-3,6). أوجد متجه الإزاحة واكتب القاعدة.","(-2,1)؛ (x,y)→(x+(-2),y+(1))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(-1,2)، B(2,3)، C(0,6) والصورة A(-2,4)، B(1,5)، C(-1,8). أوجد متجه الإزاحة واكتب القاعدة.","(-1,2)؛ (x,y)→(x+(-1),y+(2))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(3,1)، B(6,2)، C(4,5) والصورة A(6,2)، B(9,3)، C(7,6). أوجد متجه الإزاحة واكتب القاعدة.","(3,1)؛ (x,y)→(x+(3),y+(1))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(0,0)، B(3,1)، C(1,4) والصورة A(3,0)، B(6,1)، C(4,4). أوجد متجه الإزاحة واكتب القاعدة.","(3,0)؛ (x,y)→(x+(3),y+(0))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(2,2)، B(5,3)، C(3,6) والصورة A(4,4)، B(7,5)، C(5,8). أوجد متجه الإزاحة واكتب القاعدة.","(2,2)؛ (x,y)→(x+(2),y+(2))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(3,-2)، B(6,-1)، C(4,2) والصورة A(6,-4)، B(9,-3)، C(7,0). أوجد متجه الإزاحة واكتب القاعدة.","(3,-2)؛ (x,y)→(x+(3),y+(-2))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(-3,-1)، B(0,0)، C(-2,3) والصورة A(-6,-2)، B(-3,-1)، C(-5,2). أوجد متجه الإزاحة واكتب القاعدة.","(-3,-1)؛ (x,y)→(x+(-3),y+(-1))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(2,-1)، B(5,0)، C(3,3) والصورة A(4,-2)، B(7,-1)، C(5,2). أوجد متجه الإزاحة واكتب القاعدة.","(2,-1)؛ (x,y)→(x+(2),y+(-1))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(3,0)، B(6,1)، C(4,4) والصورة A(6,0)، B(9,1)، C(7,4). أوجد متجه الإزاحة واكتب القاعدة.","(3,0)؛ (x,y)→(x+(3),y+(0))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(0,-1) والصورة A(0,-2). أوجد متجه الإزاحة واكتب القاعدة.","(0,-1)؛ (x,y)→(x+(0),y+(-1))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(3,2) والصورة A(6,4). أوجد متجه الإزاحة واكتب القاعدة.","(3,2)؛ (x,y)→(x+(3),y+(2))","لا توجد نتيجة","المعطيات غير كافية"),
        ("الأصل A(-1,0) والصورة A(-2,0). أوجد متجه الإزاحة واكتب القاعدة.","(-1,0)؛ (x,y)→(x+(-1),y+(0))","لا توجد نتيجة","المعطيات غير كافية"),
        ("في لعبة شبكة، تتحرك قطعة من (x,y) إلى أسفل 4 وحدات. ما القاعدة؟","(x,y−4)","(x−4,y)","(x,y+4)"),
        ("أضيف 6 إلى y لكل رأس في مثلث. ما العلاقة بين المثلث والصورة؟","متطابقان","متشابهان غير متطابقين","مختلفا المساحة"),
        ("أي قاعدة تمثل إزاحة تحافظ على اتجاه الشكل؟","(x+2,y−3)","(−x,y)","(2x,2y)"),
        ("ما الخاصيتان اللتان تحفظهما الإزاحة؟","المساحة والتوجيه","المساحة فقط دون التوجيه","التوجيه فقط دون المساحة"),
        ("سيارة تقطع 160 و240 و180 و220 كم في أربعة أيام. إذا كان الاستهلاك 32 كم لكل لتر، فكم لتراً تحتاج؟","25","32","40"),
        ("كيس فيه 4 كرات حمراء و3 خضراء و5 زرقاء. سحب كرتين دون إرجاع؛ ما احتمال خضراوين؟","1/22","1/16","3/22"),
        ("حل 2sin θ=1 في 0°≤θ<360°.","30°،150°","لا توجد نتيجة","المعطيات غير كافية"),
        ("حل 2cos θ+1=0 في 0°≤θ<360°.","120°،240°","لا توجد نتيجة","المعطيات غير كافية"),
        ("حل 4cos² θ−1=0 في 0°≤θ<360°.","60°،120°،240°،300°","لا توجد نتيجة","المعطيات غير كافية"),
        ("حل مثلثاً فيه a=6، b=8، C=71° لأقرب عُشر.","c=8.3، A=43.2°، B=65.8°","لا توجد نتيجة","المعطيات غير كافية"),
        ("حل مثلثاً أطوال أضلاعه a=6,b=7,c=9 لأقرب درجة.","A=42°، B=51°، C=87°","لا توجد نتيجة","المعطيات غير كافية"),
        ("حل sin θ=0.6 في 0°≤θ<360° لأقرب عُشر.","36.9°، 143.1°","لا توجد نتيجة","المعطيات غير كافية"),
        ("حل cos θ=0.8 في 0°≤θ<360° لأقرب عُشر.","36.9°، 323.1°","لا توجد نتيجة","المعطيات غير كافية"),
        ("حل tan θ=0.5 في 0°≤θ<360° لأقرب عُشر.","26.6°، 206.6°","لا توجد نتيجة","المعطيات غير كافية"),
        ("ما اسم المتجه الذي يحدد طول واتجاه حركة جميع الرؤوس؟","متجه الإزاحة","مركز الدوران","خط الانعكاس"),
        ("أزيح (1,5) بالمتجه (−4,−1)؛ ما الصورة؟","(−3,4)","(5,6)","(1,4)"),
        ("الأصل A(3,1) والصورة A(6,2). أوجد متجه الإزاحة واكتب القاعدة.","(3,1)؛ (x,y)→(x+(3),y+(1))","لا توجد نتيجة","المعطيات غير كافية")
    ];
    private static int G11TlIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11TlBank.Length;
    private static int G11TlRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11TlPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11TlCoord(f))return G11TlCoordPrompt(f,p);
        var z=G11TlBank[G11TlIndex(p)];int r=G11TlRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر الإجابة الصحيحة: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11TlSolve(string f,IReadOnlyDictionary<string,int> p)=>G11TlCoord(f)?G11TlCoordSolve(f,p):(G11TlRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11TlVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11TlCoord(f))return G11TlCoordVerify(f,p,raw);
        var z=G11RtSlots(raw);int r=G11TlRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private static bool G11TlCoord(string? f)=>f==G11TlPrefix+"point_coordinates"||f==G11TlPrefix+"polygon_coordinates";
    private static (int X,int Y)[] G11TlPoints(string f,IReadOnlyDictionary<string,int> p)
    {
        int x=p["a"]-11,y=p["b"]-11;
        return f.EndsWith("polygon_coordinates",StringComparison.Ordinal)?[(x,y),(x+3,y+1),(x+1,y+4)]:[(x,y)];
    }
    private static (int X,int Y) G11TlTransform(int x,int y,IReadOnlyDictionary<string,int> p,bool inverse)
    {
        int m=p["m"]%6,k=p["t"]%9-4;
        int a=p["a"]-11,b=p["b"]-11;if(a==0&&b==0)a=1;if(m==0)b=0;if(m==1)a=0;int sign=inverse?-1:1;return(x+sign*a,y+sign*b);
    }
    private static string G11TlDescription(IReadOnlyDictionary<string,int> p)
    {
        int m=p["m"]%6,k=p["t"]%9-4;
        int a=p["a"]-11,b=p["b"]-11;if(a==0&&b==0)a=1;if(m==0)b=0;if(m==1)a=0;return $"الإزاحة بالمتجه ({a},{b})";
    }
    private static string G11TlCoordPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        var pp=G11TlPoints(f,p);var description=G11TlDescription(p);bool inverse=p["t"]%2==0;
        if(inverse)pp=pp.Select(z=>G11TlTransform(z.X,z.Y,p,false)).ToArray();
        return $"أوجد {(inverse?"الأصل قبل":"الصورة بعد")} {description} للنقاط بالترتيب {string.Join("؛ ",pp.Select(z=>$"({z.X},{z.Y})"))}. أدخل x ثم y لكل نقطة، مفصولة بفواصل.";
    }
    private static string G11TlCoordSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        var pp=G11TlPoints(f,p);
        if(p["t"]%2!=0)pp=pp.Select(z=>G11TlTransform(z.X,z.Y,p,false)).ToArray();
        return string.Join(",",pp.SelectMany(z=>new[]{z.X,z.Y}).Select(z=>z.ToString(CultureInfo.InvariantCulture)));
    }
    private static bool G11TlCoordVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var pp=G11TlPoints(f,p);var z=G11RtSlots(raw);
        if(z.Length!=2*pp.Length)return false;
        for(int j=0;j<pp.Length;j++)
        {
            if(!LogPropParse(z[2*j],out long nx,out long dx)||!LogPropParse(z[2*j+1],out long ny,out long dy)||dx<=0||dy<=0||nx%dx!=0||ny%dy!=0)return false;
            long xx=nx/dx,yy=ny/dy;if(xx < -1000||xx>1000||yy < -1000||yy>1000)return false;
            if(p["t"]%2==0){var image=G11TlTransform(pp[j].X,pp[j].Y,p,false);var candidate=G11TlTransform((int)xx,(int)yy,p,false);if(image!=candidate)return false;}
            else {var original=G11TlTransform((int)xx,(int)yy,p,true);if(original!=pp[j])return false;}
        }
        return true;
    }

    private const string G11RotPrefix="uae.g11.unified.u11.l03.";
    private static bool G11RotSupports(string? f)=>f==G11RotPrefix+"proof_step_choice"||G11RotCoord(f);
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11RotBank=[
        ("ما قيمة x²+y² بعد دوران (x,y) بزاوية 90° حول الأصل؟","x²+y²","−x²−y²","x²−y²"),
        ("كيف تتغير (x,y) عند دوران 90° ثم عند 180° حول الأصل عكس الساعة؟","(−y,x)؛ (−x,−y)","(y,−x)؛ (x,−y)","(−x,y)؛ (y,x)"),
        ("ما صورة (x,y) بعد دوران 270° عكس الساعة حول الأصل؟","(y,−x)","(−y,x)","(−x,−y)"),
        ("حول الأصل، الشكل A(1,2)، B(4,3)، C(2,6) صار A(-1,-2)، B(-4,-3)، C(-2,-6). ما الزاوية عكس عقارب الساعة؟","180°","270°","0°"),
        ("حول الأصل، الشكل A(2,-2)، B(5,-1)، C(3,2) صار A(2,2)، B(1,5)، C(-2,3). ما الزاوية عكس عقارب الساعة؟","90°","180°","270°"),
        ("حول الأصل، الشكل A(3,-1)، B(6,0)، C(4,3) صار A(1,3)، B(0,6)، C(-3,4). ما الزاوية عكس عقارب الساعة؟","90°","180°","270°"),
        ("حول الأصل، الشكل A(3,1)، B(6,2)، C(4,5) صار A(1,-3)، B(2,-6)، C(5,-4). ما الزاوية عكس عقارب الساعة؟","270°","0°","90°"),
        ("حول الأصل، الشكل A(-3,-1)، B(0,0)، C(-2,3) صار A(-1,3)، B(0,0)، C(3,2). ما الزاوية عكس عقارب الساعة؟","270°","0°","90°"),
        ("حول الأصل، الشكل A(-2,2)، B(1,3)، C(-1,6) صار A(2,-2)، B(-1,-3)، C(1,-6). ما الزاوية عكس عقارب الساعة؟","180°","270°","0°"),
        ("قطعة غير متناظرة تطابق صورة لها بعد تدويرها نصف دورة. ما التحويل؟","دوران 180°","انعكاس حول محور y","تمدد بمعامل 2"),
        ("إذا دار المثلث حول رأس B(2,−1) بزاوية 90°، فما B′؟","(2,−1)","(1,2)","(−2,1)"),
        ("نقطة في الربع الرابع تدور 90° عكس الساعة حول الأصل. في أي ربع تقع؟","الأول","الثاني","الثالث"),
        ("دوران زاويته x° عكس عقارب الساعة؛ ما زاوية الدوران العكسي في الاتجاه نفسه ضمن دورة كاملة؟","(360−x)°","x°","(180−x)°"),
        ("نقطة في الربع الأول تدور 90° عكس الساعة حول الأصل. أين صورتها؟","الربع الثاني","الربع الثالث","الربع الرابع"),
        ("أي دوران حول الأصل ينتج القاعدة (x,y)→(−y,x)؟","90° عكس الساعة","180°","270° عكس الساعة"),
        ("أي عبارة ليست صحيحة عن دوران مثلث؟","يتغير ترتيب الرؤوس من اتجاه موجب إلى سالب","يحفظ قياسات الزوايا","يحفظ أطوال الأضلاع"),
        ("مضلع وصورته من دوران 180°؛ أي تحويل يثبت التطابق بينهما؟","الدوران حول المركز المشترك 180°","تمدد بمعامل 3","انعكاس يغير ترتيب الرؤوس"),
        ("عدد سكان منطقة 315 مليوناً، والعالم 7 مليارات. ما النسبة المئوية؟","4.5%","0.45%","45%"),
        ("سلم طوله 13 م، وقاعدته تبعد 5 م عن الحائط. أوجد ارتفاع أعلاه.","12 م","8 م","18 م"),
        ("تحرك جسم 48 كم غرباً ثم 20 كم شمالاً. أوجد متجه الإزاحة والمقدار.","(−48,20)، 52 كم","(48,20)، 68 كم","(−20,48)، 52 كم"),
        ("تبدلت إشارة x لكل رأس وبقي y ثابتاً. حدد التحويل.","انعكاس","إزاحة","دوران 180°"),
        ("دائرة نصف قطرها 2 ومركزها (1,3) تحرك مركزها إلى (5,−1) دون تغير نصف القطر. اختر التحويل (x+4,y−4) المناسب.","إزاحة","انعكاس حول x","تمدد"),
        ("تحولت الرؤوس وفق (−x,−y). حدد التحويل حول الأصل.","دوران 180°","إزاحة","انعكاس حول y"),
        ("بابان عند (0,2) و(12,4)، وطاولة على الخط y=0. أين توضع نقطة P لتقليل مجموع المسافتين من البابين؟","(4,0)","(6,0)","(8,0)"),
        ("نقطة في إطار رسوم متحركة عند (2,2) تصبح (8,4). حدد متجه الحركة.","(6,2)","(10,6)","(−6,−2)"),
        ("ما النقطة الثابتة التي يدور حولها الشكل؟","مركز الدوران","خط الانعكاس","متجه الإزاحة"),
        ("ما قياس الزاوية التي يدورها كل شعاع من مركز الدوران؟","زاوية الدوران","المسافة بين المركز والرأس","معامل التمدد"),
        ("لعبة تدور 45° كل 3 ثوانٍ. كم ثانية لتعود لأول مرة إلى موقعها الأصلي؟","24 ثانية","8 ثوانٍ","45 ثانية"),
        ("ما التحويل الذي يحفظ المسافة إلى مركز ثابت ويغير اتجاه الشعاع بزاوية واحدة لكل نقطة؟","الدوران","الإزاحة","تمدد بمعامل 2")
    ];
    private static int G11RotIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11RotBank.Length;
    private static int G11RotRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11RotPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11RotCoord(f))return G11RotCoordPrompt(f,p);
        var z=G11RotBank[G11RotIndex(p)];int r=G11RotRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر الإجابة الصحيحة: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11RotSolve(string f,IReadOnlyDictionary<string,int> p)=>G11RotCoord(f)?G11RotCoordSolve(f,p):(G11RotRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11RotVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11RotCoord(f))return G11RotCoordVerify(f,p,raw);
        var z=G11RtSlots(raw);int r=G11RotRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private static bool G11RotCoord(string? f)=>f==G11RotPrefix+"point_coordinates"||f==G11RotPrefix+"polygon_coordinates";
    private static (int X,int Y)[] G11RotPoints(string f,IReadOnlyDictionary<string,int> p)
    {
        int x=p["a"]-11,y=p["b"]-11;
        return f.EndsWith("polygon_coordinates",StringComparison.Ordinal)?[(x,y),(x+3,y+1),(x+1,y+4)]:[(x,y)];
    }
    private static (int X,int Y) G11RotTransform(int x,int y,IReadOnlyDictionary<string,int> p,bool inverse)
    {
        int m=p["m"]%6,k=p["t"]%9-4;
        int cx=m<3?0:k,cy=m<3?0:p["a"]%7-3;int r=m%3+1;if(inverse)r=4-r;int u=x-cx,v=y-cy;return r switch{1=>(cx-v,cy+u),2=>(cx-u,cy-v),_=>(cx+v,cy-u)};
    }
    private static string G11RotDescription(IReadOnlyDictionary<string,int> p)
    {
        int m=p["m"]%6,k=p["t"]%9-4;
        int cx=m<3?0:k,cy=m<3?0:p["a"]%7-3;return $"الدوران {90*(m%3+1)}° عكس عقارب الساعة حول ({cx},{cy})";
    }
    private static string G11RotCoordPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        var pp=G11RotPoints(f,p);var description=G11RotDescription(p);bool inverse=p["t"]%2==0;
        if(inverse)pp=pp.Select(z=>G11RotTransform(z.X,z.Y,p,false)).ToArray();
        return $"أوجد {(inverse?"الأصل قبل":"الصورة بعد")} {description} للنقاط بالترتيب {string.Join("؛ ",pp.Select(z=>$"({z.X},{z.Y})"))}. أدخل x ثم y لكل نقطة، مفصولة بفواصل.";
    }
    private static string G11RotCoordSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        var pp=G11RotPoints(f,p);
        if(p["t"]%2!=0)pp=pp.Select(z=>G11RotTransform(z.X,z.Y,p,false)).ToArray();
        return string.Join(",",pp.SelectMany(z=>new[]{z.X,z.Y}).Select(z=>z.ToString(CultureInfo.InvariantCulture)));
    }
    private static bool G11RotCoordVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var pp=G11RotPoints(f,p);var z=G11RtSlots(raw);
        if(z.Length!=2*pp.Length)return false;
        for(int j=0;j<pp.Length;j++)
        {
            if(!LogPropParse(z[2*j],out long nx,out long dx)||!LogPropParse(z[2*j+1],out long ny,out long dy)||dx<=0||dy<=0||nx%dx!=0||ny%dy!=0)return false;
            long xx=nx/dx,yy=ny/dy;if(xx < -1000||xx>1000||yy < -1000||yy>1000)return false;
            if(p["t"]%2==0){var image=G11RotTransform(pp[j].X,pp[j].Y,p,false);var candidate=G11RotTransform((int)xx,(int)yy,p,false);if(image!=candidate)return false;}
            else {var original=G11RotTransform((int)xx,(int)yy,p,true);if(original!=pp[j])return false;}
        }
        return true;
    }

    private const string G11CompPrefix="uae.g11.unified.u11.l04.";
    private static bool G11CompSupports(string? f)=>f==G11CompPrefix+"proof_step_choice"||G11CompCoord(f);
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11CompBank=[
        ("انعكس الشكل حول خط زاويته 0° ثم خط زاويته 40° حول نقطة التقاطع P. ما التحويل المكافئ؟","دوران 80° عكس الساعة حول P","دوران 40° حول P","إزاحة 40 وحدة"),
        ("انعكس الشكل حول خط زاويته 0° ثم خط زاويته 35° حول نقطة التقاطع P. ما التحويل المكافئ؟","دوران 70° عكس الساعة حول P","دوران 35° حول P","إزاحة 35 وحدة"),
        ("انعكس الشكل حول خط زاويته 0° ثم خط زاويته 55° حول نقطة التقاطع P. ما التحويل المكافئ؟","دوران 110° عكس الساعة حول P","دوران 55° حول P","إزاحة 55 وحدة"),
        ("يتكرر رمز زهرة كل 5 وحدات أفقياً دون تغير اتجاهه. ما التحويل؟","إزاحة (5,0)","انعكاس حول x","دوران 90°"),
        ("يتناوب نمط رموز فوق خط أفقي وتحته مع تقدم 3 وحدات يميناً. ما التحويل؟","انعكاس انزلاقي","تمدد","انعكاس مركزي فقط"),
        ("نقش نجمي يتكرر حول مركز كل 45°. ما التحويل المتكرر؟","دوران 45°","إزاحة 45 وحدة","تمدد 45"),
        ("لوح مربعات متناوبة، ما التحويل الذي ينقل مربعاً ملوناً إلى التالي في صفه؟","إزاحة وحدتين","إزاحة وحدة واحدة","تمدد بمعامل 2"),
        ("مبنى نموذجي قاعدته صندوق، وفوقها برج صندوقي وسقف هرمي. ما المجسمات؟","منشوران مستطيلان وهرم","كرتان وأسطوانة","مخروط فقط"),
        ("دوران 90° ثم انعكاس حول y: هل يظل المثلث مطابقاً للأصل؟","نعم ويعكس التوجيه","لا لأن الدوران يغيّر الأطوال","نعم ويحفظ التوجيه دائماً"),
        ("رؤوس شكل تقع في الربعين الأول والثاني؛ انعكاس حول x ثم y. أين تقع الصورة؟","الثالث والرابع","الأول والثاني","الثاني والثالث"),
        ("الشكل (1,1),(3,1),(2,3) صار (−1,3),(−3,3),(−2,5). حدد التركيب.","انعكاس حول y ثم إزاحة (0,2)","تمدد بمعامل 2","إزاحة (0,2) فقط"),
        ("A=(−2,0),B=(2,2),C=(4,0). مدد بمعامل 2 حول الأصل ثم أزح ليبقى منتصف AB ثابتاً. ما C′؟","(8,−1)","(4,−1)","(8,1)"),
        ("أي تحويل يختلف عن نصف دورة حول الأصل؟","انعكاس حول x وحده","انعكاس حول x ثم y","انعكاس حول y ثم x"),
        ("مثلثان متطابقان، ينقل الأول إلى الثاني انعكاس حول خط وإزاحة موازية. ما التحويل؟","انعكاس انزلاقي","تمدد","دوران فقط"),
        ("مثلث في الربع الثاني، أزيح رأسياً إلى أعلى ثم عكس حول y. أين صورته؟","الربع الأول","الثالث","الرابع"),
        ("انعكاس (x,y) حول y ثم إزاحة رأسية a>0. ما الصورة؟","(−x,y+a)","(x+a,−y)","(−x+a,y)"),
        ("إزاحة (2,3) ثم انعكاس حول y=1: هل يطابق تعريف الانعكاس الانزلاقي بالنسبة لهذا المحور؟","لا؛ المتجه غير موازٍ للمحور المحدد","نعم دائماً","لا؛ التركيب لا يحفظ الأطوال"),
        ("هل للانعكاس الانزلاقي غير الصفري نقطة ثابتة؟","لا","نعم كل نقاط المحور","نعم الأصل دائماً"),
        ("حول x ثم y=x مقارنةً بعكس الترتيب: هل النتيجتان متساويتان عموماً؟","لا؛ دوران +90° مقابل −90°","نعم دائماً","كلاهما إزاحة"),
        ("متى يتبادل دورانان في المستوى؟","إذا اتحد المركز، تجمع الزاويتان","دائماً ولو اختلف المركز","أبداً"),
        ("العلاقة بين الانعكاس الانزلاقي وتركيب التحويلات؟","الانعكاس الانزلاقي نوع خاص من التركيب","كل تركيب انعكاس انزلاقي","لا علاقة"),
        ("انعكاسان متوازيان يفصل بينهما 4 وحدات. ما طول الإزاحة؟","8","4","16"),
        ("إذا زادت المسافة بين مرآتين متوازيتين من 2 إلى 5، ما طول الإزاحة الجديد؟","10","5","7"),
        ("انعكس حول x=1 ثم x=4 ثم x=6. ما التحويل المكافئ؟","انعكاس حول x=3","إزاحة (6,0)","دوران 90°"),
        ("انعكاسان حول محورين متعامدين. ما النتيجة؟","دوران 180° حول التقاطع","انعكاس واحد","إزاحة غير صفرية"),
        ("انعكس حول x=0 ثم y=0 ثم x=2. ما النتيجة؟","انعكاس حول y=0 ثم إزاحة (4,0)","دوران 180° فقط","إزاحة (0,4) فقط"),
        ("بسّط (2x²−8)/(x²+x−6).","2(x+2)/(x+3)، x≠2,−3","2(x−2)/(x+3)","2x+4"),
        ("إذا f(x)=x³−2x²+x، فما f(−2)؟","−18","−10","2"),
        ("مثلث فيه ضلع 8م يقابل 40° وزاوية أخرى 55°. احسب المحيط لأقرب عُشر.","30.6م","8م","24م"),
        ("مثلث أضلاعه 3 و4 و5. ما أصغر زاوية لأقرب درجة؟","37°","53°","90°"),
        ("هل مضلع منتظم له 6 أضلاع يبلّط المستوى بمفرده؟ احسب زاويته الداخلية وعدد المضلعات حول الرأس.","نعم؛ الزاوية 120°؛ 360/α=3.","نعم؛ الزاوية 90° دائماً","لا؛ مجموع الزوايا حول الرأس 180°"),
        ("هل مضلع منتظم له 10 أضلاع يبلّط المستوى بمفرده؟ احسب زاويته الداخلية وعدد المضلعات حول الرأس.","لا؛ الزاوية 144°؛ 360/α=5/2.","نعم؛ الزاوية 90° دائماً","لا؛ مجموع الزوايا حول الرأس 180°"),
        ("هل مضلع منتظم له 3 أضلاع يبلّط المستوى بمفرده؟ احسب زاويته الداخلية وعدد المضلعات حول الرأس.","نعم؛ الزاوية 60°؛ 360/α=6.","نعم؛ الزاوية 90° دائماً","لا؛ مجموع الزوايا حول الرأس 180°"),
        ("هل مضلع منتظم له 5 أضلاع يبلّط المستوى بمفرده؟ احسب زاويته الداخلية وعدد المضلعات حول الرأس.","لا؛ الزاوية 108°؛ 360/α=10/3.","نعم؛ الزاوية 90° دائماً","لا؛ مجموع الزوايا حول الرأس 180°"),
        ("هل مضلع منتظم له 16 أضلاع يبلّط المستوى بمفرده؟ احسب زاويته الداخلية وعدد المضلعات حول الرأس.","لا؛ الزاوية 315/2°؛ 360/α=16/7.","نعم؛ الزاوية 90° دائماً","لا؛ مجموع الزوايا حول الرأس 180°"),
        ("نمط يغطي المستوى بمثلثات ومربعات وسداسيات منتظمة؛ تختلف دورات الرؤوس. صنّفه.","شبه منتظمة غير موحدة","منتظمة موحدة","ليس فسيفساء"),
        ("توجد فجوات بين خماسيات مرصوصة. صنّف.","ليس فسيفساء","منتظمة","شبه منتظمة"),
        ("أشباه منحرف متطابقة تغطي المستوى بلا فجوات أو تداخل وبترتيب واحد عند كل رأس. صنّف.","فسيفساء موحدة غير منتظمة ولا شبه منتظمة","منتظمة","ليست فسيفساء"),
        ("نمط فيه فراغات صغيرة بين المربعات والمثلثات. صنف.","ليس فسيفساء","موحدة منتظمة","شبه منتظمة"),
        ("قطع غير منتظمة تغطي المستوى دون فجوات، وترتيب الرؤوس متغير. صنف.","فسيفساء غير موحدة وغير منتظمة","منتظمة موحدة","ليس فسيفساء"),
        ("مربعات متطابقة تغطي المستوى وتلتقي أربعة عند كل رأس. صنف.","فسيفساء منتظمة موحدة","غير موحدة","ليست فسيفساء"),
        ("نمط يتناوب أعلى وأسفل خط أفقي ويتقدم يميناً. ما التحويل؟","انعكاس انزلاقي","دوران حول مركز واحد","تمدد"),
        ("ماذا نسمي تطبيق تحويل ثم آخر على صورته؟","تركيب التحويلات","مركز الدوران","مقياس التشابه"),
        ("إزاحة موازية لمحور الانعكاس ثم انعكاس. ما اسم التحويل؟","انعكاس انزلاقي","تمدد","دوران"),
        ("هل مضلع منتظم له 8 أضلاع يبلّط المستوى بمفرده؟ احسب زاويته الداخلية وعدد المضلعات حول الرأس.","لا؛ الزاوية 135°؛ 360/α=8/3.","نعم؛ الزاوية 90° دائماً","لا؛ مجموع الزوايا حول الرأس 180°")
    ];
    private static int G11CompIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11CompBank.Length;
    private static int G11CompRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11CompPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11CompCoord(f))return G11CompCoordPrompt(p);var z=G11CompBank[G11CompIndex(p)];int r=G11CompRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر الإجابة الصحيحة: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11CompSolve(string f,IReadOnlyDictionary<string,int> p)=>G11CompCoord(f)?G11CompCoordSolve(p):(G11CompRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11CompVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11CompCoord(f))return G11CompCoordVerify(p,raw);var z=G11RtSlots(raw);int r=G11CompRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private static bool G11CompCoord(string? f)=>f==G11CompPrefix+"composition_coordinates";
    private static (int X,int Y)[] G11CompPoints(IReadOnlyDictionary<string,int> p)
    {
        int x=p["a"]-11,y=p["b"]-11;
        return p["t"]%2==0?[(x,y)]:[(x,y),(x+3,y+1),(x+1,y+4)];
    }
    private static (int Mode,int A,int B) G11CompData(IReadOnlyDictionary<string,int> p)=>(p["m"]+6*(p["t"]%2),1+p["a"]%5,p["b"]%7-3);
    private static string G11CompRules(IReadOnlyDictionary<string,int> p)
    {
        var(m,a,b)=G11CompData(p);
        return m switch{0=>$"إزاحة ({a},0) ثم انعكاس حول x",1=>$"إزاحة (0,{a}) ثم انعكاس حول y",2=>"انعكاس حول x ثم دوران 90° عكس الساعة حول الأصل",3=>"انعكاس حول y ثم دوران 90° عكس الساعة حول الأصل",4=>$"انعكاس حول x={b} ثم حول x={b+a}",5=>"انعكاس حول x ثم حول y=x",6=>$"إزاحة ({a},{b}) ثم انعكاس حول y",7=>$"تمدد 2 حول الأصل ثم إزاحة ({a},{b})",8=>$"إزاحة ({a},{b}) ثم تمدد 2 حول الأصل",9=>"تمدد 3/2 حول الأصل ثم انعكاس حول y ثم إزاحة (-2,0)",10=>$"إزاحة ({a},{b}) ثم انعكاس حول y={b} ثم دوران 90° عكس الساعة حول الأصل",_=>$"دوران 180° حول الأصل ثم إزاحة ({a},{b})"};
    }
    private static string G11CompCoordPrompt(IReadOnlyDictionary<string,int> p)=>$"أوجد الصورة النهائية للنقاط بالترتيب {string.Join("؛ ",G11CompPoints(p).Select(z=>$"({z.X},{z.Y})"))} بعد {G11CompRules(p)}. أدخل x ثم y لكل نقطة، مفصولة بفواصل.";
    private static (long X,long Y,long D) G11CompForward(int x,int y,IReadOnlyDictionary<string,int> p)
    {
        var(m,a,b)=G11CompData(p);
        return m switch{0=>(x+a,-y,1),1=>(-x,y+a,1),2=>(y,x,1),3=>(-y,-x,1),4=>(x+2*a,y,1),5=>(-y,x,1),6=>(-x-a,y+b,1),7=>(2*x+a,2*y+b,1),8=>(2*(x+a),2*(y+b),1),9=>(-3*x-4,3*y,2),10=>(y-b,x+a,1),_=>(-x+a,-y+b,1)};
    }
    private static string G11CompCoordSolve(IReadOnlyDictionary<string,int> p)=>string.Join(",",G11CompPoints(p).SelectMany(z=>{var q=G11CompForward(z.X,z.Y,p);return new[]{LogPropRat(q.X,q.D),LogPropRat(q.Y,q.D)};}));
    private static bool G11CompCoordVerify(IReadOnlyDictionary<string,int> p,string raw)
    {
        var pp=G11CompPoints(p);var z=G11RtSlots(raw);if(z.Length!=pp.Length*2)return false;
        var(m,a,b)=G11CompData(p);
        for(int i=0;i<pp.Length;i++)
        {
            if(!LogPropParse(z[2*i],out long nx,out long dx)||!LogPropParse(z[2*i+1],out long ny,out long dy)||dx<=0||dy<=0)return false;
            var X=(System.Numerics.BigInteger)nx*dy;var Y=(System.Numerics.BigInteger)ny*dx;var D=(System.Numerics.BigInteger)dx*dy;
            var(u,v)=pp[i];var U=u*D;var V=v*D;
            // Undo each affine operation in reverse order by cross-multiplied equalities.
            bool ok=m switch{0=>X-a*D==U&&-Y==V,1=>-X==U&&Y-a*D==V,2=>Y==U&&X==V,3=>-Y==U&&-X==V,4=>X-2*a*D==U&&Y==V,5=>Y==U&&-X==V,6=>-X-a*D==U&&Y-b*D==V,7=>X-a*D==2*U&&Y-b*D==2*V,8=>X==2*(U+a*D)&&Y==2*(V+b*D),9=>-2*(X+2*D)==3*U&&2*Y==3*V,10=>Y-a*D==U&&X+b*D==V,_=>a*D-X==U&&b*D-Y==V};
            if(!ok)return false;
        }
        return true;
    }

    private const string G11SymPrefix="uae.g11.unified.u11.l05.";
    private static bool G11SymSupports(string? f)=>f==G11SymPrefix+"proof_step_choice"||G11SymProfile(f);
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11SymBank=[
        ("اعتبر منشور قائم ذو قاعدة على شكل L غير متناظرة مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","مستوى انعكاس فقط","لا أحد منهما","محور دوران فقط"),
        ("اعتبر منشور قائم خماسي منتظم مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","كلاهما","لا أحد منهما","مستوى انعكاس فقط"),
        ("اعتبر كرة بيضوية دورانية (كرة رياضية دون علامات) مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","كلاهما","لا أحد منهما","مستوى انعكاس فقط"),
        ("اعتبر قفاز غير متماثل الشكل ولا يتطابق مع صورته مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","لا أحد منهما","كلاهما","مستوى انعكاس فقط"),
        ("اعتبر قناع مثالي بنصفين متطابقين بالانعكاس دون تناظر دوراني مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","مستوى انعكاس فقط","لا أحد منهما","محور دوران فقط"),
        ("اعتبر مضرب دائري المقطع بمحور طولي مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","كلاهما","لا أحد منهما","مستوى انعكاس فقط"),
        ("اعتبر متوازي مستطيلات مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","كلاهما","لا أحد منهما","مستوى انعكاس فقط"),
        ("اعتبر هرم مربع منتظم مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","كلاهما","لا أحد منهما","مستوى انعكاس فقط"),
        ("اعتبر ثماني أوجه منتظم مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","كلاهما","لا أحد منهما","مستوى انعكاس فقط"),
        ("اعتبر مجسم غير منتظم جميع أوجهه غير متطابقة ولا تناظر فيه مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","لا أحد منهما","كلاهما","مستوى انعكاس فقط"),
        ("اعتبر هرم ثلاثي منتظم مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","كلاهما","لا أحد منهما","مستوى انعكاس فقط"),
        ("اعتبر منشور خماسي منتظم مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","كلاهما","لا أحد منهما","مستوى انعكاس فقط"),
        ("قبة مثالية لها 24 عموداً متساوي التباعد، ونوافذ في ثلاثة مستويات محاذية للأعمدة. احسب ترتيب التناظر الدوراني ومقداره، وعدد مستويات الانعكاس الرأسية إذا تماثلت الزخارف حول كل عمود وبين عمودين.","24؛ 15°؛ 24 مستوى رأسياً","12؛ 30°؛ 12 مستوى","24؛ 30°؛ 48 مستوى"),
        ("مثلث رؤوسه (−3,2),(−3,−2),(2,0). ما محور تناظره؟","y=0","x=0","y=x"),
        ("شكل يطابق نفسه بعد دوران 180° حول الأصل. أي تناظر مثبت؟","تناظر نقطي حول (0,0)","تناظر محوري حول x بالضرورة","تناظر محوري حول y بالضرورة"),
        ("سداسي منتظم رؤوسه A,B,C,D,E,F بالترتيب مع عقارب الساعة. أين تنتقل A بعد دوران 120° مع عقارب الساعة؟","C","B","E"),
        ("أي الأشكال لا يملك أربعة محاور تناظر بالضبط: مربع أم صليب بأذرع متساوية أم مستطيل غير مربع؟","المستطيل غير المربع","المربع","الصليب متساوي الأذرع"),
        ("ما مجموع الزوايا الداخلية لمضلع محدب ذي 8 أضلاع في زخرفة؟","1080°","1440°","720°"),
        ("حدد التناظر في مكعب حول مستقيم يصل مركزي وجهين متقابلين. ما أصغر زاوية دوران موجبة حول المحور المذكور؟","كلاهما؛ 90°","لا تناظر","كلاهما؛ 60°"),
        ("حدد التناظر في منشور معين قائم غير مربع حول محور مركزي طولي. ما أصغر زاوية دوران موجبة حول المحور المذكور؟","كلاهما؛ 180°","لا تناظر","كلاهما؛ 60°"),
        ("حدد التناظر في منشور مستطيل قائم غير مربع حول محور مركزي طولي. ما أصغر زاوية دوران موجبة حول المحور المذكور؟","كلاهما؛ 180°","لا تناظر","كلاهما؛ 60°"),
        ("صندوق فارغ كتلته 20كغ؛ يحتوي c جهازاً كتلة كل منها لا تزيد على 8كغ. ما متباينة الكتلة الكلية w؟","w≤20+8c","w≥20+8c","c≤20+8w"),
        ("ما ميل المستقيم 6x−4y=12؟","3/2","−3/2","2/3"),
        ("طول ضلع أصلي 8 وطول صورته 4. حدد نوع تغيير الأبعاد ومعامل القياس.","تصغير؛ 1/2","تكبير؛ 8","تصغير؛ 1/8"),
        ("طول ضلع أصلي 8 وطول صورته 12. حدد نوع تغيير الأبعاد ومعامل القياس.","تكبير؛ 3/2","تكبير؛ 8","تصغير؛ 1/8"),
        ("طول ضلع أصلي 8 وطول صورته 24. حدد نوع تغيير الأبعاد ومعامل القياس.","تكبير؛ 3","تكبير؛ 8","تصغير؛ 1/8"),
        ("ما اسم الخط الذي يقسم الشكل إلى نصفين يطابق أحدهما انعكاس الآخر؟","محور التناظر","مركز الدوران","متجه الإزاحة"),
        ("ما اسم إعادة الشكل على نفسه بالدوران بزاوية بين 0 و360°؟","تناظر دوراني","تناظر محوري فقط","تمدد"),
        ("زخرفة مربعة، كل جانب منها مطابق للآخر وتنعكس حول القطرين ومنتصفي الأضلاع. كم محوراً؟","4","2","8"),
        ("نمط دائري مثالي من 18 رمزاً متطابقاً متساوي التباعد. ما ترتيب الدوران وأصغر زاوية؟","18؛ 20°","9؛ 40°","36؛ 10°"),
        ("اعتبر هرم مربع منتظم مثالياً دون علامات إضافية. هل له مستوى انعكاس أو محور دوران غير تام أم كلاهما؟","كلاهما","لا أحد منهما","مستوى انعكاس فقط")
    ];
    private static int G11SymIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11SymBank.Length;
    private static int G11SymRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11SymPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11SymProfile(f))return G11SymProfilePrompt(p);var z=G11SymBank[G11SymIndex(p)];int r=G11SymRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر الإجابة الصحيحة: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11SymSolve(string f,IReadOnlyDictionary<string,int> p)=>G11SymProfile(f)?G11SymProfileSolve(p):(G11SymRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11SymVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11SymProfile(f))return G11SymProfileVerify(p,raw);var z=G11RtSlots(raw);int r=G11SymRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private static bool G11SymProfile(string? f)=>f==G11SymPrefix+"symmetry_profile";
    private static (int Mode,int N) G11SymData(IReadOnlyDictionary<string,int> p)=>(p["m"]%6,3+p["a"]%10);
    private static string G11SymProfilePrompt(IReadOnlyDictionary<string,int> p)
    {
        var(m,n)=G11SymData(p);
        string s=m switch{0=>$"مضلع منتظم له {n} أضلاع",1=>"مستطيل غير مربع",2=>"معين غير مربع",3=>"متوازي أضلاع ليس مستطيلاً ولا معيناً",4=>"مثلث متساوي الساقين غير متساوي الأضلاع",_=>"مثلث مختلف الأضلاع"};
        return $"للشكل {s}، أدخل عدد محاور الانعكاس، ثم ترتيب الدوران (الهوية مرة واحدة)، ثم أصغر زاوية دوران موجبة بالدرجات. افصل بفواصل واستخدم 360 عند عدم وجود دوران غير تام.";
    }
    private static string G11SymProfileSolve(IReadOnlyDictionary<string,int> p)
    {
        var(m,n)=G11SymData(p);int a=m switch{0=>n,1 or 2=>2,3 or 5=>0,_=>1};int o=m switch{0=>n,1 or 2 or 3=>2,_=>1};
        return $"{a},{o},{LogPropRat(360,o)}";
    }
    private static bool G11SymProfileVerify(IReadOnlyDictionary<string,int> p,string raw)
    {
        var z=G11RtSlots(raw);if(z.Length!=3)return false;
        if(!LogPropParse(z[0],out long a,out long ad)||!LogPropParse(z[1],out long o,out long od)||!LogPropParse(z[2],out long t,out long td)||ad<=0||od<=0||td<=0||a%ad!=0||o%od!=0)return false;
        a/=ad;o/=od;if(a<0||o<1||o>12)return false;
        var(m,n)=G11SymData(p);
        bool structure=m switch{0=>a==n&&o==n,1 or 2=>a==2&&o==2,3=>a==0&&o==2,4=>a==1&&o==1,_=>a==0&&o==1};
        return structure&&(System.Numerics.BigInteger)t*o==360*(System.Numerics.BigInteger)td;
    }

    private const string G11DilPrefix="uae.g11.unified.u11.l06.";
    private static bool G11DilSupports(string? f)=>f==G11DilPrefix+"proof_step_choice"||G11DilCoord(f);
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11DilBank=[
        ("مصدر ضوء يبعد 40 مم عن فيلم عرضه 30 مم. يراد عرض صورة 18 سم. ما المسافة من الفيلم إلى الصورة؟","200 مم","240 مم","6 مم"),
        ("طول من المركز إلى رأس أصلي 4 وإلى صورته 14 على الشعاع نفسه. حدّد المعامل والنوع والمسافة بين الرأس وصورته.","7/2؛ تكبير؛ 10","2/7؛ المعكوس","الفرق وحده 10"),
        ("طول من المركز إلى رأس أصلي 8 وإلى صورته 12 على الشعاع نفسه. حدّد المعامل والنوع والمسافة بين الرأس وصورته.","3/2؛ تكبير؛ 4","2/3؛ المعكوس","الفرق وحده 4"),
        ("يبدو كائن دقيق طوله 150 ميكرومتراً في صورة طولها 45 مم. ما معامل التكبير؟","300","0.3","30"),
        ("مثلث قائم أضلاعه 6،8،10 سم؛ مُدد حتى أصبح محيطه 60 سم. ما طول وتر الصورة؟","25 سم","20 سم","15 سم"),
        ("طول من المركز إلى رأس أصلي 12 وإلى صورته 8 على الشعاع نفسه. حدّد المعامل والنوع.","2/3؛ تصغير","3/2؛ المعكوس","الفرق وحده -4"),
        ("مثلث أضلاعه 8،12،16؛ ما أطوال الصورة عند k=5/4؟","10،15،20","9،13،17","6،9،12"),
        ("أي تحويل يحفظ الزوايا والتوجيه لكنه يغيّر الأطوال إذا k=2؟","تمدد بمعامل 2","دوران 180°","إزاحة"),
        ("مثلث قائم أضلاعه 3،4،5 سم، وصورته محيطها 48 سم. ما مساحة الصورة؟","96 سم²","24 سم²","36 سم²"),
        ("مثلث A(0,0),B(0,6),C(8,0)، وصورته بتمدد مركز A؛ D صورة B عند (0,9). ما طول DE، حيث E صورة C؟","15","10","12"),
        ("مربع ضلعه √8، وتمدد بمعامل √2. أوجد طول ضلع الصورة.","4","8","2"),
        ("شبه منحرف ساقاه متساويتان، أحد أضلاع قاعدته طوله 8. بعد التمدد k=1.5 ما طول القاعدة المناظرة؟","12","8","5.33"),
        ("علم مستطيل 4×6، صورته 6×9. ما نسبة محيط الأصل إلى الصورة؟","2/3","3/2","4/9"),
        ("طول من المركز إلى رأس أصلي 8 وإلى صورته 5 على الشعاع نفسه. حدّد المعامل والنوع.","5/8؛ تصغير","8/5؛ المعكوس","الفرق وحده -3"),
        ("P=(−3,2)، P′=(−12,8)، والمركز الأصل. ما المعامل؟","4","1/4","−4"),
        ("شكل وصورته: A(1,1)→A′(1,1)، B(3,1)→B′(5,1)، C(3,3)→C′(5,5). ما مركز التمدد؟","(1,1)","(0,0)","(3,3)"),
        ("A=(2,−3)→A′=(6,−9) بتمدد مركز الأصل؛ ما B′ إذا B=(5,−4)؟","(15,−12)","(8,−7)","(5/3,−4/3)"),
        ("طول من المركز إلى رأس أصلي 10 وإلى صورته 4 على الشعاع نفسه. حدّد المعامل والنوع.","2/5؛ تصغير","5/2؛ المعكوس","الفرق وحده -6"),
        ("لديك 80غ محلول ملحي تركيزه 15%. كم غ ماء نقي تضيف للحصول على 10%؟","40غ","12غ","80غ"),
        ("لوحة 0.8م×1.6م، يصغرها مصور إلى ربع القياس. ما أبعاد الورقة اللازمة؟","20×40 سم على الأقل","40×80 سم","2×4 سم"),
        ("وسّع (x−5)².","x²−10x+25","x²−25","x²+25"),
        ("حدد عدد محاور التناظر في مثلث مختلف الأضلاع.","0","2","4"),
        ("حدد عدد محاور التناظر في شبه منحرف متساوي الساقين.","1","3","5"),
        ("حدد عدد محاور التناظر في سداسي منتظم.","6","8","10"),
        ("متغير طبيعي متوسطه 12 وانحرافه 2. أوجد P(X>10)، والعدد المتوقع من 30 مشاهدة يقع بين 11 و13. قرّب النسبة إلى عُشر بالمئة والعدد إلى صحيح.","84.1%؛ 11 مشاهدة","50%؛ 15 مشاهدة","15.9%؛ 30 مشاهدة"),
        ("حل 64.8=2x لأقرب عُشر.","32.4","33.4","31.4"),
        ("حل 90/π=x لأقرب عُشر.","28.6","29.6","27.6"),
        ("حل 180=πx لأقرب عُشر.","57.3","58.3","56.3"),
        ("حل 240/x=π لأقرب عُشر.","76.4","77.4","75.4"),
        ("مستقيم ميله 1/2 لا يمر بمركز التمدد. ما ميل صورته عند k=3/2؟","1/2","0","5/2"),
        ("مستقيم ميله 2/2 لا يمر بمركز التمدد. ما ميل صورته عند k=3/2؟","2/2","0","5/2"),
        ("مستقيم ميله 3/2 لا يمر بمركز التمدد. ما ميل صورته عند k=3/2؟","3/2","0","5/2"),
        ("ما صورة مستقيم يمر بمركز التمدد عند k=−1/2؟","المستقيم نفسه","مستقيم عمودي عليه","مستقيم موازٍ مختلف"),
        ("قطعة أصلية طولها 16، احسب طولي صورتيها بمعاملي 3/4 و5/4.","12،20","16،16","20،12"),
        ("ما نسبتا طولي الصورتين السابقين إلى الأصل؟","3/4،5/4","4/3،4/5","1،1"),
        ("كيف يتغير الطول بمعاملي 3/4 و5/4؟","الأولى تصغير 25% والثانية تكبير 25%","كلاهما تصغير","كلاهما تكبير"),
        ("طول 20، ومعاملا التمدد −3/4 و−5/4. ما الطولان؟","15،25","−15،−25","20،20"),
        ("ما عامل تغير طول أي قطعة عند معامل k؟","|k|","k²","1/k"),
        ("تمدد قطعة بمعامل 3/2 ثم تمدد صورتها بمعامل 2/3 حول المركز نفسه. ما المعامل الكلي؟","1","13/6","3"),
        ("طول من المركز إلى رأس أصلي 20 وإلى صورته 9 على الشعاع نفسه. حدّد المعامل والنوع والمسافة بين الرأس وصورته.","9/20؛ تصغير؛ 11","20/9؛ المعكوس","الفرق وحده -11"),
        ("صورة شفافة عرضها 1.5 سم، تُعرض بعرض 18 سم. ما التكبير؟","12","1/12","16.5"),
        ("صورة 6×8 سم يراد تكبيرها إلى ارتفاع 16 سم، والآلة لا تتجاوز 150% لكل مرة. أعط معاملين صالحين على مرحلتين.","4/3 ثم 3/2","2 ثم 1","3/2 ثم 3/2"),
        ("طول من المركز إلى رأس أصلي 15 وإلى صورته 9 على الشعاع نفسه. حدّد المعامل والنوع والمسافة بين الرأس وصورته.","3/5؛ تصغير؛ 6","5/3؛ المعكوس","الفرق وحده -6"),
        ("مساحة شكل 20 سم²، ومعامل تمدده 3/2. ما مساحة الصورة؟","45 سم²","30 سم²","25 سم²")
    ];
    private static int G11DilIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11DilBank.Length;
    private static int G11DilRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11DilPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11DilCoord(f))return G11DilCoordPrompt(p);var z=G11DilBank[G11DilIndex(p)];int r=G11DilRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر الإجابة الصحيحة: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11DilSolve(string f,IReadOnlyDictionary<string,int> p)=>G11DilCoord(f)?G11DilCoordSolve(p):(G11DilRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11DilVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11DilCoord(f))return G11DilCoordVerify(p,raw);var z=G11RtSlots(raw);int r=G11DilRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private static bool G11DilCoord(string? f)=>f==G11DilPrefix+"dilation_coordinates";
    private static (int H,int V,int N,int D,int X,int Y,bool Polygon) G11DilData(IReadOnlyDictionary<string,int> p)
    {
        int m=p["m"]%6;int[] n=[2,3,1,-1,-3,1];int[] d=[1,2,3,2,2,1];
        return(p["t"]%2==0?0:p["a"]%7-3,p["t"]%2==0?0:p["b"]%7-3,n[m],d[m],p["a"]-11,p["b"]-11,p["t"]%3!=0);
    }
    private static (int X,int Y)[] G11DilPoints(IReadOnlyDictionary<string,int> p)
    {
        var(h,v,n,d,x,y,poly)=G11DilData(p);
        return poly?[(x,y),(x+3,y+1),(x+1,y+4)]:[(x,y)];
    }
    private static string G11DilCoordPrompt(IReadOnlyDictionary<string,int> p)
    {
        var(h,v,n,d,x,y,poly)=G11DilData(p);
        return $"مدد النقاط {string.Join("؛ ",G11DilPoints(p).Select(z=>$"({z.X},{z.Y})"))} حول ({h},{v}) بمعامل {LogPropRat(n,d)}. أدخل x ثم y لكل رأس بالترتيب، مفصولة بفواصل.";
    }
    private static string G11DilCoordSolve(IReadOnlyDictionary<string,int> p)
    {
        var(h,v,n,d,x,y,poly)=G11DilData(p);
        return string.Join(",",G11DilPoints(p).SelectMany(z=>new[]{LogPropRat(h*d+n*(z.X-h),d),LogPropRat(v*d+n*(z.Y-v),d)}));
    }
    private static bool G11DilCoordVerify(IReadOnlyDictionary<string,int> p,string raw)
    {
        var(h,v,n,d,x,y,poly)=G11DilData(p);var pp=G11DilPoints(p);var z=G11RtSlots(raw);if(z.Length!=pp.Length*2)return false;
        for(int i=0;i<pp.Length;i++)
        {
            if(!LogPropParse(z[2*i],out long nx,out long dx)||!LogPropParse(z[2*i+1],out long ny,out long dy)||dx<=0||dy<=0)return false;
            if(d*((System.Numerics.BigInteger)nx-h*(System.Numerics.BigInteger)dx)!=n*(pp[i].X-h)*(System.Numerics.BigInteger)dx||d*((System.Numerics.BigInteger)ny-v*(System.Numerics.BigInteger)dy)!=n*(pp[i].Y-v)*(System.Numerics.BigInteger)dy)return false;
        }
        return true;
    }

    private const string G11ViewsPrefix="uae.g11.unified.u12.l01.";
    private static bool G11ViewsSupports(string? f)=>f==G11ViewsPrefix+"proof_step_choice"||G11ViewsProfile(f);
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11ViewsBank=[
        ("ما المجسم الناتج من إزاحة مثلث أفقي بمتجه عمودي على مستواه؟","منشور ثلاثي قائم","هرم","كرة"),
        ("ما المجسم الناتج من إزاحة قرص أفقي بمتجه عمودي على مستواه؟","أسطوانة دائرية قائمة","هرم","كرة"),
        ("ما المجسم الناتج من إزاحة مستطيل رأسي بمتجه عمودي على مستواه؟","منشور مستطيل قائم","هرم","كرة"),
        ("ما المجسم الناتج من إزاحة مثلث رأسي بمتجه عمودي على مستواه؟","منشور ثلاثي قائم","هرم","كرة"),
        ("ما المجسم الناتج من إزاحة قرص رأسي بمتجه عمودي على مستواه؟","أسطوانة قائمة","هرم","كرة"),
        ("هل الإزاحة الأفقية العمودية على مستوى قاعدة رأسية تنتج مجسماً قائماً؟","نعم؛ المتجه عمودي على القاعدة","لا لأن القاعدة رأسية","لا لأن الإزاحة أفقية"),
        ("أزيح مثلث أفقي بمتجه مائل غير موازٍ وغير عمودي على مستواه. ما المجسم؟","منشور ثلاثي مائل","هرم منتظم","كرة"),
        ("أزيح قرص أفقي بمتجه مائل غير موازٍ وغير عمودي على مستواه. ما المجسم؟","أسطوانة مائلة","هرم منتظم","كرة"),
        ("صنّف هرم مربع قائم رأسه فوق مركز القاعدة إلى قائم أو مائل أو لا ينطبق التصنيف.","قائم","مائل","ليست قائمة ولا مائلة بهذا التصنيف"),
        ("صنّف كرة إلى قائم أو مائل أو لا ينطبق التصنيف.","ليست قائمة ولا مائلة بهذا التصنيف","قائم","مائل"),
        ("صنّف منشور ذو أحرف جانبية غير عمودية على القاعدة إلى قائم أو مائل أو لا ينطبق التصنيف.","مائل","قائم","ليست قائمة ولا مائلة بهذا التصنيف"),
        ("ما شكل مقطع هرم مربع بمستوى موازٍ للقاعدة؟","مربع","دائرة","مثلث"),
        ("هرم مربع قاعدته z=0 وحدوده عند z هي |x|,|y|≤2−z/2 (0≤z≤4). اقطعه بالمستوى x=1. ما المقطع؟","شبه منحرف","دائرة","مثلث"),
        ("ما شكل مقطع هرم مربع بمستوى يمر بالرأس وقطر القاعدة؟","مثلث","دائرة","مستطيل"),
        ("ما شكل مقطع منشور مثلث قائم بمستوى يحتوي ضلعاً من القاعدة وموازٍ لحواف المنشور الجانبية؟","مستطيل","دائرة","مثلث"),
        ("ما شكل مقطع منشور مثلث قائم بمستوى موازٍ للقاعدة المثلثة؟","مثلث","دائرة","مستطيل"),
        ("ما شكل مقطع منشور سداسي قائم بمستوى موازٍ لمحوره ويقطع القاعدتين؟","مستطيل","دائرة","مثلث"),
        ("ما شكل مقطع مخروط دائري قائم بمستوى يمر بمحوره وقاعدته؟","مثلث","دائرة","مستطيل"),
        ("ما شكل مقطع منشور مستطيل بمستوى رأسي موازٍ لأحد أوجهه الجانبية؟","مستطيل","دائرة","مثلث"),
        ("ما شكل مقطع منشور سداسي قائم بمستوى رأسي يقطع القاعدتين؟","مستطيل","دائرة","مثلث"),
        ("ما شكل مقطع منشور سداسي بمستوى موازٍ للقاعدة؟","سداسي","دائرة","مثلث"),
        ("ما شكل مقطع مخروط دائري قائم بمستوى عمودي على المحور بين الرأس والقاعدة؟","دائرة","مثلث","مستطيل"),
        ("ما شكل مقطع مكعب ضلع 2 بمستوى x+y+z=3؟","سداسي","دائرة","مثلث"),
        ("أسطوانة عجين قائمة: صف مقطعاً بمستوى موازٍ للقاعدة.","دائرة","مثلث","سداسي"),
        ("أسطوانة عجين قائمة: صف مقطعاً بمستوى يحتوي المحور.","مستطيل بأقصى عرض 2r","مثلث","سداسي"),
        ("أسطوانة عجين قائمة: صف مقطعاً بمستوى مائل إلى القاعدة ويقاطع السطح الجانبي فقط في منحنى مغلق.","شكل بيضاوي","مثلث","سداسي"),
        ("أسطوانة عجين قائمة: صف مقطعاً بمستوى موازٍ للمحور لا يحتويه ويقطع القاعدتين.","مستطيل عرضه أصغر من 2r","مثلث","سداسي"),
        ("بلورة نموذجية منشورية محورها رأسي ومقطعها منتظم في حالة ترتيب دوراني 4. ما أصغر زاوية دوران؟","90°","45°","360°"),
        ("بلورة نموذجية منشورية محورها رأسي ومقطعها منتظم في حالة ترتيب دوراني 6. ما أصغر زاوية دوران؟","60°","45°","360°"),
        ("بلورة نموذجية منشورية محورها رأسي ومقطعها منتظم في حالة ترتيب دوراني 2. ما أصغر زاوية دوران؟","180°","45°","360°"),
        ("هل اتفاق المناظر المتعامدة الأربعة (أمام وخلف ويمين ويسار) يثبت أن مجسمين متماثلان؟","لا؛ قد تختلف المواضع الداخلية والمكعبات المخفية","نعم دائماً","نعم إذا تساوت الارتفاعات فقط"),
        ("شبكة مؤلفة من أربعة مثلثات متساوية الأضلاع، أحدها مركزي والثلاثة الباقية متصلة بأضلاعه. ما المجسم؟","هرم ثلاثي منتظم","منشور ثلاثي","مكعب"),
        ("حوض دائري محيطه 20π م، يحيط به مربع عرضه الداخلي 20م، ويضاف شريط عرضه 2م من كل جهة. ما المحيط الخارجي ومساحة الأرضية خارج الحوض؟","96م؛ 576−100π م²","80م؛ 400−100π م²","96م؛ 576−400π م²"),
        ("حد متباينة مرسوم بخط متقطع y=2x/3−1 والتظليل أسفله. ما المتباينة؟","y<2x/3−1","y≤2x/3−1","y>2x/3−1"),
        ("بسّط (3√7)².","63","9√7","21"),
        ("شاشة رادار قطبية مركزها الأصل، تفصل الحلقات 8كم. ما معادلة الحلقة الخامسة؟","r=40 كم","r=5 كم","r=8 كم"),
        ("مثلث قائم وتره 10 وزاوية 60°. أوجد الضلع المقابل والمجاور بدقة.","5√3، 5","10،10","5،5"),
        ("مثلث قائم وتره 20 وزاوية 30°. أوجد الضلع المقابل والمجاور بدقة.","10، 10√3","20،20","10،10"),
        ("صنّف العبارة «كل متوازي أضلاع مربع» إلى دائماً أو أحياناً أو أبداً.","أحياناً","دائماً","أبداً"),
        ("صنّف العبارة «كل مربع معين» إلى دائماً أو أحياناً أو أبداً.","دائماً","أحياناً","أبداً"),
        ("صنّف العبارة «كل مستطيل متوازي أضلاع» إلى دائماً أو أحياناً أو أبداً.","دائماً","أحياناً","أبداً"),
        ("صنّف العبارة «كل معين مستطيل لكنه ليس مربعاً» إلى دائماً أو أحياناً أو أبداً.","أبداً","دائماً","أحياناً"),
        ("صنّف العبارة «كل معين مربع» إلى دائماً أو أحياناً أو أبداً.","أحياناً","دائماً","أبداً"),
        ("احسب محيط ومساحة مستطيل 7×12 سم لأقرب عُشر إن لزم.","38 سم؛ 84 سم²","10؛20","20؛10"),
        ("احسب محيط ومساحة دائرة نصف قطرها 5 سم لأقرب عُشر إن لزم.","31.4 سم؛ 78.5 سم²","10؛20","20؛10"),
        ("احسب محيط ومساحة مثلث قائم أضلاعه 5،12،13 م لأقرب عُشر إن لزم.","30 م؛ 30 م²","10؛20","20؛10"),
        ("خريطة كنتور خطوطها 200،250،300م. ما الفاصل الرأسي؟","50م","100م","250م"),
        ("أدنى خط 150م وأعلى خط 650م. ما الفرق؟","500م","800م","50م"),
        ("كيف تتغير خطوط الكنتور قرب قمة تل؟","حلقات مغلقة ذات ارتفاعات متزايدة نحو الداخل","تنتهي جميعها في نقطة واحدة","تتقاطع عشوائياً"),
        ("منحدر خطوطه متقاربة أكثر من جانب آخر، والفاصل الرأسي نفسه. أيهما أشد؟","الجانب ذو الخطوط المتقاربة","الجانب ذو الخطوط المتباعدة","الانحداران متساويان دائماً"),
        ("ما شكل مقطع أسطوانة قائمة بمستوى يحتوي المحور؟","مستطيل","دائرة","مثلث"),
        ("ما شكل مقطع أسطوانة قائمة بمستوى موازٍ للقاعدة؟","دائرة","مثلث","مستطيل"),
        ("ما شكل مقطع مخروط قائم بمستوى يحتوي المحور؟","مثلث","دائرة","مستطيل"),
        ("ما شكل مقطع أسطوانة قائمة بمستوى عمودي على المحور؟","دائرة","مثلث","مستطيل"),
        ("ما شكل مقطع قالب كعك أسطواني بمستوى يمر بمحوره؟","مستطيل","دائرة","مثلث"),
        ("ما شكل مقطع أسطوانة قائمة طويلة بمستوى مائل إلى القاعدة ويقطع السطح الجانبي فقط؟","شكل بيضاوي","دائرة","مثلث"),
        ("ما شكل مقطع مخروط قائم بمستوى موازٍ للقاعدة؟","دائرة","مثلث","مستطيل"),
        ("خطوط كنتور متقاربة وأخرى متباعدة بفاصل ارتفاع واحد. أين المنحدر الأشد؟","عند المتقاربة","عند المتباعدة","كلاهما متساو")
    ];
    private static int G11ViewsIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11ViewsBank.Length;
    private static int G11ViewsRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11ViewsPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11ViewsProfile(f))return G11ViewsProfilePrompt(p);var z=G11ViewsBank[G11ViewsIndex(p)];int r=G11ViewsRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر الإجابة الصحيحة: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11ViewsSolve(string f,IReadOnlyDictionary<string,int> p)=>G11ViewsProfile(f)?G11ViewsProfileSolve(p):(G11ViewsRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11ViewsVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11ViewsProfile(f))return G11ViewsProfileVerify(p,raw);var z=G11RtSlots(raw);int r=G11ViewsRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private static bool G11ViewsProfile(string? f)=>f==G11ViewsPrefix+"orthographic_profile";
    private static int[,] G11ViewsData(IReadOnlyDictionary<string,int> p)=>new int[,]{{1+p["a"]%4,p["b"]%4,1+p["m"]%3},{p["t"]%4,1+p["b"]%3,p["a"]%3}};
    private static string G11ViewsProfilePrompt(IReadOnlyDictionary<string,int> p)
    {
        var h=G11ViewsData(p);
        return $"ارتفاعات أعمدة مكعبات الوحدة، الصف الأمامي ({h[0,0]},{h[0,1]},{h[0,2]}) والخلفي ({h[1,0]},{h[1,1]},{h[1,2]}). أدخل عدد المربعات في العلوي ثم الأمامي ثم الأيسر ثم عدد المكعبات، مفصولة بفواصل.";
    }
    private static string G11ViewsProfileSolve(IReadOnlyDictionary<string,int> p)
    {
        var h=G11ViewsData(p);int t=0,f=0,s=0,n=0;
        for(int i=0;i<2;i++){int m=0;for(int j=0;j<3;j++){int x=h[i,j];if(x>0)t++;n+=x;m=Math.Max(m,x);}s+=m;}
        for(int j=0;j<3;j++)f+=Math.Max(h[0,j],h[1,j]);
        return $"{t},{f},{s},{n}";
    }
    private static bool G11ViewsProfileVerify(IReadOnlyDictionary<string,int> p,string raw)
    {
        var h=G11ViewsData(p);var top=new HashSet<(int,int)>();var front=new HashSet<(int,int)>();var side=new HashSet<(int,int)>();var cube=new HashSet<(int,int,int)>();
        for(int i=0;i<2;i++)for(int j=0;j<3;j++)for(int k=0;k<h[i,j];k++){top.Add((i,j));front.Add((j,k));side.Add((i,k));cube.Add((i,j,k));}
        var vals=new[]{top.Count,front.Count,side.Count,cube.Count};var z=G11RtSlots(raw);
        return z.Length==4&&Enumerable.Range(0,4).All(i=>UaeG10TrigScalar.Matches(vals[i],1,z[i]));
    }

    private const string G11PrSaPrefix="uae.g11.unified.u12.l02.";
    private static bool G11PrSaSupports(string? f)=>f==G11PrSaPrefix+"proof_step_choice"||G11PrSaPair(f);
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11PrSaBank=[
        ("ملصق مستطيل عرضه 15.7 سم وارتفاعه 6 سم يلف أسطوانة قائمة دون تداخل. أوجد نصف قطرها لأقرب عُشر.","2.5 سم","5 سم","ضعف القيمة المطلوبة"),
        ("أسطوانة مغلقة S=440π سم²، h=12 سم. أوجد قطرها.","20 سم","نصف القيمة المطلوبة","ضعف القيمة المطلوبة"),
        ("علبة مغلقة نصف قطرها 4سم ومساحة سطحها 120π سم². ما ارتفاعها؟","11 سم","15 سم","ضعف القيمة المطلوبة"),
        ("مكعب مساحة سطحه 384 سم². أوجد طول حرفه.","8 سم","64 سم","ضعف القيمة المطلوبة"),
        ("منشور قائم قاعدته 6×2 سم، L=80 سم². أوجد h.","5 سم","نصف القيمة المطلوبة","ضعف القيمة المطلوبة"),
        ("أسطوانة قائمة L=210π سم² وh=15 سم. أوجد r.","7 سم","نصف القيمة المطلوبة","ضعف القيمة المطلوبة"),
        ("منشور مستطيل قاعدته 5×8 سم وS=340 سم². أوجد ارتفاعه.","10 سم","نصف القيمة المطلوبة","ضعف القيمة المطلوبة"),
        ("أسطوانة مغلقة مساحتها 240π مم² وارتفاعها 7 مم. أوجد قطرها.","16 مم","نصف القيمة المطلوبة","ضعف القيمة المطلوبة"),
        ("نصب مثلثي مجوف على شكل منشور قائم طوله 8م. مقطعه مثلث قائم أضلاعه 3،4،5م، يقع ضلع 3م على الأرض، وطرفاه مفتوحان. احسب مساحة السطح الخارجي فوق الأرض بالمتر المربع، ثم بالقدم المربع (1م=3.28084 قدم).","72 م²؛ 775.0 قدم²","96 م²؛ 96 قدم²","36 م²؛ 118 قدم²"),
        ("علبة أفلام أسطوانية مغلقة قطرها 14سم وارتفاعها 4سم. قطاع يمثل 60% من العلبة على القاعدتين والسطح المنحني. أوجد المساحة المغطاة لأقرب عُشر، دون وجوه القطع الداخلية.","290.3 سم²","60 سم²","154π سم²"),
        ("ظل مصباح أسطواني مفتوح قطره 12سم وارتفاعه 20سم. احسب مساحته الجانبية لأقرب عُشر وأثر مضاعفة الارتفاع.","754.0 سم²؛ تتضاعف","120π سم²؛ تتضاعف أربع مرات","240 سم²؛ لا تتغير"),
        ("مجسم مركب منشور مستطيل 12×8×5 سم، فوقه منشور ثلاثي طول امتداده 12سم، قاعدته مثلث قائم ضلعاه 8 و6 والوتر10. القاعدة المشتركة 12×8. احسب المساحة الخارجية.","536 سم²","800 سم²","704 سم²"),
        ("صندوق 16×8×5 سم تعلوه نصف أسطوانة طولها16 ونصف قطرها4، والوجه المشترك16×8. احسب مساحة السطح الخارجي لأقرب عُشر.","619.3 سم²","240 سم²","496 سم²"),
        ("مكعب ضلعه10سم ملتصق بنصف أسطوانة نصف قطرها5 وطولها10 على وجه كامل. أوجد S لأقرب عُشر.","735.6 سم²","600 سم²","75π سم²"),
        ("احسب L وS بدلالة π للأسطوانات A(2,5)،B(4,5)،C(2,10) (r,h).","A:20π،28π؛ B:40π،72π؛ C:40π،48π","A:20π،20π؛ B:40π،40π؛ C:40π،40π","A:28π،20π؛ B:72π،40π؛ C:48π،40π"),
        ("طالب كتب S=πr²+πrh لأسطوانة مغلقة r=5,h=4. حدد الخطأ والمساحة الصحيحة.","نقص عامل 2 في الحدين؛ S=90π سم²","S=45π صحيح","S=20π فقط"),
        ("منشور مستطيل قاعدته 5×10 سم ومساحة سطحه 400 سم². أوجد h.","10 سم","نصف القيمة المطلوبة","ضعف القيمة المطلوبة"),
        ("غرفة 12×10م. تكلفة التركيب 18 درهماً لكل متر مربع، والخشب 6 دراهم للمتر المربع، ورسوم ثابتة 90 درهماً. احسب الإجمالي.","2970 درهماً","2880 درهماً","2160 درهماً"),
        ("إذا f(x)=x³+3x²−2x−4، احسب f(−2).","4","−4","12"),
        ("دوائر مراكزها على مستقيم: S عند0 ونصف قطرها7، والنقطتان X,Y على هذا المستقيم عند−5 و3. أوجد XY.","8","2","12"),
        ("في الشكل السابق S عند0 وY عند3. أوجد SY.","3","7","4"),
        ("في مثلث قائم، زاوية 65° تقابل ضلعاً طوله 20، احسب المجاور. قرّب إلى عُشر.","9.3","11.3","7.3"),
        ("ضلع مقابل لزاوية 25° طوله 9؛ أوجد الوتر. قرّب إلى عُشر.","21.3","23.3","19.3"),
        ("وتر طوله 40 وزاوية 18°؛ أوجد الضلع المقابل. قرّب إلى عُشر.","12.4","14.4","10.4"),
        ("أسطوانة مغلقة S=168π سم² ونصف قطرها 6سم. أوجد h.","8 سم","نصف القيمة المطلوبة","ضعف القيمة المطلوبة")
    ];
    private static int G11PrSaIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11PrSaBank.Length;
    private static int G11PrSaRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11PrSaPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11PrSaPair(f))return G11PrSaPairPrompt(p);var z=G11PrSaBank[G11PrSaIndex(p)];int r=G11PrSaRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر الإجابة الصحيحة: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11PrSaSolve(string f,IReadOnlyDictionary<string,int> p)=>G11PrSaPair(f)?G11PrSaPairSolve(p):(G11PrSaRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11PrSaVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11PrSaPair(f))return G11PrSaPairVerify(p,raw);var z=G11RtSlots(raw);int r=G11PrSaRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private static bool G11PrSaPair(string? f)=>f==G11PrSaPrefix+"lateral_total_pair";
    private static (int M,int A,int B,int H,int D) G11PrSaData(IReadOnlyDictionary<string,int> p)=>(p["m"]%6,2+p["a"]%9,2+p["b"]%8,2+p["t"]%10,3+p["a"]%4);
    private static string G11PrSaPairPrompt(IReadOnlyDictionary<string,int> p)
    {
        var(m,a,b,h,d)=G11PrSaData(p);
        string q=m switch{0=>$"منشور مستطيل قائم قاعدته {a}×{b} وارتفاعه {h}",1=>$"أسطوانة قائمة مغلقة نصف قطرها {a} وارتفاعها {h}",2=>$"منشور قائم قاعدته مثلث قائم أضلاعه {3*a},{4*a},{5*a} وارتفاعه {h}",3=>$"منشور مستطيل مائل قاعدته {a}×{b} والقاعدة العليا مزاحة {3*d} في اتجاه ضلع {a} وارتفاعها العمودي {4*d}",4=>$"أسطوانة قائمة بقاعدة واحدة مفتوحة من الأعلى نصف قطرها {a} وارتفاعها {h}",_=>$"منشور قائم قاعدته مربع ضلعه {a} وارتفاعه {h}"};
        return $"{q}. أدخل المساحة الجانبية ثم الكلية{(m==1||m==4?" كمعاملين لـ π":" بوحدات مربعة")}، مفصولتين بفاصلة.";
    }
    private static string G11PrSaPairSolve(IReadOnlyDictionary<string,int> p)
    {
        var(m,a,b,h,d)=G11PrSaData(p);
        long l=m switch{0=>2*(a+b)*h,1 or 4=>2*a*h,2=>12*a*h,3=>2*a*4*d+2*b*5*d,_=>4*a*h};
        long bases=m switch{0 or 3=>2*a*b,1=>2*a*a,2=>12*a*a,4=>a*a,_=>2*a*a};
        return $"{l},{l+bases}";
    }
    private static bool G11PrSaPairVerify(IReadOnlyDictionary<string,int> p,string raw)
    {
        var(m,a,b,h,d)=G11PrSaData(p);
        long[] faces=m switch{0=>[a*h,b*h,a*h,b*h],1 or 4=>[2*a*h],2=>[3*a*h,4*a*h,5*a*h],3=>[a*4*d,b*5*d,a*4*d,b*5*d],_=>[a*h,a*h,a*h,a*h]};
        long baseArea=m switch{0 or 3=>a*b,2=>6*a*a,_=>a*a};
        long l=faces.Sum();long s=l+(m==4?1:2)*baseArea;
        var z=G11RtSlots(raw);return z.Length==2&&UaeG10TrigScalar.Matches(l,1,z[0])&&UaeG10TrigScalar.Matches(s,1,z[1]);
    }

    private const string G11PySaPrefix="uae.g11.unified.u12.l03.";
    private static bool G11PySaSupports(string? f)=>f==G11PySaPrefix+"proof_step_choice"||G11PySaPair(f);
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11PySaBank=[
        ("خيمة مخروطية قائمة قطرها 6م وارتفاعها 4م. أوجد مساحة القماش الجانبي ثم المساحة مع أرضية دائرية لأقرب عُشر.","47.1 م²؛ 75.4 م²","12π؛21π","15؛24"),
        ("مخروط قائم ارتفاعه 8م وارتفاعه المائل 10م. أوجد L وS بدلالة π.","60π م²؛96π م²","80π؛144π","48π؛84π"),
        ("أي هرم عدد أوجهه 7؟","هرم سداسي","هرم خماسي","هرم سباعي"),
        ("هرم رباعي. أوجد مجموع الأوجه والرؤوس والأحرف.","18","14","20"),
        ("خيمتان مخروطيتان بلا أرضية؛ الأولى قطرها12م وارتفاعها8، والثانية قطرها18م وارتفاعها12. كم قماشاً إضافياً تحتاج الثانية بدلالة π؟","75π م²","135π م²","15π م²"),
        ("هرم مربع مساحة سطحه 96 سم² ومساحة قاعدته 16 سم². ما ارتفاع الوجه المائل؟","10 سم","5 سم","20 سم"),
        ("مخروط قائم مساحته الكلية 40π سم² ونصف قطره 4سم. أوجد ℓ.","6 سم","10 سم","16 سم"),
        ("هرم ثلاثي منتظم، قاعدة مثلث متساوي الأضلاع ضلعه 6سم، ومساحة السطح 72+9√3 سم². ما ارتفاع الوجه المائل؟","8 سم","4 سم","12 سم"),
        ("خيمة أسطوانية نصف قطرها 4م وارتفاع الجزء الأسطواني 5م؛ تعلوها قمة مخروطية ارتفاعها3م. احسب مساحة القماش الجانبي دون الأرضية.","60π م²","76π م²","40π م²"),
        ("خزان مغلق أسطوانته نصف قطرها 6م وارتفاعها10م، وقاعه مخروط ارتفاعه8م متصل على كامل القاعدة. احسب مساحة السطح الخارجي.","216π م²","252π م²","180π م²"),
        ("مخروط قائم r=4،ℓ=8. ما عامل تغير مساحة سطحه عند مضاعفة البعدين؟ وعند قسمتهما على3؟","4؛ 1/9","2؛1/3","8؛1/27"),
        ("هرم مربع ناقص طول ضلع قاعدته السفلى 16سم والعليا 6سم، وارتفاع كل وجه شبه منحرف 12سم. احسب L ثم S إذا القاعدتان مغلقتان.","528 سم²؛820 سم²","264؛556","528؛784"),
        ("هرم مربع ارتفاعه العمودي 24سم، وارتفاع وجهه المائل 26سم، وقاعدته ضلعها20سم. قُطع هرمه العلوي بنصف الارتفاع بمستوى موازٍ للقاعدة. أوجد المساحة الكلية للناقص المغلق.","1280 سم²","1040 سم²","1540 سم²"),
        ("مخروط قائم قطر قاعدته14مم، وزاوية رأس المقطع القائم بين المحور والمولد 35°. احسب L وS لأقرب عُشر.","268.4 مم²؛ 422.3 مم²","49π؛98π","14π؛63π"),
        ("هرم مربع قائم ارتفاعه24م، والزاوية بين ارتفاع الوجه المائل وعمود القاعدة في المقطع القائم 60°. احسب L وS لأقرب عُشر.","1536.0 م²؛ 2304.0 م²","576؛1152","48؛96"),
        ("لهرم مربع ضلع قاعدته 4، احسب المساحات الجانبية عند ℓ=3،6،9.","24،48،72","12،24،36","9،36،81"),
        ("تباع 4 قطع بسعر 15.20 درهماً. ما التعبير عن تكلفة x قطعة بنفس سعر الوحدة؟","3.8x","15.2x","x/3.8"),
        ("ما ميل المستقيم العمودي على 3x+4y=12؟","4/3","−3/4","−4/3"),
        ("دائرة فيها قطر AB، والقوس من A إلى B يمر C. ما قياسه؟","180°","90°","360°"),
        ("زاوية مركزية 65° تقابل القوس EF. ما قياس القوس الأصغر؟","65°","130°","295°"),
        ("قوس صغير قياسه110°. ما قياس القوس الكبير بين الطرفين؟","250°","110°","180°"),
        ("أوجد المحيط والمساحة لـمتوازي أضلاع قاعدته 18م وساقه10م وارتفاعه8م.","56؛144","144؛56","66؛144"),
        ("أوجد المحيط والمساحة لـمثلث قائم ضلعا قائمته 15 و20 مم.","60؛150","150؛60","70؛150"),
        ("أوجد المحيط والمساحة لـمستطيل 30×20 سم يتصل به مثلث قائم خارج أحد أضلاع30، ضلعه الآخر40 ووتره50.","160؛1200","1200؛160","170؛1200"),
        ("مخروط قائم ℓ=2r ومساحته الجانبية 128π مم². أوجد r.","8 مم","16 مم","4 مم"),
        ("مضلع سداسي منتظم محاط بدائرة قطرها14سم. أوجد مساحة السداسي بدقة.","147√3/2 سم²","49π سم²","147 سم²"),
        ("مخروط قائم L=24π،r=3. أوجد ℓ.","8","4","12")
    ];
    private static int G11PySaIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11PySaBank.Length;
    private static int G11PySaRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11PySaPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11PySaPair(f))return G11PySaPairPrompt(p);var z=G11PySaBank[G11PySaIndex(p)];int r=G11PySaRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر الإجابة الصحيحة: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11PySaSolve(string f,IReadOnlyDictionary<string,int> p)=>G11PySaPair(f)?G11PySaPairSolve(p):(G11PySaRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11PySaVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11PySaPair(f))return G11PySaPairVerify(p,raw);var z=G11RtSlots(raw);int r=G11PySaRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private static bool G11PySaPair(string? f)=>f==G11PySaPrefix+"lateral_total_pair";
    private static (int M,int A,int B,int H) G11PySaData(IReadOnlyDictionary<string,int> p)=>(p["m"]%6,1+p["a"]%5,1+p["b"]%5,2+p["t"]%6);
    private static string G11PySaPairPrompt(IReadOnlyDictionary<string,int> p)
    {
        var(m,a,b,h)=G11PySaData(p);
        string q=m switch{0=>$"هرم مربع منتظم ضلع قاعدته {6*a} وارتفاعه العمودي {4*a}",1=>$"مخروط دائري قائم نصف قطره {3*a} وارتفاعه {4*a}",2=>$"هرم مربع منتظم ضلع قاعدته {2*a} وارتفاع وجهه المائل {2*a+h}",3=>$"مخروط قائم نصف قطره {a} وارتفاعه المائل {a+h}",4=>$"هرم مربع ناقص منتظم ضلع قاعدته الكبرى {6*a} والصغرى {2*a} وارتفاع كل وجه {3*a+h}",_=>$"مخروط ناقص قائم نصف قطر قاعدته الكبرى {3*a} والصغرى {a} وارتفاعه المائل {3*a+h}"};
        return $"{q}. أدخل المساحة الجانبية ثم الكلية للسطح المغلق{(m==1||m==3||m==5?" كمعاملين لـ π":" بوحدات مربعة")}، مفصولتين بفاصلة.";
    }
    private static string G11PySaPairSolve(IReadOnlyDictionary<string,int> p)
    {
        var(m,a,b,h)=G11PySaData(p);
        long l=m switch{0=>60*a*a,1=>15*a*a,2=>4*a*(2*a+h),3=>a*(a+h),4=>16*a*(3*a+h),_=>4*a*(3*a+h)};
        long bases=m switch{0=>36*a*a,1=>9*a*a,2=>4*a*a,3=>a*a,4=>40*a*a,_=>10*a*a};
        return $"{l},{l+bases}";
    }
    private static bool G11PySaPairVerify(IReadOnlyDictionary<string,int> p,string raw)
    {
        var(m,a,b,h)=G11PySaData(p);
        long l,bases;
        if(m==0){long ell=(long)Math.Sqrt(9*a*a+16*a*a);l=4*6*a*ell/2;bases=36*a*a;}
        else if(m==1){long ell=(long)Math.Sqrt(9*a*a+16*a*a);l=3*a*ell;bases=9*a*a;}
        else if(m==2){l=4*(2*a)*(2*a+h)/2;bases=(2*a)*(2*a);}
        else if(m==3){l=a*(a+h);bases=a*a;}
        else if(m==4){l=4*(6*a+2*a)*(3*a+h)/2;bases=(6*a)*(6*a)+(2*a)*(2*a);}
        else{l=(3*a+a)*(3*a+h);bases=(3*a)*(3*a)+a*a;}
        var z=G11RtSlots(raw);return z.Length==2&&UaeG10TrigScalar.Matches(l,1,z[0])&&UaeG10TrigScalar.Matches(l+bases,1,z[1]);
    }

    private const string G11PrVolPrefix="uae.g11.unified.u12.l04.";
    private static bool G11PrVolSupports(string? f)=>f==G11PrVolPrefix+"proof_step_choice"||G11PrVolExtra(f);
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11PrVolBank=[
        ("منشوران مستطيلان لهما العرض نفسه 5سم والطول المجهول نفسه x، ارتفاعاهما 11سم و7سم، والفرق بين حجميهما 180سم³. أوجد x.","9سم","36سم","5سم"),
        ("أسطوانتان ارتفاعهما واحد وقطراهما 12 و18سم. ما نسبة حجم الكبرى إلى الصغرى؟","9/4","3/2","27/8"),
        ("حوض مستطيل طوله 9م وعرضه4م وعمق الماء1.5م. كم لتراً من الماء يحتاج؟","54000 لتر","540 لتر","54 لتر"),
        ("حوض تربة مستطيل داخله 20×15سم وارتفاعه12سم، تُترك مسافة 2سم خالية عند الحافة. احسب حجم التربة.","3000سم³","3600سم³","600سم³"),
        ("صندوق 20×10×15سم يحوي أسطوانتين متجاورتين، قطر كل منهما10سم وارتفاعها15سم. احسب حجم الفراغ بدلالة π.","3000−750π سم³","3000−1500π سم³","750π سم³"),
        ("أسطوانة طولها 2 قدم، يجب أن تحتوي 12π قدم³ من الرمل. ما قطرها بدقة؟","2√6 قدم","√6 قدم","6 قدم"),
        ("شبكة تمثل أسطوانة مائلة قاعدتها دائرة نصف قطرها2م، والمسافة العمودية بين القاعدتين 5م؛ طول المحور المائل 6م. احسب الحجم.","20π م³","24π م³","10π م³"),
        ("علبة أسطوانية ارتفاعها25سم؛ تريد الشركة زيادة حجمها 20% مع ثبات نصف القطر. ما ارتفاع العلبة الجديدة؟","30سم","27سم","45سم"),
        ("أسطوانة r=4,h=9. ما عامل تغير الحجم عند مضاعفة الارتفاع فقط؟","2","4","8"),
        ("أسطوانة r=4,h=9. ما عامل تغير الحجم عند ضرب نصف القطر في3 فقط؟","9","3","27"),
        ("أسطوانة r=4,h=9. ما عامل تغير الحجم عند ضرب نصف القطر والارتفاع في3؟","27","9","6"),
        ("أسطوانة r=4,h=9. ما عامل تغير الحجم عند تبديل r=4,h=9 إلى r=9,h=4؟","9/4","4/9","1"),
        ("وعاء أسطواني نصف قطره8سم وارتفاعه20سم، كتلة الوعاء مع التربة 1.4كغ والفارغ 0.8كغ. احسب كثافة التربة غ/سم³ لأقرب ثلاثة أجزاء عشرية.","0.149 غ/سم³","0.600 غ/سم³","1.400 غ/سم³"),
        ("كثافة التربة 0.15غ/سم³. ما كتلة 0.08م³ منها بالكيلوغرام؟","12كغ","0.012كغ","12000كغ"),
        ("مجسم على شكل درج: صندوق سفلي 12×4×5سم، وصندوق فوقه 4×4×6سم، لا تداخل. احسب الحجم.","336سم³","240سم³","480سم³"),
        ("مجسم صندوق 8×5×4م، فوقه منشور ثلاثي قائم، قاعدته مثلث قاعدته5م وارتفاعه3م وطول امتداده8م. ما الحجم؟","220م³","160م³","280م³"),
        ("مقطع مجسم أفقي على هيئة مستطيل 6×4سم ونصفي دائرة قطرها4سم عند الطرفين؛ ارتفاع المجسم8سم. أوجد حجمه بدلالة π.","192+32π سم³","192+64π سم³","24+4π سم³"),
        ("حامل أسطواني عازل: نصف القطر الخارجي5سم والداخلي4سم، الارتفاع الخارجي12سم والعمق الداخلي11سم. أوجد حجم المادة بدلالة π.","124π سم³","108π سم³","300π سم³"),
        ("علبة أسطوانية حجمها 400π سم³ وقطرها10سم. ما ارتفاعها؟","16سم","8سم","40سم"),
        ("أسطوانة مغلقة مساحة سطحها 120π سم² وارتفاعها7سم. أوجد حجمها.","175π سم³","350π سم³","60π سم³"),
        ("منشور مستطيل مساحته الكلية 472سم² وعرضه10سم وارتفاعه6سم. أوجد حجمه.","660سم³","600سم³","720سم³"),
        ("عمودان أسطوانيان ارتفاعهما 400سم، وقطراهما 30 و90سم. أوجد فرق حجميهما بدلالة π.","720000π سم³","180000π سم³","900000π سم³"),
        ("مسبح عرضه5م وطوله10م. العمق 2م في أول4م، ثم ينخفض خطياً إلى 1م في آخر6م. احسب حجم الماء عند امتلائه.","85م³","100م³","60م³"),
        ("علبة لها قاعدة ثابتة وارتفاعها12سم؛ يراد زيادة الحجم25%. ما الارتفاع؟","15سم","9سم","27سم"),
        ("منشور قائم قاعدته خماسي منتظم طول ضلعه10سم وعمود القاعدة 6.9سم تقريباً؛ ارتفاعه8سم. قسّم القاعدة إلى خمسة مثلثات واحسب الحجم.","1380سم³ تقريباً","276سم³","690سم³"),
        ("فناء 18×10م، سماكة خرسانته5سم. عرض أول 5400 درهم شاملاً كل شيء؛ عرض ثان 480 درهماً لكل م³ إضافة إلى 600 درهم. أيهما أقل وكم الفرق؟","الثاني؛ 480 درهماً","الأول؛ 480 درهماً","الثاني؛ 4320 درهماً"),
        ("منشور مربع ضلع قاعدته6م وارتفاعه8م، وأسطوانة قطرها6م وارتفاعها8م. أيهما أكبر حجماً؟","المنشور؛ 288>72π","الأسطوانة؛ 72π>288","متساويان"),
        ("منشور ثلاثي حجمُه 1440سم³، قاعدته مثلث قائم ضلعاه 12 و16سم. أوجد ارتفاع المنشور.","15سم","30سم","7.5سم"),
        ("خزان أسطواني حجمُه 90000π سم³ وارتفاعه 100سم. أوجد نصف قطره.","30سم","60سم","900سم"),
        ("دائرة نصف قطرها 3x (x>0) محاطة بمربع. ما نسبة مساحة الدائرة إلى المربع؟","π/4","π/2","4/π"),
        ("ضريبة 0.5% على قيمة 96000 درهم. ما مبلغها؟","480 درهماً","4800 درهم","48 درهماً"),
        ("صينية مفتوحة من الأعلى أبعاد قاعدتها 14×10 بوصات، وارتفاع جوانبها3 بوصات. ما مساحة الطلاء الداخلي؟","284 بوصة²","424 بوصة²","144 بوصة²"),
        ("أوجد قطر دائرة مساحتها60م² لأقرب عُشر.","8.7","17.5","4.4"),
        ("أوجد قطر دائرة مساحتها120سم² لأقرب عُشر.","12.4","24.7","6.2"),
        ("أوجد نصف قطر دائرة مساحتها200م² لأقرب عُشر.","8.0","16.0","4.0"),
        ("أوجد نصف قطر دائرة مساحتها300سم² لأقرب عُشر.","9.8","19.5","4.9"),
        ("أوجد مساحة طائرة ورقية قطراها 14 و22سم.","154","308","77.0"),
        ("أوجد مساحة شبه منحرف قاعدتاه18،26م وارتفاعه16م.","352","704","176.0"),
        ("أوجد مساحة معين قطراه20،24م.","240","480","120.0"),
        ("منشور 2×3×4؛ ما المساحات عند مضاعفة الارتفاع، ثم العرض والارتفاع، ثم الأبعاد كلها؟","92،152،208","104،208،416","52،104،208"),
        ("للمنشور السابق ما الأحجام عند مضاعفة بعد واحد ثم بعدين ثم الأبعاد الثلاثة؟","48،96،192","48،72،96","24،48،72"),
        ("ما عامل المساحة عند ضرب الأبعاد الثلاثة في3؟","9","3","27"),
        ("ما عامل الحجم عند ضرب الأبعاد الثلاثة في3؟","27","9","3"),
        ("إذا ضربت كل الأبعاد في5، ما نسبة S′/S وV′/V؟","25،125","5،25","125،25"),
        ("إذا ضُربت جميع الأبعاد في k>0، ما القاعدتان العامتان؟","S′=k²S؛ V′=k³V","S′=kS؛ V′=k²V","S′=k³S؛ V′=k²V"),
        ("كابل أسطواني قطره4سم وطوله50م. ما مساحة سطحه الجانبي لأقرب عُشر بالمتر المربع؟","6.3م²","200πم²","0.2م²"),
        ("قمر صناعي نموذج أسطوانة طولها 40 بوصة وقطرها18 بوصة. احسب حجمها لأقرب عُشر.","10178.8 بوصة³","720π بوصة³","12960π بوصة³"),
        ("أسطوانة V=180π سم³ وh=5سم. ما نصف قطرها؟","6سم","12سم","36سم"),
        ("حيز شاحنة داخلي ارتفاعه 110سم وعرضه2.2م وطوله5م. ما حجمه بالمتر المكعب؟","12.1م³","121م³","1210م³"),
        ("أسطوانة حجمها 150π وارتفاعها6. ما نصف قطرها؟","5","25","10")
    ];
    private static int G11PrVolIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11PrVolBank.Length;
    private static int G11PrVolRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11PrVolPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(G11PrVolExtra(f))return G11PrVolPrompt2(p);var z=G11PrVolBank[G11PrVolIndex(p)];int r=G11PrVolRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر الإجابة الصحيحة: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11PrVolSolve(string f,IReadOnlyDictionary<string,int> p)=>G11PrVolExtra(f)?G11PrVolSolve2(p):(G11PrVolRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11PrVolVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        if(G11PrVolExtra(f))return G11PrVolVerify2(p,raw);var z=G11RtSlots(raw);int r=G11PrVolRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private static bool G11PrVolExtra(string? f)=>f==G11PrVolPrefix+"composite_and_inverse_volume";
    private static (int M,int A,int B,int H) G11PrVolData(IReadOnlyDictionary<string,int> p)=>(p["m"]%6,2+p["a"]%6,2+p["b"]%7,3+p["t"]%8);
    private static string G11PrVolPrompt2(IReadOnlyDictionary<string,int> p)
    {
        var(m,a,b,h)=G11PrVolData(p);
        return m switch{0=>$"صندوق أبعاده {2*a}×{2*b}×{h+1} حُفر فيه فراغ مستطيل أبعاده {a}×{b}×{h}. احسب الحجم المتبقي.",
        1=>$"أسطوانة خارجية نصف قطرها {a+2} وارتفاعها {h+1}، وفراغها الداخلي أسطوانة نصف قطرها {a} وارتفاعها {h}. أدخل معامل π لحجم المادة.",
        2=>$"منشور قائم قاعدته شبه منحرف قاعدتاه {2*a} و{4*a} وارتفاعه {b}؛ ارتفاع المنشور {h}. احسب الحجم.",
        3=>$"مسبح عرضه {b} وطوله {2*a}، عمقه {h} على النصف الأول، ثم يتغير خطياً إلى {h-2} على النصف الثاني. احسب الحجم.",
        4=>$"أسطوانة مغلقة مساحتها {2*a*(a+h)}π وارتفاعها {h}. أدخل معامل π لحجمها.",
        _=>$"منشور مستطيل عرضه {b} وارتفاعه {h} ومساحة سطحه {2*(a*b+a*h+b*h)}. احسب الحجم."};
    }
    private static string G11PrVolSolve2(IReadOnlyDictionary<string,int> p)
    {
        var(m,a,b,h)=G11PrVolData(p);
        long v=m switch{0=>4*a*b*(h+1)-a*b*h,1=>(a+2)*(a+2)*(h+1)-a*a*h,2=>3*a*b*h,3=>a*b*(2*h-1),4=>a*a*h,_=>a*b*h};
        return v.ToString(CultureInfo.InvariantCulture);
    }
    private static bool G11PrVolVerify2(IReadOnlyDictionary<string,int> p,string raw)
    {
        var(m,a,b,h)=G11PrVolData(p);var z=G11RtSlots(raw);
        if(z.Length!=1||!LogPropParse(z[0],out long n,out long d)||d<=0||n<0)return false;
        var N=(System.Numerics.BigInteger)n;var D=(System.Numerics.BigInteger)d;
        if(m==0)return N+D*a*b*h==D*(2*a)*(2*b)*(h+1);
        if(m==1)return N+D*a*a*h==D*(a+2)*(a+2)*(h+1);
        if(m==2)return 2*N==D*(2*a+4*a)*b*h;
        if(m==3)return 2*N==D*b*a*(2*h+h+h-2);
        if(m==4){ // Recover r² from submitted volume, enforce positive radius and S/(2π)=r²+hr.
            var q=D*a*(a+h)*h-N;
            return q>0&&q*q==N*D*h*h*h;
        }
        // Recover length V/(bh) and enforce given total area.
        return 2*N*(b+h)==D*(2*(a*b+a*h+b*h)-2*b*h)*b*h;
    }

    private const string G11PCVPrefix="uae.g11.unified.u12.l05.";
    private static bool G11PCVSupports(string? f)=>f==G11PCVPrefix+"proof_step_choice";
    private static readonly (string Expr,string Answer,string D1,string D2)[] G11PCVBank=[
        ("هرم قاعدته مستطيل 8 × 6 سم وارتفاعه العمودي 9 سم. أوجد حجمه.","144 سم³","432","72"),
        ("هرم مساحة قاعدته 24 سم² وارتفاعه 9 سم. أوجد حجمه.","72 سم³","216","33"),
        ("هرم قاعدته مستطيل 6 × 8 سم وارتفاعه العمودي 12 سم. أوجد حجمه.","192 سم³","576","96"),
        ("مخروط نصف قطر قاعدته 4 سم وارتفاعه العمودي 9 سم. أوجد الحجم بدلالة π.","48π سم³","144π","24π"),
        ("زاوية القاعدة في مقطع محوري لمخروط قائم 45° وارتفاعه 6 سم. ما حجمه؟","72π سم³","216π","12π"),
        ("مخروط نصف قطر قاعدته 3 سم وارتفاعه العمودي 8 سم. أوجد الحجم بدلالة π.","24π سم³","72π","12π"),
        ("مخروط مائل نصف قطر قاعدته 4 سم والمسافة العمودية بين الرأس ومستوى القاعدة 9 سم. أوجد الحجم.","48π سم³","144π","12π"),
        ("زاوية رأس مقطع نصف المخروط 30°، والمولد 10 سم. ما حجمه؟","125√3π/3 سم³","250π/3","125π"),
        ("هرم قاعدته مستطيل 30 × 30 سم وارتفاعه العمودي 48 سم. أوجد حجمه.","14400 سم³","43200","7200"),
        ("هرم قاعدته مستطيل 40 × 30 سم وارتفاعه العمودي 45 سم. أوجد حجمه.","18000 سم³","54000","9000"),
        ("هرم قاعدته مستطيل 8 × 6 سم وارتفاعه العمودي 12 سم. أوجد حجمه.","192 سم³","576","96"),
        ("هرم قاعدته مستطيل 9 × 5 سم وارتفاعه العمودي 6 سم. أوجد حجمه.","90 سم³","270","45"),
        ("هرم قاعدته مستطيل 7 × 7 سم وارتفاعه العمودي 12 سم. أوجد حجمه.","196 سم³","588","98"),
        ("هرم قاعدته مستطيل 9 × 9 سم وارتفاعه العمودي 15 سم. أوجد حجمه.","405 سم³","1215","405/2"),
        ("هرم قاعدته مستطيل 12 × 8 سم وارتفاعه العمودي 9 سم. أوجد حجمه.","288 سم³","864","144"),
        ("هرم قاعدته خماسية منتظمة محيطها 25 سم ونصف قطرها الداخلي 4 سم وارتفاعه 9 سم. أوجد الحجم.","150 سم³","450","75"),
        ("مخروط نصف قطر قاعدته 4 سم وارتفاعه العمودي 5 سم. أوجد الحجم بدلالة π.","80/3π سم³","80π","40/3π"),
        ("مخروط قائم مولده 10 سم وزاوية رأس نصف المقطع 30°. أوجد الحجم.","125√3π/3 سم³","125π","250π"),
        ("مخروط مائل نصف قطر قاعدته 2 سم والمسافة العمودية بين الرأس ومستوى القاعدة 12 سم. أوجد الحجم.","16π سم³","48π","8π"),
        ("مخروط قائم نصف قطره 12 سم وطول مولده 13 سم. احسب حجمه بدلالة π.","240π سم³","624π","720π"),
        ("هرم مساحة قاعدته 1200 سم² وارتفاعه 30 سم. أوجد حجمه.","12000 سم³","36000","1230"),
        ("هرم قاعدته مثلث قائم ضلعاه 6 و8 مم وارتفاعه 9 مم. أوجد الحجم.","72 مم³","144","216"),
        ("هرم قاعدته سداسية منتظمة محيطها 36 سم ونصف قطرها الداخلي 3√3 سم وارتفاعه 8 سم. أوجد الحجم.","144√3 سم³","432√3","144"),
        ("هرم مساحة قاعدته 600 سم² وارتفاعه 8 سم. أوجد حجمه.","1600 سم³","4800","608"),
        ("هرم قاعدته مثلث قائم وتره 13 سم وأحد ضلعيه القائمين 5 سم وارتفاعه 6 سم. أوجد الحجم.","60 سم³","120","180"),
        ("هرم قاعدته مثلث قائم ضلعاه 6 و8 سم وحجمه 96 سم³. أوجد ارتفاعه.","12 سم","4","24"),
        ("مخروط قائم نصف قطره 5 سم وطول مولده 13 سم. احسب حجمه بدلالة π.","100π سم³","325/3π","300π"),
        ("مخروط مائل نصف قطر قاعدته 5 سم والمسافة العمودية بين الرأس ومستوى القاعدة 9 سم. أوجد الحجم.","75π سم³","225π","15π"),
        ("مخروط قائم r=6 سم وزاوية الرأس بين المحور والمولد 30°. أوجد الحجم.","72√3π سم³","72π","216√3π"),
        ("مخروط قائم مولده 8 م ويصنع مع القاعدة زاوية 45°. أوجد الحجم.","128√2π/3 م³","128π","64π"),
        ("مخروط مائل محيط قاعدته 12π سم وارتفاعه 15 سم. أوجد الحجم.","180π سم³","540π","60π"),
        ("مخروط مائل نصف قطر قاعدته 1 سم والمسافة العمودية بين الرأس ومستوى القاعدة 6 سم. أوجد الحجم.","2π سم³","6π","2π"),
        ("كأس مخروطية نصف قطرها 4 سم وارتفاعها 12 سم. كم تستوعب؟","64π سم³","192π","16π"),
        ("هرم قاعدته مستطيل 100 × 100 سم وارتفاعه العمودي 90 سم. أوجد حجمه.","300000 سم³","900000","150000"),
        ("بيت زراعي هرمي قاعدته خماسية منتظمة مساحتها 8 م² وارتفاعه 6 م. ما حجم الهواء؟","16 م³","48","8"),
        ("مخروطان ملتصقان عند قاعدة مشتركة نصف قطرها 3 سم وارتفاعاهما 4 و8 سم. ما الحجم؟","36π سم³","108π","12π"),
        ("مبنى منشور 12×10×6 م تعلوه قمة هرمية بالقاعدة نفسها وارتفاع 3 م. أوجد الحجم الكلي.","840 م³","1080","720"),
        ("أسطوانة r=4,h=9 سم يعلوها مخروط بنفس القاعدة h=6 سم. أوجد الحجم.","176π سم³","240π","144π"),
        ("غرفة 8×6×4 م وسقف هرمي بارتفاع 3 م. التدفئة تحتاج 50 وحدة حرارية لكل م³. ما القدرة المطلوبة؟","12000 وحدة","9600","14400"),
        ("مخروط: ما معامل تغير الحجم عند مضاعفة الارتفاع فقط؟","2","1","3"),
        ("مخروط: ما معامل تغير الحجم عند مضاعفة نصف القطر فقط؟","4","1","3"),
        ("مخروط: ما معامل تغير الحجم عند مضاعفة نصف القطر والارتفاع؟","8","1","3"),
        ("هرم مربع حجمه 192 سم³ وارتفاعه 9 سم. ما طول ضلع القاعدة؟","8 سم","64","4"),
        ("مخروط حجمه 100π سم³ وارتفاعه 12 سم. أوجد محيط قاعدته.","10π سم","5π","25π"),
        ("مخروط قائم مساحته الجانبية 65π سم² ومولده 13 سم. أوجد حجمه.","100π سم³","325π","125π"),
        ("هل الهرمان السابقان متساويا الحجم؟","نعم، 80 سم³","لا","نعم، 240 سم³"),
        ("ما معامل تغير الحجم إذا ضربت مساحة القاعدة والارتفاع كل منهما في 5؟","25","5","125"),
        ("هل يمكن أن يساوي حجم مخروط حجم منشور له نفس الارتفاع؟","أحيانا، إذا كانت مساحة قاعدة المخروط ثلاثة أمثال قاعدة المنشور","دائما","أبدا"),
        ("مخروط r=5,l=13. طالب استخدم 13 ارتفاعا، وآخر استخدم 12. من الصحيح؟","الثاني، V=100π","الأول، V=325π/3","كلاهما"),
        ("مخروط حجمه 450 سم³. ما حجم أسطوانة لها نفس القاعدة والارتفاع؟","1350","150","450"),
        ("مخروط قائم نصف قطره 3 سم وطول مولده 5 سم. احسب حجمه بدلالة π.","12π سم³","15π","36π"),
        ("خيمة هرمية قاعدتها 6×5 م وحجمها 80 م³. ما ارتفاعها؟","8 م","4","12"),
        ("قرص جرب 30 مرة: أحمر 7، أزرق 5، برتقالي 6، أخضر 12. ما الاحتمال التجريبي للبرتقالي؟","1/5","1/6","2/5"),
        ("بسط (x²−2x−8)/(x²+2x) حيث x≠0,−2.","(x−4)/x","(x+4)/x","x−4"),
        ("منشور مستطيل القاعدة أبعادها 12 و5 وارتفاعه 7. أوجد الحجم.","420","140","840"),
        ("منشور مثلث قائم القاعدة ضلعاه القائمان 10 و12 وارتفاعه 18. أوجد الحجم.","1080","360","2160"),
        ("منشور مستطيل القاعدة أبعادها 50 و80 وارتفاعه 100. أوجد الحجم.","400000","4581298449066667/34359738368","800000"),
        ("خزان أسطواني r=6,h=10 م تعلوه قمة مخروطية مولدها 10 م وقاع مخروطي مولده 8 م. ما المساحة الخارجية؟","228π م²","120π","300π"),
        ("مستطيل 12×6 سم أزيلت منه دائرة قطرها 6 سم. أوجد المساحة.","72−9π سم²","72−36π","9π"),
        ("سداسي منتظم داخل دائرة نصف قطرها 6 سم. أوجد مساحة المنطقة بينهما.","36π−54√3 سم²","36π−36√3","54√3"),
        ("مثلث متساوي الأضلاع نصف قطر دائرته الداخلية 2 سم. أوجد المساحة بين المثلث والدائرة.","12√3−4π سم²","12−4π","4π"),
        ("مثلث متساوي الأضلاع نصف قطر دائرته الخارجية 4 مم. ما مساحة الجزء من الدائرة خارج المثلث؟","16π−12√3 مم²","16π−16√3","12√3"),
        ("هرم قاعدته مستطيل 5 × 6 سم وارتفاعه العمودي 12 سم. أوجد حجمه.","120 سم³","360","60"),
        ("مخروط نصف قطر قاعدته 2 سم وارتفاعه العمودي 6 سم. أوجد الحجم بدلالة π.","8π سم³","24π","4π"),
        ("هرم قاعدته مستطيل 4 × 4 سم وارتفاعه العمودي 9 سم. أوجد حجمه.","48 سم³","144","24"),
        ("هرم قاعدته مستطيل 200 × 200 سم وارتفاعه العمودي 150 سم. أوجد حجمه.","2000000 سم³","6000000","1000000"),
        ("هرم مربع قاعدته 6 سم وارتفاعه العمودي 4 سم. ما حجمه؟","48 سم³","144","24"),
        ("صاروخ أسطواني r=3,h=8 سم ورأس مخروطي h=4 سم. أوجد حجمه.","84π سم³","108π","72π"),
        ("مخروط نصف قطر قاعدته 6 سم وارتفاعه العمودي 9 سم. أوجد الحجم بدلالة π.","108π سم³","324π","54π"),
        ("هرم قاعدته مستطيل 5 × 8 سم وارتفاعه العمودي 6 سم. أوجد حجمه.","80 سم³","240","40"),
        ("مخروط حجمه 36π وارتفاعه 12. ما نصف قطره؟","3","9","6")
    ];
    private static int G11PCVIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11PCVBank.Length;
    private static int G11PCVRot(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11PCVPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        var z=G11PCVBank[G11PCVIndex(p)];int r=G11PCVRot(p);var v=new[]{z.Answer,z.D1,z.D2};
        return $"اختر الإجابة الصحيحة: {z.Expr}؛ 1: {v[(3-r)%3]}؛ 2: {v[(4-r)%3]}؛ 3: {v[(5-r)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11PCVSolve(string f,IReadOnlyDictionary<string,int> p)=>(G11PCVRot(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11PCVVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var z=G11RtSlots(raw);int r=G11PCVRot(p);
        if(z.Length!=1)return false;
        for(int i=1;i<=3;i++)if(UaeG10TrigScalar.Matches(i,1,z[0]))return (i-1+3-r)%3==0;
        return false;
    }

    private const string G11SphereMeasure="uae.g11.unified.u12.l06.source_measurement";
    private const string G11SphereChoice="uae.g11.unified.u12.l06.sphere_context_choice";
    private static bool G11SphereSupports(string? f)=>f is G11SphereMeasure or G11SphereChoice;
    private static readonly (string Q,string A,string D1,string D2)[] G11SphereBank=[
        ("بالون كروي حجمه 288π م³. أوجد محيط دائرته الكبرى بدلالة π.","12π م","6π م","24π م"),
        ("زاد محيط بالون كروي من 12π سم إلى 16π سم. احسب الحجم المضاف بدلالة π.","1184π/3 سم³","296π سم³","2048π/3 سم³"),
        ("كرة تدريب محيط دائرتها الكبرى 24 سم. احسب مساحة سطحها لأقرب عُشر. ","183.3 سم²","24.0 سم²","576.0 سم²"),
        ("نموذج بالون قطره بعد النفخ 8 سم، ومساحة سطحه بعد النفخ ضعف مساحته قبله. احسب المساحة قبل النفخ بدلالة π.","32π سم²","64π سم²","16π سم²"),
        ("قبة نصف كروية مساحتها المنحنية 72π م². احسب حجمها.","144π م³","288π م³","216π م³"),
        ("كرة عرض قطرها 4.5 م وحجمها ثلاثة أمثال حجم نموذج أصغر. احسب قطر النموذج الأصغر لأقرب عُشر.","3.1 م","1.5 م","2.6 م"),
        ("أسطوانة مغلقة من الأسفل نصف قطرها 3 سم وارتفاعها 7 سم، تعلوها قبة نصف كروية بالقاعدة نفسها. احسب المساحة الخارجية والحجم بدلالة π.","69π سم²؛ 81π سم³","78π سم²؛ 81π سم³","69π سم²؛ 99π سم³"),
        ("صندوق مصمت قاعدته مربعة 12×12 سم وارتفاعه 15 سم، حُفر فيه تجويف نصف كروي نصف قطره 5 سم من الوجه العلوي. أوجد المساحة الكلية الظاهرة والحجم المتبقي.","1008+25π سم²؛ 2160−250π/3 سم³","1008−25π سم²؛ 2160−250π/3 سم³","1008+50π سم²؛ 2160−500π/3 سم³"),
        ("مجسم من مخروط قائم نصف قطره 5 سم وارتفاعه 12 سم، ونصف كرة بالقاعدة المشتركة. ما المساحة الخارجية والحجم؟","115π سم²؛ 550π/3 سم³","140π سم²؛ 550π/3 سم³","115π سم²؛ 800π/3 سم³"),
        ("مجسم مساحته الخارجية 115π سم² وحجمه 550π/3 سم³. إذا صنعنا نسخة بأبعاد خطية تساوي نصف الأصل، فما المساحة والحجم؟","115π/4 سم²؛ 275π/12 سم³","115π/2 سم²؛ 275π/3 سم³","115π/8 سم²؛ 275π/6 سم³"),
        ("بالون كروي حجمه 900 سم³ يرفع كتلة 6 غ. بافتراض ثبات كتلة الرفع لكل وحدة حجم، ما حجم بالون يرفع 30 كغ؟","4500000 سم³ = 4.5 م³","4500 سم³","450000 سم³"),
        ("في كرة مركزها O، A وB طرفا قطر، وC وD نقطتان أخريان على السطح، والمستقيم ℓ يمسها عند A، والمستوى المار بـ O يرسم دائرة Γ. سمّ وتراً لا يمر بالمركز.","CD","OA","ℓ"),
        ("في كرة مركزها O، A وB طرفا قطر، وC وD نقطتان أخريان على السطح، والمستقيم ℓ يمسها عند A، والمستوى المار بـ O يرسم دائرة Γ. سمّ نصف قطر.","OA","CD","AB"),
        ("في كرة مركزها O، A وB طرفا قطر، وC وD نقطتان أخريان على السطح، والمستقيم ℓ يمسها عند A، والمستوى المار بـ O يرسم دائرة Γ. سمّ قطراً.","AB","CD","OA"),
        ("في كرة مركزها O، A وB طرفا قطر، وC وD نقطتان أخريان على السطح، والمستقيم ℓ يمسها عند A، والمستوى المار بـ O يرسم دائرة Γ. سمّ خطاً مماساً للكرة.","ℓ","OA","CD"),
        ("في كرة مركزها O، A وB طرفا قطر، وC وD نقطتان أخريان على السطح، والمستقيم ℓ يمسها عند A، والمستوى المار بـ O يرسم دائرة Γ. سمّ الدائرة الكبرى.","Γ","CD","ℓ"),
        ("قارن حجم كرة نصف قطرها 3 م بأسطوانة نصف قطرها 2 م وارتفاعها 8 م.","الكرة؛ 36π > 32π","الأسطوانة؛ 32π > 36π","الحجمان متساويان"),
        ("كرة نصف قطرها R. ما نصف قطر القرص القاطع عند ارتفاع x عن المركز، حيث |x|≤R؟","√(R²−x²)","R−x","√(R²+x²)"),
        ("مقطع كرة نصف قطرها R عند ارتفاع x عن المركز، حيث |x|≤R، له نصف قطر √(R²−x²). ما الحجم التقريبي لشريحة رقيقة سمكها Δx؟","π(R²−x²)Δx","πR²Δx","πx²Δx"),
        ("أسطوانة نصف قطرها R وارتفاعها 2R أزيل منها مخروطان قاعدتاهما قاعدتا الأسطوانة ورأساهما عند مركزها. ما مساحة مقطع المادة المتبقية عند ارتفاع x عن المركز حيث |x|≤R؟","π(R²−x²)","π(R²+x²)","π(R−x)²"),
        ("اشتق حجم الكرة من أسطوانة ارتفاعها 2R ناقص مخروطين ارتفاع كل منهما R.","4πR³/3","2πR³/3","2πR³"),
        ("إذا ضرب نصف قطر كرة في 3، فما عامل تغير مساحة السطح والحجم؟","9؛ 27","3؛ 9","27؛ 9"),
        ("إذا قسم نصف قطر كرة على 4، فما عامل تغير مساحة السطح والحجم؟","1/16؛ 1/64","1/4؛ 1/16","1/64؛ 1/16"),
        ("مكعب طول ضلعه 8 سم داخل كرة تمس رؤوسه الثمانية. أوجد حجم الكرة بدلالة π.","256√3π سم³","64√3π سم³","256π سم³"),
        ("هل يمكن إنشاء مخروط نصف قطره R وحجمه يساوي حجم كرة نصف قطرها R؟ برر.","نعم، بارتفاع 4R.","لا يمكن","نعم، بارتفاع 2R"),
        ("قارن حجم كرة نصف قطرها R بحجم أسطوانة نصف قطرها R وارتفاعها 2R.","2:3","1:3","3:2"),
        ("مساحة دائرة كبرى لكرة 48 م². أوجد مساحة سطح الكرة.","192 م²","96 م²","2304 م²"),
        ("ما الأجسام المكونة لغلاف نقاط الفراغ على بعد ثابت موجب من قطعة مستقيمة طولها موجب؟","أسطوانة ونصفا كرة","أسطوانة ومخروطان","كرة واحدة"),
        ("في غلاف نقاط الفراغ على بعد 6 وحدات من قطعة مستقيمة طولها 20، ما نصف قطر وقطر كل نصف كرة عند الطرفين؟","6؛ 12","12؛ 24","3؛ 6"),
        ("في غلاف نقاط الفراغ على بعد 6 وحدات من قطعة مستقيمة طولها 20، ما قطر الجزء الأسطواني وطوله؟","12؛ 20","6؛ 20","12؛ 32"),
        ("ما شكل تقاطع السطحين الكرويين المتطابقين المتداخلين؟","دائرة","كرة","خط مستقيم"),
        ("صف محل نقاط سطحين كرويين متطابقين r=10 والمسافة بين مركزيهما 12.","دائرة نصف قطرها 8 في المستوى المنصف العمودي","دائرة نصف قطرها 10","كرة نصف قطرها 8"),
        ("انطلقت جسيمات ضوئية من نقطة على ارتفاع 300 م وسلك كل جسيم مسافة 80 م في اتجاه مختلف. صف محل نهاياتها في النموذج الهندسي.","سطح كرة نصف قطرها 80 م ومركزها نقطة الانطلاق.","قرص نصف قطره 80 م","أسطوانة ارتفاعها 80 م"),
        ("كرة نصف قطرها 9 سم. أوجد المساحة والحجم بدلالة π.","324π سم²؛ 972π سم³","81π سم²؛ 972π سم³","324π سم²؛ 243π سم³"),
        ("نموذج كروي نصف قطره 6000 كم. أوجد المساحة والحجم بدلالة π.","144000000π كم²؛ 288000000000π كم³","36000000π كم²؛ 288000000000π كم³","144000000π كم²؛ 864000000000π كم³"),
        ("صهرت كرتان مصمتتان نصفا قطريهما 2 و6 سم في كرة واحدة دون فقد مادة. أوجد نصف قطرها لأقرب عُشر.","6.1 سم","8.0 سم","4.0 سم"),
        ("تضاعف نصف قطر نموذج كروي. كم مرة تصبح مساحته وحجمه؟","4؛ 8","2؛ 4","8؛ 4")
    ];
    private static int G11SphereIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11SphereBank.Length;
    private static int G11SphereRotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static (int K,int G,double X,double R) G11SphereData(IReadOnlyDictionary<string,int> p)
    {
        int k=p["m"]%4,g=(p["t"]+p["m"])%6;
        double x=p["a"]+p["b"]/10.0;
        double r=g switch{0=>x,1=>x/2,2=>x/2,3=>Math.Sqrt(x),4=>x/(2*Math.PI),_=>Math.Sqrt(x/Math.PI)};
        return(k,g,x,r);
    }
    private static string G11SpherePrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(f==G11SphereChoice){var q=G11SphereBank[G11SphereIndex(p)];int z=G11SphereRotation(p);var v=new[]{q.A,q.D1,q.D2};return $"اختر الإجابة: {q.Q}؛ 1: {v[(3-z)%3]}؛ 2: {v[(4-z)%3]}؛ 3: {v[(5-z)%3]}. أدخل رقم الاختيار.";}
        var(k,g,x,r)=G11SphereData(p);string v0=x.ToString("0.0",CultureInfo.InvariantCulture);
        string solid=k is 0 or 2?"كرة":"نصف كرة مغلق";
        string given=g switch{0=>$"نصف القطر {v0} سم",1=>$"القطر {v0} سم",2=>$"محيط الدائرة الكبرى {v0}π سم",3=>$"مساحة الدائرة الكبرى {v0}π سم²",4=>$"محيط الدائرة الكبرى {v0} سم",_=>$"مساحة الدائرة الكبرى {v0} سم²"};
        string target=k<2?"مساحة السطح الكلية بالسم²":"الحجم بالسم³";
        return $"{solid}، {given}. احسب {target} لأقرب جزء من عشرة. أدخل العدد دون الوحدة.";
    }
    private static int G11SphereTenths(IReadOnlyDictionary<string,int> p)
    {
        var(k,g,x,r)=G11SphereData(p);
        double value=k switch{0=>4*Math.PI*r*r,1=>3*Math.PI*r*r,2=>4*Math.PI*r*r*r/3,_=>2*Math.PI*r*r*r/3};
        return (int)Math.Round(value*10,MidpointRounding.AwayFromZero);
    }
    private static string G11SphereSolve(string f,IReadOnlyDictionary<string,int> p)=>f==G11SphereChoice?(G11SphereRotation(p)+1).ToString(CultureInfo.InvariantCulture):(G11SphereTenths(p)/10m).ToString("0.0",CultureInfo.InvariantCulture);
    private static bool G11SphereVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var z=G11RtSlots(raw);if(z.Length!=1)return false;
        if(f==G11SphereChoice)return UaeG10TrigScalar.Matches(G11SphereRotation(p)+1,1,z[0]);
        // Exact comparison against the requested rounded tenth, not an arbitrary floating tolerance.
        return UaeG10TrigScalar.Matches(G11SphereTenths(p),10,z[0]);
    }

    private const string G11SphericalChoice="uae.g11.unified.u12.l07.spherical_incidence_choice";
    private const string G11SphericalArc="uae.g11.unified.u12.l07.spherical_arc_pair";
    private static bool G11SphericalSupports(string? f)=>f is G11SphericalChoice or G11SphericalArc;
    private static readonly (string Q,string A,string D1,string D2)[] G11SphericalBank=[
        ("على سطح كرة، الدوائر الكبرى u وv وw متعامدة مثنى مثنى؛ A تقاطع u وv، وB تقاطع u وw، وN تقاطع v وw. تقع M داخل القوس الأقصر AB، والنقطة A′ مقابلة لـ A قطبياً. سمّ مستقيمين كرويين يمران بـ A.","u وv","u وw","v وw"),
        ("على سطح كرة، الدوائر الكبرى u وv وw متعامدة مثنى مثنى؛ A تقاطع u وv، وB تقاطع u وw، وN تقاطع v وw. تقع M داخل القوس الأقصر AB، والنقطة A′ مقابلة لـ A قطبياً. أي قطعة كروية قصيرة تحتوي M في داخلها؟","AB","AN","BN"),
        ("على سطح كرة، الدوائر الكبرى u وv وw متعامدة مثنى مثنى؛ A تقاطع u وv، وB تقاطع u وw، وN تقاطع v وw. تقع M داخل القوس الأقصر AB، والنقطة A′ مقابلة لـ A قطبياً. اختر مثلثاً كروياً غير منحل، أضلاعه أقواس صغرى.","ABN","AMB","AA′B"),
        ("على سطح كرة، الدوائر الكبرى u وv وw متعامدة مثنى مثنى؛ A تقاطع u وv، وB تقاطع u وw، وN تقاطع v وw. تقع M داخل القوس الأقصر AB، والنقطة A′ مقابلة لـ A قطبياً. سمّ مستقيمين كرويين يمران بـ B.","u وw","u وv","v وw"),
        ("على سطح كرة، الدوائر الكبرى g وh وk متعامدة مثنى مثنى؛ D تقاطع g وh، وE تقاطع g وk، وF تقاطع h وk. تقع J داخل القوس الأقصر DE، والنقطة D′ مقابلة لـ D قطبياً. أي قطعة كروية قصيرة تحتوي J في داخلها؟","DE","DF","EF"),
        ("على سطح كرة، الدوائر الكبرى g وh وk متعامدة مثنى مثنى؛ D تقاطع g وh، وE تقاطع g وk، وF تقاطع h وk. تقع J داخل القوس الأقصر DE، والنقطة D′ مقابلة لـ D قطبياً. اختر مثلثاً كروياً غير منحل، أضلاعه أقواس صغرى.","DEF","DJE","DD′E"),
        ("كرة نصف قطرها 10 سم، مستوى شريط زخرفي دائري يبعد 3 سم عن مركزها. هل دائرة التقاطع مستقيم في الهندسة الكروية؟","لا، دائرة صغرى","نعم، دائرة كبرى","التقاطع نقطة واحدة"),
        ("كرة نصف قطرها 10 سم، مستوى حلقة أخرى يبعد 0 سم عن مركزها. هل دائرة التقاطع مستقيم في الهندسة الكروية؟","نعم، دائرة كبرى","لا، دائرة صغرى","التقاطع نقطة واحدة"),
        ("هل تمر دائرة كبرى واحدة فقط عبر أي نقطتين مختلفتين على سطح كرة؟","ليس دائماً؛ واحدة للنقطتين غير المتقابلتين قطبياً، وعدد لا نهائي للنقطتين المتقابلتين.","دائرة واحدة في كل الحالات","لا توجد دائرة كبرى بين أي نقطتين"),
        ("هل يوجد مستقيم كروي يوازي دائرة كبرى معطاة ويمر بنقطة خارجها؟","لا؛ كل دائرتين كبريين مختلفتين تتقاطعان عند نقطتين متقابلتين قطبياً.","يوجد واحد فقط","يوجد عدد لا نهائي من المستقيمات الموازية"),
        ("أي مسار على سطح الكرة هو الأقصر بين نقطتين مختلفتين غير متقابلتين قطبياً؟","القوس الأصغر على الدائرة الكبرى المارة بهما.","الوتر المستقيم داخل الكرة","القوس على أي دائرة صغرى"),
        ("هل توجد قطعة كروية أقصر وحيدة بين نقطتين متقابلتين قطبياً؟","لا؛ أنصاف دوائر كبرى عديدة لها الطول πR نفسه.","نعم، وتر واحد داخل الكرة","لا توجد أي قطعة كروية"),
        ("على سطح كرة، الدوائر الكبرى g وh وk متعامدة مثنى مثنى؛ D تقاطع g وh، وE تقاطع g وk، وF تقاطع h وk. تقع J داخل القوس الأقصر DE، والنقطة D′ مقابلة لـ D قطبياً. سمّ مستقيمين كرويين يمران بـ D.","g وh","g وk","h وk"),
        ("على سطح كرة، الدوائر الكبرى g وh وk متعامدة مثنى مثنى؛ D تقاطع g وh، وE تقاطع g وk، وF تقاطع h وk. تقع J داخل القوس الأقصر DE، والنقطة D′ مقابلة لـ D قطبياً. أي قطعة كروية قصيرة تحتوي J في داخلها؟","DE","DF","EF"),
        ("على سطح كرة، الدوائر الكبرى g وh وk متعامدة مثنى مثنى؛ D تقاطع g وh، وE تقاطع g وk، وF تقاطع h وk. تقع J داخل القوس الأقصر DE، والنقطة D′ مقابلة لـ D قطبياً. اختر مثلثاً كروياً غير منحل، أضلاعه أقواس صغرى.","DEF","DJE","DD′E"),
        ("على سطح كرة، الدوائر الكبرى g وh وk متعامدة مثنى مثنى؛ D تقاطع g وh، وE تقاطع g وk، وF تقاطع h وk. تقع J داخل القوس الأقصر DE، والنقطة D′ مقابلة لـ D قطبياً. اختر قطعتين كرويتين على الدائرة الكبرى نفسها.","DJ وJE","DF وFE","DE وEF"),
        ("كرة نصف قطرها 12 سم، مستوى الخط المرسوم على نموذج كرة يبعد 4 سم عن مركزها. هل دائرة التقاطع مستقيم في الهندسة الكروية؟","لا، دائرة صغرى","نعم، دائرة كبرى","التقاطع نقطة واحدة"),
        ("كرة نصف قطرها 12 سم، مستوى خط ثان يبعد 0 سم عن مركزها. هل دائرة التقاطع مستقيم في الهندسة الكروية؟","نعم، دائرة كبرى","لا، دائرة صغرى","التقاطع نقطة واحدة"),
        ("هل تصلح مسلمة المسطرة الإقليدية، بمعنى إحداثي خطي واحد يحفظ المسافة مع جميع الأعداد الحقيقية، لدائرة كبرى كاملة؟","لا؛ الدائرة الكبرى مغلقة ومحيطها محدود. يمكن استعمال إحداثي على قوس مختار فقط.","نعم؛ المحيط غير محدود","نعم؛ لأن وتر الكرة خط على السطح"),
        ("كم نقطة تقاطع للدائرتين الكبريين المتعامدتين؟","2، نقطتان متقابلتان قطبياً.","1","4"),
        ("على سطح كرة، الدوائر الكبرى a وb وc متعامدة مثنى مثنى؛ P تقاطع a وb، وQ تقاطع a وc، وR تقاطع b وc. تقع T داخل القوس الأقصر PQ، والنقطة P′ مقابلة لـ P قطبياً. سمّ مستقيمين كرويين يمران بـ Q.","a وc","a وb","b وc"),
        ("على سطح كرة، الدوائر الكبرى a وb وc متعامدة مثنى مثنى؛ P تقاطع a وb، وQ تقاطع a وc، وR تقاطع b وc. تقع T داخل القوس الأقصر PQ، والنقطة P′ مقابلة لـ P قطبياً. أي قطعة كروية قصيرة تحتوي T في داخلها؟","PQ","PR","QR"),
        ("على سطح كرة، الدوائر الكبرى a وb وc متعامدة مثنى مثنى؛ P تقاطع a وb، وQ تقاطع a وc، وR تقاطع b وc. تقع T داخل القوس الأقصر PQ، والنقطة P′ مقابلة لـ P قطبياً. اختر مثلثاً كروياً غير منحل، أضلاعه أقواس صغرى.","PQR","PTQ","PP′Q"),
        ("على سطح كرة، الدوائر الكبرى x وy وz متعامدة مثنى مثنى؛ K تقاطع x وy، وL تقاطع x وz، وZ تقاطع y وz. تقع U داخل القوس الأقصر KL، والنقطة K′ مقابلة لـ K قطبياً. سمّ مستقيمين كرويين يمران بـ L.","x وz","x وy","y وz"),
        ("على سطح كرة، الدوائر الكبرى x وy وz متعامدة مثنى مثنى؛ K تقاطع x وy، وL تقاطع x وz، وZ تقاطع y وz. تقع U داخل القوس الأقصر KL، والنقطة K′ مقابلة لـ K قطبياً. أي قطعة كروية قصيرة تحتوي U في داخلها؟","KL","KZ","LZ"),
        ("على سطح كرة، الدوائر الكبرى x وy وz متعامدة مثنى مثنى؛ K تقاطع x وy، وL تقاطع x وz، وZ تقاطع y وz. تقع U داخل القوس الأقصر KL، والنقطة K′ مقابلة لـ K قطبياً. اختر مثلثاً كروياً غير منحل، أضلاعه أقواس صغرى.","KLZ","KUL","KK′L"),
        ("كرة نصف قطرها 15 سم، مستوى حلقة تمتد من قطب إلى القطب المقابل يبعد 0 سم عن مركزها. هل دائرة التقاطع مستقيم في الهندسة الكروية؟","نعم، دائرة كبرى","لا، دائرة صغرى","التقاطع نقطة واحدة"),
        ("كرة نصف قطرها 15 سم، مستوى حزام أفقي على قبة كروية يبعد 6 سم عن مركزها. هل دائرة التقاطع مستقيم في الهندسة الكروية؟","لا، دائرة صغرى","نعم، دائرة كبرى","التقاطع نقطة واحدة"),
        ("في نموذج الأرض الكروي، هل خط الطول وحده دائرة كبرى كاملة؟ وما الذي يكملها؟","خط الطول نصف دائرة كبرى؛ خط الطول المقابل الذي يبعد 180° يكمل الدائرة.","كل خط طول دائرة صغرى","خط الطول وخط الاستواء يكملان دائرة واحدة"),
        ("أي دائرة من دوائر العرض دائرة كبرى؟","خط الاستواء فقط.","كل دوائر العرض","لا واحدة منها"),
        ("هل يستمر المستقيم الكروي بلا نهاية كما في المستوى الإقليدي؟","يمكن السير عليه في الاتجاهين، لكنه دائرة مغلقة طولها 2πR وتعود إلى البداية.","لا يمكن السير في اتجاهين","هو خط لا يعود إلى البداية"),
        ("دائرتان كبريان متعامدتان. كم زاوية قائمة تتكون محلياً عند كل نقطة تقاطع؟","أربع زوايا عند كل تقاطع؛ ثمانٍ عند التقاطعين معاً.","زاويتان عند كل تقاطع","أربع زوايا في التقاطعين معاً"),
        ("هل يجب أن تكون واحدة من ثلاث نقاط على دائرة كبرى بين النقطتين الأخريين على أقصر قوس؟","لا؛ نقاط بزوايا 0° و120° و240° مثال مضاد.","نعم في جميع الحالات","نعم إذا كانت النقاط موزعة بالتساوي"),
        ("إذا كانت M منتصف القوس الأقصر AB حيث A وB غير متقابلتين قطبياً، فهل AM وMB متطابقان؟","نعم، طولاهما القوسيان متساويان.","لا لأن السطح منحني","فقط إذا كان A وB متقابلتين قطبياً"),
        ("في نموذج أرض كروي نصف قطره 6400 كم، نقطتان على خط طول 40°E وعرضيهما 28°N و43°N. أوجد المسافة الأقصر على السطح لأقرب عُشر.","1675.5 كم","6400.0 كم","15.0 كم"),
        ("نقطتان على دائرة العرض 35°N لكن بطولين مختلفين. هل يكفي ضرب فرق الطول بالراديان في R لإيجاد المسافة الأقصر؟","لا؛ دائرة العرض غير الاستواء ليست دائرة كبرى. طول القوس على الموازي يستعمل R cos35°، والمسار الأقصر يتبع دائرة كبرى.","نعم لأي دائرة عرض","لا يمكن قياس أي مسافة بينهما"),
        ("ثبتت نقطة P على كرة، وحددت مسافة سطحية d حيث 0<d<πR. كم نقطة تبعد d عن P؟","عدد لا نهائي؛ دائرة من النقاط على سطح الكرة.","نقطة واحدة","نقطتان فقط"),
        ("ما تخمينك لمجموع زوايا مثلث كروي غير منحل ذي أضلاع أقواس صغرى؟","أكبر من 180°، بخلاف المثلث الإقليدي.","يساوي 180° دائماً","أقل من 180° دائماً"),
        ("هل يوجد مستطيل كروي غير منحل بأربعة أضلاع من الأقواس الصغرى وأربع زوايا قائمة؟","لا؛ مجموع زوايا رباعي كروي موجب المساحة أكبر من 360°.","نعم دائماً","نعم إذا كانت كل الأضلاع متساوية"),
        ("قارن مجموع زوايا مثلث جيوديسي في سطح كروي موجب الانحناء، ومستوى إقليدي، وسطح زائد ثابت سالب الانحناء.","الكروي >180°؛ الإقليدي =180°؛ الزائد <180°.","الكروي =180°؛ الإقليدي >180°؛ الزائد <180°","الكروي <180°؛ الإقليدي =180°؛ الزائد >180°"),
        ("هل الهندسة الكروية مجموعة جزئية من الهندسة الإقليدية بمعنى أن مسلمات الخطوط كلها تبقى صحيحة؟","لا؛ يمكن تمثيل الكرة داخل فراغ إقليدي، لكن خطوطها الداخلية هي دوائر كبرى وتخالف مسلمة التوازي.","نعم، كل المسلمات نفسها","لا، لأنه لا يمكن رسم كرة في فراغ إقليدي"),
        ("مستويان يبعد كل منهما 3 سم عن مركز كرة نصف قطرها 5 سم. ما العلاقة بين دائرتي المقطع؟ وهل هما مستقيمان كرويان؟","دائرتان متطابقتان، نصف قطر كل منهما 4 سم؛ ليستا دائرتين كبريين.","دائرتان كبريان نصف قطرهما 5","دائرتان مختلفتا نصف القطر"),
        ("أي عبارة خاطئة عن الدوائر الكبرى؟","الدائرة الكبرى لا تعود أبداً إلى نقطة البداية.","دائرتان كبريان مختلفتان تتقاطعان في نقطتين","القوس الأصغر يحقق المسافة السطحية الأقصر"),
        ("على سطح كرة، الدوائر الكبرى x وy وz متعامدة مثنى مثنى؛ K تقاطع x وy، وL تقاطع x وz، وZ تقاطع y وz. تقع U داخل القوس الأقصر KL، والنقطة K′ مقابلة لـ K قطبياً. سمّ مستقيمين كرويين يمران بـ Z.","y وz","x وy","x وz"),
        ("مواقع افتراضية: A عند 35°20′N,70°15′W؛ B عند 25°30′S,110°E؛ C عند 50°N,15°E. حدد نصفي الكرة لكل موقع.","A شمالي غربي؛ B جنوبي شرقي؛ C شمالي شرقي.","A شمالي شرقي؛ B جنوبي غربي؛ C شمالي غربي","A جنوبي غربي؛ B شمالي شرقي؛ C جنوبي شرقي"),
        ("نموذج أرض كروي نصف قطره 6400 كم. احسب محيط دائرة كبرى لأقرب كيلومتر.","40212 كم","20106 كم","12800 كم"),
        ("في نموذج R=6400 كم، قدّر المسافة بين خطي عرض يفصل بينهما 1° على خط طول واحد لأقرب عُشر.","111.7 كم","55.9 كم","223.4 كم"),
        ("مواقع افتراضية F(2°S,50°W)، G(15°N,100°E)، H(40°S,170°E). حدد نصفي الكرة.","F جنوبي غربي؛ G شمالي شرقي؛ H جنوبي شرقي.","F شمالي غربي؛ G جنوبي شرقي؛ H شمالي شرقي","F جنوبي شرقي؛ G شمالي غربي؛ H جنوبي غربي"),
        ("على موازي عرض 30° في نموذج R=6400 كم، ما طول قوس الموازي لكل درجة طول لأقرب عُشر؟ وما طول قوسه بين خطي طول يفصل بينهما 20°؟","96.7 كم؛ 1934.7 كم","111.7 كم؛ 2234.0 كم","48.4 كم؛ 967.4 كم"),
        ("على سطح كرة، الدوائر الكبرى a وb وc متعامدة مثنى مثنى؛ P تقاطع a وb، وQ تقاطع a وc، وR تقاطع b وc. تقع T داخل القوس الأقصر PQ، والنقطة P′ مقابلة لـ P قطبياً. سمّ مستقيمين كرويين يمران بـ P.","a وb","a وc","b وc"),
        ("على سطح كرة، الدوائر الكبرى a وb وc متعامدة مثنى مثنى؛ P تقاطع a وb، وQ تقاطع a وc، وR تقاطع b وc. تقع T داخل القوس الأقصر PQ، والنقطة P′ مقابلة لـ P قطبياً. أي قطعة كروية قصيرة تحتوي T في داخلها؟","PQ","PR","QR"),
        ("على سطح كرة، الدوائر الكبرى g وh وk متعامدة مثنى مثنى؛ D تقاطع g وh، وE تقاطع g وk، وF تقاطع h وk. تقع J داخل القوس الأقصر DE، والنقطة D′ مقابلة لـ D قطبياً. سمّ مستقيمين كرويين يمران بـ E.","g وk","g وh","h وk"),
        ("على سطح كرة، الدوائر الكبرى a وb وc متعامدة مثنى مثنى؛ P تقاطع a وb، وQ تقاطع a وc، وR تقاطع b وc. تقع T داخل القوس الأقصر PQ، والنقطة P′ مقابلة لـ P قطبياً. أي قطعة كروية قصيرة تحتوي T في داخلها؟","PQ","PR","QR"),
        ("على سطح كرة، الدوائر الكبرى g وh وk متعامدة مثنى مثنى؛ D تقاطع g وh، وE تقاطع g وk، وF تقاطع h وk. تقع J داخل القوس الأقصر DE، والنقطة D′ مقابلة لـ D قطبياً. اختر مثلثاً كروياً غير منحل، أضلاعه أقواس صغرى.","DEF","DJE","DD′E"),
        ("على سطح كرة، الدوائر الكبرى x وy وz متعامدة مثنى مثنى؛ K تقاطع x وy، وL تقاطع x وz، وZ تقاطع y وz. تقع U داخل القوس الأقصر KL، والنقطة K′ مقابلة لـ K قطبياً. سمّ مستقيمين كرويين يمران بـ Z.","y وz","x وy","x وz"),
        ("على سطح كرة، الدوائر الكبرى x وy وz متعامدة مثنى مثنى؛ K تقاطع x وy، وL تقاطع x وz، وZ تقاطع y وz. تقع U داخل القوس الأقصر KL، والنقطة K′ مقابلة لـ K قطبياً. أي قطعة كروية قصيرة تحتوي U في داخلها؟","KL","KZ","LZ"),
        ("على سطح كرة، الدوائر الكبرى x وy وz متعامدة مثنى مثنى؛ K تقاطع x وy، وL تقاطع x وz، وZ تقاطع y وz. تقع U داخل القوس الأقصر KL، والنقطة K′ مقابلة لـ K قطبياً. اختر مثلثاً كروياً غير منحل، أضلاعه أقواس صغرى.","KLZ","KUL","KK′L"),
        ("كرة نصف قطرها 9 سم، مستوى مسار مرسوم على كرة يبعد 2 سم عن مركزها. هل دائرة التقاطع مستقيم في الهندسة الكروية؟","لا، دائرة صغرى","نعم، دائرة كبرى","التقاطع نقطة واحدة"),
        ("على سطح كرة، الدوائر الكبرى x وy وz متعامدة مثنى مثنى؛ K تقاطع x وy، وL تقاطع x وz، وZ تقاطع y وz. تقع U داخل القوس الأقصر KL، والنقطة K′ مقابلة لـ K قطبياً. سمّ مستقيمين كرويين يمران بـ K.","x وy","x وz","y وz"),
        ("على سطح كرة، الدوائر الكبرى a وb وc متعامدة مثنى مثنى؛ P تقاطع a وb، وQ تقاطع a وc، وR تقاطع b وc. تقع T داخل القوس الأقصر PQ، والنقطة P′ مقابلة لـ P قطبياً. أي قطعة كروية قصيرة تحتوي T في داخلها؟","PQ","PR","QR"),
        ("على سطح كرة، الدوائر الكبرى a وb وc متعامدة مثنى مثنى؛ P تقاطع a وb، وQ تقاطع a وc، وR تقاطع b وc. تقع T داخل القوس الأقصر PQ، والنقطة P′ مقابلة لـ P قطبياً. اختر مثلثاً كروياً غير منحل، أضلاعه أقواس صغرى.","PQR","PTQ","PP′Q"),
        ("على سطح كرة، الدوائر الكبرى g وh وk متعامدة مثنى مثنى؛ D تقاطع g وh، وE تقاطع g وk، وF تقاطع h وk. تقع J داخل القوس الأقصر DE، والنقطة D′ مقابلة لـ D قطبياً. سمّ مستقيمين كرويين يمران بـ F.","h وk","g وh","g وk"),
        ("على سطح كرة، الدوائر الكبرى g وh وk متعامدة مثنى مثنى؛ D تقاطع g وh، وE تقاطع g وk، وF تقاطع h وk. تقع J داخل القوس الأقصر DE، والنقطة D′ مقابلة لـ D قطبياً. أي قطعة كروية قصيرة تحتوي J في داخلها؟","DE","DF","EF"),
        ("كرة نصف قطرها 11 سم، مستوى حلقة تمر بمركز الكرة يبعد 0 سم عن مركزها. هل دائرة التقاطع مستقيم في الهندسة الكروية؟","نعم، دائرة كبرى","لا، دائرة صغرى","التقاطع نقطة واحدة"),
        ("مثلث كروي رأسه قطب شمالي وقاعدته قوس من الاستواء بين خطي طول يفصل بينهما 50°. أوجد مجموع الزوايا.","230°","180°","280°")
    ];
    private static int G11SphericalIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11SphericalBank.Length;
    private static int G11SphericalRotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static (int R,int Theta) G11SphericalData(IReadOnlyDictionary<string,int> p)=>(2+p["a"]%19,10+5*(p["t"]%34));
    private static string G11SphericalPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(f==G11SphericalChoice){var q=G11SphericalBank[G11SphericalIndex(p)];int z=G11SphericalRotation(p);var v=new[]{q.A,q.D1,q.D2};return $"اختر الإجابة: {q.Q}؛ 1: {v[(3-z)%3]}؛ 2: {v[(4-z)%3]}؛ 3: {v[(5-z)%3]}. أدخل رقم الاختيار.";}
        var(r,a)=G11SphericalData(p);
        return $"على دائرة كبرى لكرة نصف قطرها {r} سم، قياس الزاوية المركزية للقوس الأصغر {a}°. أوجد طولي القوس الأصغر ثم الأكبر بالسم لأقرب جزء من عشرة. افصل العددين بفاصلة منقوطة.";
    }
    private static (int Short,int Long) G11SphericalTenths(IReadOnlyDictionary<string,int> p)
    {
        var(r,a)=G11SphericalData(p);double shortArc=Math.PI*r*a/180.0,longArc=Math.PI*r*(360-a)/180.0;
        return ((int)Math.Round(shortArc*10,MidpointRounding.AwayFromZero),(int)Math.Round(longArc*10,MidpointRounding.AwayFromZero));
    }
    private static string G11SphericalSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(f==G11SphericalChoice)return (G11SphericalRotation(p)+1).ToString(CultureInfo.InvariantCulture);
        var(s,l)=G11SphericalTenths(p);return (s/10m).ToString("0.0",CultureInfo.InvariantCulture)+";"+(l/10m).ToString("0.0",CultureInfo.InvariantCulture);
    }
    private static bool G11SphericalVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var z=G11RtSlots(raw);
        if(f==G11SphericalChoice)return z.Length==1&&UaeG10TrigScalar.Matches(G11SphericalRotation(p)+1,1,z[0]);
        if(z.Length!=2)return false;var(s,l)=G11SphericalTenths(p);
        return UaeG10TrigScalar.Matches(s,10,z[0])&&UaeG10TrigScalar.Matches(l,10,z[1]);
    }

    private const string G11SolidClass="uae.g11.unified.u12.l08.solid_classification";
    private const string G11SolidContext="uae.g11.unified.u12.l08.solid_similarity_context_choice";
    private static bool G11SolidSimilaritySupports(string? f)=>f==G11SolidClass || f==G11SolidContext;
    private static readonly (string Q,string Correct,string Wrong1,string Wrong2)[] G11SolidBank=[
        ("هرمان رباعيان قائمان منتظمان، الأبعاد المتناظرة (ضلع القاعدة، الارتفاع) للأول (10, 5) وللثاني (16, 8) بالوحدة نفسها. صنف الزوج.", "متشابهان غير متطابقين", "متطابقان", "غير متشابهين"),
        ("منشوران مستطيلان، الأبعاد المتناظرة (الطول، العرض، الارتفاع) للأول (4, 6, 8) وللثاني (6, 9, 13) بالوحدة نفسها. صنف الزوج.", "غير متشابهين", "متطابقان", "متشابهان غير متطابقين"),
        ("أسطوانتان دائريتان قائمتان إحداهما مدارة، الأبعاد المتناظرة (نصف القطر، الارتفاع) للأول (3, 7) وللثاني (3, 7) بالوحدة نفسها. صنف الزوج.", "متطابقان", "متشابهان غير متطابقين", "غير متشابهين"),
        ("مخروطان دائريان قائمان، الأبعاد المتناظرة (نصف القطر، الارتفاع) للأول (4, 10) وللثاني (6, 15) بالوحدة نفسها. صنف الزوج.", "متشابهان غير متطابقين", "متطابقان", "غير متشابهين"),
        ("مخروطان متشابهان نصفا قطريهما 6 و9 سم. ما نسبة مساحة سطح الأول إلى الثاني؟", "4:9", "2:3", "8:27"),
        ("مساحتا سطح منشورين متشابهين 80 و180 سم². ما نسبة ارتفاع الأول إلى الثاني؟", "2:3", "4:9", "8:27"),
        ("أسطوانتان متشابهتان حجماهما 128π و432π سم³. ارتفاع الكبرى 15 سم. احسب ارتفاع الصغرى.", "10 سم", "5 سم", "12 سم"),
        ("محيط الدائرة الكبرى لكرة كبيرة 24π سم، ونسبة مساحتها إلى كرة صغيرة 9:4. أوجد حجم الصغيرة بدلالة π.", "2048π/3 سم³", "512π سم³", "2304π سم³"),
        ("مخروطان قائمان، الأبعاد المتناظرة (نصف القطر، الارتفاع) للأول (3, 8) وللثاني (6, 16) بالوحدة نفسها. صنف الزوج.", "متشابهان غير متطابقين", "متطابقان", "غير متشابهين"),
        ("هرمان رباعيان قائمان منتظمان، الأبعاد المتناظرة (ضلع القاعدة، الارتفاع) للأول (9, 11) وللثاني (9, 11) بالوحدة نفسها. صنف الزوج.", "متطابقان", "متشابهان غير متطابقين", "غير متشابهين"),
        ("أسطوانتان متشابهتان نصفا قطريهما 4 و10 سم. ما نسبة مساحة سطح الصغيرة إلى الكبيرة؟", "4:25", "2:5", "8:125"),
        ("حجما كرتين 24 و192 سم³. ما نسبة نصف قطر الأولى إلى الثانية؟", "1:2", "1:8", "1:4"),
        ("قطرا كرتين بنسبة صغيرة:كبيرة 3:5، وقطر الصغيرة 18 سم. أوجد حجم الكبيرة لأقرب عُشر.", "14137.2 سم³", "4500 سم³", "3534.3 سم³"),
        ("منشوران مستطيلان، الأبعاد المتناظرة (الطول، العرض، الارتفاع) للأول (6, 9, 12) وللثاني (10, 15, 20) بالوحدة نفسها. صنف الزوج.", "متشابهان غير متطابقين", "متطابقان", "غير متشابهين"),
        ("مخروطان قائمان، الأبعاد المتناظرة (نصف القطر، الارتفاع) للأول (4, 12) وللثاني (5, 12) بالوحدة نفسها. صنف الزوج.", "غير متشابهين", "متطابقان", "متشابهان غير متطابقين"),
        ("أسطوانتان قائمتان قطر الأولى 12 سم وارتفاعها 16 سم، وقطر الثانية 12 سم وقطر مقطعها المحوري المستطيل 20 سم. صنفهما.", "متطابقتان", "متشابهتان غير متطابقتين", "غير متشابهتين"),
        ("كرتان نصفا قطريهما 4.8 و6 سم. ما التصنيف ونسبة طول الأولى إلى الثانية؟", "متشابهتان غير متطابقتين؛ 4:5", "متطابقتان؛ 1:1", "غير متشابهتين"),
        ("هرمان متشابهان ارتفاعاهما المائلان 4 و10 سم. ما نسبة مساحة سطح الصغير إلى الكبير؟", "4:25", "2:5", "8:125"),
        ("أسطوانتان متشابهتان ارتفاعاهما 12 و18 م. ما نسبة حجم الصغيرة إلى الكبيرة؟", "8:27", "2:3", "4:9"),
        ("مساحتا سطح كرتين بنسبة 9:49. ما نسبة حجميهما بالترتيب نفسه؟", "27:343", "9:49", "3:7"),
        ("حجما منشورين متشابهين بنسبة 8:125. ما نسبة ارتفاعيهما؟", "2:5", "8:125", "4:25"),
        ("منشوران متشابهان ارتفاعاهما 6 و9 م. حجم الأول 240 م³. ما حجم الثاني؟", "810 م³", "360 م³", "540 م³"),
        ("علبتان أسطوانيتان متشابهتان؛ نصفا قطريهما 3 و4.5 سم. ما عامل القياس من الصغيرة إلى الكبيرة؟", "3/2", "2/3", "9/4"),
        ("علبتان أسطوانيتان متشابهتان؛ الصغيرة نصف قطرها 3 سم وارتفاعها 4 سم، والكبيرة نصف قطرها 4.5 سم. حجم الكبيرة لأقرب عُشر؟", "381.7 سم³", "169.6 سم³", "113.1 سم³"),
        ("حقيبتان منشوران مستطيلان متشابهان، طولاهما 40 و60 سم. ما عامل القياس إلى الكبيرة؟", "3/2", "2/3", "27/8"),
        ("أبعاد حقيبة 40×30×20 سم. حقيبة مشابهة طولها 60 سم. أوجد حجم الثانية.", "81000 سم³", "36000 سم³", "54000 سم³"),
        ("مجسم منحوت طوله 8 م يمثل جسماً طوله 50 سم. أوجد نسبة طول المنحوتة إلى الجسم.", "16:1", "8:50", "1:16"),
        ("هرمان متطابقان قاعدتاهما مثلثان قائمان ضلعاهما القائمان 6 و8 سم. ما محيط قاعدة الأول؟", "24 سم", "14 سم", "48 سم"),
        ("هرمان متطابقان قاعدتاهما مثلثان قائمان ضلعاهما القائمان 6 و8 سم. ما مساحة قاعدة الثاني؟", "24 سم²", "48 سم²", "14 سم²"),
        ("هرمان متطابقان قاعدتاهما مثلثان قائمان ضلعاهما القائمان 6 و8 سم. ارتفاع الأول العمودي 9 سم. حجم الثاني؟", "72 سم³", "216 سم³", "144 سم³"),
        ("منشوران مستطيلان متطابقان؛ حجم الأول 96 سم³ وعرضه 4 سم وعمقه 3 سم. ارتفاع الثاني؟", "8 سم", "12 سم", "24 سم"),
        ("مجسم كبير من منشور مربع ضلع قاعدته 12 سم وارتفاعه 8 سم وسقف هرمي منتظم ارتفاعه المائل 10 سم. مجسم مشابه ضلع قاعدته 9 سم. احسب مساحة سطح الصغير الخارجية بما فيها القاعدة السفلى.", "432 سم²", "576 سم²", "513 سم²"),
        ("مجسم صغير من أسطوانة نصف قطرها 3 سم وارتفاعها 8 سم ومخروط فوقها بالقاعدة نفسها ارتفاعه 4 سم. مجسم مشابه قطر قاعدته 12 سم. أوجد حجم الكبير.", "672π سم³", "168π سم³", "336π سم³"),
        ("ارتفاع أسطوانة 25.4 سم وحجمها 500π سم³. ارتفاع أسطوانة مشابهة 8 بوصات. إذا كانت البوصة 2.54 سم، أوجد حجم الثانية.", "256π سم³", "400π سم³", "320π سم³"),
        ("نصف قطر كرة أولى قدمان، وحجم كرة ثانية 0.036π م³. إذا كان 1 قدم=12 بوصة و1 بوصة=2.54 سم، ما عامل القياس من الأولى إلى الثانية لأربع منازل؟", "0.4921", "2.0320", "0.2440"),
        ("خيمتان على هيئة نصفي كرتين متشابهتين، نسبة مساحة أرضيتيهما صغيرة:كبيرة 16:25. قطر الصغيرة 8 م. أوجد حجم الكبيرة لأقرب عُشر.", "261.8 م³", "523.6 م³", "209.4 م³"),
        ("أسطوانتان متشابهتان بنسبة ارتفاع صغيرة:كبيرة 2:3. قطر الصغيرة 8 سم، والمساحة الجانبية للكبيرة 144π سم². أوجد ارتفاع الكبيرة.", "12 سم", "8 سم", "24 سم"),
        ("أسطوانتان متشابهتان ارتفاعاهما بنسبة صغيرة:كبيرة 2:3. ما نسبة حجم الكبيرة إلى الصغيرة؟", "27:8", "3:2", "9:4"),
        ("أسطوانة X قطرها 16 سم وارتفاعها 10 سم. أسطوانة Y مشابهة ونصف قطرها 20 سم. أوجد ارتفاع Y وصحح من قارن 16 مباشرة مع 20.", "25 سم", "12.5 سم", "10 سم"),
        ("حجما A وB بنسبة 2:3. A وC متشابهان بنسبة طول A:C=1:2، وB وD متشابهان بنسبة طول B:D=1:3. أوجد نسبة حجمي C:D.", "16:81", "4:9", "8:27"),
        ("مستوى موازٍ لقاعدة مخروط قائم يقطع مخروطاً صغيراً عند الرأس حجمه 1/27 من الحجم الأصلي. ارتفاع الصغير 5 سم. أوجد ارتفاع الأصلي.", "15 سم", "135 سم", "10 سم"),
        ("نصفا قطر كرتين 3 و8 سم. أوجد نسبة مساحة سطح الأولى إلى الثانية.", "9:64", "3:8", "27:512"),
        ("أسطوانتان متشابهتان نصفا قطريهما 3 و9 سم وارتفاعاهما 4 و12 سم. ما عامل القياس من الأولى إلى الثانية؟", "3", "1/3", "9"),
        ("قطر مجسم كروي 12 م، وقطر كرة نموذجية 6 سم. ما نسبة طول المجسم إلى النموذج؟", "200:1", "2:1", "1:200"),
        ("عامل القياس من كرة نموذجية إلى مجسم كروي 200. ما نسبة حجم المجسم إلى النموذج؟", "8000000:1", "40000:1", "200:1"),
        ("هل يلزم أن يكون للمجسمين المتشابهين الحجم نفسه؟", "لا؛ يتساوى الحجم فقط عندما يكون عامل القياس 1.", "نعم دائماً", "لا يمكن أن يتساوى الحجم أبداً"),
        ("أسطوانتان قائمتان، الأبعاد المتناظرة (نصف القطر، الارتفاع) للأول (4, 9) وللثاني (4, 9) بالوحدة نفسها. صنف الزوج.", "متطابقان", "متشابهان غير متطابقين", "غير متشابهين"),
        ("مكعبان، الأبعاد المتناظرة (طول الحرف) للأول (5,) وللثاني (8,) بالوحدة نفسها. صنف الزوج.", "متشابهان غير متطابقين", "متطابقان", "غير متشابهين"),
        ("مكعبان، الأبعاد المتناظرة (طول الحرف) للأول (3,) وللثاني (6,) بالوحدة نفسها. صنف الزوج.", "متشابهان غير متطابقين", "متطابقان", "غير متشابهين"),
        ("أسطوانتان قائمتان، الأبعاد المتناظرة (نصف القطر، الارتفاع) للأول (5, 8) وللثاني (5, 8) بالوحدة نفسها. صنف الزوج.", "متطابقان", "متشابهان غير متطابقين", "غير متشابهين"),
        ("منشوران مثلثيان قائمان، القاعدتان متشابهتان بنسبة أطوال 2:3، وطولا المنشورين 8 و15 سم. صنفهما.", "غير متشابهين", "متطابقان", "متشابهان غير متطابقين"),
        ("منشوران مستطيلان، الأبعاد المتناظرة (الطول، العرض، الارتفاع) للأول (3, 4, 5) وللثاني (6, 8, 11) بالوحدة نفسها. صنف الزوج.", "غير متشابهين", "متطابقان", "متشابهان غير متطابقين"),
        ("مقياس طول نموذج إلى الجسم الحقيقي 1:50، وطول النموذج 24 سم. ما طول الحقيقي بالمتر؟", "12 م", "1.2 م", "120 م"),
        ("مكعبان، الأبعاد المتناظرة (طول الحرف) للأول (7,) وللثاني (11,) بالوحدة نفسها. صنف الزوج.", "متشابهان غير متطابقين", "متطابقان", "غير متشابهين"),
        ("أسطوانتان متشابهتان ارتفاعاهما 12 و36 سم. ما نسبة حجم الكبيرة إلى الصغيرة؟", "27:1", "3:1", "9:1"),
        ("مخروطان قائمان، الأبعاد المتناظرة (نصف القطر، الارتفاع) للأول (4, 9) وللثاني (8, 18) بالوحدة نفسها. صنف الزوج.", "متشابهان غير متطابقين", "متطابقان", "غير متشابهين"),
        ("مجسمان متشابهان بنسبة أطوال الأول:الثاني 3:7. ما نسبة مساحتي سطحيهما؟", "9:49", "3:7", "27:343"),
        ("حجما مجسمين متشابهين بنسبة صغير:كبير 27:64. طول الكبير 20 سم. ما الطول المتناظر في الصغير؟", "15 سم", "8.44 سم", "26.67 سم"),
    ];
    private static int G11SolidBankIndex(IReadOnlyDictionary<string,int> p)=>(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11SolidBank.Length;
    private static int G11SolidRotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static (int[] First,int[] Second,string Shape) G11SolidDimensions(IReadOnlyDictionary<string,int> p)
    {
        int a=p["a"],b=p["b"],m=p["m"],category=p["t"]%3,u=2+m%3,v=category==0?u:u+1;
        int[] basis=m%4==0?[a,b,2+(a+b)%8]:[a,b];
        var first=basis.Select(x=>x*u).ToArray();
        var second=basis.Select(x=>x*v).ToArray();
        if(category==2)second[^1]++;
        string shape=(m%4) switch{0=>"منشوران مستطيلان (الطول، العرض، الارتفاع)",1=>"أسطوانتان دائريتان قائمتان (نصف القطر، الارتفاع)",2=>"مخروطان دائريان قائمان (نصف القطر، الارتفاع)",_=>"هرمان رباعيان قائمان منتظمان (ضلع القاعدة، الارتفاع)"};
        return(first,second,shape);
    }
    private static int G11SolidClassAnswer(IReadOnlyDictionary<string,int> p)
    {
        var (a,b,_)=G11SolidDimensions(p);
        if(a.SequenceEqual(b))return 1;
        return Enumerable.Range(1,a.Length-1).All(i=>b[i]*a[0]==b[0]*a[i])?2:3;
    }
    private static string G11SolidSimilarityPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(f==G11SolidClass){
            var (a,b,shape)=G11SolidDimensions(p);
            return $"{shape}؛ الأبعاد المتناظرة للأول ({string.Join("، ",a)}) وللثاني ({string.Join("، ",b)}) سم. أدخل 1 للتطابق، 2 للتشابه دون التطابق، 3 لعدم التشابه.";
        }
        var x=G11SolidBank[G11SolidBankIndex(p)];string[] choices=[x.Correct,x.Wrong1,x.Wrong2];int r=G11SolidRotation(p);
        return $"{x.Q} اختر الإجابة وأدخل رقمها: 1) {choices[(3-r)%3]}؛ 2) {choices[(4-r)%3]}؛ 3) {choices[(5-r)%3]}.";
    }
    private static string G11SolidSimilaritySolve(string f,IReadOnlyDictionary<string,int> p)=>(f==G11SolidClass?G11SolidClassAnswer(p):G11SolidRotation(p)+1).ToString(System.Globalization.CultureInfo.InvariantCulture);
    private static bool G11SolidSimilarityVerify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var slots=G11RtSlots(raw);
        if(slots.Length!=1)return false;
        int answer=f==G11SolidClass?G11SolidClassAnswer(p):G11SolidRotation(p)+1;
        return UaeG10TrigScalar.Matches(answer,1,slots[0]);
    }


    private const string G11ParabolaF="uae.g11.unified.u13.l01.parabola_features",G11ParabolaC="uae.g11.unified.u13.l01.parabola_context";
    private static bool G11ParabolaSupports(string? f)=>f is G11ParabolaF or G11ParabolaC;
    private static readonly (string Q,string A,string D1,string D2)[] G11ParabolaBank=[
        ("اكتب معادلة القطع المكافئ الذي يحقق الرأس (-3,-2) والدليل y=2، ثم مثله بيانياً.","(x−(-3))²=-16(y−(-2))","(x−(-3))²=16(y−(-2))","(x−(-3))²=-32(y−(-2))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق الرأس (2,1) والبؤرة (2,4)، ثم مثله بيانياً.","(x−(2))²=12(y−(1))","(x−(2))²=-12(y−(1))","(x−(2))²=24(y−(1))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق البؤرة (4,4) والدليل x=-2، ثم مثله بيانياً.","(y−(4))²=12(x−(1))","(y−(4))²=-12(x−(1))","(y−(4))²=24(x−(1))"),
        ("عاكس شمسي بؤرته عند الأصل، ورأسه أسفلها بمقدار 2 م. اكتب معادلة مقطعه.","(x−(0))²=8(y−(-2))","(x−(0))²=-8(y−(-2))","(x−(0))²=16(y−(-2))"),
        ("عاكس شمسي بؤرته عند الأصل، ورأسه أسفلها بمقدار 3/2 م. اكتب معادلة مقطعه.","(x−(0))²=6(y−(-3/2))","(x−(0))²=-6(y−(-3/2))","(x−(0))²=12(y−(-3/2))"),
        ("عاكس شمسي بؤرته عند الأصل، ورأسه أسفلها بمقدار 3 م. اكتب معادلة مقطعه.","(x−(0))²=12(y−(-3))","(x−(0))²=-12(y−(-3))","(x−(0))²=24(y−(-3))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق الرأس (1,2) والبؤرة (1,5)، ثم مثله بيانياً.","(x−(1))²=12(y−(2))","(x−(1))²=-12(y−(2))","(x−(1))²=24(y−(2))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق الرأس (-3,4) والدليل x=-1، ثم مثله بيانياً.","(y−(4))²=-8(x−(-3))","(y−(4))²=8(x−(-3))","(y−(4))²=-16(x−(-3))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق البؤرة (2,2) والدليل y=8، ثم مثله بيانياً.","(x−(2))²=-12(y−(5))","(x−(2))²=12(y−(5))","(x−(2))²=-24(y−(5))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق الرأس (1,-4) والبؤرة (-2,-4)، ثم مثله بيانياً.","(y−(-4))²=-12(x−(1))","(y−(-4))²=12(x−(1))","(y−(-4))²=-24(x−(1))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق الرأس (0,2) والبؤرة (0,6)، ثم مثله بيانياً.","(x−(0))²=16(y−(2))","(x−(0))²=-16(y−(2))","(x−(0))²=32(y−(2))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق الرأس (2,7) والدليل y=4، ثم مثله بيانياً.","(x−(2))²=12(y−(7))","(x−(2))²=-12(y−(7))","(x−(2))²=24(y−(7))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق البؤرة (1,-3) والدليل x=-3، ثم مثله بيانياً.","(y−(-3))²=8(x−(-1))","(y−(-3))²=-8(x−(-1))","(y−(-3))²=16(x−(-1))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق البؤرة (0,3) والدليل x=8، ثم مثله بيانياً.","(y−(3))²=-16(x−(4))","(y−(3))²=16(x−(4))","(y−(3))²=-32(x−(4))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق الرأس (-5,1) والدليل x=-2، ثم مثله بيانياً.","(y−(1))²=-12(x−(-5))","(y−(1))²=12(x−(-5))","(y−(1))²=-24(x−(-5))"),
        ("اكتب معادلة القطع المكافئ الذي يحقق الرأس (8,4) والبؤرة (8,2)، ثم مثله بيانياً.","(x−(8))²=-8(y−(4))","(x−(8))²=8(y−(4))","(x−(8))²=-16(y−(4))"),
        ("كرة انطلقت من الأرض وعادت إليها بعد 40 م أفقياً، وبلغت أعلى ارتفاع 10 م عند المنتصف. اكتب معادلة المسار إذا كانت نقطة الإطلاق الأصل.","y=−(x−20)²/40+10","y=(x−20)²/40+10","y=−x²/40+10"),
        ("طبق ذو رأس عند الأصل وبعد بؤري 5. اكتب معادلته عند الفتح للأعلى وعند الفتح لليسار.","x²=20y؛ y²=−20x","x²=5y؛ y²=−5x","x²=−20y؛ y²=20x"),
        ("طبق عرضه 12 م وبعده البؤري 5 م. هل يتغير عمقه إذا دُوّر من الوضع الرأسي إلى الأفقي؟","لا؛ العمق 1.8 م","نعم؛ يصبح 5 م","لا؛ العمق 12 م"),
        ("قوس مظلة عرضه 4 م وارتفاعه عن طرفيه 1 م، رأسه (0,1) وطرفاه (−2,0),(2,0). اكتب معادلته.","y=−x²/4+1","y=x²/4+1","y=−x²+1"),
        ("مقطع عاكس مصباح y=x²/16. على أي بعد من الرأس توضع الشعيرة؟","4","16","1/4"),
        ("عند زيادة المسافة بين البؤرة والدليل من 2 إلى 6 مع ثبات اتجاه المحور، ماذا يحدث لشكل القطع؟","يتسع","يضيق","لا يتغير"),
        ("كيف تزيح y=x² ثلاث وحدات يميناً؟","y=(x−3)²","y=(x+3)²","y=x²+3"),
        ("طالب رسم x=−y²/8 مفتوحاً لليمين. صحح الرسم واذكر البؤرة والدليل.","يسار؛ البؤرة (−2,0) والدليل x=2","يمين؛ (2,0)، x=−2","أسفل؛ (0,−2)، y=2"),
        ("ما اسم الوتر المار بالبؤرة والعمودي على محور التماثل؟","الوتر البؤري العمودي","الدليل","محور التماثل"),
        ("ما تعريف القطع المكافئ؟","مجموعة نقاط تتساوى مسافاتها عن نقطة ثابتة ومستقيم ثابت لا يمر بها.","مجموع المسافتين عن بؤرتين ثابت","فرق المسافتين عن بؤرتين ثابت"),
        ("مسار كرة يبدأ عند (0,0) وينتهي عند (30,0) وأعلى ارتفاع 5. أوجد المعادلة.","y=−(x−15)²/45+5","y=(x−15)²/45+5","y=−x²/45+5"),
        ("أي معادلة لا تمثل قطعاً مكافئاً؟","x²+2y²=8","y=3x²−2","x=2(y−1)²"),
        ("اكتب معادلة القطع المكافئ الذي يحقق الرأس (2,1) والبؤرة (0,1)، ثم مثله بيانياً.","(y−(1))²=-8(x−(2))","(y−(1))²=8(x−(2))","(y−(1))²=-16(x−(2))"),
        ("إذا كان y=x²/20، ما طول الوتر البؤري؟","20","5","1/20")
    ];
    private static int G11ParabolaRotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static (int H,int K,int P,bool Hor) G11ParabolaData(IReadOnlyDictionary<string,int> p)=>(p["a"]-11,p["b"]-11,(p["t"]%5+1)*(p["m"]<3?1:-1),p["m"]%2==0);
    private static string G11ParabolaPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        if(f==G11ParabolaC){var q=G11ParabolaBank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11ParabolaBank.Length];var z=G11ParabolaRotation(p);var v=new[]{q.A,q.D1,q.D2};return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";}
        var(h,k,r,hor)=G11ParabolaData(p);
        var q0=hor?$"(y−({k}))²={4*r}(x−({h}))":$"(x−({h}))²={4*r}(y−({k}))";
        return $"للقطع {q0} أوجد إحداثيي الرأس ثم إحداثيي البؤرة ثم ثابت معادلة الدليل ثم طول الوتر البؤري؛ أدخل ستة أعداد بالترتيب مفصولة بفاصلة منقوطة.";
    }
    private static int[] G11ParabolaValues(IReadOnlyDictionary<string,int> p){var(h,k,r,hor)=G11ParabolaData(p);return [h,k,hor?h+r:h,hor?k:k+r,hor?h-r:k-r,Math.Abs(4*r)];}
    private static string G11ParabolaSolve(string f,IReadOnlyDictionary<string,int> p)=>f==G11ParabolaC?(G11ParabolaRotation(p)+1).ToString(CultureInfo.InvariantCulture):string.Join(";",G11ParabolaValues(p));
    private static bool G11ParabolaVerify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);int[] a=f==G11ParabolaC?[G11ParabolaRotation(p)+1]:G11ParabolaValues(p);return z.Length==a.Length&&Enumerable.Range(0,a.Length).All(i=>UaeG10TrigScalar.Matches(a[i],1,z[i]));}

    private const string G11CircleC="uae.g11.unified.u13.l02.circle_context";
    private static bool G11CircleContextSupports(string? f)=>f==G11CircleC;
    private static readonly (string Q,string A,string D1,string D2)[] G11CircleContextBank=[
        ("إذا تحرك محيط دائرة إلى الخارج دون تحريك المركز، فما أثره في معادلتها؟","يزداد الطرف r² فقط","يتغير المركز فقط","ينقص r²"),
        ("إذا تحرك المركز أفقياً دون تغير نصف القطر، فما أثره في المعادلة؟","يتغير h فقط","يتغير r فقط","يتغير k فقط"),
        ("اكتب معادلة دائرة مركزها (3,2) ونصف قطرها 4.","(x−(3))²+(y−(2))²=16","(x−(3))²+(y−(2))²=32","(x−(4))²+(y−(2))²=16"),
        ("اكتب معادلة دائرة مركزها (-2,1) ونصف قطرها 7.","(x−(-2))²+(y−(1))²=49","(x−(-2))²+(y−(1))²=98","(x−(-1))²+(y−(1))²=49"),
        ("اكتب معادلة دائرة مركزها (-5,-4) ونصف قطرها 5/2.","(x−(-5))²+(y−(-4))²=25/4","(x−(-5))²+(y−(-4))²=25/2","(x−(-4))²+(y−(-4))²=25/4"),
        ("اكتب صيغة الدائرة ذات المركز (h,k) ونصف القطر r.","(x−h)²+(y−k)²=r²","(x+h)²+(y+k)²=r","x²+y²=r"),
        ("مركز خدمة عند (12,30) ومدى التوصيل 7 كم. اكتب معادلة حدود التوصيل.","(x−(12))²+(y−(30))²=49","(x−(12))²+(y−(30))²=98","(x−(13))²+(y−(30))²=49"),
        ("مرسل يبعد 4 كم غرباً و3 كم جنوباً عن الأصل، ومداه 8 كم. اكتب معادلة حدود المدى.","(x−(-4))²+(y−(-3))²=64","(x−(-4))²+(y−(-3))²=128","(x−(-3))²+(y−(-3))²=64"),
        ("يمثل الرسم دائرة مركزها (-2,1) وتمر بالنقطة (2,4). اكتب معادلتها.","(x−(-2))²+(y−(1))²=25","(x−(-2))²+(y−(1))²=50","(x−(-1))²+(y−(1))²=25"),
        ("يمثل الرسم دائرة مركزها (0,0) وتمر بالنقطة (2,5). اكتب معادلتها.","(x−(0))²+(y−(0))²=29","(x−(0))²+(y−(0))²=58","(x−(1))²+(y−(0))²=29"),
        ("يمثل الرسم دائرة مركزها (-1,4) وتمر بالنقطة (-5,6). اكتب معادلتها.","(x−(-1))²+(y−(4))²=20","(x−(-1))²+(y−(4))²=40","(x−(0))²+(y−(4))²=20"),
        ("طرفا قطر دائرة (-1,-5) و(5,3). اكتب المعادلة.","(x−(2))²+(y−(-1))²=25","(x−(2))²+(y−(-1))²=50","(x−(3))²+(y−(-1))²=25"),
        ("طرفا قطر دائرة (-1,-1) و(3,5). اكتب المعادلة.","(x−(1))²+(y−(2))²=13","(x−(1))²+(y−(2))²=26","(x−(2))²+(y−(2))²=13"),
        ("عين عاصفة قطرها 60 م ومركزها (30,20) على خريطة بوحدة المتر. اكتب معادلة الحدود.","(x−(30))²+(y−(20))²=900","(x−(30))²+(y−(20))²=1800","(x−(31))²+(y−(20))²=900"),
        ("اكتب معادلة دائرة مركزها (-3,-5) ونصف قطرها 6.","(x−(-3))²+(y−(-5))²=36","(x−(-3))²+(y−(-5))²=72","(x−(-2))²+(y−(-5))²=36"),
        ("اكتب معادلة دائرة مركزها (2,-4) ونصف قطرها 2.","(x−(2))²+(y−(-4))²=4","(x−(2))²+(y−(-4))²=8","(x−(3))²+(y−(-4))²=4"),
        ("يمثل الرسم دائرة مركزها (2,-3) وتمر بالنقطة (2,-7). اكتب معادلتها.","(x−(2))²+(y−(-3))²=16","(x−(2))²+(y−(-3))²=32","(x−(3))²+(y−(-3))²=16"),
        ("يمثل الرسم دائرة مركزها (-4,-2) وتمر بالنقطة (2,1). اكتب معادلتها.","(x−(-4))²+(y−(-2))²=45","(x−(-4))²+(y−(-2))²=90","(x−(-3))²+(y−(-2))²=45"),
        ("طرفا قطر دائرة (-1,-5) و(0,0). اكتب المعادلة.","(x−(-1/2))²+(y−(-5/2))²=13/2","(x−(-1/2))²+(y−(-5/2))²=13","(x−(1/2))²+(y−(-5/2))²=13/2"),
        ("طرفا قطر دائرة (-3,-5) و(3,-1). اكتب المعادلة.","(x−(0))²+(y−(-3))²=13","(x−(0))²+(y−(-3))²=26","(x−(1))²+(y−(-3))²=13"),
        ("اكتب معادلة دائرة مركزها (5,8) ونصف قطرها 7.","(x−(5))²+(y−(8))²=49","(x−(5))²+(y−(8))²=98","(x−(6))²+(y−(8))²=49"),
        ("اكتب معادلة دائرة مركزها (-4,2) ونصف قطرها 5.","(x−(-4))²+(y−(2))²=25","(x−(-4))²+(y−(2))²=50","(x−(-3))²+(y−(2))²=25"),
        ("اكتب معادلة دائرة مركزها (-6,-2) ونصف قطرها 10.","(x−(-6))²+(y−(-2))²=100","(x−(-6))²+(y−(-2))²=200","(x−(-5))²+(y−(-2))²=100"),
        ("اكتب معادلة دائرة مركزها (-3,-2) ونصف قطرها 8.","(x−(-3))²+(y−(-2))²=64","(x−(-3))²+(y−(-2))²=128","(x−(-2))²+(y−(-2))²=64"),
        ("اكتب معادلة دائرة مركزها (2,0) ونصف قطرها √(21).","(x−(2))²+(y−(0))²=21","(x−(2))²+(y−(0))²=42","(x−(3))²+(y−(0))²=21"),
        ("اكتب معادلة دائرة مركزها (0,-5) ونصف قطرها √(48).","(x−(0))²+(y−(-5))²=48","(x−(0))²+(y−(-5))²=96","(x−(1))²+(y−(-5))²=48"),
        ("رادار مركزه (6,12) ومداه 15 كم. اكتب معادلة الحد الخارجي لمنطقة الكشف.","(x−(6))²+(y−(12))²=225","(x−(6))²+(y−(12))²=450","(x−(7))²+(y−(12))²=225"),
        ("يمثل الرسم دائرة مركزها (2,2) وتمر بالنقطة (5,2). اكتب معادلتها.","(x−(2))²+(y−(2))²=9","(x−(2))²+(y−(2))²=18","(x−(3))²+(y−(2))²=9"),
        ("يمثل الرسم دائرة مركزها (5,-2) وتمر بالنقطة (2,2). اكتب معادلتها.","(x−(5))²+(y−(-2))²=25","(x−(5))²+(y−(-2))²=50","(x−(6))²+(y−(-2))²=25"),
        ("يمثل الرسم دائرة مركزها (0,-5) وتمر بالنقطة (-3,1). اكتب معادلتها.","(x−(0))²+(y−(-5))²=45","(x−(0))²+(y−(-5))²=90","(x−(1))²+(y−(-5))²=45"),
        ("يمثل الرسم دائرة مركزها (3,-4) وتمر بالنقطة (-5,4). اكتب معادلتها.","(x−(3))²+(y−(-4))²=128","(x−(3))²+(y−(-4))²=256","(x−(4))²+(y−(-4))²=128"),
        ("طرفا قطر دائرة (2,-4) و(2,3). اكتب المعادلة.","(x−(2))²+(y−(-1/2))²=49/4","(x−(2))²+(y−(-1/2))²=49/2","(x−(3))²+(y−(-1/2))²=49/4"),
        ("طرفا قطر دائرة (-3,-8) و(3,-8). اكتب المعادلة.","(x−(0))²+(y−(-8))²=9","(x−(0))²+(y−(-8))²=18","(x−(1))²+(y−(-8))²=9"),
        ("طرفا قطر دائرة (-2,-8) و(3,-6). اكتب المعادلة.","(x−(1/2))²+(y−(-7))²=29/4","(x−(1/2))²+(y−(-7))²=29/2","(x−(3/2))²+(y−(-7))²=29/4"),
        ("طرفا قطر دائرة (-4,4) و(4,8). اكتب المعادلة.","(x−(0))²+(y−(6))²=20","(x−(0))²+(y−(6))²=40","(x−(1))²+(y−(6))²=20"),
        ("طرفا قطر دائرة (1,-3) و(5,3). اكتب المعادلة.","(x−(3))²+(y−(0))²=13","(x−(3))²+(y−(0))²=26","(x−(4))²+(y−(0))²=13"),
        ("طرفا قطر دائرة (-13,-10) و(12,6). اكتب المعادلة.","(x−(-1/2))²+(y−(-2))²=881/4","(x−(-1/2))²+(y−(-2))²=881/2","(x−(1/2))²+(y−(-2))²=881/4"),
        ("طرفا قطر دائرة (-6,8) و(6,-8). اكتب المعادلة.","(x−(0))²+(y−(0))²=100","(x−(0))²+(y−(0))²=200","(x−(1))²+(y−(0))²=100"),
        ("مرش يروي قرصاً دائرياً نصف قطره 10 م. ما المساحة؟","100π م²","20π م²","10π م²"),
        ("مركز جرم عند الأصل ونصف قطره 1500 كم؛ مدار دائري على ارتفاع 100 كم عن سطحه. اكتب معادلة المدار.","(x−(0))²+(y−(0))²=2560000","(x−(0))²+(y−(0))²=5120000","(x−(1))²+(y−(0))²=2560000"),
        ("قمر صناعي على ارتفاع 9000 كم فوق سطح كوكب قطره 6000 كم؛ المركز عند الأصل. اكتب معادلة المدار.","(x−(0))²+(y−(0))²=144000000","(x−(0))²+(y−(0))²=288000000","(x−(1))²+(y−(0))²=144000000"),
        ("محطة بث في الأصل بمدى 100 كم. اكتب معادلة الحدود.","(x−(0))²+(y−(0))²=10000","(x−(0))²+(y−(0))²=20000","(x−(1))²+(y−(0))²=10000"),
        ("برج جديد يقع 30 كم شرقاً و20 كم جنوباً من الأصل، ومدى البرج نفسه 60 كم. اكتب معادلة حدوده.","(x−(30))²+(y−(-20))²=3600","(x−(30))²+(y−(-20))²=7200","(x−(31))²+(y−(-20))²=3600"),
        ("دائرة مركزها (−1,3) ونصف قطرها 4. اكتب معادلة دائرة متحدة المركز نصف قطرها أكبر بثلاث وحدات.","(x−(-1))²+(y−(3))²=49","(x−(-1))²+(y−(3))²=98","(x−(0))²+(y−(3))²=49"),
        ("دائرة مركزها (−1,3) ونصف قطرها 4. اكتب معادلة دائرة متحدة المركز نصف قطرها أصغر بوحدتين.","(x−(-1))²+(y−(3))²=4","(x−(-1))²+(y−(3))²=8","(x−(0))²+(y−(3))²=4"),
        ("محطة رصد عند (−20,30)، ومركز هزة على بعد 40 كم منها. اكتب معادلة المحل الهندسي المحتمل.","(x−(-20))²+(y−(30))²=1600","(x−(-20))²+(y−(30))²=3200","(x−(-19))²+(y−(30))²=1600"),
        ("يمثل الرسم دائرة مركزها (8,-7) وتمر بالنقطة (13,3). اكتب معادلتها.","(x−(8))²+(y−(-7))²=125","(x−(8))²+(y−(-7))²=250","(x−(9))²+(y−(-7))²=125"),
        ("دائرة مركزها (−√7,5) تمر بالأصل. اكتب المعادلة.","(x+√7)²+(y−5)²=32","(x−√7)²+(y−5)²=32","(x+√7)²+(y−5)²=12"),
        ("دائرة مركزها (6,−5) تمس محور y. اكتب معادلتها.","(x−(6))²+(y−(-5))²=36","(x−(6))²+(y−(-5))²=72","(x−(7))²+(y−(-5))²=36"),
        ("دائرة مركزها (3,5) تمس محور x. اكتب معادلتها.","(x−(3))²+(y−(5))²=25","(x−(3))²+(y−(5))²=50","(x−(4))²+(y−(5))²=25"),
        ("دائرة مركزها في الربع الأول وتمس المحورين والمستقيم x=6. اكتب معادلتها.","(x−(3))²+(y−(3))²=9","(x−(3))²+(y−(3))²=18","(x−(4))²+(y−(3))²=9"),
        ("دائرة مركزها في الربع الأول تمس y=1 وy=7 ومحور y. اكتب معادلتها.","(x−(3))²+(y−(4))²=9","(x−(3))²+(y−(4))²=18","(x−(4))²+(y−(4))²=9"),
        ("اجمع الفرعين y=±√(16−x²) في معادلة واحدة.","x²+y²=16","x²−y²=16","x+y=4"),
        ("هل (x−1)²+(y+2)²=25 تكافئ (x−1)+(y+2)=5؟","لا؛ الأولى دائرة والثانية مستقيم","نعم بأخذ الجذر","نعم عند كل x"),
        ("لماذا يشترط تعريف الدائرة أن تكون النقاط في مستوى؟","في الفراغ المحل الهندسي لنقاط على بعد ثابت من نقطة هو سطح كرة.","لأن الدائرة لا مركز لها","لأن المسافات لا تعرف في الفراغ"),
        ("دائرتان نصف قطر كل منهما 4 ومتلامستان خارجياً. ما أكبر مسافة بين نقطة من الأولى وأخرى من الثانية؟","16","8","12"),
        ("ما اسم النقطة التي تبعد جميع نقاط الدائرة عنها مسافة واحدة؟","المركز","البؤرة الثانية","الدليل"),
        ("ما اسم المسافة من المركز إلى نقطة على المحيط؟","نصف القطر","القطر","المحيط"),
        ("اكتب معادلة دائرة مركزها (-2,5) ونصف قطرها 4.","(x−(-2))²+(y−(5))²=16","(x−(-2))²+(y−(5))²=32","(x−(-1))²+(y−(5))²=16"),
        ("طرفا قطر دائرة (0,0) و(2,4). اكتب المعادلة.","(x−(1))²+(y−(2))²=5","(x−(1))²+(y−(2))²=10","(x−(2))²+(y−(2))²=5"),
        ("طرفا قطر دائرة (-3,-8) و(3,0). اكتب المعادلة.","(x−(0))²+(y−(-4))²=25","(x−(0))²+(y−(-4))²=50","(x−(1))²+(y−(-4))²=25"),
        ("مكبر صوت عند (40,25)، وحدود مدى السماع على بعد 20 م. اكتب المعادلة.","(x−(40))²+(y−(25))²=400","(x−(40))²+(y−(25))²=800","(x−(41))²+(y−(25))²=400"),
        ("اكتب معادلة دائرة مركزها (3,-2) ونصف قطرها 5.","(x−(3))²+(y−(-2))²=25","(x−(3))²+(y−(-2))²=50","(x−(4))²+(y−(-2))²=25"),
        ("طرفا قطر دائرة (-1,-1) و(3,5). اكتب المعادلة.","(x−(1))²+(y−(2))²=13","(x−(1))²+(y−(2))²=26","(x−(2))²+(y−(2))²=13")
    ];
    private static int G11CircleContextRotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11CircleContextPrompt(string f,IReadOnlyDictionary<string,int> p){var q=G11CircleContextBank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11CircleContextBank.Length];var z=G11CircleContextRotation(p);var v=new[]{q.A,q.D1,q.D2};return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";}
    private static string G11CircleContextSolve(string f,IReadOnlyDictionary<string,int> p)=>(G11CircleContextRotation(p)+1).ToString(CultureInfo.InvariantCulture);
    private static bool G11CircleContextVerify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);return z.Length==1&&UaeG10TrigScalar.Matches(G11CircleContextRotation(p)+1,1,z[0]);}

    private const string G11EllipseF="uae.g11.unified.u13.l03.ellipse_features",G11EllipseC="uae.g11.unified.u13.l03.ellipse_context";
    private static bool G11EllipseSupports(string? f)=>f is G11EllipseF or G11EllipseC;
    private static readonly (string Q,string A,string D1,string D2)[] G11EllipseBank=[
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (0,0±8) والبؤرتان (0,0±6).","(x−(0))²/(28)+(y−(0))²/(64)=1","(x−(0))²/(64)+(y−(0))²/(28)=1","(x−(1))²/(28)+(y−(0))²/(64)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (0±6,0) والبؤرتان (0±4,0).","(x−(0))²/(36)+(y−(0))²/(20)=1","(x−(0))²/(20)+(y−(0))²/(36)=1","(x−(1))²/(36)+(y−(0))²/(20)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (4,-2±7) والرأسان المرافقان (4±4,-2).","(x−(4))²/(16)+(y−(-2))²/(49)=1","(x−(4))²/(49)+(y−(-2))²/(16)=1","(x−(5))²/(16)+(y−(-2))²/(49)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (2±5,6) والرأسان المرافقان (2,6±3).","(x−(2))²/(25)+(y−(6))²/(9)=1","(x−(2))²/(9)+(y−(6))²/(25)=1","(x−(3))²/(25)+(y−(6))²/(9)=1"),
        ("مدار إهليلجي أفقي مركزه الأصل، بعداه الأدنى والأقصى من البؤرة 40 و70 وحدة. اكتب معادلته.","(x−(0))²/(3025)+(y−(0))²/(2800)=1","(x−(0))²/(2800)+(y−(0))²/(3025)=1","(x−(0))²/(3025)+(y−(0))²/(1400)=1"),
        ("مدار إهليلجي أفقي مركزه الأصل، بعداه الأدنى والأقصى من البؤرة 4 و8 وحدة. اكتب معادلته.","(x−(0))²/(36)+(y−(0))²/(32)=1","(x−(0))²/(32)+(y−(0))²/(36)=1","(x−(0))²/(36)+(y−(0))²/(16)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (0,0±6) والرأسان المرافقان (0±4,0).","(x−(0))²/(16)+(y−(0))²/(36)=1","(x−(0))²/(36)+(y−(0))²/(16)=1","(x−(1))²/(16)+(y−(0))²/(36)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (3±8,-4) والرأسان المرافقان (3,-4±5).","(x−(3))²/(64)+(y−(-4))²/(25)=1","(x−(3))²/(25)+(y−(-4))²/(64)=1","(x−(4))²/(64)+(y−(-4))²/(25)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (-2,1±5) والرأسان المرافقان (-2±3,1).","(x−(-2))²/(9)+(y−(1))²/(25)=1","(x−(-2))²/(25)+(y−(1))²/(9)=1","(x−(-1))²/(9)+(y−(1))²/(25)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (4±7,5) والرأسان المرافقان (4,5±4).","(x−(4))²/(49)+(y−(5))²/(16)=1","(x−(4))²/(16)+(y−(5))²/(49)=1","(x−(5))²/(49)+(y−(5))²/(16)=1"),
        ("مضمار إهليلجي طوله 400 م وعرضه 240 م. أوجد a,b.","200؛120","400؛240","100؛60"),
        ("اكتب معادلة مضمار أفقي مركزه الأصل وطوله 400 وعرضه 240.","(x−(0))²/(40000)+(y−(0))²/(14400)=1","(x−(0))²/(14400)+(y−(0))²/(40000)=1","(x−(0))²/(160000)+(y−(0))²/(57600)=1"),
        ("حدد بؤرتي المضمار الأفقي ذي a=200 وb=120.","(±160,0)","(0,±160)","(±120,0)"),
        ("مدار إهليلجي أفقي مركزه الأصل، بعداه الأدنى والأقصى من البؤرة 140 و160 وحدة. اكتب معادلته.","(x−(0))²/(22500)+(y−(0))²/(22400)=1","(x−(0))²/(22400)+(y−(0))²/(22500)=1","(x−(0))²/(22500)+(y−(0))²/(11200)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (0,0±9) والبؤرتان (0,0±7).","(x−(0))²/(32)+(y−(0))²/(81)=1","(x−(0))²/(81)+(y−(0))²/(32)=1","(x−(1))²/(32)+(y−(0))²/(81)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (0±10,0) والبؤرتان (0±8,0).","(x−(0))²/(100)+(y−(0))²/(36)=1","(x−(0))²/(36)+(y−(0))²/(100)=1","(x−(1))²/(100)+(y−(0))²/(36)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (-4±8,-3) والرأسان المرافقان (-4,-3±5).","(x−(-4))²/(64)+(y−(-3))²/(25)=1","(x−(-4))²/(25)+(y−(-3))²/(64)=1","(x−(-3))²/(64)+(y−(-3))²/(25)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (2,-1±8) والرأسان المرافقان (2±4,-1).","(x−(2))²/(16)+(y−(-1))²/(64)=1","(x−(2))²/(64)+(y−(-1))²/(16)=1","(x−(3))²/(16)+(y−(-1))²/(64)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (-4,2±7) والرأسان المرافقان (-4±3,2).","(x−(-4))²/(9)+(y−(2))²/(49)=1","(x−(-4))²/(49)+(y−(2))²/(9)=1","(x−(-3))²/(9)+(y−(2))²/(49)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (2±9,-5) والرأسان المرافقان (2,-5±7).","(x−(2))²/(81)+(y−(-5))²/(49)=1","(x−(2))²/(49)+(y−(-5))²/(81)=1","(x−(3))²/(81)+(y−(-5))²/(49)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (2±8,3) والرأسان المرافقان (2,3±6).","(x−(2))²/(64)+(y−(3))²/(36)=1","(x−(2))²/(36)+(y−(3))²/(64)=1","(x−(3))²/(64)+(y−(3))²/(36)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (-2,5±6) والرأسان المرافقان (-2±3,5).","(x−(-2))²/(9)+(y−(5))²/(36)=1","(x−(-2))²/(36)+(y−(5))²/(9)=1","(x−(-1))²/(9)+(y−(5))²/(36)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: المركز (-1,4) وأحد الرأسين (-1,4±9) والرأس المرافق (-1±4,4).","(x−(-1))²/(16)+(y−(4))²/(81)=1","(x−(-1))²/(81)+(y−(4))²/(16)=1","(x−(0))²/(16)+(y−(4))²/(81)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: المركز (2,-3) وأحد الرأسين (2±6,-3) والرأس المرافق (2,-3±3).","(x−(2))²/(36)+(y−(-3))²/(9)=1","(x−(2))²/(9)+(y−(-3))²/(36)=1","(x−(3))²/(36)+(y−(-3))²/(9)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (3,4±8) والرأسان المرافقان (3±4,4).","(x−(3))²/(16)+(y−(4))²/(64)=1","(x−(3))²/(64)+(y−(4))²/(16)=1","(x−(4))²/(16)+(y−(4))²/(64)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (-5±5,2) والرأسان المرافقان (-5,2±2).","(x−(-5))²/(25)+(y−(2))²/(4)=1","(x−(-5))²/(4)+(y−(2))²/(25)=1","(x−(-4))²/(25)+(y−(2))²/(4)=1"),
        ("فتحة نفق نصف قطع ناقص عرضها 12 م وارتفاعها 5 م. المركز عند الأصل. اكتب معادلة النصف العلوي.","x²/36+y²/25=1، y≥0","x²/144+y²/25=1، y≥0","x²/25+y²/36=1، y≥0"),
        ("مدار إهليلجي أفقي مركزه الأصل، بعداه الأدنى والأقصى من البؤرة 80 و4800 وحدة. اكتب معادلته.","(x−(0))²/(5953600)+(y−(0))²/(384000)=1","(x−(0))²/(384000)+(y−(0))²/(5953600)=1","(x−(0))²/(5953600)+(y−(0))²/(192000)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: المركز (-4,-2) والبؤرتان (-4,-2±4) والرأسان المرافقان (-4±3,-2).","(x−(-4))²/(9)+(y−(-2))²/(25)=1","(x−(-4))²/(25)+(y−(-2))²/(9)=1","(x−(-3))²/(9)+(y−(-2))²/(25)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: المركز (3,-2) والبؤرتان (3±5,-2) والرأسان المرافقان (3,-2±2).","(x−(3))²/(29)+(y−(-2))²/(4)=1","(x−(3))²/(4)+(y−(-2))²/(29)=1","(x−(4))²/(29)+(y−(-2))²/(4)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: المركز (1,7) والبؤرتان (1±4,7) والرأسان المرافقان (1,7±2).","(x−(1))²/(20)+(y−(7))²/(4)=1","(x−(1))²/(4)+(y−(7))²/(20)=1","(x−(2))²/(20)+(y−(7))²/(4)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: المركز (3,8) والبؤرتان (3,8±5) والرأسان المرافقان (3±4,8).","(x−(3))²/(16)+(y−(8))²/(41)=1","(x−(3))²/(41)+(y−(8))²/(16)=1","(x−(4))²/(16)+(y−(8))²/(41)=1"),
        ("غرفة بيضاوية محورها الأفقي 12 م والرأسي 8 م ومركزها الأصل. اكتب المعادلة.","(x−(0))²/(36)+(y−(0))²/(16)=1","(x−(0))²/(16)+(y−(0))²/(36)=1","(x−(0))²/(144)+(y−(0))²/(64)=1"),
        ("قاعة إهليلجية طولها 100 م وعرضها 60 م. ما المسافة بين البؤرتين؟","80 م","40 م","60 م"),
        ("أي القطعين x²/100+y²/64=1 وx²/100+y²/36=1 أقرب إلى الدائرة؟","الأول","الثاني","كلاهما دائرة"),
        ("أوجد الاختلاف المركزي للقطعين ذوي a=10 وb=8 أو 6.","0.6؛ 0.8","0.8؛0.6","0.64؛0.36"),
        ("ماذا يحدث للشكل حين يقترب الاختلاف المركزي من الصفر؟","يقترب من الدائرة","يصبح أكثر استطالة","ينفتح"),
        ("قطع بؤرتاه (−3,−8),(−3,4) ورأسان مرافقان (−7,−2),(1,−2). صحح من وضع المقام الأكبر تحت x. ","(x−(-3))²/(16)+(y−(-2))²/(52)=1","(x−(-3))²/(52)+(y−(-2))²/(16)=1","(x−(-3))²/(16)+(y−(-2))²/(36)=1"),
        ("بؤرتا قطع ناقص (0,±3)، ويمر بالنقطة (4,0). اكتب معادلته.","(x−(0))²/(16)+(y−(0))²/(25)=1","(x−(0))²/(25)+(y−(0))²/(16)=1","(x−(0))²/(16)+(y−(0))²/(9)=1"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (-3,2±8) والبؤرتان (-3,2±√(28)).","(x−(-3))²/(36)+(y−(2))²/(64)=1","(x−(-3))²/(64)+(y−(2))²/(36)=1","(x−(-2))²/(36)+(y−(2))²/(64)=1"),
        ("عرّف القطع الناقص.","مجموع المسافتين إلى بؤرتين ثابتتين مقدار ثابت أكبر من المسافة بين البؤرتين.","فرق المسافتين ثابت","المسافة إلى مستقيم ثابتة"),
        ("ما طرفا المحور الأكبر؟","الرأسان","البؤرتان","الرأسان المرافقان"),
        ("أي محور أطول؟","المحور الأكبر","المحور الأصغر","كلاهما دائماً متساويان"),
        ("حديقة إهليلجية طول محورها الأفقي 14 م والرأسي 8 م. اكتب المعادلة عند الأصل.","(x−(0))²/(49)+(y−(0))²/(16)=1","(x−(0))²/(16)+(y−(0))²/(49)=1","(x−(0))²/(196)+(y−(0))²/(64)=1"),
        ("نافذة نصف إهليلج عرضها 120 سم وارتفاعها 30 سم. أوجد ارتفاعها عند x=36 سم من المركز.","24 سم","18 سم","30 سم"),
        ("اكتب معادلة القطع الناقص إذا كانت المعطيات: الرأسان (2,1±6) والبؤرتان (2,1±4).","(x−(2))²/(20)+(y−(1))²/(36)=1","(x−(2))²/(36)+(y−(1))²/(20)=1","(x−(3))²/(20)+(y−(1))²/(36)=1"),
        ("قطع ناقص a=13 وb=5. أوجد c.","12","8","√194")
    ];
    private static int G11EllipseRotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static (int H,int K,int A,int B,int C,bool Hor) G11EllipseData(IReadOnlyDictionary<string,int> p){int j=p["t"]%4+1;return(p["a"]-11,p["b"]-11,5*j,3*j,4*j,p["m"]%2==0);}
    private static string G11EllipsePrompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11EllipseC){var q=G11EllipseBank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11EllipseBank.Length];var z=G11EllipseRotation(p);var v=new[]{q.A,q.D1,q.D2};return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";}
        var(h,k,a,b,c,hor)=G11EllipseData(p);int x=hor?a*a:b*b,y=hor?b*b:a*a;
        string q0=p["m"]<3?$"(x−({h}))²/{x}+(y−({k}))²/{y}=1":$"{y}x²+{x}y²+({-2*y*h})x+({-2*x*k})y+({y*h*h+x*k*k-x*y})=0";
        return $"للقطع {q0} أدخل إحداثيي المركز، طول المحور الأكبر، طول المحور الأصغر، إحداثيي البؤرة ذات الإحداثي الأكبر على المحور الأكبر، بالترتيب في ستة أعداد مفصولة بفاصلة منقوطة.";
    }
    private static int[] G11EllipseValues(IReadOnlyDictionary<string,int> p){var(h,k,a,b,c,hor)=G11EllipseData(p);return [h,k,2*a,2*b,hor?h+c:h,hor?k:k+c];}
    private static string G11EllipseSolve(string f,IReadOnlyDictionary<string,int> p)=>f==G11EllipseC?(G11EllipseRotation(p)+1).ToString(CultureInfo.InvariantCulture):string.Join(";",G11EllipseValues(p));
    private static bool G11EllipseVerify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);int[] a=f==G11EllipseC?[G11EllipseRotation(p)+1]:G11EllipseValues(p);return z.Length==a.Length&&Enumerable.Range(0,a.Length).All(i=>UaeG10TrigScalar.Matches(a[i],1,z[i]));}

    private const string G11L85C="uae.g11.unified.u13.l04.hyperbola_context";
    private static bool G11L85Supports(string? f)=>f==G11L85C || f==G11L85F;
    private static readonly (string Q,string A,string D1,string D2)[] G11L85Bank=[
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (0±3,0) والبؤرتان (0±5,0).","(x−(0))²/9−(y−(0))²/16=1","(y−(0))²/9−(x−(0))²/16=1","(x−(1))²/9−(y−(0))²/16=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (0±5,0) والبؤرتان (0±7,0).","(x−(0))²/25−(y−(0))²/24=1","(y−(0))²/25−(x−(0))²/24=1","(x−(1))²/25−(y−(0))²/24=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (0,0±6) وخطا التقارب y−(0)=±(6/4)(x−(0)).","(y−(0))²/36−(x−(0))²/16=1","(x−(0))²/36−(y−(0))²/16=1","(y−(0))²/36−(x−(1))²/16=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (0±7,0) وخطا التقارب y−(0)=±(5/7)(x−(0)).","(x−(0))²/49−(y−(0))²/25=1","(y−(0))²/49−(x−(0))²/25=1","(x−(1))²/49−(y−(0))²/25=1"),
        ("محطتان عند (±65,0)، والقيمة المطلقة لفرق بعدي نقطة عنهما 30. اكتب معادلة محلها.","(x−(0))²/225−(y−(0))²/4000=1","(y−(0))²/225−(x−(0))²/4000=1","(x−(0))²/4225−(y−(0))²/225=1"),
        ("محطتان عند (±75,0)، والقيمة المطلقة لفرق بعدي نقطة عنهما 70. اكتب معادلة محلها.","(x−(0))²/1225−(y−(0))²/4400=1","(y−(0))²/1225−(x−(0))²/4400=1","(x−(0))²/5625−(y−(0))²/1225=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (0,0±5) والبؤرتان (0,0±7).","(y−(0))²/25−(x−(0))²/24=1","(x−(0))²/25−(y−(0))²/24=1","(y−(0))²/25−(x−(1))²/24=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (0±4,0) والبؤرتان (0±6,0).","(x−(0))²/16−(y−(0))²/20=1","(y−(0))²/16−(x−(0))²/20=1","(x−(1))²/16−(y−(0))²/20=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (0±7,0) وخطا التقارب y−(0)=±(4/7)(x−(0)).","(x−(0))²/49−(y−(0))²/16=1","(y−(0))²/49−(x−(0))²/16=1","(x−(1))²/49−(y−(0))²/16=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (0,0±6) وخطا التقارب y−(0)=±(6/8)(x−(0)).","(y−(0))²/36−(x−(0))²/64=1","(x−(0))²/36−(y−(0))²/64=1","(y−(0))²/36−(x−(1))²/64=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (2±4,-4) والبؤرتان (2±5,-4).","(x−(2))²/16−(y−(-4))²/9=1","(y−(-4))²/16−(x−(2))²/9=1","(x−(3))²/16−(y−(-4))²/9=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (-6,3±3) والبؤرتان (-6,3±5).","(y−(3))²/9−(x−(-6))²/16=1","(x−(-6))²/9−(y−(3))²/16=1","(y−(3))²/9−(x−(-5))²/16=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (-3,-4±4) وخطا التقارب y−(-4)=±(4/6)(x−(-3)).","(y−(-4))²/16−(x−(-3))²/36=1","(x−(-3))²/16−(y−(-4))²/36=1","(y−(-4))²/16−(x−(-2))²/36=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (-1±3,5) وخطا التقارب y−(5)=±(7/3)(x−(-1)).","(x−(-1))²/9−(y−(5))²/49=1","(y−(5))²/9−(x−(-1))²/49=1","(x−(0))²/9−(y−(5))²/49=1"),
        ("محطتان عند (±70,0)، والقيمة المطلقة لفرق بعدي نقطة عنهما 50. اكتب معادلة محلها.","(x−(0))²/625−(y−(0))²/4275=1","(y−(0))²/625−(x−(0))²/4275=1","(x−(0))²/4900−(y−(0))²/625=1"),
        ("محطتان عند (±90,0)، والقيمة المطلقة لفرق بعدي نقطة عنهما 70. اكتب معادلة محلها.","(x−(0))²/1225−(y−(0))²/6875=1","(y−(0))²/1225−(x−(0))²/6875=1","(x−(0))²/8100−(y−(0))²/1225=1"),
        ("صنف 4x²−3y²=12.","قطع زائد","قطع ناقص","قطع مكافئ"),
        ("صنف 5x²+2y²=20.","قطع ناقص","قطع زائد","قطع مكافئ"),
        ("صنف −3x²−5y²=−15.","قطع ناقص","قطع زائد","قطع مكافئ"),
        ("صنف 3y²−2x²=6.","قطع زائد","قطع ناقص","قطع مكافئ"),
        ("صنف −4x²−7y²=−28.","قطع ناقص","قطع زائد","قطع مكافئ"),
        ("صنف 2x²+3y²=18.","قطع ناقص","قطع زائد","قطع مكافئ"),
        ("قطع زائد أفقي مركزه الأصل يمر بـ (4,0) و(5,3). اكتب معادلته.","(x−(0))²/16−(y−(0))²/16=1","(x−(0))²/16−(y−(0))²/9=1","(y−(0))²/16−(x−(0))²/16=1"),
        ("حدد خطي تقارب xy=9.","x=0 وy=0","y=x وy=−x","x=9 وy=9"),
        ("ما زاوية تقاطع خطي تقارب xy=9؟","90°","45°","0°"),
        ("محطتان عند (±110,0)، والقيمة المطلقة لفرق بعدي نقطة عنهما 60. اكتب معادلة محلها.","(x−(0))²/900−(y−(0))²/11200=1","(y−(0))²/900−(x−(0))²/11200=1","(x−(0))²/12100−(y−(0))²/900=1"),
        ("محطتان عند (±2000,0)، والقيمة المطلقة لفرق بعدي نقطة عنهما 3000. اكتب معادلة محلها.","(x−(0))²/2250000−(y−(0))²/1750000=1","(y−(0))²/2250000−(x−(0))²/1750000=1","(x−(0))²/4000000−(y−(0))²/2250000=1"),
        ("اكتب معادلة القطع الزائد إذا علمت المركز (0,0)، المحور القاطع أفقي طوله 2×7 والمرافق 2×9.","(x−(0))²/49−(y−(0))²/81=1","(y−(0))²/49−(x−(0))²/81=1","(x−(1))²/49−(y−(0))²/81=1"),
        ("اكتب معادلة القطع الزائد إذا علمت المركز (0,0)، المحور القاطع رأسي طوله 2×5 والمرافق 2×10.","(y−(0))²/25−(x−(0))²/100=1","(x−(0))²/25−(y−(0))²/100=1","(y−(0))²/25−(x−(1))²/100=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (2±3,-1) والبؤرتان (2±5,-1).","(x−(2))²/9−(y−(-1))²/16=1","(y−(-1))²/9−(x−(2))²/16=1","(x−(3))²/9−(y−(-1))²/16=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (-2,-1±5) والبؤرتان (-2,-1±7).","(y−(-1))²/25−(x−(-2))²/24=1","(x−(-2))²/25−(y−(-1))²/24=1","(y−(-1))²/25−(x−(-1))²/24=1"),
        ("اكتب معادلة القطع الزائد إذا علمت المركز (0,0)، المحور القاطع أفقي طوله 2×6 والمرافق 2×2.","(x−(0))²/36−(y−(0))²/4=1","(y−(0))²/36−(x−(0))²/4=1","(x−(1))²/36−(y−(0))²/4=1"),
        ("اكتب معادلة القطع الزائد إذا علمت المركز (0,0)، المحور القاطع رأسي طوله 2×8 والمرافق 2×5.","(y−(0))²/64−(x−(0))²/25=1","(x−(0))²/64−(y−(0))²/25=1","(y−(0))²/64−(x−(1))²/25=1"),
        ("أي رسم يناسب y²/36−x²/9=1: فرعان رأسيان رأساها (0,±6)، أم أفقيان رأساها (±6,0)؟","رأسيان عند (0,±6)","أفقيان عند (±6,0)","رأسيان عند (0,±3)"),
        ("عند ثبات b وتناقص a>0، ماذا يحدث لبعد البؤرتين عن المركز؟","يتناقص مقترباً من b.","يزداد بلا حد","يبقى ثابتاً"),
        ("ما محورا تماثل القطع الزائد؟","القاطع والمرافق","الأكبر والأصغر فقط","خطان متوازيان"),
        ("ما الخاصية الثابتة للقطع الزائد؟","القيمة المطلقة لفرق المسافتين إلى البؤرتين.","مجموع المسافتين","حاصل ضرب المسافتين"),
        ("اكتب معادلة القطع الزائد إذا علمت المركز (1,-2)، المحور القاطع أفقي طوله 2×4 والمرافق 2×3.","(x−(1))²/16−(y−(-2))²/9=1","(y−(-2))²/16−(x−(1))²/9=1","(x−(2))²/16−(y−(-2))²/9=1"),
        ("محطتان عند (±4,0)، والقيمة المطلقة لفرق بعدي نقطة عنهما 2. اكتب معادلة محلها.","(x−(0))²/1−(y−(0))²/15=1","(y−(0))²/1−(x−(0))²/15=1","(x−(0))²/16−(y−(0))²/1=1"),
        ("اكتب معادلة القطع الزائد إذا علمت الرأسان (0,0±4) والبؤرتان (0,0±5).","(y−(0))²/16−(x−(0))²/9=1","(x−(0))²/16−(y−(0))²/9=1","(y−(0))²/16−(x−(1))²/9=1"),
        ("إذا كانت البؤرتان عند (±13,0) والفرق الثابت 10، جد b².","144","194","25")
    ];
    private static int G11L85Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L85Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L85F){var(h,k,a,b,c,hor)=G11L85Data(p);string e=hor?$"(x−({h}))²/{a*a}−(y−({k}))²/{b*b}=1":$"(y−({k}))²/{a*a}−(x−({h}))²/{b*b}=1";return $"للقطع {e} أدخل إحداثيي المركز ثم الرأس ثم البؤرة على الجانب ذي الإحداثي الأكبر، ستة أعداد مفصولة بفاصلة منقوطة.";}
        var q=G11L85Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L85Bank.Length];var z=G11L85Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L85Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L85F)return string.Join(";",G11L85Values(p)); return (G11L85Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L85Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L85F){var a=G11L85Values(p);return z.Length==a.Length&&Enumerable.Range(0,a.Length).All(i=>UaeG10TrigScalar.Matches(a[i],1,z[i]));} return z.Length==1&&UaeG10TrigScalar.Matches(G11L85Rotation(p)+1,1,z[0]);}

    private const string G11L85F="uae.g11.unified.u13.l04.hyperbola_features";
    private static (int H,int K,int A,int B,int C,bool Hor) G11L85Data(IReadOnlyDictionary<string,int> p){int j=p["t"]%4+1;return(p["a"]-11,p["b"]-11,3*j,4*j,5*j,p["m"]%2==0);}
    private static int[] G11L85Values(IReadOnlyDictionary<string,int> p){var(h,k,a,b,c,hor)=G11L85Data(p);return [h,k,hor?h+a:h,hor?k:k+a,hor?h+c:h,hor?k:k+c];}


    private const string G11L86C="uae.g11.unified.u13.l05.conic_context";
    private static bool G11L86Supports(string? f)=>f==G11L86C || f==G11L86F;
    private static readonly (string Q,string A,string D1,string D2)[] G11L86Bank=[
        ("دون إكمال المربع، صنف القطع غير المنحل (73)x²+(-72)xy+(52)y²+(-72)x+(104)y+(16)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (-55)x²+(120)xy+(-20)y²+(230)x+(-160)y+(-231)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(0)y²+(-4)x+(1)y+(5)=0.","قطع مكافئ","دائرة","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (-55)x²+(120)xy+(-20)y²+(120)x+(-40)y+(-56)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (-55)x²+(120)xy+(-20)y²+(230)x+(-160)y+(-231)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (73)x²+(-72)xy+(52)y²+(-364)x+(248)y+(452)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(4)y²+(-2)x+(8)y+(-31)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(-4)y²+(-4)x+(-8)y+(-36)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(1)y²+(-6)x+(2)y+(-6)=0.","دائرة","قطع مكافئ","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(0)y²+(0)x+(1)y+(1)=0.","قطع مكافئ","دائرة","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (-55)x²+(120)xy+(-20)y²+(230)x+(-160)y+(-231)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (-55)x²+(120)xy+(-20)y²+(340)x+(-280)y+(-516)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (73)x²+(-72)xy+(52)y²+(-510)x+(320)y+(889)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (9)x²+(24)xy+(16)y²+(20)x+(35)y+(19)=0.","قطع مكافئ","دائرة","قطع ناقص"),
        ("مسار y=−(x−100)²/100+120؛ يبدأ الصعود عند x=0 وينتهي الهبوط عند الارتفاع الابتدائي. ما الإزاحة الأفقية؟","200 قدم","100 قدم","120 قدم"),
        ("ما أقصى ارتفاع للمسار y=−(x−100)²/100+120؟","120 قدم","100 قدم","20 قدم"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(0)y²+(-8)x+(1)y+(17)=0.","قطع مكافئ","دائرة","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(1)y²+(0)x+(2)y+(-15)=0.","دائرة","قطع مكافئ","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(-4)y²+(-2)x+(-8)y+(-39)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(4)y²+(-4)x+(8)y+(-28)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (73)x²+(-72)xy+(52)y²+(-510)x+(320)y+(889)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (-55)x²+(120)xy+(-20)y²+(560)x+(-520)y+(-1416)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(1)y²+(0)x+(2)y+(-15)=0.","دائرة","قطع مكافئ","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (-55)x²+(120)xy+(-20)y²+(230)x+(-160)y+(-231)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (73)x²+(-72)xy+(52)y²+(-364)x+(248)y+(452)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (-55)x²+(120)xy+(-20)y²+(450)x+(-400)y+(-911)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("أي قطع يناسب حدود شبكة لاسلكية ذات مدى ثابت من نقطة واحدة في مستوى؟","دائرة","قطع مكافئ","قطع ناقص"),
        ("أي قطع يناسب مسار مغلق بيضاوي على جهاز رياضي؟","قطع ناقص","دائرة","قطع مكافئ"),
        ("أي قطع يناسب محل نقاط فرق المسافتين عن برجين مقدار ثابت موجب؟","قطع زائد","دائرة","قطع مكافئ"),
        ("أي قطع يناسب ارتفاع كرة مع الزمن في نموذج تسارع ثابت؟","قطع مكافئ","دائرة","قطع ناقص"),
        ("كابل جسر مكافئ رأسه الأصل، ويعلو عند طرفيه بمقدار 100 م على بعد أفقي 250 م من المركز. اكتب المعادلة.","y=x²/625","y=x²/250","y=−x²/625"),
        ("ما مجموعة حلول 3x²+5y²=0؟","نقطة الأصل فقط","قطع ناقص غير منحل","دائرة نصف قطرها 3"),
        ("هل A=C وحده يكفي ليكون القطع دائرة؟","لا؛ يجب B=0 وتحقق نصف قطر حقيقي موجب.","نعم دائماً","لا يمكن أن تكون دائرة عند A=C"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(4)y²+(-2)x+(8)y+(-31)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(-4)y²+(-4)x+(-8)y+(-36)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(0)y²+(0)x+(1)y+(1)=0.","قطع مكافئ","دائرة","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(1)y²+(-2)x+(2)y+(-14)=0.","دائرة","قطع مكافئ","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(1)y²+(-6)x+(2)y+(-6)=0.","دائرة","قطع مكافئ","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(4)y²+(0)x+(8)y+(-32)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(-4)y²+(-2)x+(-8)y+(-39)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(0)y²+(-4)x+(1)y+(5)=0.","قطع مكافئ","دائرة","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(0)y²+(-6)x+(1)y+(10)=0.","قطع مكافئ","دائرة","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(4)y²+(0)x+(8)y+(-32)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(1)y²+(-2)x+(2)y+(-14)=0.","دائرة","قطع مكافئ","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(-4)y²+(-4)x+(-8)y+(-36)=0.","قطع زائد","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(0)y²+(-6)x+(1)y+(10)=0.","قطع مكافئ","دائرة","قطع ناقص"),
        ("دون إكمال المربع، صنف القطع غير المنحل (1)x²+(0)xy+(4)y²+(0)x+(8)y+(-32)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (73)x²+(-72)xy+(52)y²+(-364)x+(248)y+(452)=0.","قطع ناقص","دائرة","قطع مكافئ"),
        ("دون إكمال المربع، صنف القطع غير المنحل (9)x²+(24)xy+(16)y²+(2)x+(11)y+(8)=0.","قطع مكافئ","دائرة","قطع ناقص")
    ];
    private static int G11L86Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L86Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L86F){var(a,b,c,d,e,k)=G11L86Data(p);return $"للقطع غير المنحل ({a})x²+({b})xy+({c})y²+({d})x+({e})y+({k})=0 أدخل المميز B²−4AC ثم رقم النوع: 1 دائرة، 2 مكافئ، 3 ناقص، 4 زائد. افصل بفاصلة منقوطة.";}
        var q=G11L86Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L86Bank.Length];var z=G11L86Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L86Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L86F)return string.Join(";",G11L86Values(p)); return (G11L86Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L86Verify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var z=G11RtSlots(raw);
        if(f==G11L86F)
        {
            var a=G11L86Values(p);
            // A discriminant can be several million even with bounded input coefficients.
            return z.Length==2&&G11LargeExactMatches(z[0],a[0],1)&&G11LargeExactMatches(z[1],a[1],1);
        }
        return z.Length==1&&UaeG10TrigScalar.Matches(G11L86Rotation(p)+1,1,z[0]);
    }

    private const string G11L86F="uae.g11.unified.u13.l05.discriminant_classification";
    private static (int A,int B,int C,int D,int E,int K) G11L86Data(IReadOnlyDictionary<string,int> p){
        int j=p["a"],t=p["m"]%4;
        return t switch{0=>(j,0,j,0,0,-25*j),1=>(9*j,24*j,16*j,-4,3,0),2=>(73*j,-48*j,52*j,0,0,-100*j),_=>(-55*j,120*j,-20*j,0,0,-100*j)};
    }
    private static int[] G11L86Values(IReadOnlyDictionary<string,int> p){var(a,b,c,_,_,_)=G11L86Data(p);int d=b*b-4*a*c;return [d,d>0?4:d==0?2:a==c&&b==0?1:3];}


    private const string G11L87C="uae.g11.unified.u13.l06.nonlinear_context";
    private static bool G11L87Supports(string? f)=>f==G11L87C || f==G11L87F || f==G11L87M;
    private static readonly (string Q,string A,string D1,string D2)[] G11L87Bank=[
        ("ارتفاعان h₁=−5t²+30t+10 وh₂=−5t²+10t+50. متى يتساويان؟","2 ثانية","4 ثوان","1 ثانية"),
        ("عند t=2، ما ارتفاع الجسمين h₁=−5t²+30t+10 وh₂=−5t²+10t+50؟","50 م","40 م","70 م"),
        ("عرض S=p²+8p وطلب D=−p²+28p. حدد سعر التوازن الموجب.","10","20","5"),
        ("ملعب إهليلجي x²/10000+y²/2500≤1. جهاز اتصال مداه 80 م. هل يكفي لربط أي نقطتين في الملعب؟","لا؛ المسافة بين (−100,0) و(100,0) تساوي 200 م.","نعم؛ لأن العرض 50","نعم؛ لأن المركز في الأصل"),
        ("متى يتساوى h₁=−5t²+20t+10 وh₂=−5t²+10t+30؟","2 ثانية","1","4"),
        ("ما الارتفاع المشترك عند t=2 في h₁=−5t²+20t+10؟","30","10","50"),
        ("هل (2,1) يحل x²+y²≤9 وy≥|x|−2؟","نعم","لا؛ الأولى فقط","لا؛ الثانية فقط")
    ];
    private static int G11L87Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L87Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L87F){var d=G11L87Data(p);int a=d[0],b=d[1],m=d[2],t=d[3];string taskData=p["m"]%2==0?$"y=({m})x+({t})، y=x²+({m+a-b})x+({t-a*b})":$"x²+y²={a*a+b*b}، x²−y²={a*a-b*b}";return $"حل النظام {taskData}. أدخل جميع الأزواج x ثم y مرتبة تصاعدياً حسب x ثم y، مفصولة بفاصلة منقوطة.";}
    if(f==G11L87M){var d=G11L87Data(p);return $"هل النقطة ({d[0]-3},{d[1]-3}) تحقق x²+y²≤{(2+p["t"]%4)*(2+p["t"]%4)} وy≥|x|−1؟ أدخل 1 لنعم و0 للا.";}
        var q=G11L87Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L87Bank.Length];var z=G11L87Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L87Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L87F)return string.Join(";",G11L87Values(p)); if(f==G11L87M)return G11L87Member(p).ToString(CultureInfo.InvariantCulture); return (G11L87Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L87Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L87F){var a=G11L87Values(p);return z.Length==a.Length&&Enumerable.Range(0,a.Length).All(i=>UaeG10TrigScalar.Matches(a[i],1,z[i]));} if(f==G11L87M)return z.Length==1&&UaeG10TrigScalar.Matches(G11L87Member(p),1,z[0]); return z.Length==1&&UaeG10TrigScalar.Matches(G11L87Rotation(p)+1,1,z[0]);}

    private const string G11L87F="uae.g11.unified.u13.l06.intersections_exact",G11L87M="uae.g11.unified.u13.l06.inequality_membership";
    private static int[] G11L87Data(IReadOnlyDictionary<string,int> p){
        int a=1+p["a"]%5,b=1+p["b"]%5,m=p["m"]%3-1,t=p["t"]%5-2;
        return [a,b,m,t];
    }
    private static int[] G11L87Values(IReadOnlyDictionary<string,int> p){
        var d=G11L87Data(p);int a=d[0],b=d[1],m=d[2],t=d[3];
        return p["m"]%2==0?[-a,-m*a+t,b,m*b+t]:[-a,-b,-a,b,a,-b,a,b];
    }
    private static int G11L87Member(IReadOnlyDictionary<string,int> p){
        var d=G11L87Data(p);int x=d[0]-3,y=d[1]-3,r=2+p["t"]%4;
        return x*x+y*y<=r*r&&y>=Math.Abs(x)-1?1:0;
    }


    private const string G11L88C="uae.g11.unified.u13.l07.rotation_context";
    private static bool G11L88Supports(string? f)=>f==G11L88C || f==G11L88F;
    private static readonly (string Q,string A,string D1,string D2)[] G11L88Bank=[
        ("جد زاوية دوران المحاور الرئيسية في 5x²+12xy−3y²=40 لأقرب درجة.","28° تقريباً","56°","62°"),
        ("قطع ناقص غير دائري دُوّر 40° عكس عقارب الساعة. ما أصغر دوران إضافي موجب يعيد المحاور موازية للمحاور الأصلية؟","50°","40°","140°"),
        ("هل x²+4xy+6y²+2x−3y=10 قطع مكافئ أم ناقص غير منحل؟","قطع ناقص","قطع مكافئ","قطع زائد"),
        ("هل كل زاوية دوران محاور زاوية حادة بالضرورة؟","لا؛ يمكن أن تكون صفراً أو قائمة أو غير ذلك. عند اختيار إزالة xy يمكن اختيار ممثل ضمن مدى مناسب.","نعم دائماً","لا توجد زوايا حادة"),
        ("هل Δ=0 يكفي دائماً لضمان قطع مكافئ غير منحل؟","لا؛ x²=0 مستقيم مضاعف، وx²=1 مستقيمان متوازيان.","نعم دون شروط","يعني دائرة دائماً"),
        ("إذا A=7,B=0,C=3، هل يلزم دوران المحاور لحذف xy؟","لا","نعم، 45° دائماً","نعم، 30° دائماً")
    ];
    private static int G11L88Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L88Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L88F){var d=G11L88Data(p);return $"عند تدوير المحاور 45° في ({d[0]})x²+({d[1]})xy+({d[2]})y²=20، أدخل معاملات x′² ثم x′y′ ثم y′² دون ضرب إضافي، مفصولة بفاصلة منقوطة.";}
        var q=G11L88Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L88Bank.Length];var z=G11L88Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L88Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L88F)return string.Join(";",G11L88Values(p)); return (G11L88Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L88Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L88F){var a=G11L88Values(p);return z.Length==a.Length&&Enumerable.Range(0,a.Length).All(i=>UaeG10TrigScalar.Matches(a[i],1,z[i]));} return z.Length==1&&UaeG10TrigScalar.Matches(G11L88Rotation(p)+1,1,z[0]);}

    private const string G11L88F="uae.g11.unified.u13.l07.rotated_coefficients";
    private static int[] G11L88Data(IReadOnlyDictionary<string,int> p){
        int a=1+p["a"]%7,c=1+p["b"]%7,b=p["m"]%2==0?2*(p["t"]%5+1):-2*(p["t"]%5+1);
        return [2*a,b,2*c];
    }
    private static int[] G11L88Values(IReadOnlyDictionary<string,int> p){
        var d=G11L88Data(p);return [ (d[0]+d[1]+d[2])/2,d[2]-d[0],(d[0]-d[1]+d[2])/2];
    }


    private const string G11L89C="uae.g11.unified.u13.l08.parametric_context";
    private static bool G11L89Supports(string? f)=>f==G11L89C || f==G11L89F;
    private static readonly (string Q,string A,string D1,string D2)[] G11L89Bank=[
        ("احذف الوسيط من x=(-2)t+(0)، y=(1)t²+(3)، وحدد المنحنى ومجاله.","y=(1/4)(x−(0))²+(3)","y=(1)(x−(0))²+(3)","y=(-1/4)(x−(0))²+(3)"),
        ("احذف الوسيط من y=(3)t+(0)، x=(1)t²+(-4)، وحدد المنحنى ومجاله.","x=(1/9)(y−(0))²+(-4)","x=(1)(y−(0))²+(-4)","x=(-1/9)(y−(0))²+(-4)"),
        ("احذف t من x=2/√t، y=1+1/t.","y=1+x²/4، x>0","y=1+x²/4، x∈ℝ","y=1+4x²، x>0"),
        ("احذف t من x=√(t+9)، y=1/t.","y=1/(x²−9)، x≥0، x≠3","y=1/(x²−9)، x∈ℝ","y=1/(x²+9)، x≥0"),
        ("احذف الوسيط من x=3cos t، y=5sin t، ثم حدد الاتجاه على 0≤t≤2π.","x²/9+y²/25=1؛ عكس عقارب الساعة","x²/9+y²/25=1؛ مع عقارب الساعة","x²/3+y²/5=1"),
        ("احذف الوسيط من x=4sin t، y=7cos t، ثم حدد الاتجاه على 0≤t≤2π.","x²/16+y²/49=1؛ مع عقارب الساعة","x²/16+y²/49=1؛ عكس عقارب الساعة","x²/4+y²/7=1"),
        ("احذف الوسيط من x=(3)t+(-4)، y=(1)t²+(5)، وحدد المنحنى ومجاله.","y=(1/9)(x−(-4))²+(5)","y=(1)(x−(-4))²+(5)","y=(-1/9)(x−(-4))²+(5)"),
        ("احذف الوسيط من x=(2)t+(7)، y=(1)t²+(-6)، وحدد المنحنى ومجاله.","y=(1/4)(x−(7))²+(-6)","y=(1)(x−(7))²+(-6)","y=(-1/4)(x−(7))²+(-6)"),
        ("احذف الوسيط من y=(4)t+(0)، x=(1)t²+(-3)، وحدد المنحنى ومجاله.","x=(1/16)(y−(0))²+(-3)","x=(1)(y−(0))²+(-3)","x=(-1/16)(y−(0))²+(-3)"),
        ("احذف الوسيط من y=(-3)t+(2)، x=(1)t²+(1)، وحدد المنحنى ومجاله.","x=(1/9)(y−(2))²+(1)","x=(1)(y−(2))²+(1)","x=(-1/9)(y−(2))²+(1)"),
        ("احذف الوسيط من x=(-2)t+(-3)، y=(3)t²+(0)، وحدد المنحنى ومجاله.","y=(3/4)(x−(-3))²+(0)","y=(3)(x−(-3))²+(0)","y=(-3/4)(x−(-3))²+(0)"),
        ("احذف الوسيط من x=(4)t+(-1)، y=(2)t²+(7)، وحدد المنحنى ومجاله.","y=(1/8)(x−(-1))²+(7)","y=(2)(x−(-1))²+(7)","y=(-1/8)(x−(-1))²+(7)"),
        ("احذف الوسيط من y=(2)t+(5)، x=(4)t²+(0)، وحدد المنحنى ومجاله.","x=(1)(y−(5))²+(0)","x=(4)(y−(5))²+(0)","x=(-1)(y−(5))²+(0)"),
        ("احذف الوسيط من x=(2)t+(3)، y=(2)t²+(-5)، وحدد المنحنى ومجاله.","y=(1/2)(x−(3))²+(-5)","y=(2)(x−(3))²+(-5)","y=(-1/2)(x−(3))²+(-5)"),
        ("احذف الوسيط من x=4cos t، y=6sin t، ثم حدد الاتجاه على 0≤t≤2π.","x²/16+y²/36=1؛ عكس عقارب الساعة","x²/16+y²/36=1؛ مع عقارب الساعة","x²/4+y²/6=1"),
        ("احذف الوسيط من x=5sin t، y=2cos t، ثم حدد الاتجاه على 0≤t≤2π.","x²/25+y²/4=1؛ مع عقارب الساعة","x²/25+y²/4=1؛ عكس عقارب الساعة","x²/5+y²/2=1"),
        ("احذف الوسيط من x=7cos t، y=3sin t، ثم حدد الاتجاه على 0≤t≤2π.","x²/49+y²/9=1؛ عكس عقارب الساعة","x²/49+y²/9=1؛ مع عقارب الساعة","x²/7+y²/3=1"),
        ("احذف الوسيط من x=4cos t، y=4sin t، ثم حدد الاتجاه على 0≤t≤2π.","x²/16+y²/16=1؛ عكس عقارب الساعة","x²/16+y²/16=1؛ مع عقارب الساعة","x²/4+y²/4=1"),
        ("احذف الوسيط من x=6sin t، y=1cos t، ثم حدد الاتجاه على 0≤t≤2π.","x²/36+y²/1=1؛ مع عقارب الساعة","x²/36+y²/1=1؛ عكس عقارب الساعة","x²/6+y²/1=1"),
        ("احذف الوسيط من x=3cos t، y=8sin t، ثم حدد الاتجاه على 0≤t≤2π.","x²/9+y²/64=1؛ عكس عقارب الساعة","x²/9+y²/64=1؛ مع عقارب الساعة","x²/3+y²/8=1"),
        ("احذف الوسيط من x=9sin t، y=7cos t، ثم حدد الاتجاه على 0≤t≤2π.","x²/81+y²/49=1؛ مع عقارب الساعة","x²/81+y²/49=1؛ عكس عقارب الساعة","x²/9+y²/7=1"),
        ("احذف الوسيط من x=1sin t، y=5cos t، ثم حدد الاتجاه على 0≤t≤2π.","x²/1+y²/25=1؛ مع عقارب الساعة","x²/1+y²/25=1؛ عكس عقارب الساعة","x²/1+y²/5=1"),
        ("كرة سرعتها 60 قدم/ث بزاوية 45° من الأرض، g=32 قدم/ث². هل تتجاوز عارضة ارتفاعها 12 قدماً عند x=90 قدماً؟","نعم؛ y=18 قدماً","لا؛ y=8","لا؛ y=0"),
        ("عند vx=16 م/ث، متى تبلغ x=12 م؟","0.75 ثانية","1.5 ثانية","0.5 ثانية"),
        ("للدحروجة x=t−sin t، y=1−cos t، ما البعد بين نقطتي تماس متتاليتين مع محور x؟","2π","π","4π"),
        ("ما أقصى ارتفاع لدحروجة نصف قطرها r؟","2r","r","πr"),
        ("احذف الوسيط من x=4cos t، y=8sin t، ثم حدد الاتجاه على 0≤t≤2π.","x²/16+y²/64=1؛ عكس عقارب الساعة","x²/16+y²/64=1؛ مع عقارب الساعة","x²/4+y²/8=1"),
        ("احذف t من x=t+4، y=3t−2.","y=3x−14","y=3x+10","y=x−14"),
        ("احذف الوسيط من x=(3)t+(0)، y=(1)t²+(-1)، وحدد المنحنى ومجاله.","y=(1/9)(x−(0))²+(-1)","y=(1)(x−(0))²+(-1)","y=(-1/9)(x−(0))²+(-1)"),
        ("احذف الوسيط من y=(3)t+(1)، x=(1)t²+(-2)، وحدد المنحنى ومجاله.","x=(1/9)(y−(1))²+(-2)","x=(1)(y−(1))²+(-2)","x=(-1/9)(y−(1))²+(-2)"),
        ("إذا x=2t−1 وy=t²+3، ما النقطة عند t=2؟","(3,7)","(7,3)","(3,5)"),
        ("احذف t من x=√t، y=t+2.","y=x²+2، x≥0","y=x²+2، x∈ℝ","y=x+2"),
        ("إذا x=10t وy=20t−5t² من الأرض، فما المدى عند العودة للأرض؟","40","20","80")
    ];
    private static int G11L89Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L89Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L89F){int a=1+p["a"]%5,b=p["b"]-11,t=p["t"]%7-3,k=p["m"]%3+1;return $"إذا x=({a})t+({b}) وy=({k})t²−({b})، أوجد x ثم y عند t={t}، مفصولين بفاصلة منقوطة.";}
        var q=G11L89Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L89Bank.Length];var z=G11L89Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L89Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L89F)return string.Join(";",G11L89Values(p)); return (G11L89Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L89Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L89F){var a=G11L89Values(p);return z.Length==a.Length&&Enumerable.Range(0,a.Length).All(i=>UaeG10TrigScalar.Matches(a[i],1,z[i]));} return z.Length==1&&UaeG10TrigScalar.Matches(G11L89Rotation(p)+1,1,z[0]);}

    private const string G11L89F="uae.g11.unified.u13.l08.parametric_point";
    private static int[] G11L89Values(IReadOnlyDictionary<string,int> p){
        int a=1+p["a"]%5,b=p["b"]-11,t=p["t"]%7-3,k=p["m"]%3+1;
        return [a*t+b,k*t*t-b];
    }


    private const string G11L90C="uae.g11.unified.u14.l01.vector_geometry_context";
    private static bool G11L90Supports(string? f)=>f==G11L90C || f==G11L90F;
    private static readonly (string Q,string A,string D1,string D2)[] G11L90Bank=[
        ("صنف الكمية: سرعة سيارة 45 كم/س دون اتجاه.","كمية عددية","متجه","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: إزاحة 12 م نحو الشرق.","متجه","كمية عددية","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: قوة وزن جسم نحو الأسفل.","متجه","كمية عددية","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: سرعة 60 كم/س نحو جنوب الشرق.","متجه","كمية عددية","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: سرعة هبوط رأسية 15 م/ث.","متجه","كمية عددية","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: مقدار قوة الشد 30 نيوتن فقط.","كمية عددية","متجه","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: مقدار قوة 100 N.","كمية عددية","متجه","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: سرعة رياح 25 عقدة دون اتجاه.","كمية عددية","متجه","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: حيوان يتحرك 12 م/ث غرباً.","متجه","كمية عددية","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: سرعة كرة 70 كم/س دون اتجاه.","كمية عددية","متجه","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: كتلة جسم 5 kg.","كمية عددية","متجه","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: سرعة حجر 20 م/ث رأسياً إلى أعلى.","متجه","كمية عددية","لا يمكن وصفها بأي منهما"),
        ("مع ثبات مقدار القوتين المتماثلتين، ماذا يحدث للمحصلة عند تقليل الزاوية من 30° إلى 10°؟","تزداد","تقل","تبقى ثابتة"),
        ("ما إحداثيا نهاية k·a إذا كان ذيل a الأصل ونهايته (x,y)؟","(kx,ky)","(x+k,y+k)","(x/k,y/k)"),
        ("احسب مقدار كل شد في الحالة السابقة.","98 N","49 N","196 N"),
        ("متى a+b=a؟","عندما b=0","عندما b=a≠0","عندما b=−a≠0"),
        ("صنف الكمية: سرعة 40 كم/س شرقاً.","متجه","كمية عددية","لا يمكن وصفها بأي منهما"),
        ("صنف الكمية: سرعة 4 م/ث فقط.","كمية عددية","متجه","لا يمكن وصفها بأي منهما"),
        ("أي كمية متجهة: كتلة 4 kg، زمن 3 s، إزاحة 5 m شمالاً؟","إزاحة 5 m شمالاً","كتلة 4 kg","زمن 3 s"),
        ("محصلة 3 وحدات شرقاً و4 شمالاً، ما مقدارها؟","5","7","1"),
        ("قوة 10 N بزاوية 60° مع الأفقي الموجب. ما مركبتها الأفقية؟","5 N","10 N","5√3 N")
    ];
    private static int G11L90Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L90Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L90F){var d=G11L90Data(p);return $"على شبكة، ينتقل السهم الأول ({d[0]},{d[1]}) ثم الثاني ({d[2]},{d[3]}). أوجد الإزاحة الأفقية والرأسية للمحصلة، عددين مفصولين بفاصلة منقوطة.";}
        var q=G11L90Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L90Bank.Length];var z=G11L90Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L90Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L90F)return string.Join(";",G11L90Values(p)); return (G11L90Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L90Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L90F){var a=G11L90Values(p);return z.Length==a.Length&&Enumerable.Range(0,a.Length).All(i=>UaeG10TrigScalar.Matches(a[i],1,z[i]));} return z.Length==1&&UaeG10TrigScalar.Matches(G11L90Rotation(p)+1,1,z[0]);}

    private const string G11L90F="uae.g11.unified.u14.l01.vector_resultant_components";
    private static int[] G11L90Data(IReadOnlyDictionary<string,int> p){
        int a=p["a"]%7+1,b=p["b"]%7+1,t=p["t"]%5+1;
        return [a,p["m"]%2==0?b:-b,-t,p["m"]%3==0?-2*t:2*t];
    }
    private static int[] G11L90Values(IReadOnlyDictionary<string,int> p){
        var d=G11L90Data(p);return [d[0]+d[2],d[1]+d[3]];
    }


    private const string G11L91C="uae.g11.unified.u14.l02.vector_coordinate_context";
    private static bool G11L91Supports(string? f)=>f==G11L91C || f==G11L91F || f==G11L91U;
    private static readonly (string Q,string A,string D1,string D2)[] G11L91Bank=[
        ("قارب سرعته بالنسبة للماء 4 كم/س عمودياً على الشاطئ، والتيار 3 كم/س موازياً للشاطئ. ما سرعته بالنسبة للأرض؟","5 كم/س","7 كم/س","1 كم/س"),
        ("هل المتجه من (2,4) إلى (5,8) والمتجه من (-4,-3) إلى (-1,1) متكافئان؟","متكافئان","غير متكافئين","لا يمكن تحديد ذلك"),
        ("هل المتجه من (-3,-4) إلى (-7,1) والمتجه من (3,-2) إلى (0,3) متكافئان؟","غير متكافئين","متكافئان","لا يمكن تحديد ذلك"),
        ("هل المتجه من (2,-2) إلى (1,-8) والمتجه من (9,6) إلى (8,0) متكافئان؟","متكافئان","غير متكافئين","لا يمكن تحديد ذلك"),
        ("نهر عرضه 120 م، قارب يتجه عمودياً على الشاطئ بسرعة 2 م/ث في الماء، والتيار 1.5 م/ث مواز للشاطئ. ما السرعة الأرضية؟","2.5 م/ث","3.5 م/ث","0.5 م/ث"),
        ("إذا كان a وb غير صفريين ومتوازيين، ما العلاقة بينهما؟","b=ka لبعض k≠0","b=a دائماً","a+b=0 دائماً"),
        ("إذا ثبتت نقطة البداية A ومقدار المتجه r>0 فقط، صف المحل الهندسي لنهايته.","دائرة مركزها A ونصف قطرها r","مستقيم يمر بـ A","نقطة A فقط"),
        ("هل مقدار متجه من (−1,2) إلى (2,−2) هو (3,−4)؟","لا؛ هذه مركباته، ومقداره 5.","نعم، المقدار زوج مرتب","المقدار −5"),
        ("لمتجه غير صفري v، اختر متجه الوحدة الذي له اتجاهه.","v/|v|","|v|v","−v/|v|")
    ];
    private static int G11L91Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L91Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L91F){var d=G11L91Data(p);string taskData=(p["m"]%3) switch{0=>$"أوجد مركبتي المتجه من A({d[0]},{d[1]}) إلى B({d[2]},{d[3]})",1=>$"إذا a=({d[0]},{d[1]}) وb=({d[2]},{d[3]})، أوجد a+{d[4]}b",_=>$"إذا a=({d[0]},{d[1]}) وb=({d[2]},{d[3]})، أوجد a−{d[4]}b"};return taskData+". أدخل المركبة الأفقية ثم الرأسية مفصولتين بفاصلة منقوطة.";}
    if(f==G11L91U){var(x,y,r)=G11L91Unit(p);return $"أوجد متجه الوحدة في اتجاه ({x},{y}). أدخل مركبتيه ككسرين مفصولين بفاصلة منقوطة.";}
        var q=G11L91Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L91Bank.Length];var z=G11L91Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L91Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L91F)return string.Join(";",G11L91Values(p)); if(f==G11L91U){var(x,y,r)=G11L91Unit(p);return $"{x}/{r};{y}/{r}";} return (G11L91Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L91Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L91F){var a=G11L91Values(p);return z.Length==a.Length&&Enumerable.Range(0,a.Length).All(i=>UaeG10TrigScalar.Matches(a[i],1,z[i]));} if(f==G11L91U){var(x,y,r)=G11L91Unit(p);return z.Length==2&&UaeG10TrigScalar.Matches(x,r,z[0])&&UaeG10TrigScalar.Matches(y,r,z[1]);} return z.Length==1&&UaeG10TrigScalar.Matches(G11L91Rotation(p)+1,1,z[0]);}

    private const string G11L91F="uae.g11.unified.u14.l02.vector_coordinate_operations",G11L91U="uae.g11.unified.u14.l02.vector_unit_exact";
    private static int[] G11L91Data(IReadOnlyDictionary<string,int> p){
        int a=p["a"]-11,b=p["b"]-11,c=p["t"]%9-4,d=p["m"]%2==0?3:-3,k=p["m"]%3+2;
        return [a,b,c,d,k];
    }
    private static int[] G11L91Values(IReadOnlyDictionary<string,int> p){
        var d=G11L91Data(p);return (p["m"]%3) switch{0=>[d[2]-d[0],d[3]-d[1]],1=>[d[0]+d[4]*d[2],d[1]+d[4]*d[3]],_=>[d[0]-d[4]*d[2],d[1]-d[4]*d[3]]};
    }
    private static (int X,int Y,int R) G11L91Unit(IReadOnlyDictionary<string,int> p){
        var q=new[]{(3,4,5),(5,12,13),(8,15,17),(7,24,25)}[p["t"]%4];int k=p["a"]%4+1;
        return (q.Item1*k*(p["m"]%2==0?1:-1),q.Item2*k*(p["b"]%2==0?1:-1),q.Item3*k);
    }


    private const string G11L92C="uae.g11.unified.u14.l03.dot_context";
    private static bool G11L92Supports(string? f)=>f==G11L92C || f==G11L92F || f==G11L92P;
    private static readonly (string Q,string A,string D1,string D2)[] G11L92Bank=[
        ("صنف علاقة (-3,4) و(8,6).","متعامدان","متوازيان","لا هذا ولا ذاك"),
        ("صنف علاقة (-2,-5) و(3,4).","لا هذا ولا ذاك","متعامدان","متوازيان"),
        ("صنف علاقة (4,6) و(-12,-18).","متوازيان","متعامدان","لا هذا ولا ذاك"),
        ("إذا u=(secθ,cscθ) وv=(cscθ,−secθ)، حيث الدوال معرفة، فما العلاقة؟","متعامدان","متوازيان","متكافئان"),
        ("هل (u·v)·w عملية تجميعية صحيحة للضرب النقطي؟","لا؛ u·v عدد وليس متجهاً.","نعم دائماً","نعم إذا كانت المتجهات غير صفرية"),
        ("إذا u·v=0 وv≠0، فما مسقط u على v؟","(0,0)","u","v"),
        ("قوة مقدارها 20 N عمودية على إزاحة 5 m. ما الشغل؟","0 J","100 J","25 J")
    ];
    private static int G11L92Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L92Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L92F||f==G11L92P){var d=G11L92Data(p);return f==G11L92F?$"إذا u=({d[0]},{d[1]}) وv=({d[2]},{d[3]})، أوجد u·v.":$"إذا u=({d[0]},{d[1]}) وv=({d[2]},{d[3]})، أوجد مركبتي مسقط u على v ككسرين مفصولين بفاصلة منقوطة.";}
        var q=G11L92Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L92Bank.Length];var z=G11L92Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L92Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L92F||f==G11L92P){var d=G11L92Data(p);int z=d[0]*d[2]+d[1]*d[3],n=d[2]*d[2]+d[3]*d[3];return f==G11L92F?z.ToString(CultureInfo.InvariantCulture):$"{z*d[2]}/{n};{z*d[3]}/{n}";} return (G11L92Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L92Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L92F||f==G11L92P){var d=G11L92Data(p);int a=d[0]*d[2]+d[1]*d[3],n=d[2]*d[2]+d[3]*d[3];return f==G11L92F?z.Length==1&&UaeG10TrigScalar.Matches(a,1,z[0]):z.Length==2&&UaeG10TrigScalar.Matches(a*d[2],n,z[0])&&UaeG10TrigScalar.Matches(a*d[3],n,z[1]);} return z.Length==1&&UaeG10TrigScalar.Matches(G11L92Rotation(p)+1,1,z[0]);}

    private const string G11L92F="uae.g11.unified.u14.l03.dot_exact",G11L92P="uae.g11.unified.u14.l03.projection_exact";
    private static int[] G11L92Data(IReadOnlyDictionary<string,int> p){
        int a=p["a"]-11,b=p["b"]-11,c=p["t"]%5+1,d=p["m"]%2==0?c:-c;return [a,b,c,d];
    }


    private const string G11L93C="uae.g11.unified.u14.l04.space_context";
    private static bool G11L93Supports(string? f)=>f==G11L93C || f==G11L93F || f==G11L93D;
    private static readonly (string Q,string A,string D1,string D2)[] G11L93Bank=[
        ("صنف مثلث الرؤوس (2,1,2)، (4,-1,1)، (0,3,1) بحسب أطوال أضلاعه.","متساوي الساقين","متساوي الأضلاع","مختلف الأضلاع"),
        ("صنف مثلث الرؤوس (3,3,4)، (3,5,4)، (3,3,6) بحسب أطوال أضلاعه.","متساوي الساقين","متساوي الأضلاع","مختلف الأضلاع"),
        ("صنف مثلث الرؤوس (-1,3,2)، (2,4,1)، (0,-5,5) بحسب أطوال أضلاعه.","مختلف الأضلاع","متساوي الأضلاع","متساوي الساقين"),
        ("صنف مثلث الرؤوس (-3/2,4,5)، (1,8,15)، (3,13,5) بحسب أطوال أضلاعه.","مختلف الأضلاع","متساوي الأضلاع","متساوي الساقين"),
        ("في أي مستوى تقع النقطة (2,−3,0)؟","xy","xz","yz")
    ];
    private static int G11L93Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L93Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L93F||f==G11L93D){var taskData=G11L93Data(p);return $"للنقطتين A({taskData[0]},{taskData[1]},{taskData[2]}) وB({taskData[3]},{taskData[4]},{taskData[5]})، "+(f==G11L93F?"أوجد مركبات AB الثلاث مفصولة بفاصلة منقوطة.":"أوجد مربع المسافة بينهما.");}
        var q=G11L93Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L93Bank.Length];var z=G11L93Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L93Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L93F||f==G11L93D){var q=G11L93Data(p);int a=q[3]-q[0],b=q[4]-q[1],c=q[5]-q[2];return f==G11L93F?$"{a};{b};{c}":(a*a+b*b+c*c).ToString(CultureInfo.InvariantCulture);} return (G11L93Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L93Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L93F||f==G11L93D){var q=G11L93Data(p);int a=q[3]-q[0],b=q[4]-q[1],c=q[5]-q[2];return f==G11L93F?z.Length==3&&UaeG10TrigScalar.Matches(a,1,z[0])&&UaeG10TrigScalar.Matches(b,1,z[1])&&UaeG10TrigScalar.Matches(c,1,z[2]):z.Length==1&&UaeG10TrigScalar.Matches(a*a+b*b+c*c,1,z[0]);} return z.Length==1&&UaeG10TrigScalar.Matches(G11L93Rotation(p)+1,1,z[0]);}

    private const string G11L93F="uae.g11.unified.u14.l04.space_components",G11L93D="uae.g11.unified.u14.l04.space_distance_squared";
    private static int[] G11L93Data(IReadOnlyDictionary<string,int> p){
        int a=p["a"]-11,b=p["b"]-11,c=p["t"]%9-4,d=p["m"]%5+1;
        return [a,b,c,a+d,b-d,c+2*d];
    }


    private const string G11L94C="uae.g11.unified.u14.l05.cross_context";
    private static bool G11L94Supports(string? f)=>f==G11L94C || f==G11L94F || f==G11L94D;
    private static readonly (string Q,string A,string D1,string D2)[] G11L94Bank=[
        ("هل النقاط (-1,6,6)،(-3,8,10)،(-5,10,14) على استقامة واحدة؟","على استقامة واحدة","ليست على استقامة واحدة","لا يمكن تحديدها"),
        ("هل النقاط (10,7,-1)،(16,5,-6)،(7,10,4) على استقامة واحدة؟","ليست على استقامة واحدة","على استقامة واحدة","لا يمكن تحديدها"),
        ("صنف (2,-8,6) و(3,-12,9) من حيث التوازي.","متوازيان","غير متوازيين","لا يمكن تحديد ذلك"),
        ("صنف (6,3,-6) و(-4,-2,3) من حيث التوازي.","غير متوازيين","متوازيان","لا يمكن تحديد ذلك"),
        ("صنف (-3/2,3/4,-9/8) و(-4,2,-3) من حيث التوازي.","متوازيان","غير متوازيين","لا يمكن تحديد ذلك"),
        ("جسمان ينتقلان في زمن متساوٍ بمتجهي إزاحة (6,−8,12) و(3,−4,6). هل المساران متوازيان؟","نعم","لا؛ لأن المقدارين مختلفان","لا يمكن معرفة التوازي"),
        ("قارن اختبار التوازي واختبار التعامد لمتجهين غير صفريين.","التوازي: u×v=0؛ التعامد: u·v=0.","التوازي: u·v=0؛ التعامد: u×v=0","كلاهما u·v=0"),
        ("إذا كان الضرب الثلاثي القياسي −24، فما الحجم؟","24","−24","0")
    ];
    private static int G11L94Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L94Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L94F||f==G11L94D){var taskData=G11L94Data(p);return $"إذا u=({taskData[0]},{taskData[1]},{taskData[2]}) وv=({taskData[3]},{taskData[4]},{taskData[5]})، "+(f==G11L94F?"أوجد مركبات u×v مفصولة بفاصلة منقوطة.":"أوجد u·v.");}
        var q=G11L94Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L94Bank.Length];var z=G11L94Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L94Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L94F||f==G11L94D){var q=G11L94Data(p);return f==G11L94F?string.Join(";",G11L94Cross(q)):(q[0]*q[3]+q[1]*q[4]+q[2]*q[5]).ToString(CultureInfo.InvariantCulture);} return (G11L94Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L94Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L94F||f==G11L94D){var q=G11L94Data(p);var a=G11L94Cross(q);return f==G11L94F?z.Length==3&&Enumerable.Range(0,3).All(i=>UaeG10TrigScalar.Matches(a[i],1,z[i])):z.Length==1&&UaeG10TrigScalar.Matches(q[0]*q[3]+q[1]*q[4]+q[2]*q[5],1,z[0]);} return z.Length==1&&UaeG10TrigScalar.Matches(G11L94Rotation(p)+1,1,z[0]);}

    private const string G11L94F="uae.g11.unified.u14.l05.cross_exact",G11L94D="uae.g11.unified.u14.l05.triple_dot_exact";
    private static int[] G11L94Data(IReadOnlyDictionary<string,int> p){
        int a=p["a"]%7+1,b=p["b"]%7-3,c=p["t"]%5+1,d=p["m"]%5-2;return [a,b,c,d,2,-1];
    }
    private static int[] G11L94Cross(int[] q)=>[q[1]*q[5]-q[2]*q[4],q[2]*q[3]-q[0]*q[5],q[0]*q[4]-q[1]*q[3]];


    private const string G11L95C="uae.g11.unified.u14.l06.vector_properties_context";
    private static bool G11L95Supports(string? f)=>f==G11L95C || f==G11L95F || f==G11L95P;
    private static readonly (string Q,string A,string D1,string D2)[] G11L95Bank=[
        ("في نموذج قوة ماغنوس F=c(s×v)، c>0، إذا s=(1,0,0) وv=(0,2,0)، فما اتجاه القوة؟","محور z الموجب","محور z السالب","محور x الموجب"),
        ("إذا |a|=4 و|b|=6، فما القيمة العظمى لـa·b؟","24","10","48"),
        ("إذا |a|=3 و|b|=4 فما أكبر |a·b|؟","12","7","0"),
        ("ما ناتج j×i؟","−k","k","i"),
        ("إذا كان a·(b×c)=−15 فما الحجم؟","15","−15","0")
    ];
    private static int G11L95Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L95Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L95F||f==G11L95P){var a=G11L95Data(p);return f==G11L95F?$"أوجد الضرب الثلاثي القياسي للمتجهات ({a[0]},{a[1]},0)، (0,{a[2]},0)، (1,0,{a[3]}) بالترتيب a·(b×c).":$"أوجد مربع بعد النقطة ({a[0]},{a[1]},{a[2]}) عن المستقيم المار بالأصل و({a[3]},0,0).";}
        var q=G11L95Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L95Bank.Length];var z=G11L95Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L95Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L95F||f==G11L95P){var a=G11L95Data(p);return (f==G11L95F?a[0]*a[2]*a[3]:a[1]*a[1]+a[2]*a[2]).ToString(CultureInfo.InvariantCulture);} return (G11L95Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L95Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L95F||f==G11L95P){var a=G11L95Data(p);return z.Length==1&&UaeG10TrigScalar.Matches(f==G11L95F?a[0]*a[2]*a[3]:a[1]*a[1]+a[2]*a[2],1,z[0]);} return z.Length==1&&UaeG10TrigScalar.Matches(G11L95Rotation(p)+1,1,z[0]);}

    private const string G11L95F="uae.g11.unified.u14.l06.triple_scalar",G11L95P="uae.g11.unified.u14.l06.line_distance_squared";
    private static int[] G11L95Data(IReadOnlyDictionary<string,int> p)=>[p["a"]%7+1,p["b"]%7-3,p["t"]%5+1,p["m"]%5+1];


    private const string G11L96C="uae.g11.unified.u15.l01.polar_context";
    private static bool G11L96Supports(string? f)=>f==G11L96C || f==G11L96F || f==G11L96D;
    private static readonly (string Q,string A,string D1,string D2)[] G11L96Bank=[
        ("أي نقطة تماثل (3,30°)؟","(−3,210°)","(−3,30°)","(3,210°)"),
        ("ما الرسم r=5؟","دائرة نصف قطرها 5","مستقيم","قطع زائد"),
        ("جد المسافة بين (3,0°) و(4,90°).","5","7","1")
    ];
    private static int G11L96Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L96Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L96F||f==G11L96D){var taskData=G11L96Data(p);return f==G11L96F?$"حوّل النقطة (−{taskData[0]},{taskData[1]}°) إلى تمثيل بنصف قطر موجب وزاوية 0≤θ<360 درجة. أدخل r ثم θ مفصولين بفاصلة منقوطة.":$"أوجد مربع المسافة بين ({taskData[0]},0°) و({taskData[2]},90°).";}
        var q=G11L96Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L96Bank.Length];var z=G11L96Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L96Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L96F||f==G11L96D){var q=G11L96Data(p);return f==G11L96F?$"{q[0]};{(q[1]+180)%360}":(q[0]*q[0]+q[2]*q[2]).ToString(CultureInfo.InvariantCulture);} return (G11L96Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L96Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L96F||f==G11L96D){var q=G11L96Data(p);return f==G11L96F?z.Length==2&&UaeG10TrigScalar.Matches(q[0],1,z[0])&&UaeG10TrigScalar.Matches((q[1]+180)%360,1,z[1]):z.Length==1&&UaeG10TrigScalar.Matches(q[0]*q[0]+q[2]*q[2],1,z[0]);} return z.Length==1&&UaeG10TrigScalar.Matches(G11L96Rotation(p)+1,1,z[0]);}

    private const string G11L96F="uae.g11.unified.u15.l01.polar_equivalent",G11L96D="uae.g11.unified.u15.l01.polar_distance_squared";
    private static int[] G11L96Data(IReadOnlyDictionary<string,int> p)=>[p["a"]%8+1,30*(p["t"]%12),p["b"]%8+1];


    private const string G11L97C="uae.g11.unified.u15.l02.polar_graph_context";
    private static bool G11L97Supports(string? f)=>f==G11L97C || f==G11L97F;
    private static readonly (string Q,string A,string D1,string D2)[] G11L97Bank=[
        ("دون رسم، صف r=8 cos(20θ).","40 بتلة طول كل منها 8.","20 بتلة","8 بتلات"),
        ("كم بتلة للمنحنى r=3cos(6θ)؟","12","6","3"),
        ("ما نوع r=2+2sinθ؟","منحنى قلبي","وردة","حلزون أرخميدس"),
        ("متى يكون r²=9cos2θ غير معرف بقيمة r حقيقية؟","عندما cos2θ<0","عندما cos2θ>0","عندما cos2θ=0")
    ];
    private static int G11L97Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L97Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L97F){int n=G11L97N(p),a=2+p["a"]%7;return $"كم عدد بتلات المنحنى r={a}cos({n}θ)؟";}
        var q=G11L97Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L97Bank.Length];var z=G11L97Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L97Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L97F){int n=G11L97N(p);return (n%2==0?2*n:n).ToString(CultureInfo.InvariantCulture);} return (G11L97Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L97Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L97F){int n=G11L97N(p);return z.Length==1&&UaeG10TrigScalar.Matches(n%2==0?2*n:n,1,z[0]);} return z.Length==1&&UaeG10TrigScalar.Matches(G11L97Rotation(p)+1,1,z[0]);}

    private const string G11L97F="uae.g11.unified.u15.l02.rose_petals";
    private static int G11L97N(IReadOnlyDictionary<string,int> p)=>2+p["t"]%9;


    private const string G11L98C="uae.g11.unified.u15.l03.polar_cartesian_context";
    private static bool G11L98Supports(string? f)=>f==G11L98C || f==G11L98F || f==G11L98R;
    private static readonly (string Q,string A,string D1,string D2)[] G11L98Bank=[
        ("حوّل (4,180°) إلى ديكارتية.","(−4,0)","(4,0)","(0,−4)"),
        ("ما مركز دائرة r=6cosθ؟","(3,0)","(6,0)","(0,3)"),
        ("ما قيمة r الموجبة للنقطة (3,4)؟","5","7","1")
    ];
    private static int G11L98Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L98Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L98F||f==G11L98R){var taskData=G11L98Data(p);int r=taskData[3]==0?taskData[0]:-taskData[0];return f==G11L98F?$"حوّل النقطة القطبية ({r},{90*taskData[1]}°) إلى ديكارتية. أدخل x ثم y مفصولين بفاصلة منقوطة.":$"لدائرة r={2*taskData[2]}{(taskData[3]==0?"cos":"sin")}θ، أدخل إحداثيي المركز ثم نصف القطر، مفصولة بفاصلة منقوطة.";}
        var q=G11L98Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L98Bank.Length];var z=G11L98Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L98Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L98F||f==G11L98R)return string.Join(";",G11L98Values(f,p)); return (G11L98Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L98Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L98F||f==G11L98R){var a=G11L98Values(f,p);return z.Length==a.Length&&Enumerable.Range(0,a.Length).All(i=>UaeG10TrigScalar.Matches(a[i],1,z[i]));} return z.Length==1&&UaeG10TrigScalar.Matches(G11L98Rotation(p)+1,1,z[0]);}

    private const string G11L98F="uae.g11.unified.u15.l03.axis_cartesian_exact",G11L98R="uae.g11.unified.u15.l03.polar_circle_center";
    private static int[] G11L98Data(IReadOnlyDictionary<string,int> p)=>[p["a"]%8+1,p["t"]%4,p["b"]%6+1,p["m"]%2];
    private static int[] G11L98Values(string f,IReadOnlyDictionary<string,int> p){
        var q=G11L98Data(p);int r=q[3]==0?q[0]:-q[0];
        return f==G11L98R?(q[3]==0?new[]{q[2],0,q[2]}:new[]{0,q[2],q[2]}):(q[1] switch{0=>new[]{r,0},1=>new[]{0,r},2=>new[]{-r,0},_=>new[]{0,-r}});
    }


    private const string G11L99C="uae.g11.unified.u15.l04.polar_conic_context";
    private static bool G11L99Supports(string? f)=>f==G11L99C || f==G11L99F || f==G11L99V;
    private static readonly (string Q,string A,string D1,string D2)[] G11L99Bank=[
        ("ما نوع r=6/(1+2cosθ)؟","قطع زائد","قطع ناقص","قطع مكافئ"),
        ("ما دليل r=4/(1−0.5sinθ)؟","y=−8","y=8","x=−8"),
        ("للقطع r=6/(1−0.5cosθ)، ما بعد الرأس عند θ=0؟","12","4","6")
    ];
    private static int G11L99Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L99Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L99F||f==G11L99V){var a=G11L99Data(p);return f==G11L99F?$"للقطع r={Math.Abs(a[1])*a[2]}/({a[0]}+({a[1]})cosθ)، أدخل e ثم إحداثي x للدليل ككسرين مفصولين بفاصلة منقوطة.":$"إذا r={a[2]}/(1−(1/2)cosθ)، أوجد البعد الشعاعي الموجب عند θ=0.";}
        var q=G11L99Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L99Bank.Length];var z=G11L99Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L99Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L99F||f==G11L99V){var a=G11L99Data(p);return f==G11L99F?$"{Math.Abs(a[1])}/{a[0]};{(a[1]>0?a[2]:-a[2])}":(2*a[2]).ToString(CultureInfo.InvariantCulture);} return (G11L99Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L99Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L99F||f==G11L99V){var a=G11L99Data(p);return f==G11L99F?z.Length==2&&UaeG10TrigScalar.Matches(Math.Abs(a[1]),a[0],z[0])&&UaeG10TrigScalar.Matches(a[1]>0?a[2]:-a[2],1,z[1]):z.Length==1&&UaeG10TrigScalar.Matches(2*a[2],1,z[0]);} return z.Length==1&&UaeG10TrigScalar.Matches(G11L99Rotation(p)+1,1,z[0]);}

    private const string G11L99F="uae.g11.unified.u15.l04.eccentricity_directrix_exact",G11L99V="uae.g11.unified.u15.l04.ellipse_vertex_radius";
    private static int[] G11L99Data(IReadOnlyDictionary<string,int> p){
        int a=2+p["a"]%5,b=1+p["b"]%8,d=2+p["t"]%7;if(p["m"]%2!=0)b=-b;return [a,b,d,p["m"]%2];
    }


    private const string G11L100C="uae.g11.unified.u15.l05.complex_context";
    private static bool G11L100Supports(string? f)=>f==G11L100C || f==G11L100F || f==G11L100P;
    private static readonly (string Q,string A,string D1,string D2)[] G11L100Bank=[
        ("ما معيار العدد 5+12i؟","13","17","7"),
        ("ما حاصل (2+i)(3−i)؟","7+i","5+i","7−i"),
        ("كم جذراً متميزاً للعدد غير الصفري من الدرجة 6؟","6","3","12")
    ];
    private static int G11L100Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L100Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L100F||f==G11L100P){var a=G11L100Data(p);return f==G11L100F?$"أوجد مربع معيار العدد {a[0]}+({a[1]})i.":$"أوجد حاصل ({a[0]}+({a[1]})i)({a[2]}+({a[3]})i)، أدخل الحقيقي ثم التخيلي مفصولين بفاصلة منقوطة.";}
        var q=G11L100Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L100Bank.Length];var z=G11L100Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L100Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L100F||f==G11L100P){var a=G11L100Data(p);return f==G11L100F?(a[0]*a[0]+a[1]*a[1]).ToString(CultureInfo.InvariantCulture):$"{a[0]*a[2]-a[1]*a[3]};{a[0]*a[3]+a[1]*a[2]}";} return (G11L100Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L100Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L100F||f==G11L100P){var a=G11L100Data(p);return f==G11L100F?z.Length==1&&UaeG10TrigScalar.Matches(a[0]*a[0]+a[1]*a[1],1,z[0]):z.Length==2&&UaeG10TrigScalar.Matches(a[0]*a[2]-a[1]*a[3],1,z[0])&&UaeG10TrigScalar.Matches(a[0]*a[3]+a[1]*a[2],1,z[1]);} return z.Length==1&&UaeG10TrigScalar.Matches(G11L100Rotation(p)+1,1,z[0]);}

    private const string G11L100F="uae.g11.unified.u15.l05.complex_modulus_squared",G11L100P="uae.g11.unified.u15.l05.complex_product";
    private static int[] G11L100Data(IReadOnlyDictionary<string,int> p)=>[p["a"]%9-4,p["b"]%9-4,p["t"]%7-3,p["m"]%5+1];


    private const string G11L101C="uae.g11.unified.u16.l01.sequence_classification";
    private static bool G11L101Supports(string? f)=>f==G11L101C ;
    private static readonly (string Q,string A,string D1,string D2)[] G11L101Bank=[
        ("صنف المتتالية 8، 12، 18، 27.","هندسية","حسابية","ليست حسابية ولا هندسية"),
        ("صنف المتتالية 4، 9، 16، 25.","ليست حسابية ولا هندسية","حسابية","هندسية"),
        ("صنف المتتالية 25، 19، 13، 7.","حسابية","هندسية","ليست حسابية ولا هندسية"),
        ("صنف المتتالية 4/3، 5/3، 2، 7/3.","حسابية","هندسية","ليست حسابية ولا هندسية"),
        ("صنف المتتالية 4، -3، 9/4، -27/16.","هندسية","حسابية","ليست حسابية ولا هندسية"),
        ("صنف المتتالية -3، 3، 4، -4.","ليست حسابية ولا هندسية","حسابية","هندسية"),
        ("صنف المتتالية 6، 2، 8، 4، 10.","ليست حسابية ولا هندسية","حسابية","هندسية"),
        ("صنف المتتالية 160، -80، 40، -20.","هندسية","حسابية","ليست حسابية ولا هندسية"),
        ("صنف المتتالية 13، 17، 21، 25.","حسابية","هندسية","ليست حسابية ولا هندسية"),
        ("صنف المتتالية 2، 8، 18، 32.","ليست حسابية ولا هندسية","حسابية","هندسية"),
        ("صنف المتتالية 2، -1، -4، -7.","حسابية","هندسية","ليست حسابية ولا هندسية"),
        ("صنف المتتالية 10، 30، 90، 270.","هندسية","حسابية","ليست حسابية ولا هندسية"),
        ("صنف المتتالية -3/5، -3/25، -3/125، -3/625.","هندسية","حسابية","ليست حسابية ولا هندسية"),
        ("صنف المتتالية 3/2، 2، 5/2، 3.","حسابية","هندسية","ليست حسابية ولا هندسية"),
        ("صنف المتتالية 5، 8، 13، 20.","ليست حسابية ولا هندسية","حسابية","هندسية"),
        ("ما نوع المتتالية 4،9،14،19؟","حسابية","هندسية","ليست حسابية ولا هندسية"),
        ("ما الحد التالي في 3،6،12،24؟","48","27","36")
    ];
    private static int G11L101Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L101Prompt(string f,IReadOnlyDictionary<string,int> p){
        var q=G11L101Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L101Bank.Length];var z=G11L101Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L101Solve(string f,IReadOnlyDictionary<string,int> p){ return (G11L101Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L101Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);  return z.Length==1&&UaeG10TrigScalar.Matches(G11L101Rotation(p)+1,1,z[0]);}


    private const string G11L102C="uae.g11.unified.u16.l02.sequence_convergence";
    private static bool G11L102Supports(string? f)=>f==G11L102C || f==G11L102S || f==G11L102R;
    private static readonly (string Q,string A,string D1,string D2)[] G11L102Bank=[
        ("ما نهاية aₙ=8/n؟","0","8","لا توجد نهاية"),
        ("احسب ∑ من n=2 إلى 4 للحد 2n.","18","20","12"),
        ("إذا a₁=3 وaₙ=2aₙ₋₁+1، فما a₃؟","15","7","13")
    ];
    private static int G11L102Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L102Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L102S||f==G11L102R){var a=G11L102Data(p);return f==G11L102S?$"احسب مجموع ({a[0]}n+({a[1]})) من n={a[2]} إلى n={a[2]+a[3]}.":$"إذا a₁={a[0]} وaₙ=2aₙ₋₁+({a[1]})، أوجد الحد رقم {a[3]}.";}
        var q=G11L102Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L102Bank.Length];var z=G11L102Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L102Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L102S||f==G11L102R)return G11L102Value(f,p).ToString(CultureInfo.InvariantCulture); return (G11L102Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L102Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L102S||f==G11L102R)return z.Length==1&&UaeG10TrigScalar.Matches(G11L102Value(f,p),1,z[0]); return z.Length==1&&UaeG10TrigScalar.Matches(G11L102Rotation(p)+1,1,z[0]);}

    private const string G11L102S="uae.g11.unified.u16.l02.sigma_linear_sum",G11L102R="uae.g11.unified.u16.l02.recursive_integer_term";
    private static int[] G11L102Data(IReadOnlyDictionary<string,int> p)=>[p["a"]%7+1,p["b"]%9-4,p["t"]%4+1,p["m"]%4+3];
    private static long G11L102Value(string f,IReadOnlyDictionary<string,int> p){
        var a=G11L102Data(p);long v=0;
        if(f==G11L102S){for(int i=a[2];i<=a[2]+a[3];i++)v+=a[0]*i+a[1];}
        else {v=a[0];for(int i=2;i<=a[3];i++)v=2*v+a[1];}return v;
    }


    private const string G11L103C="uae.g11.unified.u16.l03.arithmetic_context";
    private static bool G11L103Supports(string? f)=>f==G11L103C || f==G11L103M;
    private static readonly (string Q,string A,string D1,string D2)[] G11L103Bank=[
        ("إذا a₁=5 وd=4 فما a₆؟","25","29","21"),
        ("ما مجموع 3+7+11+15؟","36","32","40"),
        ("ما الوسط الحسابي بين −4 و14؟","5","9","10")
    ];
    private static int G11L103Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L103Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L103M){var a=G11L103Data(p);return $"أدخل {a[2]} أوساط حسابية بين {a[0]} و{a[0]+(a[2]+1)*a[1]}؛ ما الفرق المشترك؟";}
        var q=G11L103Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L103Bank.Length];var z=G11L103Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L103Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L103M)return G11L103Data(p)[1].ToString(CultureInfo.InvariantCulture); return (G11L103Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L103Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L103M)return z.Length==1&&UaeG10TrigScalar.Matches(G11L103Data(p)[1],1,z[0]); return z.Length==1&&UaeG10TrigScalar.Matches(G11L103Rotation(p)+1,1,z[0]);}

    private const string G11L103M="uae.g11.unified.u16.l03.arithmetic_mean_gap";
    private static int[] G11L103Data(IReadOnlyDictionary<string,int> p)=>[p["a"]%13-6,p["b"]%9+1,p["m"]%4+1];


    private const string G11L104C="uae.g11.unified.u16.l04.geometric_context";
    private static bool G11L104Supports(string? f)=>f==G11L104C || f==G11L104R;
    private static readonly (string Q,string A,string D1,string D2)[] G11L104Bank=[
        ("إذا a₁=3 وr=2 فما a₅؟","48","24","96"),
        ("ما مجموع أول 6 حدود إذا a₁=7 وr=1؟","42","7","49"),
        ("أدخل وسطين بين 8 و−1؛ ما النسبة الحقيقية؟","−1/2","1/2","−2")
    ];
    private static int G11L104Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L104Prompt(string f,IReadOnlyDictionary<string,int> p){
        if(f==G11L104R){var a=G11L104Data(p);return $"أدخل وسطين هندسيين بين {a[0]} و{a[0]*a[1]*a[1]*a[1]}؛ ما النسبة المشتركة الحقيقية؟";}
        var q=G11L104Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L104Bank.Length];var z=G11L104Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L104Solve(string f,IReadOnlyDictionary<string,int> p){if(f==G11L104R)return G11L104Data(p)[1].ToString(CultureInfo.InvariantCulture); return (G11L104Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L104Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw); if(f==G11L104R)return z.Length==1&&UaeG10TrigScalar.Matches(G11L104Data(p)[1],1,z[0]); return z.Length==1&&UaeG10TrigScalar.Matches(G11L104Rotation(p)+1,1,z[0]);}

    private const string G11L104R="uae.g11.unified.u16.l04.geometric_ratio_odd_gap";
    private static int[] G11L104Data(IReadOnlyDictionary<string,int> p)=>[p["a"]%5+1,(p["m"]%2==0?1:-1)*(p["b"]%4+2)];


    private const string G11L105D="uae.g11.unified.u16.l05.repeating_decimal_fraction";
    private static bool G11L105Supports(string? f)=>f==G11L105D;
    private static int[] G11L105Data(IReadOnlyDictionary<string,int> p)=>[p["a"]%10,(p["b"]*7+p["t"])%98+1,p["m"]%2];
    private static string G11L105Prompt(string f,IReadOnlyDictionary<string,int> p){
        var a=G11L105Data(p);return $"حوّل 0.{(a[2]==0?"":a[0].ToString(CultureInfo.InvariantCulture))}({a[1]:D2}) إلى كسر اعتيادي؛ الأرقام بين القوسين فقط دورية.";
    }
    private static string G11L105Solve(string f,IReadOnlyDictionary<string,int> p){var a=G11L105Data(p);return a[2]==0?$"{a[1]}/99":$"{99*a[0]+a[1]}/990";}
    private static bool G11L105Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);var a=G11L105Data(p);return z.Length==1&&UaeG10TrigScalar.Matches(a[2]==0?a[1]:99*a[0]+a[1],a[2]==0?99:990,z[0]);}

    private const string G11L106F="uae.g11.unified.u16.l06.affine_iteration",G11L106H="uae.g11.unified.u16.l06.second_order_integer";
    private static bool G11L106Supports(string? f)=>f==G11L106F||f==G11L106H;
    private static int[] G11L106Data(IReadOnlyDictionary<string,int> p)=>[p["a"]%9-4,p["b"]%7+1,(p["m"]%2==0?1:-1)*(p["b"]%3+2),p["t"]%7-3,p["m"]%4+3];
    private static long G11L106Value(string f,IReadOnlyDictionary<string,int> p){
        var a=G11L106Data(p);long x=a[0],y=a[1];
        if(f==G11L106F){for(int k=0;k<a[4];k++)x=a[2]*x+a[3];return x;}
        for(int k=3;k<=a[4];k++){long z=y+a[2]*x;x=y;y=z;}return y;
    }
    private static string G11L106Prompt(string f,IReadOnlyDictionary<string,int> p){
        var a=G11L106Data(p);return f==G11L106F?$"إذا f(x)=({a[2]})x+({a[3]}) وx₀={a[0]}، فما قيمة الإعادة رقم {a[4]}؟":$"إذا a₁={a[0]} وa₂={a[1]} وaₙ₊₂=aₙ₊₁+({a[2]})aₙ، أوجد الحد رقم {a[4]}.";
    }
    private static string G11L106Solve(string f,IReadOnlyDictionary<string,int> p)=>G11L106Value(f,p).ToString(CultureInfo.InvariantCulture);
    private static bool G11L106Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);return z.Length==1&&UaeG10TrigScalar.Matches(G11L106Value(f,p),1,z[0]);}

    private const string G11L107F="uae.g11.unified.u16.l07.signed_binomial_coefficient";
    private static bool G11L107Supports(string? f)=>f==G11L107F;
    private static int[] G11L107Data(IReadOnlyDictionary<string,int> p){
        int n=3+p["t"]%6,k=p["m"]%(n+1),a=1+p["a"]%3,b=1+p["b"]%3;
        if(p["t"]%2==0)b=-b;return [n,k,a,b];
    }
    private static long G11L107Value(int[] x){
        int n=x[0],k=x[1];long c=1;
        for(int j=1;j<=k;j++)c=c*(n-j+1)/j;
        for(int j=0;j<n-k;j++)c*=x[2];
        for(int j=0;j<k;j++)c*=x[3];return c;
    }
    private static string G11L107Prompt(string f,IReadOnlyDictionary<string,int> p){var x=G11L107Data(p);return $"أوجد المعامل العددي للحد رقم {x[1]+1} في مفكوك ({x[2]}x+({x[3]})y)^{x[0]}، بالترتيب التنازلي لأس x.";}
    private static string G11L107Solve(string f,IReadOnlyDictionary<string,int> p)=>G11L107Value(G11L107Data(p)).ToString(CultureInfo.InvariantCulture);
    private static bool G11L107Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);return z.Length==1&&UaeG10TrigScalar.Matches(G11L107Value(G11L107Data(p)),1,z[0]);}

    private const string G11L108C="uae.g11.unified.u16.l08.induction_step_choice";
    private static bool G11L108Supports(string? f)=>f==G11L108C ;
    private static readonly (string Q,string A,string D1,string D2)[] G11L108Bank=[
        ("هل عدم العثور على مثال مضاد بعد فحص 100 قيمة يثبت العبارة لكل n؟","لا؛ لا يكفي الفحص المنتهي.","نعم؛ مئة حالة كافية.","نعم؛ إذا كانت أول قيمة صحيحة."),
        ("إذا ثبت الانتقال P(k)⇒P(k+1) دون إثبات P(1)، فهل اكتمل البرهان؟","لا؛ المرتكز مفقود.","نعم؛ الانتقال يكفي.","نعم؛ إذا كان k كبيراً."),
        ("أي قيمة تدحض أن n²+n+7 أولي لكل n≥1؟","n=7","n=3","n=2"),
        ("هل عدد المناطق داخل دائرة بعد وصل n نقاط يساوي 2^(n−1) دائماً، إذا وافقت القاعدة أول خمس قيم؟","لا؛ يلزم برهان أو مثال مضاد.","نعم؛ أول خمس قيم تكفي.","نعم؛ لأن كل وتر يضاعف المناطق."),
        ("ما المرتكز لبرهان يبدأ عند n=3؟","إثبات P(3).","إثبات P(1) فقط.","افتراض P(k+1)."),
        ("إذا 6^k−1=5r، فما 6^(k+1)−1؟","5(6r+1)","5(6r−1)","6(5r−1)"),
        ("أي قيمة تدحض 2n=n² لكل n≥1؟","n=3","n=2","n=0 خارج المجال")
    ];
    private static int G11L108Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L108Prompt(string f,IReadOnlyDictionary<string,int> p){

        var q=G11L108Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L108Bank.Length];var z=G11L108Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L108Solve(string f,IReadOnlyDictionary<string,int> p){ return (G11L108Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L108Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);  return z.Length==1&&UaeG10TrigScalar.Matches(G11L108Rotation(p)+1,1,z[0]);}


    private const string G11L109F="uae.g11.unified.u16.l09.power_series_partial_sum";
    private static bool G11L109Supports(string? f)=>f==G11L109F;
    private static int[] G11L109Data(IReadOnlyDictionary<string,int> p)=>[1+p["a"]%3,2+p["b"]%3,3+p["m"]%3,p["t"]%3];
    private static long G11L109Pow(long a,int n){long v=1;for(int j=0;j<n;j++)v*=a;return v;}
    private static long G11L109Fact(int n){long v=1;for(int j=2;j<=n;j++)v*=j;return v;}
    private static (long N,long D) G11L109Value(int[] x){
        int n=x[2],f=x[3],top=f==0?n-1:2*(n-1)+(f==1?1:0);
        long d=G11L109Pow(x[1],top)*G11L109Fact(top),v=0;
        for(int k=0;k<n;k++){int e=f==0?k:2*k+(f==1?1:0);v+=(f!=0&&k%2==1?-1:1)*G11L109Pow(x[0],e)*G11L109Pow(x[1],top-e)*(G11L109Fact(top)/G11L109Fact(e));}
        return(v,d);
    }
    private static string G11L109Prompt(string f,IReadOnlyDictionary<string,int> p){var x=G11L109Data(p);return $"احسب المجموع الجزئي لأول {x[2]} حدود من متسلسلة {(x[3]==0?"e^x":x[3]==1?"sin x":"cos x")} عند x={x[0]}/{x[1]}، واكتب كسراً دقيقاً.";}
    private static string G11L109Solve(string f,IReadOnlyDictionary<string,int> p){var v=G11L109Value(G11L109Data(p));return $"{v.N}/{v.D}";}
    private static bool G11LargeExactMatches(string raw,long expectedN,long expectedD)
    {
        // Keep exact comparisons bounded in input length, without a small scalar magnitude cap.
        // CNLogNorm preserves localized Arabic digits and fractional separators.
        string normalized=CNLogNorm(raw);
        if(normalized.Length==0||normalized.Length>64||expectedD<=0)return false;
        string[] q=normalized.Split('/');
        if(q.Length==2&&BigInteger.TryParse(q[0],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var n)&&
            BigInteger.TryParse(q[1],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var d))
            return d>0&&n*expectedD==(BigInteger)expectedN*d;
        if(q.Length==1&&BigInteger.TryParse(q[0],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var integer))
            return integer*expectedD==expectedN;
        return UaeG10TrigScalar.Matches(expectedN,expectedD,normalized);
    }
    private static bool G11L109Verify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var z=G11RtSlots(raw);var v=G11L109Value(G11L109Data(p));
        return z.Length==1&&G11LargeExactMatches(z[0],v.N,v.D);
    }

    private const string G11L111F="uae.g11.unified.u17.l02.circular_permutation_probability";
    private static bool G11L111Supports(string? f)=>f==G11L111F;
    private static int[] G11L111Data(IReadOnlyDictionary<string,int> p)=>[4+p["a"]%7,p["m"]%3];
    private static (long N,long D) G11L111Value(int[] x){
        long fact=1;for(int j=2;j<x[0];j++)fact*=j;
        return x[1]==0?(1L,fact):x[1]==1?(2L,x[0]-1L):(1L,x[0]);
    }
    private static string G11L111Prompt(string f,IReadOnlyDictionary<string,int> p){
        var x=G11L111Data(p);return x[1]==0?$"رتب {x[0]} أشخاص حول دائرة بلا مرجع ثابت؛ الدورانات مكافئة والانعكاس مختلف. ما احتمال ترتيب دائري معين؟":x[1]==1?$"يجلس {x[0]} أشخاص عشوائيا حول دائرة. ما احتمال تجاور شخصين محددين؟":$"يجلس {x[0]} أشخاص عشوائيا على مقاعد مرقمة. ما احتمال أن يجلس شخص محدد في المقعد الأول؟";
    }
    private static string G11L111Solve(string f,IReadOnlyDictionary<string,int> p){var v=G11L111Value(G11L111Data(p));return $"{v.N}/{v.D}";}
    private static bool G11L111Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);var v=G11L111Value(G11L111Data(p));return z.Length==1&&UaeG10TrigScalar.Matches(v.N,v.D,z[0]);}

    private const string G11L112F="uae.g11.unified.u17.l03.geometric_ring_sector_probability";
    private static bool G11L112Supports(string? f)=>f==G11L112F;
    private static int[] G11L112Data(IReadOnlyDictionary<string,int> p){
        int r=5+p["a"]%8,a=p["b"]%(r-1),b=a+1+p["t"]%(r-a);return [r,a,b,15*(1+p["t"]%23),p["m"]%3];
    }
    private static (long N,long D) G11L112Value(int[] x)=>x[4]==0?(x[2]*x[2]-x[1]*x[1],x[0]*x[0]):x[4]==1?(x[3],360):(360-x[3],360);
    private static string G11L112Prompt(string f,IReadOnlyDictionary<string,int> p){var x=G11L112Data(p);return x[4]==0?$"اختيرت نقطة بانتظام في قرص نصف قطره {x[0]}. ما احتمال أن تقع على بعد بين {x[1]} و{x[2]} من المركز؟":x[4]==1?$"قرص دوار عادل؛ قطاع زاويته {x[3]} درجة. ما احتمال إصابة القطاع؟":$"قرص دوار عادل؛ قطاع زاويته {x[3]} درجة. ما احتمال عدم إصابة القطاع؟";}
    private static string G11L112Solve(string f,IReadOnlyDictionary<string,int> p){var v=G11L112Value(G11L112Data(p));return $"{v.N}/{v.D}";}
    private static bool G11L112Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);var v=G11L112Value(G11L112Data(p));return z.Length==1&&UaeG10TrigScalar.Matches(v.N,v.D,z[0]);}

    private const string G11L113F="uae.g11.unified.u17.l04.weighted_expected_value";
    private static bool G11L113Supports(string? f)=>f==G11L113F;
    private static int[] G11L113Data(IReadOnlyDictionary<string,int> p){
        int a=1+p["a"]%7,b=1+p["b"]%7,c=1+p["t"]%7,x=1+p["m"]%5;return [a,b,c,x];
    }
    private static (long N,long D) G11L113Value(int[] x)=>(x[1]*x[3]+x[2]*2L*x[3],x[0]+x[1]+x[2]);
    private static string G11L113Prompt(string f,IReadOnlyDictionary<string,int> p){
        var x=G11L113Data(p);return $"في نموذج اختيار منتظم من بطاقات، القيم 0 و{x[3]} و{2*x[3]} وتكراراتها على الترتيب {x[0]} و{x[1]} و{x[2]}. جد قيمة التوقع في صورة كسر أو عدد صحيح.";
    }
    private static string G11L113Solve(string f,IReadOnlyDictionary<string,int> p){var v=G11L113Value(G11L113Data(p));return $"{v.N}/{v.D}";}
    private static bool G11L113Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);var v=G11L113Value(G11L113Data(p));return z.Length==1&&UaeG10TrigScalar.Matches(v.N,v.D,z[0]);}

    private const string G11L115F="uae.g11.unified.u17.l06.conditional_table_probability";
    private static bool G11L115Supports(string? f)=>f==G11L115F;
    private static int[] G11L115Data(IReadOnlyDictionary<string,int> p)=>[1+p["a"]%12,1+p["b"]%12,1+p["t"]%12,1+p["m"]%12];
    private static string G11L115Prompt(string f,IReadOnlyDictionary<string,int> p){var x=G11L115Data(p);return $"في جدول فئتين، عدد A وB معا {x[0]}، A دون B {x[1]}، B دون A {x[2]}، ولا واحد {x[3]}. جد P(B|A) عند اختيار فرد بانتظام.";}
    private static string G11L115Solve(string f,IReadOnlyDictionary<string,int> p){var x=G11L115Data(p);return $"{x[0]}/{x[0]+x[1]}";}
    private static bool G11L115Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);var x=G11L115Data(p);return z.Length==1&&UaeG10TrigScalar.Matches(x[0],x[0]+x[1],z[0]);}

    private const string G11L117C="uae.g11.unified.u18.l01.study_design_choice";
    private static bool G11L117Supports(string? f)=>f==G11L117C ;
    private static readonly (string Q,string A,string D1,string D2)[] G11L117Bank=[
        ("تراقب مكتبة استجابة 40 زائراً عشوائياً لثلاثة تصاميم دون فرض معالجة تجريبية. صنف الدراسة.","دراسة رصدية","استطلاع","تجربة"),
        ("بلدية ترسل استبياناً إلى 150 ساكناً اختيروا عشوائياً عن فرز النفايات.","استطلاع","تجربة","دراسة رصدية"),
        ("توزع 30 نبتة عشوائياً على سماد جديد وسماد معتاد ثم تقارن النمو.","تجربة","استطلاع","دراسة رصدية"),
        ("تسأل لجنة المكتبة عينة طلاب عن تفضيل نسخة ورقية أو إلكترونية.","استطلاع","تجربة","دراسة رصدية"),
        ("أي تصميم يختبر تأثير مدة الإضاءة على نمو نباتات متماثلة بتغيير الإضاءة؟","تجربة","استطلاع","دراسة رصدية"),
        ("أي تصميم يناسب معرفة وسيلة النقل التي يفضلها سكان حي؟","استطلاع","تجربة","دراسة رصدية"),
        ("يرصد باحث بيانات نمو النباتات في حدائق تستخدم أصلاً نظامي ري مختلفين دون تغييره.","دراسة رصدية","استطلاع","تجربة"),
        ("تسأل مكتبة 180 مشتركاً عشوائياً عن استعدادهم لاستعارة كتب رقمية.","استطلاع","تجربة","دراسة رصدية"),
        ("ألا توافق أن تمديد وقت المكتبة قرار رائع؟","متحيز","غير متحيز وفق الصياغة","لا يمكن تحديده من المعطيات"),
        ("كم دقيقة تقرأ عادة في اليوم؟","غير متحيز وفق الصياغة","متحيز","لا يمكن تحديده من المعطيات"),
        ("كم مرة استعرت كتاباً خلال الشهر الماضي؟","غير متحيز وفق الصياغة","متحيز","لا يمكن تحديده من المعطيات"),
        ("هل تحب الأنشطة المفيدة أم الألعاب المضيعة للوقت؟","متحيز","غير متحيز وفق الصياغة","لا يمكن تحديده من المعطيات"),
        ("يسأل مدير 60 طالباً عشوائياً عن نظام الاستراحة.","استطلاع","تجربة","دراسة رصدية"),
        ("يراقب مصمم 24 زائراً أثناء تصفح واجهة مستخدمة أصلاً دون تغييرها.","دراسة رصدية","استطلاع","تجربة"),
        ("تقارن باحثة درجات طلاب سبق أن التحقوا بنادٍ بآخرين لم يلتحقوا دون تعيينهم.","دراسة رصدية","استطلاع","تجربة"),
        ("يختبر مصنع دوام لون قماش بعد دورات غسل موحدة ومقارنته بغير المعالج.","تجربة","استطلاع","دراسة رصدية"),
        ("يسأل متجر 90 عميلاً عشوائياً عن تجربتهم.","استطلاع","تجربة","دراسة رصدية"),
        ("يقارن باحث درجات 80 طالباً حسب مقرر سابق اختاروه بأنفسهم.","دراسة رصدية","استطلاع","تجربة"),
        ("يختبر باحث نوع إضاءة بتعيين 100 نبتة عشوائياً لمجموعتين.","تجربة","استطلاع","دراسة رصدية"),
        ("تسأل إذاعة عينة مستمعين عن نوع البرامج المفضل.","استطلاع","تجربة","دراسة رصدية"),
        ("تعطي مجلة نسخة تجريبية لمجموعة عشوائية وتقارن اشتراكها بمجموعة لا تتلقاها.","تجربة","استطلاع","دراسة رصدية"),
        ("تسأل وكالة عينة سكان عن وجهة السفر المفضلة.","استطلاع","تجربة","دراسة رصدية"),
        ("يلاحظ باحث اختيارات وجبات 100 طالب دون تغيير الخيارات.","دراسة رصدية","استطلاع","تجربة"),
        ("يختبر مهندس صلابة عينات معالجة بطرق مختلفة في ظروف ثابتة.","تجربة","استطلاع","دراسة رصدية"),
        ("ما النشاط المدرسي الذي تفضله؟","غير متحيز وفق الصياغة","متحيز","لا يمكن تحديده من المعطيات"),
        ("منذ كم سنة تدرس في المدرسة الحالية؟","غير متحيز وفق الصياغة","متحيز","لا يمكن تحديده من المعطيات"),
        ("هل تؤيد بناء مختبر جديد وتغيير جدول الحصص؟","متحيز","غير متحيز وفق الصياغة","لا يمكن تحديده من المعطيات"),
        ("هل تفضل الرياضة A أم B؟ مع عدم إتاحة غيرهما لكل الطلاب.","متحيز","غير متحيز وفق الصياغة","لا يمكن تحديده من المعطيات"),
        ("هل تمارس نشاطاً رياضياً خارج المدرسة؟","غير متحيز وفق الصياغة","متحيز","لا يمكن تحديده من المعطيات"),
        ("ألا تتفق أن الجميع يجب أن يشارك في هذا النادي المميز؟","متحيز","غير متحيز وفق الصياغة","لا يمكن تحديده من المعطيات"),
        ("تعيين عشوائي لنوعين من الإضاءة ثم قياس النمو.","تجربة","استطلاع","دراسة رصدية"),
        ("ألا توافق أن النشاط الممتاز يجب أن يستمر؟","متحيز","غير متحيز وفق الصياغة","لا يمكن تحديده من المعطيات")
    ];
    private static int G11L117Rotation(IReadOnlyDictionary<string,int> p)=>(p["a"]+p["b"]+p["t"])%3;
    private static string G11L117Prompt(string f,IReadOnlyDictionary<string,int> p){

        var q=G11L117Bank[(p["a"]*13+p["b"]*7+p["m"]+p["t"])%G11L117Bank.Length];var z=G11L117Rotation(p);var v=new[]{q.A,q.D1,q.D2};
        return $"{q.Q} اختر الإجابة: 1) {v[(3-z)%3]}؛ 2) {v[(4-z)%3]}؛ 3) {v[(5-z)%3]}. أدخل رقم الاختيار.";
    }
    private static string G11L117Solve(string f,IReadOnlyDictionary<string,int> p){ return (G11L117Rotation(p)+1).ToString(CultureInfo.InvariantCulture);}
    private static bool G11L117Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);  return z.Length==1&&UaeG10TrigScalar.Matches(G11L117Rotation(p)+1,1,z[0]);}


    private const string G11L119V="uae.g11.unified.u18.l03.discrete_variance";
    private static bool G11L119Supports(string? f)=>f==G11L119V;
    private static int[] G11L119Data(IReadOnlyDictionary<string,int> p)=>[1+p["a"]%6,1+p["b"]%6,1+p["t"]%6,1+p["m"]%5];
    private static (long N,long D) G11L119Value(int[] x){long t=x[0]+x[1]+x[2],m=x[3]*(x[1]+2*x[2]),q=x[3]*x[3]*(x[1]+4*x[2]);return(q*t-m*m,t*t);}
    private static string G11L119Prompt(string f,IReadOnlyDictionary<string,int> p){var x=G11L119Data(p);return $"قيم X هي 0 و{x[3]} و{2*x[3]} بأوزان {x[0]} و{x[1]} و{x[2]} على الترتيب. بعد تطبيع الأوزان، جد التباين الدقيق.";}
    private static string G11L119Solve(string f,IReadOnlyDictionary<string,int> p){var v=G11L119Value(G11L119Data(p));return $"{v.N}/{v.D}";}
    private static bool G11L119Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);var v=G11L119Value(G11L119Data(p));return z.Length==1&&UaeG10TrigScalar.Matches(v.N,v.D,z[0]);}

    private const string G11L120F="uae.g11.unified.u18.l04.binomial_tail_exact";
    private static bool G11L120Supports(string? f)=>f==G11L120F;
    private static int[] G11L120Data(IReadOnlyDictionary<string,int> p){int n=4+p["a"]%6,d=4+p["b"]%2;return [n,1+p["t"]%(d-1),d,1+p["m"]%(n-1),p["t"]%2];}
    private static long G11L120Pow(int a,int b){long v=1;for(int j=0;j<b;j++)v*=a;return v;}
    private static (long N,long D) G11L120Value(int[] x){long v=0,c=1;for(int j=0;j<=x[0];j++){if(x[4]==0?j>=x[3]:j<=x[3])v+=c*G11L120Pow(x[1],j)*G11L120Pow(x[2]-x[1],x[0]-j);if(j<x[0])c=c*(x[0]-j)/(j+1);}return(v,G11L120Pow(x[2],x[0]));}
    private static string G11L120Prompt(string f,IReadOnlyDictionary<string,int> p){var x=G11L120Data(p);return $"في {x[0]} محاولات مستقلة، احتمال النجاح {x[1]}/{x[2]}. جد احتمال نجاح {(x[4]==0?"على الأقل":"على الأكثر")} {x[3]} محاولات، بكسر دقيق.";}
    private static string G11L120Solve(string f,IReadOnlyDictionary<string,int> p){var v=G11L120Value(G11L120Data(p));return $"{v.N}/{v.D}";}
    private static bool G11L120Verify(string f,IReadOnlyDictionary<string,int> p,string raw)
    {
        var z=G11RtSlots(raw);
        if(z.Length!=1||z[0].Length>40)return false;
        var v=G11L120Value(G11L120Data(p));
        // Exact binomial denominators reach 5^9, beyond the scalar parser's bound.
        var fraction=z[0].Split('/');
        if(fraction.Length==2)
            return BigInteger.TryParse(fraction[0],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out var numerator)
                &&BigInteger.TryParse(fraction[1],NumberStyles.None,CultureInfo.InvariantCulture,out var denominator)
                &&denominator>0&&numerator*v.D==(BigInteger)v.N*denominator;
        return UaeG10TrigScalar.Matches(v.N,v.D,z[0]);
    }

    private const string G11L121F="uae.g11.unified.u18.l05.standard_score";
    private static bool G11L121Supports(string? f)=>f==G11L121F;
    private static int[] G11L121Data(IReadOnlyDictionary<string,int> p)=>[40+p["a"],2+p["b"]%8,p["t"]%25-12,p["m"]%2];
    private static string G11L121Prompt(string f,IReadOnlyDictionary<string,int> p){var x=G11L121Data(p);return x[3]==0?$"المتوسط {x[0]} والانحراف المعياري {x[1]} والقيمة {x[0]+x[2]}. جد z بكسر دقيق.":$"المتوسط {x[0]} والانحراف المعياري {x[1]} و z={x[2]}/2. جد القيمة الأصلية.";}
    private static (long N,long D) G11L121Value(int[] x)=>x[3]==0?(x[2],x[1]):(2*x[0]+x[1]*x[2],2);
    private static string G11L121Solve(string f,IReadOnlyDictionary<string,int> p){var v=G11L121Value(G11L121Data(p));return $"{v.N}/{v.D}";}
    private static bool G11L121Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);var v=G11L121Value(G11L121Data(p));return z.Length==1&&UaeG10TrigScalar.Matches(v.N,v.D,z[0]);}

    private const string G11L122F="uae.g11.unified.u18.l06.standard_error", G11L122C="uae.g11.unified.u18.l06.continuity_correction";
    private static bool G11L122Supports(string? f)=>f==G11L122F||f==G11L122C;
    private static int[] G11L122Data(IReadOnlyDictionary<string,int> p)=>[4+p["a"],2+p["b"]%8,5+p["t"]%20,p["m"]%4];
    private static string G11L122Prompt(string f,IReadOnlyDictionary<string,int> p){var x=G11L122Data(p);if(f==G11L122F)return $"الانحراف المعياري {x[0]} وحجم العينة {x[1]*x[1]}. جد الخطأ المعياري بكسر دقيق.";return $"عند التقريب الطبيعي لذي الحدين، جد الحد العددي المصحح للحدث X {new[]{"≥","≤",">","<"}[x[3]]} {x[2]}.";}
    private static (long N,long D) G11L122Value(string f,int[] x)=>f==G11L122F?(x[0],x[1]):(2*x[2]+(x[3]==0||x[3]==3?-1:1),2);
    private static string G11L122Solve(string f,IReadOnlyDictionary<string,int> p){var v=G11L122Value(f,G11L122Data(p));return $"{v.N}/{v.D}";}
    private static bool G11L122Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);var v=G11L122Value(f,G11L122Data(p));return z.Length==1&&UaeG10TrigScalar.Matches(v.N,v.D,z[0]);}

    private const string G11L124P="uae.g11.unified.u19.l02.polynomial_secant_exact";
    private static bool G11L124Supports(string? f)=>f==G11L124P;
    private static int[] G11L124Data(IReadOnlyDictionary<string,int> p){int l=p["t"]%7-3;return [1+p["a"]%5,p["b"]%9-4,p["m"]-2,l,l+1+p["b"]%4];}
    private static long G11L124Eval(int[] v,long x)=>v[0]*x*x*x+v[1]*x*x+v[2]*x;
    private static string G11L124Prompt(string f,IReadOnlyDictionary<string,int> p){var x=G11L124Data(p);return $"جد متوسط معدل تغير f(x)={x[0]}x^3+({x[1]})x^2+({x[2]})x على [{x[3]}, {x[4]}].";}
    private static (long N,long D) G11L124Value(int[] x)=>(G11L124Eval(x,x[4])-G11L124Eval(x,x[3]),x[4]-x[3]);
    private static string G11L124Solve(string f,IReadOnlyDictionary<string,int> p){var v=G11L124Value(G11L124Data(p));return $"{v.N}/{v.D}";}
    private static bool G11L124Verify(string f,IReadOnlyDictionary<string,int> p,string raw){var z=G11RtSlots(raw);var v=G11L124Value(G11L124Data(p));return z.Length==1&&UaeG10TrigScalar.Matches(v.N,v.D,z[0]);}
}
