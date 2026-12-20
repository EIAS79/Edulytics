namespace Edulytics.Services.Mathematics;

// Only the given mathematical objects are projected here. No answer slots,
// classifications, fitted models, or grader output are sent to the renderer.
public sealed record UaeG11VisualCurve(Func<double, double> Evaluate, double[] ExcludedX, string Label = "");
public sealed record UaeG11VisualPoint(double X, double Y);
public sealed record UaeG11VisualCircle(double X, double Y, double Diameter, bool ShowGivenLabels=true);
public sealed record UaeG11VisualSpec(
    string Label, double XMin, double XMax, UaeG11VisualCurve[] Curves,
    UaeG11VisualPoint[] Points, UaeG11VisualCircle? Circle = null, UaeG11VisualDiagram? Diagram = null);

public static class UaeG11PracticeVisualData
{
    public static UaeG11VisualSpec? Describe(string family, IReadOnlyDictionary<string, int> parameters)
        => UaeG11Unit3SystemsQuestions.DescribePracticeVisual(family, parameters);
}

internal static partial class UaeG11Unit3SystemsQuestions
{
    private static double VisualPolynomial(long[] coefficients, double x)
    {
        double y = 0;
        for (int i = coefficients.Length - 1; i >= 0; --i)
            y = y * x + coefficients[i];
        return y;
    }

    private static UaeG11VisualCurve VisualCurve(Func<double, double> evaluate, double[]? excluded = null, string label = "")
        => new(evaluate, excluded ?? [], label);

    private static UaeG11VisualSpec VisualGraph(string label, double xmin, double xmax, params UaeG11VisualCurve[] curves)
        => new(label, xmin, xmax, curves, []);

    private static double[] VisualLinearPoles(PfFactor[] factors)
        => factors.Where(f => f.P.Length == 2).Select(f => -(double)f.P[0] / f.P[1]).Distinct().Order().ToArray();

    private static UaeG11VisualSpec VisualPolynomialGraph(long[] p, double xmin = -8, double xmax = 8)
        => VisualGraph("التمثيل البياني لكثيرة الحدود المعطاة", xmin, xmax, VisualCurve(x => VisualPolynomial(p, x)));

    private static UaeG11VisualSpec VisualScatter(long[] x, long[] y)
        => new("النقاط المعطاة دون خط الانحدار", x.Min() - 1, x.Max() + 1, [],
            x.Select((v, i) => new UaeG11VisualPoint(v, y[i])).ToArray());

    internal static UaeG11VisualSpec? DescribePracticeVisual(string family, IReadOnlyDictionary<string, int> parameters)
    {
        if (GeomValid(family, parameters)) return DescribeGeometryPracticeVisual(family,parameters);
        if (!PfRead(parameters, out var d)) return null;

        switch (family)
        {
            case PfPrefix + "circle_standard":
            {
                int h = PfNum(d, 270, -9, 9), k = PfNum(d, 271, -9, 9), r = PfNum(d, 272, 2, 12);
                return new("دائرة بالمركز والقطر المعطيين", Math.Min(0, h-r)-2, Math.Max(0, h+r)+2,
                    [], [], new(h, k, 2*r));
            }
            case PfPrefix + "graph_features":
            {
                var g = PfGraph(d);
                return VisualGraph("الدالة النسبية المعطاة", -10, 10,
                    VisualCurve(x => g.Slope*x+g.Intercept+g.A/(x-g.U)+g.B/(x+g.V), [-g.V, g.U]));
            }
            case PfPrefix + "end_behavior":
            {
                int u=PfNum(d,250,1,5),v=PfNum(d,251,1,5),a=PfNonzero(d,252),b=PfNonzero(d,253),q=d.Mode%3==0?0:PfNonzero(d,254);
                return VisualGraph("منحنى الدالة النسبية المعطاة", -15, 15,
                    VisualCurve(x => q+a/(x-u)+b/Math.Pow(x+v,2), [-v,u]));
            }
            case PfPrefix + "decomposition":
            case PfPrefix + "identity_check":
            {
                var e=PfMake(d);
                return VisualGraph("منحنى الكسر الجبري الأصلي", -8, 8,
                    VisualCurve(x => VisualPolynomial(e.Numerator,x)/(d.Den*VisualPolynomial(e.Denominator,x)), VisualLinearPoles(e.Factors)));
            }
            case PfPrefix + "rational_sum":
            {
                var s=PfSum(d);
                return VisualGraph("منحنى مجموع الكسرين المعطيين", -10, 10,
                    VisualCurve(x => s.A/((x-s.U)*(x+s.V))+(s.B*x+s.C)/(x+s.V), [-s.V,s.U]));
            }
            case PfPrefix + "sine_model":
            {
                var s=PfSine(d);
                return VisualGraph("موجات جيبية بالترددات المعطاة",0,2d/s.F1,
                    new[]{s.F1,s.F2,s.F3}.Select(f=>VisualCurve(x=>s.A/10d*Math.Sin(2*Math.PI*f*x), label: $"{f} هرتز")).ToArray());
            }
            case PgPrefix + "graph_analysis":
            case PgPrefix + "root_multiplicity":
            case PgPrefix + "construct_polynomial":
                return VisualPolynomialGraph(PgFactor(d).P,-6,6);
            case PgPrefix + "power_transform":
            {
                int n=2+d.Mode%4,h=PfNum(d,620,-4,4),k=PfNum(d,621,-6,6),a=PfNonzero(d,622);
                return VisualGraph("الدالة الأصلية والدالة المحولة",h-3,h+3,
                    VisualCurve(x=>Math.Pow(x,n),label:"y=x^n"), VisualCurve(x=>a*Math.Pow(x-h,n)+k,label:"f(x)"));
            }
            case PgPrefix + "turning_points":
            {
                int a=PfNonzero(d,640),h=PfNum(d,641,-3,3),k=PfNum(d,642,-5,5),r=PfNum(d,643,1,3);
                return VisualGraph("منحنى كثيرة الحدود المعطاة", h-r-1,h+r+1,
                    VisualCurve(x => d.Mode%3 switch
                    {
                        0 => a*Math.Pow(x-h,2)+k,
                        1 => a*(Math.Pow(x-h,3)-3*r*r*(x-h))+k,
                        _ => a*Math.Pow(Math.Pow(x-h,2)-r*r,2)+k
                    }));
            }
            case PgPrefix + "root_location":
            case PgPrefix + "graphical_equation":
            {
                var e=PgRadical(d);
                // The second prompt explicitly permits plotting the difference.
                return VisualPolynomialGraph(e.P,Math.Min(0,e.H-4), Math.Max(e.H+4,(e.IntegerRoot??e.H)+2));
            }
            case PgPrefix + "regression":
            {
                var z=PgReg(d);
                return VisualScatter(z.X,z.Y);
            }
            case PgPrefix + "log_regression":
            {
                var z=PgLogReg(d);
                return VisualScatter(z.X.Select(k=>1L<<(int)k).ToArray(),z.Y);
            }
            case PgPrefix + "review_five_number":
            case PgPrefix + "review_stddev":
            {
                // Raw observations only; no computed summary statistics.
                var values=PgReviewData(d);
                return new("البيانات المعطاة",0,values.Length+1,[],
                    values.Select((v,i)=>new UaeG11VisualPoint(i+1,v)).ToArray());
            }
            case PrPrefix + "power_profile":
            {
                var(a,p,q)=PrPower(d);
                double Eval(double x)
                {
                    if (x==0 && p<0 || x<0 && q%2==0) return double.NaN;
                    return a*(x<0 && p%2!=0?-1:1)*Math.Pow(Math.Abs(x),(double)p/q);
                }
                return VisualGraph("منحنى دالة القوة المعطاة",-5,5,VisualCurve(Eval,p<0?[0d]:[]));
            }
            case PrPrefix + "radical_domain_range":
            case PrPrefix + "radical_inequality_membership":
            {
                if(family.EndsWith("membership",StringComparison.Ordinal))
                {
                    var (a,h,k,b,_,pts)=PrIneq(d);
                    return new("الحد الجذري والنقاط المعطاة دون تظليل الحل",h-6,h+6,
                        [VisualCurve(x=>a*Math.Sqrt(b*(x-h))+k)],
                        pts.Select(p=>new UaeG11VisualPoint(p.X,p.Y)).ToArray());
                }
                var (ra,rb,rh,rk)=PrRad(d);
                return VisualGraph("منحنى الدالة الجذرية المعطاة",rh-6,rh+6,
                    VisualCurve(x=>ra*Math.Sqrt(rb*(x-rh))+rk));
            }
            case PrPrefix + "radical_equation_set":
            {
                var(mode,h,k)=PrEq(d);
                double xspan = mode==2?k*k*k+2:mode==0?k*k+2:6;
                return VisualGraph("طرفا المعادلة الجذرية المعطاة",h-xspan,h+xspan,
                    VisualCurve(x=>mode switch {0 or 1=>Math.Sqrt(x-h),2=>Math.Pow(Math.Abs(x-h),2d/3),3=>x-h,_=>Math.Abs(x-h)},label:"الطرف الأيسر"),
                    VisualCurve(x=>mode switch {1=>-k,2=>k*k,3=>Math.Sqrt(2*k*(x-h)-k*k),_=>k},label:"الطرف الأيمن"));
            }
            case PrPrefix + "radical_interval":
            {
                var(m,h,k)=PrInt(d);
                double span=m>=4?k*k*k+2:k*k+2;
                return VisualGraph("طرفا المتباينة دون تحديد مجموعة الحل",h-span,h+span,
                    VisualCurve(x=>m switch {1=>Math.Sqrt(h-x),4=>Math.Cbrt(x-h),5=>Math.Pow(Math.Abs(x-h),2d/3),_=>Math.Sqrt(x-h)},label:"الطرف الأيسر"),
                    VisualCurve(_=>m switch{1 or 3=>-k,5=>k*k,_=>k},label:"الطرف الأيمن"));
            }
            case RgPrefix + "reciprocal_profile":
            {
                var(a,h,k,_)=RgRec(d);
                return VisualGraph("الدالة النسبية المعطاة",h-8,h+8,VisualCurve(x=>a/(x-h)+k,[h]));
            }
            case RgPrefix + "rational_factor_features":
            {
                var(r,p,q,c)=RgFactors(d);
                var numerator=RfPoly(r,p,c);var denominator=RfPoly(r,q,1);
                return VisualGraph("الكسر الأصلي مع احترام نقاط عدم التعريف",-9,9,
                    VisualCurve(x=>VisualPolynomial(numerator,x)/VisualPolynomial(denominator,x),r.Where((_,i)=>q[i]>0).Select(v=>(double)v).ToArray()));
            }
            case RgPrefix + "rational_equation_set":
            {
                var(h,r,s,c,m)=RgEquation(d);
                int[] roots=m==0?[r,s]:m==1?[h,r]:m==2?[h,h]:[r,r];
                var numerator=RsAdd(RfPoly(roots,[1,1],1),[-(long)c*h,c]);
                return VisualGraph("طرفا المعادلة النسبية المعطاة",h-6,h+6,
                    VisualCurve(x=>VisualPolynomial(numerator,x)/(x-h),[h],"الطرف الأيسر"),VisualCurve(_=>c,label:"الطرف الأيمن"));
            }
            case RgPrefix + "polynomial_asymptote":
            {
                var(p,q,_)=RgAsym(d); double h=-q[0];
                return VisualGraph("الكسر الجبري الأصلي",h-10,h+10,
                    VisualCurve(x=>VisualPolynomial(p,x)/VisualPolynomial(q,x),[h]));
            }
            case RiPrefix + "nonlinear_sign_chart":
            {
                var z=RiMake(d);
                if(z.NoRoots) return VisualGraph("الدالة المعطاة دون تظليل الحل",-5,5,VisualCurve(x=>z.C*(x*x+1)));
                var p=RfPoly(z.Roots,z.P,z.C);var q=RfPoly(z.Roots,z.Q,1);
                return VisualGraph("الدالة المعطاة دون تظليل الحل",-9,9,
                    VisualCurve(x=>VisualPolynomial(p,x)/VisualPolynomial(q,x),z.Roots.Where((_,i)=>z.Q[i]>0).Select(v=>(double)v).ToArray()));
            }

            case PgPrefix + "interval_comparison":
            {
                int h=PfNum(d,710,1,6),u=PfNum(d,711,1,5),slot=d.Mode%4;
                var curves=new List<UaeG11VisualCurve>{
                    VisualCurve(x=>x*x+u),VisualCurve(x=>u*x),VisualCurve(x=>(x-u)/(x+1),[-1])};
                curves.Insert(slot,VisualCurve(x=>(x+u)/(x-h),[h]));
                return VisualGraph("الدوال الأربع على المجال المعطى",h,h+1,
                    curves.Select((c,i)=>c with {Label=(i+1).ToString()}).ToArray());
            }
            case PePrefix + "physical_root": return DescribePhysicalRootVisual(d);
            case PePrefix + "radical_substitution":
            {
                var e=PeRad(d);
                return VisualGraph("الدالة الجذرية المعطاة دون تحديد الجذور",0,Math.Max(12,Math.Max(e.R*e.R,e.S*e.S)/(double)e.K+2),
                    VisualCurve(x=>e.K*x-(e.R+e.S)*Math.Sqrt(e.K*x)+e.R*e.S));
            }
            case ZrNextPrefix + "rational_actual_set":
                return VisualPolynomialGraph(ZrActualPoly(d),-9,9);
            case NrPrefix + "nth_root_real_count":
            {
                var(n,b)=NrCount(d);
                return VisualGraph("طرفا المعادلة المعطاة",-5,5,
                    VisualCurve(x=>Math.Pow(x,n),label:"الطرف الأيسر"),
                    VisualCurve(_=>b,label:"الطرف الأيمن"));
            }
            case RqPrefix + "affine_nth_root_equation":
            {
                var(n,a,b,c,k,_)=RqAffine(d);
                double Root(double x)
                {
                    double v=a*x+b;
                    if(v<0 && n%2==0)return double.NaN;
                    return c*Math.Sign(v)*Math.Pow(Math.Abs(v),1d/n);
                }
                double span=Math.Max(8,Math.Pow(Math.Abs((double)k/c),n)/a+3);
                double center=-(double)b/a;
                return VisualGraph("طرفا المعادلة الجذرية المعطاة",center-span,center+span,
                    VisualCurve(Root,label:"الطرف الأيسر"),VisualCurve(_=>k,label:"الطرف الأيمن"));
            }
            case RqPrefix + "multiple_radical_equation":
            {
                var(h,p,q,m)=RqMulti(d);
                double A(double x)=>Math.Sqrt(x-h+p*p);
                double B(double x)=>Math.Sqrt(x-h+q*q);
                return VisualGraph("طرفا المعادلة الجذرية المعطاة",h-18,h+18,
                    VisualCurve(x=>m==0?A(x)+B(x):A(x),label:"الطرف الأيسر"),
                    VisualCurve(x=>m switch{0=>p+q,1=>-p-q-B(x),2=>Math.Sqrt(2*x-2*h+p*p),_=>p+q-B(x)},label:"الطرف الأيمن"));
            }
            case RqPrefix + "radical_interval_complete":
            {
                var(a,h,k,_)=RqInterval(d);
                double span=Math.Max(8,k*k/(double)Math.Abs(a)+2);
                return VisualGraph("طرفا المتباينة دون تحديد مجموعة الحل",h-span,h+span,
                    VisualCurve(x=>Math.Sqrt(a*(x-h)),label:"الطرف الأيسر"),
                    VisualCurve(_=>k,label:"الطرف الأيمن"));
            }
            default: return null;
        }
    }
}
