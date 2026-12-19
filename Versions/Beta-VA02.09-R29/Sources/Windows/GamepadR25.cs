using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
namespace Synkoz {
 public sealed partial class SourceBindingR12 {public bool Add25; public double Strength25=1;}
 internal sealed class PadInput25 {
  const string Prefix="Manette MIDI • ";
  readonly bool xbox; readonly int index;
  readonly PadMidiR78 midi=new PadMidiR78(new GamepadMapR78(),true);
  bool connected;
  internal static bool IsPad(string input){return input!=null&&input.StartsWith(Prefix,StringComparison.Ordinal);}
  internal static string[] Devices(){return PadDeviceR78.Devices().Select(x=>Prefix+x).ToArray();}
  internal PadInput25(string input){xbox=input.Contains("XInput");index=int.Parse(input.Split(' ').Last());}
  internal void Poll(Action<int,double> send){
   var state=PadDeviceR78.Read(xbox,index,7000);
   if(state==null&&!connected)return;
   connected=state!=null;double now=ControllerInputR60.Now;
   foreach(int packet in midi.Change(state))send(packet,now);
  }
  internal static void Map(ProjectControllersR60 settings){
   for(int i=0;i<6;i++){
    int cc=20+i;
    if(settings.Maps.Any(m=>m.InputCC==cc&&m.InputChannel<=1))continue;
    settings.Maps.Add(new ControllerMapR60{InputCC=cc,CC=cc,Name=Motion25.Names[i],Short="A"+(i+1)});
   }
  }
 }
 internal static class Motion25 {
  internal static readonly string[] Names={"Déplacement X","Déplacement Y","Secousse X","Secousse Y","Zoom −","Zoom +","Zoom absolu","Zoom centré"};
  internal static string Key(int i){return "Pad25 "+Names[i];}
  internal static double Axis(double value){return (value-64)/(value<64?64:63);}
  internal static GraphNode15 Apply(GraphNode15 n,IEnumerable<GraphEvent15> events,Montage model,double time){
   if(!n.ControlsR12.Any(b=>b.Parameter.StartsWith("Pad25 ")))return n;
   double x=0,y=0,z=1;
   foreach(var b in n.ControlsR12){
    if(!b.Parameter.StartsWith("Pad25 "))continue;
    int i=Array.IndexOf(Names,b.Parameter.Substring(6));if(i<0)continue;
    double v=Motion27.Signal(b,events,time,i);if(double.IsNaN(v))continue;
    double amount=b.Strength25;
    if(i==0)x+=v*amount;
    if(i==1)y+=v*amount;
    if(i==2)x+=v*amount*(b.Manual27?1:Math.Sin(time*83));
    if(i==3)y+=v*amount*(b.Manual27?1:Math.Sin(time*101));
    if(i==4||i==5)z+=(i==4?-1:1)*v*amount/100;
    if(i==6)z=v*amount/100;
    if(i==7)z+=v*amount/100;
   }
   z=Math.Max(0,Math.Min(10,z));var result=n.RenderCopyR19();var p=result.PlacementR4=UiR2.Copy(n.PlacementR4);
   p.X+=x;p.Y+=y;if(z<=0)result.ImageOpacityR6=0;
   p.Width=Math.Max(.1,p.Width*z);p.Height=Math.Max(.1,p.Height*z);return result;
  }
  internal static void Set(GraphNode15 n,int i,bool enabled,int cc,double strength){
   var b=n.ControlsR12.FirstOrDefault(x=>x.Parameter==Key(i));
   if(!enabled){if(b!=null)n.ControlsR12.Remove(b);return;}
   if(b==null){b=new SourceBindingR12{Parameter=Key(i),Min=0,Max=127};n.ControlsR12.Add(b);}
   b.Input=new MidiSelectR4{Kind="CC",Channel=0,CC=cc};b.Strength25=strength;
  }
 }
}
