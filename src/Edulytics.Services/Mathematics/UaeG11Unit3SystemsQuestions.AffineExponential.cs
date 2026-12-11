using Edulytics.Core.Enums;

namespace Edulytics.Services.Mathematics;

internal static partial class UaeG11Unit3SystemsQuestions
{
    private const string ELPowPrefix="uae.g11.unified.u07.l05.";
    private const string ELPowEq=ELPowPrefix+"same_base_affine_equation";
    private const string ELPowIneq=ELPowPrefix+"same_base_affine_inequality";
    private const string ELPowRange=ELPowPrefix+"compound_exponential_interval";
    private static bool ELPowSupports(string? f)=>f is ELPowEq or ELPowIneq or ELPowRange;
    private static bool ELPowValid(string f,IReadOnlyDictionary<string,int> p)
    {
        if(f==ELPowEq||f==ELPowIneq)
            return p.Count==8&&new[]{"b","d","k","l","n","q","s","op"}.All(p.ContainsKey)
                &&p["b"] is >=2 and <=9&&p["d"] is >=1 and <=8&&p["b"]!=p["d"]
                &&p["k"] is >=-6 and <=6&&p["l"] is >=-6 and <=6&&p["k"]!=p["l"]
                &&p["n"] is >=-10 and <=10&&p["q"] is >=-10 and <=10
                &&p["s"] is >=1 and <=4&&p["op"] is >=0 and <=3;
        return f==ELPowRange&&p.Count==8&&new[]{"b","inv","m","n","lo","hi","den","op"}.All(p.ContainsKey)
            &&p["b"] is >=2 and <=10&&p["inv"] is >=0 and <=2&&p["m"] is >=-3 and <=3&&p["m"]!=0
            &&p["n"] is >=-4 and <=4&&p["lo"] is >=1 and <=30&&p["hi"]>p["lo"]&&p["hi"]<=100
            &&p["den"] is >=1 and <=20&&p["op"] is >=0 and <=3;
    }
    private static string ELPowRel(int op)=>op switch{0=>"<",1=>"≤",2=>">",_=>"≥"};
    private static double ELPowLnBase(IReadOnlyDictionary<string,int> p)=>p["inv"] switch{1=>-Math.Log(p["b"]),2=>1,_=>Math.Log(p["b"])};
    private static Item ELPowBuild(string f,Random random)
    {
        Dictionary<string,int> p;string prompt;
        if(f==ELPowEq||f==ELPowIneq)
        {
            int b=random.Next(2,10),d;do d=random.Next(1,9);while(b==d);
            int k,l;do{k=random.Next(-6,7);l=random.Next(-6,7);}while(k==l);
            p=new(){{"b",b},{"d",d},{"k",k},{"l",l},{"n",random.Next(-10,11)},{"q",random.Next(-10,11)},{"s",random.Next(1,5)},{"op",random.Next(4)}};
            string bs=$"({LogPropRat(b,d)})";
            string Term(int j,int n)=>j==0?$"{bs}^({LogPropRat(n,p["s"])})":$"({bs}^({j}))^(x/{p["s"]}) * {bs}^({LogPropRat(n,p["s"])})";
            prompt=$"حل {Term(k,p["n"])} {(f==ELPowEq?"=":ELPowRel(p["op"]))} {Term(l,p["q"])}. ";
            prompt+=f==ELPowEq?"اكتب قيمة x الدقيقة كعدد أو كسر.":"اكتب فترة الحل وحدها الدقيق كعدد أو كسر؛ استخدم inf للانهاية.";
        }
        else
        {
            int m;do m=random.Next(-3,4);while(m==0);int lo=random.Next(1,31);
            p=new(){{"b",random.Next(2,11)},{"inv",random.Next(3)},{"m",m},{"n",random.Next(-4,5)},{"lo",lo},{"hi",random.Next(lo+1,101)},{"den",random.Next(1,21)},{"op",random.Next(4)}};
            string bs=p["inv"] switch{1=>$"(1/{p["b"]})",2=>"e",_=>$"{p["b"]}"};
            prompt=$"حل {LogPropRat(p["lo"],p["den"])} {((p["op"]&1)!=0?"≤":"<")} {bs}^({m}x+({p["n"]})) {((p["op"]&2)!=0?"≤":"<")} {LogPropRat(p["hi"],p["den"])}. اكتب فترة الحل مع تقريب الحدين إلى خمسة منازل عشرية.";
        }
        return new(f,prompt,ELPowSolve(f,p),AssessmentItemType.ShortAnswer,p);
    }
    private static string ELPowSolve(string f,IReadOnlyDictionary<string,int> p)
    {
        if(!ELPowValid(f,p))throw new InvalidOperationException("Invalid bounded affine exponential parameters.");
        if(f==ELPowRange)
        {
            double b=ELPowLnBase(p),slope=p["m"]*b;
            double lo=(Math.Log((double)p["lo"]/p["den"])-p["n"]*b)/slope;
            double hi=(Math.Log((double)p["hi"]/p["den"])-p["n"]*b)/slope;
            bool lc=(p["op"]&1)!=0,hc=(p["op"]&2)!=0;
            if(slope<0){(lo,hi)=(hi,lo);(lc,hc)=(hc,lc);}
            return $"{(lc?'[':'(')}{CNLogRound(lo)},{CNLogRound(hi)}{(hc?']':')')}";
        }
        int slope2=p["k"]-p["l"];
        string e=LogPropRat(p["q"]-p["n"],slope2);
        if(f==ELPowEq)return e;
        int op=(slope2>0)==(p["b"]>p["d"])?p["op"]:p["op"]^2;
        return op switch{0=>$"(-∞,{e})",1=>$"(-∞,{e}]",2=>$"({e},∞)",_=>$"[{e},∞)"};
    }
    private static bool ELPowVerify(string f,IReadOnlyDictionary<string,int> p,string? raw)
    {
        if(!ELPowValid(f,p)||string.IsNullOrWhiteSpace(raw)||raw.Length>128)return false;
        string s=CNLogNorm(raw);
        bool Boundary(string v)=>LogPropParse(v,out long a,out long d)
            &&p["k"]*a+p["n"]*d==p["l"]*a+p["q"]*d;
        if(f==ELPowEq)return Boundary(s);
        if(s.Length<5||s[0] is not ('(' or '[')||s[^1] is not (')' or ']'))return false;
        var z=s[1..^1].Split(',');if(z.Length!=2)return false;
        if(f==ELPowIneq)
        {
            int sign=Math.Sign(p["k"]-p["l"])*Math.Sign(p["b"]-p["d"]);
            bool upperInterval=(p["op"]<2)==(sign>0),closed=(p["op"]&1)!=0;
            if(upperInterval)return s[0]=='('&&s[^1]==(closed?']':')')&&z[0]=="-∞"&&Boundary(z[1]);
            return s[0]==(closed?'[':'(')&&s[^1]==')'&&z[1]=="∞"&&Boundary(z[0]);
        }
        double logb=ELPowLnBase(p);bool increasing=p["m"]*logb>0;
        bool lc=(p["op"]&(increasing?1:2))!=0,hc=(p["op"]&(increasing?2:1))!=0;
        if(s[0]!=(lc?'[':'(')||s[^1]!=(hc?']':')'))return false;
        double lower=(double)p[increasing?"lo":"hi"]/p["den"],upper=(double)p[increasing?"hi":"lo"]/p["den"];
        bool Match(string field,double target)=>CNLogRounded(field,x=>(p["m"]*x+p["n"])*logb-Math.Log(target),_=>true);
        return Match(z[0],lower)&&Match(z[1],upper);
    }
}
