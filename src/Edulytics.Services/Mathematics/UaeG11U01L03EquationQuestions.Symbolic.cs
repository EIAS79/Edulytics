using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.BoundedLaurentPolynomialResponse;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11U01L03EquationQuestions
{
    internal const string Word=Prefix+"word_to_symbolic_expression";
    internal const string Formula=Prefix+"literal_formula_isolation";
    internal const string Distance=Prefix+"distance_formula_branches";
    static bool IsSymbolic(string? f)=>f is Word or Formula or Distance;
    static bool SymbolicMode(string f,int m)=>f switch {Word=>m is >=0 and <=8,Formula=>m is >=0 and <=11,Distance=>m is >=0 and <=3,_=>false};

    static Item BuildSymbolic(string f,Random r)
    {
        int m=r.Next(f==Word?9:f==Formula?12:4),a=r.Next(2,10),b=r.Next(2,10),c=r.Next(2,10),d=r.Next(2,10),e=r.Next(2,10),g=r.Next(2,10);
        var p=new Dictionary<string,int>{{"mode",m},{"a",a},{"b",b},{"c",c},{"d",d},{"e",e},{"g",g}};
        int scale=e%3+1;
        string factor=scale==1?"":scale.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string target=m switch {0=>"y1",1=>"y2",2=>"x1",_=>"x2"};
        string radicandCondition=m<2?"d²≥(x2−x1)²":"d²≥(y2−y1)²";
        string prompt=f==Word?m switch {
            0=>$"اكتب تعبيرًا يمثل حاصل ضرب {a} في مجموع x و−{b}.",
            1=>$"اكتب الفرق بين {a} أمثال x ومربع x.",
            2=>$"اكتب الفرق بين حاصل ضرب x في {a} والعدد {b}.",
            3=>$"اكتب {a} أمثال مربع x.",
            4=>$"اكتب مكعب x مطروحًا منه {b}.",
            5=>$"اكتب {b} مضافة إلى حاصل قسمة x على {a}.",
            6=>$"اكتب {a} أمثال مكعب x مضافًا إليها {b}.",
            7=>$"اكتب حاصل قسمة الفرق بين x و{b} على {a}.",
            _=>$"اكتب مجموع مكعب x و{a} أمثال x."
        }+" استعمل x وأقواسًا عند الحاجة؛ يمكن كتابة ^2 و^3."
        :f==Distance?$"من d=√((x2−x1)²+(y2−y1)²)، اعزل {target}. اكتب الطرف الأيمن باستعمال ±sqrt(...) أو ±√(...)، وأرفق شروط الجذر في نشاط المعلم. افترض d≥0 و{radicandCondition}."
        :m switch {
            0=>$"اكتب {a}r−{b}q={c} بدلالة q.",
            1=>$"اكتب pv={factor}nrt بدلالة n، حيث r,t غير صفريين.",
            2=>$"اكتب e={factor}mc² بدلالة m، حيث c≠0.",
            3=>$"اكتب k(a+b)−{factor}d=f بدلالة a، حيث k≠0.",
            4=>$"اكتب w={factor}πr³h بدلالة h، حيث r≠0.",
            5=>$"اكتب (x+y)/{a}−u=v بدلالة y.",
            6=>$"اكتب v={factor}at²+bt+c بدلالة a، حيث t≠0.",
            7=>$"اكتب px+{factor}yz=mk بدلالة z، حيث y≠0.",
            8=>scale==1?"اكتب حجم أسطوانة بدلالة r وh: π في مربع نصف القطر في الارتفاع.":$"اكتب الحجم الكلي لـ{scale} أسطوانات متطابقة، حجم كل منها π في مربع نصف القطر r في الارتفاع h.",
            9=>$"اكتب v={factor}πr²h بدلالة h، حيث r>0.",
            10=>scale==1?"اكتب s=2πr²+2πrh بدلالة h، حيث r>0.":$"مساحة أسطح {scale} أسطوانات متطابقة s={scale}(2πr²+2πrh). اكتبها بدلالة h، حيث r>0.",
            _=>$"اكتب a={factor}h(b1+b2)/2 بدلالة b2، حيث h>0."
        }+" اكتب الطرف الأيمن فقط، واستعمل الأقواس في البسط والمقام، وπ أو pi.";
        return new(f,prompt,"حدد نطاق العمليات، واعزل المتغير بعمليات متكافئة. تحقق رمزيًا من المساواة والقيود.",AssessmentItemType.ShortAnswer,p);
    }

    static string SolveSymbolic(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!Read(f,p,out P v))throw new InvalidOperationException("Invalid bounded symbolic equation parameters");
        var (m,a,b,c,d,e,g)=v;
        if(f==Word)return m switch {0=>$"{a}(x-{b})",1=>$"{a}x-x^2",2=>$"{a}x-{b}",3=>$"{a}x^2",4=>$"x^3-{b}",5=>$"{b}+x/{a}",6=>$"{a}x^3+{b}",7=>$"(x-{b})/{a}",_=>$"x^3+{a}x"};
        if(f==Distance)return m switch {
            0=>"y2±sqrt(d^2-(x2-x1)^2)",1=>"y1±sqrt(d^2-(x2-x1)^2)",
            2=>"x2±sqrt(d^2-(y2-y1)^2)",_=>"x1±sqrt(d^2-(y2-y1)^2)"};
        int scale=e%3+1;
        string k=scale==1?"":scale.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return m switch {
            0=>$"({a}r-{c})/{b}",1=>$"pv/({k}rt)",2=>$"e/({k}c^2)",3=>$"(f+{k}d)/k-b",
            4=>$"w/({k}π*r^3)",5=>$"{a}(u+v)-x",6=>$"(v-bt-c)/({k}t^2)",7=>$"(mk-px)/({k}y)",
            8=>$"{k}πr^2h",9=>$"v/({k}π*r^2)",10=>$"(s-{2*scale}πr^2)/({2*scale}πr)",_=>$"2a/({k}h)-b1"
        };
    }

    static bool VerifySymbolic(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!Read(f,p,out P v)||string.IsNullOrWhiteSpace(raw)||raw.Length>192)return false;
        var (m,a,b,c,d,e,g)=v;
        if(f==Word)
        {
            // Independently construct coefficient expressions (expanded, not
            // the generator's wording/parenthesized answer).
            string reference=m switch {
                0=>$"{a}x-{a*b}",1=>$"-x^2+{a}x",2=>$"-{b}+{a}x",3=>$"x^2*{a}",
                4=>$"-{b}+x^3",5=>$"x/{a}+{b}",6=>$"{b}+x^3*{a}",7=>$"x/{a}-{b}/{a}",_=>$"{a}x+x^3"
            };
            return Equivalent(raw,reference,["x"],[]);
        }
        if(f==Distance)
        {
            string s=Canonical(raw).Replace("+/-","±").Replace("√(","sqrt(");
            string target=m switch {0=>"y1",1=>"y2",2=>"x1",_=>"x2"};
            string other=m switch {0=>"y2",1=>"y1",2=>"x2",_=>"x1"};
            if(s.StartsWith(target+"=",StringComparison.Ordinal))s=s[3..];
            var parts=s.Split("±",StringSplitOptions.None);
            if(parts.Length!=2||!parts[1].StartsWith("sqrt(",StringComparison.Ordinal)||!parts[1].EndsWith(')'))return false;
            string radicand=parts[1][5..^1];
            return Equivalent(parts[0],other,[other],[])
                &&(m<2?Equivalent(radicand,"d^2-x2^2+2x1x2-x1^2",["d","x1","x2"],[]):Equivalent(radicand,"d^2-y2^2+2y1y2-y1^2",["d","y1","y2"],[]));
        }
        // Verify by substituting the proposed formula into its original
        // equality under the explicitly stated nonzero-variable domain.
        int scale=e%3+1;
        return m switch {
            0=>Satisfies(raw,"q",$"{a}r-{b}q",$"{c}",["r"],[]),
            1=>Satisfies(raw,"n","pv",$"{scale}nrt",["p","v","r","t"],["r","t"]),
            2=>Satisfies(raw,"m","e",$"{scale}mc^2",["e","c"],["c"]),
            3=>Satisfies(raw,"a",$"k(a+b)-{scale}d","f",["k","b","d","f"],["k"]),
            4=>Satisfies(raw,"h","w",$"{scale}πr^3h",["w","π","r"],["π","r"]),
            5=>Satisfies(raw,"y",$"(x+y)/{a}-u","v",["x","u","v"],[]),
            6=>Satisfies(raw,"a","v",$"{scale}at^2+bt+c",["v","b","t","c"],["t"]),
            7=>Satisfies(raw,"z",$"px+{scale}yz","mk",["p","x","y","m","k"],["y"]),
            8=>Equivalent(raw,$"{scale}*h*r*r*π",["π","r","h"],["π"]),
            9=>Satisfies(raw,"h","v",$"{scale}πr^2h",["v","π","r"],["π","r"]),
            10=>Satisfies(raw,"h","s",$"{2*scale}πr^2+{2*scale}πrh",["s","π","r"],["π","r"]),
            _=>Satisfies(raw,"b2","a",$"{scale}h(b1+b2)/2",["a","h","b1"],["h"])
        };
    }
}
