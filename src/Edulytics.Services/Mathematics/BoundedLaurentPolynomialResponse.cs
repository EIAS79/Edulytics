using System.Globalization;
using System.Numerics;
using static Edulytics.Services.Mathematics.UaeG11U01L02RealNumberQuestions;

namespace Edulytics.Services.Mathematics;

// Bounded exact Laurent polynomial response verifier for the source formula
// contracts. Denominators must be nonzero monomials in explicitly permitted
// variables. Algebraic cancellation cannot erase an illegal domain restriction.
internal static class BoundedLaurentPolynomialResponse
{
    internal static string Canonical(string s)=>Normalize(s).ToLowerInvariant()
        .Replace("²","^2").Replace("³","^3").Replace("⁴","^4")
        .Replace("×","*").Replace("·","*").Replace("÷","/").Replace("pi","π")
        .Replace("س","x").Replace("ص","y");

    private readonly record struct Q(BigInteger N,BigInteger D)
    {
        internal static Q Make(BigInteger n,BigInteger d)
        {
            if(d.IsZero)throw new FormatException("Zero denominator");
            if(d.Sign<0){n=-n;d=-d;}
            var g=BigInteger.GreatestCommonDivisor(BigInteger.Abs(n),d);
            n/=g;d/=g;
            if(n.GetBitLength()>256||d.GetBitLength()>256)throw new FormatException("Coefficient exceeds bound");
            return new(n,d);
        }
        internal Q Add(Q b)=>Make(N*b.D+b.N*D,D*b.D);
        internal Q Neg()=>new(-N,D);
        internal Q Mul(Q b)=>Make(N*b.N,D*b.D);
        internal Q Div(Q b)=>Make(N*b.D,D*b.N);
    }

    private sealed class Polynomial
    {
        internal int Size {get;}
        internal Dictionary<string,Q> Terms {get;}=new(StringComparer.Ordinal);
        internal Polynomial(int size)=>Size=size;
        internal string ZeroKey=>new('8',Size);
        internal static Polynomial Constant(int size,Q q)
        {
            var p=new Polynomial(size);p.Put(p.ZeroKey,q);return p;
        }
        internal static Polynomial Variable(int size,int i)
        {
            var p=new Polynomial(size);var key=p.ZeroKey.ToCharArray();key[i]='9';p.Put(new string(key),Q.Make(1,1));return p;
        }
        private void Put(string key,Q q)
        {
            if(Terms.TryGetValue(key,out var old))q=old.Add(q);
            if(q.N.IsZero)Terms.Remove(key);else Terms[key]=q;
            if(Terms.Count>64)throw new FormatException("Too many terms");
        }
        private static string Combine(string a,string b,int sign)
        {
            var k=new char[a.Length];
            for(int i=0;i<k.Length;i++)
            {
                int power=a[i]-'8'+sign*(b[i]-'8');
                if(power < -6 || power > 6)throw new FormatException("Exponent exceeds bound");
                k[i]=(char)('8'+power);
            }
            return new string(k);
        }
        internal Polynomial Add(Polynomial b,bool subtract=false)
        {
            var result=new Polynomial(Size);
            foreach(var t in Terms)result.Put(t.Key,t.Value);
            foreach(var t in b.Terms)result.Put(t.Key,subtract?t.Value.Neg():t.Value);
            return result;
        }
        internal Polynomial Neg()
        {
            var result=new Polynomial(Size);
            foreach(var t in Terms)result.Put(t.Key,t.Value.Neg());
            return result;
        }
        internal Polynomial Mul(Polynomial b)
        {
            var result=new Polynomial(Size);
            foreach(var x in Terms)foreach(var y in b.Terms)result.Put(Combine(x.Key,y.Key,1),x.Value.Mul(y.Value));
            return result;
        }
        internal Polynomial Div(Polynomial b,bool[] nonzero)
        {
            if(b.Terms.Count!=1)throw new FormatException("Only bounded monomial denominators");
            var denominator=b.Terms.Single();
            for(int i=0;i<Size;i++)
                if(denominator.Key[i]!='8'&&!nonzero[i])throw new FormatException("Undeclared nonzero variable");
            var result=new Polynomial(Size);
            foreach(var t in Terms)result.Put(Combine(t.Key,denominator.Key,-1),t.Value.Div(denominator.Value));
            return result;
        }
        internal Polynomial Power(int n)
        {
            if(n is <0 or >4||(n==0&&Terms.Count==0))throw new FormatException("Invalid bounded power");
            var result=Constant(Size,Q.Make(1,1));
            for(int i=0;i<n;i++)result=result.Mul(this);
            return result;
        }
    }

    private sealed class Parser
    {
        readonly string _s;readonly string[] _vars;readonly bool[] _nonzero;
        readonly string? _target;readonly Polynomial? _substitute;
        int _pos,_depth;
        internal Parser(string raw,string[] variables,string[] nonzero,string? target=null,Polynomial? substitute=null)
        {
            _s=Canonical(raw);_vars=variables;
            _nonzero=variables.Select(v=>nonzero.Contains(v,StringComparer.Ordinal)).ToArray();
            _target=target;_substitute=substitute;
            if(_s.Length==0||_s.Length>192||variables.Length is <1 or >12||variables.Distinct().Count()!=variables.Length)
                throw new FormatException("Invalid bounded expression");
        }
        char Peek=>_pos<_s.Length?_s[_pos]:'\0';
        bool Eat(char ch){if(Peek!=ch)return false;_pos++;return true;}
        internal Polynomial Parse()
        {
            var result=Expression();
            if(_pos!=_s.Length)throw new FormatException("Unparsed input");
            return result;
        }
        Polynomial Expression()
        {
            if(++_depth>24)throw new FormatException("Expression nesting exceeds bound");
            var p=Term();
            while(true)
            {
                if(Eat('+'))p=p.Add(Term());
                else if(Eat('-'))p=p.Add(Term(),true);
                else break;
            }
            _depth--;return p;
        }
        bool StartsFactor()=>Peek=='('||char.IsAsciiDigit(Peek)||Peek is >= 'a' and <= 'z'||Peek=='π';
        Polynomial Term()
        {
            var p=Unary();
            while(true)
            {
                if(Eat('*'))p=p.Mul(Unary());
                else if(Eat('/'))p=p.Div(Unary(),_nonzero);
                else if(StartsFactor())p=p.Mul(Unary());
                else return p;
            }
        }
        Polynomial Unary()
        {
            // Limit chained unary signs too.
            bool negative=false;int count=0;
            while(Peek is '+' or '-')
            {
                if(++count>4)throw new FormatException("Too many signs");
                if(Eat('-'))negative=!negative;else Eat('+');
            }
            var p=Atom();
            if(Eat('^'))
            {
                if(!char.IsAsciiDigit(Peek))throw new FormatException("Power expected");
                int n=Peek-'0';_pos++;p=p.Power(n);
            }
            return negative?p.Neg():p;
        }
        Polynomial Atom()
        {
            if(Eat('('))
            {
                var p=Expression();if(!Eat(')'))throw new FormatException("Missing parenthesis");return p;
            }
            if(char.IsAsciiDigit(Peek))
            {
                int start=_pos;
                while(char.IsAsciiDigit(Peek))_pos++;
                if(Eat('.')){int decimalStart=_pos;while(char.IsAsciiDigit(Peek))_pos++;if(decimalStart==_pos)throw new FormatException("Invalid decimal");}
                if(!Rational(_s[start.._pos],out long n,out long d))throw new FormatException("Invalid coefficient");
                return Polynomial.Constant(_vars.Length,Q.Make(n,d));
            }
            // Longest names first (x1 before x). No unknown identifiers.
            foreach(var variable in _vars.Append(_target??"").Where(x=>x.Length>0).Distinct().OrderByDescending(x=>x.Length))
            {
                if(!_s.AsSpan(_pos).StartsWith(variable.AsSpan(),StringComparison.Ordinal))continue;
                _pos+=variable.Length;
                if(variable==_target&&_substitute is not null)return _substitute;
                return Polynomial.Variable(_vars.Length,Array.IndexOf(_vars,variable));
            }
            throw new FormatException("Unknown variable or invalid expression");
        }
    }

    internal static bool Equivalent(string raw,string reference,string[] variables,string[] nonzero)
    {
        try
        {
            var actual=new Parser(raw,variables,nonzero).Parse();
            var expected=new Parser(reference,variables,nonzero).Parse();
            return actual.Add(expected,true).Terms.Count==0;
        }
        catch(FormatException){return false;}
    }

    internal static bool Satisfies(string raw,string target,string left,string right,string[] variables,string[] nonzero)
    {
        try
        {
            // Raw cannot use the isolated variable itself or divide by an
            // unconstrained factor. Substitute into the original equality.
            var answer=new Parser(raw,variables,nonzero).Parse();
            var lhs=new Parser(left,variables,nonzero,target,answer).Parse();
            var rhs=new Parser(right,variables,nonzero,target,answer).Parse();
            return lhs.Add(rhs,true).Terms.Count==0;
        }
        catch(FormatException){return false;}
    }
}
