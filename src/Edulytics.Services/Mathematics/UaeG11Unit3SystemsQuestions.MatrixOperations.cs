using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    const string MatrixOpsPrefix="uae.g11.unified.u03.l06.";
    private static bool MatrixOpsSupports(string? f)=>f is
        MatrixOpsPrefix+"matrix_linear_combination" or MatrixOpsPrefix+"matrix_scalar_full" or
        MatrixOpsPrefix+"matrix_equation" or MatrixOpsPrefix+"matrix_symbolic_coefficients" or
        MatrixOpsPrefix+"matrix_percentage_change" or MatrixOpsPrefix+"matrix_operation_defined";
    private sealed record OpsData(int Rows,int Cols,int OtherCols,int Seed,int K,int L,int Den,int Rate);
    private static bool OpsRead(IReadOnlyDictionary<string,int> p,out OpsData d)
    {
        d=new(0,0,0,0,0,0,0,0);
        string[] keys=["rows","cols","other","seed","k","l","den","rate"];
        if(p.Count!=keys.Length||keys.Any(k=>!p.ContainsKey(k)))return false;
        d=new(p["rows"],p["cols"],p["other"],p["seed"],p["k"],p["l"],p["den"],p["rate"]);
        return d.Rows is >=1 and <=4&&d.Cols is >=1 and <=4&&d.OtherCols is >=1 and <=4&&
            d.Seed is >=0 and <=999&&d.K is >=-9 and <=9&&d.L is >=-9 and <=9&&d.L!=0&&
            d.Den is 1 or 2 or 3 or 4 or 10&&d.Rate is >=1 and <=50;
    }
    private static int[][] OpsMatrix(OpsData d,int index,int cols)=>Enumerable.Range(0,d.Rows)
        .Select(i=>Enumerable.Range(0,cols).Select(j=>(d.Seed*(index+1)+17*i+11*j+13*index)%41-20).ToArray()).ToArray();
    private static string OpsText(int[][] a,int den)=>string.Join(" ؛ ",a.Select(r=>"["+string.Join(",",r.Select(v=>N(v,den)))+"]"));
    private static string OpsRat(IEnumerable<long> a,long den=1)=>string.Join(",",a.Select(v=>N(v,den)));
    private static int[][] OpsPositive(OpsData d)=>OpsMatrix(d,0,d.Cols).Select(r=>r.Select(v=>Math.Abs(v)+10).ToArray()).ToArray();
    private static int[][] OpsTarget(OpsData d,int[][] a,int[][] b,int[][] x)=>a.Select((r,i)=>r.Select((v,j)=>d.K*v+d.L*b[i][j]+d.Den*x[i][j]).ToArray()).ToArray();
    private static Item BuildMatrixOps(string f,Random random)
    {
        int rows=random.Next(1,5),cols=random.Next(1,5);
        var p=new Dictionary<string,int>{{"rows",rows},{"cols",cols},{"other",random.Next(4)==0?cols%4+1:cols},
            {"seed",random.Next(1000)},{"k",random.Next(-9,10)},{"l",random.Next(1,10)*(random.Next(2)==0?1:-1)},
            {"den",new[]{1,2,3,4,10}[random.Next(5)]},{"rate",random.Next(1,51)}};
        if(!OpsRead(p,out var d))throw new InvalidOperationException();
        var a=OpsMatrix(d,0,d.Cols);var b=OpsMatrix(d,1,d.OtherCols);
        var bb=OpsMatrix(d,1,d.Cols);var x=OpsMatrix(d,2,d.Cols);
        string finish=" أدخل جميع العناصر صفًا بعد صف، مفصولة بفواصل؛ يمكن كتابة الكسور الدقيقة.";
        string prompt=f switch
        {
            MatrixOpsPrefix+"matrix_linear_combination"=>d.Rate%2==0?$"A={OpsText(a,d.Den)} وB={OpsText(b,d.Den)}. احسب ({d.K})A+({d.L})B. إذا اختلفت الأبعاد اكتب غير معرفة."+finish:$"A={OpsText(a,d.Den)} وB={OpsText(b,d.Den)} وC={OpsText(x,d.Den)}. أوجد {d.Rate}(A+B+C). إذا اختلفت الأبعاد اكتب غير معرفة."+finish,
            MatrixOpsPrefix+"matrix_scalar_full"=>$"A={OpsText(a,1)}. أوجد ({N(d.K,d.Den)})A."+finish,
            MatrixOpsPrefix+"matrix_equation"=>$"A={OpsText(a,1)} وB={OpsText(bb,1)} وD={OpsText(OpsTarget(d,a,bb,x),1)}. أوجد X إذا كان ({d.K})A+({d.L})B+{d.Den}X=D."+finish,
            MatrixOpsPrefix+"matrix_symbolic_coefficients"=>d.Rate%2==0?$"لكل مدخل a في A={OpsText(a,1)} والمدخل المناظر b في B={OpsText(bb,1)}، يمثل المدخل في M التعبير ax+b. أوجد ({d.K})M. أدخل لكل مدخل معامل x ثم الحد الثابت، صفًا بعد صف.":$"المعاملات a,b,c هي العناصر المتناظرة من A={OpsText(a,1)} وB={OpsText(bb,1)} وC={OpsText(x,1)}. كل عنصر من M هو ax+by+c، وكل عنصر من T هو bx+cy+a. أوجد ({d.K})M+({d.L})T. لكل مدخل اكتب معامل x ثم معامل y ثم الحد الثابت، صفًا بعد صف.",
            MatrixOpsPrefix+"matrix_percentage_change"=>$"مصفوفة أسعار بالدرهم A={OpsText(OpsPositive(d),10)}. زادت الأسعار {d.Rate}%. أوجد الأسعار الجديدة ثم مقدار الزيادة لكل سعر."+finish,
            MatrixOpsPrefix+"matrix_operation_defined"=>$"أبعاد A هي {d.Rows}×{d.Cols} وأبعاد B هي {d.Rows}×{d.OtherCols}. هل A+B وA−B و({d.K})A+({d.L})B معرّفة؟ أدخل 1 لنعم و0 للا لكل عملية بالترتيب.",
            _=>throw new InvalidOperationException()
        };
        return new(f,prompt,SolveMatrixOps(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string SolveMatrixOps(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!MatrixOpsSupports(f)||!OpsRead(p,out var d))throw new InvalidOperationException();
        var a=OpsMatrix(d,0,d.Cols);var b=OpsMatrix(d,1,d.Cols);
        if(f==MatrixOpsPrefix+"matrix_linear_combination")
            return d.Cols!=d.OtherCols?"غير معرفة":d.Rate%2==0?OpsRat(a.SelectMany((r,i)=>r.Select((v,j)=>(long)d.K*v+(long)d.L*b[i][j])),d.Den):OpsRat(a.SelectMany((r,i)=>r.Select((v,j)=>(long)d.Rate*(v+b[i][j]+OpsMatrix(d,2,d.Cols)[i][j]))),d.Den);
        if(f==MatrixOpsPrefix+"matrix_scalar_full")return OpsRat(a.SelectMany(r=>r.Select(v=>(long)d.K*v)),d.Den);
        if(f==MatrixOpsPrefix+"matrix_equation")return RowFlat(OpsMatrix(d,2,d.Cols).SelectMany(r=>r));
        if(f==MatrixOpsPrefix+"matrix_symbolic_coefficients")return d.Rate%2==0?OpsRat(a.SelectMany((r,i)=>r.SelectMany((v,j)=>new long[]{(long)d.K*v,(long)d.K*b[i][j]}))):OpsRat(a.SelectMany((r,i)=>r.SelectMany((v,j)=>new long[]{(long)d.K*v+(long)d.L*b[i][j],(long)d.K*b[i][j]+(long)d.L*OpsMatrix(d,2,d.Cols)[i][j],(long)d.K*OpsMatrix(d,2,d.Cols)[i][j]+(long)d.L*v})));
        if(f==MatrixOpsPrefix+"matrix_operation_defined")return d.Cols==d.OtherCols?"1,1,1":"0,0,0";
        var price=OpsPositive(d).SelectMany(r=>r).ToArray();
        return OpsRat(price.Select(v=>(long)v*(100+d.Rate)).Concat(price.Select(v=>(long)v*d.Rate)),1000);
    }
    private static bool VerifyMatrixOps(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!MatrixOpsSupports(f)||!OpsRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>2048)return false;
        string normalized=Normalize(raw).Trim();
        if(f==MatrixOpsPrefix+"matrix_linear_combination"&&d.Cols!=d.OtherCols)
            return normalized.Equals("undefined",StringComparison.OrdinalIgnoreCase)||normalized=="غير معرفة"||normalized=="غير معرّفة"||normalized=="مستحيلة";
        var q=normalized.Trim('(',')','[',']').Split(',');
        if(f==MatrixOpsPrefix+"matrix_operation_defined")
            return q.Length==3&&q.All(v=>Eq(v,d.Cols==d.OtherCols?1:0));
        int size=d.Rows*d.Cols;
        int count=f==MatrixOpsPrefix+"matrix_symbolic_coefficients"?(d.Rate%2==0?2:3):f==MatrixOpsPrefix+"matrix_percentage_change"?2:1;
        if(q.Length!=count*size)return false;
        var a=OpsMatrix(d,0,d.Cols);var b=OpsMatrix(d,1,d.Cols);
        var x=OpsMatrix(d,2,d.Cols);var target=OpsTarget(d,a,b,x);var price=OpsPositive(d);
        for(int i=0;i<d.Rows;i++)for(int j=0;j<d.Cols;j++)
        {
            int n=i*d.Cols+j, av=a[i][j],bv=b[i][j];
            if(f==MatrixOpsPrefix+"matrix_linear_combination"&&!Eq(q[n],d.Rate%2==0?(long)d.K*av+(long)d.L*bv:(long)d.Rate*(av+bv+x[i][j]),d.Den))return false;
            if(f==MatrixOpsPrefix+"matrix_scalar_full"&&!Eq(q[n],(long)d.K*av,d.Den))return false;
            // Substitute every submitted value into the displayed equation, rather than compare to the generated X.
            if(f==MatrixOpsPrefix+"matrix_equation"&&!Eq(q[n],target[i][j]-(long)d.K*av-(long)d.L*bv,d.Den))return false;
            if(f==MatrixOpsPrefix+"matrix_symbolic_coefficients")
            {
                int cv=x[i][j];
                if(d.Rate%2==0){if(!Eq(q[2*n],(long)d.K*av)||!Eq(q[2*n+1],(long)d.K*bv))return false;}
                else if(!Eq(q[3*n],(long)d.K*av+(long)d.L*bv)||!Eq(q[3*n+1],(long)d.K*bv+(long)d.L*cv)||!Eq(q[3*n+2],(long)d.K*cv+(long)d.L*av))return false;
            }
            if(f==MatrixOpsPrefix+"matrix_percentage_change"&&(!Eq(q[n],(long)price[i][j]*(100+d.Rate),1000)||!Eq(q[n+size],(long)price[i][j]*d.Rate,1000)))return false;
        }
        return true;
    }
}
