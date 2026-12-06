using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    const string MatrixProductPrefix="uae.g11.unified.u03.l07.";
    private static bool MatrixProductSupports(string? f)=>f is
        MatrixProductPrefix+"matrix_product_full" or MatrixProductPrefix+"matrix_product_dimensions" or
        MatrixProductPrefix+"matrix_determinant" or MatrixProductPrefix+"matrix_inverse" or
        MatrixProductPrefix+"matrix_triangle_area";
    private sealed record ProductData(int M,int K,int P,int N,int Seed,int Den,int Mode);
    private static bool ProductRead(IReadOnlyDictionary<string,int> p,out ProductData d,int maxDimension=4)
    {
        d=new(0,0,0,0,0,0,0);
        string[] keys=["m","k","p","n","seed","den","mode"];
        if(p.Count!=keys.Length||keys.Any(k=>!p.ContainsKey(k)))return false;
        d=new(p["m"],p["k"],p["p"],p["n"],p["seed"],p["den"],p["mode"]);
        return d.M>=1&&d.M<=maxDimension&&d.K>=1&&d.K<=maxDimension&&d.P>=1&&d.P<=maxDimension&&d.N>=1&&d.N<=maxDimension
            &&d.Seed is >=0 and <=999&&d.Den is 1 or 2 or 3&&d.Mode is >=0 and <=3;
    }
    private static int[][] ProductMatrix(ProductData d,int rows,int cols,int salt)
    {
        var a=new int[rows][];
        for(int i=0;i<rows;i++)
        {
            a[i]=new int[cols];
            for(int j=0;j<cols;j++)
                a[i][j]=(d.Seed*(salt+3)+7*i+5*j+11*i*j+salt*13)%19-9;
        }
        return a;
    }
    private static int[][] ProductSquare(ProductData d)
    {
        int n=2+d.Mode%2;
        var a=ProductMatrix(d,n,n,2);
        if(d.Mode>=2)a[n-1]=(int[])a[0].Clone();
        return a;
    }
    private static int[][] ProductMinor(int[][] a,int row,int col)=>a.Where((_,i)=>i!=row)
        .Select(r=>r.Where((_,j)=>j!=col).ToArray()).ToArray();
    private static long ProductDet(int[][] a)
    {
        if(a.Length==1)return a[0][0];
        long det=0;
        for(int j=0;j<a.Length;j++)
            det+=(j%2==0?1L:-1L)*a[0][j]*ProductDet(ProductMinor(a,0,j));
        return det;
    }
    // Independent 2/3-dimensional diagonal expansion for determinant grading.
    private static long ProductDetOracle(int[][] a)=>a.Length==2?
        (long)a[0][0]*a[1][1]-(long)a[0][1]*a[1][0]:
        (long)a[0][0]*a[1][1]*a[2][2]+(long)a[0][1]*a[1][2]*a[2][0]+(long)a[0][2]*a[1][0]*a[2][1]
        -(long)a[0][2]*a[1][1]*a[2][0]-(long)a[0][1]*a[1][0]*a[2][2]-(long)a[0][0]*a[1][2]*a[2][1];
    private static int[][] ProductTriangle(ProductData d)=>ProductMatrix(d,3,2,3);
    private static long ProductAreaOracle(int[][] a)=>Math.Abs(
        (long)(a[1][0]-a[0][0])*(a[2][1]-a[0][1])-(long)(a[2][0]-a[0][0])*(a[1][1]-a[0][1]));
    private static string ProductText(int[][] a,int den)=>string.Join(" ؛ ",a.Select(r=>"["+string.Join(",",r.Select(v=>N(v,den)))+"]"));
    private static string ProductDimensions(ProductData d)=>d.K==d.P?$"{d.M},{d.N}":"غير معرف";
    private static Item BuildMatrixProduct(string f,Random random)
    {
        int max=f==MatrixProductPrefix+"matrix_product_dimensions"?10:4;
        int m=random.Next(1,max+1),k=random.Next(1,max+1),n=random.Next(1,max+1);
        var p=new Dictionary<string,int>{{"m",m},{"k",k},{"p",random.Next(4)==0?k%max+1:k},{"n",n},
            {"seed",random.Next(1000)},{"den",random.Next(1,4)},{"mode",random.Next(4)}};
        if(!ProductRead(p,out var d,max))throw new InvalidOperationException();
        var a=ProductMatrix(d,d.M,d.K,0);var b=ProductMatrix(d,d.P,d.N,1);var s=ProductSquare(d);
        string prompt=f switch
        {
            MatrixProductPrefix+"matrix_product_dimensions"=>$"رتبة A هي {d.M}×{d.K} ورتبة B هي {d.P}×{d.N}. أدخل عدد صفوف AB ثم عدد أعمدته، أو اكتب غير معرف.",
            MatrixProductPrefix+"matrix_product_full"=>$"A={ProductText(a,d.Den)} وB={ProductText(b,d.Den)}. احسب AB واكتب جميع عناصره صفًا بعد صف مفصولة بفواصل، أو غير معرف.",
            MatrixProductPrefix+"matrix_determinant"=>$"احسب محدد A={ProductText(s,d.Den)} بدقة.",
            MatrixProductPrefix+"matrix_inverse"=>$"أوجد معكوس A={ProductText(s,d.Den)}. أدخل عناصر المعكوس الدقيقة صفًا بعد صف، أو اكتب غير معرف إذا كانت منفردة.",
            MatrixProductPrefix+"matrix_triangle_area"=>$"إحداثيات رؤوس مثلث هي {ProductText(ProductTriangle(d),1)}. أوجد المساحة غير السالبة بالمحدد؛ إذا كانت النقاط على استقامة واحدة فالمساحة صفر.",
            _=>throw new InvalidOperationException()
        };
        return new(f,prompt,SolveMatrixProduct(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string SolveMatrixProduct(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!MatrixProductSupports(f)||!ProductRead(p,out var d,f==MatrixProductPrefix+"matrix_product_dimensions"?10:4))throw new InvalidOperationException();
        if(f==MatrixProductPrefix+"matrix_product_dimensions")return ProductDimensions(d);
        if(f==MatrixProductPrefix+"matrix_product_full")
        {
            if(d.K!=d.P)return "غير معرف";
            var a=ProductMatrix(d,d.M,d.K,0);var b=ProductMatrix(d,d.P,d.N,1);
            return string.Join(",",Enumerable.Range(0,d.M).SelectMany(i=>Enumerable.Range(0,d.N)
                .Select(j=>N(Enumerable.Range(0,d.K).Sum(k=>(long)a[i][k]*b[k][j]),d.Den*d.Den))));
        }
        if(f==MatrixProductPrefix+"matrix_triangle_area")
        {
            var a=ProductTriangle(d);
            return N(Math.Abs(ProductDet(a.Select(r=>new[]{r[0],r[1],1}).ToArray())),2);
        }
        var s=ProductSquare(d);long det=ProductDet(s);
        if(f==MatrixProductPrefix+"matrix_determinant")return N(det,(long)Math.Pow(d.Den,s.Length));
        if(det==0)return "غير معرف";
        return string.Join(",",Enumerable.Range(0,s.Length).SelectMany(i=>Enumerable.Range(0,s.Length)
            .Select(j=>N(d.Den*((i+j)%2==0?1L:-1L)*ProductDet(ProductMinor(s,j,i)),det))));
    }
    private static bool IsUndefinedMatrixAnswer(string raw)
    {
        var normalized=Normalize(raw);
        return normalized is "غيرمعرف" or "غيرمعرّف" or "غيرمعرفة" or "غيرمعرّفة" or "مستحيلة"
            || normalized.Equals("undefined",StringComparison.OrdinalIgnoreCase);
    }
    private static bool VerifyMatrixProduct(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!MatrixProductSupports(f)||!ProductRead(p,out var d,f==MatrixProductPrefix+"matrix_product_dimensions"?10:4)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        var normalized=Normalize(raw).Trim();
        bool undef=IsUndefinedMatrixAnswer(normalized);
        var q=normalized.Trim('(',')','[',']').Split(',');
        if(f==MatrixProductPrefix+"matrix_product_dimensions")
            return d.K!=d.P?undef:q.Length==2&&Eq(q[0],d.M)&&Eq(q[1],d.N);
        if(f==MatrixProductPrefix+"matrix_product_full")
        {
            if(d.K!=d.P)return undef;
            if(q.Length!=d.M*d.N)return false;
            var a=ProductMatrix(d,d.M,d.K,0);var b=ProductMatrix(d,d.P,d.N,1);
            var expected=new long[d.M,d.N];
            for(int k=0;k<d.K;k++)for(int j=0;j<d.N;j++)for(int i=0;i<d.M;i++)expected[i,j]+=(long)a[i][k]*b[k][j];
            for(int i=0;i<d.M;i++)for(int j=0;j<d.N;j++)
                if(!Eq(q[i*d.N+j],expected[i,j],d.Den*d.Den))return false;
            return true;
        }
        if(f==MatrixProductPrefix+"matrix_triangle_area")return q.Length==1&&Eq(q[0],ProductAreaOracle(ProductTriangle(d)),2);
        var s=ProductSquare(d);long det=ProductDetOracle(s);int n=s.Length;
        if(f==MatrixProductPrefix+"matrix_determinant")return q.Length==1&&Eq(q[0],det,n==2?d.Den*d.Den:d.Den*d.Den*d.Den);
        if(det==0)return undef;
        if(q.Length!=n*n)return false;
        var numerators=new long[n,n];var denominators=new long[n,n];
        for(int i=0;i<n;i++)for(int j=0;j<n;j++)
            if(!Rational(q[i*n+j],out numerators[i,j],out denominators[i,j])||denominators[i,j]==0)return false;
        // Verify the submitted inverse by exact matrix multiplication A X = I.
        for(int i=0;i<n;i++)for(int j=0;j<n;j++)
        {
            BigInteger sum=0,den=1;
            for(int k=0;k<n;k++)
            {
                var termDen=(BigInteger)denominators[k,j]*d.Den;
                sum=sum*termDen+(BigInteger)s[i][k]*numerators[k,j]*den;
                den*=termDen;
            }
            if(sum!=(i==j?den:BigInteger.Zero))return false;
        }
        return true;
    }
}
