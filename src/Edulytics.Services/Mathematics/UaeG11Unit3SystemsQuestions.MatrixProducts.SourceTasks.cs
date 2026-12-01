using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    private static bool MatrixProductTaskSupports(string? f)=>f is
        MatrixProductPrefix+"matrix_power" or MatrixProductPrefix+"matrix_equation_exact" or
        MatrixProductPrefix+"matrix_polygon_area" or MatrixProductPrefix+"matrix_contextual_product" or
        MatrixProductPrefix+"matrix_symbolic_product";
    private static int[][] TaskPowerBase(ProductData d)=>(d.Mode%3) switch
    {
        0=>new[]{new[]{1,d.Seed%7-3},new[]{0,1}},
        1=>new[]{new[]{0,-1},new[]{1,0}},
        _=>new[]{new[]{1+d.Seed%3,1+d.Seed%3},new[]{1+d.Seed%3,1+d.Seed%3}}
    };
    private static int TaskExponent(ProductData d)=>d.Seed%8;
    private static int[][] TaskMultiply(int[][] a,int[][] b)=>a.Select(row=>Enumerable.Range(0,b[0].Length)
        .Select(j=>row.Select((v,k)=>v*b[k][j]).Sum()).ToArray()).ToArray();
    private static int[][] TaskPower(ProductData d)
    {
        int[][] a=TaskPowerBase(d),result=[[1,0],[0,1]];
        for(int i=0;i<TaskExponent(d);i++)result=TaskMultiply(result,a);
        return result;
    }
    private static int[][] TaskPowerOracle(ProductData d)
    {
        int n=TaskExponent(d);
        if(n==0)return [[1,0],[0,1]];
        if(d.Mode%3==0)return [[1,n*(d.Seed%7-3)],[0,1]];
        if(d.Mode%3==1)return (n%4) switch{0=>[[1,0],[0,1]],1=>[[0,-1],[1,0]],2=>[[-1,0],[0,-1]],_=>[[0,1],[-1,0]]};
        int k=1+d.Seed%3,v=k;
        for(int i=1;i<n;i++)v*=2*k;
        return [[v,v],[v,v]];
    }
    private static int[][] TaskEquationA(ProductData d)
    {
        int n=2+d.Mode%2;var a=ProductMatrix(d,n,n,4);
        for(int i=0;i<n;i++)for(int j=0;j<n;j++)
            if(i>j)a[i][j]=0;else if(i==j)a[i][j]=1+(d.Seed+i)%5;
        return a;
    }
    private static int[][] TaskEquationX(ProductData d)
    {
        int n=2+d.Mode%2;
        return d.Mode>=2?ProductMatrix(d,d.M,n,5):ProductMatrix(d,n,d.N,5);
    }
    private static int[][] TaskPolygon(ProductData d)
    {
        int[][] p=(d.Mode%3) switch
        {0=>[[0,0],[4,0],[5,3],[1,4]],1=>[[0,0],[4,0],[6,2],[4,5],[0,3]],_=>[[0,0],[3,-1],[6,1],[6,4],[3,6],[0,4]]};
        int sx=1+d.Seed%3,sy=1+(d.Seed/3)%3,dx=d.Seed%9-4,dy=(d.Seed/9)%9-4;
        if(d.Mode==3)Array.Reverse(p);
        return p.Select(r=>new[]{r[0]*sx+dx,r[1]*sy+dy}).ToArray();
    }
    private static long TaskPolygonDoubleArea(int[][] p)
    {
        long area=0;for(int i=0;i<p.Length;i++){var a=p[i];var b=p[(i+1)%p.Length];area+=(long)a[0]*b[1]-(long)a[1]*b[0];}return Math.Abs(area);
    }
    private static long TaskPolygonOracle(int[][] p)
    {
        long area=0;for(int i=1;i<p.Length-1;i++)
            area+=ProductAreaOracle([p[0],p[i],p[i+1]]);
        return area;
    }
    private static int[][] TaskPositive(ProductData d,int rows,int cols,int salt)=>ProductMatrix(d,rows,cols,salt)
        .Select(r=>r.Select(v=>Math.Abs(v)+1).ToArray()).ToArray();
    private static int[][] TaskQuantity(ProductData d)=>TaskPositive(d,d.M,d.K,6);
    private static int[][] TaskPrices(ProductData d)=>TaskPositive(d,d.K,2,7);
    private static int[][] TaskContextOutput(ProductData d)
    {
        var qty=TaskQuantity(d);var prices=TaskPrices(d);
        if(d.Mode%2==1)for(int i=0;i<prices.Length;i++)prices[i][1]+=prices[i][0];
        var p=TaskMultiply(qty,prices);
        return d.Mode%2==0?p:p.Select(r=>new[]{r[0],r[1],r[1]-r[0]}).ToArray();
    }
    // Each matrix cell is represented by coefficients [constant, x, y].
    private static int[][][] TaskSymbolic(ProductData d,int salt)=>Enumerable.Range(0,2).Select(i=>Enumerable.Range(0,2)
        .Select(j=>Enumerable.Range(0,3).Select(k=>(d.Seed*(salt+1)+7*i+5*j+11*k+3*i*j+salt)%9-4).ToArray()).ToArray()).ToArray();
    private static string TaskPolynomial(int[] c)=>$"({c[0]}+({c[1]})x+({c[2]})y)";
    private static string TaskSymbolicText(int[][][] a)=>string.Join(" ؛ ",a.Select(r=>"["+string.Join(",",r.Select(TaskPolynomial))+"]"));
    private static int[] TaskSymbolicCoefficients(ProductData d)
    {
        var a=TaskSymbolic(d,1);var b=TaskSymbolic(d,2);var result=new List<int>();
        for(int i=0;i<2;i++)for(int j=0;j<2;j++)
        {
            var c=new int[6];
            for(int k=0;k<2;k++)
            {
                var u=a[i][k];var v=b[k][j];
                c[0]+=u[0]*v[0];c[1]+=u[0]*v[1]+u[1]*v[0];c[2]+=u[0]*v[2]+u[2]*v[0];
                c[3]+=u[1]*v[1];c[4]+=u[1]*v[2]+u[2]*v[1];c[5]+=u[2]*v[2];
            }
            result.AddRange(c);
        }
        return result.ToArray();
    }
    private static int TaskEval(int[] a,int x,int y)=>a[0]+a[1]*x+a[2]*y;
    private static bool TaskExactSum(string[] q,int[] factors,long target,int scale=1)
    {
        BigInteger num=0,den=1;
        for(int i=0;i<q.Length;i++)
        {
            if(!Rational(q[i],out long a,out long b)||b==0)return false;
            num=num*b+(BigInteger)a*factors[i]*den;den*=b;
        }
        return num*scale==(BigInteger)target*den;
    }
    private static string TaskFlatten(int[][] a,int den=1)=>string.Join(",",a.SelectMany(r=>r.Select(v=>N(v,den))));
    private static Item BuildMatrixProductTask(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"m",random.Next(1,5)},{"k",random.Next(1,5)},{"p",1},{"n",random.Next(1,5)},
            {"seed",random.Next(1000)},{"den",random.Next(1,4)},{"mode",random.Next(4)}};
        if(!ProductRead(p,out var d))throw new InvalidOperationException();
        var a=TaskEquationA(d);var x=TaskEquationX(d);
        var prices=TaskPrices(d);
        if(d.Mode%2==1)for(int i=0;i<prices.Length;i++)prices[i][1]+=prices[i][0];
        string prompt=f switch
        {
            MatrixProductPrefix+"matrix_power"=>$"A={ProductText(TaskPowerBase(d),1)}. أوجد A^{TaskExponent(d)} بالضرب المصفوفي. أدخل العناصر صفًا بعد صف.",
            MatrixProductPrefix+"matrix_equation_exact"=>d.Mode>=2?$"A={ProductText(a,1)} وXA={ProductText(TaskMultiply(x,a),d.Den)}. أوجد X وأدخل عناصرها الدقيقة صفًا بعد صف.":$"A={ProductText(a,1)} وAX={ProductText(TaskMultiply(a,x),d.Den)}. أوجد X وأدخل عناصرها الدقيقة صفًا بعد صف.",
            MatrixProductPrefix+"matrix_polygon_area"=>$"رؤوس مضلع بسيط مرتبة على حدوده: {ProductText(TaskPolygon(d),1)}. احسب المساحة بالمحددات بتقسيمه إلى مثلثات. أدخل المساحة الكلية.",
            MatrixProductPrefix+"matrix_contextual_product"=>d.Mode%2==0?$"كميات الأصناف للمتاجر Q={ProductText(TaskQuantity(d),1)}، والأسعار خلال فترتين P={ProductText(prices,1)} بالدرهم. احسب إيراد كل متجر لكل فترة QP، واكتب العناصر صفًا بعد صف.":$"كميات الأصناف Q={ProductText(TaskQuantity(d),1)}، وعمودا P={ProductText(prices,1)} هما سعر الشراء ثم البيع بالدرهم. لكل متجر أدخل التكلفة ثم الإيراد ثم الربح.",
            MatrixProductPrefix+"matrix_symbolic_product"=>$"A={TaskSymbolicText(TaskSymbolic(d,1))} وB={TaskSymbolicText(TaskSymbolic(d,2))}. أوجد AB. لكل مدخل صفًا بعد صف أدخل معاملات 1،x،y،x²،xy،y² بهذا الترتيب (ست قيم، بما فيها الأصفار).",
            _=>throw new InvalidOperationException()
        };
        return new(f,prompt,SolveMatrixProductTask(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string SolveMatrixProductTask(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!MatrixProductTaskSupports(f)||!ProductRead(p,out var d))throw new InvalidOperationException();
        return f switch
        {
            MatrixProductPrefix+"matrix_power"=>TaskFlatten(TaskPower(d)),
            MatrixProductPrefix+"matrix_equation_exact"=>TaskFlatten(TaskEquationX(d),d.Den),
            MatrixProductPrefix+"matrix_polygon_area"=>N(TaskPolygonDoubleArea(TaskPolygon(d)),2),
            MatrixProductPrefix+"matrix_contextual_product"=>TaskFlatten(TaskContextOutput(d)),
            MatrixProductPrefix+"matrix_symbolic_product"=>string.Join(",",TaskSymbolicCoefficients(d)),
            _=>throw new InvalidOperationException()
        };
    }
    private static bool VerifyMatrixProductTask(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!MatrixProductTaskSupports(f)||!ProductRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        var q=Normalize(raw).Trim(' ','(',')','[',']').Split(',');
        if(f==MatrixProductPrefix+"matrix_power")
        {
            var expected=TaskPowerOracle(d).SelectMany(r=>r).ToArray();
            return q.Length==4&&q.Select((v,i)=>Eq(v,expected[i])).All(v=>v);
        }
        if(f==MatrixProductPrefix+"matrix_polygon_area")return q.Length==1&&Eq(q[0],TaskPolygonOracle(TaskPolygon(d)),2);
        if(f==MatrixProductPrefix+"matrix_equation_exact")
        {
            var a=TaskEquationA(d);var x=TaskEquationX(d);int rows=x.Length,cols=x[0].Length;
            if(q.Length!=rows*cols)return false;
            bool right=d.Mode>=2;var target=right?TaskMultiply(x,a):TaskMultiply(a,x);
            for(int i=0;i<rows;i++)for(int j=0;j<cols;j++)
            {
                var values=right?Enumerable.Range(0,cols).Select(k=>q[i*cols+k]).ToArray():Enumerable.Range(0,rows).Select(k=>q[k*cols+j]).ToArray();
                var factors=right?Enumerable.Range(0,cols).Select(k=>a[k][j]).ToArray():a[i];
                if(!TaskExactSum(values,factors,target[i][j],d.Den))return false;
            }
            return true;
        }
        if(f==MatrixProductPrefix+"matrix_contextual_product")
        {
            int size=d.Mode%2==0?2:3;if(q.Length!=d.M*size)return false;
            var qty=TaskQuantity(d);var price=TaskPrices(d);
            for(int i=0;i<d.M;i++)
            {
                long first=0,second=0;
                for(int k=0;k<d.K;k++){first+=(long)qty[i][k]*price[k][0];second+=(long)qty[i][k]*price[k][1];}
                if(size==2){if(!Eq(q[2*i],first)||!Eq(q[2*i+1],second))return false;}
                else if(!Eq(q[3*i],first)||!Eq(q[3*i+1],first+second)||!Eq(q[3*i+2],second))return false;
            }
            return true;
        }
        // Six unisolvent points independently determine a bivariate quadratic.
        if(q.Length!=24)return false;
        var left=TaskSymbolic(d,1);var rightM=TaskSymbolic(d,2);
        int[][] points=[[0,0],[1,0],[-1,0],[0,1],[0,-1],[1,1]];
        for(int i=0;i<2;i++)for(int j=0;j<2;j++)foreach(var point in points)
        {
            int x=point[0],y=point[1];
            long target=(long)TaskEval(left[i][0],x,y)*TaskEval(rightM[0][j],x,y)
                +(long)TaskEval(left[i][1],x,y)*TaskEval(rightM[1][j],x,y);
            if(!TaskExactSum(q.Skip(6*(2*i+j)).Take(6).ToArray(),[1,x,y,x*x,x*y,y*y],target))return false;
        }
        return true;
    }
}
