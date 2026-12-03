using System.Numerics;
using Edulytics.Core.Enums;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    private static bool MatrixProductTaskSupports(string? f)=>f is
        MatrixProductPrefix+"matrix_power" or MatrixProductPrefix+"matrix_equation_exact" or
        MatrixProductPrefix+"matrix_polygon_area" or MatrixProductPrefix+"matrix_contextual_product" or
        MatrixProductPrefix+"matrix_symbolic_product" or MatrixProductPrefix+"matrix_discount_tax" or
        MatrixProductPrefix+"matrix_weighted_comparison" or MatrixProductPrefix+"matrix_product_unknown" or
        MatrixProductPrefix+"matrix_expression" or MatrixProductPrefix+"matrix_inverse_pair" or
        MatrixProductPrefix+"review_linear_regression" or MatrixProductPrefix+"review_exponential_regression" or
        MatrixProductPrefix+"review_missing_mean" or MatrixProductPrefix+"review_midpoint" or MatrixProductPrefix+"review_multiset_permutation";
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
    private static int[][][] TaskSymbolic(ProductData d,int salt,int rows,int cols,bool constant=false)=>Enumerable.Range(0,rows)
        .Select(i=>Enumerable.Range(0,cols).Select(j=>Enumerable.Range(0,3)
            .Select(k=>constant&&k>0?0:(d.Seed*(salt+1)+7*i+5*j+11*k+3*i*j+salt)%9-4).ToArray()).ToArray()).ToArray();
    private static int[][][] TaskSymbolicA(ProductData d)=>TaskSymbolic(d,1,d.Mode>=2?3:2,2);
    private static int[][][] TaskSymbolicB(ProductData d)=>TaskSymbolic(d,2,d.Mode==1?3:2,d.Mode==2?1:2,d.Mode==3);
    private static int[][][] TaskSymbolicC(ProductData d)=>TaskSymbolic(d,3,2,1);
    private static string TaskPolynomial(int[] c)=>$"({c[0]}+({c[1]})x+({c[2]})y)";
    private static string TaskSymbolicText(int[][][] a)=>string.Join(" ؛ ",a.Select(r=>"["+string.Join(",",r.Select(TaskPolynomial))+"]"));
    private static string TaskSymbolicPrompt(ProductData d)
    {
        string prompt=$"A={TaskSymbolicText(TaskSymbolicA(d))} وB={TaskSymbolicText(TaskSymbolicB(d))}. ";
        if(d.Mode==3)prompt+=$"C={TaskSymbolicText(TaskSymbolicC(d))}. أوجد (AB)C. ";
        else prompt+="أوجد AB. ";
        return prompt+"إن لم يكن حاصل الضرب معرفًا اكتب غير معرف؛ وإلا أدخل لكل مدخل صفًا بعد صف معاملات 1،x،y،x²،xy،y² بهذا الترتيب (ست قيم).";
    }
    private static int[] TaskSymbolicCoefficients(ProductData d)
    {
        var a=TaskSymbolicA(d);var b=TaskSymbolicB(d);
        if(d.Mode==1)return [];
        if(d.Mode==3)
        {
            // B is constant, so (AB) has degree at most one.
            var middle=Enumerable.Range(0,a.Length).Select(i=>Enumerable.Range(0,b[0].Length).Select(j=>
                Enumerable.Range(0,3).Select(coef=>Enumerable.Range(0,a[0].Length).Sum(k=>a[i][k][coef]*b[k][j][0])).ToArray()).ToArray()).ToArray();
            a=middle;b=TaskSymbolicC(d);
        }
        var result=new List<int>();
        for(int i=0;i<a.Length;i++)for(int j=0;j<b[0].Length;j++)
        {
            var c=new int[6];
            for(int k=0;k<a[0].Length;k++)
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

    private static int[][] TaskDiscountPrices(ProductData d)=>TaskPositive(d,d.M,d.N,8)
        .Select(r=>r.Select(v=>160+80*v).ToArray()).ToArray();
    private static int TaskDiscountRate(ProductData d,int j)=>1000+500*((d.Seed+j)%3);
    private static int TaskTaxRate(ProductData d)=>d.Mode%2==0?625:500;
    private static long[] TaskDiscountNumerators(ProductData d)
    {
        var p=TaskDiscountPrices(d);var discounted=new List<long>();var taxed=new List<long>();var tax=new List<long>();
        for(int i=0;i<d.M;i++)for(int j=0;j<d.N;j++)
        {
            long v=(long)p[i][j]*(10000-TaskDiscountRate(d,j));
            discounted.Add(v*10000);taxed.Add(v*(10000+TaskTaxRate(d)));tax.Add(v*TaskTaxRate(d));
        }
        return discounted.Concat(taxed).Concat(tax).ToArray();
    }
    private static int[] TaskWeights(ProductData d)=>TaskPositive(d,d.K,1,7).Select(r=>r[0]).ToArray();
    private static long[] TaskWeightedAnswer(ProductData d)
    {
        var q=TaskQuantity(d);var p=TaskWeights(d);
        var sums=q.Select(r=>r.Select((v,k)=>(long)v*p[k]).Sum()).ToArray();
        return sums.Concat(new long[]{Array.IndexOf(sums,sums.Max())+1,sums.Sum()}).ToArray();
    }
    private static (int A,int B,int C,int D,int X,int Y) TaskUnknown(ProductData d)
        =>(1+d.Seed%5,1+(d.Seed/5)%5,1+(d.Seed/25)%5,1+(d.Seed/125)%5,d.Seed%11-5,(d.Seed/11)%11-5);
    private static int[][] TaskExprA(ProductData d)=>ProductMatrix(d,d.M,d.K,0);
    private static int[][] TaskExprB(ProductData d)=>ProductMatrix(d,d.K,d.N,1);
    private static int[][] TaskExprC(ProductData d)=>d.Mode switch
    {
        0=>ProductMatrix(d,d.M,d.N,2),
        1=>ProductMatrix(d,d.M,d.N%4+1,2),
        2=>ProductMatrix(d,d.K,d.N,2),
        _=>ProductMatrix(d,d.M,d.K,2)
    };
    private static int[][] TaskAdd(int[][] a,int[][] b)=>a.Select((r,i)=>r.Select((v,j)=>v+b[i][j]).ToArray()).ToArray();
    private static string TaskExprAnswer(ProductData d)
    {
        if(d.Mode==1)return "غير معرف";
        var a=TaskExprA(d);var b=TaskExprB(d);var c=TaskExprC(d);
        var result=d.Mode switch{0=>TaskAdd(TaskMultiply(a,b),c),2=>TaskMultiply(a,TaskAdd(b,c)),_=>TaskMultiply(TaskAdd(a,c),b)};
        return TaskFlatten(result);
    }
    private static int[][] TaskPairA(ProductData d)=>new[]{new[]{1,d.Seed%9-4},new[]{0,1}};
    private static int[][] TaskPairB(ProductData d)=>new[]{new[]{1,4-d.Seed%9+(d.Mode%2)},new[]{0,1}};


    private static int ReviewLinearA(ProductData d)=>80+5*(d.Seed%9);
    private static int ReviewLinearB(ProductData d)=>5+d.Seed%7;
    private static int[] ReviewLinearData(ProductData d)
    {
        int a=ReviewLinearA(d),b=ReviewLinearB(d),r=1+d.Seed%4;
        return [a+r,a+b-r,a+2*b-r,a+3*b+r];
    }
    private static int ReviewExpA(ProductData d)=>20*(1+d.Seed%5);
    private static int ReviewExpB(ProductData d)=>2+d.Seed%2;
    private static int[] ReviewExpData(ProductData d)
    {
        int a=ReviewExpA(d),b=ReviewExpB(d);
        return [5*a/4,4*a*b/5,4*a*b*b/5,5*a*b*b*b/4];
    }
    private static int ReviewMeanRest(ProductData d)=>5+d.Seed%16;
    private static int ReviewMeanPart(ProductData d)=>3+(d.Seed/16)%12;
    private static int[] ReviewMidpointData(ProductData d)=>[d.Seed%19-9,(d.Seed/19)%19-9,(d.Seed+7)%19-9,(d.Seed/19+5)%19-9];
    private static long ReviewFactorial(int n){long f=1;for(int i=2;i<=n;i++)f*=i;return f;}
    private static int ReviewPermutationN(ProductData d)=>6+d.Seed%3;
    private static int ReviewPermutationK(ProductData d)=>2+(d.Seed/3)%2;

    private static Item BuildMatrixProductTask(string f,Random random)
    {
        var p=new Dictionary<string,int>{{"m",random.Next(1,5)},{"k",random.Next(1,5)},{"p",1},{"n",random.Next(1,5)},
            {"seed",random.Next(1000)},{"den",random.Next(1,4)},{"mode",random.Next(4)}};
        if(!ProductRead(p,out var d))throw new InvalidOperationException();
        var a=TaskEquationA(d);var x=TaskEquationX(d);
        var prices=TaskPrices(d);
        if(d.Mode%2==1)for(int i=0;i<prices.Length;i++)prices[i][1]+=prices[i][0];
        var u=TaskUnknown(d);
        string prompt=f switch
        {
            MatrixProductPrefix+"matrix_power"=>$"A={ProductText(TaskPowerBase(d),1)}. أوجد A^{TaskExponent(d)} بالضرب المصفوفي. أدخل العناصر صفًا بعد صف.",
            MatrixProductPrefix+"matrix_equation_exact"=>d.Mode>=2?$"A={ProductText(a,1)} وXA={ProductText(TaskMultiply(x,a),d.Den)}. أوجد X وأدخل عناصرها الدقيقة صفًا بعد صف.":$"A={ProductText(a,1)} وAX={ProductText(TaskMultiply(a,x),d.Den)}. أوجد X وأدخل عناصرها الدقيقة صفًا بعد صف.",
            MatrixProductPrefix+"matrix_polygon_area"=>$"رؤوس مضلع بسيط مرتبة على حدوده: {ProductText(TaskPolygon(d),1)}. احسب المساحة بالمحددات بتقسيمه إلى مثلثات. أدخل المساحة الكلية.",
            MatrixProductPrefix+"matrix_contextual_product"=>d.Mode%2==0?$"كميات الأصناف للمتاجر Q={ProductText(TaskQuantity(d),1)}، والأسعار خلال فترتين P={ProductText(prices,1)} بالدرهم. احسب إيراد كل متجر لكل فترة QP، واكتب العناصر صفًا بعد صف.":$"كميات الأصناف Q={ProductText(TaskQuantity(d),1)}، وعمودا P={ProductText(prices,1)} هما سعر الشراء ثم البيع بالدرهم. لكل متجر أدخل التكلفة ثم الإيراد ثم الربح.",
            MatrixProductPrefix+"matrix_symbolic_product"=>TaskSymbolicPrompt(d),
            MatrixProductPrefix+"matrix_discount_tax"=>$"أسعار الأصناف بالدرهم P={ProductText(TaskDiscountPrices(d),1)}. خصم الأعمدة بالنسب {string.Join("،",Enumerable.Range(0,d.N).Select(j=>N(TaskDiscountRate(d,j),100)+"%"))} ثم ضريبة {N(TaskTaxRate(d),100)}%. أدخل كل الأسعار بعد الخصم ثم بعد الضريبة ثم قيم الضريبة، صفًا بعد صف، دون تقريب.",
            MatrixProductPrefix+"matrix_weighted_comparison"=>$"مصفوفة الكميات Q={ProductText(TaskQuantity(d),1)}، ومتجه النقاط أو الأسعار P={ProductText(TaskWeights(d).Select(v=>new[]{v}).ToArray(),1)}. أدخل ناتج كل صف ثم رقم أعلى صف (الأول عند التعادل) ثم المجموع الكلي.",
            MatrixProductPrefix+"matrix_product_unknown"=>$"إذا كان [{u.A}x,{u.B}y] ؛ [{u.C}x,−{u.D}y] مضروبًا في [2] ؛ [3] يساوي [{2*u.A*u.X+3*u.B*u.Y}] ؛ [{2*u.C*u.X-3*u.D*u.Y}]، أوجد x ثم y.",
            MatrixProductPrefix+"matrix_expression"=>$"A={ProductText(TaskExprA(d),1)}، B={ProductText(TaskExprB(d),1)}، C={ProductText(TaskExprC(d),1)}. احسب {(d.Mode is 0 or 1?"AB+C":d.Mode==2?"A(B+C)":"(A+C)B")}. أدخل جميع العناصر صفًا بعد صف أو غير معرف.",
            MatrixProductPrefix+"matrix_inverse_pair"=>$"A={ProductText(TaskPairA(d),1)} وB={ProductText(TaskPairB(d),1)}. تحقق من AB وBA. أدخل 1 إذا كانتا متعاكستين و0 إذا لم تكونا.",
            MatrixProductPrefix+"review_linear_regression"=>$"بيانات y عند t=0,1,2,3 هي {string.Join(",",ReviewLinearData(d))}. أوجد خط الانحدار بالمربعات الصغرى y=a+bt. أدخل a ثم b ثم التوقع عند t=6.",
            MatrixProductPrefix+"review_exponential_regression"=>$"بيانات y الموجبة عند t=0,1,2,3 هي {string.Join(",",ReviewExpData(d))}. أوجد انحدار ln(y) خطيًا على t للحصول على y=a×b^t. أدخل a ثم b ثم التوقع عند t=4.",
            MatrixProductPrefix+"review_missing_mean"=>$"متوسط أربعة أعداد هو {N(2L*ReviewMeanRest(d)+2L*ReviewMeanPart(d),4)} ومتوسط اثنين منها {ReviewMeanPart(d)}. أوجد متوسط العددين الآخرين.",
            MatrixProductPrefix+"review_midpoint"=>$"طرفا قطر مستطيل هما ({ReviewMidpointData(d)[0]},{ReviewMidpointData(d)[1]}) و({ReviewMidpointData(d)[2]},{ReviewMidpointData(d)[3]}). أوجد إحداثيي نقطة تقاطع قطريه بالترتيب.",
            MatrixProductPrefix+"review_multiset_permutation"=>$"لديك {ReviewPermutationN(d)} بطاقات؛ {ReviewPermutationK(d)} منها تحمل الحرف م والباقي حروف مختلفة عن م وعن بعضها. كم ترتيبًا مختلفًا لجميع البطاقات؟",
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
            MatrixProductPrefix+"matrix_symbolic_product"=>d.Mode==1?"غير معرف":string.Join(",",TaskSymbolicCoefficients(d)),
            MatrixProductPrefix+"matrix_discount_tax"=>string.Join(",",TaskDiscountNumerators(d).Select(v=>N(v,100000000))),
            MatrixProductPrefix+"matrix_weighted_comparison"=>string.Join(",",TaskWeightedAnswer(d)),
            MatrixProductPrefix+"matrix_product_unknown"=>N(TaskUnknown(d).X)+","+N(TaskUnknown(d).Y),
            MatrixProductPrefix+"matrix_expression"=>TaskExprAnswer(d),
            MatrixProductPrefix+"matrix_inverse_pair"=>d.Mode%2==0?"1":"0",
            MatrixProductPrefix+"review_linear_regression"=>$"{ReviewLinearA(d)},{ReviewLinearB(d)},{ReviewLinearA(d)+6*ReviewLinearB(d)}",
            MatrixProductPrefix+"review_exponential_regression"=>$"{ReviewExpA(d)},{ReviewExpB(d)},{ReviewExpA(d)*ReviewExpB(d)*ReviewExpB(d)*ReviewExpB(d)*ReviewExpB(d)}",
            MatrixProductPrefix+"review_missing_mean"=>N(ReviewMeanRest(d)),
            MatrixProductPrefix+"review_midpoint"=>N(ReviewMidpointData(d)[0]+ReviewMidpointData(d)[2],2)+","+N(ReviewMidpointData(d)[1]+ReviewMidpointData(d)[3],2),
            MatrixProductPrefix+"review_multiset_permutation"=>N(ReviewFactorial(ReviewPermutationN(d))/ReviewFactorial(ReviewPermutationK(d))),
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
            var a=TaskEquationA(d);var x=TaskEquationX(d);int eqRows=x.Length,eqCols=x[0].Length;
            if(q.Length!=eqRows*eqCols)return false;
            bool right=d.Mode>=2;var target=right?TaskMultiply(x,a):TaskMultiply(a,x);
            for(int i=0;i<eqRows;i++)for(int j=0;j<eqCols;j++)
            {
                var values=right?Enumerable.Range(0,eqCols).Select(k=>q[i*eqCols+k]).ToArray():Enumerable.Range(0,eqRows).Select(k=>q[k*eqCols+j]).ToArray();
                var factors=right?Enumerable.Range(0,eqCols).Select(k=>a[k][j]).ToArray():a[i];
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
        if(f==MatrixProductPrefix+"matrix_discount_tax")
        {
            int size=d.M*d.N;if(q.Length!=3*size)return false;
            var price=TaskDiscountPrices(d);
            for(int i=0;i<d.M;i++)for(int j=0;j<d.N;j++)
            {
                int k=i*d.N+j;long discounted=(long)price[i][j]*(10000-TaskDiscountRate(d,j));
                long tax=discounted*TaskTaxRate(d);
                if(!Eq(q[k],discounted,10000)||!Eq(q[k+size],discounted*10000+tax,100000000)||!Eq(q[k+2*size],tax,100000000))return false;
            }
            return true;
        }
        if(f==MatrixProductPrefix+"matrix_weighted_comparison")
        {
            if(q.Length!=d.M+2)return false;var qty=TaskQuantity(d);var w=TaskWeights(d);
            long total=0,best=long.MinValue;int index=0;
            for(int i=0;i<d.M;i++)
            {
                long sum=0;for(int j=0;j<d.K;j++)sum+=(long)qty[i][j]*w[j];
                if(!Eq(q[i],sum))return false;total+=sum;if(sum>best){best=sum;index=i+1;}
            }
            return Eq(q[d.M],index)&&Eq(q[d.M+1],total);
        }
        if(f==MatrixProductPrefix+"matrix_product_unknown")
        {
            if(q.Length!=2)return false;var u=TaskUnknown(d);
            return TaskExactSum(q,[2*u.A,3*u.B],2*u.A*u.X+3*u.B*u.Y)
                &&TaskExactSum(q,[2*u.C,-3*u.D],2*u.C*u.X-3*u.D*u.Y);
        }
        if(f==MatrixProductPrefix+"matrix_expression")
        {
            if(d.Mode==1)return Normalize(raw).Trim() is "غير معرف" or "غير معرفة" or "غير معرّف" || Normalize(raw).Trim().Equals("undefined",StringComparison.OrdinalIgnoreCase);
            if(q.Length!=d.M*d.N)return false;
            var a=TaskExprA(d);var b=TaskExprB(d);var c=TaskExprC(d);
            for(int i=0;i<d.M;i++)for(int j=0;j<d.N;j++)
            {
                long sum=d.Mode==0?c[i][j]:0;
                for(int k=0;k<d.K;k++)
                {
                    sum+=(long)a[i][k]*b[k][j];
                    if(d.Mode==2)sum+=(long)a[i][k]*c[k][j];
                    if(d.Mode==3)sum+=(long)c[i][k]*b[k][j];
                }
                if(!Eq(q[i*d.N+j],sum))return false;
            }
            return true;
        }
        if(f==MatrixProductPrefix+"matrix_inverse_pair")
        {
            var a=TaskPairA(d);var b=TaskPairB(d);bool inverse=true;
            for(int i=0;i<2;i++)for(int j=0;j<2;j++)
            {
                long ab=0,ba=0;for(int k=0;k<2;k++){ab+=(long)a[i][k]*b[k][j];ba+=(long)b[i][k]*a[k][j];}
                if(ab!=(i==j?1:0)||ba!=(i==j?1:0))inverse=false;
            }
            return q.Length==1&&Eq(q[0],inverse?1:0);
        }
        if(f==MatrixProductPrefix+"review_linear_regression")
        {
            if(q.Length!=3)return false;var data=ReviewLinearData(d);var ab=q.Take(2).ToArray();
            return TaskExactSum(ab,[4,6],data.Sum())&&TaskExactSum(ab,[6,14],data.Select((v,i)=>v*i).Sum())
                &&TaskExactSum(q,[1,6,-1],0);
        }
        if(f==MatrixProductPrefix+"review_exponential_regression")
        {
            if(q.Length!=3||!Rational(q[0],out long an,out long ad)||!Rational(q[1],out long bn,out long bd)||
                !Rational(q[2],out long pn,out long pd)||an<=0||ad<=0||bn<=0||bd<=0||pn<=0||pd<=0)return false;
            var data=ReviewExpData(d);BigInteger product=1,weighted=1;
            for(int i=0;i<data.Length;i++){product*=data[i];weighted*=BigInteger.Pow(data[i],i);}
            return BigInteger.Pow(an,4)*BigInteger.Pow(bn,6)==product*BigInteger.Pow(ad,4)*BigInteger.Pow(bd,6)
                &&BigInteger.Pow(an,6)*BigInteger.Pow(bn,14)==weighted*BigInteger.Pow(ad,6)*BigInteger.Pow(bd,14)
                &&(BigInteger)pn*ad*BigInteger.Pow(bd,4)==(BigInteger)pd*an*BigInteger.Pow(bn,4);
        }
        if(f==MatrixProductPrefix+"review_missing_mean")
            return q.Length==1&&TaskExactSum(q,[2],2L*ReviewMeanRest(d)+2L*ReviewMeanPart(d)-2L*ReviewMeanPart(d));
        if(f==MatrixProductPrefix+"review_midpoint")
        {
            var v=ReviewMidpointData(d);return q.Length==2&&Eq(q[0],v[0]+v[2],2)&&Eq(q[1],v[1]+v[3],2);
        }
        if(f==MatrixProductPrefix+"review_multiset_permutation")
        {
            int n=ReviewPermutationN(d),k=ReviewPermutationK(d);long choose=1;
            for(int i=1;i<=k;i++)choose=choose*(n-i+1)/i;
            return q.Length==1&&Eq(q[0],choose*ReviewFactorial(n-k));
        }
        // Six unisolvent points independently determine a bivariate quadratic, including rectangular and chained products.
        if(d.Mode==1)return Normalize(raw).Trim() is "غير معرف" or "غير معرفة" or "غير معرّف" || Normalize(raw).Trim().Equals("undefined",StringComparison.OrdinalIgnoreCase);
        var left=TaskSymbolicA(d);var rightM=TaskSymbolicB(d);
        int rows=left.Length,cols=d.Mode==3?1:rightM[0].Length;
        if(q.Length!=6*rows*cols)return false;
        int[][] points=[[0,0],[1,0],[-1,0],[0,1],[0,-1],[1,1]];
        foreach(var point in points)
        {
            int x=point[0],y=point[1];
            int[][] Eval(int[][][] m)=>m.Select(row=>row.Select(cell=>TaskEval(cell,x,y)).ToArray()).ToArray();
            var expected=TaskMultiply(Eval(left),Eval(rightM));
            if(d.Mode==3)expected=TaskMultiply(expected,Eval(TaskSymbolicC(d)));
            for(int i=0;i<rows;i++)for(int j=0;j<cols;j++)
                if(!TaskExactSum(q.Skip(6*(cols*i+j)).Take(6).ToArray(),[1,x,y,x*x,x*y,y*y],expected[i][j]))return false;
        }
        return true;
    }
}
