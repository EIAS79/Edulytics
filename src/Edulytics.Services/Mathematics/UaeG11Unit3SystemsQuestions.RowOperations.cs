using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    const string RowPrefix="uae.g11.unified.u03.l04.";
    private static bool RowSupports(string? f)=>f is not null && f.StartsWith(RowPrefix,StringComparison.Ordinal) &&
        f[RowPrefix.Length..] is "three_variable_solution" or "three_variable_classification" or "augmented_matrix" or "row_operation" or "echelon_form" or "free_parameter_solution" || RowExtendedSupports(f);

    private sealed record RowData(int A,int B,int C,int X,int Y,int Z,int K,int Mode);
    private static bool ReadRow(IReadOnlyDictionary<string,int> p,out RowData d)
    {
        d=new(0,0,0,0,0,0,0,0);
        string[] keys=["a","b","c","x","y","z","k","mode"];
        if(keys.Any(key=>!p.ContainsKey(key)||p[key]<-9||p[key]>9))return false;
        d=new(p["a"],p["b"],p["c"],p["x"],p["y"],p["z"],p["k"],p["mode"]);
        return d.A!=0&&d.B!=0&&d.C!=0&&d.K!=0&&d.Mode is >=0 and <=2;
    }
    private static int[][] RowMatrix(RowData d,int mode)
    {
        int[] first=[1,d.A,d.B,d.X+d.A*d.Y+d.B*d.Z];
        int[] second=[0,1,d.C,d.Y+d.C*d.Z];
        int[] third=mode==1?[0,0,1,d.Z]:mode==0?[0,0,0,1]:[0,0,0,0];
        // Reversible operations preserve the solution set and obscure the echelon form.
        return [first,second.Select((v,i)=>v+d.K*first[i]).ToArray(),
            third.Select((v,i)=>v-first[i]+2*second[i]).ToArray()];
    }
    private static string RowText(int[] r)=>"["+string.Join(",",r)+"]";
    private static string RowMatrixText(int[][] a)=>string.Join(" ؛ ",a.Select(RowText));
    private static string RowEquations(int[][] a)=>string.Join(" ؛ ",a.Select(r=>$"({r[0]})x+({r[1]})y+({r[2]})z={r[3]}"));
    private static string RowFlat(IEnumerable<int> a)=>string.Join(",",a);
    private static int RowMode(string f,RowData d)=>f==RowPrefix+"three_variable_solution"?1:f==RowPrefix+"free_parameter_solution"?2:d.Mode;
    private static int[][] RowEchelonSample(RowData d)=>d.Mode switch
    {
        0=>[[1,d.A,0,d.X],[0,1,0,d.Y],[1,0,1,d.Z]],
        1=>[[1,d.A,0,d.X],[0,1,d.C,d.Y],[0,0,0,0]],
        _=>[[1,0,d.B,d.X],[0,1,d.C,d.Y],[0,0,0,0]]
    };
    private static int[] RowOperationResult(int[][] a,RowData d)=>d.Mode switch
    {
        0=>a[0],1=>a[1].Select(v=>d.K*v).ToArray(),
        _=>a[1].Select((v,i)=>v+d.K*a[0][i]).ToArray()
    };
    internal static Item BuildRow(string f,Random random)
    {
        if(RowExtendedSupports(f))return BuildRowExtended(f,random);
        int Nonzero()=>random.Next(1,5)*(random.Next(2)==0?-1:1);
        var p=new Dictionary<string,int>{{"a",Nonzero()},{"b",Nonzero()},{"c",Nonzero()},
          {"x",random.Next(-5,6)},{"y",random.Next(-5,6)},{"z",random.Next(-5,6)},{"k",Nonzero()},{"mode",random.Next(3)}};
        if(!ReadRow(p,out var d))throw new InvalidOperationException("Invalid row parameters");
        var a=RowMatrix(d,RowMode(f,d));
        string prompt=f switch
        {
            RowPrefix+"three_variable_solution"=>$"حل النظام بالحذف أو جاوس: {RowEquations(a)}. أدخل x,y,z بالترتيب.",
            RowPrefix+"three_variable_classification"=>$"صنف النظام: {RowEquations(a)}. أدخل 0 لعدم وجود حل، أو 1 لحل وحيد، أو 2 لحلول غير منتهية.",
            RowPrefix+"augmented_matrix"=>$"اكتب المصفوفة الموسعة للنظام: {RowEquations(a)}. أدخل العناصر الاثني عشر صفاً بعد صف، بترتيب x,y,z ثم الثابت.",
            RowPrefix+"row_operation"=>$"المصفوفة الموسعة: {RowMatrixText(a)}. نفذ {(d.Mode==0?"تبديل الصفين الأول والثاني":d.Mode==1?$"R2 ← ({d.K})R2":$"R2 ← R2+({d.K})R1")} وأدخل العناصر الأربعة للصف الثاني الناتج.",
            RowPrefix+"echelon_form"=>$"صنف المصفوفة {RowMatrixText(RowEchelonSample(d))}. أدخل 0 إذا لم تكن في الصورة السلمية، أو 1 إذا كانت سلمية غير مختزلة، أو 2 إذا كانت سلمية مختزلة.",
            RowPrefix+"free_parameter_solution"=>$"حل النظام: {RowEquations(a)}. ضع z=t. إذا كان x=p+qt وy=r+st، أدخل p,q,r,s بالترتيب.",
            _=>throw new InvalidOperationException("Unsupported row family")
        };
        return new(f,prompt,SolveRow(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string SolveRow(string f,IReadOnlyDictionary<string,int> p)
    {
        if(RowExtendedSupports(f))return SolveRowExtended(f,p);
        if(!RowSupports(f)||!ReadRow(p,out var d))throw new InvalidOperationException("Invalid row parameters");
        var a=RowMatrix(d,RowMode(f,d));
        return f switch
        {
            RowPrefix+"three_variable_solution"=>RowFlat([d.X,d.Y,d.Z]),
            RowPrefix+"three_variable_classification"=>N(d.Mode),
            RowPrefix+"augmented_matrix"=>RowFlat(a.SelectMany(r=>r)),
            RowPrefix+"row_operation"=>RowFlat(RowOperationResult(a,d)),
            RowPrefix+"echelon_form"=>N(d.Mode),
            RowPrefix+"free_parameter_solution"=>RowFlat([d.X+(d.B-d.A*d.C)*d.Z,d.A*d.C-d.B,d.Y+d.C*d.Z,-d.C]),
            _=>throw new InvalidOperationException()
        };
    }
    // Independent rank check by exact minors, not generated case labels.
    private static long RowMinor3(int[][] a,int i,int j,int k)=>
        (long)a[0][i]*(a[1][j]*a[2][k]-a[1][k]*a[2][j])
        -(long)a[0][j]*(a[1][i]*a[2][k]-a[1][k]*a[2][i])
        +(long)a[0][k]*(a[1][i]*a[2][j]-a[1][j]*a[2][i]);
    private static int RowRank(int[][] a,int columns)
    {
        for(int i=0;i<columns;i++)for(int j=i+1;j<columns;j++)for(int k=j+1;k<columns;k++)
            if(RowMinor3(a,i,j,k)!=0)return 3;
        for(int r=0;r<3;r++)for(int s=r+1;s<3;s++)for(int i=0;i<columns;i++)for(int j=i+1;j<columns;j++)
            if((long)a[r][i]*a[s][j]!=(long)a[r][j]*a[s][i])return 2;
        return a.Any(r=>r.Take(columns).Any(v=>v!=0))?1:0;
    }
    private static int RowForm(int[][] a)
    {
        int prev=-1;bool zero=false,reduced=true;
        for(int r=0;r<a.Length;r++)
        {
            int k=Array.FindIndex(a[r],v=>v!=0);
            if(k<0){zero=true;continue;}
            if(zero||k<=prev)return 0;
            if(a[r][k]!=1)return 0;
            for(int s=0;s<a.Length;s++)if(s!=r&&a[s][k]!=0)reduced=false;
            prev=k;
        }
        return reduced?2:1;
    }
    private static bool RowEntries(string[] q,IEnumerable<int> expected)
    {
        var e=expected.ToArray();
        return q.Length==e.Length&&q.Select((v,i)=>Eq(v,e[i])).All(v=>v);
    }
    private static bool VerifyRow(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(RowExtendedSupports(f))return VerifyRowExtended(f,p,raw);
        if(!RowSupports(f)||!ReadRow(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>512)return false;
        string[] q=Normalize(raw).Trim('(',')','[',']').Split(',');
        var a=RowMatrix(d,RowMode(f,d));
        if(f==RowPrefix+"three_variable_classification")
        {
            int rank=RowRank(a,3),augmented=RowRank(a,4);
            return RowEntries(q,[rank<augmented?0:rank==3?1:2]);
        }
        if(f==RowPrefix+"echelon_form")return RowEntries(q,[RowForm(RowEchelonSample(d))]);
        if(f==RowPrefix+"augmented_matrix")return RowEntries(q,a.SelectMany(r=>r));
        if(f==RowPrefix+"row_operation")
        {
            if(q.Length!=4)return false;
            for(int col=0;col<4;col++)
            {
                long expected=d.Mode==0?a[0][col]:d.Mode==1?(long)d.K*a[1][col]:a[1][col]+(long)d.K*a[0][col];
                if(!Eq(q[col],expected))return false;
            }
            return true;
        }
        int count=f==RowPrefix+"three_variable_solution"?3:4;
        if(q.Length!=count)return false;
        var n=new long[count];var den=new long[count];
        for(int k=0;k<count;k++)if(!Rational(q[k],out n[k],out den[k]))return false;
        if(count==3)
        {
            if(RowRank(a,3)!=3)return false;
            BigInteger l=(BigInteger)den[0]*den[1]*den[2];
            return a.All(r=>(BigInteger)r[0]*n[0]*den[1]*den[2]+(BigInteger)r[1]*n[1]*den[0]*den[2]+(BigInteger)r[2]*n[2]*den[0]*den[1]==r[3]*l);
        }
        if(RowRank(a,3)!=2||RowRank(a,4)!=2)return false;
        // Match constant and t coefficients in every original equation.
        return a.All(r=>(BigInteger)r[0]*n[0]*den[2]+(BigInteger)r[1]*n[2]*den[0]==(BigInteger)r[3]*den[0]*den[2] &&
            (BigInteger)r[0]*n[1]*den[3]+(BigInteger)r[1]*n[3]*den[1]+(BigInteger)r[2]*den[1]*den[3]==0);
    }
}
