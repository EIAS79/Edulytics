namespace Edulytics.Services.Mathematics;

public sealed record UaeG11VisualEdge(double X1,double Y1,double X2,double Y2,bool Dashed=false);
public sealed record UaeG11VisualLabel(double X,double Y,string Text);
public sealed record UaeG11VisualDiagram(UaeG11VisualEdge[] Edges,UaeG11VisualLabel[] Labels);

internal static partial class UaeG11Unit3SystemsQuestions
{
    // Geometry drawings carry only given lengths, angles and stated relationships.
    // Unknowns stay symbolic; drawings are explicitly not measurement instruments.
    private sealed class VisualSketch
    {
        private readonly List<UaeG11VisualEdge> edges=[];
        private readonly List<UaeG11VisualLabel> labels=[];
        public void Line(double x,double y,double u,double v,bool dashed=false)=>edges.Add(new(x,y,u,v,dashed));
        public void Label(double x,double y,string text){if(text.Length>0)labels.Add(new(x,y,text));}
        public void Polygon(params (double X,double Y)[] pts)
        {for(int i=0;i<pts.Length;i++){var a=pts[i];var b=pts[(i+1)%pts.Length];Line(a.X,a.Y,b.X,b.Y);}}
        public void Rect(double x,double y,double w,double h)=>Polygon((x,y),(x+w,y),(x+w,y+h),(x,y+h));
        public void Right(double x,double y,double dx=-1,double dy=-1)
        {Line(x+12*dx,y,x+12*dx,y+12*dy);Line(x+12*dx,y+12*dy,x,y+12*dy);}
        public void Tri(string opp="",string adj="",string hyp="",string angle="θ",string left="A",string bottom="B",string top="C",bool other=false)
        {
            Polygon((65,188),(294,188),(294,54));Right(294,188);
            Label(54,207,left);Label(295,208,bottom);Label(298,49,top);
            Label(305,125,opp);Label(143,211,adj);Label(135,104,hyp);Label(90,180,angle);
            if(other)Label(263,78,"∠C");
        }
        public void Iso(string baseLabel,string angle="",string side="",string height="")
        {
            Polygon((75,187),(335,187),(205,38));Line(205,38,205,187,true);Right(205,187);
            Label(160,207,baseLabel);Label(82,179,angle);Label(300,179,angle);
            Label(99,101,side);Label(212,115,height);
        }
        public UaeG11VisualSpec Finish(string title="المعطيات الهندسية")
            =>new(title,0,1,[],[],Diagram:new(edges.ToArray(),labels.ToArray()));
    }

    private static UaeG11VisualSpec? DescribeGeometryPracticeVisual(string f,IReadOnlyDictionary<string,int> p)
    {
        var z=new VisualSketch();
        int a=p.GetValueOrDefault("a"),b=p.GetValueOrDefault("b"),m=p.GetValueOrDefault("m"),t=p.GetValueOrDefault("t"),s=p.GetValueOrDefault("s");
        string A=a.ToString(),B=b.ToString(),T=t+"°",lo=(20+t%20)+"°",hi=(35+t%20)+"°";
        long aa=(long)a*a,bb=(long)b*b*(m%2==0?1:2);
        string Opp()=>GeomRadical(aa);
        string Adj()=>GeomRadical(bb);
        string Ratio(int i,long x,long y){var q=G11RtRatioSquares(x,y)[i];return $"{G11RtNames[i]} θ = {GeomRadical(q.N,q.D)}";}
        int special=new[]{30,45,60}[t%3];
        switch(f)
        {
            case PyPrefix+"coordinate_triangle_classification":
            {
                int x=m switch{0=>0,1=>a,2=>-a,_=>a/2},y=m==3?3*a:2*a;
                double scale=Math.Min(240d/(2*a-Math.Min(0,x)),150d/y);
                double X(double v)=>95+(v-Math.Min(0,x))*scale;
                double Y(double v)=>190-v*scale;
                z.Line(45,190,360,190,true);z.Line(X(0),25,X(0),215,true);
                z.Polygon((X(0),Y(0)),(X(2*a),Y(0)),(X(x),Y(y)));
                z.Label(X(0)-15,210,"A(0,0)");z.Label(X(2*a)-15,230,$"B({2*a},0)");z.Label(X(x)-10,Y(y)-8,$"C({x},{y})");break;
            }
            case PyPrefix+"shifted_leg_equation":
                if(m%2==0)z.Tri(B,$"x−{a}","x","");else z.Tri(GeomRadical(2*a+1),"x","x+1","");
                break;
            case PyPrefix+"acute_triangle_interval":
                // Show the three given side expressions without suggesting a class.
                z.Polygon((65,190),(325,190),(210,55));z.Label(90,120,$"{3*a}");z.Label(275,114,$"{4*a}");z.Label(181,211,"x");break;
            case PyPrefix+"fraction_radical_triangle_classification":
            {
                var (u,v,w)=PySides(a,b,m);
                double Len(long q)=>s%2==0?Math.Sqrt(q)/s:(double)q/s;
                string Lab(long q)=>s%2==0?GeomRadical(q,s*s):GeomRatio(q,s);
                double scale=250/Math.Max(Len(u),Math.Max(Len(v),Len(w)));
                int y=55;foreach(long q in new[]{u,v,w}){z.Line(60,y,60+Len(q)*scale,y);z.Label(65,y-10,Lab(q));y+=66;}break;
            }
            case SpPrefix+"special_triangle_exact_lengths":
            {
                var labs=new[]{"?","?","?"};labs[m%3]=GeomRadical(SpGiven(a,b,s));
                z.Tri(labs[0],labs[1],labs[2],m<3?"45°":"30°");break;
            }
            case SpPrefix+"equilateral_square_exact":
                if(m%4<2)z.Iso(m%4==0?A:"?",side:m%4==0?A:"?",height:m%4==1?A:"?");
                else{z.Rect(112,35,160,160);z.Line(112,195,272,35,true);z.Label(164,216,m%4==2?A:"?");z.Label(169,115,m%4==3?A:"?");}break;
            case SpPrefix+"special_triangle_coordinate":
            {
                double x=m%2==0?305:95;z.Line(200,45,200,215,true);z.Line(35,180,385,180,true);
                z.Polygon((200,180),(200,65),(x,180));z.Right(200,180,m%2==0?1:-1,-1);
                z.Label(208,201,$"A(0,−{a})");z.Label(208,55,$"B(0,{b-a})");z.Label(x-20,201,"C(x,y)");
                z.Label(75,28,m<3?"45°–45°–90°":m%3==0?"30°–60°–90°؛ AB قصيرة":"30°–60°–90°؛ AB طويلة");break;
            }
            case SpPrefix+"regular_hexagon_exact_area":
                if(m%2==0)
                {z.Polygon(Enumerable.Range(0,6).Select(i=>(200+85*Math.Cos(i*Math.PI/3),123+85*Math.Sin(i*Math.PI/3))).ToArray());z.Label(180,222,A);}
                else z.Iso(A,side:A);
                break;
            case SpPrefix+"successive_isosceles_hypotenuse":
            {
                double x=55,y=190,u=295,v=190;
                // The first endpoint and right vertex define the next hypotenuse.
                for(int i=0;i<=m;i++)
                {
                    double cx=(x+u)/2+(v-y)/2,cy=(y+v)/2-(u-x)/2;
                    z.Polygon((x,y),(u,v),(cx,cy));
                    if(i==0)z.Label(150,211,"الوتر "+A);
                    u=cx;v=cy;
                }
                z.Label(270,60,$"{m+1} مثلثات");break;
            }
            case G11RtSix:
                if(m<3)z.Tri(Opp(),Adj());else{z.Tri();z.Label(60,25,Ratio(m,aa,bb));}break;
            case G11RtSide:
            {var labels=new[]{"?","?","?"};var (k,target)=G11RtSideIndices(m);labels[k]=A;z.Tri(labels[0],labels[1],labels[2],T);break;}
            case G11RtSolveFamily:
                if(m%2==0)z.Tri(A,B,"?","");else z.Tri("?","?",A,T);break;
            case G11RtSpecial:z.Tri(angle:special+"°");break;
            case G11RtInverse:z.Tri();z.Label(70,24,Ratio(m%3,aa,(long)b*b));break;
            case G11RtArea:z.Tri(m%2==1?A:"?",m%2==0?A:"?","?",T);break;
            case G11RtTwo:z.Tri(Opp(),Adj(),angle:"∠A",other:true);break;
            case G11RtFive:z.Tri();z.Label(60,25,Ratio(m,aa,bb));break;
            case G11RtApprox:z.Tri(angle:T);break;
            case G11RtOne:z.Tri(Opp(),Adj());break;
            case G11RtSpecialInv:
            {var q=G11RtSpecialSquare(special,m);z.Tri();z.Label(60,25,$"{G11RtNames[m]} θ = {GeomRadical(q.N,q.D)}");break;}
            case G11RtCompare:
                z.Polygon((28,165),(167,165),(167,68));z.Right(167,165);
                z.Polygon((218,165),(357,165),(357,68));z.Right(357,165);
                z.Label(39,155,special+"°");z.Label(232,155,new[]{30,45,60}[b%3]+"°");
                z.Label(60,193,G11RtNames[m]);z.Label(252,193,G11RtNames[(m+1)%6]);break;
            case G11RtComplete:
                switch(m){case 0:z.Tri(A,"?",(a+b).ToString(),"∠A");break;case 1:z.Tri(A,"?","?",T);break;
                case 2:z.Tri("?",A,"?",T);break;case 3:z.Tri("?","?",A,T);break;case 4:z.Tri(A,B,"?","");break;
                default:z.Tri((2*a).ToString(),"?","?","∠A");z.Label(50,25,$"tan A = {a}/{b}");break;}break;
            case G11RtIso:z.Iso((2*a).ToString(),T);break;
            case G11RtSym:
                z.Polygon((55,190),(310,190),(245,54));z.Label(42,210,"A");z.Label(315,209,"B");z.Label(245,45,"C");
                z.Label(72,174,$"x+{53-b}°");z.Label(230,172,$"2x+{90-2*b}°");z.Label(205,77,$"x+{37-b}°");
                z.Label(145,212,$"y+{2*a}");z.Label(295,115,$"2y+{2*a}");z.Label(105,100,$"3y+{2*a}");break;
            case G11RtMid:z.Tri(A,(2*b).ToString(),angle:"∠A",other:true);z.Line(179.5,188,294,54,true);z.Label(179.5,228,"D");break;
            case G11RtExtreme:z.Tri(Math.Min(a,b).ToString(),Math.Max(a,b).ToString(),angle:"");break;
            case G11RtAlgebra:
                if(m%2==0)z.Tri("?", $"(3x−{a-1})√3","4x+2","30°");
                else z.Tri($"{2*a}x+1",$"x²+{a*a+1}","?","45°");break;
            case G11RtMissing:
            {string h=GeomRadical(aa+(long)b*b);z.Tri(m%3==2?"?":A,m%3==1?"?":B,m%3==0?"?":h);break;}
            case G11RtPair:z.Tri();z.Label(60,25,$"tan θ = {a}/{b}");break;
            case G11RtMulti:
                switch(m){
                    case 0:VisualDepression(z,A,lo,hi,false);break;
                    case 1:VisualTwoObservers(z,A,lo,hi,"");break;
                    case 2:VisualTwoMarks(z,A,lo,hi,false);break;
                    case 3:VisualTowerDepression(z,A,lo,hi);break;
                    case 4:VisualRectangleAngle(z,A,T,true);break;
                    default:VisualSingleTower(z,"?",A,T,(b/10d).ToString("F1",System.Globalization.CultureInfo.InvariantCulture));break;}break;
            case G11RtVertical:
                z.Line(75,30,75,210);z.Line(45,210,365,210);z.Line(75,55,330,210);z.Line(75,120,330,210);
                z.Line(75,55,160,55,true);z.Line(75,120,160,120,true);z.Label(90,77,hi);z.Label(100,136,lo);
                if(m%2==0)z.Label(30,95,A);else{z.Label(25,48,"العمق "+A);z.Label(30,172,B);z.Label(20,25,"سطح الماء");}break;
            case G11RtContext:
                switch(m){
                    case 0:z.Iso((2*a).ToString(),T);z.Label(20,25,$"عدد الرايات: {b}");break;
                    case 1:z.Polygon((50,190),(350,190),(160,45));z.Line(160,45,160,190,true);z.Right(160,190);
                        z.Label(40,211,"A");z.Label(350,211,"B");z.Label(160,36,"C");z.Label(160,211,"D");z.Label(100,184,A);z.Label(305,180,T);break;
                    case 2:z.Tri((4*a).ToString(),"?","?","");z.Label(55,25,$"المساحة المعطاة = {6*a*a}");break;
                    case 3:VisualRectangleAngle(z,A,T,false);break;
                    case 4:z.Line(50,190,340,190);z.Line(50,190,340,100);z.Line(50,190,340,42);z.Line(340,42,340,190,true);
                        z.Label(170,210,A);z.Label(115,174,lo);z.Label(85,145,hi);break;
                    default:VisualDepression(z,A,lo,hi,true);break;}break;
            case G11ElSight:
                string eye=(b/10d).ToString("F1",System.Globalization.CultureInfo.InvariantCulture);
                switch(m){
                    case 0:VisualSingleTower(z,(a+5).ToString(),"?",T,eye);break;
                    case 1:VisualTwoObservers(z,A,lo,hi,eye);break;
                    case 2:z.Line(35,195,365,195);z.Line(55,195,365,48);z.Line(255,195,255,90);
                        z.Label(120,215,A);z.Label(268,145,B);z.Label(85,184,T);break;
                    case 3:z.Line(45,195,375,195);z.Line(65,195,65,65);z.Line(350,195,350,55);
                        z.Line(65,65,215,195);z.Line(350,55,250,195);z.Line(65,65,145,65,true);z.Line(275,55,350,55,true);
                        z.Label(22,125,A);z.Label(357,125,B);z.Label(91,83,lo);z.Label(299,76,hi);z.Label(160,216,(2*(a+b)).ToString());break;
                    case 4:z.Line(45,195,375,195);z.Line(75,195,75,55);z.Line(330,195,330,110);
                        z.Line(75,55,330,110);z.Line(75,150,330,110);z.Line(75,110,330,110,true);
                        z.Label(90,45,$"3+{a}/10");z.Label(90,166,$"3−{b}/10");z.Label(338,145,"3");z.Label(160,215,(a+b+3).ToString());break;
                    default:z.Line(35,190,380,190);z.Line(170,190,170,48);z.Line(170,48,350,190);
                        z.Label(130,113,A);z.Label(87,210,B);z.Label(310,180,T);z.Label(26,184,"زميل");z.Label(330,210,"شاحنة");break;}break;
            case "uae.g11.unified.u09.l01.review_reciprocal_trig":
                z.Tri();z.Label(50,25,$"cot θ = {a}/{b}");break;
            case G11CrPrefix+"review_two_denominator_equation":
                return VisualGraph("طرفا المعادلة النسبية المعطاة",-5,Math.Max(a+3,b+3),
                    VisualCurve(x=>a*(2*b-1)/(x-1)+2,[1],"الطرف الأيسر"),VisualCurve(x=>(a+1)*(2*b+1)/x,[0],"الطرف الأيمن"));
            case G11CrPrefix+"review_five_number_summary":
                return new("البيانات المعطاة",0,10,[],G11CrData(a,b).Reverse().Select((v,i)=>new UaeG11VisualPoint(i+1,v)).ToArray());
            case G11CrPrefix+"review_conic_standard":
            {
                int h=a-10,k=b-10;
                if(m%3==0)return new("منحنى المعادلة المعطاة",Math.Min(0,h-t)-2,Math.Max(0,h+t)+2,[],[],new(h,k,2*t,false));
                if(m%3==1)return VisualGraph("منحنى المعادلة المعطاة",h-12,h+12,
                    VisualCurve(x=>k+2*Math.Sqrt((x-h)*(x-h)/9-1)),VisualCurve(x=>k-2*Math.Sqrt((x-h)*(x-h)/9-1)));
                return VisualGraph("منحنى المعادلة المعطاة",h-2,h+12,
                    VisualCurve(x=>k+2*Math.Sqrt(x-h)),VisualCurve(x=>k-2*Math.Sqrt(x-h)));
            }
            case "uae.g11.unified.u09.l02.review_rational_sum_domain":
            {
                int h=a+b,scale=m>=4?3:1,sign=m%2==0?1:-1;
                return VisualGraph("الكسران المعطيان مع احترام المجال الأصلي", -h-4,t+4,
                    VisualCurve(x=>(m is 2 or 3?b*x:b)/(scale*(x+a)*(x+h))+
                        sign*(m is 2 or 3?a:m>=4?2*x:x)/((x+h)*(x-t)),[-h,-a,t]));
            }
            case "uae.g11.unified.u09.l02.review_circle_diameter":
            {
                // Both given endpoints are labeled, not the derived center or squared radius.
                double r=Math.Sqrt((double)a*a+(double)t*t),scale=Math.Min(150/r,190/(2*r));
                double X(double x)=>205+scale*x;
                double Y(double y)=>118-scale*(y-(b+t));
                z.Line(X(a),Y(b),X(-a),Y(b+2*t));
                for(int i=0;i<96;i++)
                {double u=i*2*Math.PI/96,v=(i+1)*2*Math.PI/96;z.Line(X(r*Math.Cos(u)),Y(b+t+r*Math.Sin(u)),X(r*Math.Cos(v)),Y(b+t+r*Math.Sin(v)));}
                z.Label(X(a)+5,Y(b)+12,$"({a},{b})");z.Label(X(-a)-35,Y(b+2*t)-8,$"(−{a},{b+2*t})");break;
            }
            default:return null;
        }
        return z.Finish();
    }

    private static void VisualDepression(VisualSketch z,string height,string lo,string hi,bool vertical)
    {
        z.Line(65,35,65,190);z.Line(45,190,370,190);z.Line(65,35,220,190);z.Line(65,35,350,190);
        z.Label(25,115,height);
        if(vertical){z.Label(83,86,lo);z.Label(122,78,hi);}
        else{z.Line(65,35,180,35,true);z.Label(145,51,lo);z.Label(104,76,hi);}
    }
    private static void VisualTwoObservers(VisualSketch z,string gap,string lo,string hi,string eye)
    {
        z.Line(40,195,370,195);z.Line(345,35,345,195);double y=eye.Length==0?195:169;
        z.Line(55,y,345,y,true);z.Line(55,y,345,35);z.Line(180,y,345,35);
        z.Label(65,y-7,lo);z.Label(185,y-7,hi);z.Label(104,214,gap);
        if(eye.Length>0){z.Line(55,y,55,195);z.Line(180,y,180,195);z.Label(24,184,eye);}
    }
    private static void VisualTwoMarks(VisualSketch z,string gap,string lo,string hi,bool downward)
    {
        z.Line(55,185,345,185,true);z.Line(345,185,345,35);z.Line(55,185,345,95);z.Line(55,185,345,35);
        z.Label(355,66,gap);z.Label(104,167,lo);z.Label(92,144,hi);
    }
    private static void VisualTowerDepression(VisualSketch z,string height,string lo,string hi)
    {
        z.Line(55,35,55,195);z.Line(40,195,365,195);z.Line(335,95,335,195);
        z.Line(55,35,335,95);z.Line(55,35,335,195);z.Line(55,35,170,35,true);
        z.Label(18,115,height);z.Label(148,52,lo);z.Label(100,79,hi);
    }
    private static void VisualRectangleAngle(VisualSketch z,string width,string angle,bool withWidth)
    {
        z.Rect(70,45,260,145);z.Line(70,190,330,45,true);z.Label(45,120,width);
        if(withWidth)z.Label(77,154,angle);else z.Label(107,181,angle);
    }
    private static void VisualSingleTower(VisualSketch z,string height,string distance,string angle,string eye)
    {
        z.Line(45,195,375,195);z.Line(335,40,335,195);z.Line(65,169,65,195);
        z.Line(65,169,335,169,true);z.Line(65,169,335,40);
        z.Label(345,110,height);z.Label(162,215,distance);z.Label(95,161,angle);z.Label(18,187,eye);
    }

    private static UaeG11VisualSpec DescribePhysicalRootVisual(PfData d)
    {
        var e=PeModel(d);var z=new VisualSketch();
        switch(e.Mode)
        {
            case 0:
                z.Rect(55,32,310,175);z.Rect(105,67,210,105);z.Label(160,87,e.A.ToString());z.Label(112,128,e.B.ToString());
                z.Label(70,55,"x");z.Label(80,230,$"المساحة الكلية {e.T} م²");break;
            case 1:
                z.Rect(80,65,180,145);z.Polygon((80,65),(135,25),(315,25),(260,65));z.Polygon((260,65),(315,25),(315,170),(260,210));
                z.Rect(105,100,60,55);z.Label(125,132,"x");z.Label(165,229,$"{e.A}x");z.Label(20,22,$"حجم الباقي {e.T}");break;
            case 2:
                z.Rect(60,40,300,165);z.Rect(60,40,240,125);z.Label(145,62,e.A.ToString());z.Label(68,110,e.B.ToString());
                z.Label(311,110,"x");z.Label(150,185,"x");z.Label(80,230,$"المساحة الجديدة {e.T}");break;
            case 3:
                z.Rect(65,85,220,120);z.Polygon((65,85),(125,35),(345,35),(285,85));z.Polygon((285,85),(345,35),(345,155),(285,205));
                z.Label(150,225,"x");z.Label(20,150,$"x+{e.A}");z.Label(292,70,$"x+{2*e.A}");z.Label(30,25,$"الحجم {e.T}");break;
            case 4:return VisualGraph("النموذج المعطى",0,9,VisualCurve(x=>e.T+x*(x-e.X)*(x+e.A)),VisualCurve(_=>e.T));
            case 5:
                z.Polygon((65,25),(205,25),(205,97),(325,97),(325,205),(65,205));
                z.Polygon((82,42),(188,42),(188,114),(308,114),(308,188),(82,188));
                z.Label(115,18,"14");z.Label(160,225,"26");z.Label(25,115,"30");z.Label(335,145,"18");z.Label(85,55,"x");
                z.Label(82,185,$"المساحة الداخلية {e.T}");break;
            case 6:
                z.Rect(20,70,120,95);z.Rect(160,70,120,95);z.Rect(300,70,90,95);
                z.Label(37,60,"4x+2");z.Label(180,60,"3x+2");z.Label(312,60,"x+2");
                z.Label(55,190,"x+6");z.Label(207,190,"x");z.Label(335,190,"x");z.Label(70,230,$"مجموع المساحات {e.T}");break;
            default:return VisualGraph("النموذج المعطى",0,9,VisualCurve(x=>-Math.Pow(x,4)+(e.X*e.X-e.A)*x*x+e.X*e.X*e.A),VisualCurve(_=>0));
        }
        return z.Finish("المعطيات الهندسية للنموذج");
    }
}
