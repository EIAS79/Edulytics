using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// Shared unit 02 mathematics; Arabic lesson-scoped routes. Reuse exact rational
// and interval-set checking from unit 01. No production routing until Stage D.
internal static class UaeG11Unit2FunctionQuestions
{
    const string Prefix="uae.g11.unified.u02.l01.";
    const string LinearClass="uae.g11.unified.u02.l02.linear_classify";
    const string StandardForm="uae.g11.unified.u02.l02.standard_form";
    const string Intercepts="uae.g11.unified.u02.l02.intercepts";
    const string LinearContext="uae.g11.unified.u02.l02.linear_context";
    const string LinearProperties="uae.g11.unified.u02.l02.linear_properties";
    const string LinearZero="uae.g11.unified.u02.l02.linear_zero";
    const string SlopePoints="uae.g11.unified.u02.l03.slope_points";
    const string RateTable="uae.g11.unified.u02.l03.rate_table";
    const string RateCompare="uae.g11.unified.u02.l03.rate_compare";
    const string SlopeEquation="uae.g11.unified.u02.l03.slope_equation";
    const string MissingCoordinate="uae.g11.unified.u02.l03.missing_coordinate";
    const string QuadraticRate="uae.g11.unified.u02.l03.quadratic_rate";
    const string RateGeometry="uae.g11.unified.u02.l03.rate_geometry";
    const string Relation=Prefix+"finite_relation";
    const string Equation=Prefix+"equation_classification";
    const string Evaluation=Prefix+"exact_evaluation";
    const string Substitute=Prefix+"polynomial_substitution";
    const string Domain=Prefix+"implicit_domain";
    const string Piecewise=Prefix+"piecewise_value";
    const string Interval=Prefix+"interval_notation";
    const string Discrete=Prefix+"discrete_set_rule";
    const string Difference=Prefix+"polynomial_difference_quotient";
    const string Context=Prefix+"context_function";
    const string Truth=Prefix+"function_truth";
    const string RationalSub=Prefix+"rational_substitution";
    const string RadicalSub=Prefix+"radical_substitution";
    const string RationalDiff=Prefix+"rational_difference_quotient";
    const string RadicalDiff=Prefix+"radical_difference_quotient";
    const string SymbolicDiff=Prefix+"symbolic_input_expansion";
    const string GraphTruth=Prefix+"graph_classification";
    const string ContextDomain=Prefix+"context_domain";
    const string GeometryModel=Prefix+"geometry_function_model";
    internal sealed record Item(string Family,string Prompt,string Solution,AssessmentItemType ItemType,IReadOnlyDictionary<string,int> Parameters);
    private readonly record struct P(int M,int A,int B,int C,int D,int E,int G,int O);

    const string LinePoint="uae.g11.unified.u02.l04.line_point";
    const string LineTwo="uae.g11.unified.u02.l04.line_two_points";
    const string LineRelated="uae.g11.unified.u02.l04.line_related";
    const string LineContext="uae.g11.unified.u02.l04.line_context";
    const string LineCrossing="uae.g11.unified.u02.l04.line_crossing";
    const string DirectVariation="uae.g11.unified.u02.l04.direct_variation";
    private sealed record WriteLine(string Prompt,long X1,long Y1,long X2,long Y2,long Scale,long MN,long MD);
    private static WriteLine WriteLineData(string f,P p)
    {
        var(m,a,b,c,d,e,g,o)=p;
        if(f==LinePoint)
        {
            long n=o%2==0?a:-a,q=m==2||o>=2?b:1,scale=m==0&&o>=2?10:1,x=m==0?0:c*scale,y=-d;
            return new($"مستقيم ميله {Num(n,q)} ويمر بالنقطة ({Num(x,scale)},{Num(y,scale)}). اكتب m,b في y=mx+b مفصولين بفاصلة.",x,y,x+q*scale,y+n*scale,scale,n,q);
        }
        if(f==LineTwo)
        {
            long scale=m==1?10:1,x=-a,y=b,dx=c,dy=o%2==0?d:-d;
            return new($"اكتب معادلة المستقيم المار بالنقطتين ({Num(x,scale)},{Num(y,scale)}) و({Num(x+dx,scale)},{Num(y+dy,scale)}). أدخل m,b في y=mx+b مفصولين بفاصلة.",x,y,x+dx,y+dy,scale,dy,dx);
        }
        long refn=o%2==0?a:-a,refd=b,n2=m==0?refn:-refd,d2=m==0?refd:refn;
        if(d2<0){d2=-d2;n2=-n2;}
        long px=c,py=-d;
        string baseB=m==0?Num(py*refd-refn*px+refd,refd):Num(e);
        return new($"اكتب معادلة المستقيم المار بالنقطة ({px},{py}) و{(m==0?"الموازي":"المتعامد")} للمستقيم y=({Num(refn,refd)})x+({baseB}). أدخل m,b مفصولين بفاصلة.",px,py,px+d2,py+n2,1,n2,d2);
    }
    private sealed record LinearModel(string Prompt,long M,long B,long D,long X);
    private static LinearModel WritingContext(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;
        return m switch
        {
            0=>new($"راتب أساسي {10*a} AED و{b} AED لكل وحدة. اكتب نموذج الأجر y=mx+b واحسبه عند x={c}. أدخل m,b,y بالترتيب.",b,10*a,1,c),
            1=>new($"راتب أساسي {a} AED و{Num(b,10)} AED لكل طلب. اكتب m,b,y عند {10*c} طلبًا بالترتيب.",b,10*a,10,10*c),
            2=>new($"مبيعات عند البداية {1000*a} AED وبعد {c} سنوات {1000*a+100*b*c} AED. اكتب m,b,y عند x={d} سنوات بافتراض ثبات المعدل.",100*b,1000*a,1,d),
            3=>new($"تعداد افتراضي يبدأ من {100*a} وينخفض {b} لكل فترة. اكتب m,b,y بعد {c} فترات.",-b,100*a,1,c),
            4=>new($"عدد الكلمات الباقية W={a}({b+c}−x). أدخل الميل والمقطع W عند x=0 ثم W({c}).",-a,a*(b+c),1,c),
            5=>new($"راتب عند {a} طلبات يساوي {10*c+b*a} AED، وعند {a+d} طلبات يساوي {10*c+b*(a+d)} AED. اكتب m,b,y عند x={a+e}.",b,10*c,1,a+e),
            _=>new($"خدمة تبدأ بتكلفة {a*10} AED وتكلف {b} لكل ساعة. اكتب الميل والمقطع والكلفة عند {g} ساعات.",b,10*a,1,g)
        };
    }
    private static (string Prompt,long M1,long B1,long M2,long B2) CrossingData(P p)
    {
        if(p.M==1)return ($"متى تتساوى القيمتان {p.A}x و{p.A+p.B}x؟ اكتب قيمة x.",p.A,0,p.A+p.B,0);
        int a=p.A,b=p.B,c=p.C,d=p.D;
        return ($"متجر أول رسومه {10*a} AED و{b+c} AED/km؛ الثاني رسومه {10*a+c*d} AED و{b} AED/km. عند أي مسافة تتساوى التكلفتان؟",b+c,10*a,b,10*a+c*d);
    }
    private static (string Prompt,long KNum,long KDen,long KnownX,long KnownYNum,long TargetX) VariationData(P p)
    {
        long n=p.O%2==0?p.A:-p.A,d=p.B,x=p.C;
        return ($"يتغير y طرديًا مع x. إذا y={Num(n*p.D,d)} عندما x={p.D}، أوجد {(p.M==0?"ثابت التغير k":"قيمة y عند x="+x)}.",n,d,p.D,n*p.D,x);
    }
    private static bool VerifyWrittenLine(string f,P p,string raw)
    {
        var z=WriteLineData(f,p);var s=raw.Split(',');
        if(s.Length!=2||!Rational(s[0],out long mn,out long md)||!Rational(s[1],out long bn,out long bd)||md==0||bd==0)return false;
        bool On(long x,long y)=>(System.Numerics.BigInteger)mn*x*bd+(System.Numerics.BigInteger)bn*md*z.Scale==(System.Numerics.BigInteger)y*md*bd;
        return On(z.X1,z.Y1)&&On(z.X2,z.Y2);
    }
    private static bool VerifyWritingContext(P p,string s)
    {
        var z=WritingContext(p);var a=s.Split(',');
        if(a.Length!=3||!Rational(a[0],out long mn,out long md)||!Rational(a[1],out long bn,out long bd)||!Rational(a[2],out long yn,out long yd)||md==0||bd==0||yd==0)return false;
        if(!Eq(a[1],z.B,z.D))return false;
        if(((System.Numerics.BigInteger)mn*bd+(System.Numerics.BigInteger)bn*md)*z.D!=(System.Numerics.BigInteger)(z.M+z.B)*md*bd)return false;
        return ((System.Numerics.BigInteger)mn*z.X*bd+(System.Numerics.BigInteger)bn*md)*yd==(System.Numerics.BigInteger)yn*md*bd;
    }


    const string SpecialPiece="uae.g11.unified.u02.l05.piecewise_domain_range";
    const string SpecialRule="uae.g11.unified.u02.l05.piecewise_rule";
    const string SpecialFloor="uae.g11.unified.u02.l05.floor_profile";
    const string SpecialAbs="uae.g11.unified.u02.l05.absolute_profile";
    const string SpecialAbsRule="uae.g11.unified.u02.l05.absolute_rule";
    const string SpecialAbsFloor="uae.g11.unified.u02.l05.absolute_floor";
    const string SpecialStep="uae.g11.unified.u02.l05.step_context";
    const string SpecialRelation="uae.g11.unified.u02.l05.absolute_relation";
    private sealed record SBranch(long M,long B,long Den,long? L,long? H,bool LC,bool HC);
    private static string SInterval(string? l,string? h,bool lc,bool hc)=>
        (l is not null&&lc?"[":"(")+(l??"-∞")+","+(h??"∞")+(h is not null&&hc?"]":")");
    private static string SDomain(SBranch z)=>SInterval(z.L?.ToString(System.Globalization.CultureInfo.InvariantCulture),z.H?.ToString(System.Globalization.CultureInfo.InvariantCulture),z.LC,z.HC);
    private static string SRange(SBranch z)
    {
        if(z.M==0){string y=Num(z.B,z.Den);return "["+y+","+y+"]";}
        string? l=z.L is long a?Num(z.M*a+z.B,z.Den):null,h=z.H is long b?Num(z.M*b+z.B,z.Den):null;
        return z.M>0?SInterval(l,h,z.LC,z.HC):SInterval(h,l,z.HC,z.LC);
    }
    private static string SRule(SBranch z)=>$"({z.M}x+({z.B}))/{z.Den} إذا x∈{SDomain(z)}";
    private static SBranch[] SpecialBranches(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;
        return m switch
        {
            0=>[new(0,-b,1,null,-a,false,true),new(d,0,1,-a,c,false,false),new(-e,g,1,c,null,true,false)],
            1=>[new(-b,0,1,null,-a,false,true),new(1,d,1,0,c,false,true),new(0,e,1,c,null,false,false)],
            2=>[new(b,0,1,null,-a,false,true),new(0,d,1,-a,c,false,true),new(-e,g,1,c+2,null,false,false)],
            _=>[new(0,-b,1,null,-a-2,false,false),new(d,-e,1,-a,c,true,true),new(2,-g,1,c+2,null,false,false)]
        };
    }
    private static SBranch[] RuleBranches(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;long l=-a,h=c;
        return m switch
        {
            0=>[new(b,d,1,null,l,false,false),new(-1,e,1,l,h,true,true),new(0,g,1,h,null,false,false)],
            1=>[new(-1,-b,2,null,l,false,true),new(0,d,1,l,h,false,false),new(e,g,1,h,null,true,false)],
            2=>[new(b,d,1,null,l,false,false),new(-1,e,1,l,h,true,false),new(-1,g,1,h,null,true,false)],
            _=>[new(0,-g,1,null,l-2,false,true),new(1,d,4,l,h,true,true),new(o%2==0?b:0,e,1,h+2,null,false,false)]
        };
    }
    private static (long X1,long X2) SampleXs(SBranch z)
    {
        if(z.L is null)return (z.H!.Value-2,z.H.Value-1);
        if(z.H is null)return (z.L.Value+1,z.L.Value+2);
        return (z.L.Value+1,z.H.Value-1);
    }
    private static string RuleGraphDescription(SBranch z)
    {
        var(x1,x2)=SampleXs(z);
        return $"فرع يمر بالنقطتين ({x1},{Num(z.M*x1+z.B,z.Den)}) و({x2},{Num(z.M*x2+z.B,z.Den)})، يبدأ {(z.L is long l?$"عند x={l} بنهاية {(z.LC?"مغلقة":"مفتوحة")}":"بشعاع نحو اليسار")} وينتهي {(z.H is long h?$"عند x={h} بنهاية {(z.HC?"مغلقة":"مفتوحة")}":"بشعاع نحو اليمين")}";
    }
    private static (string Prompt,string Domain,string Range) SpecialPieceData(P p)
    {
        if(p.M==4)
        {
            int a=p.A,c=a+1,b=p.B;
            return ($"f(x)=⌊x⌋ إذا x<−{a}؛ x+{b} إذا −{a}≤x≤{c}؛ −|x| إذا x>{c}.",
                "ℝ",SInterval(null,(-c).ToString(),false,true)+"∪"+SInterval((b-a).ToString(),(b+c).ToString(),true,true));
        }
        if(p.M==5)
        {
            int a=p.A,c=p.C;
            return ($"f(x)=−|x| إذا x<−{a}؛ |x| إذا −{a}≤x≤{c}؛ |−x| إذا x>{c}.","ℝ",$"(-∞,-{a})∪[0,∞)");
        }
        var bs=SpecialBranches(p);
        return ("f(x): "+string.Join("؛ ",bs.Select(SRule)),string.Join("∪",bs.Select(SDomain)),string.Join("∪",bs.Select(SRange)));
    }
    private static long FloorExact(long n,long d)=>n>=0?n/d:-((-n+d-1)/d);
    private static long CeilExact(long n,long d)=>-FloorExact(-n,d);
    private static (string Prompt,long Value,long Stride,long Residue) SpecialFloorData(P p,bool nested)
    {
        var(m,a,b,c,d,e,g,o)=p;
        long k=nested?1:m==0?(o%2==0?a:-a):m==3?a:1;
        long bn=m==3?1:m==2?b:1,bd=m==3||nested&&m==0?2:1;
        if(nested&&m==1)bn=b;
        long c0=nested?0:m==1?-c:m>=2?c:0,d0=nested?0:m==0?-e:m==2?-d:0;
        long xn=o%2==0?-d:d,xd=e;
        long v=k*FloorExact(bn*xn+c0*bd*xd,bd*xd)+d0;
        if(nested)v=Math.Abs(v);
        long step=Math.Abs(k),r=(d0%step+step)%step;
        string expr=$"{k}⌊({Num(bn,bd)})x+({c0})⌋+({d0})";if(nested)expr="|"+expr+"|";
        string text=nested?$"f(x)={expr}. أدخل f({Num(xn,xd)})، ثم أصغر عنصر في المدى، ثم الفرق بين عنصرين متتاليين في المدى، مفصولة بفواصل.":"";
        if(!nested)text=$"f(x)={expr}. أدخل f({Num(xn,xd)})، ثم s,r بحيث المدى {{sn+r | n∈ℤ}} وs>0 و0≤r<s، مفصولة بفواصل.";
        return(text,v,nested?0:step,nested?1:r);
    }
    private static (string Prompt,long HN,long HD,long K,long SN,long SD,string Range) SpecialAbsData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;
        long aa=m==2||m==3?-a:a,bn=m==3?1:(o%2==0?b:-b),bd=m==3?2:1,cc=m==0?0:c,dd=o>=2?-d:d;
        long hn=-cc*bd,hd=bn;if(hd<0){hn=-hn;hd=-hd;}
        long sn=aa*Math.Abs(bn),sd=bd;
        return ($"f(x)={aa}|({Num(bn,bd)})x+({cc})|+({dd})",hn,hd,dd,sn,sd,aa>0?$"[{dd},∞)":$"(-∞,{dd}]");
    }
    private static (long H,long K,long A,long Den,long X,long YN) SpecialAbsRuleData(P p)
    {
        long h=p.M==0?0:-p.C,k=p.M==0?p.D:-p.D,a=p.O%2==0?p.A:-p.A,d=p.M==0?2:1,x=h+p.B;
        return (h,k,a,d,x,k*d+a*p.B);
    }
    private static (string Prompt,string Answer) SpecialStepData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;long n=2*c+(o%2),q=2;
        if(m==0)return ($"رسوم أول ساعة أو جزء منها {10*a} AED، وكل ساعة إضافية أو جزء منها {5*b} AED. احسب التكلفة عند {Num(n,q)} ساعة.",Num(10*a+5*b*(CeilExact(n,q)-1)));
        if(m==1)return ($"الدفع {a} AED لكل صندوق مكتمل فقط. إذا أحضر شخص {Num(n,q)} صندوقًا أو جزءًا، فما الدفع؟",Num(a*FloorExact(n,q)));
        if(m==2){long capacity=50*a,tickets=capacity*c+(o%2==0?0:b);return ($"مسرح يسع {capacity} في العرض. ما الحد الأدنى من العروض لـ{tickets} تذكرة؟",Num(CeilExact(tickets,capacity)));}
        if(m==3){long t=o switch {0=>1,1=>2,2=>4,_=>6};long price=t<=1?a:t<=2?a+b:t<=4?a+b+c:a+b+c+d;return ($"أجرة افتراضية: 0<t≤0.5 ساعة {a} AED؛ 0.5<t≤1 {a+b}؛ 1<t≤2 {a+b+c}؛ 2<t≤24 {a+b+c+d}. احسب الأجرة عند t={Num(t,2)} ساعة.",Num(price));}
        if(m==4){long cap=10*a,x=o%2==0?cap-b:cap+b;return ($"تبرع x≥0، وتطابق جهة التبرع حتى سقف {cap} AED. اكتب معاملات الفرعين y=m₁x+b₁ عندما x≤السقف وy=m₂x+b₂ عندما x>السقف، ثم الإجمالي عند x={x}. أدخل m₁,b₁,m₂,b₂,y.",Vec(2,0,1,cap,x+Math.Min(x,cap)));}
        long center=10*a+5,xv=center+(o%2==0?-b:b);
        return ($"عداد يقرأ {center} km/h، والسرعة الفعلية a≥0. اكتب مركز دالة الفرق |a−c|، ثم الفرق عند a={xv}، ثم المجال بالفترات. افصل الحقول بفواصل منقوطة.",$"{center};{Math.Abs(xv-center)};[0,∞)");
    }
    private static (string Prompt,string Domain) SpecialRelationData(P p)
    {
        if(p.M==0)return ("x=|y|","[0,∞)");
        return ($"|y|={p.A}|x+{p.B}|−{p.A*p.C}",$"(-∞,-{p.B+p.C}]∪[{p.C-p.B},∞)");
    }
    private static bool SEqual(string s,long n,long d=1)=>Rational(s,out long a,out long b)&&b!=0&&(System.Numerics.BigInteger)a*d==(System.Numerics.BigInteger)n*b;
    private static bool SSet(string expected,string proposed)=>UaeG11U01L06CompoundInequalities.EquivalentInterval(expected,proposed);
    private static string SpecialPrompt(string f,P p)
    {
        if(f==SpecialPiece)return SpecialPieceData(p).Prompt+" اكتب المجال ثم المدى بترميز الفترات، مفصولين بفاصلة منقوطة؛ استعمل [a,a] للقيمة المفردة وℝ لكل الحقيقيات.";
        if(f==SpecialRule)return string.Join("؛ ",RuleBranches(p).Select(RuleGraphDescription))+". اكتب m,b ثم مجال كل فرع وفق الصيغة m1,b1;D1;m2,b2;D2;m3,b3;D3.";
        if(f==SpecialFloor||f==SpecialAbsFloor)return SpecialFloorData(p,f==SpecialAbsFloor).Prompt;
        if(f==SpecialAbs)return SpecialAbsData(p).Prompt+". اكتب إحداثيي الرأس h,k ثم الميل الأيسر والأيمن ثم المدى؛ بالصيغة h,k;left,right;R.";
        if(f==SpecialAbsRule){var z=SpecialAbsRuleData(p);return $"رسم قيمة مطلقة رأسه ({z.H},{z.K}) ويمر بالنقطة ({z.X},{Num(z.YN,z.Den)}). اكتب A,h,k في A|x−h|+k مفصولة بفواصل.";}
        if(f==SpecialStep)return SpecialStepData(p).Prompt;
        var r=SpecialRelationData(p);return $"للعلاقة {r.Prompt} أوجد المجال والمدى وهل y دالة في x؟ اكتب D;R;F حيث F=1 للدالة و0 لغير الدالة.";
    }
    private static string SpecialSolve(string f,P p)
    {
        if(f==SpecialPiece){var z=SpecialPieceData(p);return z.Domain+";"+z.Range;}
        if(f==SpecialRule)return string.Join(";",RuleBranches(p).Select(z=>Num(z.M,z.Den)+","+Num(z.B,z.Den)+";"+SDomain(z)));
        if(f==SpecialFloor||f==SpecialAbsFloor){var z=SpecialFloorData(p,f==SpecialAbsFloor);return Vec(z.Value,z.Stride,z.Residue);}
        if(f==SpecialAbs){var z=SpecialAbsData(p);return Num(z.HN,z.HD)+","+Num(z.K)+";"+Num(-z.SN,z.SD)+","+Num(z.SN,z.SD)+";"+z.Range;}
        if(f==SpecialAbsRule){var z=SpecialAbsRuleData(p);return Num(z.A,z.Den)+","+Num(z.H)+","+Num(z.K);}
        if(f==SpecialStep)return SpecialStepData(p).Answer;
        var r=SpecialRelationData(p);return r.Domain+";ℝ;0";
    }
    private static bool SpecialVerify(string f,P p,string s)
    {
        var parts=s.Split(';');
        if(f==SpecialPiece){var z=SpecialPieceData(p);return parts.Length==2&&SSet(z.Domain,parts[0])&&SSet(z.Range,parts[1]);}
        if(f==SpecialRule)
        {
            if(parts.Length!=6)return false;var bs=RuleBranches(p);
            for(int i=0;i<3;i++)
            {
                var z=bs[i];var pair=parts[2*i].Split(',');
                if(pair.Length!=2||!Rational(pair[0],out long mn,out long md)||!Rational(pair[1],out long bn,out long bd)||md==0||bd==0||!SSet(SDomain(z),parts[2*i+1]))return false;
                var(x1,x2)=SampleXs(z);
                bool On(long x)=>((System.Numerics.BigInteger)mn*x*bd+(System.Numerics.BigInteger)bn*md)*z.Den==(System.Numerics.BigInteger)(z.M*x+z.B)*md*bd;
                if(!On(x1)||!On(x2))return false;
            }
            return true;
        }
        if(f==SpecialFloor||f==SpecialAbsFloor){var z=SpecialFloorData(p,f==SpecialAbsFloor);var q=s.Split(',');return q.Length==3&&SEqual(q[0],z.Value)&&SEqual(q[1],z.Stride)&&SEqual(q[2],z.Residue);}
        if(f==SpecialAbs){var z=SpecialAbsData(p);if(parts.Length!=3)return false;var v=parts[0].Split(',');var q=parts[1].Split(',');return v.Length==2&&q.Length==2&&SEqual(v[0],z.HN,z.HD)&&SEqual(v[1],z.K)&&SEqual(q[0],-z.SN,z.SD)&&SEqual(q[1],z.SN,z.SD)&&SSet(z.Range,parts[2]);}
        if(f==SpecialAbsRule){var z=SpecialAbsRuleData(p);var q=s.Split(',');return q.Length==3&&SEqual(q[1],z.H)&&SEqual(q[2],z.K)&&Rational(q[0],out long n,out long d)&&d!=0&&(System.Numerics.BigInteger)n*(z.X-z.H)*z.Den==(System.Numerics.BigInteger)(z.YN-z.K*z.Den)*d;}
        if(f==SpecialStep)
        {
            if(p.M==4){long cap=10*p.A,x=p.O%2==0?cap-p.B:cap+p.B;var q=s.Split(',');return q.Length==5&&SEqual(q[0],2)&&SEqual(q[1],0)&&SEqual(q[2],1)&&SEqual(q[3],cap)&&SEqual(q[4],x+Math.Min(x,cap));}
            if(p.M==5){long center=10*p.A+5;return parts.Length==3&&SEqual(parts[0],center)&&SEqual(parts[1],p.B)&&SSet("[0,∞)",parts[2]);}
            var z=SpecialStepData(p);return Rational(z.Answer,out long en,out long ed)&&SEqual(s,en,ed);
        }
        var r=SpecialRelationData(p);return parts.Length==3&&SSet(r.Domain,parts[0])&&SSet("ℝ",parts[1])&&SEqual(parts[2],0);
    }
    private static bool IsSpecial(string f)=>f is SpecialPiece or SpecialRule or SpecialFloor or SpecialAbs or SpecialAbsRule or SpecialAbsFloor or SpecialStep or SpecialRelation;

    const string GAGraphValue="uae.g11.unified.u02.l06.graph_value";
    const string GAGraphDomainRange="uae.g11.unified.u02.l06.graph_domain_range";
    const string GAGraphZeros="uae.g11.unified.u02.l06.graph_zeros";
    const string GARelationSymmetry="uae.g11.unified.u02.l06.relation_symmetry";
    const string GAFunctionParity="uae.g11.unified.u02.l06.function_parity";
    const string GAGraphContext="uae.g11.unified.u02.l06.graph_context";
    const string GAFiniteGraphRead="uae.g11.unified.u02.l06.finite_graph_read";
    const string GANearAsymptote="uae.g11.unified.u02.l06.near_asymptote";
    const string GASymmetryPoints="uae.g11.unified.u02.l06.symmetry_points";
    const string GAParityReasoning="uae.g11.unified.u02.l06.parity_reasoning";
    const string GAParityComposition="uae.g11.unified.u02.l06.parity_composition";

    // Lesson 09: exact inverse relations and functions. Free drawing/proof remains teacher reviewed.
    const string InvFinite="uae.g11.unified.u02.l09.inverse_relation";
    const string InvProfile="uae.g11.unified.u02.l09.inverse_profile";
    const string InvAffine="uae.g11.unified.u02.l09.inverse_affine";
    const string InvBranch="uae.g11.unified.u02.l09.inverse_branch";
    const string InvRadical="uae.g11.unified.u02.l09.inverse_radical";
    const string InvRational="uae.g11.unified.u02.l09.inverse_rational";
    const string InvPair="uae.g11.unified.u02.l09.inverse_pair";
    const string InvContext="uae.g11.unified.u02.l09.inverse_context";
    const string InvCompose="uae.g11.unified.u02.l09.inverse_composition";
    const string InvPiece="uae.g11.unified.u02.l09.inverse_piecewise";
    const string InvParam="uae.g11.unified.u02.l09.inverse_parametric";
    private static bool IsInverse(string f)=>f is InvFinite or InvProfile or InvAffine or InvBranch or InvRadical or InvRational or InvPair or InvContext or InvCompose or InvPiece or InvParam;
    private sealed record InverseTask(string Prompt,(long N,long D)[] Numbers,string[] Sets);
    private static (long N,long D) Iq(long n,long d=1)=>(n,d);
    private static string InvHalf(long k,bool right,bool closed=true)=>right?$"{(closed?"[":"(")}{k},∞)":$"(-∞,{k}{(closed?"]":")")}";
    private static InverseTask InvData(string f,P p)
    {
        long a=p.A,b=p.B,c=p.C,d=p.D,e=p.E,g=p.G;
        long sign=p.O%2==0?1:-1, k=sign*b, h=p.O>=2?-c:c, side=p.M%2==0?1:-1;
        string all="ℝ";
        if(f==InvAffine)
        {
            long slope=sign*a,den=p.M==0?1:d;
            return new($"إذا f(x)=({slope}x+({k}))/{den}، أوجد معكوسها mx+n. أدخل m,n بالترتيب.",[Iq(den,slope),Iq(-k,slope)],[]);
        }
        if(f==InvBranch)
        {
            long scale=sign*a;
            if(p.M==2)return new($"إذا f(x)={scale}(x−({h}))³+({k})، اكتب المعكوس H+∛(Ax+B). أدخل H,A,B.",[Iq(h),Iq(1,scale),Iq(-k,scale)],[]);
            if(p.M==3)
            {
                return new($"إذا f(x)={scale}|x−({h})|+({k}) مع x≤{h}، اكتب المعكوس mx+n ثم مجاله ومداه. افصل المعاملين بفاصلة والحقول بفاصلة منقوطة.",
                    [Iq(-1,scale),Iq(h*scale+k,scale)],[InvHalf(k,scale>0),InvHalf(h,false)]);
            }
            return new($"إذا f(x)={scale}(x−({h}))²+({k}) مع x{(side>0?"≥":"≤")}{h}، اكتب المعكوس H+S√(Ax+B)، حيث S=1 أو -1. أدخل H,S,A,B؛المجال؛المدى.",
                [Iq(h),Iq(side),Iq(1,scale),Iq(-k,scale)],[InvHalf(k,scale>0),InvHalf(h,side>0)]);
        }
        if(f==InvRadical)
        {
            if(p.M==0)
            {
                long scale=sign*a;
                return new($"إذا f(x)={scale}√(x−({h}))+({k})، اكتب المعكوس Ax²+Bx+C؛ ثم المجال؛ ثم المدى. أدخل A,B,C بفواصل.",
                    [Iq(1,a*a),Iq(-2*k,a*a),Iq(k*k+h*a*a,a*a)],[InvHalf(k,scale>0),InvHalf(h,true)]);
            }
            return new($"إذا f(x)={a}/√({(sign>0?$"x−({h})":$"{h}−x")})، اكتب المعكوس H+C/x²؛المجال؛المدى. أدخل H,C بفاصلة.",
                [Iq(h),Iq(sign*a*a)],["(0,∞)",InvHalf(h,sign>0,false)]);
        }
        if(f==InvRational)
        {
            long scale=sign*a;
            string rule=p.M==0?$"{k}+({scale})/(x−({h}))":$"({k}x+({scale-k*h}))/(x−({h}))";
            return new($"إذا f(x)={rule}، اكتب المعكوس H+A/(x−K). أدخل H,A,K؛المجال؛المدى.",
                [Iq(h),Iq(scale),Iq(k)],[CoExcept(k),CoExcept(h)]);
        }
        if(f==InvProfile)
        {
            string rule,domain=all,range=all;bool yes=true;
            switch(p.M)
            {
                case 0:rule=$"{a}x+{b}";break;
                case 1:rule=b.ToString();range=$"[{b},{b}]";yes=false;break;
                case 2:rule=$"{a}(x−{c})²+{b}";range=InvHalf(b,true);yes=false;break;
                case 3:rule=$"−{a}(x−{c})²+{b}، x≤{c}";domain=InvHalf(c,false);range=InvHalf(b,false);break;
                case 4:rule=$"(x−{c})³+{b}";break;
                case 5:rule=$"|x−{c}|+{b}";range=InvHalf(b,true);yes=false;break;
                case 6:rule=$"{a}/(x−{c})+{b}";domain=CoExcept(c);range=CoExcept(b);break;
                case 7:rule=$"√(x−{c})+{b}";domain=InvHalf(c,true);range=InvHalf(b,true);break;
                case 8:rule=$"x³−{a*a}x";yes=false;break;
                case 9:rule=$"√({a*a}−x²)";domain=$"[-{a},{a}]";range=$"[0,{a}]";yes=false;break;
                case 10:rule=$"{a}/√(x−{c})";domain=InvHalf(c,true,false);range="(0,∞)";break;
                default:rule=$"|x−{c}|+{b}، x≥{c}";domain=InvHalf(c,true);range=InvHalf(b,true);break;
            }
            return new($"للدالة f(x)={rule}، أدخل 1 إذا كان معكوسها دالة أو 0 إذا لم يكن؛ ثم مجال المعكوس بوصفه علاقة؛ ثم مداه. افصل الحقول بفاصلة منقوطة.",[Iq(yes?1:0)],[range,domain]);
        }
        if(f==InvPair)
        {
            string fr,gr;bool yes=p.O%2==0;long shift=yes?0:1;
            switch(p.M)
            {
                case 0:fr=$"{a}x+{b}";gr=$"(x−{b})/{a}+{shift}";break;
                case 1:fr=$"{a}(x−{c})²+{b}، x≥{c}";gr=$"{c}+√((x−{b})/{a})+{shift}، x≥{b}";break;
                case 2:fr=$"{a}√(x−{c})+{b}، x≥{c}";gr=$"((x−{b})/{a})²+{c}+{shift}، x≥{b}";break;
                case 3:fr=$"{a}/(x−{c})+{b}، x≠{c}";gr=$"{c}+{a}/(x−{b})+{shift}، x≠{b}";break;
                default:fr=$"{a}(x−{c})²+{b} على ℝ";gr=$"{c}+√((x−{b})/{a})، x≥{b}";yes=false;break;
            }
            return new($"هل f(x)={fr} وg(x)={gr} معكوستان على المجالين المحددين؟ أدخل 1 لنعم أو 0 للا. برهن بالتركيبين مع المعلم.",[Iq(yes?1:0)],[]);
        }
        if(f==InvContext)
        {
            return p.M switch
            {
                0=>new($"راتب C(x)={10*a}+{b}x AED بعد x طلبات. كم طلبًا إذا كان الراتب {10*a+b*c} AED؟",[Iq(c)],[]),
                1=>new($"السيارة تقطع {a} km لكل لتر. كم لترًا يلزم لقطع {b*c} km؟",[Iq(b*c,a)],[]),
                2=>new($"تكلفة {a+b} زهرة، سعر النوع الأول {d+e} AED والثاني {d} AED. إذا دفعت {d*(a+b)+e*a} AED فكم زهرة من النوع الأول؟",[Iq(a)],[]),
                3=>new($"سعر نهائي C(x)=({100+b}/100)x+{10*a} AED. إذا كانت التكلفة {Num((100+b)*100*c+1000*a,100)} AED فأوجد السعر الأصلي.",[Iq(100*c)],[]),
                4=>new($"مساحة دائرة {a*a}π cm². استرجع نصف القطر غير السالب بالسنتيمتر.",[Iq(a)],[]),
                _=>new($"إذا f(x)=x³+Ax+{b} وf⁻¹({c*c*c+a*c+b})={c}، أوجد A.",[Iq(a)],[])
            };
        }
        if(f==InvCompose)
        {
            string fr=$"{a}x+{b}",gr=$"{c}x−{d}";
            if(p.M==4)return new($"إذا f(x)={fr} وg(x)={gr}، أوجد f⁻¹(x)g⁻¹(x)=Ax²+Bx+C. أدخل A,B,C.",[Iq(1,a*c),Iq(d-b,a*c),Iq(-b*d,a*c)],[]);
            bool reverse=p.M is 1 or 2;
            string expression=p.M switch{0=>"(f∘g)⁻¹",1=>"(g∘f)⁻¹",2=>"f⁻¹∘g⁻¹",_=>"g⁻¹∘f⁻¹"};
            long intercept=reverse?c*b-d:b-a*d;
            return new($"إذا f(x)={fr} وg(x)={gr}، أوجد {expression} في الصورة mx+n. أدخل m,n.",[Iq(1,a*c),Iq(-intercept,a*c)],[]);
        }
        if(f==InvPiece)
        {
            // At x=c the left branch ends at b; the right begins at b+gap.
            long gap=p.M==0?d:-d;
            string rule=$"{a}(x−{c})+{b} إذا x≤{c}؛ {e}(x−{c})+({b+gap}) إذا x>{c}";
            if(p.M==1)return new($"الدالة f(x)={rule}. هل معكوسها دالة؟ أدخل 1 لنعم أو 0 للا؛ مجال العلاقة العكسية؛ مداها.",[Iq(0)],[all,all]);
            return new($"الدالة f(x)={rule}. اكتب معاملي المعكوس mx+n للفرع الأول ثم الثاني (m1,n1,m2,n2)؛ ثم مجال المعكوس؛ ثم مداه.",
                [Iq(1,a),Iq(a*c-b,a),Iq(1,e),Iq(e*c-b-gap,e)],[$"(-∞,{b}]∪({b+gap},∞)",all]);
        }
        if(p.M==0)
            return new($"X(t)={a}t+{b}، Y(t)={c}t−{d}. عند t={e} أدخل إحداثيي النقطة في المعكوس بعد تبديل X,Y.",[Iq(c*e-d),Iq(a*e+b)],[]);
        if(p.M==1)
            return new($"X(t)={a}t+{b}، Y(t)=(t−{c})²+{d}. اختر الفرع t≥{c}. أدخل حد مجال المعكوس السفلي؛ ثم حد مداه السفلي (كلاهما مشمولان).",[Iq(d),Iq(a*c+b)],[]);
        if(p.M==2)
            return new($"X(t)={a}t+{b}، Y(t)=(t−{c})²+{d}. اختر الفرع t≤{c}. أدخل مجال المعكوس ثم مداه (بفاصلة منقوطة).",[],[InvHalf(d,true),InvHalf(a*c+b,false)]);
        if(p.M==3)
            return new($"تتغير t من 0 إلى {a*b} بخطوة {a} ثم بخطوة {Num(a,2)}. أدخل عدد النقاط شاملًا طرفي المجال في كل مرة.",[Iq(b+1),Iq(2*b+1)],[]);
        return new($"X=t−{c}، Y=t³. اكتب إحداثيي نقطة المعكوس عند t=−{a} ثم أدخل 1 إن كان المعكوس دالة أو 0 خلاف ذلك.",[Iq(-a*a*a),Iq(-a-c),Iq(1)],[]);
    }
    private static (int X,int Y)[] InvPoints(P p)
    {
        int[] xs=[-p.A,0,p.B,p.B+p.C],ys=[-p.D,p.E,p.E+p.G,p.G];
        if(p.M is 1 or 3)ys[3]=ys[0];
        if(p.M is 2 or 3)xs[2]=xs[1];
        // Keep distinct pairs and distinct outputs in the nonrepeated modes.
        if(ys[3]==ys[1]&&p.M is 0 or 2)ys[3]=p.E+p.G+1;
        return xs.Zip(ys,(x,y)=>(x,y)).Distinct().ToArray();
    }
    private static string InvPrompt(string f,P p)
    {
        if(f!=InvFinite)return InvData(f,p).Prompt;
        var pts=InvPoints(p);
        return "للعلاقة {"+string.Join("،",pts.Select(z=>$"({z.X},{z.Y})"))+"}، اعكس الأزواج. أدخل الإحداثيات المسطحة للمعكوس x1,y1,x2,y2,...؛ ثم المجال؛ ثم المدى؛ ثم 1 إذا كانت العلاقة العكسية دالة و0 خلاف ذلك. افصل الحقول بفاصلة منقوطة، والأعداد داخلها بفواصل.";
    }
    private static string InvSolve(string f,P p)
    {
        if(f==InvFinite)
        {
            var pts=InvPoints(p);
            return string.Join(",",pts.SelectMany(z=>new[]{z.Y,z.X}))+";"+string.Join(",",pts.Select(z=>z.Y).Distinct().Order())+";"+string.Join(",",pts.Select(z=>z.X).Distinct().Order())+";"+(pts.GroupBy(z=>z.Y).All(z=>z.Select(t=>t.X).Distinct().Count()==1)?"1":"0");
        }
        var q=InvData(f,p);var fields=new List<string>();
        if(q.Numbers.Length>0)fields.Add(string.Join(",",q.Numbers.Select(z=>Num(z.N,z.D))));
        fields.AddRange(q.Sets);return string.Join(";",fields);
    }
    private static bool InvEq(string s,long n,long d=1)=>Rational(s,out long u,out long v)&&v!=0&&(System.Numerics.BigInteger)u*d==(System.Numerics.BigInteger)n*v;
    private static bool InvVerify(string f,P p,string raw)
    {
        var parts=raw.Split(';');
        if(f==InvFinite)
        {
            var pts=InvPoints(p);
            if(parts.Length!=4)return false;
            var slots=parts[0].Split(',');
            if(slots.Length!=2*pts.Length)return false;
            bool reversed=pts.All(z=>Enumerable.Range(0,pts.Length).Count(i=>InvEq(slots[2*i],z.Y)&&InvEq(slots[2*i+1],z.X))==1);
            return reversed&&SetEqual(parts[1],pts.Select(z=>z.Y))&&SetEqual(parts[2],pts.Select(z=>z.X))&&InvEq(parts[3],pts.All(z=>pts.All(t=>t.Y!=z.Y||t.X==z.X))?1:0);
        }
        // Independent source-equation constraints: do not call InvData or InvSolve.
        // Each candidate is checked against the original relation and domain.
        long a=p.A,b=p.B,c=p.C,d=p.D,e=p.E,g=p.G;
        long sign=p.O%2==0?1:-1,k=sign*b,h=p.O>=2?-c:c,scale=sign*a;
        var xs=parts[0].Split(',');
        bool Count(int n,int fields=1)=>xs.Length==n&&parts.Length==fields;
        bool E(int i,long n,long den=1)=>i<xs.Length&&InvEq(xs[i],n,den);
        bool Set(int i,(long,long)[] cuts,Func<System.Numerics.BigInteger,System.Numerics.BigInteger,bool> pred)=>i<parts.Length&&UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(cuts,pred,parts[i]);
        bool All(int i)=>Set(i,[],(n,q)=>true);
        bool Half(int i,long edge,bool right,bool closed=true)=>Set(i,[(edge,1)],(n,q)=>right?(closed?n>=edge*q:n>edge*q):(closed?n<=edge*q:n<edge*q));
        bool Except(int i,long edge)=>Set(i,[(edge,1)],(n,q)=>n!=edge*q);
        // Given candidate coefficient z, check A*z=B by exact rational cross-products.
        bool Linear(int i,long A,long B)=>A!=0&&E(i,B,A);
        if(f==InvAffine)
        {
            long den=p.M==0?1:d;
            return Count(2)&&Linear(0,scale,den)&&Linear(1,scale,-k);
        }
        if(f==InvBranch)
        {
            if(p.M==2)return Count(3)&&E(0,h)&&Linear(1,scale,1)&&Linear(2,scale,-k);
            if(p.M==3)return Count(2,3)&&Linear(0,scale,-1)&&Linear(1,scale,scale*h+k)&&Half(1,k,scale>0)&&Half(2,h,false);
            bool right=p.M==0;
            return Count(4,3)&&E(0,h)&&E(1,right?1:-1)&&Linear(2,scale,1)&&Linear(3,scale,-k)&&Half(1,k,scale>0)&&Half(2,h,right);
        }
        if(f==InvRadical)
        {
            if(p.M==0)
            {
                if(!Count(3,3)||!CoReadCoefficients(parts[0],3,out var cand))return false;
                // At three distinct attainable outputs of the original radical,
                // the candidate quadratic must return the original input.
                for(long u=0;u<=2;u++){var z=CoCandidate(cand,scale*u+k);if(z.N!=(h+u*u)*z.D)return false;}
                return Half(1,k,scale>0)&&Half(2,h,true);
            }
            return Count(2,3)&&E(0,h)&&E(1,sign*a*a)&&Half(1,0,true,false)&&Half(2,h,sign>0,false);
        }
        if(f==InvRational)
        {
            // (y-k)(x-h)=scale. The pole and horizontal asymptote swap.
            return Count(3,3)&&E(0,h)&&E(1,scale)&&E(2,k)&&Except(1,k)&&Except(2,h);
        }
        if(f==InvProfile)
        {
            if(!Count(1,3))return false;
            // Each condition below is derived from the original function's
            // attainable output set and input restrictions.
            return p.M switch
            {
                0 or 4=>E(0,1)&&All(1)&&All(2),
                1=>E(0,0)&&Set(1,[(b,1)],(n,q)=>n==b*q)&&All(2),
                2 or 5=>E(0,0)&&Half(1,b,true)&&All(2),
                3=>E(0,1)&&Half(1,b,false)&&Half(2,c,false),
                6=>E(0,1)&&Except(1,b)&&Except(2,c),
                7 or 11=>E(0,1)&&Half(1,b,true)&&Half(2,c,true),
                8=>E(0,0)&&All(1)&&All(2),
                9=>E(0,0)&&Set(1,[(0,1),(a,1)],(n,q)=>n>=0&&n<=a*q)&&Set(2,[(-a,1),(a,1)],(n,q)=>n*n<=a*a*q*q),
                _=>E(0,1)&&Half(1,0,true,false)&&Half(2,c,true,false)
            };
        }
        if(f==InvPair)
        {
            // For restricted monotone branches the unshifted inverse returns
            // the original x. An added nonzero shift violates that identity;
            // the unrestricted quadratic always loses the sign of x-c.
            bool valid=p.M!=4&&p.O%2==0;
            return Count(1)&&E(0,valid?1:0);
        }
        if(f==InvContext)
        {
            if(!Count(1))return false;
            return p.M switch
            {
                0=>Linear(0,b,b*c),
                1=>Linear(0,a,b*c),
                2=>Linear(0,e,e*a),
                3=>Linear(0,100+b,(100+b)*100*c),
                4=>Rational(xs[0],out long n,out long den)&&den!=0&&n>=0&&(System.Numerics.BigInteger)n*n==(System.Numerics.BigInteger)a*a*den*den,
                _=>Linear(0,c,(c*c*c+a*c+b)-c*c*c-b)
            };
        }
        if(f==InvCompose)
        {
            if(p.M==4)
            {
                if(!Count(3)||!CoReadCoefficients(parts[0],3,out var cand))return false;
                for(long x=-1;x<=1;x++){var z=CoCandidate(cand,x);if(z.N*a*c!=(System.Numerics.BigInteger)(x-b)*(x+d)*z.D)return false;}
                return true;
            }
            if(!Count(2)||!CoReadCoefficients(parts[0],2,out var line))return false;
            bool reverse=p.M is 1 or 2;
            for(long x=0;x<=1;x++)
            {
                // Evaluate the forward composition first, then the candidate inverse.
                long y=reverse?c*(a*x+b)-d:a*(c*x-d)+b;
                var z=CoCandidate(line,y);if(z.N!=x*z.D)return false;
            }
            return true;
        }
        if(f==InvPiece)
        {
            if(p.M==1)return Count(1,3)&&E(0,0)&&All(1)&&All(2);
            return Count(4,3)&&Linear(0,a,1)&&Linear(1,a,a*c-b)&&Linear(2,e,1)&&Linear(3,e,e*c-b-d)&&
                Set(1,[(b,1),(b+d,1)],(n,q)=>n<=b*q||n>(b+d)*q)&&All(2);
        }
        return p.M switch
        {
            0=>Count(2)&&E(0,c*e-d)&&E(1,a*e+b),
            1=>Count(2)&&E(0,d)&&E(1,a*c+b),
            2=>parts.Length==2&&Half(0,d,true)&&Half(1,a*c+b,false),
            3=>Count(2)&&E(0,b+1)&&E(1,2*b+1),
            _=>Count(3)&&E(0,-a*a*a)&&E(1,-a-c)&&E(2,1)
        };
    }

    private static int Modes(string f)=>f switch {IgLinear=>6,IgAbs=>6,IgRegions=>5,IgPiece=>4,IgContext=>4,InvFinite=>4,InvProfile=>12,InvAffine=>2,InvBranch=>4,InvRadical=>2,InvRational=>2,InvPair=>5,InvContext=>6,InvCompose=>5,InvPiece=>2,InvParam=>5,OpRange=>8,OpQuotient=>6,OpCoeff=>3,OpDomain=>8,CoCoeff=>4,CoEval=>8,CoDomain=>8,CoFinite=>2,CoContext=>5,CoRecover=>7,CoRange=>6,TrParent=>8,TrPoint=>3,TrRecover=>5,TrAbsolute=>3,TrContext=>1,TrFloor=>3,TrDescribe=>3,TrProfile=>10,TrLab=>3,GAGraphValue=>8,GAGraphDomainRange=>8,GAGraphZeros=>11,GARelationSymmetry=>6,GAFunctionParity=>6,GAGraphContext=>5,GAFiniteGraphRead=>1,GANearAsymptote=>1,GASymmetryPoints=>3,GAParityReasoning=>5,GAParityComposition=>5,SpecialPiece=>6,SpecialRule=>4,SpecialFloor=>4,SpecialAbs=>4,SpecialAbsRule=>2,SpecialAbsFloor=>2,SpecialStep=>6,SpecialRelation=>2,LinePoint=>3,LineTwo=>3,LineRelated=>2,LineContext=>7,LineCrossing=>2,DirectVariation=>2,SlopePoints=>6,RateTable=>3,RateCompare=>3,SlopeEquation=>4,MissingCoordinate=>3,QuadraticRate=>2,RateGeometry=>2,LinearClass=>6,StandardForm=>4,Intercepts=>4,LinearContext=>9,LinearProperties=>3,LinearZero=>3,Relation=>8,Equation=>22,Evaluation=>9,Substitute=>3,Domain=>12,Piecewise=>5,Interval=>4,Discrete=>5,Difference=>6,Context=>12,Truth=>9,GeometryModel=>3,RationalSub=>5,RadicalSub=>4,RationalDiff=>9,RadicalDiff=>3,SymbolicDiff=>6,GraphTruth=>8,ContextDomain=>4,_=>0};
    internal static bool Supports(string? f)=>f is not null&&Modes(f)>0;
    private static bool Read(string f,IReadOnlyDictionary<string,int>? p,out P v)
    {
        v=default;
        if(!Supports(f)||p is null||p.Count!=8||!p.TryGetValue("mode",out int m)||!p.TryGetValue("a",out int a)
            ||!p.TryGetValue("b",out int b)||!p.TryGetValue("c",out int c)||!p.TryGetValue("d",out int d)
            ||!p.TryGetValue("e",out int e)||!p.TryGetValue("g",out int g)||!p.TryGetValue("op",out int o))return false;
        if(m<0||m>=Modes(f)||o<0||o>3||new[]{a,b,c,d,e,g}.Any(n=>n<2||n>9))return false;
        v=new(m,a,b,c,d,e,g,o);return true;
    }
    private static string Num(long n,long d=1)=>Frac(n,d);
    private static string Vec(params long[] xs)=>string.Join(",",xs);
    private static bool Eq(string raw,long n,long d=1)=>Rational(raw,out long a,out long b)&&a*d==n*b;
    private static bool Vector(string raw,params long[] expected)
    {
        var xs=raw.Split(',');return xs.Length==expected.Length&&xs.Select((s,i)=>Eq(s,expected[i])).All(x=>x);
    }
    private static bool SetEqual(string raw,IEnumerable<int> expected,int scale=1)
    {
        raw=raw.Trim('{','}');var xs=raw.Split(',');
        var e=expected.Distinct().ToArray();
        return xs.Length==e.Length&&e.All(n=>xs.Count(x=>Eq(x,n,scale))==1);
    }
    private static ((int X,int Y)[] Points,int[] B) RelationData(P p)
    {
        var xs=new[]{-p.A,0,p.B,p.B+p.C};var ys=new[]{-p.D,p.E,p.E+p.G,p.G};
        if(p.M==1||p.M==4||p.M==7)xs[3]=xs[1];
        if(p.M==2||p.M==5)ys[3]=ys[1];
        var b=ys.Distinct().ToList();if(p.M is 3 or 4 or 5)b.Add(p.E+p.G+1);
        return (xs.Zip(ys,(x,y)=>(x,y)).ToArray(),b.ToArray());
    }
    private static (int[] D,int[] R,int F,int I,int S) RelationResult(P p)
    {
        var(points,b)=RelationData(p);var d=points.Select(x=>x.X).Distinct().Order().ToArray();
        var r=points.Select(x=>x.Y).Distinct().Order().ToArray();
        bool f=points.GroupBy(x=>x.X).All(g=>g.Select(x=>x.Y).Distinct().Count()==1);
        return (d,r,f?1:0,f&&d.Length==r.Length?1:0,f&&r.ToHashSet().SetEquals(b)?1:0);
    }
    private static (string Text,string D,string R,int F,int I,int S) EquationData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;string all="ℝ",positive="[0,∞)";
        return m switch
        {
            0=>($"y={a}x+{b}",all,all,1,1,1),
            1=>($"y={a}x²−{b}",all,$"[-{b},∞)",1,0,0),
            2=>($"y=−{a}x²+{b}",all,$"(-∞,{b}]",1,0,0),
            3=>($"x={a}",$"[{a},{a}]",all,0,0,0),
            4=>($"y={a}x³−{b}",all,all,1,1,1),
            5=>($"x=y²−{a}",$"[-{a},∞)",all,0,0,0),
            6=>($"x²+y²={a*a}",$"[-{a},{a}]",$"[-{a},{a}]",0,0,0),
            7=>($"y={a}/x","(-∞,0)∪(0,∞)","(-∞,0)∪(0,∞)",1,1,0),
            8=>($"√({a*a}y)=x",positive,positive,1,1,0),
            9=>($"y=|x|−{b}",all,$"[-{b},∞)",1,0,0),
            10=>($"x=y³+{a}",all,all,1,1,1),
            11=>($"x=−y²", "(-∞,0]",all,0,0,0),
            12=>($"x=|y|",positive,all,0,0,0),
            13=>($"y²={a}(x+{b})",$"[-{b},∞)",all,0,0,0),
            14=>($"y=x³−{3*a*a}x",all,all,1,0,1),
            15=>($"x/y=y−{2*a}، y≠0",$"[-{a*a},∞)","(-∞,0)∪(0,∞)",0,0,0),
            _=>($"y=x^{m-15}",all,(m-15)%2==0?positive:all,1,(m-15)%2, (m-15)%2)
        };
    }
    private static (string Rule,string Input,long N,long D) EvalData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;long n=o%2==0?-d:d,q=o>=2?e:1;
        return m switch
        {
            0=>($"{a}x−{b}",Num(n,q),a*n-b*q,q),
            1=>($"{a}x²−{b}x+{c}",Num(n,q),a*n*n-b*n*q+c*q*q,q*q),
            2=>($"−{a}x³+{b}",Num(n,q),-a*n*n*n+b*q*q*q,q*q*q),
            3=>($"({a}x+{b})/(x−{c})²",Num(c+d),(long)a*(c+d)+b,d*d),
            4=>($"({a}x+{b})/((x+{c})(x+{d}))",Num(e),a*e+b,(e+c)*(e+d)),
            5=>o%2==0?($"{a}+√(x²−{b*b})",Num(b),a,1):($"{a}+√(x²−{9*b*b})",Num(-5*b),a+4*b,1),
            6=>($"{a}√({b*b}x²)",Num(n,q),a*b*Math.Abs(n),q),
            7=>($"{a}−{b}/({c}x+{d})",Num(e),a*(c*e+d)-b,c*e+d),
            _=>($"{a}x³/((x+{c})(x−{d}))",Num(d+e),(long)a*(d+e)*(d+e)*(d+e),(d+e+c)*e)
        };
    }
    private static (string Rule,string Input,long[] Coeff) SubData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;int k=o%2==0?d:-d,t=m==0?0:e;
        return ($"{a}x²−{b}x+{c}",$"{k}z+{t}",new long[]{a*k*k,2*a*k*t-b*k,a*t*t-b*t+c});
    }
    private static (string Expression,string Set) DomainData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;int s=a+b;
        return m switch
        {
            0=>($"(x+{c})/(x(x−{a}))",$"(-∞,0)∪(0,{a})∪({a},∞)"),
            1=>($"({c}x+1)/((x+{a})(x+{s}))",$"(-∞,-{s})∪(-{s},-{a})∪(-{a},∞)"),
            2=>($"√(x−{a})",$"[{a},∞)"),
            3=>($"√({a*a}−x²)",$"[-{a},{a}]"),
            4=>($"√(x²−{a*a})",$"(-∞,-{a}]∪[{a},∞)"),
            5=>($"1/√(x²−{a*a})",$"(-∞,-{a})∪({a},∞)"),
            6=>($"{b}x/√({c}x+{a*c})",$"(-{a},∞)"),
            7=>($"{a}/x+{b}/(x+{c})",$"(-∞,-{c})∪(-{c},0)∪(0,∞)"),
            8=>($"√(x²+{a})","ℝ"),
            9=>($"1/((x+{a})(x+{s})(x−{c}))",$"(-∞,-{s})∪(-{s},-{a})∪(-{a},{c})∪({c},∞)"),
            10=>($"{b}/(x+{a})+{d}/(x−{c})",$"(-∞,-{a})∪(-{a},{c})∪({c},∞)"),
            _=>($"{b}/(x²−{a*a})",$"(-∞,-{a})∪(-{a},{a})∪({a},∞)")
        };
    }
    private static (string Rule,int X,long N,long D) PieceData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;int left=a,right=a+b,x=o==0?left-1:o==1?left:o==2?right:right+1;
        if(m==0)return ($"{c}x+{d} إذا x<{left}؛ −x² إذا {left}≤x≤{right}؛ {e}x−{g} إذا x>{right}",x,x<left?c*x+d:x<=right?-x*x:e*x-g,1);
        if(m==1)return ($"{c}x إذا 0≤x≤{left}؛ {c*left} إذا {left}<x<{right}؛ {c*left}+{d}(x−{right}) إذا x≥{right}",x,x<=left?c*x:x<right?c*left:c*left+d*(x-right),1);
        if(m==2)return ($"{c}x/10 إذا 0≤x≤{left}؛ ({c*left}+{d}(x−{left}))/10 إذا {left}<x≤{right}؛ ({c*left+d*b}+{e}(x−{right}))/10 إذا x>{right}",x,x<=left?c*x:x<=right?c*left+d*(x-left):c*left+d*b+e*(x-right),10);
        if(m==3)return ($"{c} إذا x<{left}؛ {d}−x² إذا {left}≤x<{right}؛ {g} إذا x≥{right}",x,x<left?c:x<right?d-x*x:g,1);
        x=o==0?-1:o==1?left:o==2?right:right+1;
        return ($"{c} إذا x<{left}؛ x²+{d} إذا {left}≤x≤{right}؛ {e}/x+{g} إذا x>{right}",x,x<left?c:x<=right?x*x+d:e+g*x,x<=right?1:x);
    }
    private static (string Rule,string Set) IntervalData(P p)
    {
        string a=p.O%2==0?"<":"≤",b=p.O>=2?"≤":"<";string l=a=="≤"?"[":"(",r=b=="≤"?"]":")";
        return p.M switch
        {
            0=>($"−{p.A}{a}x{b}{p.B}",$"{l}-{p.A},{p.B}{r}"),
            1=>($"x{a}{p.B}",$"(-∞,{p.B}{(a=="≤"?"]":")")}"),
            2=>($"−{p.A}{a}x",$"{l}-{p.A},∞)"),
            _=>($"x{a}−{p.A} أو {p.B}{b}x",$"(-∞,-{p.A}{(a=="≤"?"]":")")}∪{(b=="≤"?"[":"(")}{p.B},∞)")
        };
    }
    private static (string Prompt,long[] Coeff) DiscreteData(P p)=>p.M switch
    {
        0=>($"المجموعة {{−{p.A}, {1-p.A}, {2-p.A}, …}}؛ اكتب أصغر عنصر وخطوة الزيادة لمجموعة x=u+kn، n∈ℤ وn≥0.",new long[]{-p.A,1}),
        1=>($"كل مضاعفات {p.A} الصحيحة؛ اكتب k في x=kn، n∈ℤ.",new long[]{p.A}),
        2=>($"متتالية السنوات تبدأ {2000+p.A} وتتكرر كل {p.B} سنوات؛ اكتب u,k في x=u+kn، n∈ℤ وn≥0.",new long[]{2000+p.A,p.B}),
        3=>($"المجموعة {{−1/{p.A},0,1/{p.A},2/{p.A},…}}. اكتب k في x=n/k، n∈ℤ، n≥−1.",new long[]{p.A}),
        _=>($"جميع المضاعفات الصحيحة لـ {p.A}π؛ اكتب k في x=knπ، n∈ℤ.",new long[]{p.A})
    };
    private static long Pow(long x,int n){long r=1;while(n-->0)r*=x;return r;}
    private static long Binomial(int n,int k){long r=1;for(int i=1;i<=k;i++)r=r*(n-i+1)/i;return r;}
    private static (string Rule,int Degree,long[] Coeff) DiffData(P p)
    {
        int n=p.M==0?0:p.M==1?1:p.M==2?2:p.M==3?3:p.M==4?5:2;
        long a=p.O%2==0?p.A:-p.A;
        if(n==0)return ($"{a}",0,new long[]{0});
        if(p.M==5)return ($"{a}x²+{p.B}x−{p.C}",2,new long[]{2*a,a,p.B});
        return ($"{a}x^{n}+{p.C}",n,Enumerable.Range(1,n).Select(k=>a*Binomial(n,k)).ToArray());
    }
    private static (string Prompt,long N,long D) ContextData(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;
        return m switch
        {
            0=>($"نموذج تسجيل P(t)={a*10}+{b}t. أوجد P({c}).",a*10+b*c,1),
            1=>($"مستطيل طوله {a*c} cm ونسبة الطول إلى الارتفاع {a}. أوجد المساحة بالسنتيمتر المربع.",a*c*c,1),
            2=>($"لدائرة محيطها {2*a}، أوجد معامل 1/π في مساحتها.",a*a,1),
            3=>($"قيمة آلة v(t)={a*b*100}−{b*100}t؛ ما أكبر زمن غير سالب يعطي قيمة غير سالبة؟",a,1),
            4=>($"G(1)={a}،G(2)={b}،G(3)={c}،G(n+1)=(G(n−2)G(n−1)+{d})/G(n). أوجد G(4).",a*b+d,c),
            5=>($"مسافة مرحلة أولى {a*b} km بسرعة {b}، وثانية {c*d} km بسرعة {d}، وثالثة {e*g} km بسرعة {g}. أوجد الزمن الكلي بالساعات.",a+c+e,1),
            6=>($"نموذج قياس f(t)={a}t²+{b}t+{c}. قيمة الرصد عند t={d} هي {a*d*d+b*d+c+e}. أوجد الخطأ المطلق.",e,1),
            7=>($"مظروف طوله L بين {a} و{a+b} cm ونسبة L/h={c}. أوجد المساحة القصوى بدقة.",(a+b)*(a+b),c),
            8=>($"لدائرة محيطها {Num(a,b)}، أوجد معامل 1/π في مساحتها.",a*a,4*b*b),
            9=>RecursiveData(p),
            10=>($"نموذج f(t)={a}t+{b}. الرصد عند t={c} هو {a*c+b+d+(o%2==1?g:0)}، وعند t={c+e} هو {a*(c+e)+b+d+(o%2==0?g:0)}. في أي الرصدين يكون النموذج أدق؟ أدخل 1 للأول و2 للثاني.",o%2==0?1:2,1),
            _=>($"دائرة محيطها {Num(a,b)}. اكتب معامل 1/π في مساحتها بدقة.",a*a,4*b*b)
        };
    }
    private static (string Prompt,long N,long D) RecursiveData(P p)
    {
        // Original recurrence with positive rational values; f4, f5, f6.
        long n4=p.A*p.B+p.D,d4=p.C;
        long n5=(p.B*p.C+p.D)*d4,d5=n4;
        long n6=(p.C*n4+p.D*d4)*d5,d6=d4*n5;
        return ($"G(1)={p.A}،G(2)={p.B}،G(3)={p.C}،G(n+1)=(G(n−2)G(n−1)+{p.D})/G(n). أوجد G(6) بدقة.",n6,d6);
    }
    private static string TruthPrompt(P p)=>p.M switch
    {
        0=>"إذا كان لكل مدخل مخرج وحيد فإن العلاقة دالة. صح أم خطأ؟",
        1=>$"الدالة التي تربط {p.A} مدخلات بمخرج واحد لا يمكن أن تكون دالة. صح أم خطأ؟",
        2=>"كل دالة يجب أن تكون شاملة مجموعتها المستهدفة. صح أم خطأ؟",
        3=>"إذا قطع خط رأسي الرسم في نقطتين مختلفتين فالعلاقة ليست دالة في x. صح أم خطأ؟",
        4=>$"عدد الكتب المستعارة في كل يوم خلال {p.A} أيام بيانات منفصلة. صح أم خطأ؟",
        5=>"المسافة بدلالة الزمن في نموذج حركة متصلة لا تقبل سوى قيم الزمن الصحيحة. صح أم خطأ؟",
        6=>"رقم طالب فريد ودرجته في اختبار واحد محدد: الدرجة دالة في الرقم. صح أم خطأ؟",
        7=>"السنة وحدها تحدد يوم الأسبوع تحديدًا وحيدًا. صح أم خطأ؟",
        _=>"كل دالة شاملة لمجموعتها المستهدفة تكون واحدًا لواحد. صح أم خطأ؟"
    };
    private static bool TruthValue(P p)=>p.M is 0 or 3 or 4 or 6;
    // Structured exact symbolic outputs preserve the complete algebraic form:
    // coefficients plus excluded values where needed. Free justification is
    // teacher-reviewed, not graded by a coefficient-only proxy.
    private static (string Prompt,long[] Coeff,string? Domain) RationalSubData(P p)
    {
        int a=p.A,b=p.B,c=p.C,k=p.O%2==0?p.D:-p.D,t=p.E;
        int s=k==0?1:k;
        if(p.M==0)return ($"f(x)=({a}x+{b})/(x−{c})²؛ عوّض x={k}z+{t}. أدخل معاملات البسط Az+B ثم المقام (Cz+D)² بصيغة A,B,C,D؛ ثم ; ثم مجال z بالفترات.",new long[]{a*k,a*t+b,k,t-c},Exclude(c-t,k));
        if(p.M==1)return ($"f(x)=({a}x+{b})/((x+{c})(x+{p.G}))؛ عوّض x={k}z+{t}. أدخل A,B للبسط، وC,D,E للمقام Cz²+Dz+E دون اختزال؛ ثم ; ثم المجال.",new long[]{a*k,a*t+b,k*k,k*(2*t+c+p.G),(t+c)*(t+p.G)},Exclude2(-c-t,-p.G-t,k));
        if(p.M==2)return ($"f(x)={a}x³/((x+{c})(x−{p.G}))؛ عوّض x={k}z+{t}. أدخل معاملات البسط A,B,C,D من التكعيبي إلى الثابت، ثم معاملات المقام E,F,G من التربيعي إلى الثابت دون اختزال؛ ثم ; ثم المجال.",new long[]{a*k*k*k,3*a*k*k*t,3*a*k*t*t,a*t*t*t,k*k,k*(2*t+c-p.G),(t+c)*(t-p.G)},Exclude2(-c-t,p.G-t,k));
        if(p.M==3)return ($"f(x)={a}−{b}/({c}x+{p.G})؛ عوّض x={k}z+{t}. اكتب معاملات f(kz+t)=A−B/(Cz+D) دون اختزال A,B,C,D؛ ثم ; ثم المجال.",new long[]{a,b,c*k,c*t+p.G},Exclude(-c*t-p.G,c*k));
        return ($"f(x)=−{a}+({b}x+{c})/x؛ عوّض x={k}z+{t}. بسّط إلى A+B/(Cz+D) وأدخل A,B,C,D دون تغيير المقام؛ ثم ; ثم المجال.",new long[]{b-a,c,k,t},Exclude(-t,k));
    }
    private static string Exclude(long n,long d)=>$"(-∞,{Num(n,d)})∪({Num(n,d)},∞)";
    private static string Exclude2(long n,long m,long d)
    {
        if(n==m)return Exclude(n,d);
        if((n<m)==(d<0))(n,m)=(m,n);
        return $"(-∞,{Num(n,d)})∪({Num(n,d)},{Num(m,d)})∪({Num(m,d)},∞)";
    }
    private static (string Prompt,long[] Coeff,string? Domain) RadicalSubData(P p)
    {
        int a=p.A,b=p.B,k=p.O%2==0?p.D:-p.D,t=p.E;
        if(p.M==0)
        {
            long l=-b-t,r=b-t;if(k<0)(l,r)=(r,l);
            return ($"f(x)={a}+√(x²−{b*b})؛ عوّض x={k}z+{t}. أدخل معاملات f(kz+t)=A+√(Bz²+Cz+D): A,B,C,D؛ ثم ; ثم المجال.",new long[]{a,k*k,2*k*t,t*t-b*b},$"(-∞,{Num(l,k)}]∪[{Num(r,k)},∞)");
        }
        if(p.M==1)return ($"f(x)={a}√({b*b}x²)؛ عوّض x={k}z+{t}. اكتب معاملات A|Bz+C| حيث B=k,C=t: A,B,C.",new long[]{a*b,k,t},null);
        if(p.M==2)return ($"f(x)={a}√(2x²)؛ أوجد f(−{k*k}) في الصورة A√2. أدخل A.",new long[]{a*k*k},null);
        return ($"f(x)={a}√(2x²)؛ عوّض x={k}z+{t}. اكتب الناتج في الصورة A√2|Bz+C| بمعاملات A,B,C مع إبقاء التعبير داخل القيمة المطلقة كما في المدخل.",new long[]{a,k,t},null);
    }
    private static (string Prompt,long[] Coeff,string? Domain) ExtraSymbolic(string f,P p)
    {
        int a=p.A,b=p.B,c=p.C,d=p.D;
        if(f==RationalSub)return RationalSubData(p);
        if(f==RadicalSub)return RadicalSubData(p);
        if(f==RationalDiff)
        {
            if(p.M==0)return ($"f(x)={a}/(x+{b}). بسّط حاصل الفرق في الصورة A/((a+B)(a+h+B))؛ أدخل A,B، مع h≠0 وa,a+h≠−{b}.",new long[]{-a,b},null);
            if(p.M==1)return ($"f(x)={a}/({b}−x). بسّط حاصل الفرق في الصورة A/((B−a)(B−a−h))؛ أدخل A,B، مع h≠0 وa,a+h≠{b}.",new long[]{a,b},null);
            if(p.M>=6)
            {
                if(p.M==6)return ($"f(x)=−{a}x/{b}+{c}. بسّط حاصل الفرق في الصورة A/B؛ أدخل A,B مع B={b} دون اختزال.",new long[]{-a,b},null);
                return ($"f(x)=−{a}x/{b}+{c}؛ أوجد f({(p.M==7?"a":"a+h")}) في الصورة A({(p.M==7?"a":"a+h")})/B+C؛ أدخل A,B,C دون اختزال المعامل الكسري.",new long[]{-a,b,c},null);
            }
            bool plus=p.M<=3;bool shifted=p.M%2==1;
            return ($"f(x)={a}/({(plus?$"x+{b}":$"{b}−x")}). أوجد f({(shifted?"a+h":"a")}) في الصورة A/({(plus?(shifted?"a+h+B":"a+B"):(shifted?"B−a−h":"B−a"))})؛ أدخل A,B.",new long[]{a,b},null);
        }
        if(f==RadicalDiff)
        {
            if(p.M==0)return ($"f(x)={a}√(x+{b}). بسّط حاصل الفرق في الصورة A/(√(a+h+B)+√(a+B))؛ أدخل A,B، مع h≠0 وa,a+h≥−{b}.",new long[]{a,b},null);
            return ($"f(x)={a}√(x+{b})؛ أوجد f({(p.M==1?"a":"a+h")}) في الصورة A√({(p.M==1?"a+B":"a+h+B")})؛ أدخل A,B مع شرط عدم سلبية ما تحت الجذر.",new long[]{a,b},null);
        }
        int n=p.M==0?0:p.M==1?1:p.M==2?2:p.M==3?3:p.M==4?5:2;
        long coefficient=p.O%2==0?a:-a;
        int input=p.G%2==0?0:1;
        string z=input==0?"a":"a+h";
        if(p.M==5)
        {
            return input==0?($"f(x)={coefficient}x²+{b}x+{c}؛ أوجد f(a) بإدخال معاملات a²,a,1.",new long[]{coefficient,b,c},null):
                ($"f(x)={coefficient}x²+{b}x+{c}؛ أوجد f(a+h) بإدخال معاملات a²,ah,h²,a,h,1.",new long[]{coefficient,2*coefficient,coefficient,b,b,c},null);
        }
        if(n==0)return ($"f(x)={coefficient+c}؛ أوجد f({z}).",new long[]{coefficient+c},null);
        return input==0?($"f(x)={coefficient}x^{n}+{c}؛ أوجد f(a) بإدخال معامل a^{n} ثم الثابت.",new long[]{coefficient,c},null):
            ($"f(x)={coefficient}x^{n}+{c}؛ أوجد f(a+h) بإدخال معاملات {string.Join("، ",Enumerable.Range(0,n+1).Select(i=>$"a^{n-i}h^{i}"))} ثم الثابت.",Enumerable.Range(0,n+1).Select(i=>coefficient*Binomial(n,i)).Append((long)c).ToArray(),null);
    }
    private static (string Prompt,string Answer) GraphData(P p)
    {
        int a=p.A,b=p.B;
        return p.M switch
        {
            0=>($"لمنحنى y={a}x²، ما أعداد التقاطعات الممكنة مع خط أفقي؟ اكتب الأعداد بالترتيب التصاعدي.","0,1,2"),
            1=>($"لمنحنى y={a}^x، ما أعداد التقاطعات الممكنة مع خط أفقي؟ اكتب الأعداد بالترتيب التصاعدي.","0,1"),
            2=>($"لمنحنى y=x³−{3*a*a}x، ما أعداد التقاطعات الممكنة مع خط أفقي؟ اكتب الأعداد بالترتيب التصاعدي.","1,2,3"),
            3=>($"لمنحنى y={a}x³، كم تقاطعًا مع كل خط أفقي؟","1"),
            4=>($"الرسم يحوي القطعتين y=−{a} عندما x≤0 وy=x عندما 0≤x≤{b}. هل الرسم دالة؟ أجب 1 أو 0.","0"),
            5=>($"الرسم y=1/(x²−{a*a}) على مجاله المسموح. هل هو دالة؟ أجب 1 أو 0.","1"),
            6=>($"الرسم منطقة مظللة كاملة تحقق y≤{a}x−{b}. هل يمثل y دالة في x؟ أجب 1 أو 0.","0"),
            _=>($"رسم فرعين y=1+√(−x−{a}) حين x≤−{a}، وy=1+√(x−{a}) حين x≥{a}. هل يمثل دالة؟ أجب 1 أو 0.","1")
        };
    }
    private static (string Prompt,string Set) ContextDomainData(P p)=>p.M switch
    {
        0=>($"قيمة آلة v(t)={p.A*p.B*100}−{p.B*100}t، t زمن مستمر غير سالب. أوجد مجال t الذي يعطي قيمة غير سالبة.",$"[0,{p.A}]"),
        1=>($"T(l)=2π√(l/{p.A}) لبندول طولُه موجب. أوجد المجال الفيزيائي.", "(0,∞)"),
        2=>($"نموذج مسافة يتألف من مراحل أزمنتها {p.A} و{p.B} و{p.C} ساعات. أوجد مجال الزمن الكلي شاملًا الحدين.",$"[0,{p.A+p.B+p.C}]"),
        _=>($"نموذج معرفة f(t) على السنوات من {2000+p.A} إلى {2000+p.A+p.B} باستعمال زمن مستمر. أوجد المجال شاملًا الحدين.",$"[{2000+p.A},{2000+p.A+p.B}]")
    };
    private static (string Prompt,long N,long D,string Domain) GeometryData(P p)
    {
        int l=p.A*p.B,h=l+p.C*p.B;
        return p.M switch
        {
            0=>($"لمظروف مستطيل نسبة L/h={p.B} وطول L بين {l} و{h} شاملًا. اكتب معامل k في A(L)=kL² ثم ; ثم مجال L.",1,p.B,$"[{l},{h}]"),
            1=>($"لمظروف مستطيل نسبة L/h={p.B} وطول L بين {l} و{h} شاملًا. اكتب معامل k في A(h)=kh² ثم ; ثم مجال h.",p.B,1,$"[{p.A},{p.A+p.C}]"),
            _=>("لدائرة محيطها C، اكتب معامل k في A(C)=kC²/π ثم ; ثم المجال الفيزيائي للمحيط.",1,4,"(0,∞)")
        };
    }

    private static (string Text,bool Linear) LinearClassData(P p)=>p.M switch
    {
        0=>($"f(x)={p.A}x/{p.B}+{p.C}",true),
        1=>($"f(x)={p.A}x²−{p.B}",false),
        2=>($"f(x)={p.A}/(x+{p.B})",false),
        3=>($"f(x)=√(x+{p.A})",false),
        4=>($"g(x,y)={p.A}xy+{p.B}",false),
        _=>($"f(x)={p.C}",true)
    };
    private static (string Text,long A,long B,long C) LinearStandard(P p)
    {
        long a=p.A,b=p.O%2==0?-p.B:p.B,c=p.C*(p.O>=2?-1:1);
        return p.M switch
        {
            0=>($"{b}y={-a}x+({c})",a,b,c),
            1=>($"x/{p.A}+y/{p.B}={c}/{p.D}",p.B*p.D,p.A*p.D,c*p.A*p.B),
            2=>($"{a*p.D}x+({b*p.D})y+({-c*p.D})=0",a*p.D,b*p.D,c*p.D),
            _=>($"({Num(a,10)})x+({Num(b,10)})y={Num(c,10)}",a,b,c)
        };
    }
    private static long Common(long a,long b){a=Math.Abs(a);b=Math.Abs(b);while(b!=0){long r=a%b;a=b;b=r;}return a;}
    private static long[] StandardTriple(P p)
    {
        var z=LinearStandard(p);long g=Common(Common(z.A,z.B),z.C),s=z.A<0?-1:1;
        return new[]{s*z.A/g,s*z.B/g,s*z.C/g};
    }
    private static (long A,long B,long C) LinearInterceptData(P p)=>p.M switch
    {
        0=>(p.A,-p.B,p.C*p.A),
        1=>(p.A,p.B,0),
        2=>(0,p.B,p.C),
        _=>(p.A,0,p.C)
    };
    private static string InterceptAnswer(P p)
    {
        var(a,b,c)=LinearInterceptData(p);
        return $"{(a==0?"لايوجد":Num(c,a))};{(b==0?"لايوجد":Num(c,b))}";
    }
    private static (string Prompt,long[] Values,long Den) LinearContextData(P p)
    {
        int a=p.A,b=p.B,c=p.C,d=p.D,e=p.E,g=p.G;
        return p.M switch
        {
            0=>($"نموذج f(t)=({a}/10)t+{b}. أوجد f({c}) بدقة.",new long[]{a*c+10*b},10),
            1=>($"الطول الابتدائي {b} cm، ويزداد وفق L(t)={a}t+{b}. كم مثلًا يبلغ L({c}) من L(0)؟",new long[]{a*c+b},b),
            2=>($"f(t)=({a}/10)t+{b}. متى يصبح f(t)={Num(a*c+10*b,10)}؟",new long[]{c},1),
            3=>($"القطار A يقطع {a}t مترًا والقطار B يقطع {a+b}t مترًا في t ثانية. اكتب 1 إذا A أسرع أو 2 إذا B أسرع أو 0 إذا متساويان.",new long[]{2},1),
            4=>($"عمولة {a} درهم لكل اشتراك x و{b}/2 درهم لكل اشتراك y، وهدف {c*d} درهم. اكتب A,B,C الصحيحة الأولية في Ax+By=C.",new long[]{2*a,b,2*c*d},1),
            5=>($"عمولة {a} درهم لكل اشتراك x و{b}/2 درهم لكل y. احسب العمولة عند x={c} وy={d}.",new long[]{2*a*c+b*d},2),
            6=>($"رسما دخول ووقوف {a} و{b}، والطعام x، وسعر اللعبة {c}. في C=A+Bx+Dy أدخل A,B,D.",new long[]{a+b,1,c},1),
            7=>($"رسما دخول ووقوف {a} و{b}، وطعام {c} درهم، و{d} ألعاب سعر كل منها {e}. احسب التكلفة.",new long[]{a+b+c+d*e},1),
            _=>($"بدأ مشروع بإنفاق {a} درهم ويبيع الوحدة بـ{b} دراهم. في R(x)=Mx+K أدخل M,K لصافي العائد.",new long[]{b,-a},1)
        };
    }
    private static long[] ContextValues(P p)
    {
        var v=LinearContextData(p).Values;
        if(p.M!=4)return v;
        long g=Common(Common(v[0],v[1]),v[2]);return v.Select(x=>x/g).ToArray();
    }
    private static (string Prompt,string Answer) PropertyData(P p)=>p.M switch
    {
        0=>($"f(x)={p.A}x−{p.B} على ℝ ومجموعة مستهدفة ℝ. هل هي واحد لواحد وشاملة؟ اكتب نعم أو لا.", "نعم"),
        1=>($"f(x)={p.C} على ℝ. هل هي واحد لواحد وشاملة ℝ؟ اكتب نعم أو لا.", "لا"),
        _=>($"هل x={p.A} يمثل y دالة في x؟ اكتب نعم أو لا.", "لا")
    };
    private static (string Prompt,long N,long D) ZeroData(P p)
    {
        int a=p.A,b=p.B,c=p.C;
        return p.M switch
        {
            0=>($"أوجد صفر f(x)={a}x−{b}.",b,a),
            1=>($"في f(x)=−{a}x+{b}، أوجد الصفر (المدخل لا المقطع الرأسي).",b,a),
            _=>($"صافي العائد R(x)={a}x−{a*c}. ما عدد الوحدات عند التعادل؟",c,1)
        };
    }


    private static (int X1,int Y1,int X2,int Y2,int Scale) SlopePointData(P p)
    {
        int s=p.M is 1 or 5?10:1,x=-p.A,y=p.B;
        return p.M switch {2=>(x,y,x+p.C,y,s),3=>(x,y,x,y+p.D,s),4=>(x,y,x+p.C,y-p.D,s),_=>(x,y,x+p.C,y+p.D,s)};
    }
    private static (int[] X,int[] Y,int Scale,int I,int J) RateTableData(P p)
    {
        int[] x=Enumerable.Range(0,5).Select(i=>i*p.A).ToArray();
        int scale=p.M==1?10:1;
        int[] y=Enumerable.Range(0,5).Select(i=>p.M==0?p.B+i*p.C:p.M==1?100+p.B-i*p.C:p.B+p.C*(3-Math.Min(i,3))).ToArray();
        return(x,y,scale,p.O%2==0?0:1,p.O>=2?4:3);
    }
    private static (string Prompt,long[] N,long D) RateCompareData(P p)
    {
        if(p.M==2)
        {
            int[] d={p.B,-(p.B+p.C),p.C};int[] y={p.A,p.A+d[0],p.A+d[0]+d[1],p.A+d[0]+d[1]+d[2]};
            return ($"قراءات بفاصل {p.A} ساعات: {string.Join("، ",y)}. أي فترة (1 أو2 أو3) لها أكبر مقدار لمعدل التغير؟",new long[]{2},1);
        }
        int a=p.A,b=p.B,c=p.C,d1=p.M==0?-p.D:p.D;
        return ($"من السنة 1 إلى {a+1} تغيرت الكمية الأولى من {b} إلى {b+d1}، والثانية من {c} إلى {c+p.E}. اكتب المعدلين مفصولين بفاصلة، بوحدة/سنة.",new long[]{d1,p.E},a);
    }
    private static (string Text,long A,long B) SlopeEquationData(P p)
    {
        if(p.M==3)return ($"x={p.A}",1,0);
        var z=LinearStandard(p);return (z.Text,z.A,z.B);
    }
    private static (string Prompt,int X1,int Y1,int X2,int Y2,int N,int D,int Answer) MissingData(P p)
    {
        int x=-p.A,y=p.B,n=p.O%2==0?p.C:-p.C,d=p.D;
        int x2=x+d,y2=y+n;
        if(p.M==0)return ($"الميل {Num(n,d)} بين ({x},{y}) و({x2},r). أوجد r.",x,y,x2,y2,n,d,y2);
        if(p.M==1)return ($"الميل {Num(n,d)} بين ({x},{y}) و(r,{y2}). أوجد r.",x,y,x2,y2,n,d,x2);
        return ($"يمر مستقيم بالنقطتين ({x},{y}) و({x2},{y2}). أوجد y عندما x={x+2*d}.",x,y,x+2*d,y+2*n,n,d,y+2*n);
    }
    private static long Quad(P p,int x)=>(long)p.A*x*x+p.B*x+p.C;
    private static long[] QuadraticRates(P p)
    {
        int start=-p.D,count=p.M==0?1:3;return Enumerable.Range(start,count).Select(x=>Quad(p,x+1)-Quad(p,x)).ToArray();
    }
    private static (string Prompt,long N,long D) RateGeometryData(P p)=>p.M==0?
        ($"لهرم مربع ارتفاع {p.B*p.C} cm وطول ضلع القاعدة {2*p.C} cm. أوجد مقدار ميل الوجه في مقطع رأسي.",p.B*p.C,p.C):
        ($"قياس كائن من {p.B} إلى {p.B+p.A*p.C} خلال {p.A} سنوات؛ قدّر القياس بعد {p.D} سنوات إضافية إذا بقي المعدل ثابتًا.",p.B+(p.A+p.D)*p.C,1);


    // Unit 02 graph analysis. Reuse shared Arabic rational parsing and
    // interval equivalence. Native source graphs and free graphical
    // interpretation remain explicitly teacher-reviewed, not text substitutes.
    private static bool IsGraphAnalysis(string f)=>f is GAGraphValue or GAGraphDomainRange or GAGraphZeros or GARelationSymmetry or GAFunctionParity or GAGraphContext or GAFiniteGraphRead or GANearAsymptote or GASymmetryPoints or GAParityReasoning or GAParityComposition;
    private static bool GAEqual(string raw,string expected)
    {
        if(Rational(expected,out long n,out long d)&&Rational(raw,out long a,out long b))
            return (System.Numerics.BigInteger)a*d==(System.Numerics.BigInteger)n*b;
        string x=Normalize(raw),y=Normalize(expected);
        if(y=="غيرمعرفة")return x is "غيرمعرفة" or "غيرمعرف" or "غيرمحددة";
        if(y=="لايوجد")return x is "لايوجد" or "لاأصفار" or "∅";
        return x==y;
    }
    private static bool GAOrdered(string raw,string expected,char sep=',')
    {
        var a=raw.Split(sep);var b=expected.Split(sep);
        return a.Length==b.Length&&a.Select((x,i)=>GAEqual(x,b[i])).All(x=>x);
    }
    private static bool GASet(string raw,string expected)
    {
        var a=raw.Trim('{','}').Split(',');var b=expected.Trim('{','}').Split(',');
        return a.Length==b.Length&&b.All(v=>a.Count(x=>GAEqual(x,v))==1);
    }
    private static (string Prompt,string Answer) GAValues(P p)
    {
        var(m,a,b,c,d,e,g,o)=p;
        string rule,inputs;string[] values;
        switch(m)
        {
            case 0:
                rule=$"{10*g}−{a}√x";inputs=$"0,{b*b},{c*c}";
                values=[Num(10*g),Num(10*g-a*b),Num(10*g-a*c)];break;
            case 1:
                rule=$"x³−{a}x²+{b}";inputs=$"-{c},0,{d}";
                values=[Num(-c*c*c-a*c*c+b),Num(b),Num(d*d*d-a*d*d+b)];break;
            case 2:
                rule=$"|x|+{a}";inputs=$"-{b},0,{c}";
                values=[Num(b+a),Num(a),Num(c+a)];break;
            case 3:
                rule=$"−{b} إذا x<{a}؛ x+{c} إذا x≥{a}";inputs=$"{a-1},{a},{a+d}";
                values=[Num(-b),Num(a+c),Num(a+d+c)];break;
            case 4:
                rule=$"(x−{a})/x";inputs=$"-{b},1/{c},0";
                values=[Num(b+a,b),Num(1-a*c),"غيرمعرفة"];break;
            case 5:
                rule=$"(x−{a})/x²";inputs=$"-{b},{a},0";
                values=[Num(-b-a,b*b),"0","غيرمعرفة"];break;
            case 6:
                rule=$"قطعة تصل ({-a},0) و(0,{a}) مع استبعاد (0,{a})؛ نقطة منفردة ({b},{c})";
                inputs=$"-{a},0,{b}";values=["0","غيرمعرفة",Num(c)];break;
            default:
                rule=$"√(x+{a})";inputs=$"-{a+1},{1-a},{b*b-a}";
                values=["غيرمعرفة","1",Num(b)];break;
        }
        return ($"للدالة أو الرسم الموصوف: {rule}. أوجد القيم عند المدخلات {inputs} بالترتيب، مفصولة بفواصل. اكتب غير معرفة عند عدم وجود قيمة.",string.Join(",",values));
    }
    private static (string Prompt,string Domain,string Range) GADomains(P p)
    {
        int a=p.A,b=p.B,c=p.C,d=p.D;
        return p.M switch
        {
            0=>($"y={a}+√|x|","ℝ",$"[{a},∞)"),
            1=>($"y=(x²−{a*a})²−{b}","ℝ",$"[-{b},∞)"),
            2=>($"قطعة مستقيمة من (-{a},-{b}) غير مشمولة إلى ({c},{d}) مشمولة",$"(-{a},{c}]",$"(-{b},{d}]"),
            3=>($"f(x)=(x+1)/(x(x−{a})(x+{b}))؛ المطلوب المجال فقط",$"(-∞,-{b})∪(-{b},0)∪(0,{a})∪({a},∞)",""),
            4=>($"جزء y={b} على [-{a},0)، وشعاع y=x+{c} عندما x≥{d}",$"[-{a},0)∪[{d},∞)",$"[{b},{b}]∪[{d+c},∞)"),
            5=>($"شعاع y=x عندما x≤−{a}، وقطعة y=x على [0,{b})",$"(-∞,-{a}]∪[0,{b})",$"(-∞,-{a}]∪[0,{b})"),
            6=>($"قوس y=√({a*a}−x²) على [-{a},{a})",$"[-{a},{a})",$"[0,{a}]"),
            _=>($"شعاع y=−x عندما x>{a}، ونقطة منعزلة (−{b},{c})",$"[-{b},-{b}]∪({a},∞)",$"(-∞,-{a})∪[{c},{c}]")
        };
    }
    private static (string Rule,string Y,string Z) GAZeros(P p)
    {
        int a=p.A,b=p.B,c=p.C;
        return p.M switch
        {
            0=>($"√(x−{a})","لايوجد",Num(a)),
            1=>($"x(x−{a})(x+{b})","0",Vec(-b,0,a)),
            2=>($"∛x","0","0"),
            3=>($"(x−{a})²",Num(a*a),Num(a)),
            4=>($"({a}x−{b})(x+{c})",Num(-b*c),Num(-c)+","+Num(b,a)),
            5=>($"(x+{a})³",Num(a*a*a),Num(-a)),
            6=>($"(x²+{a})/(x+{b})",Num(a,b),"لايوجد"),
            7=>($"√((x+{a})(x−{b}))","لايوجد",Vec(-a,b)),
            8=>($"2√(x+{a*a})−{2*(a+b)}",Num(-2*b),Num((a+b)*(a+b)-a*a)),
            9=>($"({a}x−{b})/x","لايوجد",Num(b,a)),
            _=>($"|x−{a}|−{b}",Num(a-b),Vec(a-b,a+b))
        };
    }
    private static (string Text,int[] Sym) GASymmetry(P p)
    {
        int a=p.A,b=p.B;
        return p.M switch
        {
            0=>($"x²+{a}y²={b*b}",[1,1,1]),
            1=>($"x−y²={a}",[1,0,0]),
            2=>($"xy={a}",[0,0,1]),
            3=>($"y=x³+x²+{a}",[0,0,0]),
            4=>($"y=x⁴−{a}x²+{b}",[0,1,0]),
            _=>($"(y−{a})²+{b}x²={a*a}",[0,1,0])
        };
    }
    private static (string Rule,string Category) GAParity(P p)
    {
        int a=p.A,b=p.B,c=p.C;
        return p.M switch
        {
            0=>($"{a}x⁴+{b}x²+{c}","زوجية"),
            1=>($"{a}x⁵−{b}x³+{c}x","فردية"),
            2=>($"{a}x³+{b}x²+{c}","ليست أيًا منهما"),
            3=>($"√(x+{a})","ليست أيًا منهما"),
            4=>($"{a}/x²","زوجية"),
            _=>("0 على ℝ","كلاهما")
        };
    }
    private static long GAPoly(int mode,P p,long x)=>mode switch
    {
        0=>x*x*x-3*x*x+p.A*x+p.B,
        1=>p.A*x*x+p.B*x+p.C,
        2=>x*x*x*x-p.A*x*x+p.B*x+p.C,
        _=>p.A*x+p.B
    };
    private static (string Prompt,string Answer) GAContext(P p)
    {
        int a=p.A,b=p.B,c=p.C,d=p.D;
        if(p.M==0)return ($"نموذج قياس افتراضي F(t)=t³−3t²+{a}t+{b} على [0,{d+c}]. أوجد F({c}) جبريًا.",Num(GAPoly(0,p,c)));
        if(p.M==1)return ($"نموذج استهلاك W(t)={a}t²+{b}t+{c} على [0,{d+c}]. في أي زمن يبلغ {GAPoly(1,p,d)} وحدة؟",Num(d));
        if(p.M==2)return ($"نموذج رصد P(t)=t⁴−{a}t²+{b}t+{c} على [0,{d+c}]. احسب P(0) ثم P({d}).",Vec(GAPoly(2,p,0),GAPoly(2,p,d)));
        if(p.M==3)return ($"نموذج نسبة P(t)={a}t+{b} على [0,{c+d}]. ما أول زمن يبلغ فيه {a*c+b}؟",Num(c));
        return ($"نموذج قراءة افتراضية C(t)={a*a*a*a}−(t−{a})⁴ على [0,{2*a}]. أوجد أكبر قراءة وزمنها، مفصولين بفاصلة.",Vec((long)a*a*a*a,a));
    }
    private static (int[] X,int[] Y) GAFinite(P p)=>([1,2,4,6,8],[-p.A,p.B,0,p.B+p.C,-p.D]);
    private static (string Prompt,string Answer) GAReflect(P p)
    {
        int x=-p.A,y=p.B,u=p.C,v=-p.D;
        string axis=p.M==0?"y":p.M==1?"x":"الأصل";
        int sx=p.M==1?1:-1,sy=p.M==0?1:-1;
        return ($"أوجد صور النقطتين ({x},{y}) و({u},{v}) بالانعكاس حول {axis}. أدخل x1,y1,x2,y2 بالترتيب.",Vec(sx*x,sy*y,sx*u,sy*v));
    }
    private static string GAReason(P p)=>p.M switch
    {
        0=>"لكل n صحيح، مدى nx² هو جميع القيم غير السالبة.",
        1=>"لكل n صحيح، مدى √(nx) هو جميع القيم غير السالبة.",
        2=>"كل دالة فردية متناظرة حول المستقيم y=−x.",
        3=>"دوران رسم دالة زوجية 180° حول الأصل يعطي دالة زوجية.",
        _=>"يمكن لدالة على مجال متناظر أن تكون زوجية وفردية معًا."
    };
    private static string GAComposition(P p)=>p.M switch
    {
        0=>"a(−x)",1=>"−a(x)",2=>"[a(x)]²",3=>"a(|x|)",_=>"[a(x)]³"
    };
    private static string GAPrompt(string f,P p)
    {
        if(f==GAGraphValue)return GAValues(p).Prompt;
        if(f==GAGraphDomainRange){var z=GADomains(p);return $"حلل العلاقة: {z.Prompt}. اكتب {(p.M==3?"المجال فقط":"المجال ثم المدى مفصولين بفاصلة منقوطة")} بترميز الفترات؛ استعمل [a,a] للنقطة المفردة وℝ لكل الحقيقية.";}
        if(f==GAGraphZeros){var z=GAZeros(p);return $"للدالة f(x)={z.Rule}، أوجد {(p.O==1?"الأصفار فقط":p.O==2?"قيمة المقطع y فقط":"قيمة المقطع y ثم الأصفار مفصولين بفاصلة منقوطة")}. افصل الأصفار بفواصل، واكتب لا يوجد إن لم توجد قيمة.";}
        if(f==GARelationSymmetry){var z=GASymmetry(p);return $"للعلاقة {z.Text}، أدخل ثلاث قيم 1 أو 0 لوجود التناظر حول x ثم y ثم الأصل، مفصولة بفواصل. برر التعويض مع المعلم.";}
        if(f==GAFunctionParity)return $"صنف f(x)={GAParity(p).Rule} على مجالها الطبيعي: زوجية، فردية، ليست أيًا منهما، أو كلاهما. افحص تماثل المجال أولًا.";
        if(f==GAGraphContext)return GAContext(p).Prompt;
        if(f==GAFiniteGraphRead){var(x,y)=GAFinite(p);return $"بيانات منفصلة: {string.Join("، ",x.Zip(y,(u,v)=>$"({u},{v})"))}. اكتب المجال ثم المدى ثم المدخل الذي يعطي صفرًا؛ افصل الحقول بفواصل منقوطة والعناصر بفواصل.";}
        if(f==GANearAsymptote)return $"للدالة f(x)=1/(x−{p.A})، احسب القيم عند x={p.A}-1/10، {p.A}-1/100، {p.A}، {p.A}+1/100، {p.A}+1/10. ثم اكتب اتجاه التباعد من اليسار ومن اليمين باستعمال ±∞. افصل القيم السبع بفواصل واكتب غير معرفة عند نقطة الاستبعاد.";
        if(f==GASymmetryPoints)return GAReflect(p).Prompt;
        if(f==GAParityReasoning)return GAReason(p)+" صح أم خطأ؟ برر مع المعلم.";
        return $"إذا a دالة فردية على مجال متناظر، فما الصفة المضمونة للدالة b(x)={GAComposition(p)}: زوجية أم فردية؟ قد تكون الدالة الصفرية كلاهما.";
    }
    private static string GASolve(string f,P p)
    {
        if(f==GAGraphValue)return GAValues(p).Answer;
        if(f==GAGraphDomainRange){var z=GADomains(p);return p.M==3?z.Domain:z.Domain+";"+z.Range;}
        if(f==GAGraphZeros){var z=GAZeros(p);return p.O==1?z.Z:p.O==2?z.Y:z.Y+";"+z.Z;}
        if(f==GARelationSymmetry)return Vec(GASymmetry(p).Sym.Select(x=>(long)x).ToArray());
        if(f==GAFunctionParity)return GAParity(p).Category;
        if(f==GAGraphContext)return GAContext(p).Answer;
        if(f==GAFiniteGraphRead){var(x,y)=GAFinite(p);return string.Join(",",x)+";"+string.Join(",",y.Distinct().Order())+";4";}
        if(f==GANearAsymptote)return "-10,-100,غيرمعرفة,100,10,-∞,+∞";
        if(f==GASymmetryPoints)return GAReflect(p).Answer;
        if(f==GAParityReasoning)return p.M>=3?"صحيح":"خطأ";
        return p.M is 2 or 3?"زوجية":"فردية";
    }
    private static bool GAVerify(string f,P p,string raw)
    {
        string s=Normalize(raw);var parts=s.Split(';');
        if(f==GAGraphValue)return GAOrdered(s,GAValues(p).Answer);
        if(f==GAGraphDomainRange)
        {
            var z=GADomains(p);
            if(p.M==3)return UaeG11U01L06CompoundInequalities.EquivalentInterval(z.Domain,s);
            return parts.Length==2&&UaeG11U01L06CompoundInequalities.EquivalentInterval(z.Domain,parts[0])&&
                UaeG11U01L06CompoundInequalities.EquivalentInterval(z.Range,parts[1]);
        }
        if(f==GAGraphZeros)
        {
            var z=GAZeros(p);
            return p.O==1?GASet(s,z.Z):p.O==2?GAEqual(s,z.Y):
                parts.Length==2&&GAEqual(parts[0],z.Y)&&GASet(parts[1],z.Z);
        }
        if(f==GARelationSymmetry)
        {
            // Derive all three invariance flags from monomial parity.
            // Global sign multiplication of the implicit polynomial is allowed.
            (int X,int Y)[] powers=p.M switch
            {
                0=>[(2,0),(0,2),(0,0)],
                1=>[(1,0),(0,2),(0,0)],
                2=>[(1,1),(0,0)],
                3=>[(0,1),(3,0),(2,0),(0,0)],
                4=>[(0,1),(4,0),(2,0),(0,0)],
                // (y-a)^2+b*x^2=a^2: constant cancels.
                _=>[(0,2),(0,1),(2,0)]
            };
            long Flag(Func<(int X,int Y),int> parity)=>powers.Select(q=>parity(q)%2).Distinct().Count()==1?1:0;
            return Vector(s,Flag(q=>q.Y),Flag(q=>q.X),Flag(q=>q.X+q.Y));
        }
        if(f==GAFunctionParity)
        {
            // Test exact algebraic parity; asymmetric natural domain fails both.
            string expected=p.M switch {0 or 4=>"زوجية",1=>"فردية",5=>"كلاهما",_=>"ليستأيًامنهما"};
            return s==expected||((p.M is 2 or 3)&&(s is "ليستأيامنهما" or "ليستزوجيةولافردية"));
        }
        if(f==GAGraphContext)return GAOrdered(s,GAContext(p).Answer);
        if(f==GAFiniteGraphRead){var(x,y)=GAFinite(p);return parts.Length==3&&SetEqual(parts[0],x)&&SetEqual(parts[1],y)&&Eq(parts[2],x[Array.IndexOf(y,0)]);}
        if(f==GANearAsymptote)
        {
            var z=s.Split(',');if(z.Length!=7)return false;
            // Each reciprocal is verified from (x-a)*f(x)=1.
            return Eq(z[0],-10)&&Eq(z[1],-100)&&GAEqual(z[2],"غيرمعرفة")&&Eq(z[3],100)&&Eq(z[4],10)&&z[5]=="-∞"&&(z[6]=="+∞"||z[6]=="∞");
        }
        if(f==GASymmetryPoints)return GAOrdered(s,GAReflect(p).Answer);
        if(f==GAParityReasoning)return p.M>=3?s is "صحيح" or "صح":s is "خطأ" or "خطا";
        return p.M is 2 or 3?s=="زوجية":s=="فردية";
    }


    // G11-013: exact companions to graphical transformation activities.
    // Free plotting and explanations remain teacher-reviewed.
    const string TrParent="uae.g11.unified.u02.l07.parent_classify";
    const string TrPoint="uae.g11.unified.u02.l07.point_transform";
    const string TrRecover="uae.g11.unified.u02.l07.recover_parameters";
    const string TrAbsolute="uae.g11.unified.u02.l07.absolute_transform";
    const string TrContext="uae.g11.unified.u02.l07.quadratic_context";
    const string TrFloor="uae.g11.unified.u02.l07.transformed_floor";
    private static bool IsTransform(string f)=>f is TrParent or TrPoint or TrRecover or TrAbsolute or TrContext or TrFloor or TrDescribe or TrProfile or TrLab;
    private static string TrParentRule(P p)=>p.M switch
    {
        0=>$"{-p.A}",1=>$"{p.A}x+({-p.C})",2=>$"{p.A}(x+{p.C})²-{p.D}",
        3=>$"{-p.A}(x-{p.C})³+{p.D}",4=>$"{p.A}√(x+{p.C})-{p.D}",
        5=>$"{p.A}/(x-{p.C})+{p.D}",6=>$"{-p.A}|x+{p.C}|+{p.D}",
        _=>$"{p.A}⌊x-{p.C}⌋+{p.D}"
    };
    private static string TrParentAnswer(P p)=>p.M switch
    {0=>"ثابتة",1=>"خطية",2=>"تربيعية",3=>"تكعيبية",4=>"جذرية",5=>"مقلوب",6=>"قيمةمطلقة",_=>"أكبرعددصحيح"};
    private static (long A,long BN,long BD,long H,long K,long X,long Y) TrPointData(P p)
    {
        long a=p.O%2==0?p.A:-p.A,bn=p.M==2?1:p.M==0?1:p.B,bd=p.M==2?p.B:1;
        if(p.O>=2)bn=-bn;
        return(a,bn,bd,p.C,-p.D,p.E,-p.G);
    }
    private static long TrBasis(int mode,long x)=>mode switch{0=>x*x,1=>Math.Abs(x),2=>x*x*x,3=>(long)Math.Sqrt(x),_=>1/x};
    private static (long A,long H,long K,long X,long Y) TrRecoveryData(P p)
    {
        long a=p.O%2==0?p.A:-p.A,h=-p.C,k=p.D,x=h+(p.M==3?p.B*p.B:p.M==4?1:p.B);
        return(a,h,k,x,a*TrBasis(p.M,x-h)+k);
    }
    private static long TrOriginal(P p,long x)=>p.O%2==0?x*x-p.B*p.B:p.B*x-p.C;
    private static long TrInput(P p)=>p.O>=2?p.E:-p.E;
    private static long TrAbsoluteFirst(P p)=>Math.Abs(TrOriginal(p,TrInput(p)));
    private static long TrAbsoluteSecond(P p)=>TrOriginal(p,Math.Abs(TrInput(p)));
    private static long TrFloorNumerator(P p)=>p.O%2==0?-p.E:p.E;
    private static string TrFloorExpression(P p)=>$"{(p.O>=2?-p.A:p.A)}⌊({(p.M==0?"1":p.M==1?Num(p.B):Num(1,p.B))})(x-{p.C})⌋+({-p.D})";
    private static (long N,long D) TrFloorInput(P p)
    {
        long n=TrFloorNumerator(p);
        return (n,p.G);
    }
    private static (long N,long D) TrFloorArgument(P p)
    {
        var(n,d)=TrFloorInput(p);return ((n-p.C*d)*(p.M==1?p.B:1),d*(p.M==2?p.B:1));
    }

    const string TrDescribe="uae.g11.unified.u02.l07.transform_descriptors";
    const string TrProfile="uae.g11.unified.u02.l07.parent_profile";
    const string TrLab="uae.g11.unified.u02.l07.graph_inequality_comparison";
    private static (long A,long BN,long BD,long C,long K) TrDescriptorData(P p)
    {
        long a=p.O%2==0?p.A:-p.A,bn=p.M==1?p.B:1,bd=p.M==2?p.B:1;
        if(p.O>=2)bn=-bn;
        return(a,bn,bd,p.G%2==0?-p.C:p.C,-p.D);
    }
    private static string TrProfileRule(P p)=>p.M switch
    {0=>Num(-p.A),1=>"x",2=>"x²",3=>"x³",4=>"√x",5=>"1/x",6=>"|x|",7=>"⌊x⌋",8=>"x⁴",_=>"0"};
    private static (string Domain,string Range,string Parity,string Zeros,string Y) TrProfileData(P p)
    {
        const string real="ℝ",nonnegative="[0,∞)",nonzero="(-∞,0)∪(0,∞)",zero="[0,0]";
        return p.M switch
        {
            0=>(real,$"[-{p.A},-{p.A}]","زوجية","∅",Num(-p.A)),
            1 or 3=>(real,real,"فردية",zero,"0"),
            2 or 6 or 8=>(real,nonnegative,"زوجية",zero,"0"),
            4=>(nonnegative,nonnegative,"لازوجيةولافردية",zero,"0"),
            5=>(nonzero,nonzero,"فردية","∅","لايوجد"),
            7=>(real,"ℤ","لازوجيةولافردية","[0,1)","0"),
            _=>(real,zero,"كلاهما",real,"0")
        };
    }
    private static string TrRel(int o)=>o switch{0=>"<",1=>"≤",2=>">",_=>"≥"};
    private static bool TrCompare(System.Numerics.BigInteger a,System.Numerics.BigInteger b,int o)=>o switch{0=>a<b,1=>a<=b,2=>a>b,_=>a>=b};
    private static string TrLabPrompt(P p)
    {
        if(p.M==0)return $"قارن بيانيًا |x−{p.C}| {TrRel(p.O)} x+{p.B}. اكتب مجموعة الحل بالفترات؛ الرسم والتبرير مع المعلم.";
        if(p.M==1)return $"قارن بيانيًا |x−{p.C}| {TrRel(p.O)} −|x+{p.C}|+{2*(p.C+p.B)}. اكتب مجموعة الحل بالفترات؛ الرسم والتبرير مع المعلم.";
        int h=p.A,b=h+p.C,r=h+p.D;
        return $"حل بيانيًا −2x−{h+b} {TrRel(p.O&1)} |x+{h}| {TrRel((p.O>>1)&1)} −|x−{h}|+{2*r}. اكتب التقاطع بالفترات؛ الرسم والتبرير مع المعلم.";
    }
    private static string TrLabAnswer(P p)
    {
        if(p.M==0)
        {
            string t=Num(p.C-p.B,2);
            return p.O switch{0=>$"({t},∞)",1=>$"[{t},∞)",2=>$"(-∞,{t})",_=>$"(-∞,{t}]"};
        }
        if(p.M==1)
        {
            int r=p.C+p.B;
            return p.O switch{0=>$"(-{r},{r})",1=>$"[-{r},{r}]",2=>$"(-∞,-{r})∪({r},∞)",_=>$"(-∞,-{r}]∪[{r},∞)"};
        }
        int h=p.A,b=h+p.C,r2=h+p.D,l=Math.Max(-b,-r2);
        bool lc=(l!=-b||(p.O&1)!=0)&&(l!=-r2||(p.O&2)!=0),hc=(p.O&2)!=0;
        return (lc?"[":"(")+l+","+r2+(hc?"]":")");
    }
    private static bool TrLabVerify(P p,string s)
    {
        if(p.M==0)return UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(new (long,long)[]{(p.C,1),(p.C-p.B,2)},
            (n,d)=>TrCompare(System.Numerics.BigInteger.Abs(n-p.C*d),n+p.B*d,p.O),s);
        if(p.M==1)
        {
            int h=p.C,r=h+p.B;
            return UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(new (long,long)[]{(-r,1),(-h,1),(h,1),(r,1)},
                (n,d)=>TrCompare(System.Numerics.BigInteger.Abs(n-h*d),-System.Numerics.BigInteger.Abs(n+h*d)+2*r*d,p.O),s);
        }
        int k=p.A,b=k+p.C,r2=k+p.D;
        return UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(new (long,long)[]{(-b,1),(-r2,1),(-k,1),(k,1),(r2,1)},
            (n,d)=>TrCompare(-2*n-(k+b)*d,System.Numerics.BigInteger.Abs(n+k*d),p.O&1)&&TrCompare(System.Numerics.BigInteger.Abs(n+k*d),-System.Numerics.BigInteger.Abs(n-k*d)+2*r2*d,(p.O>>1)&1),s);
    }
    private static bool TrProfileVerify(P p,string s)
    {
        var q=s.Split(';');if(q.Length!=5)return false;
        var roots=new (long,long)[]{(-p.A,1),(0,1),(1,1)};
        bool D(System.Numerics.BigInteger n,System.Numerics.BigInteger den)=>p.M==4?n>=0:p.M==5?n!=0:true;
        bool R(System.Numerics.BigInteger n,System.Numerics.BigInteger den)=>p.M switch{0=>n==-p.A*den,2 or 4 or 6 or 8=>n>=0,5=>n!=0,9=>n==0,_=>true};
        bool Z(System.Numerics.BigInteger n,System.Numerics.BigInteger den)=>p.M switch{0 or 5=>false,7=>n>=0&&n<den,9=>true,_=>n==0};
        string parity=p.M switch{0 or 2 or 6 or 8=>"زوجية",1 or 3 or 5=>"فردية",4 or 7=>"لازوجيةولافردية",_=>"كلاهما"};
        bool parityOk=q[2]==parity||(parity=="لازوجيةولافردية"&&(q[2] is "ليستأيًامنهما" or "ليستأيمنهما"));
        return UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(roots,D,q[0])&&
            (p.M==7?(q[1] is "ℤ" or "Z"):UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(roots,R,q[1]))&&parityOk&&
            UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(roots,Z,q[3])&&(p.M==5?q[4]=="لايوجد":TrExact(q[4],p.M==0?-p.A:0));
    }
    private static string TrPrompt(string f,P p)
    {
        if(f==TrDescribe){var z=TrDescriptorData(p);return $"g(x)={z.A}f(({Num(z.BN,z.BD)})x+({z.C}))+({z.K}). أدخل h,k في a f(b(x−h))+k، ثم عامل القياس الأفقي الموجب والرأسي الموجب، ثم 1 أو 0 لوجود انعكاس حول x وحول y، مفصولة بفواصل.";}
        if(f==TrProfile)return $"حلل الدالة الأصلية f(x)={TrProfileRule(p)}. أدخل المجال؛ المدى؛ التناظر (زوجية، فردية، لا زوجية ولا فردية، كلاهما)؛ مجموعة الأصفار؛ قيمة مقطع y. استعمل الفترات وℝ وℤ و∅ و[0,0] للنقطة المفردة، واكتب لا يوجد للمقطع غير الموجود.";
        if(f==TrLab)return TrLabPrompt(p);
        if(f==TrParent)return $"صنف الدالة f(x)={TrParentRule(p)} بحسب عائلتها الأصلية: ثابتة، خطية، تربيعية، تكعيبية، جذرية، مقلوب، قيمة مطلقة، أكبر عدد صحيح.";
        if(f==TrPoint)
        {
            var z=TrPointData(p);
            return $"النقطة ({z.X},{z.Y}) تقع على y=f(x). أين تنتقل على g(x)={z.A}f(({Num(z.BN,z.BD)})(x-{z.H}))+({z.K})؟ أدخل إحداثيي النقطة الجديدة x,y بالترتيب.";
        }
        if(f==TrRecover)
        {
            var z=TrRecoveryData(p);string shape=p.M switch{0=>"(x−h)²",1=>"|x−h|",2=>"(x−h)³",3=>"√(x−h)",_=>"/(x−h)"};
            if(p.M==4)return $"دالة y=a/(x−h)+k، خطا تقاربها x={z.H} وy={z.K}، وتمر بالنقطة ({z.X},{z.Y}). أوجد a,h,k بالترتيب.";
            string anchor=p.M==2?"مركز التناظر":p.M==3?"نقطة البداية":"الرأس";
            return $"منحنى من الشكل y=a{shape}+k، {anchor} ({z.H},{z.K})، ويمر بالنقطة ({z.X},{z.Y}). أوجد a,h,k بالترتيب.";
        }
        if(f==TrAbsolute)
        {
            string original=p.O%2==0?$"x²−{p.B*p.B}":$"{p.B}x−{p.C}";
            string ask=p.M==0?"g(x)=|f(x)|":p.M==1?"g(x)=f(|x|)":"g(x)=|f(x)| وh(x)=f(|x|)";
            return $"إذا f(x)={original}، و{ask}، أوجد {(p.M==2?"g وh بالترتيب":"g")} عند x={TrInput(p)}.";
        }
        if(f==TrContext)return $"ارتفاع جسم بالمتر بعد t ثانية يُعطى بالنموذج H(t)=−{p.A}t²+{2*p.A*p.C}t+{p.D} حتى ملامسة الأرض. أوجد زمن الذروة وارتفاعها، بالترتيب.";
        var q=TrFloorInput(p);
        return $"إذا f(x)={TrFloorExpression(p)}، أوجد f({Num(q.N,q.D)}) بالضبط؛ الأقواس ⌊ ⌋ تعني أكبر عدد صحيح.";
    }
    private static string TrSolve(string f,P p)
    {
        if(f==TrDescribe){var z=TrDescriptorData(p);return string.Join(",",Num(-z.C*z.BD,z.BN),Num(z.K),Num(z.BD,Math.Abs(z.BN)),Num(Math.Abs(z.A)),z.A<0?"1":"0",z.BN<0?"1":"0");}
        if(f==TrProfile){var profile=TrProfileData(p);return string.Join(";",profile.Domain,profile.Range,profile.Parity,profile.Zeros,profile.Y);}
        if(f==TrLab)return TrLabAnswer(p);
        if(f==TrParent)return TrParentAnswer(p);
        if(f==TrPoint){var z=TrPointData(p);return Num(z.H*z.BN+z.X*z.BD,z.BN)+","+Num(z.K+z.A*z.Y);}
        if(f==TrRecover){var z=TrRecoveryData(p);return Vec(z.A,z.H,z.K);}
        if(f==TrAbsolute)return p.M==0?Num(TrAbsoluteFirst(p)):p.M==1?Num(TrAbsoluteSecond(p)):Vec(TrAbsoluteFirst(p),TrAbsoluteSecond(p));
        if(f==TrContext)return Vec(p.C,p.A*p.C*p.C+p.D);
        var q=TrFloorArgument(p);return Num((p.O>=2?-p.A:p.A)*FloorExact(q.N,q.D)-p.D);
    }
    private static bool TrExact(string raw,long n,long d=1)
    {
        return d!=0&&Rational(raw,out long a,out long b)&&b!=0&&
            (System.Numerics.BigInteger)a*d==(System.Numerics.BigInteger)n*b;
    }
    private static bool TrVerify(string f,P p,string raw)
    {
        var parts=raw.Split(',');
        if(f==TrDescribe){var z=TrDescriptorData(p);return parts.Length==6&&TrExact(parts[0],-z.C*z.BD,z.BN)&&TrExact(parts[1],z.K)&&TrExact(parts[2],z.BD,Math.Abs(z.BN))&&TrExact(parts[3],Math.Abs(z.A))&&TrExact(parts[4],z.A<0?1:0)&&TrExact(parts[5],z.BN<0?1:0);}
        if(f==TrProfile)return TrProfileVerify(p,raw);
        if(f==TrLab)return TrLabVerify(p,raw);
        if(f==TrParent)return raw==TrParentAnswer(p);
        if(f==TrPoint)
        {
            var z=TrPointData(p);
            if(parts.Length!=2||!Rational(parts[0],out long nx,out long dx)||dx==0)return false;
            // Substitute the proposed new x back into the original input map.
            return (System.Numerics.BigInteger)z.BN*(nx-(System.Numerics.BigInteger)z.H*dx)==
                (System.Numerics.BigInteger)z.X*z.BD*dx&&TrExact(parts[1],z.A*z.Y+z.K);
        }
        if(f==TrRecover)
        {
            var z=TrRecoveryData(p);
            if(parts.Length!=3||!Rational(parts[0],out long a,out long d)||d==0||a==0||
                !TrExact(parts[1],z.H)||!TrExact(parts[2],z.K))return false;
            return (System.Numerics.BigInteger)a*TrBasis(p.M,z.X-z.H)==(System.Numerics.BigInteger)(z.Y-z.K)*d;
        }
        if(f==TrAbsolute)
        {
            long x=TrInput(p),v=TrOriginal(p,x),w=TrOriginal(p,x<0?-x:x);
            bool First(string value)=>TrExact(value,v<0?-v:v);
            return p.M==0?parts.Length==1&&First(parts[0]):p.M==1?parts.Length==1&&TrExact(parts[0],w):
                parts.Length==2&&First(parts[0])&&TrExact(parts[1],w);
        }
        if(f==TrContext)
        {
            if(parts.Length!=2||!Rational(parts[0],out long t,out long td)||td==0||
                !Rational(parts[1],out long h,out long hd)||hd==0)return false;
            // The unique stationary point satisfies the derivative equation.
            if((System.Numerics.BigInteger)2*p.A*t!=(System.Numerics.BigInteger)2*p.A*p.C*td)return false;
            var tt=(System.Numerics.BigInteger)td*td;
            var numerator=-(System.Numerics.BigInteger)p.A*t*t+(System.Numerics.BigInteger)2*p.A*p.C*t*td+p.D*tt;
            return (System.Numerics.BigInteger)h*tt==numerator*hd;
        }
        // Verify the claimed floor via its defining inequalities, not by using FloorExact.
        if(!Rational(raw,out long y,out long yd)||yd==0)return false;
        long a0=p.O>=2?-p.A:p.A;
        var kn=(System.Numerics.BigInteger)y+p.D*(System.Numerics.BigInteger)yd;
        var kd=(System.Numerics.BigInteger)a0*yd;
        if(kd<0){kd=-kd;kn=-kn;}
        if(kn%kd!=0)return false;
        var k=kn/kd;var q=TrFloorArgument(p);
        return k*q.D<=q.N&&q.N<(k+1)*q.D;
    }


    // Lesson 08: function operations and composition. Use the existing unit
    // dispatcher, exact rational normalization and shared interval verifier.
    const string OpCoeff="uae.g11.unified.u02.l08.operation_coefficients";
    const string OpDomain="uae.g11.unified.u02.l08.operation_domain";
    const string CoCoeff="uae.g11.unified.u02.l08.composition_coefficients";
    const string CoEval="uae.g11.unified.u02.l08.composition_evaluation";
    const string CoDomain="uae.g11.unified.u02.l08.composition_domain";
    const string CoFinite="uae.g11.unified.u02.l08.finite_composition";
    const string CoContext="uae.g11.unified.u02.l08.composition_context";
    const string CoRecover="uae.g11.unified.u02.l08.recover_function";
    const string CoRange="uae.g11.unified.u02.l08.composition_range";
    const string OpRange="uae.g11.unified.u02.l08.operation_range";
    const string OpQuotient="uae.g11.unified.u02.l08.quotient_rule";
    private static bool IsComposition(string f)=>f is OpCoeff or OpDomain or CoCoeff or CoEval or CoDomain or CoFinite or CoContext or CoRecover or CoRange or OpRange or OpQuotient;
    // Coefficients below are stored in ascending powers; responses are descending.
    private static long[] CoTrim(long[] a)
    {
        int n=a.Length;while(n>1&&a[n-1]==0)n--;
        return a.Take(n).ToArray();
    }
    private static long[] CoAdd(long[] a,long[] b,int sign=1)=>CoTrim(Enumerable.Range(0,Math.Max(a.Length,b.Length)).Select(i=>(i<a.Length?a[i]:0)+sign*(i<b.Length?b[i]:0)).ToArray());
    private static long[] CoMultiply(long[] a,long[] b)
    {
        var c=new long[a.Length+b.Length-1];for(int i=0;i<a.Length;i++)for(int j=0;j<b.Length;j++)c[i+j]+=a[i]*b[j];return CoTrim(c);
    }
    private static long[] CoCompose(long[] a,long[] b)
    {
        long[] c=[0];for(int i=a.Length-1;i>=0;i--)c=CoAdd(CoMultiply(c,b),[a[i]]);return c;
    }
    private static long CoValue(long[] a,long x)
    {
        long y=0;for(int i=a.Length-1;i>=0;i--)y=y*x+a[i];return y;
    }
    private static string CoText(long[] a)
    {
        var terms=new List<string>();
        for(int i=a.Length-1;i>=0;i--)
        {
            long c=a[i];if(c==0)continue;
            string power=i switch{0=>"",1=>"x",2=>"x²",3=>"x³",_=>$"x^{i}"};
            string n=i>0&&Math.Abs(c)==1?"":Math.Abs(c).ToString(System.Globalization.CultureInfo.InvariantCulture);
            terms.Add((c<0?"−":terms.Count>0?"+":"")+n+power);
        }
        return terms.Count==0?"0":string.Concat(terms);
    }
    private static string CoCoefficients(long[] a)=>Vec(a.Reverse().ToArray());
    private static bool CoReadCoefficients(string raw,int count,out (long N,long D)[] a)
    {
        a=[];var parts=raw.Split(',');if(parts.Length!=count)return false;
        var list=new List<(long,long)>();
        foreach(string s in parts.Reverse())
        {
            if(!Rational(s,out long n,out long d)||d==0)return false;
            list.Add((n,d));
        }
        a=list.ToArray();return true;
    }
    private static (System.Numerics.BigInteger N,System.Numerics.BigInteger D) CoCandidate((long N,long D)[] a,long x)
    {
        System.Numerics.BigInteger n=0,d=1;
        for(int i=a.Length-1;i>=0;i--){n=n*x*a[i].D+(System.Numerics.BigInteger)a[i].N*d;d*=a[i].D;}
        return(n,d);
    }
    private static bool CoIdentity(string raw,int count,Func<long,long> original)
    {
        if(!CoReadCoefficients(raw,count,out var a))return false;
        // A degree <= count-1 polynomial identity is determined by count points.
        for(int x=0;x<count;x++)
        {
            var z=CoCandidate(a,x-count/2);
            if(z.N!=(System.Numerics.BigInteger)original(x-count/2)*z.D)return false;
        }
        return true;
    }
    private static (long[] F,long[] G) CoPolynomials(P p,bool operation)
    {
        long a=p.A,b=p.B,c=p.C,d=p.D,e=p.E,g=p.G;
        long s=p.O%2==0?1:-1;
        if(operation)return(p.O>=2?[c,-b,s*a,1]:[c,-b,s*a],p.O>=2?[e,-d]:[e,-d,1]);
        return p.M switch
        {
            0=>([b,s*a],[e,d]),
            1=>([c,-b,a],[e,s*d]),
            2=>([c,-b,a],[e,d,1]),
            _=>([c,b,0,s*a],[e,-d])
        };
    }
    private static (string Prompt,long[] Result) CoPolynomialData(string f,P p)
    {
        var (a,b)=CoPolynomials(p,f==OpCoeff);
        long[] z;string op;
        if(f==OpCoeff)
        {
            op=p.M switch{0=>"f+g",1=>"f−g",_=>"fg"};
            z=p.M switch{0=>CoAdd(a,b),1=>CoAdd(a,b,-1),_=>CoMultiply(a,b)};
        }
        else
        {
            bool rev=p.O%2!=0;op=rev?"g∘f":"f∘g";z=rev?CoCompose(b,a):CoCompose(a,b);
        }
        return($"إذا f(x)={CoText(a)} وg(x)={CoText(b)}، أوجد ({op})(x). أدخل معاملات الصورة الموسعة من x^{z.Length-1} حتى الحد الثابت، بما فيها الأصفار، مفصولة بفواصل.",z);
    }
    private static bool CoPolynomialVerify(string f,P p,string raw)
    {
        var(a,b)=CoPolynomials(p,f==OpCoeff);int count=CoPolynomialData(f,p).Result.Length;
        return CoIdentity(raw,count,x=>
        {
            long av=CoValue(a,x),bv=CoValue(b,x);
            if(f==OpCoeff)return p.M switch{0=>av+bv,1=>av-bv,_=>av*bv};
            return p.O%2==0?CoValue(a,bv):CoValue(b,av);
        });
    }
    private static (string Prompt,long N,long D) CoEvalData(P p)
    {
        long a=p.A,b=p.B,c=p.C,d=p.D,e=p.E,g=p.G,x=p.O%2==0?2:-2;
        long F(long t)=>a*t*t-b*t+c;long G(long t)=>d*t-e;long H(long t)=>t+g;
        string expr=p.M switch{0=>"f+g",1=>"f−g",2=>"fg",3=>"f/g",4=>"f∘g",5=>"g∘f",6=>"f∘g∘h",_=>"h∘f∘g"};
        // G(±2) can vanish; use x=0 for quotient, where G=-e != 0.
        if(p.M==3)x=0;
        long n=p.M switch{0=>F(x)+G(x),1=>F(x)-G(x),2=>F(x)*G(x),3=>F(x),4=>F(G(x)),5=>G(F(x)),6=>F(G(H(x))),_=>H(F(G(x)))};
        long den=p.M==3?G(x):1;
        return($"إذا f(x)={a}x²−{b}x+{c}، g(x)={d}x−{e}، h(x)=x+{g}، أوجد ({expr})({x}) بدقة.",n,den);
    }
    private sealed record CoSet(string Prompt,string Answer,(long N,long D)[] Cuts,Func<System.Numerics.BigInteger,System.Numerics.BigInteger,bool> Contains);
    private static string CoExcept(params long[] xs)
    {
        var a=xs.Distinct().OrderBy(x=>x).ToArray();
        if(a.Length==0)return "ℝ";
        var s=new List<string>{$"(-∞,{a[0]})"};
        for(int i=1;i<a.Length;i++)s.Add($"({a[i-1]},{a[i]})");
        s.Add($"({a[^1]},∞)");return string.Join("∪",s);
    }
    private static CoSet CoOperationSet(P p)
    {
        long a=p.A,b=p.B,c=p.C;
        bool div=p.O==3;string op=p.O switch{0=>"f+g",1=>"f−g",2=>"fg",_=>"f/g"};
        string f,g,ans; (long,long)[] cuts;Func<System.Numerics.BigInteger,System.Numerics.BigInteger,bool> test;
        switch(p.M)
        {
            case 0:
                f=$"√(x−{a})";g=$"x−{a+b}";cuts=[(a,1),(a+b,1)];
                ans=div?$"[{a},{a+b})∪({a+b},∞)":$"[{a},∞)";
                test=(n,d)=>n>=a*d&&(!div||n!=(a+b)*d);break;
            case 1:
                f=$"√(x+{a})";g=$"√({b}−x)";cuts=[(-a,1),(b,1)];
                ans=$"[{-a},{b}{(div?")":"]")}";
                test=(n,d)=>n>=-a*d&&(div?n<b*d:n<=b*d);break;
            case 2:
                f=$"(x−{a})(x+{b})";g=$"x−{a}";cuts=[(a,1)];
                ans=div?CoExcept(a):"ℝ";test=(n,d)=>!div||n!=a*d;break;
            case 3:
                f=$"1/(x−{a})";g=$"1/(x+{b})";cuts=[(a,1),(-b,1)];
                ans=CoExcept(a,-b);test=(n,d)=>n!=a*d&&n!=-b*d;break;
            case 4:
                f=$"√(x−{a})";g=$"√(x−{a+b})";cuts=[(a,1),(a+b,1)];
                ans=$"{(div?"(":"[")}{a+b},∞)";test=(n,d)=>n>=a*d&&(div?n>(a+b)*d:n>=(a+b)*d);break;
            case 5:
                f="x²+1";g=$"√({c*c}−x²)";cuts=[(-c,1),(c,1)];
                ans=$"{(div?"(":"[")}{-c},{c}{(div?")":"]")}";
                test=(n,d)=>div?n*n<c*c*d*d:n*n<=c*c*d*d;break;
            case 6:
                f=$"√(x+{a})";g=$"√(x+{a})−{b}";long root=b*b-a;cuts=[(-a,1),(root,1)];
                ans=div?$"[{-a},{root})∪({root},∞)":$"[{-a},∞)";
                test=(n,d)=>n>=-a*d&&(!div||n!=root*d);break;
            default:
                f="1/√x";g="x²";cuts=[(0,1)];ans="(0,∞)";test=(n,d)=>n>0;break;
        }
        return new($"إذا f(x)={f} وg(x)={g}، أوجد مجال ({op})(x) الأصلي بترميز الفترات والاتحاد، أو ℝ.",ans,cuts,test);
    }
    private static CoSet CoCompositionSet(P p)
    {
        long a=p.A,b=p.B,c=p.C;string prompt,ans;(long,long)[] cuts;Func<System.Numerics.BigInteger,System.Numerics.BigInteger,bool> test;
        switch(p.M)
        {
            case 0:
                prompt=$"f(x)=√(x−{a})، g(x)=x²+({a-b*b})؛ أوجد مجال f∘g.";cuts=[(-b,1),(b,1)];
                ans=$"(-∞,{-b}]∪[{b},∞)";test=(n,d)=>n*n>=b*b*d*d;break;
            case 1:
                prompt=$"f(x)=1/(x−{a})، g(x)=x²+({a-b*b})؛ أوجد مجال f∘g.";cuts=[(-b,1),(b,1)];
                ans=CoExcept(-b,b);test=(n,d)=>n*n!=b*b*d*d;break;
            case 2:
                prompt=$"f(x)=x²+{a}، g(x)=√(x−{b})؛ أوجد مجال f∘g قبل التبسيط.";cuts=[(b,1)];
                ans=$"[{b},∞)";test=(n,d)=>n>=b*d;break;
            case 3:
                prompt=$"f(x)=1/(x−{a})، g(x)=√(x−{b})+({a-c})؛ أوجد مجال f∘g.";cuts=[(b,1),(b+c*c,1)];
                ans=$"[{b},{b+c*c})∪({b+c*c},∞)";test=(n,d)=>n>=b*d&&n!=(b+c*c)*d;break;
            case 4:
                prompt=$"f(x)=√(x−{a})، g(x)={a}+{c}/(x−{b})؛ أوجد مجال f∘g.";cuts=[(b,1)];
                ans=$"({b},∞)";test=(n,d)=>n>b*d;break;
            case 5:
                prompt=$"f(x)=1/(x−{a})، g(x)=√x، h(x)={a*a*c}/x؛ أوجد مجال f∘g∘h.";cuts=[(0,1),(c,1)];
                ans=$"(0,{c})∪({c},∞)";test=(n,d)=>n>0&&n!=c*d;break;
            case 6:
                prompt=$"f(x)=1/(x−{a})، g(x)={a-1}+{b}/(x−{c})؛ أوجد مجال f∘g، ولا تحذف استبعادات الدالة الداخلية.";cuts=[(c,1),(c+b,1)];
                ans=CoExcept(c,c+b);test=(n,d)=>n!=c*d&&n!=(c+b)*d;break;
            default:
                bool rev=p.O%2!=0;prompt=$"f(x)=√x، g(x)=√({a*a}−x²)؛ أوجد مجال {(rev?"g∘f":"f∘g")}.";
                cuts=rev?[(0,1),(a*a,1)]:[(-a,1),(a,1)];
                ans=rev?$"[0,{a*a}]":$"[{-a},{a}]";
                test=rev?(n,d)=>n>=0&&n<=a*a*d:(n,d)=>n*n<=a*a*d*d;break;
        }
        return new(prompt+" اكتب المجال بالفترات والاتحاد، أو ℝ.",ans,cuts,test);
    }
    private static CoSet CoRangeSet(P p)
    {
        long a=p.A,b=p.B,c=p.C;string prompt,ans;long endpoint=0;bool all=false,lower=true;
        switch(p.M)
        {
            case 0:prompt=$"f(x)={a}x+{b}، g(x)={c}x−{p.D}؛ أوجد مدى f∘g.";all=true;break;
            case 1:prompt=$"f(x)={a}x²+{b}، g(x)=x−{c}؛ أوجد مدى f∘g.";endpoint=b;break;
            case 2:prompt=$"f(x)=−{a}x+{b}، g(x)=x²+{c}؛ أوجد مدى f∘g.";endpoint=b-a*c;lower=false;break;
            case 3:prompt=$"f(x)=x²+{b}، g(x)=x²−{c}؛ أوجد مدى f∘g.";endpoint=b;break;
            case 4:prompt=$"f(x)=x²−{b}، g(x)=x²+{c}؛ أوجد مدى f∘g.";endpoint=c*c-b;break;
            default:prompt=$"f(x)=√(x−{a})، g(x)=x²+{a}؛ أوجد مدى f∘g.";endpoint=0;break;
        }
        ans=all?"ℝ":lower?$"[{endpoint},∞)":$"(-∞,{endpoint}]";
        return new(prompt+" اكتب المدى بالفترات أو ℝ.",ans,all?[]:[(endpoint,1)],(n,d)=>all||(lower?n>=endpoint*d:n<=endpoint*d));
    }
    private static CoSet CoOperationRange(P p)
    {
        long a=p.A,b=p.B,c=p.C;string prompt,ans;(long,long)[] cuts;Func<System.Numerics.BigInteger,System.Numerics.BigInteger,bool> pred;
        switch(p.M)
        {
            case 0:
                long lo=a+c-b*b;
                prompt=$"f(x)=x²+{a}، g(x)={2*b}x+{c}؛ أوجد مدى f+g.";
                ans=$"[{lo},∞)";cuts=[(lo,1)];pred=(n,d)=>n>=lo*d;break;
            case 1:
                long hi=c-a+b*b;
                prompt=$"f(x)=x²+{a}، g(x)={2*b}x+{c}؛ أوجد مدى g−f.";
                ans=$"(-∞,{hi}]";cuts=[(hi,1)];pred=(n,d)=>n<=hi*d;break;
            case 2:
                prompt=$"f(x)=x−{a}، g(x)=x+{a}؛ أوجد مدى fg.";
                ans=$"[{-a*a},∞)";cuts=[(-a*a,1)];pred=(n,d)=>n>=-a*a*d;break;
            case 3:
                prompt=$"f(x)=x+{a}، g(x)=x−{b}؛ أوجد مدى f/g.";
                ans=CoExcept(1);cuts=[(1,1)];pred=(n,d)=>n!=d;break;
            case 4:
                prompt=$"f(x)=x²، g(x)=x−{a}؛ أوجد مدى f/g.";
                ans=$"(-∞,0]∪[{4*a},∞)";cuts=[(0,1),(4*a,1)];
                // The original equation x²−yx+ay=0 admits a real x
                // iff its discriminant is nonnegative; x=a is never a root.
                pred=(n,d)=>n*n-4*a*n*d>=0;break;
            case 5:
                prompt=$"f(x)=(x−{a})(x+{b})، g(x)=x−{a}؛ أوجد مدى f/g مع حفظ القيد الأصلي.";
                ans=CoExcept(a+b);cuts=[(a+b,1)];pred=(n,d)=>n!=(a+b)*d;break;
            case 6:
                prompt=$"f(x)=x²−{a*a}، g(x)=x²−{a*a+2*b}؛ أوجد مدى fg.";
                ans=$"[{-b*b},∞)";cuts=[(-b*b,1)];pred=(n,d)=>n>=-b*b*d;break;
            default:
                prompt=$"f(x)=x²+{a}، g(x)=x²−{b*b}؛ أوجد مدى f/g.";
                ans=$"(-∞,{Num(-a,b*b)}]∪(1,∞)";cuts=[(-a,b*b),(1,1)];
                // Solving y=(t+a)/(t-b²), t=x²>=0 gives
                // t=(yb²+a)/(y−1), with y≠1 and t≠b².
                pred=(n,d)=>n!=d&&(b*b*n+a*d)*(n-d)>=0;break;
        }
        return new(prompt+" اكتب المدى بالفترات والاتحاد، أو ℝ.",ans,cuts,pred);
    }
    private static CoSet CoSetData(string f,P p)=>f==OpDomain?CoOperationSet(p):f==OpRange?CoOperationRange(p):f==CoDomain?CoCompositionSet(p):CoRangeSet(p);

    private sealed record CoQuotient(string Prompt,long[] OriginalN,long[] OriginalD,long[] ReducedN,long[] ReducedD,long[] Exclusions);
    private static CoQuotient CoQuotientData(P p)
    {
        long a=p.A,b=p.B,c=p.C;string f,g;long[] n,d,rn,rd,excluded;
        switch(p.M)
        {
            case 0:
                f=$"(x−{a})(x+{b})";g=$"x−{a}";n=CoMultiply([-a,1],[b,1]);d=[-a,1];rn=[b,1];rd=[1];excluded=[a];break;
            case 1:
                f=$"{a}x+{b}";g=$"x−{c}";n=[b,a];d=[-c,1];rn=n;rd=d;excluded=[c];break;
            case 2:
                f=$"x²+{a}";g=$"x−{b}";n=[a,0,1];d=[-b,1];rn=n;rd=d;excluded=[b];break;
            case 3:
                f=$"(x²−{a*a})(x+{b})";g=$"x²−{a*a}";d=[-a*a,0,1];n=CoMultiply(d,[b,1]);rn=[b,1];rd=[1];excluded=[-a,a];break;
            case 4:
                f=$"x²+{a}";g=$"x²−{b*b}";n=[a,0,1];d=[-b*b,0,1];rn=n;rd=d;excluded=[-b,b];break;
            default:
                f=$"(x−{a})/(x+{b})";g=$"1/(x+{b})";n=[-a,1];d=[1];rn=n;rd=d;excluded=[-b];break;
        }
        return new($"إذا f(x)={f}، g(x)={g}، بسّط f/g إلى كسر كثيرتي حدود بمقام معامله الرئيس 1. أدخل معاملات البسط من x^{rn.Length-1} حتى الثابت، ثم معاملات المقام من x^{rd.Length-1} حتى الثابت، ثم المجال الأصلي بالفترات؛ افصل الحقول الثلاثة بفاصلة منقوطة. اكتب جميع معاملات الأصفار.",n,d,rn,rd,excluded);
    }
    private static string CoQuotientSolve(P p)
    {
        var z=CoQuotientData(p);return CoCoefficients(z.ReducedN)+";"+CoCoefficients(z.ReducedD)+";"+CoExcept(z.Exclusions);
    }
    private static bool CoQuotientVerify(P p,string raw)
    {
        var z=CoQuotientData(p);var parts=raw.Split(';');
        if(parts.Length!=3||!CoReadCoefficients(parts[0],z.ReducedN.Length,out var n)||!CoReadCoefficients(parts[1],z.ReducedD.Length,out var d))return false;
        // The stipulated monic reduced denominator is determined by the
        // original uncancelled factors. Check the original rational identity.
        if(!CoIdentity(parts[1],z.ReducedD.Length,x=>CoValue(z.ReducedD,x)))return false;
        for(int x=-3;x<=3;x++)
        {
            var pn=CoCandidate(n,x);var qn=CoCandidate(d,x);
            if(pn.N*qn.D*CoValue(z.OriginalD,x)!=qn.N*pn.D*CoValue(z.OriginalN,x))return false;
        }
        return UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(z.Exclusions.Select(x=>(x,1L)),(v,w)=>z.Exclusions.All(x=>v!=x*w),parts[2]);
    }
    // Disjoint key ranges make the two finite maps unambiguous.
    private static (Dictionary<int,int> Outer,Dictionary<int,int> Inner) CoMaps(P p)
    {
        int a=p.A,b=p.B,c=p.C,d=p.D,e=p.E,g=p.G;
        Dictionary<int,int> f=new(){{-a,20+e},{0,30+c},{b,-d},{b+c,40+g}};
        Dictionary<int,int> gmap=new(){{-d,0},{20+e,b},{30+c,-a},{40+g,b+c}};
        // op=0 gives complete compositions; op=1 partial maps; op>=2
        // deliberately includes an empty composition in either direction.
        if(p.O==1){gmap[40+g]=100+g;f[b+c]=200+g;}
        if(p.O>=2)
        {
            if(p.M==0){foreach(int key in gmap.Keys.ToArray())gmap[key]=100+key+100;}
            else{foreach(int key in f.Keys.ToArray())f[key]=200+key+100;}
        }
        return p.M==0?(f,gmap):(gmap,f);
    }
    private static string CoFinitePrompt(P p)
    {
        var (outer,inner)=CoMaps(p);
        var f=p.M==0?outer:inner;var g=p.M==0?inner:outer;
        string T(Dictionary<int,int> d)=>string.Join("، ",d.Select(z=>$"({z.Key},{z.Value})"));
        return $"f={{{T(f)}}}، g={{{T(g)}}}. أوجد {(p.M==0?"f∘g":"g∘f")}. أدخل الأزواج الناتجة في قائمة مسطحة x,y,x,y ثم المجال ثم المدى؛ افصل الحقول الثلاثة بفاصلة منقوطة، والعناصر بفواصل. إذا كان التركيب خاليًا فاكتب ∅;∅;∅.";
    }
    private static string CoFiniteSolve(P p)
    {
        var (outer,inner)=CoMaps(p);var pairs=inner.Where(z=>outer.ContainsKey(z.Value)).OrderBy(z=>z.Key).Select(z=>(X:z.Key,Y:outer[z.Value])).ToArray();
        if(pairs.Length==0)return "∅;∅;∅";
        return string.Join(",",pairs.SelectMany(z=>new[]{z.X,z.Y}))+";"+string.Join(",",pairs.Select(z=>z.X))+";"+string.Join(",",pairs.Select(z=>z.Y).Distinct().OrderBy(z=>z));
    }
    private static bool CoFiniteVerify(P p,string raw)
    {
        var parts=raw.Split(';');if(parts.Length!=3)return false;
        var (outer,inner)=CoMaps(p);var expected=inner.Where(z=>outer.ContainsKey(z.Value)).Select(z=>z.Key).ToArray();
        if(expected.Length==0)return parts.All(x=>x=="∅"||x=="{}");
        var values=parts[0].Split(',');if(values.Length!=expected.Length*2)return false;
        var seen=new HashSet<int>();var ys=new List<int>();
        for(int i=0;i<values.Length;i+=2)
        {
            int[] matches=expected.Where(x=>Eq(values[i],x)).ToArray();if(matches.Length!=1||!seen.Add(matches[0]))return false;
            int y=outer[inner[matches[0]]];if(!Eq(values[i+1],y))return false;ys.Add(y);
        }
        return seen.Count==expected.Length&&SetEqual(parts[1],expected)&&SetEqual(parts[2],ys);
    }
    private static (string Prompt,long[] N,long D) CoContextData(P p)
    {
        long a=p.A,b=p.B,c=p.C,d=p.D,e=p.E,price=1000+100*a,rate=5*b,rebate=10*c;
        return p.M switch
        {
            0=>($"سعر سلعة {price} AED. خصم {rate}% وقسيمة {rebate} AED. أدخل السعر بعد النسبة ثم القسيمة، وبعد القسيمة ثم النسبة، بالترتيب.",[price*(100-rate)-100*rebate,(price-rebate)*(100-rate)],100),
            1=>($"عمولة {a}% على المبيعات التي تتجاوز {10000*b} AED. احسب العمولة إذا كانت المبيعات {10000*b+1000*c} AED.",[a*1000*c],100),
            2=>($"يزداد استثمار بنسبة {a}% كل ربع سنة. أوجد نسبة العائد المئوية بعد أربعة أرباع بدقة دون تقريب.",[100*(Pow(100+a,4)-Pow(100,4))],Pow(100,4)),
            3=>($"إيراد R(x)={10*a}x وتكلفة C(x)={b}x+{100*c}. أدخل الربح عند x={10*d} ثم الإيراد عند العدد نفسه.",[(10*a-b)*10*d-100*c,10*a*10*d],1),
            _=>($"مستطيل طوله {a} وعرضه {b} ويزداد كلاهما {c} لكل ثانية. اكتب معامل t²، ثم t، ثم الثابت في مساحة المستطيل بدلالة t، ثم المساحة عند t={d}.",[c*c,c*(a+b),a*b,(a+c*d)*(b+c*d)],1)
        };
    }
    private static bool CoContextVerify(P p,string raw)
    {
        var vals=raw.Split(',');long a=p.A,b=p.B,c=p.C,d=p.D,price=1000+100*a,rebate=10*c;
        switch(p.M)
        {
            case 0:return vals.Length==2&&Eq(vals[0],price*(20-b)-20*rebate,20)&&Eq(vals[1],(price-rebate)*(20-b),20);
            case 1:return vals.Length==1&&Eq(vals[0],a*10*c);
            case 2:
                // Repeated rational compounding, compare percent after adding 100.
                if(vals.Length!=1||!Rational(vals[0],out long n,out long den)||den==0)return false;
                return ((System.Numerics.BigInteger)n+100*(System.Numerics.BigInteger)den)*Pow(100,4)==100*(System.Numerics.BigInteger)den*Pow(100+a,4);
            case 3:return vals.Length==2&&Eq(vals[1],100*a*d)&&Eq(vals[0],100*a*d-10*b*d-100*c);
            default:
                if(vals.Length!=4||!CoReadCoefficients(string.Join(",",vals.Take(3)),3,out var cand)||!Eq(vals[3],(a+c*d)*(b+c*d)))return false;
                foreach(long t in new long[]{0,1,2}){var z=CoCandidate(cand,t);if(z.N!=(System.Numerics.BigInteger)(a+c*t)*(b+c*t)*z.D)return false;}return true;
        }
    }
    private static (string Prompt,long[] Unknown) CoRecoverData(P p)
    {
        long a=p.A,b=p.B,c=p.C,d=p.D,e=p.E,g=p.G;long[] unknown=[c,-b,a],known=[e,d],target;
        string rel;
        switch(p.M)
        {
            case 0:target=CoAdd(known,unknown);rel=$"f(x)={CoText(known)}، (f+g)(x)={CoText(target)}";break;
            case 1:target=CoAdd(known,unknown,-1);rel=$"f(x)={CoText(known)}، (f−g)(x)={CoText(target)}";break;
            case 2:target=CoMultiply(known,unknown);rel=$"f(x)={CoText(known)}، (fg)(x)={CoText(target)}";break;
            case 3:target=CoCompose(known,unknown);rel=$"f(x)={CoText(known)}، (f∘g)(x)={CoText(target)}";break;
            case 4:target=CoCompose(unknown,known);rel=$"f(x)={CoText(known)}، (g∘f)(x)={CoText(target)}";break;
            case 5:unknown=[b,a];rel=$"f(u)=√u+{c}، (f∘g)(x)=√({a}x+{b})+{c}";break;
            default:unknown=[c*c,2*c,1];rel=$"f(u)={a}/u، (f∘g)(x)={a}/(x+{c})²";break;
        }
        return($"إذا {rel}، أوجد g في صورة كثيرة حدود؛ أدخل معاملات x^{unknown.Length-1} حتى الثابت، بما فيها الأصفار. في التركيب المقيد احتفظ بالمجال الأصلي.",unknown);
    }
    private static bool CoRecoverVerify(P p,string raw)
    {
        long a=p.A,b=p.B,c=p.C,d=p.D,e=p.E;int count=p.M==5?2:3;
        if(!CoReadCoefficients(raw,count,out var cand))return false;
        // Check the stated operation or composition on enough distinct inputs;
        // no solver-string comparison. x>=1 avoids the possible zero of known affine f.
        for(long x=1;x<=4;x++)
        {
            long f=d*x+e, u=a*x*x-b*x+c;
            var z=CoCandidate(cand,p.M==4?f:x);var n=z.N;var den=z.D;
            bool ok=p.M switch
            {
                0=>f*den+n==(f+u)*den,
                1=>f*den-n==(f-u)*den,
                2=>f*n==f*u*den,
                3=>d*n+e*den==(d*u+e)*den,
                4=>n==(a*f*f-b*f+c)*den,
                // Both principal roots are nonnegative, so equality of their
                // radicands at valid points is necessary and sufficient.
                5=>n==(a*x+b)*den,
                _=>n==(x+c)*(x+c)*den
            };
            if(!ok)return false;
        }
        return true;
    }
    private static string CompositionPrompt(string f,P p)
    {
        if(f is OpCoeff or CoCoeff)return CoPolynomialData(f,p).Prompt;
        if(f is OpDomain or CoDomain or CoRange or OpRange)return CoSetData(f,p).Prompt;
        if(f==OpQuotient)return CoQuotientData(p).Prompt;
        if(f==CoEval)return CoEvalData(p).Prompt;
        if(f==CoFinite)return CoFinitePrompt(p);
        if(f==CoContext)return CoContextData(p).Prompt;
        return CoRecoverData(p).Prompt;
    }
    private static string CompositionSolve(string f,P p)
    {
        if(f is OpCoeff or CoCoeff)return CoCoefficients(CoPolynomialData(f,p).Result);
        if(f is OpDomain or CoDomain or CoRange or OpRange)return CoSetData(f,p).Answer;
        if(f==OpQuotient)return CoQuotientSolve(p);
        if(f==CoEval){var z=CoEvalData(p);return Num(z.N,z.D);}
        if(f==CoFinite)return CoFiniteSolve(p);
        if(f==CoContext){var z=CoContextData(p);return string.Join(",",z.N.Select(n=>Num(n,z.D)));}
        return CoCoefficients(CoRecoverData(p).Unknown);
    }
    private static bool CompositionVerify(string f,P p,string raw)
    {
        if(f is OpCoeff or CoCoeff)return CoPolynomialVerify(f,p,raw);
        if(f==OpQuotient)return CoQuotientVerify(p,raw);
        if(f is OpDomain or CoDomain or CoRange or OpRange){var z=CoSetData(f,p);return UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(z.Cuts,z.Contains,raw);}
        if(f==CoEval)
        {
            long x=p.M==3?0:p.O%2==0?2:-2;
            long F(long t)=>p.A*t*t-p.B*t+p.C;long G(long t)=>p.D*t-p.E;long H(long t)=>t+p.G;
            if(!Rational(raw,out long n,out long d)||d==0)return false;
            if(p.M==3)return (System.Numerics.BigInteger)n*G(x)==(System.Numerics.BigInteger)d*F(x);
            long expected=p.M switch{0=>F(x)+G(x),1=>F(x)-G(x),2=>F(x)*G(x),4=>F(G(x)),5=>G(F(x)),6=>F(G(H(x))),_=>H(F(G(x)))};
            return (System.Numerics.BigInteger)n==(System.Numerics.BigInteger)expected*d;
        }
        if(f==CoFinite)return CoFiniteVerify(p,raw);
        if(f==CoContext)return CoContextVerify(p,raw);
        return CoRecoverVerify(p,raw);
    }


    // Lesson 10: exact companions for graphical inequalities. Free drawing,
    // accurate shading and justification are separately teacher-reviewed.
    const string IgLinear="uae.g11.unified.u02.l10.linear_boundary";
    const string IgAbs="uae.g11.unified.u02.l10.absolute_boundary";
    const string IgRegions="uae.g11.unified.u02.l10.absolute_regions";
    const string IgPiece="uae.g11.unified.u02.l10.piecewise_membership";
    const string IgContext="uae.g11.unified.u02.l10.constraint_model";
    private static bool IsInequalityGraph(string f)=>f is IgLinear or IgAbs or IgRegions or IgPiece or IgContext;
    private static string IgSign(int op)=>op switch{0=>"<",1=>"≤",2=>">",_=>"≥"};
    private static bool IgCompare(System.Numerics.BigInteger lhs,System.Numerics.BigInteger rhs,int op)=>op switch{0=>lhs<rhs,1=>lhs<=rhs,2=>lhs>rhs,_=>lhs>=rhs};
    private static int IgBit(bool v)=>v?1:0;
    private static bool IgClosed(P p)=>p.O%2==1;
    private static bool IgEqual(string raw,long n,long d=1)
    {
        return Rational(raw,out long a,out long b)&&b!=0&&(System.Numerics.BigInteger)a*d==(System.Numerics.BigInteger)b*n;
    }
    private static bool IgVector(string raw,params long[] values)
    {
        var q=raw.Split(',');return q.Length==values.Length&&q.Select((v,i)=>IgEqual(v,values[i])).All(v=>v);
    }
    private static (long A,long B,long C,long X,long Y) IgLine(P p)
    {
        long a=p.A,b=p.B,c=p.C,d=p.D,e=p.E;
        return p.M switch{0=>(a,b,c,0L,0L),1=>(a,-b,c,d,e),2=>(-a,b,-c,d,-e),3=>(a,0L,a*c,c,e),4=>(0L,-b,-b*c,d,c),_=>(2*a,3*b,c,-d,e)};
    }
    private static string IgLinePrompt(P p)
    {
        var z=IgLine(p);string shape=z.B==0?"x=k (اكتب m=0)":"y=mx+k";
        return $"مثّل {z.A}x+({z.B})y{IgSign(p.O)}{z.C}. اكتب معاملات الحد {shape}، ثم 1 للحد المشمول أو 0 للمستبعد، ثم 1 للتظليل أعلى/يمين أو −1 لأسفل/يسار، ثم 1 إذا كانت ({z.X},{z.Y}) تحقق المتباينة أو 0 خلاف ذلك. أدخل m,k,الشمول,الجهة,العضوية مفصولة بفواصل.";
    }
    private static string IgLineSolve(P p)
    {
        var z=IgLine(p);long coef=z.B==0?z.A:z.B;
        bool up=(p.O>=2)==(coef>0);
        return $"{(z.B==0?"0":Num(-z.A,z.B))},{Num(z.C,coef)},{IgBit(IgClosed(p))},{(up?1:-1)},{IgBit(IgCompare(z.A*z.X+z.B*z.Y,z.C,p.O))}";
    }
    private static bool IgLineVerify(P p,string raw)
    {
        var q=raw.Split(',');if(q.Length!=5||!Rational(q[0],out long mn,out long md)||md==0||!Rational(q[1],out long kn,out long kd)||kd==0)return false;
        var z=IgLine(p);
        if(z.B==0){if(mn!=0||(System.Numerics.BigInteger)z.A*kn!=z.C*(System.Numerics.BigInteger)kd)return false;}
        else
        {
            // At x=0 and x=1 the submitted boundary must satisfy the original equation.
            if((System.Numerics.BigInteger)z.B*kn!=z.C*(System.Numerics.BigInteger)kd)return false;
            if((System.Numerics.BigInteger)z.A*md*kd+(System.Numerics.BigInteger)z.B*(mn*(System.Numerics.BigInteger)kd+kn*(System.Numerics.BigInteger)md)!=z.C*(System.Numerics.BigInteger)md*kd)return false;
        }
        // Test a point on the proposed side, one unit beyond a boundary point.
        long coeff=z.B==0?z.A:z.B;bool upper=IgCompare(z.C+coeff,z.C,p.O);
        return IgEqual(q[2],p.O is 1 or 3?1:0)&&IgEqual(q[3],upper?1:-1)&&IgEqual(q[4],IgBit(IgCompare(z.A*z.X+z.B*z.Y,z.C,p.O)));
    }
    private static (long S,long D,long A,long B,long C,long X,long Y) IgAbsolute(P p)
    {
        long s=p.M is 2 or 5?-2:p.M==1?2:1, d=p.D,a=p.M is 3 or 5?-p.A:p.A,b=p.M is 1 or 4?-p.B:p.B,c=p.C;
        if(p.M==0){b=1;c=0;}
        long x=p.M%2==0?0:p.E,y=-p.G;
        return(s,d,a,b,c,x,y);
    }
    private static string IgAbsPrompt(P p)
    {
        var z=IgAbsolute(p);
        return $"مثّل {z.S}y+({z.D}){IgSign(p.O)}({z.A})|({z.B})x−{z.C}|. أدخل إحداثيي الرأس h,k ثم ميل الفرع الأيسر ثم الأيمن ثم 1 للحد المشمول أو 0، ثم 1 لأعلى أو −1 لأسفل، ثم 1 إذا كانت ({z.X},{z.Y}) تحقق الشرط أو 0. افصل القيم بفواصل.";
    }
    private static string IgAbsSolve(P p)
    {
        var z=IgAbsolute(p);long a=z.A*Math.Abs(z.B);
        return $"{Num(z.C,z.B)},{Num(-z.D,z.S)},{Num(-a,z.S)},{Num(a,z.S)},{IgBit(IgClosed(p))},{((p.O>=2)==(z.S>0)?1:-1)},{IgBit(IgCompare(z.S*z.Y+z.D,z.A*Math.Abs(z.B*z.X-z.C),p.O))}";
    }
    private static bool IgAbsVerify(P p,string raw)
    {
        var q=raw.Split(',');if(q.Length!=7)return false;var z=IgAbsolute(p);
        // Vertex occurs where the inner affine expression vanishes. Check slopes
        // via boundary values one x-unit to each side of the vertex.
        if(!IgEqual(q[0],z.C,z.B)||!IgEqual(q[1],-z.D,z.S))return false;
        if(!IgEqual(q[2],-z.A*Math.Abs(z.B),z.S)||!IgEqual(q[3],z.A*Math.Abs(z.B),z.S))return false;
        bool upper=IgCompare(z.S,0,p.O);
        return IgEqual(q[4],p.O is 1 or 3?1:0)&&IgEqual(q[5],upper?1:-1)&&IgEqual(q[6],IgBit(IgCompare(z.S*z.Y+z.D,z.A*Math.Abs(z.B*z.X-z.C),p.O)));
    }
    private static (string Rule,(long X,long Y)[] Points) IgRegionData(P p)
    {
        long a=p.A,b=p.B,c=p.C;
        return p.M switch
        {
            0=>($"|x−y|{IgSign(p.O)}{a}",[(0,0),(a,0),(a+1,0)]),
            1=>($"|x+{b}y|{IgSign(p.O)}{c}",[(0,0),(c,0),(c+1,0)]),
            2=>($"|{a}x−y|{IgSign(p.O)}(-{c})",[(0,0),(1,a),(0,c)]),
            3=>($"|x+y|{IgSign(p.O)}0",[(0,0),(a,-a),(a,b)]),
            _=>($"|y|{IgSign(p.O)}|x|",[(a,b),(a,-a),(0,c)])
        };
    }
    private static string IgRegionPrompt(P p)
    {
        var z=IgRegionData(p);
        return $"للمتباينة {z.Rule}، اختبر النقاط بالترتيب {string.Join("، ",z.Points.Select(t=>$"({t.X},{t.Y})"))}. اكتب 1 لكل نقطة تحققها و0 خلاف ذلك، ثم رمز نوع المنطقة: 0 خالية، 1 المستوى كله، 2 شريط، 3 خارج شريط، 4 مستقيم، 5 المستوى دون مستقيم، 6 قطاعان رأسيان، 7 قطاعان أفقيان. افصل القيم بفواصل؛ ارسم وبرر مع المعلم.";
    }
    private static int IgRegionClass(P p)
    {
        if(p.M==4)return p.O>=2?6:7;
        if(p.M==2)return p.O>=2?1:0;
        if(p.M==3)return p.O switch{0=>0,1=>4,2=>5,_=>1};
        return p.O>=2?3:2;
    }
    private static bool IgRegionMember(P p,long x,long y)
    {
        long left=p.M switch{0=>Math.Abs(x-y),1=>Math.Abs(x+p.B*y),2=>Math.Abs(p.A*x-y),3=>Math.Abs(x+y),_=>Math.Abs(y)};
        long right=p.M switch{0=>p.A,1=>p.C,2=>-p.C,3=>0,_=>Math.Abs(x)};
        return IgCompare(left,right,p.O);
    }
    private static long IgFloor(long n,long d)=>n>=0?n/d:-((-n+d-1)/d);
    private static (string Rule,(long X2,long Y)[] Points) IgPieceData(P p)
    {
        long a=p.A,b=p.B,c=p.C;
        return p.M switch
        {
            0=>($"y{IgSign(p.O)}⌊x⌋", [(-1,-1),(0,0),(2*a,a)]),
            1=>($"y{IgSign(p.O)}⌊x+{a}⌋", [(-2*a-1,-1),(-2*a,0),(2,b)]),
            2=>($"y{IgSign(p.O)}|⌊x⌋|+{b}",[(-1,b+1),(0,b),(2*a,a+b)]),
            _=>($"y{IgSign(p.O)}g(x)، حيث g(x)=|x+{a}| إذا x≤−{a}؛ −|x| إذا −{a}<x<{b}؛ |x−{c}| إذا x≥{b}",[(-2*a,0),(0,0),(2*b,Math.Abs(b-c))])
        };
    }
    private static long IgPieceTwice(P p,long x2)
    {
        if(p.M==0)return 2*IgFloor(x2,2);
        if(p.M==1)return 2*IgFloor(x2+2*p.A,2);
        if(p.M==2)return 2*(Math.Abs(IgFloor(x2,2))+p.B);
        if(x2<=-2*p.A)return Math.Abs(x2+2*p.A);
        if(x2<2*p.B)return -Math.Abs(x2);
        return Math.Abs(x2-2*p.C);
    }
    private static string IgPiecePrompt(P p)
    {
        var z=IgPieceData(p);
        return $"للمتباينة {z.Rule}، أوجد قيمة الحد عند كل مدخل ثم عضوية النقطة. النقاط بالترتيب {string.Join("، ",z.Points.Select(t=>$"({Num(t.X2,2)},{t.Y})"))}. أدخل قيم الحدود الثلاث ثم عضويات النقاط الثلاث (1 أو 0)، مفصولة بفواصل.";
    }
    private static string IgPieceSolve(P p)
    {
        var z=IgPieceData(p);return string.Join(",",z.Points.Select(t=>Num(IgPieceTwice(p,t.X2),2)))+","+string.Join(",",z.Points.Select(t=>IgBit(IgCompare(2*t.Y,IgPieceTwice(p,t.X2),p.O))));
    }
    private static bool IgPieceVerify(P p,string raw)
    {
        var q=raw.Split(',');if(q.Length!=6)return false;var z=IgPieceData(p);
        for(int i=0;i<3;i++)
        {
            var t=z.Points[i];long bound;
            // Direct definition of floor at rational inputs; test active branch.
            long n=t.X2+(p.M==1?2*p.A:0),floor=n/2;if(n<0&&n%2!=0)floor--;
            if(p.M==0||p.M==1)bound=2*floor;
            else if(p.M==2)bound=2*(Math.Abs(floor)+p.B);
            else bound=t.X2<=-2*p.A?Math.Abs(t.X2+2*p.A):t.X2<2*p.B?-Math.Abs(t.X2):Math.Abs(t.X2-2*p.C);
            if(!IgEqual(q[i],bound,2)||!IgEqual(q[i+3],IgBit(IgCompare(2*t.Y,bound,p.O))))return false;
        }
        return true;
    }
    private static (long A,long B,long C,long X,long Y,bool Min,string Context) IgModel(P p)
    {
        long a=p.A,b=p.B,x=p.C,y=p.D,c=a*x+b*y+(p.O%2==0?p.E:-Math.Min(p.E,b*y));
        bool min=p.M>=2;
        return (a,b,c,x,y,min,p.M switch{0=>"يشتري طالب قطعتين بسعرَي الوحدة المبينين",1=>"ينظم مركز فترتين تدريبيتين بمدتي الوحدة المبينتين",2=>"يكسب عامل من وظيفتين بمعدلَي الوحدة المبينين",_=>"تجمع لجنة نقاطًا من نشاطين بمعدلَي الوحدة المبينين"});
    }
    private static string IgContextPrompt(P p)
    {
        var z=IgModel(p);
        return $"{z.Context}: {z.A} و{z.B} لكل وحدة من x وy بالترتيب، والقيمة {(z.Min?"المطلوبة على الأقل":"المتاحة على الأكثر")} {z.C}. x وy عددان صحيحان غير سالبين. أدخل A,B,C في Ax+By {(z.Min?"≥":"≤")} C، ثم 1 إذا كان ({z.X},{z.Y}) ممكنًا أو 0، ثم {(z.Min?"أقل":"أكبر")} y صحيح ممكن عندما x={z.X}، مفصولة بفواصل.";
    }
    private static string IgContextSolve(P p)
    {
        var z=IgModel(p);long r=z.C-z.A*z.X;
        long y=z.Min?Math.Max(0,(r+z.B-1)/z.B):r/z.B;
        return Vec(z.A,z.B,z.C,IgBit(z.Min?z.A*z.X+z.B*z.Y>=z.C:z.A*z.X+z.B*z.Y<=z.C),y);
    }
    private static bool IgContextVerify(P p,string raw)
    {
        var z=IgModel(p);var q=raw.Split(',');if(q.Length!=5||!IgEqual(q[0],z.A)||!IgEqual(q[1],z.B)||!IgEqual(q[2],z.C)||!Rational(q[4],out long n,out long d)||d==0||n%d!=0)return false;
        long y=n/d;if(y<0||y>1000)return false;
        bool Fits(long k)=>z.Min?z.A*z.X+z.B*k>=z.C:z.A*z.X+z.B*k<=z.C;
        bool extreme=Fits(y)&&(z.Min?(y==0||!Fits(y-1)):!Fits(y+1));
        return extreme&&IgEqual(q[3],IgBit(Fits(z.Y)));
    }
    private static string IgPrompt(string f,P p)=>f switch{IgLinear=>IgLinePrompt(p),IgAbs=>IgAbsPrompt(p),IgRegions=>IgRegionPrompt(p),IgPiece=>IgPiecePrompt(p),_=>IgContextPrompt(p)};
    private static string IgSolve(string f,P p)=>f switch{IgLinear=>IgLineSolve(p),IgAbs=>IgAbsSolve(p),IgRegions=>Vec(IgRegionData(p).Points.Select(t=>(long)IgBit(IgRegionMember(p,t.X,t.Y))).Append(IgRegionClass(p)).ToArray()),IgPiece=>IgPieceSolve(p),_=>IgContextSolve(p)};
    private static bool IgVerify(string f,P p,string raw)
    {
        if(f==IgLinear)return IgLineVerify(p,raw);
        if(f==IgAbs)return IgAbsVerify(p,raw);
        if(f==IgPiece)return IgPieceVerify(p,raw);
        if(f==IgContext)return IgContextVerify(p,raw);
        var pts=IgRegionData(p).Points;
        var q=raw.Split(',');if(q.Length!=4)return false;
        for(int i=0;i<3;i++)
        {
            var t=pts[i];long v=p.M switch{0=>t.X-t.Y,1=>t.X+p.B*t.Y,2=>p.A*t.X-t.Y,3=>t.X+t.Y,_=>t.Y};
            long k=p.M switch{0=>p.A,1=>p.C,2=>-p.C,3=>0,_=>Math.Abs(t.X)};
            bool member=k<0?p.O>=2:IgCompare(v*v,k*k,p.O);
            if(!IgEqual(q[i],IgBit(member)))return false;
        }
        int cls=p.M switch{4=>p.O>=2?6:7,2=>p.O>=2?1:0,3=>p.O switch{0=>0,1=>4,2=>5,_=>1},_=>p.O>=2?3:2};
        return IgEqual(q[3],cls);
    }

    internal static Item Build(string f,Random random)
    {
        if(!Supports(f))throw new InvalidOperationException("Unsupported unit 02 family");
        var p=new Dictionary<string,int>{{"mode",random.Next(Modes(f))},{"a",random.Next(2,10)},{"b",random.Next(2,10)},{"c",random.Next(2,10)},{"d",random.Next(2,10)},{"e",random.Next(2,10)},{"g",random.Next(2,10)},{"op",random.Next(4)}};
        if(!Read(f,p,out var v))throw new InvalidOperationException("Invalid bounded parameters");
        string prompt;
        if(IsInequalityGraph(f))prompt=IgPrompt(f,v);
        else if(IsInverse(f))prompt=InvPrompt(f,v);
        else if(IsComposition(f))prompt=CompositionPrompt(f,v);
        else if(IsTransform(f))prompt=TrPrompt(f,v);
        else if(IsGraphAnalysis(f))prompt=GAPrompt(f,v);
        else if(IsSpecial(f))prompt=SpecialPrompt(f,v);
        else if(f is LinePoint or LineTwo or LineRelated)prompt=WriteLineData(f,v).Prompt;
        else if(f==LineContext)prompt=WritingContext(v).Prompt;
        else if(f==LineCrossing)prompt=CrossingData(v).Prompt;
        else if(f==DirectVariation)prompt=VariationData(v).Prompt;
        else if(f==SlopePoints){var z=SlopePointData(v);prompt=$"أوجد ميل المستقيم بين ({Num(z.X1,z.Scale)},{Num(z.Y1,z.Scale)}) و({Num(z.X2,z.Scale)},{Num(z.Y2,z.Scale)}). اكتب كسرًا دقيقًا أو غير معرف.";}
        else if(f==RateTable){var z=RateTableData(v);prompt=$"جدول (الزمن،القياس): {string.Join("، ",z.X.Zip(z.Y,(x,y)=>$"({x},{Num(y,z.Scale)})"))}. أوجد معدل التغير بين الزمنين {z.X[z.I]} و{z.X[z.J]}.";}
        else if(f==RateCompare)prompt=RateCompareData(v).Prompt;
        else if(f==SlopeEquation)prompt=$"أوجد ميل المستقيم {SlopeEquationData(v).Text}. اكتب كسرًا دقيقًا أو غير معرف.";
        else if(f==MissingCoordinate)prompt=MissingData(v).Prompt;
        else if(f==QuadraticRate)prompt=$"f(x)={v.A}x²+{v.B}x+{v.C}. أوجد {(v.M==0?"الميل بين":"ميول القواطع بين المدخلات المتتالية بدءًا من")} x={-v.D} {(v.M==0?$"وx={1-v.D}.":$"حتى x={3-v.D}، واكتب الميول الثلاثة مفصولة بفواصل.")}";
        else if(f==RateGeometry)prompt=RateGeometryData(v).Prompt;
        else if(f==LinearClass)prompt=$"هل {LinearClassData(v).Text} دالة خطية أو صيغة خطية؟ اكتب نعم أو لا، وبرر مع المعلم.";
        else if(f==StandardForm)prompt=$"حوّل {LinearStandard(v).Text} إلى Ax+By=C؛ أدخل A,B,C أعدادًا صحيحة أولية وA≥0.";
        else if(f==Intercepts){var z=LinearInterceptData(v);prompt=$"للمستقيم {z.A}x+({z.B})y={z.C}، اكتب قيمة المقطع x ثم y مفصولتين بفاصلة منقوطة. اكتب لا يوجد للمقطع غير الموجود. إذا انطبقا فاذكر نقطة ثانية للمعلم.";}
        else if(f==LinearContext)prompt=LinearContextData(v).Prompt;
        else if(f==LinearProperties)prompt=PropertyData(v).Prompt;
        else if(f==LinearZero)prompt=ZeroData(v).Prompt;
        else if(f==Relation){var(points,b)=RelationData(v);int scale=v.M>=6?10:1;prompt=$"العلاقة {string.Join("، ",points.Select(z=>$"({Num(z.X,scale)},{Num(z.Y,scale)})"))} والمجموعة المستهدفة {{{string.Join(",",b.Select(z=>Num(z,scale)))}}}. أدخل المجال والمدى ثم F,I,S مفصولة بفواصل منقوطة: المجال;المدى;F;I;S. اكتب عناصر كل مجموعة مفصولة بفواصل، و1 أو 0 للدالة والواحد لواحد والشمول (0 للتصنيفين إذا لم تكن دالة).";}
        else if(f==Equation){var z=EquationData(v);prompt=$"للعلاقة {z.Text} والمجموعة المستهدفة ℝ، أدخل المجال والمدى بترميز الفترات ثم F,I,S؛ افصل الحقول بفواصل منقوطة. استخدم 1 أو 0 للدالة والواحد لواحد والشمول. إن لم تكن دالة اكتب 0 للتصنيفين. استعمل [a,a] للنقطة المفردة وℝ لكل الحقيقية.";}
        else if(f==Evaluation){var z=EvalData(v);prompt=$"إذا f(x)={z.Rule}، أوجد f({z.Input}) بدقة.";}
        else if(f==Substitute){var z=SubData(v);prompt=$"إذا f(x)={z.Rule}، أوجد f({z.Input}) في الصورة Az²+Bz+C؛ أدخل A,B,C بالترتيب.";}
        else if(f==Domain){var z=DomainData(v);prompt=$"أوجد المجال الحقيقي للدالة f(x)={z.Expression} بترميز الفترات والاتحاد، أو ℝ.";}
        else if(f==Piecewise){var z=PieceData(v);prompt=$"الدالة متعددة التعريف f(x): {z.Rule}. أوجد f({z.X}) بالضبط.";}
        else if(f==Interval){prompt=$"اكتب مجموعة الأعداد الحقيقية التي تحقق {IntervalData(v).Rule} بترميز الفترات.";}
        else if(f==Discrete){prompt=DiscreteData(v).Prompt;}
        else if(f==Difference){var z=DiffData(v);prompt=v.M==5?$"f(x)={z.Rule}. بسّط (f(a+h)−f(a))/h حيث h≠0 إلى Aa+Bh+C؛ أدخل A,B,C.":z.Degree==0?$"f(x)={z.Rule}. أوجد (f(a+h)−f(a))/h حيث h≠0.":$"f(x)={z.Rule}. بسّط حاصل الفرق (f(a+h)−f(a))/h حيث h≠0. أدخل معاملات الحدود بالترتيب {string.Join("، ",Enumerable.Range(0,z.Degree).Select(k=>$"a^{z.Degree-1-k}h^{k}"))} مفصولة بفواصل.";}
        else if(f==Context)prompt=ContextData(v).Prompt;
        else if(f==GraphTruth)prompt=GraphData(v).Prompt;
        else if(f==ContextDomain)prompt=ContextDomainData(v).Prompt+" اكتب المجال بالفترات.";
        else if(f==GeometryModel)prompt=GeometryData(v).Prompt;
        else if(f is RationalSub or RadicalSub or RationalDiff or RadicalDiff or SymbolicDiff)prompt=ExtraSymbolic(f,v).Prompt;
        else prompt=TruthPrompt(v);
        return new(f,prompt,"حدد المدخلات والمخرجات والقيود الأصلية؛ تحقق من التعويض أو شمول الحدود. برّر الرسم والإنشاءات المفتوحة مع المعلم.",AssessmentItemType.ShortAnswer,p);
    }
    internal static string Solve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!Read(f,p,out var v))throw new InvalidOperationException("Invalid unit 02 parameters");
        if(IsInequalityGraph(f))return IgSolve(f,v);
        if(IsInverse(f))return InvSolve(f,v);
        if(IsComposition(f))return CompositionSolve(f,v);
        if(IsTransform(f))return TrSolve(f,v);
        if(IsGraphAnalysis(f))return GASolve(f,v);
        if(IsSpecial(f))return SpecialSolve(f,v);
        if(f is LinePoint or LineTwo or LineRelated){var z=WriteLineData(f,v);return Num(z.MN,z.MD)+","+Num(z.Y1*z.MD-z.MN*z.X1,z.MD*z.Scale);}
        if(f==LineContext){var z=WritingContext(v);return Num(z.M,z.D)+","+Num(z.B,z.D)+","+Num(z.M*z.X+z.B,z.D);}
        if(f==LineCrossing){var z=CrossingData(v);return Num(z.B2-z.B1,z.M1-z.M2);}
        if(f==DirectVariation){var z=VariationData(v);return v.M==0?Num(z.KNum,z.KDen):Num(z.KNum*z.TargetX,z.KDen);}
        if(f==SlopePoints){var z=SlopePointData(v);return z.X2==z.X1?"غير معرف":Num(z.Y2-z.Y1,z.X2-z.X1);}
        if(f==RateTable){var z=RateTableData(v);return Num(z.Y[z.J]-z.Y[z.I],z.Scale*(z.X[z.J]-z.X[z.I]));}
        if(f==RateCompare){var z=RateCompareData(v);return string.Join(",",z.N.Select(n=>Num(n,z.D)));}
        if(f==SlopeEquation){var z=SlopeEquationData(v);return z.B==0?"غير معرف":Num(-z.A,z.B);}
        if(f==MissingCoordinate)return Num(MissingData(v).Answer);
        if(f==QuadraticRate)return Vec(QuadraticRates(v));
        if(f==RateGeometry){var z=RateGeometryData(v);return Num(z.N,z.D);}
        if(f==LinearClass)return LinearClassData(v).Linear?"نعم":"لا";
        if(f==StandardForm)return Vec(StandardTriple(v));
        if(f==Intercepts)return InterceptAnswer(v);
        if(f==LinearContext){var z=LinearContextData(v);return z.Values.Length==1?Num(z.Values[0],z.Den):Vec(ContextValues(v));}
        if(f==LinearProperties)return PropertyData(v).Answer;
        if(f==LinearZero){var z=ZeroData(v);return Num(z.N,z.D);}
        if(f==Relation){var z=RelationResult(v);int scale=v.M>=6?10:1;return $"{string.Join(",",z.D.Select(q=>Num(q,scale)))};{string.Join(",",z.R.Select(q=>Num(q,scale)))};{z.F};{z.I};{z.S}";}
        if(f==Equation){var z=EquationData(v);return $"{z.D};{z.R};{z.F};{z.I};{z.S}";}
        if(f==Evaluation){var z=EvalData(v);return Num(z.N,z.D);}
        if(f==Substitute)return Vec(SubData(v).Coeff);
        if(f==Domain)return DomainData(v).Set;
        if(f==Piecewise){var z=PieceData(v);return Num(z.N,z.D);}
        if(f==Interval)return IntervalData(v).Set;
        if(f==Discrete)return Vec(DiscreteData(v).Coeff);
        if(f==Difference)return Vec(DiffData(v).Coeff);
        if(f==Context){var z=ContextData(v);return Num(z.N,z.D);}
        if(f==GraphTruth)return GraphData(v).Answer;
        if(f==ContextDomain)return ContextDomainData(v).Set;
        if(f==GeometryModel){var z=GeometryData(v);return Num(z.N,z.D)+";"+z.Domain;}
        if(f is RationalSub or RadicalSub or RationalDiff or RadicalDiff or SymbolicDiff)
        {var z=ExtraSymbolic(f,v);return Vec(z.Coeff)+(z.Domain is null?"":";"+z.Domain);}
        return TruthValue(v)?"صحيح":"خطأ";
    }
    private static bool PolynomialEquals(string[] coeff,int start,int length,Func<int,long> expected)
    {
        for(int x=-length;x<=length;x++)
        {
            System.Numerics.BigInteger sum=0,den=1;
            for(int i=0;i<length;i++)
            {
                if(!Rational(coeff[start+i],out long n,out long d))return false;
                sum=sum*d+(System.Numerics.BigInteger)n*Pow(x,length-1-i)*den;den*=d;
            }
            if(sum!=expected(x)*den)return false;
        }
        return true;
    }
    private static bool VerifyRationalSub(P p,string[] parts)
    {
        if(parts.Length!=2)return false;
        var xs=parts[0].Split(',');int a=p.A,b=p.B,c=p.C,g=p.G,k=p.O%2==0?p.D:-p.D,t=p.E;
        int Input(int z)=>k*z+t;
        bool coefficients=p.M switch
        {
            0=>xs.Length==4&&PolynomialEquals(xs,0,2,z=>a*Input(z)+b)&&PolynomialEquals(xs,2,2,z=>Input(z)-c),
            1=>xs.Length==5&&PolynomialEquals(xs,0,2,z=>a*Input(z)+b)&&PolynomialEquals(xs,2,3,z=>(Input(z)+c)*(Input(z)+g)),
            2=>xs.Length==7&&PolynomialEquals(xs,0,4,z=>a*Pow(Input(z),3))&&PolynomialEquals(xs,4,3,z=>(Input(z)+c)*(Input(z)-g)),
            3=>xs.Length==4&&Eq(xs[0],a)&&Eq(xs[1],b)&&PolynomialEquals(xs,2,2,z=>c*Input(z)+g),
            _=>xs.Length==4&&Eq(xs[0],b-a)&&Eq(xs[1],c)&&PolynomialEquals(xs,2,2,z=>Input(z))
        };
        if(!coefficients)return false;
        (long N,long D)[] roots=p.M switch
        {
            0=>[(c-t,k)],1=>[(-c-t,k),(-g-t,k)],2=>[(-c-t,k),(g-t,k)],
            3=>[(-c*t-g,c*k)],_=>[(-t,k)]
        };
        return UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(roots,(n,d)=>{
            var input=k*n+t*d;
            return p.M switch {0=>input!=c*d,1=>input!=-c*d&&input!=-g*d,
                2=>input!=-c*d&&input!=g*d,3=>c*input!=-g*d,_=>!input.IsZero};
        },parts[1]);
    }
    private static bool VerifyRadicalSub(P p,string[] parts)
    {
        var xs=parts[0].Split(',');int a=p.A,b=p.B,k=p.O%2==0?p.D:-p.D,t=p.E;
        if(p.M==0)
        {
            return parts.Length==2&&xs.Length==4&&Eq(xs[0],a)&&PolynomialEquals(xs,1,3,z=>Pow(k*z+t,2)-b*b)&&
                UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(new (long N,long D)[]{(-b-t,k),(b-t,k)},(n,d)=>{var u=k*n+t*d;return u*u>=b*b*d*d;},parts[1]);
        }
        if(parts.Length!=1)return false;
        if(p.M==2)return xs.Length==1&&Eq(xs[0],a*Math.Abs(k*k));
        return xs.Length==3&&Eq(xs[0],p.M==1?a*b:a)&&PolynomialEquals(xs,1,2,z=>k*z+t);
    }
    private static bool VerifySymbolicInput(P p,string[] xs)
    {
        int n=p.M==0?0:p.M==1?1:p.M==2?2:p.M==3?3:p.M==4?5:2;
        long coefficient=p.O%2==0?p.A:-p.A;
        bool shifted=p.G%2==1;
        int expectedCount=p.M==5?(shifted?6:3):n==0?1:shifted?n+2:2;
        if(xs.Length!=expectedCount)return false;
        for(int a=-3;a<=3;a++)
        for(int h=0;h<=2;h++)
        {
            long x=shifted?a+h:a;
            long actual=p.M==5?coefficient*x*x+p.B*x+p.C:n==0?coefficient+p.C:coefficient*Pow(x,n)+p.C;
            long[] monomials=p.M==5?(shifted?new long[]{a*a,a*h,h*h,a,h,1}:new long[]{a*a,a,1}):
                n==0?new long[]{1}:shifted?Enumerable.Range(0,n+1).Select(i=>Pow(a,n-i)*Pow(h,i)).Append(1L).ToArray():new long[]{Pow(a,n),1};
            System.Numerics.BigInteger sum=0,den=1;
            for(int i=0;i<xs.Length;i++)
            {
                if(!Rational(xs[i],out long k,out long d))return false;
                sum=sum*d+(System.Numerics.BigInteger)k*monomials[i]*den;den*=d;
            }
            if(sum!=actual*den)return false;
        }
        return true;
    }
    private static bool VerifyDifferenceForm(string f,P p,string[] xs)
    {
        if(f==SymbolicDiff)return VerifySymbolicInput(p,xs);
        if(f==RadicalDiff)
        {
            // At a=9-b and h=7, the two radicals are exactly 3 and 4.
            // Rationalization and the specified original shift determine A,B.
            return xs.Length==2&&Eq(xs[1],p.B)&&Eq(xs[0],p.M==0?p.A*(4-3):p.A);
        }
        if(p.M>=6)
        {
            if(p.M==6)return xs.Length==2&&Eq(xs[1],p.B)&&Eq(xs[0],-p.A);
            return xs.Length==3&&Eq(xs[1],p.B)&&Eq(xs[2],p.C)&&Eq(xs[0],-p.A);
        }
        if(xs.Length!=2||!Eq(xs[1],p.B))return false;
        if(p.M<=1)
        {
            int x=p.B+2,h=1;
            long den0=p.M==0?x+p.B:p.B-x,den1=p.M==0?x+h+p.B:p.B-x-h;
            // Direct original rational subtraction after common denominator.
            return Eq(xs[0],p.A*(den0-den1),h);
        }
        return Eq(xs[0],p.A);
    }
    private static bool VerifyDomain(P p,string s)
    {
        long a=p.A,b=p.B,c=p.C;
        (long N,long D)[] roots=p.M switch
        {
            0=>[(0,1),(a,1)],1=>[(-a,1),(-a-b,1)],2=>[(a,1)],
            3 or 4 or 5=>[(-a,1),(a,1)],6=>[(-a,1)],7=>[(0,1),(-c,1)],
            9=>[(-a,1),(-a-b,1),(c,1)],10=>[(-a,1),(c,1)],11=>[(-a,1),(a,1)],_=>[]
        };
        return UaeG11U01L06CompoundInequalities.VerifyIntervalPredicate(roots,(n,d)=>p.M switch
        {
            0=>!n.IsZero&&n!=a*d,
            1=>n!=-a*d&&n!=(-a-b)*d,
            2=>n>=a*d,
            3=>n*n<=a*a*d*d,
            4=>n*n>=a*a*d*d,
            5=>n*n>a*a*d*d,
            6=>n>-a*d,
            7=>!n.IsZero&&n!=-c*d,
            9=>n!=-a*d&&n!=(-a-b)*d&&n!=c*d,
            10=>n!=-a*d&&n!=c*d,
            11=>n*n!=a*a*d*d,
            _=>true
        },s);
    }
    internal static bool Verify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!Read(f,p,out var v)||string.IsNullOrWhiteSpace(raw)||raw.Length>512)return false;
        string s=Normalize(raw);var parts=s.Split(';');
        if(IsInequalityGraph(f))return IgVerify(f,v,s);
        if(IsInverse(f))return InvVerify(f,v,s);
        if(IsComposition(f))return CompositionVerify(f,v,s);
        if(IsTransform(f))return TrVerify(f,v,s);
        if(IsGraphAnalysis(f))return GAVerify(f,v,s);
        if(IsSpecial(f))return SpecialVerify(f,v,s);
        if(f is LinePoint or LineTwo or LineRelated)return VerifyWrittenLine(f,v,s);
        if(f==LineContext)return VerifyWritingContext(v,s);
        if(f==LineCrossing){var z=CrossingData(v);return Rational(s,out long n,out long d)&&d!=0&&(System.Numerics.BigInteger)(z.M1-z.M2)*n==(System.Numerics.BigInteger)(z.B2-z.B1)*d;}
        if(f==DirectVariation){var z=VariationData(v);if(!Rational(s,out long n,out long d)||d==0)return false;return (System.Numerics.BigInteger)n*z.KDen*z.KnownX==(System.Numerics.BigInteger)d*z.KnownYNum*(v.M==0?1:z.TargetX);}
        if(f==SlopePoints){var z=SlopePointData(v);return z.X2==z.X1?s=="غيرمعرف":Eq(s,z.Y2-z.Y1,z.X2-z.X1);}
        if(f==RateTable){var z=RateTableData(v);return Eq(s,z.Y[z.J]-z.Y[z.I],z.Scale*(z.X[z.J]-z.X[z.I]));}
        if(f==RateCompare){var z=RateCompareData(v);var q=s.Split(',');return q.Length==z.N.Length&&q.Select((x,i)=>Eq(x,z.N[i],z.D)).All(x=>x);}
        if(f==SlopeEquation){var z=SlopeEquationData(v);return z.B==0?s=="غيرمعرف":Eq(s,-z.A,z.B);}
        if(f==MissingCoordinate){var z=MissingData(v);if(!Rational(s,out long n,out long d))return false;
            return v.M==1?(z.Y2-z.Y1)*z.D*d==z.N*(n-z.X1*d):(n-z.Y1*d)*z.D==z.N*(z.X2-z.X1)*d;}
        if(f==QuadraticRate){var q=s.Split(',');int count=v.M==0?1:3;return q.Length==count&&Enumerable.Range(0,count).All(i=>Eq(q[i],Quad(v,-v.D+i+1)-Quad(v,-v.D+i)));}
        if(f==RateGeometry){var z=RateGeometryData(v);return Eq(s,z.N,z.D);}
        if(f==LinearClass)return s==(LinearClassData(v).Linear?"نعم":"لا");
        if(f==StandardForm)
        {
            var z=LinearStandard(v);var q=s.Split(',');
            if(q.Length!=3||q.Any(x=>!long.TryParse(x,out _)))return false;
            long a=long.Parse(q[0]),b=long.Parse(q[1]),c=long.Parse(q[2]);
            return a is >0 and <=1000000&&b is >=-1000000 and <=1000000&&c is >=-1000000 and <=1000000&&Common(Common(a,b),c)==1&&a*z.B==b*z.A&&a*z.C==c*z.A;
        }
        if(f==Intercepts)
        {
            var(a,b,c)=LinearInterceptData(v);if(parts.Length!=2)return false;
            return (a==0?parts[0]=="لايوجد":Eq(parts[0],c,a))&&(b==0?parts[1]=="لايوجد":Eq(parts[1],c,b));
        }
        if(f==LinearContext){var z=LinearContextData(v);return z.Values.Length==1?Eq(s,z.Values[0],z.Den):Vector(s,ContextValues(v));}
        if(f==LinearProperties)return s==PropertyData(v).Answer;
        if(f==LinearZero){var z=ZeroData(v);return Eq(s,z.N,z.D);}
        if(f==Relation)
        {
            var(points,b)=RelationData(v);
            bool function=points.All(q=>points.All(r=>q.X!=r.X||q.Y==r.Y));
            bool injective=function&&points.All(q=>points.All(r=>q.Y!=r.Y||q.X==r.X));
            bool onto=function&&b.All(y=>points.Any(q=>q.Y==y));
            int scale=v.M>=6?10:1;
            return parts.Length==5&&SetEqual(parts[0],points.Select(q=>q.X),scale)&&SetEqual(parts[1],points.Select(q=>q.Y),scale)&&
                Eq(parts[2],function?1:0)&&Eq(parts[3],injective?1:0)&&Eq(parts[4],onto?1:0);
        }
        if(f==Equation)
        {
            var z=EquationData(v);return parts.Length==5&&UaeG11U01L06CompoundInequalities.EquivalentInterval(z.D,parts[0])&&
                UaeG11U01L06CompoundInequalities.EquivalentInterval(z.R,parts[1])&&Eq(parts[2],z.F)&&Eq(parts[3],z.I)&&Eq(parts[4],z.S);
        }
        if(f==Domain)return VerifyDomain(v,s);
        if(f==Interval)return UaeG11U01L06CompoundInequalities.EquivalentInterval(IntervalData(v).Set,s);
        if(f==Evaluation){var z=EvalData(v);return Eq(s,z.N,z.D);}
        if(f==Piecewise){var z=PieceData(v);return Eq(s,z.N,z.D);}
        if(f==Substitute)
        {
            var xs=s.Split(',');if(xs.Length!=3||xs.Any(x=>!Rational(x,out _,out _)))return false;
            int k=v.O%2==0?v.D:-v.D,t=v.M==0?0:v.E;
            // A quadratic identity is determined by three distinct exact points.
            // Compare submitted coefficients to original composition at z=0,1,-1.
            foreach(int z in new[]{0,1,-1})
            {
                Rational(xs[0],out long a,out long b);Rational(xs[1],out long c,out long d);Rational(xs[2],out long e,out long g);
                var input=k*z+t;long y=(long)v.A*input*input-v.B*input+v.C;
                System.Numerics.BigInteger den=(System.Numerics.BigInteger)b*d*g;
                if((System.Numerics.BigInteger)a*d*g*z*z+(System.Numerics.BigInteger)c*b*g*z+(System.Numerics.BigInteger)e*b*d!=y*den)return false;
            }
            return true;
        }
        if(f==Discrete)return Vector(s,DiscreteData(v).Coeff);
        if(f==Difference)
        {
            var z=DiffData(v);var xs=s.Split(',');if(xs.Length!=z.Coeff.Length||xs.Any(x=>!Rational(x,out _,out _)))return false;
            // Compare the submitted polynomial to f(a+h)-f(a) at
            // enough exact distinct ratios a/h, with h=1.
            int degree=z.Degree;long factor=v.O%2==0?v.A:-v.A;
            for(int a=-3;a<=3;a++)
            {
                System.Numerics.BigInteger sum=0,den=1;
                for(int i=0;i<xs.Length;i++)
                {
                    Rational(xs[i],out long n,out long d);
                    long monomial=v.M==5?(i==0?a:1):Pow(a,Math.Max(0,degree-1-i));
                    sum=sum*d+(System.Numerics.BigInteger)n*monomial*den;den*=d;
                }
                long expected=degree==0?0:factor*(Pow(a+1,degree)-Pow(a,degree))+(v.M==5?v.B:0);
                if(sum!=expected*den)return false;
            }
            // In the mixed quadratic case, h=1 alone cannot distinguish
            // the h coefficient from the constant. Check h=2 independently.
            if(v.M==5&&!Vector(s,2*factor,factor,v.B))return false;
            return true;
        }
        if(f==Context){var z=ContextData(v);return Eq(s,z.N,z.D);}
        if(f==GraphTruth)return s==GraphData(v).Answer;
        if(f==ContextDomain)return UaeG11U01L06CompoundInequalities.EquivalentInterval(ContextDomainData(v).Set,s);
        if(f==GeometryModel){var z=GeometryData(v);return parts.Length==2&&Eq(parts[0],z.N,z.D)&&UaeG11U01L06CompoundInequalities.EquivalentInterval(z.Domain,parts[1]);}
        if(f==RationalSub)return VerifyRationalSub(v,parts);
        if(f==RadicalSub)return VerifyRadicalSub(v,parts);
        if(f is RationalDiff or RadicalDiff or SymbolicDiff)return parts.Length==1&&VerifyDifferenceForm(f,v,parts[0].Split(','));
        return TruthValue(v)?s is "صحيح" or "صح":s is "خطأ" or "خطا";
    }
}
