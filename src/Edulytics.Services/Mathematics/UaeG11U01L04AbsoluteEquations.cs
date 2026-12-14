using System.Globalization;
using System.Text.RegularExpressions;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// Source-scoped extension of the existing exact engine, not a new engine.
internal static class UaeG11U01L04AbsoluteEquations
{
    internal const string Prefix="uae.g11.unified.u01.l04.";
    internal const string Roots=Prefix+"affine_absolute_roots";
    internal const string Value=Prefix+"signed_rational_absolute_value";
    internal const string Bounds=Prefix+"tolerance_bounds";
    internal const string Model=Prefix+"tolerance_equation";
    internal const string Truth=Prefix+"absolute_truth_classification";
    internal const string Compare=Prefix+"translated_inequality_table";
    internal sealed record Item(string Family,string Prompt,string Solution,AssessmentItemType ItemType,IReadOnlyDictionary<string,int> Parameters);
    private readonly record struct P(int M,int A,int B,int C,int D,int E,int G);
    // k|ax+b|+lx+c=h|dx+e|+rx+f; all generated branch slopes nonzero.
    private readonly record struct Equation(int K,int A,int B,int L,int C,int H,int D,int E,int R,int F);
    internal static bool Supports(string? f)=>f is Roots or Value or Bounds or Model or Truth or Compare;
    private static bool Read(string f,IReadOnlyDictionary<string,int>? p,out P v)
    {
        v=default;
        if(!Supports(f)||p is null||p.Count!=7||!p.TryGetValue("mode",out int m)
            ||!p.TryGetValue("a",out int a)||!p.TryGetValue("b",out int b)||!p.TryGetValue("c",out int c)
            ||!p.TryGetValue("d",out int d)||!p.TryGetValue("e",out int e)||!p.TryGetValue("g",out int g))return false;
        if(new[]{a,b,c,d,e,g}.Any(n=>n<2||n>9))return false;
        v=new(m,a,b,c,d,e,g);
        return f switch {Roots=>m is >=0 and <=19,Value=>m is >=0 and <=17,Bounds=>m is >=0 and <=4,Model=>m is 0 or 1 or 3 or 4,Truth=>m is >=0 and <=2,Compare=>m is 0 or 1,_=>false};
    }
    private static Equation Shape(P v)
    {
        var (m,a,b,c,d,e,g)=v;
        return m switch {
            0=>new(1,1,g%2==0?b:-b,0,0,0,0,0,0,c),
            1=>new(1,1,-b,0,c,0,0,0,0,c+e),
            2=>new(-d,a,b,0,0,0,0,0,0,-c),
            3=>new(d,a,b,0,0,0,0,0,0,0),
            4=>new(1,a,g%2==0?b:-b,0,0,0,0,0,a+1,g%2==0?-c:c),
            5=>new(1,a,b,0,0,0,0,0,-a-1,c),
            6=>new(1,a,-b,0,c,0,0,0,a+1,-g),
            7=>new(d,a,-b,-1,0,0,0,0,d*a,g),
            8=>new(1,a,-b,0,c,1,-1,b+c+g,0,0),
            9=>new(d,a,g%2==0?b:-b,0,-c,0,0,0,0,e),
            10=>new(-d,a,b,0,-c,0,0,0,0,e),
            11=>new(-1,a,b,0,0,0,0,0,a+1,c),
            12=>new(1,a,-b,0,0,0,0,0,a-1,c),
            13=>new(d,a,-b,0,0,0,0,0,d*(a-1),0),
            14=>new(-d,a,b,0,-c,0,0,0,0,-(c+e)),
            15=>new(1,a,a*(c+1),0,0,0,0,0,-(a-1),-c),
            16=>new(d,1,g%2==0?b:-b,0,0,0,0,0,0,d*c),
            17=>new(d,a,-b,0,c+e,0,0,0,0,c),
            18=>new(d,a,-b,-1,0,0,0,0,d*(a-1)-1,0),
            _=>new(d,a,b,0,-(c+e),0,0,0,0,-c)
        };
    }
    private static string S(int n)=>n<0?"−"+(-n).ToString(CultureInfo.InvariantCulture):"+"+n.ToString(CultureInfo.InvariantCulture);
    private static string Affine(int a,int b)=>(a==1?"x":a==-1?"−x":a.ToString(CultureInfo.InvariantCulture)+"x")+S(b);
    private static string EquationText(P p)
    {
        var (m,a,b,c,d,e,g)=p;var z=Shape(p);
        return m switch {
            0=>g%2==0?$"|{Affine(1,z.B)}|={c}":$"{c}=|{Affine(1,z.B)}|",
            1=>$"|x−{b}|+{c}={c+e}",
            2=>$"−{d}|{a}x+{b}|=−{c}",
            3=>$"{d}|{a}x+{b}|=0",
            4=>$"|{Affine(a,z.B)}|={Affine(a+1,z.F)}",
            5=>$"−{a+1}x+{c}=|{a}x+{b}|",
            6=>$"{a+1}x−{g}=|{a}x−{b}|+{c}",
            7=>$"{d}|{a}x−{b}|−x={d*a}x+{g}",
            8=>$"|{a}x−{b}|+{c}=|{b+c+g}−x|",
            9=>$"{d}|{Affine(a,z.B)}|−{c}={e}",
            10=>$"−{d}|{a}x+{b}|−{c}={e}",
            11=>$"{a+1}x+{c}=−|{a}x+{b}|",
            12=>$"{a-1}x+{c}=|{a}x−{b}|",
            13=>$"{d*(a-1)}x={d}|{a}x−{b}|",
            14=>$"−{d}|{a}x+{b}|−{c}=−{c+e}",
            15=>$"−{a-1}x−{c}=|{a}x+{a*(c+1)}|",
            16=>$"{d}|{Affine(1,z.B)}|={d*c}",
            17=>$"{d}|{a}x−{b}|+{c+e}={c}",
            18=>$"{d}|{a}x−{b}|−x={d*(a-1)-1}x",
            _=>$"{d}|{a}x+{b}|−{c+e}=−{c}"
        };
    }
    private static (long N,long D) Reduce(long n,long d)
    {
        if(d<0){n=-n;d=-d;}long x=Math.Abs(n),y=d;
        while(y!=0){long r=x%y;x=y;y=r;}return(n/x,d/x);
    }
    private static bool Original(Equation z,long n,long d)=>
        z.K*Math.Abs(z.A*n+z.B*d)+z.L*n+z.C*d==
        z.H*Math.Abs(z.D*n+z.E*d)+z.R*n+z.F*d;
    private static List<(long N,long D)> SolveRoots(P p)
    {
        Equation z=Shape(p);var roots=new HashSet<(long N,long D)>();
        foreach(int s in new[]{-1,1})
        foreach(int t in z.H==0?new[]{1}:new[]{-1,1})
        {
            long slope=z.K*s*z.A+z.L-z.H*t*z.D-z.R;
            long constant=z.K*s*z.B+z.C-z.H*t*z.E-z.F;
            if(slope==0)throw new InvalidOperationException("Unexpected degenerate branch");
            var q=Reduce(-constant,slope);
            if(s*(z.A*q.N+z.B*q.D)>=0&&(z.H==0||t*(z.D*q.N+z.E*q.D)>=0))roots.Add(q);
        }
        return roots.OrderBy(x=>(decimal)x.N/x.D).ToList();
    }
    // Independent completeness oracle: all linearized candidates are tested
    // against original absolute values, not the solver's sign-filter list.
    private static int CountOriginalRoots(Equation z)
    {
        var set=new HashSet<(long,long)>();
        for(int i=0;i<2;i++)
        for(int j=0;j<(z.H==0?1:2);j++)
        {
            int s=2*i-1,t=2*j-1;
            long den=z.K*z.A*s+z.L-z.H*z.D*t-z.R;
            long num=z.H*z.E*t+z.F-z.K*z.B*s-z.C;
            if(den==0)return -1;
            var q=Reduce(num,den);
            if(Original(z,q.N,q.D))set.Add(q);
        }
        return set.Count;
    }
    private static string Dec(int tenths)=>(tenths/10m).ToString("0.0",CultureInfo.InvariantCulture);
    private static string ValuePrompt(P p)
    {
        var(m,a,b,c,d,e,g)=p;
        string body=m switch {
            0=>$"|x−{c}|",1=>$"|{d}y|",2=>$"−{c}|xy|",3=>$"−{d}|{c}x+{e}|−{g}",
            4=>$"|−{d}z|",5=>$"|{c}y|",6=>"|x−y|",7=>"|y−z|",
            8=>$"|{d}y−{c}x|",9=>$"{g}|{d}x−{c}z|",10=>$"−|{c}z−x|",11=>"−|xyz|",
            12=>$"{e}−t|{d}x+{c}|",13=>$"{c}y+|{d}xt+y|",14=>$"−{d}t−y|{c}x−t|",
            15=>$"|{d}x+{c}|−({e}+1/{b})",16=>$"({g}+1/{d})−|{d}u+{c}|",_=>$"{Dec(10*g+e)}−|{d}v+{c}|"
        };
        return $"إذا كان x=−{a} وy=−{b} وz={Dec(30+e)} وt={g} وu=−{a}/{b} وv=−{Dec(a)}، فأوجد قيمة {body}. اكتب عددًا دقيقًا أو كسرًا.";
    }
    private static (long N,long D) Eval(P p)
    {
        var(m,a,b,c,d,e,g)=p;int z=30+e;
        return m switch {
            0=>(a+c,1),1=>(d*b,1),2=>(-c*a*b,1),3=>(-d*Math.Abs(-c*a+e)-g,1),
            4=>(d*z,10),5=>(c*b,1),6=>(Math.Abs(b-a),1),7=>(10*b+z,10),
            8=>(Math.Abs(c*a-d*b),1),9=>(g*Math.Abs(-10*d*a-c*z),10),
            10=>(-Math.Abs(c*z+10*a),10),11=>(-a*b*z,10),
            12=>(e-g*Math.Abs(-d*a+c),1),13=>(-c*b+Math.Abs(-d*a*g-b),1),
            14=>(-d*g+b*Math.Abs(-c*a-g),1),15=>(b*Math.Abs(-d*a+c)-e*b-1,b),
            16=>((g*d+1)*b-d*Math.Abs(-d*a+c*b),b*d),
            _=>(10*g+e-Math.Abs(-d*a+10*c),10)
        };
    }
    private static (int Center,int Radius,int Scale) Tolerance(P p)=>p.M switch {
        1=>(500+10*p.A+p.B,p.C,100),
        2=>(100+10*p.A+p.B,p.C,10),
        3=>(1000+10*p.A+p.B,10*p.C+p.D,10),
        4=>(120+p.A,p.B+p.C,1),
        _=>(200+10*p.A+p.B,10*p.C+p.D,10)
    };
    private static string Measurement(int units,int scale)=>(units/(decimal)scale).ToString(scale==100?"0.00":scale==10?"0.0":"0",CultureInfo.InvariantCulture);
    private static string TolerancePrompt(string f,P p)
    {
        var (center,r,scale)=Tolerance(p);string c=Measurement(center,scale),v=Measurement(r,scale);
        if(f==Model)return p.M==0?$"أداة قياس لها حدان {Measurement(center-r,scale)} و{Measurement(center+r,scale)}. اكتب معادلة القيمة المطلقة من الصورة |x−c|=r التي تمثل الحدين.":$"القيمة المرجعية {c} والانحراف الأقصى {v}. اكتب معادلة الحدين باستعمال x على الصورة |x−c|=r.";
        if(p.M==2)return $"يجب ألا تقل الحرارة الحقيقية عن {c}، وخطأ القياس لا يزيد على {v}. ما أقل قراءة تضمن ذلك؟";
        if(p.M==0)return $"حل |x−{c}|={v}، واكتب الحد الأدنى ثم الأعلى مفصولين بفاصلة.";
        string context=p.M==1?"الوزن المرجعي":p.M==3?"درجة الحرارة المرجعية":"الارتفاع المرجعي";
        return $"{context} {c} والانحراف المسموح {v}. أوجد الحد الأدنى ثم الأعلى، مفصولين بفاصلة.";
    }
    private static string TruthPrompt(P p)=>p.M switch {
        0=>$"إذا كان |a|>{p.A}، فإن |a+{p.B}|>{p.A+p.B}. هل العبارة دائمًا أم أحيانًا أم أبدًا؟",
        1=>$"إذا كان |x|<{p.A}، فإن |x|+{p.B}>0. هل العبارة دائمًا أم أحيانًا أم أبدًا؟",
        _=>$"إذا كان y بين {p.A} و{p.A+2*p.B} شاملًا الطرفين، فإن |y−{p.A+p.B}|≤{p.B}. هل العبارة دائمًا أم أحيانًا أم أبدًا؟"
    };
    private static (int X,int Y,int C,int D,int F) Positions(P p)
    {
        int x=p.M==0?-p.A:p.A,y=p.M==0?p.B:-p.B;
        int c=Math.Min(x,y)-p.C,d=Math.Max(x,y)+p.D;
        return(x,y,c,d,d+p.G);
    }
    private static string ComparePrompt(P p)
    {
        var(a,b,c,d,g)=Positions(p);
        return $"على خط الأعداد A={a}، B={b}، C={c}، D={d}، F={g}. أكمل 12 مقارنة بالترتيب: A+C مع B+C، A+D مع B+D، A+F مع B+F، B+C مع A+C، B+D مع A+D، B+F مع A+F؛ ثم المقارنات الست نفسها باستبدال + بـ −. اكتب < أو > لكل مقارنة وافصل بفواصل.";
    }
    internal static Item Build(string f,Random r)
    {
        if(!Supports(f))throw new InvalidOperationException("Unknown G11 absolute family");
        int modes=f switch {Roots=>20,Value=>18,Compare=>2,Bounds=>5,Model=>4,_=>3};
        int m=r.Next(modes);if(f==Model&&m>=2)m++;
        var p=new Dictionary<string,int>{{"mode",m},{"a",r.Next(2,10)},{"b",r.Next(2,10)},{"c",r.Next(2,10)},{"d",r.Next(2,10)},{"e",r.Next(2,10)},{"g",r.Next(2,10)}};
        if(!Read(f,p,out P v))throw new InvalidOperationException("Invalid bounded parameters");
        string prompt=f switch {
            Roots=>"حل المعادلة "+EquationText(v)+". اكتب جميع الحلول الدقيقة مفصولة بفواصل؛ أو لا حل.",
            Value=>ValuePrompt(v),Bounds or Model=>TolerancePrompt(f,v),Truth=>TruthPrompt(v),_=>ComparePrompt(v)
        };
        return new(f,prompt,"احسب ما داخل القيمة المطلقة أولًا. عند الحل، افحص كل حالة وتحقق بالتعويض في العلاقة الأصلية، وراعِ القيود.",AssessmentItemType.ShortAnswer,p);
    }
    internal static string Solve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!Read(f,p,out P v))throw new InvalidOperationException("Invalid G11 absolute parameters");
        if(f==Roots){var q=SolveRoots(v);return q.Count==0?"لا حل":string.Join(",",q.Select(x=>Frac(x.N,x.D)));}
        if(f==Value){var q=Eval(v);return Frac(q.N,q.D);}
        if(f==Truth)return v.M==0?"أحيانًا":"دائمًا";
        if(f==Compare){var t=v.M==0?"<":">";var u=v.M==0?">":"<";return string.Join(",",Enumerable.Repeat(t,3).Concat(Enumerable.Repeat(u,3)).Concat(Enumerable.Repeat(t,3)).Concat(Enumerable.Repeat(u,3)));}
        var (center,r,scale)=Tolerance(v);
        if(f==Model)return $"|x−{Measurement(center,scale)}|={Measurement(r,scale)}";
        return v.M==2?Frac(center+r,scale):Frac(center-r,scale)+","+Frac(center+r,scale);
    }
    private static bool Equal(string s,long n,long d)=>Rational(s,out long a,out long b)&&a*d==b*n;
    internal static bool Verify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!Read(f,p,out P v)||string.IsNullOrWhiteSpace(raw)||raw.Length>256)return false;
        string s=Normalize(raw);var(m,a,b,c,d,e,g)=v;
        if(f==Roots)
        {
            var z=Shape(v);int count=CountOriginalRoots(z);
            if(count<0)return false;
            if(count==0)return s is "لاحل" or "لايوجدحل" or "∅" or "{}" or "مجموعةالحلخالية";
            var answers=(s.StartsWith("{",StringComparison.Ordinal)&&s.EndsWith("}",StringComparison.Ordinal)?s[1..^1]:s).Replace(';',',').Split(',');
            if(answers.Length!=count)return false;
            var seen=new HashSet<(long,long)>();
            foreach(var answer in answers)
            {
                if(!Rational(answer,out long n,out long q))return false;
                var r=Reduce(n,q);
                if(!Original(z,r.N,r.D)||!seen.Add(r))return false;
            }
            return true;
        }
        if(f==Value)
        {
            if(!Rational(s,out long n,out long q))return false;
            // Substitute exact scaled integers in the original expression.
            long scale=10*b*d,x=-a*scale,y=-b*scale,z=(30+e)*b*d,t=g*scale,u=-10*a*d,w=-a*b*d;
            long actual=m switch {
                0=>Math.Abs(x-c*scale),1=>Math.Abs(d*y),2=>-c*(Math.Abs(x*y)/scale),
                3=>-d*Math.Abs(c*x+e*scale)-g*scale,
                4=>Math.Abs(-d*z),5=>Math.Abs(c*y),6=>Math.Abs(x-y),7=>Math.Abs(y-z),
                8=>Math.Abs(d*y-c*x),9=>g*Math.Abs(d*x-c*z),10=>-Math.Abs(c*z-x),
                11=>-Math.Abs(x*y*z)/(scale*scale),12=>e*scale-t*Math.Abs(d*x+c*scale)/scale,
                13=>c*y+Math.Abs(d*x*t/scale+y),14=>-d*t-y*Math.Abs(c*x-t)/scale,
                15=>Math.Abs(d*x+c*scale)-e*scale-scale/b,
                16=>g*scale+scale/d-Math.Abs(d*u+c*scale),
                _=>(10*g+e)*scale/10-Math.Abs(d*w+c*scale)
            };
            return n*scale==q*actual;
        }
        if(f==Truth)
        {
            // m=0 has a positive witness and a negative counterexample.
            // m=1 follows from nonnegativity; m=2 from the closed interval.
            return m==0?(s is "أحيانًا" or "أحيانا" or "احيانا"):(s is "دائمًا" or "دائما");
        }
        if(f==Compare)
        {
            var vals=s.Replace(';',',').Split(',');if(vals.Length!=12)return false;
            var(x,y,h,i,j)=Positions(v);int idx=0;
            foreach(int sign in new[]{1,-1})
            foreach(bool reversed in new[]{false,true})
            foreach(int shift in new[]{h,i,j})
            {
                int left=(reversed?y:x)+sign*shift,right=(reversed?x:y)+sign*shift;
                if(vals[idx++]!=(left<right?"<":">"))return false;
            }
            return true;
        }
        var (center,radius,units)=Tolerance(v);
        if(f==Model)
        {
            // Bounded structural contract for the requested centre-radius form.
            var match=Regex.Match(s,@"^\|x-(?<c>[0-9]{1,6}(?:\.[0-9]{1,6}|/[0-9]{1,6})?)\|=(?<r>[0-9]{1,6}(?:\.[0-9]{1,6}|/[0-9]{1,6})?)$",RegexOptions.CultureInvariant);
            return match.Success&&Equal(match.Groups["c"].Value,center,units)&&Equal(match.Groups["r"].Value,radius,units);
        }
        if(m==2)return Equal(s,center+radius,units);
        var bds=s.Replace(';',',').Split(',');
        if(bds.Length!=2||!Rational(bds[0],out long n1,out long d1)||!Rational(bds[1],out long n2,out long d2))return false;
        return units*n1==(center-radius)*d1&&units*n2==(center+radius)*d2;
    }
}
