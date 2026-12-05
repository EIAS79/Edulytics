using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// Source-scoped extension of the existing G11 Unit 3 exact engine.
internal static partial class UaeG11Unit3SystemsQuestions
{
    const string MatrixFundPrefix="uae.g11.unified.u03.l05.";
    private static bool MatrixFundSupports(string? f)=>f is
        MatrixFundPrefix+"matrix_dimensions" or MatrixFundPrefix+"matrix_entry" or
        MatrixFundPrefix+"matrix_type" or MatrixFundPrefix+"matrix_equality" or
        MatrixFundPrefix+"matrix_equality_variables" or MatrixFundPrefix+"matrix_data_order" or
        MatrixFundPrefix+"matrix_totals" or MatrixFundPrefix+"matrix_weighted_revenue" or
        MatrixFundPrefix+"matrix_table_comparison";

    private sealed record MatrixFundData(int Rows,int Cols,int I,int J,int Mode,int Seed,int A,int B,int C,int X,int Y,int Z);
    private static bool MatrixFundRead(IReadOnlyDictionary<string,int> p,out MatrixFundData d)
    {
        d=new(0,0,0,0,0,0,0,0,0,0,0,0);
        string[] keys=["rows","cols","i","j","mode","seed","a","b","c","x","y","z"];
        if(p.Count!=keys.Length||keys.Any(k=>!p.ContainsKey(k)))return false;
        d=new(p["rows"],p["cols"],p["i"],p["j"],p["mode"],p["seed"],p["a"],p["b"],p["c"],p["x"],p["y"],p["z"]);
        return d.Rows is >=1 and <=8&&d.Cols is >=1 and <=5&&d.I>=1&&d.I<=d.Rows&&d.J>=1&&d.J<=d.Cols&&
            d.Mode is >=0 and <=3&&d.Seed is >=0 and <=999&&d.A is >=2 and <=9&&d.B is >=2 and <=9&&d.C is >=2 and <=9&&
            d.X is >=-9 and <=9&&d.Y is >=-9 and <=9&&d.Z is >=-9 and <=9;
    }
    private static int[][] MatrixFundBase(MatrixFundData d,bool zero=false)=>
        Enumerable.Range(0,d.Rows).Select(i=>Enumerable.Range(0,d.Cols).Select(j=>zero?0:(d.Seed+13*i+7*j)%31-15).ToArray()).ToArray();
    private static int[][] MatrixFundPositive(MatrixFundData d,int rows,int cols,bool large=false)=>
        Enumerable.Range(0,rows).Select(i=>Enumerable.Range(0,cols).Select(j=>
            (10+(d.Seed+11*i+5*j)%97)*(large&&j==0?100000:1)).ToArray()).ToArray();
    private static int[][] MatrixFundOther(MatrixFundData d,int[][] a)
    {
        var b=a.Select(r=>r.ToArray()).ToArray();
        if(d.Mode==0)return b;
        if(d.Mode==1){b[d.I-1][d.J-1]++;return b;}
        if(d.Mode==2)return b.Select(r=>d.Cols<5?r.Concat(new[]{0}).ToArray():r.Take(4).ToArray()).ToArray();
        return b.Reverse().Select(r=>r.Reverse().ToArray()).ToArray();
    }
    private static int[] MatrixFundFlags(int[][] a)=>[a.Length==1?1:0,a[0].Length==1?1:0,a.Length==a[0].Length?1:0,a.All(r=>r.All(v=>v==0))?1:0];
    private static bool MatrixFundEqual(int[][] a,int[][] b)=>a.Length==b.Length&&a.Zip(b,(x,y)=>x.SequenceEqual(y)).All(x=>x);
    private static int[][] MatrixFundEquations(MatrixFundData d)=>d.Mode switch
    {
        0=>[[d.A,0,0,d.A*d.X],[0,d.B,0,d.B*d.Y]],
        1=>[[d.A,0,0,d.A*d.X],[0,d.B,0,d.B*d.Y],[0,0,d.C,d.C*d.Z]],
        2=>[[1,2,0,d.X+2*d.Y],[3,1,0,3*d.X+d.Y]],
        _=>[[d.A,0,0,d.A*d.X],[0,d.B,0,d.B*d.Y],[0,0,d.C,d.C*d.Z]]
    };
    private static string MatrixFundEqualityPrompt(MatrixFundData d)=>d.Mode switch
    {
        0=>$"إذا كانت [({d.A})x,({d.B})y]=[{d.A*d.X},{d.B*d.Y}]، أوجد x,y بالترتيب.",
        1=>$"إذا كانت [({d.A})x,{d.B*d.Y},({d.C})z]=[{d.A*d.X},({d.B})y,{d.C*d.Z}]، أوجد x,y,z بالترتيب.",
        2=>$"إذا كانت [x+2y] ؛ [3x+y] = [{d.X+2*d.Y}] ؛ [{3*d.X+d.Y}]، أوجد x,y بالترتيب.",
        _=>$"إذا كانت [({d.A})x−2,({d.B})y] ؛ [4,({d.C})z+1] = [{d.A*d.X-2},{d.B*d.Y}] ؛ [4,{d.C*d.Z+1}]، أوجد x,y,z بالترتيب."
    };
    private static int[][] MatrixFundOrdered(MatrixFundData d,int[][] a)=>d.Mode%2==0?a:a.OrderByDescending(r=>r[d.J-1]).ToArray();
    private static int[] MatrixFundTotals(int[][] a)=>a.Select(r=>r.Sum()).Concat(Enumerable.Range(0,a[0].Length).Select(j=>a.Sum(r=>r[j]))).Append(a.Sum(r=>r.Sum())).ToArray();
    private static int[] MatrixFundPrices(MatrixFundData d)=>[2+d.A%8,2+d.B%8];
    private static int[] MatrixFundRevenue(MatrixFundData d,int[][] a)
    {
        int[] prices=MatrixFundPrices(d);int[] per=a.Select(r=>r[0]*prices[0]+r[1]*prices[1]).ToArray();
        return per.Append(per.Sum()).ToArray();
    }
    private static (string Text,bool True)[] MatrixFundClaims(MatrixFundData d,int[][] a)
    {
        string Claim(string left,string right,int x,int y,int index)
        {
            bool ge=(x>=y)^(d.Mode==index);
            return left+(ge?" أكبر من أو يساوي ":" أقل من ")+right;
        }
        var a0=a[0][1]+(d.Mode==0?1:0);
        string b=Claim("مؤيدو المقترح 1","مؤيدي المقترح 2",a[0][0],a[1][0],1);
        string c=Claim("معارضو المقترح 2","مؤيديه",a[1][1],a[1][0],2);
        string e=Claim("مؤيدو المقترح 1","مؤيدي المقترح 3",a[0][0],a[2][0],3);
        bool Truth(string claim,int x,int y)=>claim.Contains("أكبر من أو يساوي",StringComparison.Ordinal)?x>=y:x<y;
        return [($"عدد معارضي المقترح 1 يساوي {a0}",a0==a[0][1]),(b,Truth(b,a[0][0],a[1][0])),(c,Truth(c,a[1][1],a[1][0])),(e,Truth(e,a[0][0],a[2][0]))];
    }
    private static Item BuildMatrixFund(string f,Random random)
    {
        int rows=random.Next(1,9),cols=random.Next(1,6);
        var p=new Dictionary<string,int>{{"rows",rows},{"cols",cols},{"i",random.Next(1,rows+1)},{"j",random.Next(1,cols+1)},
          {"mode",random.Next(4)},{"seed",random.Next(1000)},{"a",random.Next(2,10)},{"b",random.Next(2,10)},{"c",random.Next(2,10)},{"x",random.Next(-9,10)},{"y",random.Next(-9,10)},{"z",random.Next(-9,10)}};
        if(!MatrixFundRead(p,out var d))throw new InvalidOperationException("Invalid matrix data");
        var a=MatrixFundBase(d,f==MatrixFundPrefix+"matrix_type"&&d.Mode==1);
        var data=MatrixFundPositive(d,d.Rows,d.Cols,d.Mode==2);
        var small=MatrixFundPositive(d,3,2);
        var claims=MatrixFundClaims(d,small);
        string prompt=f switch
        {
            MatrixFundPrefix+"matrix_dimensions"=>$"حدد أبعاد المصفوفة A={RowMatrixText(a)}. أدخل عدد الصفوف ثم عدد الأعمدة.",
            MatrixFundPrefix+"matrix_entry"=>$"المصفوفة A={RowMatrixText(a)}. أوجد المدخل في الصف {d.I} والعمود {d.J}.",
            MatrixFundPrefix+"matrix_type"=>$"صنف المصفوفة {RowMatrixText(a)}. أدخل أربع قيم بالترتيب: هل هي مصفوفة صف، عمود، مربعة، صفرية؟ 1 نعم، 0 لا.",
            MatrixFundPrefix+"matrix_equality"=>$"هل المصفوفتان A={RowMatrixText(a)} وB={RowMatrixText(MatrixFundOther(d,a))} متساويتان؟ أدخل 1 لنعم أو 0 للا.",
            MatrixFundPrefix+"matrix_equality_variables"=>MatrixFundEqualityPrompt(d),
            MatrixFundPrefix+"matrix_data_order"=>$"بيانات سجلات مرتبة كما يلي، كل مجموعة سجل مستقل: {RowMatrixText(data)}. {(d.Mode%2==0?"حافظ على ترتيب السجلات المعطى.":$"رتب السجلات تنازليًا وفق العمود {d.J} مع نقل الصف كاملًا.")} أدخل المدخلات {d.Rows*d.Cols} صفًا بعد صف.",
            MatrixFundPrefix+"matrix_totals"=>$"تمثل المصفوفة {RowMatrixText(data)} كميات أصناف عبر فترات. أدخل مجاميع الصفوف ({d.Rows}) ثم مجاميع الأعمدة ({d.Cols}) ثم المجموع الكلي.",
            MatrixFundPrefix+"matrix_weighted_revenue"=>$"في ثلاثة أيام بيعت الكميات التالية من التذاكر والهدايا، كل صف يوم: {RowMatrixText(small)}. سعر التذكرة {MatrixFundPrices(d)[0]} دراهم والهدية {MatrixFundPrices(d)[1]} دراهم. أدخل إيراد كل يوم ثم المجموع بالدرهم.",
            MatrixFundPrefix+"matrix_table_comparison"=>$"مصفوفة تصويت: كل صف مقترح، والعمودان مؤيد ثم معارض: {RowMatrixText(small)}. أي عبارة غير صحيحة؟ "+string.Join(" ؛ ",claims.Select((x,k)=>$"{k+1}) {x.Text}"))+". أدخل رقم العبارة.",
            _=>throw new InvalidOperationException("Unsupported matrix family")
        };
        return new(f,prompt,SolveMatrixFund(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string SolveMatrixFund(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!MatrixFundSupports(f)||!MatrixFundRead(p,out var d))throw new InvalidOperationException("Invalid matrix parameters");
        var a=MatrixFundBase(d,f==MatrixFundPrefix+"matrix_type"&&d.Mode==1);
        var data=MatrixFundPositive(d,d.Rows,d.Cols,d.Mode==2);
        var small=MatrixFundPositive(d,3,2);
        return f switch
        {
            MatrixFundPrefix+"matrix_dimensions"=>RowFlat([d.Rows,d.Cols]),
            MatrixFundPrefix+"matrix_entry"=>N(a[d.I-1][d.J-1]),
            MatrixFundPrefix+"matrix_type"=>RowFlat(MatrixFundFlags(a)),
            MatrixFundPrefix+"matrix_equality"=>N(MatrixFundEqual(a,MatrixFundOther(d,a))?1:0),
            MatrixFundPrefix+"matrix_equality_variables"=>RowFlat(d.Mode is 0 or 2?[d.X,d.Y]:[d.X,d.Y,d.Z]),
            MatrixFundPrefix+"matrix_data_order"=>RowFlat(MatrixFundOrdered(d,data).SelectMany(r=>r)),
            MatrixFundPrefix+"matrix_totals"=>RowFlat(MatrixFundTotals(data)),
            MatrixFundPrefix+"matrix_weighted_revenue"=>RowFlat(MatrixFundRevenue(d,small)),
            MatrixFundPrefix+"matrix_table_comparison"=>N(d.Mode+1),
            _=>throw new InvalidOperationException()
        };
    }
    private static bool VerifyMatrixFund(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!MatrixFundSupports(f)||!MatrixFundRead(p,out var d)||string.IsNullOrWhiteSpace(raw)||raw.Length>1024)return false;
        var q=Normalize(raw).Trim('(',')','[',']').Split(',');
        var a=MatrixFundBase(d,f==MatrixFundPrefix+"matrix_type"&&d.Mode==1);
        if(f==MatrixFundPrefix+"matrix_dimensions")return q.Length==2&&Eq(q[0],a.Length)&&Eq(q[1],a[0].Length);
        if(f==MatrixFundPrefix+"matrix_entry")return q.Length==1&&Eq(q[0],a[d.I-1][d.J-1]);
        if(f==MatrixFundPrefix+"matrix_type")return RowEntries(q,MatrixFundFlags(a));
        if(f==MatrixFundPrefix+"matrix_equality")
        {
            var b=MatrixFundOther(d,a);
            bool same=a.Length==b.Length;
            for(int x=0;same&&x<a.Length;x++)
            {
                if(a[x].Length!=b[x].Length){same=false;break;}
                for(int y=0;y<a[x].Length;y++)if(a[x][y]!=b[x][y]){same=false;break;}
            }
            return q.Length==1&&Eq(q[0],same?1:0);
        }
        if(f==MatrixFundPrefix+"matrix_equality_variables")
        {
            int n=d.Mode is 0 or 2?2:3;if(q.Length!=n)return false;
            var values=new RowFraction[n];
            for(int k=0;k<n;k++){if(!Rational(q[k],out long num,out long den)||den==0)return false;values[k]=new(num,den);}
            foreach(var eq in MatrixFundEquations(d))
            {
                var lhs=RowFraction.Of(0);
                for(int k=0;k<n;k++)lhs=lhs+RowFraction.Of(eq[k])*values[k];
                if(!(lhs-RowFraction.Of(eq[3])).Zero)return false;
            }
            return true;
        }
        var data=MatrixFundPositive(d,d.Rows,d.Cols,d.Mode==2);
        if(f==MatrixFundPrefix+"matrix_data_order")
        {
            if(q.Length!=d.Rows*d.Cols)return false;
            var used=new HashSet<int>();int prev=0;
            for(int x=0;x<d.Rows;x++)
            {
                int found=-1;
                for(int y=0;y<d.Rows;y++)if(!used.Contains(y)&&Enumerable.Range(0,d.Cols).All(k=>Eq(q[x*d.Cols+k],data[y][k]))){found=y;break;}
                if(found<0)return false;
                if(d.Mode%2==0&&found!=x)return false;
                int key=data[found][d.J-1];
                if(d.Mode%2!=0&&x>0&&key>prev)return false;
                used.Add(found);prev=key;
            }
            return used.Count==d.Rows;
        }
        if(f==MatrixFundPrefix+"matrix_totals")
        {
            if(q.Length!=d.Rows+d.Cols+1)return false;
            int grand=0;var column=new int[d.Cols];
            for(int x=0;x<d.Rows;x++)
            {
                int total=0;for(int y=0;y<d.Cols;y++){total+=data[x][y];column[y]+=data[x][y];grand+=data[x][y];}
                if(!Eq(q[x],total))return false;
            }
            return Enumerable.Range(0,d.Cols).All(y=>Eq(q[d.Rows+y],column[y]))&&Eq(q[^1],grand);
        }
        var small=MatrixFundPositive(d,3,2);
        if(f==MatrixFundPrefix+"matrix_weighted_revenue")
        {
            if(q.Length!=4)return false;var prices=MatrixFundPrices(d);int grand=0;
            for(int row=0;row<3;row++)
            {
                int value=small[row][0]*prices[0]+small[row][1]*prices[1];grand+=value;
                if(!Eq(q[row],value))return false;
            }
            return Eq(q[3],grand);
        }
        var falseClaims=MatrixFundClaims(d,small).Select((x,k)=>(x.True,Index:k+1)).Where(x=>!x.True).ToArray();
        return q.Length==1&&falseClaims.Length==1&&Eq(q[0],falseClaims[0].Index);
    }
}
