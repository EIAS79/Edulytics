using System.Globalization;
using System.Text.RegularExpressions;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

// Bounded extension of the existing exact question engine. Learner responses
// are verified against mathematical constraints, not stored answer strings.
internal static partial class UaeG11U01L02RealNumberQuestions
{
    internal const string Sets = "uae.g11.unified.u01.l02.number_sets";
    internal const string Inverses = "uae.g11.unified.u01.l02.rational_inverses";
    internal const string RadicalInverses = "uae.g11.unified.u01.l02.radical_inverses";
    internal const string Properties = "uae.g11.unified.u01.l02.property_identification";
    internal sealed record Item(string Family,string Prompt,string Solution,
        AssessmentItemType ItemType,IReadOnlyDictionary<string,int> Parameters);
    internal static bool Supports(string? family) => family is Sets or Inverses or RadicalInverses or Properties || IsDistribution(family) || IsOrdering(family);
    static readonly int[] NonSquares = [2,3,5,6,7,10,11,13,14,15,17,19,21,22,23];
    static bool Read(string family,IReadOnlyDictionary<string,int>? p,out int m,out int a,out int b,out int c)
    {
        m=a=b=c=0;
        if(!Supports(family)||p is null||p.Count!=4||!p.TryGetValue("mode",out m)
            ||!p.TryGetValue("a",out a)||!p.TryGetValue("b",out b)||!p.TryGetValue("c",out c))return false;
        if(a is <2 or >20||b is <2 or >20||c is <2 or >20||a==b)return false;
        return family switch {
            Sets=>m is >=0 and <=12,
            Inverses=>m is >=0 and <=7,
            RadicalInverses=>m is >=0 and <=1,
            Properties=>m is >=0 and <=9,
            _=>false
        };
    }
    static int Radicand(int a)=>NonSquares[(a-2)%NonSquares.Length];
    internal static string Frac(long n,long d)
    {
        if(d<0){n=-n;d=-d;}
        long g=Gcd(n,d);n/=g;d/=g;
        return d==1?n.ToString(CultureInfo.InvariantCulture):
            FormattableString.Invariant($"{n}/{d}");
    }
    static long Gcd(long a,long b)
    {
        a=Math.Abs(a);b=Math.Abs(b);
        while(b!=0){long r=a%b;a=b;b=r;}
        return a;
    }
    internal static string Normalize(string s)=>new(s.Where(ch=>!char.IsWhiteSpace(ch)).Select(ch=>ch switch {
        >= '٠' and <= '٩'=>(char)('0'+ch-'٠'),
        >= '۰' and <= '۹'=>(char)('0'+ch-'۰'),
        '−' or '–'=>'-', '٫'=>'.', '⁄'=>'/', '؛'=>';', '،'=>',', _=>ch}).ToArray());
    internal static bool Rational(string s,out long n,out long d)
    {
        n=0;d=1;s=Normalize(s);
        if(s.Contains('/'))
        {
            string[] p=s.Split('/');
            return p.Length==2&&long.TryParse(p[0],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out n)
                &&long.TryParse(p[1],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out d)
                &&d!=0&&n is >=-100000000 and <=100000000&&d is >=-100000000 and <=100000000;
        }
        var mat=Regex.Match(s,@"^(?<sign>[+-]?)(?<whole>[0-9]{1,8})(?:\.(?<dec>[0-9]{1,8}))?$");
        if(!mat.Success)return false;
        string frac=mat.Groups["dec"].Value;
        n=long.Parse(mat.Groups["whole"].Value+frac,CultureInfo.InvariantCulture);
        for(int i=0;i<frac.Length;i++)d*=10;
        if(mat.Groups["sign"].Value=="-")n=-n;
        return n is >=-100000000 and <=100000000;
    }
    static (int N,int D) InverseInput(int m,int a,int b)=>m switch {
        0=>(a,1),1=>(-a,1),2=>(a,b),3=>(-a,b),4=>(10*a+3,10),6=>(-10*a-3,10),7=>(a*b+1,b),_=>(0,1)
    };
    static string SetPrompt(int m,int a,int b)=>m switch {
        0=>$"{a}",1=>"0",2=>$"−{a}",3=>$"{a*b}/{b}",4=>$"{a*b+1}/{b}",
        5=>$"−{a*b+1}/{b}",6=>$"{a}.3",7=>$"{a}.333… (يتكرر الرقم 3)",
        8=>$"√{a*a}",9=>$"−√{a*a}",10=>$"√{Radicand(a)}",11=>$"−{a}.3",_=>"π"
    };
    static string Relation(int m,int a,int b,int c)=>m switch {
        0=>$"({a}×{b})×{c} = {a}×({b}×{c})",
        1=>$"{a}+{b} = {b}+{a}",
        2=>$"{a}({b}−{c}) = {a}×{b}−{a}×{c}",
        3=>$"({a}+{b})×{c} = {a}×{c}+{b}×{c}",
        4=>$"−{a}x+{a}x=0",
        5=>$"({a}/{b})×({b}/{a})=1",
        6=>$"{a}√{Radicand(b)}+{c}√{Radicand(b)}=({a}+{c})√{Radicand(b)}",
        7=>$"({a}+{b})+{c}={a}+({b}+{c})",
        8=>$"{a}×1={a}",
        _=>$"إذا كان {a} و√{Radicand(b)} حقيقيين فإن مجموعهما حقيقي."
    };
    internal static Item Build(string family,Random r)
    {
        if(IsOrdering(family)) return BuildOrdering(family,r);
        if(IsDistribution(family)) return BuildDistribution(family,r);
        if(!Supports(family))throw new InvalidOperationException("Unknown G11 real-number family");
        int a=r.Next(2,21),b=r.Next(2,21),c=r.Next(2,21);
        if(a==b)b=b==20?19:b+1;
        int m=r.Next(family==Sets?13:family==Inverses?8:family==RadicalInverses?2:10);
        var p=new Dictionary<string,int>{{"mode",m},{"a",a},{"b",b},{"c",c}};
        string prompt=family switch {
            Sets=>$"صنّف {SetPrompt(m,a,b)} ضمن جميع المجموعات المناسبة. اكتب الرموز مفصولة بفواصل: N (طبيعية تبدأ من 1)، W (كلية)، Z (صحيحة)، Q (نسبية)، I (غير نسبية)، R (حقيقية).",
            Inverses=>$"أوجد المعكوس الجمعي والضربي للعدد {(m==4?FormattableString.Invariant($"{a}.3"):m==6?FormattableString.Invariant($"−{a}.3"):m==7?FormattableString.Invariant($"{a} و1/{b}"):Frac(InverseInput(m,a,b).N,InverseInput(m,a,b).D))}. اكتب الإجابتين بالترتيب مفصولتين بفاصلة منقوطة؛ اكتب لا يوجد إن لم يوجد المعكوس.",
            RadicalInverses=>$"أوجد المعكوس الجمعي والضربي للعدد {(m==0?"":"−")}√{Radicand(a)}. اكتب الإجابتين بالترتيب مفصولتين بفاصلة منقوطة؛ استعمل الجذر √ أو sqrt().",
            _=>$"حدد الخاصية في العلاقة: {Relation(m,a,b,c)}. اكتب التجميع، التبديل، التوزيع، المعكوس الجمعي، المعكوس الضربي، المحايد أو الانغلاق."
        };
        return new(family,prompt,"تحقق من تعريف المجموعة أو الخاصية، ومن كون مجموع المعكوسين الجمعيين صفرًا وحاصل ضرب المعكوسين الضربيين واحدًا إن وجد.",AssessmentItemType.ShortAnswer,p);
    }
    internal static string Solve(string family,IReadOnlyDictionary<string,int> p)
    {
        if(IsOrdering(family)) return SolveOrdering(family,p);
        if(IsDistribution(family)) return SolveDistribution(family,p);
        if(!Read(family,p,out int m,out int a,out int b,out int c))throw new InvalidOperationException("Invalid real number parameters");
        if(family==Sets)return m switch {
            0 or 3 or 8=>"N,W,Z,Q,R",1=>"W,Z,Q,R",2 or 9=>"Z,Q,R",10 or 12=>"I,R",_=>"Q,R"};
        if(family==Inverses)
        {
            var (n,d)=InverseInput(m,a,b);
            return Frac(-n,d)+";"+(n==0?"لا يوجد":Frac(d,n));
        }
        if(family==RadicalInverses)
        {
            int v=Radicand(a);return (m==0?"-":"")+"√"+v+";"+(m==1?"-":"")+"√"+v+"/"+v;
        }
        return m switch {0 or 7=>"التجميع",1=>"التبديل",2 or 3 or 6=>"التوزيع",4=>"المعكوس الجمعي",5=>"المعكوس الضربي",8=>"المحايد",_=>"الانغلاق"};
    }
    // Parse a single signed coefficient times a radical, optionally divided by
    // an integer; also accept 1/√n and 1/sqrt(n). Compare exact squared values.
    static bool Radical(string raw,out long sign,out long n,out long d)
    {
        sign=1;n=0;d=1;string s=Normalize(raw).ToLowerInvariant();
        s=Regex.Replace(s,@"sqrt\(([0-9]{1,4})\)","√$1");
        if(s.StartsWith("-")){sign=-1;s=s[1..];}
        else if(s.StartsWith("+"))s=s[1..];
        var reciprocal=Regex.Match(s,@"^1/√(?<r>[0-9]{1,4})$");
        if(reciprocal.Success){n=1;d=long.Parse(reciprocal.Groups["r"].Value,CultureInfo.InvariantCulture);return d>0;}
        var mat=Regex.Match(s,@"^(?<k>[0-9]{0,4})√(?<r>[0-9]{1,4})(?:/(?<q>[0-9]{1,4}))?$");
        if(!mat.Success)return false;
        long k=mat.Groups["k"].Length==0?1:long.Parse(mat.Groups["k"].Value,CultureInfo.InvariantCulture);
        long r=long.Parse(mat.Groups["r"].Value,CultureInfo.InvariantCulture);
        long q=mat.Groups["q"].Length==0?1:long.Parse(mat.Groups["q"].Value,CultureInfo.InvariantCulture);
        n=k*k*r;d=q*q;return k>0&&r>0&&q>0;
    }
    internal static bool Verify(string family,IReadOnlyDictionary<string,int> p,string? response)
    {
        if(IsOrdering(family)) return VerifyOrdering(family,p,response);
        if(IsDistribution(family)) return VerifyDistribution(family,p,response);
        if(!Read(family,p,out int m,out int a,out int b,out int c)||string.IsNullOrWhiteSpace(response)||response.Length>128)return false;
        string answer=Normalize(response);
        if(family==Sets)
        {
            // Derive memberships by arithmetic, not by using Solve's category table.
            bool irrational=m is 10 or 12;long n=0,d=1;
            if(!irrational)
            {
                (n,d)=m switch {0=>(a,1),1=>(0,1),2=>(-a,1),3=>(a*b,b),4=>(a*b+1,b),
                    5=>(-a*b-1,b),6=>(10*a+3,10),7=>(3*a+1,3),8=>(a,1),9=>(-a,1),_=>(-10*a-3,10)};
            }
            var expected=new HashSet<string>(StringComparer.Ordinal){"R"};
            if(irrational)expected.Add("I");
            else {expected.Add("Q");if(n%d==0){expected.Add("Z");if(n/d>=0)expected.Add("W");if(n/d>0)expected.Add("N");}}
            var fields=answer.ToUpperInvariant().Split(',',StringSplitOptions.None);
            return fields.Length==expected.Count&&expected.SetEquals(fields);
        }
        if(family==Properties)
        {
            string[] accepted=m switch {
                0=>["التجميع","خاصيةالتجميع","التجميعفيالضرب"],
                1=>["التبديل","خاصيةالتبديل","التبديلفيالجمع"],
                2=>["التوزيع","خاصيةالتوزيع","التوزيععلىالطرح"],3=>["التوزيع","خاصيةالتوزيع","التوزيعمناليمين"],6=>["التوزيع","خاصيةالتوزيع","التوزيعالعكسي"],
                4=>["المعكوسالجمعي","معكوسالجمع"],5=>["المعكوسالضربي","معكوسالضرب"],
                7=>["التجميع","خاصيةالتجميع","التجميعفيالجمع"],
                8=>["المحايد","المحايدالضربي"],_=>["الانغلاق","خاصيةالانغلاق","الانغلاقفيالجمع"]};
            return accepted.Contains(answer,StringComparer.Ordinal);
        }
        string[] pair=answer.Split(';');
        if(pair.Length!=2)return false;
        if(family==Inverses)
        {
            var (n,d)=InverseInput(m,a,b);
            if(!Rational(pair[0],out long a1,out long b1)||a1*d+(long)n*b1!=0)return false;
            if(n==0)return pair[1]=="لايوجد";
            return Rational(pair[1],out long a2,out long b2)&&(long)n*a2==(long)d*b2;
        }
        int r=Radicand(a);long original=m==0?1:-1;
        return Radical(pair[0],out long s1,out long n1,out long d1)&&s1==-original&&n1==r*d1
            &&Radical(pair[1],out long s2,out long n2,out long d2)&&s2==original&&r*n2==d2;
    }
}
