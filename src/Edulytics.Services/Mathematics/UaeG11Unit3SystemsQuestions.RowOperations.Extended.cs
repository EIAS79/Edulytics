using System.Globalization;
using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// Bounded extension of the existing G11 Unit 3 engine; written, not run.
internal static partial class UaeG11Unit3SystemsQuestions
{
    private static bool RowExtendedSupports(string? f)=>f is
        RowPrefix+"echelon_matrix" or RowPrefix+"reduced_matrix" or
        RowPrefix+"four_variable_free_parameter" or RowPrefix+"four_variable_augmented_matrix" || RowSourceSupports(f);

    private readonly record struct RowFraction
    {
        public BigInteger Num { get; }
        public BigInteger Den { get; }
        public bool Zero=>Num.IsZero;
        public RowFraction(BigInteger n,BigInteger d)
        {
            if(d.IsZero)throw new DivideByZeroException();
            if(d.Sign<0){n=-n;d=-d;}
            var g=BigInteger.GreatestCommonDivisor(BigInteger.Abs(n),d);
            Num=n/g;Den=d/g;
        }
        public static RowFraction Of(int i)=>new(i,1);
        public static RowFraction operator +(RowFraction a,RowFraction b)=>new(a.Num*b.Den+b.Num*a.Den,a.Den*b.Den);
        public static RowFraction operator -(RowFraction a,RowFraction b)=>new(a.Num*b.Den-b.Num*a.Den,a.Den*b.Den);
        public static RowFraction operator *(RowFraction a,RowFraction b)=>new(a.Num*b.Num,a.Den*b.Den);
        public static RowFraction operator /(RowFraction a,RowFraction b)=>new(a.Num*b.Den,a.Den*b.Num);
        public override string ToString()=>Den.IsOne?Num.ToString(CultureInfo.InvariantCulture):FormattableString.Invariant($"{Num}/{Den}");
    }
    private static bool RowExtendedRead(IReadOnlyDictionary<string,int> p,out RowData d,out int w,out int size,out int scale)
    {
        w=0;size=0;scale=0;
        if(!ReadRow(p,out d)||!p.TryGetValue("w",out w)||!p.TryGetValue("size",out size)||!p.TryGetValue("scale",out scale))return false;
        return p.Count==11&&w is >=-5 and <=5&&size is >=2 and <=5&&scale is 1 or 2 or 5 or 10;
    }
    private static int[][] RowFourMatrix(RowData d,int w,bool square)
    {
        int[] a=[1,d.A,d.B,d.K,d.X+d.A*d.Y+d.B*d.Z+d.K*w];
        int[] b=[0,1,d.C,d.B,d.Y+d.C*d.Z+d.B*w];
        int[] c=[0,0,1,d.A,d.Z+d.A*w];
        int[] r1=a;
        int[] r2=b.Select((v,i)=>v+d.K*a[i]).ToArray();
        int[] r3=c.Select((v,i)=>v-a[i]+2*b[i]).ToArray();
        if(!square)return [r1,r2,r3];
        int[] r4=[0,0,0,1,w];
        return [r1,r2,r3,r4.Select((v,i)=>v+b[i]-c[i]).ToArray()];
    }
    private static int[][] RowExtendedMatrix(string f,RowData d,int w,int size)=>
        f==RowPrefix+"four_variable_free_parameter"?RowFourMatrix(d,w,false):
        f==RowPrefix+"four_variable_augmented_matrix"?RowFourMatrix(d,w,true):
        size==5?RowFourMatrix(d,w,true):size==4?RowFourMatrix(d,w,false):size==2?RowTwoMatrix(d):RowMatrix(d,d.Mode);

    private static string RowScaledText(int[][] a,int scale)=>string.Join(" ؛ ",a.Select(r=>"["+string.Join(",",r.Select(v=>new RowFraction(v,scale).ToString()))+"]"));
    private static string RowScaledEquations(int[][] a,int scale)=>string.Join(" ؛ ",a.Select(r=>
        string.Join("+",r.Take(r.Length-1).Select((v,i)=>$"({new RowFraction(v,scale)}){"xyzw"[i]}"))+"="+new RowFraction(r[^1],scale)));
    private static RowFraction[][] RowEliminate(int[][] a,bool reduced)
    {
        var b=a.Select(r=>r.Select(RowFraction.Of).ToArray()).ToArray();
        int row=0,cols=b[0].Length;
        for(int col=0;col<cols&&row<b.Length;col++)
        {
            int k=row;while(k<b.Length&&b[k][col].Zero)k++;
            if(k==b.Length)continue;
            (b[k],b[row])=(b[row],b[k]);
            var pivot=b[row][col];for(int j=0;j<cols;j++)b[row][j]=b[row][j]/pivot;
            for(int i=reduced?0:row+1;i<b.Length;i++)
            {
                if(i==row)continue;
                var factor=b[i][col];if(factor.Zero)continue;
                for(int j=0;j<cols;j++)b[i][j]=b[i][j]-factor*b[row][j];
            }
            row++;
        }
        return b;
    }
    private static string RowFractionFlat(IEnumerable<RowFraction> a)=>string.Join(",",a.Select(v=>v.ToString()));
    private static int[] RowFourFreeExpected(RowData d,int w)
    {
        int sz=-d.A,sy=d.C*d.A-d.B,sx=-d.A*sy-d.B*sz-d.K;
        return [d.X-sx*w,sx,d.Y-sy*w,sy,d.Z-sz*w,sz];
    }
    private static Item BuildRowExtended(string f,Random random)
    {
        if(RowSourceSupports(f))return BuildRowSource(f,random);
        int Nonzero()=>random.Next(1,5)*(random.Next(2)==0?-1:1);
        var p=new Dictionary<string,int>{{"a",Nonzero()},{"b",Nonzero()},{"c",Nonzero()},
          {"x",random.Next(-5,6)},{"y",random.Next(-5,6)},{"z",random.Next(-5,6)},{"k",Nonzero()},{"mode",random.Next(3)},
          {"w",random.Next(-5,6)},{"size",random.Next(2,6)},{"scale",new[]{1,2,5,10}[random.Next(4)]}};
        if(!RowExtendedRead(p,out var d,out var w,out var size,out var scale))throw new InvalidOperationException("Invalid row extension parameters");
        var a=RowExtendedMatrix(f,d,w,size);
        string prompt=f switch
        {
            RowPrefix+"echelon_matrix"=>$"استخدم حذف جاوس لتحويل المصفوفة الموسعة {RowScaledText(a,scale)} إلى نموذج درجة الصف بمحاور تساوي 1. أدخل {a.Length*a[0].Length} قيمة بالترتيب صفاً بعد صف، بما فيها عمود الثوابت.",
            RowPrefix+"reduced_matrix"=>$"استخدم حذف جاوس–جوردان لإيجاد نموذج درجة الصف المختزل للمصفوفة الموسعة {RowScaledText(a,scale)}. أدخل {a.Length*a[0].Length} قيمة بالترتيب صفاً بعد صف.",
            RowPrefix+"four_variable_free_parameter"=>$"حل النظام {RowScaledEquations(a,scale)}. ضع w=t. إذا كان x=p+qt وy=r+st وz=u+vt، أدخل p,q,r,s,u,v بالترتيب.",
            RowPrefix+"four_variable_augmented_matrix"=>$"اكتب المصفوفة الموسعة للنظام {RowScaledEquations(a,scale)} بترتيب x,y,z,w ثم الثابت. أدخل عشرين قيمة صفاً بعد صف.",
            _=>throw new InvalidOperationException()
        };
        return new(f,prompt,SolveRowExtended(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string SolveRowExtended(string f,IReadOnlyDictionary<string,int> p)
    {
        if(RowSourceSupports(f))return SolveRowSource(f,p);
        if(!RowExtendedSupports(f)||!RowExtendedRead(p,out var d,out var w,out var size,out var scale))throw new InvalidOperationException("Invalid row extension parameters");
        var a=RowExtendedMatrix(f,d,w,size);
        return f switch
        {
            RowPrefix+"echelon_matrix"=>RowFractionFlat(RowEliminate(a,false).SelectMany(r=>r)),
            RowPrefix+"reduced_matrix"=>RowFractionFlat(RowEliminate(a,true).SelectMany(r=>r)),
            RowPrefix+"four_variable_free_parameter"=>RowFlat(RowFourFreeExpected(d,w)),
            RowPrefix+"four_variable_augmented_matrix"=>RowFractionFlat(a.SelectMany(r=>r).Select(v=>new RowFraction(v,scale))),
            _=>throw new InvalidOperationException()
        };
    }
    // Independent exact row-span verifier: compare the submitted echelon basis with
    // the original rows via elimination in the submitted basis, not the generated answer.
    // Rank is independently determined from integer minors of the original 3-row matrix.
    private static int RowSubmittedForm(RowFraction[][] b,bool reduced,out int[] pivots)
    {
        var pp=new List<int>();int prev=-1;bool seenZero=false;
        for(int i=0;i<b.Length;i++)
        {
            int k=Array.FindIndex(b[i],v=>!v.Zero);
            if(k<0){seenZero=true;continue;}
            if(seenZero||k<=prev||!b[i][k].Equals(RowFraction.Of(1))){pivots=[];return -1;}
            if(reduced)for(int j=0;j<i;j++)if(!b[j][k].Zero){pivots=[];return -1;}
            pp.Add(k);prev=k;
        }
        pivots=pp.ToArray();return pivots.Length;
    }
    private static bool RowInSubmittedSpan(int[] original,RowFraction[][] submitted,int[] pivots)
    {
        var rest=original.Select(RowFraction.Of).ToArray();
        for(int r=0;r<pivots.Length;r++)
        {
            var factor=rest[pivots[r]];
            for(int j=0;j<rest.Length;j++)rest[j]=rest[j]-factor*submitted[r][j];
        }
        return rest.All(x=>x.Zero);
    }
    private static bool VerifyRowExtended(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(RowSourceSupports(f))return VerifyRowSource(f,p,raw);
        if(!RowExtendedSupports(f)||!RowExtendedRead(p,out var d,out var w,out var size,out var scale)||string.IsNullOrWhiteSpace(raw)||raw.Length>512)return false;
        var a=RowExtendedMatrix(f,d,w,size);
        var q=Normalize(raw).Trim('(',')','[',']').Split(',');
        if(f==RowPrefix+"four_variable_augmented_matrix")
        {
            var v=a.SelectMany(r=>r).ToArray();return q.Length==v.Length&&q.Select((x,i)=>Eq(x,v[i],scale)).All(x=>x);
        }
        int count=f==RowPrefix+"four_variable_free_parameter"?6:a.Length*a[0].Length;
        if(q.Length!=count)return false;
        var fractions=new RowFraction[count];
        for(int i=0;i<count;i++)
        {
            if(!Rational(q[i],out long n,out long den)||den==0)return false;
            fractions[i]=new(n,den);
        }
        if(f==RowPrefix+"four_variable_free_parameter")
        {
            if(RowRank(a,3)!=3)return false;
            return a.All(r=>
                (RowFraction.Of(r[0])*fractions[0]+RowFraction.Of(r[1])*fractions[2]+RowFraction.Of(r[2])*fractions[4]-RowFraction.Of(r[4])).Zero &&
                (RowFraction.Of(r[0])*fractions[1]+RowFraction.Of(r[1])*fractions[3]+RowFraction.Of(r[2])*fractions[5]+RowFraction.Of(r[3])).Zero);
        }
        int cols=a[0].Length;
        var submitted=fractions.Chunk(cols).ToArray();
        int rank=RowSubmittedForm(submitted,f==RowPrefix+"reduced_matrix",out var pivots);
        return rank==RowRankByMinors(a,cols)&&a.All(row=>RowInSubmittedSpan(row,submitted,pivots));
    }
}
