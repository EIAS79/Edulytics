using System.Globalization;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string RegPrefix="uae.g11.unified.u07.l07.";
    private const string RegFit=RegPrefix+"nonlinear_linearized_fit";
    private const string RegCompare=RegPrefix+"model_residual_comparison";
    private const string RegPolyCompare=RegPrefix+"polynomial_residual_comparison";
    private static bool NLRegSupports(string? f)=>f is RegFit or RegCompare or RegPolyCompare;
    private static bool NLRegValid(string f,IReadOnlyDictionary<string,int> p)=>NLRegSupports(f)&&p.Count==5
        &&new[]{"a","b","mode","noise","target"}.All(p.ContainsKey)
        &&p["a"] is >=2 and <=8&&p["b"] is >=2 and <=5&&p["mode"] is >=0 and <=5
        &&p["noise"] is >=1 and <=3&&p["target"] is >=7 and <=9;

    // Data displayed as integer hundredths; fit the displayed data, not hidden coefficients.
    private static double NLRegModel(int mode,double x,int a,int b)=>mode switch
    {
        0=>a*Math.Exp(b*x/10),
        1=>a+b*Math.Log(x),
        2=>a*Math.Pow(x,b/2.0),
        3=>Math.Pow(a+b*x/2,2),
        4=>100.0/(1+a*Math.Exp(-b*x/10)),
        _=>a+b*x
    };
    private static double[] NLRegData(IReadOnlyDictionary<string,int> p)
    {
        int[] noise=[-2,1,-1,2,-1,1];
        return Enumerable.Range(1,6).Select(i=>Math.Round(100*NLRegModel(p["mode"],i,p["a"],p["b"])+noise[i-1]*p["noise"],MidpointRounding.AwayFromZero)/100).ToArray();
    }
    private static (double[] X,double[] Y) NLRegTransform(double[] y,int mode)
    {
        double[] x=Enumerable.Range(1,6).Select(i=>(double)i).ToArray();
        return (mode is 1 or 2?x.Select(v=>Math.Log(v)).ToArray():x,mode switch
        {
            0 or 2=>y.Select(v=>Math.Log(v)).ToArray(),
            3=>y.Select(Math.Sqrt).ToArray(),
            4=>y.Select(v=>Math.Log(100/v-1)).ToArray(),
            _=>y
        });
    }
    private static (double M,double C) NLRegLine(double[] x,double[] y)
    {
        double xm=x.Average(),ym=y.Average();
        double m=x.Select((v,i)=>(v-xm)*(y[i]-ym)).Sum()/x.Sum(v=>(v-xm)*(v-xm));
        return (m,ym-m*xm);
    }
    private static double NLRegPredict(double x,double m,double c,int mode)
    {
        double v=m*(mode is 1 or 2?Math.Log(x):x)+c;
        return mode switch {0 or 2=>Math.Exp(v),3=>v*v,4=>100/(1+Math.Exp(v)),_=>v};
    }
    private static string NLRegRound(double x)=>Math.Round(x,5,MidpointRounding.AwayFromZero).ToString("F5",CultureInfo.InvariantCulture);
    private static string NLRegPrompt(string f,IReadOnlyDictionary<string,int> p)
    {
        string data=string.Join(", ",NLRegData(p).Select(v=>v.ToString("F2",CultureInfo.InvariantCulture)));
        string prefix=$"\u0644\u062f\u064a\u0646\u0627 x=1,2,3,4,5,6 \u0648\u0642\u064a\u0645 y=[{data}].";
        if(f==RegPolyCompare)
            return prefix+" احسب انحدار النماذج الخطية المحولة كما في الدرس: 0 أسي، 1 لوغاريتمي، 2 قوة، 3 مربع خطي، 4 لوجستي بسعة ثابتة 100 (فقط إذا 0<y<100 لكل القيم)، 5 خطي؛ وأضف 6 تربيعي، 7 تكعيبي، 8 درجة رابعة بالمربعات الصغرى. قارن SSE على مقياس y الأصلي، وأدخل رقم الأقل ثم SSE إلى خمس منازل، مفصولين بفاصلة.";
        if(f==RegCompare)
            return prefix+" \u0627\u062d\u0633\u0628 \u0627\u0646\u062d\u062f\u0627\u0631 \u0643\u0644 \u0646\u0645\u0648\u0630\u062c \u0639\u0644\u0649 \u0645\u0642\u064a\u0627\u0633\u0647 \u0627\u0644\u0645\u062d\u0648\u0644 \u062b\u0645 \u0623\u0639\u062f \u0627\u0644\u062a\u0648\u0642\u0639\u0627\u062a \u0625\u0644\u0649 \u0645\u0642\u064a\u0627\u0633 y \u0627\u0644\u0623\u0635\u0644\u064a. \u0642\u0627\u0631\u0646 \u0645\u062c\u0645\u0648\u0639 \u0645\u0631\u0628\u0639\u0627\u062a \u0627\u0644\u0628\u0648\u0627\u0642\u064a \u0644\u0644\u0646\u0645\u0627\u0630\u062c: 0 \u0623\u0633\u064a\u060c 1 \u0644\u0648\u063a\u0627\u0631\u064a\u062a\u0645\u064a\u060c 2 \u0642\u0648\u0629\u060c 3 \u0645\u0631\u0628\u0639 \u062e\u0637\u064a\u060c 4 \u0644\u0648\u062c\u0633\u062a\u064a \u0628\u0633\u0639\u0629 \u062b\u0627\u0628\u062a\u0629 100\u060c 5 \u062e\u0637\u064a. \u0627\u0643\u062a\u0628 \u0631\u0642\u0645 \u0627\u0644\u0646\u0645\u0648\u0630\u062c \u0627\u0644\u0623\u0642\u0644 \u062e\u0637\u0623 \u062b\u0645 \u0642\u064a\u0645\u0629 SSE \u0625\u0644\u0649 \u062e\u0645\u0633\u0629 \u0645\u0646\u0627\u0632\u0644 \u0639\u0634\u0631\u064a\u0629\u060c \u0645\u0641\u0635\u0648\u0644\u064a\u0646 \u0628\u0641\u0627\u0635\u0644\u0629. \u0627\u0633\u062a\u0628\u0639\u062f \u0627\u0644\u0644\u0648\u062c\u0633\u062a\u064a \u0625\u0630\u0627 \u062e\u0631\u062c\u062a \u0623\u064a y \u0639\u0646 (0,100).";
        string transform=p["mode"] switch {0=>"(X,Y)=(x,ln y)",1=>"(X,Y)=(ln x,y)",2=>"(X,Y)=(ln x,ln y)",3=>"(X,Y)=(x,sqrt(y))",4=>"(X,Y)=(x,ln(100/y-1))",_=>"(X,Y)=(x,y)"};
        return prefix+$" \u0627\u0633\u062a\u062e\u062f\u0645 \u0627\u0644\u062a\u062d\u0648\u064a\u0644 {transform}\u060c \u0648\u0623\u0648\u062c\u062f \u0627\u0646\u062d\u062f\u0627\u0631 \u0627\u0644\u0645\u0631\u0628\u0639\u0627\u062a \u0627\u0644\u0635\u063a\u0631\u0649 Y=mX+c. \u0623\u0648\u062c\u062f m \u062b\u0645 c \u062b\u0645 \u0627\u0644\u062a\u0648\u0642\u0639 \u0639\u0644\u0649 \u0627\u0644\u0645\u0642\u064a\u0627\u0633 \u0627\u0644\u0623\u0635\u0644\u064a \u0639\u0646\u062f x={p["target"]}\u060c \u0645\u0642\u0631\u0628\u0629 \u062c\u0645\u064a\u0639\u064b\u0627 \u0625\u0644\u0649 \u062e\u0645\u0633\u0629 \u0645\u0646\u0627\u0632\u0644 \u0639\u0634\u0631\u064a\u0629 \u0648\u0645\u0641\u0635\u0648\u0644\u0629 \u0628\u0641\u0648\u0627\u0635\u0644. \u0644\u0627 \u062a\u0642\u0631\u0628 \u0627\u0644\u0642\u064a\u0645 \u0627\u0644\u0648\u0633\u064a\u0637\u0629.";
    }
    private static (int Mode,double Sse) NLRegWinner(double[] y,bool independent,bool expanded=false)
    {
        var result=new List<(int Mode,double Sse)>();
        for(int mode=0;mode<=5;mode++)
        {
            if(mode==4&&y.Any(v=>v<=0||v>=100))continue;
            var (x,t)=NLRegTransform(y,mode);
            double m,c;
            if(independent)
            {
                double n=x.Length,sx=x.Sum(),sy=t.Sum(),sxx=x.Sum(v=>v*v),sxy=x.Select((v,i)=>v*t[i]).Sum();
                m=(n*sxy-sx*sy)/(n*sxx-sx*sx);c=(sy-m*sx)/n;
            }
            else (m,c)=NLRegLine(x,t);
            double sse=y.Select((v,i)=>Math.Pow(v-NLRegPredict(i+1,m,c,mode),2)).Sum();
            result.Add((mode,sse));
        }
        if(expanded)for(int mode=6;mode<=8;mode++)result.Add((mode,NLRegPolynomialSse(y,mode-4,independent)));
        return result.OrderBy(x=>x.Sse).ThenBy(x=>x.Mode).First();
    }
    private static Item NLRegBuild(string f,Random random)
    {
        Dictionary<string,int> p;
        do
        {
            p=new(){{"a",random.Next(2,9)},{"b",random.Next(2,6)},{"mode",random.Next(6)},{"noise",random.Next(1,4)},{"target",random.Next(7,10)}};
            // Exclude model comparisons with nearly tied winners by selecting
            // only data where the rounded SSE winner is unambiguous.
        } while((f==RegCompare||f==RegPolyCompare)&&!NLRegUnique(NLRegData(p),f==RegPolyCompare));
        return new(f,NLRegPrompt(f,p),NLRegSolve(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static bool NLRegUnique(double[] y,bool expanded=false)
    {
        var errors=new List<double>();
        for(int mode=0;mode<=5;mode++)
        {
            if(mode==4&&y.Any(v=>v<=0||v>=100))continue;
            var (x,t)=NLRegTransform(y,mode);var (m,c)=NLRegLine(x,t);
            errors.Add(y.Select((v,i)=>Math.Pow(v-NLRegPredict(i+1,m,c,mode),2)).Sum());
        }
        if(expanded)for(int degree=2;degree<=4;degree++)errors.Add(NLRegPolynomialSse(y,degree,false));
        errors.Sort();return errors[1]-errors[0]>.00002;
    }
    private static string NLRegSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!NLRegValid(f,p))throw new InvalidOperationException("Invalid bounded nonlinear regression parameters.");
        double[] y=NLRegData(p);
        if(f==RegCompare||f==RegPolyCompare)
        {
            var v=NLRegWinner(y,false,f==RegPolyCompare);return $"{v.Mode},{NLRegRound(v.Sse)}";
        }
        int mode=p["mode"];var (x,t)=NLRegTransform(y,mode);var (m,c)=NLRegLine(x,t);
        return string.Join(",",NLRegRound(m),NLRegRound(c),NLRegRound(NLRegPredict(p["target"],m,c,mode)));
    }
    private static bool NLRegNumber(string s,double expected)
    {
        if(!decimal.TryParse(s,NumberStyles.AllowLeadingSign|NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out decimal v)
            ||Math.Abs(v)>100000000m||v*100000m!=decimal.Truncate(v*100000m))return false;
        return Math.Abs((double)v-expected)<=.000005000001;
    }
    private static bool NLRegVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!NLRegValid(f,p)||string.IsNullOrWhiteSpace(raw)||raw.Length>256)return false;
        string[] fields=CNLogNorm(raw).Trim('(',')').Split(',');
        double[] y=NLRegData(p);
        if(f==RegCompare||f==RegPolyCompare)
        {
            if(!NLRegUnique(y,f==RegPolyCompare))return false;
            var w=NLRegWinner(y,true,f==RegPolyCompare);
            return fields.Length==2&&int.TryParse(fields[0],out int mode)&&mode==w.Mode&&NLRegNumber(fields[1],w.Sse);
        }
        if(fields.Length!=3)return false;
        int k=p["mode"];var (x,t)=NLRegTransform(y,k);
        // Independent normal-equation solution uses uncentered sufficient statistics.
        double n=x.Length,sx=x.Sum(),sy=t.Sum(),sxx=x.Sum(v=>v*v),sxy=x.Select((v,i)=>v*t[i]).Sum();
        double m=(n*sxy-sx*sy)/(n*sxx-sx*sx),c=(sy-m*sx)/n;
        return NLRegNumber(fields[0],m)&&NLRegNumber(fields[1],c)&&NLRegNumber(fields[2],NLRegPredict(p["target"],m,c,k));
    }

    private static double NLRegPolynomialSse(double[] y,int degree,bool independent)
    {
        double[][] basis;
        if(independent)
        {
            // Orthogonal discrete polynomials for the six equally spaced x values.
            basis=[ [1,1,1,1,1,1],[-5,-3,-1,1,3,5],[5,-1,-4,-4,-1,5],
                [-5,7,4,-4,-7,5],[1,-3,2,2,-3,1] ];
        }
        else
        {
            var list=new List<double[]>();
            for(int j=0;j<=degree;j++)
            {
                double[] v=Enumerable.Range(1,6).Select(i=>Math.Pow(i,j)).ToArray();
                foreach(var q in list)
                {
                    double a=v.Select((z,i)=>z*q[i]).Sum()/q.Sum(z=>z*z);
                    for(int i=0;i<6;i++)v[i]-=a*q[i];
                }
                list.Add(v);
            }
            basis=list.ToArray();
        }
        double[] residual=y.ToArray();
        for(int j=0;j<=degree;j++)
        {
            var q=basis[j];double a=y.Select((z,i)=>z*q[i]).Sum()/q.Sum(z=>z*z);
            for(int i=0;i<6;i++)residual[i]-=a*q[i];
        }
        return residual.Sum(z=>z*z);
    }
}
