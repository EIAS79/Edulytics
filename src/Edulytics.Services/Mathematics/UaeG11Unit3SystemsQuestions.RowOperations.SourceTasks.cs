using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    private static bool RowSourceSupports(string? f)=>f is
        RowPrefix+"two_variable_augmented_matrix" or RowPrefix+"row_operation_identification" or
        RowPrefix+"context_three_variable_solution" or RowPrefix+"quadratic_coefficients_from_points" or
        RowPrefix+"parameter_consistency";

    private static int[][] RowTwoMatrix(RowData d)
    {
        int[] first=[1,d.A,d.X+d.A*d.Y];
        int[] second=d.Mode==1?[0,1,d.Y]:d.Mode==0?[0,0,1]:[0,0,0];
        return [first,second.Select((v,i)=>v+d.K*first[i]).ToArray()];
    }
    private static IEnumerable<int[]> RowChoose(int total,int count)
    {
        if(count==0){yield return [];yield break;}
        for(int i=0;i<=total-count;i++)
            foreach(var tail in RowChoose(total-i-1,count-1))
                yield return new[]{i}.Concat(tail.Select(t=>t+i+1)).ToArray();
    }
    private static BigInteger RowDeterminant(int[][] a,int[] rows,int[] cols)
    {
        if(rows.Length==1)return a[rows[0]][cols[0]];
        BigInteger sum=0;
        for(int k=0;k<cols.Length;k++)
        {
            var next=cols.Where((_,i)=>i!=k).ToArray();
            sum+=(k%2==0?1:-1)*(BigInteger)a[rows[0]][cols[k]]*RowDeterminant(a,rows.Skip(1).ToArray(),next);
        }
        return sum;
    }
    private static int RowRankByMinors(int[][] a,int cols)
    {
        for(int size=Math.Min(a.Length,cols);size>0;size--)
            foreach(var rr in RowChoose(a.Length,size))
                foreach(var cc in RowChoose(cols,size))
                    if(!RowDeterminant(a,rr,cc).IsZero)return size;
        return 0;
    }
    private static int[][] RowOperationSourceMatrix(RowData d,int size)
    {
        int rows=size==4?4:3,cols=size==2?3:size==3?4:size==4?5:6;
        return Enumerable.Range(0,rows).Select(i=>Enumerable.Range(0,cols).Select(j=>
            j==0?1:j==1?i+1+d.A:j==2?(i+1)*(i+1)+d.B:
            j==3?i*3+d.C:j==4?i*2-d.A:i+d.X).ToArray()).ToArray();
    }
    private static int[][] RowApplySourceOperation(int[][] a,int op,int target,int source,RowFraction factor,out bool valid)
    {
        valid=false;
        if(target<0||source<0||target>=a.Length||source>=a.Length)return [];
        var b=a.Select(r=>r.ToArray()).ToArray();
        if(op==0)
        {
            if(target==source||!factor.Equals(RowFraction.Of(1)))return [];
            (b[target],b[source])=(b[source],b[target]);
        }
        else if(op==1)
        {
            if(target!=source||factor.Zero||factor.Equals(RowFraction.Of(1)))return [];
            for(int j=0;j<a[0].Length;j++)
            {
                var value=RowFraction.Of(a[target][j])*factor;
                if(!value.Den.IsOne||value.Num<int.MinValue||value.Num>int.MaxValue)return [];
                b[target][j]=(int)value.Num;
            }
        }
        else if(op==2)
        {
            if(target==source||factor.Zero)return [];
            for(int j=0;j<a[0].Length;j++)
            {
                var value=RowFraction.Of(a[target][j])+factor*RowFraction.Of(a[source][j]);
                if(!value.Den.IsOne||value.Num<int.MinValue||value.Num>int.MaxValue)return [];
                b[target][j]=(int)value.Num;
            }
        }
        else return [];
        valid=true;return b;
    }
    private static int RowOperationFactor(RowData d)=>d.K==1?2:d.K;
    private static (int Target,int Source,int Factor) RowOperationSourceSpec(RowData d,int rows)=>
        (rows-1,d.Mode==1?rows-1:0,d.Mode==0?1:RowOperationFactor(d));
    private static int[][] RowContextMatrix(RowData d)
    {
        int[] prices=[Math.Abs(d.X)+2,Math.Abs(d.Y)+2,Math.Abs(d.Z)+2];
        int[][] quantities=[[2,1,1],[1,3,2],[3,2,4]];
        return quantities.Select(r=>r.Concat(new[]{r.Select((v,i)=>v*prices[i]).Sum()}).ToArray()).ToArray();
    }
    private static int RowPolynomial(RowData d,int x)=>d.A*x*x+d.B*x+d.C;
    private static int RowParameterH(RowData d)=>Math.Abs(d.A);
    private static int RowParameterS(RowData d)=>12+Math.Abs(d.X);
    private static int RowParameterSecond(RowData d)=>5+Math.Abs(d.B)%5;
    private static int RowParameterL(RowData d)=>RowParameterH(d)*(RowParameterSecond(d)+1)-RowParameterS(d);

    private static int RowRadicalS(RowData d)=>3+Math.Abs(d.X)%6;
    private static int RowRadicalDiscriminant(int s)=>(s+1)*(s+1)+8*s;

    private static Item BuildRowSource(string f,Random random)
    {
        int Nonzero()=>random.Next(1,5)*(random.Next(2)==0?-1:1);
        var p=new Dictionary<string,int>{{"a",Nonzero()},{"b",Nonzero()},{"c",Nonzero()},
          {"x",random.Next(-5,6)},{"y",random.Next(-5,6)},{"z",random.Next(-5,6)},{"k",Nonzero()},{"mode",random.Next(3)},
          {"w",random.Next(-5,6)},{"size",random.Next(2,6)},{"scale",new[]{1,2,5,10}[random.Next(4)]}};
        if(!RowExtendedRead(p,out var d,out _,out var size,out var scale))throw new InvalidOperationException("Invalid source task");
        var a=RowOperationSourceMatrix(d,size);
        var spec=RowOperationSourceSpec(d,a.Length);
        var b=RowApplySourceOperation(a,d.Mode,spec.Target,spec.Source,RowFraction.Of(spec.Factor),out var valid);
        if(!valid)throw new InvalidOperationException("Invalid source row operation");
        string prompt=f switch
        {
            RowPrefix+"two_variable_augmented_matrix"=>$"اكتب المصفوفة الموسعة للنظام {RowScaledEquations(RowTwoMatrix(d),scale)} بترتيب x,y ثم الثابت. أدخل ست قيم صفاً بعد صف.",
            RowPrefix+"row_operation_identification"=>$"حدد العملية الأولية التي تحول المصفوفة {RowScaledText(a,scale)} إلى {RowScaledText(b,scale)}. أدخل النوع (0 تبديل،1 ضرب صف،2 إضافة مضاعف)، رقم الصف الهدف، رقم الصف المصدر، المعامل. في التبديل المعامل 1، وفي الضرب رقم المصدر يساوي الهدف.",
            RowPrefix+"context_three_variable_solution"=>$"تباع ثلاثة أصناف من القرطاسية: دفاتر وأقلام وملفات. في كل صف من الجدول النصي التالي تظهر كميات الأصناف بالترتيب ثم الإيراد بالدرهم: {RowMatrixText(RowContextMatrix(d))}. احسب سعر الوحدة من كل صنف، وأدخل الأسعار الثلاثة بالترتيب.",
            RowPrefix+"quadratic_coefficients_from_points"=>$"تمر الدالة التربيعية y=ax²+bx+c بالنقاط (-1,{RowPolynomial(d,-1)}) و(0,{RowPolynomial(d,0)}) و(2,{RowPolynomial(d,2)}). أنشئ نظام المعادلات، ثم أدخل a,b,c بالترتيب.",
            RowPrefix+"parameter_consistency" when d.Mode==2=>$"في النظام x+y={RowRadicalS(d)}؛ x+ky={RowRadicalS(d)+1}؛ x+z={RowRadicalS(d)}؛ kx−2z=0، أوجد قيمتي k اللتين تجعلانه متسقًا وله حل وحيد عند تثبيت k. اكتب الحلين في صورة (p±√q)/r، وأدخل p,q,r بالترتيب. تقبل الصور المكافئة.",
            RowPrefix+"parameter_consistency"=>$"في النظام x+y={RowParameterS(d)}؛ 2y−kz={2*RowParameterH(d)}؛ x+2z={RowParameterS(d)-RowParameterH(d)}؛ −x+ky+z={RowParameterL(d)}، أوجد قيمتي k اللتين تجعلانه متسقًا وله حل وحيد عند تثبيت k. أدخل القيمتين بأي ترتيب.",
            _=>throw new InvalidOperationException()
        };
        return new(f,prompt,SolveRowSource(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string SolveRowSource(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!RowSourceSupports(f)||!RowExtendedRead(p,out var d,out _,out var size,out var scale))throw new InvalidOperationException("Invalid source task");
        var spec=RowOperationSourceSpec(d,RowOperationSourceMatrix(d,size).Length);
        return f switch
        {
            RowPrefix+"two_variable_augmented_matrix"=>RowFractionFlat(RowTwoMatrix(d).SelectMany(r=>r).Select(v=>new RowFraction(v,scale))),
            RowPrefix+"row_operation_identification"=>RowFlat([d.Mode,spec.Target+1,spec.Source+1,spec.Factor]),
            RowPrefix+"context_three_variable_solution"=>RowFlat([Math.Abs(d.X)+2,Math.Abs(d.Y)+2,Math.Abs(d.Z)+2]),
            RowPrefix+"quadratic_coefficients_from_points"=>RowFlat([d.A,d.B,d.C]),
            RowPrefix+"parameter_consistency" when d.Mode==2=>RowFlat([RowRadicalS(d)+1,RowRadicalDiscriminant(RowRadicalS(d)),2*RowRadicalS(d)]),
            RowPrefix+"parameter_consistency"=>RowFlat([4,RowParameterSecond(d)]),
            _=>throw new InvalidOperationException()
        };
    }
    private static bool RowParameterWorks(RowData d,RowFraction k)
    {
        var denominator=k+new RowFraction(3,2);
        if(denominator.Zero)return false;
        var y=(RowFraction.Of(RowParameterL(d)+RowParameterS(d))+new RowFraction(RowParameterH(d),2))/denominator;
        var z=(y-RowFraction.Of(RowParameterH(d)))/RowFraction.Of(2);
        var x=RowFraction.Of(RowParameterS(d))-y;
        return (RowFraction.Of(2)*y-k*z-RowFraction.Of(2*RowParameterH(d))).Zero &&
               (RowFraction.Of(-1)*x+k*y+z-RowFraction.Of(RowParameterL(d))).Zero;
    }
    private static bool VerifyRowSource(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!RowSourceSupports(f)||!RowExtendedRead(p,out var d,out _,out var size,out var scale)||string.IsNullOrWhiteSpace(raw)||raw.Length>512)return false;
        var q=Normalize(raw).Trim('(',')','[',']').Split(',');
        if(f==RowPrefix+"two_variable_augmented_matrix")
        {
            var expected=RowTwoMatrix(d).SelectMany(r=>r).ToArray();
            return q.Length==expected.Length&&q.Select((v,i)=>Eq(v,expected[i],scale)).All(v=>v);
        }
        int count=f==RowPrefix+"row_operation_identification"?4:f==RowPrefix+"parameter_consistency"&&d.Mode!=2?2:3;
        if(q.Length!=count)return false;
        var values=new RowFraction[count];
        for(int i=0;i<count;i++)
        {
            if(!Rational(q[i],out long n,out long den)||den==0)return false;
            values[i]=new(n,den);
        }
        if(f==RowPrefix+"row_operation_identification")
        {
            if(values.Take(3).Any(v=>!v.Den.IsOne||v.Num<-10||v.Num>10))return false;
            var a=RowOperationSourceMatrix(d,size);
            var spec=RowOperationSourceSpec(d,a.Length);
            var expected=RowApplySourceOperation(a,d.Mode,spec.Target,spec.Source,RowFraction.Of(spec.Factor),out var ok);
            var actual=RowApplySourceOperation(a,(int)values[0].Num,(int)values[1].Num-1,(int)values[2].Num-1,values[3],out var valid);
            return ok&&valid&&expected.Zip(actual,(x,y)=>x.SequenceEqual(y)).All(x=>x);
        }
        if(f==RowPrefix+"parameter_consistency")
        {
            if(d.Mode!=2)return !values[0].Equals(values[1])&&RowParameterWorks(d,values[0])&&RowParameterWorks(d,values[1]);
            // Eliminate x and z: y=z, (k-1)y=1, k(S-y)-2y=0.
            // Thus S*k^2-(S+1)*k-2=0; k=1 is not a root and y is unique.
            // Independently verify the submitted radical pair by exact sum/product.
            var p0=values[0];var q0=values[1];var r0=values[2];
            if(q0.Num.Sign<=0||r0.Zero)return false;
            var S=RowFraction.Of(RowRadicalS(d));
            return (RowFraction.Of(2)*p0*S-r0*(S+RowFraction.Of(1))).Zero &&
                   ((p0*p0-q0)*S+RowFraction.Of(2)*r0*r0).Zero;
        }
        if(f==RowPrefix+"quadratic_coefficients_from_points")
            return new[]{-1,0,2}.All(x=>(values[0]*RowFraction.Of(x*x)+values[1]*RowFraction.Of(x)+values[2]-RowFraction.Of(RowPolynomial(d,x))).Zero);
        var matrix=RowContextMatrix(d);
        return values.All(v=>v.Num.Sign>0)&&matrix.All(row=>
            (RowFraction.Of(row[0])*values[0]+RowFraction.Of(row[1])*values[1]+RowFraction.Of(row[2])*values[2]-RowFraction.Of(row[3])).Zero);
    }
}
