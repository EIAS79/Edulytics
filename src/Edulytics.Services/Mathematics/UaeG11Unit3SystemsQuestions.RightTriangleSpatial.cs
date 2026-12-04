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
    private static bool GeomSupports(string? f)=>f is GmExact or GmAltitude or GmSimilarity or PyDistance or PyMidpoint or PyBox || GmExtra(f);
    private static bool GeomValid(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!GeomSupports(f))return false;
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
        if(f==GmExact||f==GmAltitude||GmExtra(f))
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
}
