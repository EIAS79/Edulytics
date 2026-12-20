using System.Text;
using System.Text.Json;
using Edulytics.Services.Mathematics;

namespace Edulytics.Web.Presentation;

public static partial class PracticeMathVisualRenderer
{
    private static string? UaeG11Visual(string family, JsonElement parameters)
    {
        if(parameters.ValueKind!=JsonValueKind.Object) return null;
        var values=new Dictionary<string,int>(StringComparer.Ordinal);
        foreach(var property in parameters.EnumerateObject())
        {
            if(property.Value.ValueKind!=JsonValueKind.Number || !property.Value.TryGetInt32(out int v)
                || !values.TryAdd(property.Name,v)) return null;
        }
        var spec=UaeG11PracticeVisualData.Describe(family,values);
        if(spec is null) return null;
        if(spec.Diagram is not null) return UaeG11DiagramVisual(spec);
        if(spec.Circle is not null) return UaeG11CircleVisual(spec);
        return UaeG11GraphVisual(spec);
    }

    private static void UaeG11Line(StringBuilder sb,double x1,double y1,double x2,double y2,string css)
        => sb.Append($"<line x1='{F(x1)}' y1='{F(y1)}' x2='{F(x2)}' y2='{F(y2)}' class='{css}'/>");

    private static string UaeG11DiagramVisual(UaeG11VisualSpec spec)
    {
        var sb=SvgStart(spec.Label);
        foreach(var line in spec.Diagram!.Edges)
            UaeG11Line(sb,line.X1,line.Y1,line.X2,line.Y2,line.Dashed?"shape dash":"shape");
        foreach(var label in spec.Diagram.Labels)
            Text(sb,label.X,label.Y,label.Text,"label");
        Text(sb,20,250,"رسم توضيحي؛ لا تستخدم القياس من الرسم","hint");
        return SvgEnd(sb);
    }

    private static string UaeG11CircleVisual(UaeG11VisualSpec spec)
    {
        var c=spec.Circle!;
        double r=c.Diameter/2;
        double xmin=spec.XMin,xmax=spec.XMax,ymin=Math.Min(0,c.Y-r)-2,ymax=Math.Max(0,c.Y+r)+2;
        double scale=Math.Min(350/(xmax-xmin),190/(ymax-ymin));
        double X(double x)=>210+scale*(x-(xmin+xmax)/2);
        double Y(double y)=>117-scale*(y-(ymin+ymax)/2);
        var sb=SvgStart(spec.Label);
        UaeG11Line(sb,35,Y(0),385,Y(0),"axis");
        UaeG11Line(sb,X(0),22,X(0),212,"axis");
        Text(sb,389,Y(0)-4,"x","hint");Text(sb,X(0)+4,18,"y","hint");
        sb.Append($"<circle cx='{F(X(c.X))}' cy='{F(Y(c.Y))}' r='{F(scale*r)}' class='shape'/>");
        if(c.ShowGivenLabels)
        {
            UaeG11Line(sb,X(c.X-r),Y(c.Y),X(c.X+r),Y(c.Y),"shape dash");
            sb.Append($"<circle cx='{F(X(c.X))}' cy='{F(Y(c.Y))}' r='3' class='point'/>");
        }
        if(c.ShowGivenLabels)
        {
            Text(sb,30,232,$"المركز ({F(c.X)}, {F(c.Y)})","label");
            Text(sb,245,232,$"القطر = {F(c.Diameter)}","label");
        }
        else
        {
            for(int i=-4;i<=4;i++)
            {
                double val=i*Math.Ceiling(r/4);
                if(val>=xmin&&val<=xmax){UaeG11Line(sb,X(val),Y(0)-3,X(val),Y(0)+3,"tick");Text(sb,X(val)-5,Y(0)+15,F(val),"hint");}
                if(val>=ymin&&val<=ymax){UaeG11Line(sb,X(0)-3,Y(val),X(0)+3,Y(val),"tick");Text(sb,X(0)+5,Y(val),F(val),"hint");}
            }
        }
        return SvgEnd(sb);
    }

    private static string? UaeG11GraphVisual(UaeG11VisualSpec spec)
    {
        const double left=52,right=390,top=20,bottom=203;
        const int steps=480;
        double xmin=spec.XMin,xmax=spec.XMax;
        if(!double.IsFinite(xmin)||!double.IsFinite(xmax)||xmax<=xmin)return null;
        double dx=(xmax-xmin)/steps;
        var magnitudes=new List<double>();
        var observations=new List<double>();
        foreach(var c in spec.Curves)
            for(int i=0;i<=steps;i++)
            {
                double x=xmin+i*dx;
                if(c.ExcludedX.Any(e=>Math.Abs(x-e)<dx/8))continue;
                double y=c.Evaluate(x);
                if(double.IsFinite(y))magnitudes.Add(Math.Abs(y));
            }
        foreach(var p in spec.Points)
        {
            if(!double.IsFinite(p.X)||!double.IsFinite(p.Y))return null;
            observations.Add(p.Y);
        }
        if(magnitudes.Count==0 && observations.Count==0)return null;
        magnitudes.Sort();
        double bound=magnitudes.Count==0?0:magnitudes[(int)((magnitudes.Count-1)*0.82)];
        // For observations preserve the complete raw dataset; for curves trim
        // extreme offscreen pole values without joining across exclusions.
        double ymin,ymax;
        if(spec.Curves.Length==0)
        {
            ymin=Math.Min(0,observations.Min());ymax=Math.Max(0,observations.Max());
            double pad=Math.Max(1,(ymax-ymin)*0.08);ymin-=pad;ymax+=pad;
        }
        else
        {
            bound=Math.Max(0.1,bound*1.12);
            if(observations.Count>0)bound=Math.Max(bound,observations.Max(v=>Math.Abs(v))*1.12);
            ymin=-bound;ymax=bound;
        }
        if(!double.IsFinite(ymin)||!double.IsFinite(ymax)||ymax<=ymin)return null;
        double X(double x)=>left+(right-left)*(x-xmin)/(xmax-xmin);
        double Y(double y)=>bottom-(bottom-top)*(y-ymin)/(ymax-ymin);
        var sb=SvgStart(spec.Label);
        UaeG11Line(sb,left,Y(0),right,Y(0),"axis");
        if(xmin<=0&&xmax>=0)UaeG11Line(sb,X(0),top,X(0),bottom,"axis");
        else UaeG11Line(sb,left,top,left,bottom,"axis");
        for(int i=0;i<=4;i++)
        {
            double x=xmin+(xmax-xmin)*i/4;
            double y=ymin+(ymax-ymin)*i/4;
            UaeG11Line(sb,X(x),bottom-4,X(x),bottom+3,"tick");
            Text(sb,X(x)-10,bottom+17,UaeG11Tick(x),"hint");
            UaeG11Line(sb,left-4,Y(y),left+3,Y(y),"tick");
            Text(sb,3,Y(y)+3,UaeG11Tick(y),"hint");
        }
        Text(sb,398,bottom,"x","hint");Text(sb,left+4,15,"y","hint");
        int index=0;
        foreach(var curve in spec.Curves)
        {
            var path=new StringBuilder();bool active=false;
            double prev=double.NaN;
            for(int i=0;i<=steps;i++)
            {
                double x=xmin+i*dx;
                bool excluded=curve.ExcludedX.Any(e=>Math.Abs(x-e)<dx/8 ||
                    (double.IsFinite(prev)&&prev<e&&e<x));
                double y=excluded?double.NaN:curve.Evaluate(x);
                if(!double.IsFinite(y)||y<ymin||y>ymax){active=false;prev=x;continue;}
                path.Append(active?" L ":" M ").Append(F(X(x))).Append(' ').Append(F(Y(y)));
                active=true;prev=x;
            }
            if(path.Length>0)sb.Append($"<path d='{path}' class='shape{(index%2==1?" dash":"")}'{(index==2?" stroke-dasharray='2 4'":"")}/>");
            if(!string.IsNullOrEmpty(curve.Label))Text(sb,54+index*112,245,curve.Label,"hint");
            index++;
        }
        foreach(var p in spec.Points)
            if(p.X>=xmin&&p.X<=xmax&&p.Y>=ymin&&p.Y<=ymax)
                sb.Append($"<circle cx='{F(X(p.X))}' cy='{F(Y(p.Y))}' r='4' class='point'/>");
        return SvgEnd(sb);
    }

    private static string UaeG11Tick(double x)
        => x.ToString(Math.Abs(x)>0&&Math.Abs(x)<0.01?"0.0000":Math.Abs(x)>=10000?"0.##E+0":"0.##",
            System.Globalization.CultureInfo.InvariantCulture);
}
