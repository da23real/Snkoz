using System;using System.Collections.Generic;using System.Globalization;using System.Linq;
namespace Synkoz {
 internal sealed class Atn205 {
  internal sealed class Point {internal uint Id;internal long Tick;internal int Value,Bend,Pivot;internal bool Selected;}
  internal readonly List<Point> Points=new List<Point>();internal readonly List<Point> incoming=new List<Point>();
  internal string Name="";internal uint Session;internal int Phase,Lane=-1,Track,Pattern,Kind,Object,Parameter,Minimum,Maximum,Focus,Expected;internal bool Song,Ready;internal long End=1536;internal Action Changed;
  internal string Title{get{return "ATN · piste "+(Track+1)+(Song?" · Song / ZL":" · pattern "+(Pattern+1))+" · "+TargetName;}}
  internal string TargetName{get{if(Name.Length>0)return Name;string[] n={"CC","ENV/LFO","Profondeur","Mod","Ratio","Delay","NRPN7","NRPN14","Roll","Programme","Piste"};return (Kind<n.Length?n[Kind]:"Paramètre")+" "+Object+":"+Parameter;}}
  internal bool Accept(string line){if(!line.StartsWith("ATN,"))return false;string[] a=line.Split(',');
   try {switch(a[1]){
    case "PICK":Phase=1;Ready=false;break;
    case "CLOSE":Phase=0;Ready=false;break;
    case "STATE":Session=uint.Parse(a[2]);Phase=int.Parse(a[3]);Lane=int.Parse(a[4]);Expected=int.Parse(a[5]);Ready=false;incoming.Clear();if(Lane<0){Points.Clear();Ready=true;}break;
    case "NAME":Name=System.Text.Encoding.ASCII.GetString(Enumerable.Range(0,a[2].Length/2).Select(i=>Convert.ToByte(a[2].Substring(i*2,2),16)).ToArray());break;
    case "LANE":Name="";Lane=int.Parse(a[2]);Track=int.Parse(a[3]);Pattern=int.Parse(a[4]);Song=a[5]=="1";Kind=int.Parse(a[6]);Object=int.Parse(a[7]);Parameter=int.Parse(a[8]);Minimum=int.Parse(a[9]);Maximum=int.Parse(a[10]);break;
    case "RANGE":End=long.Parse(a[2]);break;
    case "POINT":if(uint.Parse(a[2])!=Session)break;incoming.Add(new Point{Id=uint.Parse(a[3]),Tick=long.Parse(a[4]),Value=int.Parse(a[5]),Bend=int.Parse(a[6]),Pivot=int.Parse(a[7]),Selected=a[8]=="1"});break;
    case "END":if(uint.Parse(a[2])==Session&&incoming.Count==Expected){Focus=int.Parse(a[3]);Points.Clear();Points.AddRange(incoming);Ready=true;}break;
   }}catch(FormatException){Ready=false;LogR9.Write("ATN invalid packet "+line);}catch(IndexOutOfRangeException){Ready=false;LogR9.Write("ATN truncated packet "+line);}catch(OverflowException){Ready=false;LogR9.Write("ATN overflow packet "+line);}
   if(Changed!=null)Changed();return true;
  }
  internal string Edit(string command){return "ATN,EDIT,"+Session+","+command;}
  internal static double Shape(double x,int bend,int pivot){if(x<=0)return 0;if(x>=1)return 1;if(bend==0)return x;double a=pivot/1000.0,y=a+bend/100.0*a*(1-a),s=y/a,r=(1-y)/(1-a),m=2*s*r/(s+r),t=x<a?x/a:(x-a)/(1-a),span=x<a?a:1-a,lo=x<a?0:y,hi=x<a?y:1,m0=(x<a?s:m)*span,m1=(x<a?m:r)*span;return (2*t*t*t-3*t*t+1)*lo+(t*t*t-2*t*t+t)*m0+(-2*t*t*t+3*t*t)*hi+(t*t*t-t*t)*m1;}
 }
}
