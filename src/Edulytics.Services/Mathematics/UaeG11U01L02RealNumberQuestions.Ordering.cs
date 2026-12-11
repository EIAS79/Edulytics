using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;
using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11U01L02RealNumberQuestions
{
    internal const string Order = "uae.g11.unified.u01.l02.order_real_numbers";
    internal const string Witness = "uae.g11.unified.u01.l02.interval_witness";
    internal const string Forms = "uae.g11.unified.u01.l02.distributive_expression_forms";
    internal const string ClassificationTable = "uae.g11.unified.u01.l02.classify_real_number_table";
    internal const string OddRoot = "uae.g11.unified.u01.l02.odd_root_classification";
    static bool IsOrdering(string? f)=>f is Order or Witness or Forms or ClassificationTable or OddRoot;

    static bool OrderParams(string f,IReadOnlyDictionary<string,int>? p,out int m,out int a,out int b,out int c,out int d,out int e,out int g)
    {
        m=a=b=c=d=e=g=0;
        return IsOrdering(f)&&p is not null&&p.Count==7&&p.TryGetValue("mode",out m)
            &&p.TryGetValue("a",out a)&&p.TryGetValue("b",out b)&&p.TryGetValue("c",out c)
            &&p.TryGetValue("d",out d)&&p.TryGetValue("e",out e)&&p.TryGetValue("g",out g)
            &&a is >=2 and <=9&&b is >=2 and <=9&&c is >=2 and <=9&&d is >=2 and <=9
            &&e is >=2 and <=9&&g is >=2 and <=9
            &&(f is Order or ClassificationTable?m is >=0 and <40320:f==Witness?m is >=0 and <=5:f==OddRoot?m is >=0 and <=3:m is >=0 and <=4);
    }

    // Eight distinct real numbers, varied in each non-overlapping rank band.
    static string[] Values(int a,int b,int c,int d)=>[
        $"-{a+5}","-√"+Radicand(b),"0",$"1/{c}",$"2.{d}","π",$"{a+4}","√"+((b+15)*(b+15))];
    static int[] Permutation(int code)
    {
        var pool=Enumerable.Range(0,8).ToList();var result=new int[8];
        for(int i=0;i<8;i++){int j=code%pool.Count;code/=pool.Count;result[i]=pool[j];pool.RemoveAt(j);}
        return result;
    }

    static (long N,long D)[] Terms(int m,int a,int b,int c,int d,int e,int g)=>m switch {
        0=>[(b,1),(c,1),(d,1),(e,1),(g,1),(c,1),(b,1)],
        1=>[(b,1),(c,1)],
        2=>[(a,100),(b,100),(c,100),(d,100)],
        3=>[(1,1),(2,1)],
        _=>[(b,1),(c,1),(d,1)]
    };
    static (long N,long D) Factor(int m,int a,int e)=>m switch {2=>(100*e,1),4=>(2*a+1,2),_=>(a,1)};

    static Item BuildOrdering(string family,Random r)
    {
        int a=r.Next(2,10),b=r.Next(2,10),c=r.Next(2,10),d=r.Next(2,10),e=r.Next(2,10),g=r.Next(2,10);
        int m=r.Next(family is Order or ClassificationTable?40320:family==Witness?6:family==OddRoot?4:5);
        var p=new Dictionary<string,int>{{"mode",m},{"a",a},{"b",b},{"c",c},{"d",d},{"e",e},{"g",g}};
        string prompt;
        if(family is Order or ClassificationTable)
        {
            var values=Values(a,b,c,d);
            string list=string.Join("؛ ",Permutation(m).Select((v,i)=>$"{(char)('A'+i)}: {values[v]}"));
            prompt=family==Order?"حوّل القيم إلى صورة عشرية عند الحاجة ورتّبها تصاعديًا. "+list+" . اكتب رموز A إلى H بالترتيب مفصولة بفواصل.":
                "صنّف كل عدد في جميع مجموعاته (N,W,Z,Q,I,R). "+list+" . أجب في ثمانية صفوف مفصولة بفاصلة منقوطة، مثل A:Z,Q,R;B:I,R، مع استعمال الرموز A إلى H.";
        }
        else if(family==OddRoot)
        {
            var roots=RootOptions(m,a,b);
            prompt="أي الجذور الأربعة يمثل عددًا نسبيًا بخلاف الآخرين؟ "+string.Join("؛ ",roots.Select((v,i)=>$"{(char)('A'+i)}: √{v}"))+". اكتب رمز الإجابة A أو B أو C أو D.";
        }
        else if(family==Witness)
        {
            string interval=(m/2) switch {
                0=>$"{a}.45 و{a}.5",1=>"π و13/4",_=>$"{a}.999… (يتكرر 9) و{a+1}.01"
            };
            prompt=$"أعط عددًا {(m%2==0?"نسبيًا (كسر أو عشري منته)":"غير نسبي في صورة جذر تربيعي لعدد نسبي موجب، مثل sqrt(2/3) أو √7") } يقع حصرًا بين {interval}.";
        }
        else
        {
            string scenario=m switch {
                0=>$"أجر كل تصميم {a} دراهم؛ أنجزت طالبة خلال سبعة أيام {b}، {c}، {d}، {e}، {g}، {c}، {b} تصاميم.",
                1=>$"مستطيل عرضه {a} وطوله مقسم إلى {b} و{c}.",
                2=>$"عدد المشتركين {100*e}، ونسب ثماني فئات منفصلة {a}%، 1%، {b}%، 0.5%، {c}%، 0.25%، {d}%، 0.1%. المطلوب أعلى أربع فئات.",
                3=>$"سعر الوجبة {a} دراهم؛ اشترى طالب وجبة في الأسبوع الأول ووجبتين في الثاني.",
                _=>$"سعر الدفتر {a} ونصف درهم، وطلبت ثلاث مجموعات {b} و{c} و{d} دفاتر."
            };
            prompt=scenario+" اكتب تعبيرين للكمية المطلوبة (الدخل/المساحة/عدد المشتركين/التكلفة حسب السياق): الأول عامل مشترك مضروب في مجموع، والثاني مجموع حواصل الضرب. افصل التعبيرين بـ ؛ واستعمل * للضرب، والأعداد العشرية أو الكسور.";
        }
        return new(family,prompt,"تحقق من كل قيمة أو حد، واحترم حدود الفترة الصارمة، وبيّن التكافؤ باستخدام التوزيع.",AssessmentItemType.ShortAnswer,p);
    }

    static int[] RootOptions(int m,int a,int b)
    {
        int[] roots=[NonSquares[(a-2)%NonSquares.Length],NonSquares[(a-1)%NonSquares.Length],NonSquares[a%NonSquares.Length],b*b];
        (roots[m],roots[3])=(roots[3],roots[m]);
        return roots;
    }

    static string SolveOrdering(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!OrderParams(f,p,out int m,out int a,out int b,out int c,out int d,out int e,out int g))throw new InvalidOperationException("Invalid bounded ordering parameters");
        if(f==OddRoot)return ((char)('A'+m)).ToString();
        if(f==ClassificationTable)
        {
            string[] groups=["Z,Q,R","I,R","W,Z,Q,R","Q,R","Q,R","I,R","N,W,Z,Q,R","N,W,Z,Q,R"];
            return string.Join(";",Permutation(m).Select((v,i)=>$"{(char)('A'+i)}:{groups[v]}"));
        }
        if(f==Order)
        {
            var perm=Permutation(m);return string.Join(",",Enumerable.Range(0,8).Select(rank=>((char)('A'+Array.IndexOf(perm,rank))).ToString()));
        }
        if(f==Witness)return m switch {
            0=>Frac(100*a+47,100),1=>$"sqrt({(100*a+47)*(100*a+47)+1}/10000)",2=>"16/5",3=>"√10",4=>Frac(1000*(a+1)+5,1000),_=>$"sqrt({100*(a+1)*(a+1)+1}/100)"
        };
        var k=Factor(m,a,e);var terms=Terms(m,a,b,c,d,e,g);
        string factor=Frac(k.N,k.D);
        return factor+"*("+string.Join("+",terms.Select(t=>Frac(t.N,t.D)))+");"+string.Join("+",terms.Select(t=>factor+"*"+Frac(t.N,t.D)));
    }

    static bool EqualRational(string raw,long n,long d)=>Rational(raw,out long a,out long b)&&a*d==b*n;

    static bool SameTerms(string[] raw,(long N,long D)[] expected)
    {
        if(raw.Length!=expected.Length)return false;
        var used=new bool[expected.Length];
        foreach(string value in raw)
        {
            int match=-1;for(int i=0;i<expected.Length;i++)if(!used[i]&&EqualRational(value,expected[i].N,expected[i].D)){match=i;break;}
            if(match<0)return false;used[match]=true;
        }
        return true;
    }

    static bool VerifyForms(int m,int a,int b,int c,int d,int e,int g,string raw)
    {
        var k=Factor(m,a,e);var terms=Terms(m,a,b,c,d,e,g);
        string[] pair=Normalize(raw).Replace("×","*").Split(';');
        if(pair.Length!=2)return false;
        var match=Regex.Match(pair[0],@"^([^()*]+)\*\(([^()]+)\)$");
        if(!match.Success||!EqualRational(match.Groups[1].Value,k.N,k.D)||!SameTerms(match.Groups[2].Value.Split('+'),terms))return false;
        // Verify each summand separately so a bare numerically equal result
        // or a redistributed wrong factor is not accepted.
        var products=pair[1].Split('+');
        if(products.Length!=terms.Length)return false;
        var operands=new List<string>();
        foreach(string product in products)
        {
            var factors=product.Split('*');
            if(factors.Length!=2)return false;
            if(EqualRational(factors[0],k.N,k.D))operands.Add(factors[1]);
            else if(EqualRational(factors[1],k.N,k.D))operands.Add(factors[0]);
            else return false;
        }
        return SameTerms(operands.ToArray(),terms);
    }

    // Exact comparison with positive rational bounds by squared values.
    // For π use rigorously enclosed decimal bounds, conservatively rejecting
    // values inside the tiny unresolved interval, never approximating equality.
    static bool WitnessBounds(int m,int a,BigInteger n,BigInteger d,bool squared)
    {
        if(n<=0||d<=0)return false;
        (long ln,long ld,long un,long ud)=(m/2) switch {0=>(100*a+45,100,10*a+5,10),1=>(0,1,13,4),_=>(a+1,1,100*(a+1)+1,100)};
        BigInteger lowN=ln,lowD=ld;
        if(m/2==1){lowN=BigInteger.Parse("31415926535897932384626433833",CultureInfo.InvariantCulture);lowD=BigInteger.Pow(10,28);}
        BigInteger hiN=un,hiD=ud;
        if(squared)return n*lowD*lowD>lowN*lowN*d&&n*hiD*hiD<hiN*hiN*d;
        return n*lowD>lowN*d&&n*hiD<hiN*d;
    }

    static bool PerfectSquare(long n)
    {
        if(n<0)return false;long r=(long)Math.Sqrt(n);return r*r==n;
    }

    static bool VerifyWitness(int m,int a,string raw)
    {
        if(m%2==0)
        {
            if(!Rational(raw,out long n,out long d))return false;
            if(d<0){n=-n;d=-d;}
            return WitnessBounds(m,a,n,d,false);
        }
        string s=Normalize(raw).ToLowerInvariant();
        var match=Regex.Match(s,@"^(?:sqrt\((?<r>[0-9]{1,6}(?:/[0-9]{1,6})?)\)|√\((?<r>[0-9]{1,6}(?:/[0-9]{1,6})?)\)|√(?<r>[0-9]{1,6}))$");
        if(!match.Success||!Rational(match.Groups["r"].Value,out long rn,out long rd)||rn<=0||rd<=0)return false;
        long gcd=Gcd(rn,rd);rn/=gcd;rd/=gcd;
        if(PerfectSquare(rn)&&PerfectSquare(rd))return false;
        return WitnessBounds(m,a,rn,rd,true);
    }

    static bool VerifyOrdering(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!OrderParams(f,p,out int m,out int a,out int b,out int c,out int d,out int e,out int g)
            ||string.IsNullOrWhiteSpace(raw)||raw.Length>256)return false;
        if(f==OddRoot)
        {
            string label=Normalize(raw).ToUpperInvariant();
            return label.Length==1&&label[0]>='A'&&label[0]<='D'&&PerfectSquare(RootOptions(m,a,b)[label[0]-'A']);
        }
        if(f==ClassificationTable)
        {
            var permTable=Permutation(m);var rows=Normalize(raw).ToUpperInvariant().Split(';');
            if(rows.Length!=8)return false;
            var seen=new HashSet<char>();
            foreach(string row in rows)
            {
                var parts=row.Split(':');
                if(parts.Length!=2||parts[0].Length!=1||parts[0][0]<'A'||parts[0][0]>'H'||!seen.Add(parts[0][0]))return false;
                int index=permTable[parts[0][0]-'A'];
                // Derive memberships using exact representation type and sign.
                var expected=new HashSet<string>{"R"};
                if(index is 1 or 5)expected.Add("I");
                else
                {
                    expected.Add("Q");
                    if(index is 0 or 2 or 6 or 7)
                    {
                        expected.Add("Z");
                        if(index is 2 or 6 or 7)expected.Add("W");
                        if(index is 6 or 7)expected.Add("N");
                    }
                }
                var memberships=parts[1].Split(',');
                if(memberships.Length!=expected.Count||!expected.SetEquals(memberships))return false;
            }
            return true;
        }
        if(f==Forms)return VerifyForms(m,a,b,c,d,e,g,raw);
        if(f==Witness)return VerifyWitness(m,a,raw);
        // Independently evaluate all generated representations. Bands are
        // strictly separated (minimum separation >0.1); no rounded ties.
        double[] values=[-(a+5),-Math.Sqrt(Radicand(b)),0,1d/c,2+d/10d,Math.PI,a+4,b+15];
        var perm=Permutation(m);var fields=Normalize(raw).ToUpperInvariant().Split(',');
        if(fields.Length!=8||fields.Distinct(StringComparer.Ordinal).Count()!=8)return false;
        double previous=double.NegativeInfinity;
        foreach(string label in fields)
        {
            if(label.Length!=1||label[0]<'A'||label[0]>'H')return false;
            double v=values[perm[label[0]-'A']];
            if(v<=previous)return false;previous=v;
        }
        return true;
    }
}
