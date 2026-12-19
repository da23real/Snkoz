using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace Synkoz {
 public sealed partial class SourceBindingR12 {
  public bool Reverse27,Manual27,Rate27;
  public double Dead27,Smooth27;
 }
 internal static class Motion27 {
  internal const int Pitch=128;
  internal static double Raw(int cc,double v){
   if(cc!=Pitch)return v;
   return v<8192?v/128:64+(v-8192)*63/8191;
  }
  static double Scale(SourceBindingR12 b,double v,bool center){
   double input=center?Motion25.Axis(v):v/127.0;
   if(b.Reverse27)input=center?-input:1-input;
   double d=Math.Min(.99,b.Dead27/100);
   return Math.Sign(input)*Math.Max(0,Math.Abs(input)-d)/(1-d);
  }
  internal static double Signal(SourceBindingR12 b,IEnumerable<GraphEvent15> events,double time,int i){
   bool center=i<4||i==7;double t=time;
   
   bool rate=b.Rate27&&(i==4||i==5);
   if(!rate&&b.Smooth27<=0){
    if(b.LocalR67&&b.PointsR06!=null){double value=ParameterAutomationR06.Value(b.PointsR06,t-b.OriginR67,double.NaN);if(double.IsNaN(value))return i==6?double.NaN:0;return Scale(b,value,center);}
    if(b.Input==null)return 0;
    var seq=b.LocalR67?b.TakeR67:events;if(b.LocalR67)t-=b.OriginR67;
    GraphEvent15 last=null;
    var ordered=seq as List<GraphEvent15>;
    if(ordered!=null){for(int j=ordered.Count-1;j>=0;j--){var e=ordered[j];if(e.Time<=t&&(b.LocalR67||b.Input.Matches(e))){last=e;break;}}}
    else foreach(var e in seq)if(e.Time<=t&&(last==null||last.Time<=e.Time)&&(b.LocalR67||b.Input.Matches(e)))last=e;
    if(last==null||last.Kind=="ResetR67")return i==6?double.NaN:0;
    return Scale(b,Raw(last.CC,last.Value),center);
   }
   IEnumerable<AudioAutomationPointR06> points;
   if(b.LocalR67)t-=b.OriginR67;
   if(b.LocalR67&&b.PointsR06!=null)points=b.PointsR06;
   else points=(b.LocalR67?b.TakeR67:events).Where(e=>b.LocalR67||b.Input!=null&&b.Input.Matches(e)).Select(e=>new AudioAutomationPointR06{Time=e.Time,Value=Raw(e.CC,e.Value),ResetR06=e.Kind=="ResetR67"});
   double prev=b.LocalR67?0:b.OriginR67,held=0,filtered=0,total=0,tau=b.Smooth27/1000;
   Action<double> integrate=until=>{
    double dt=Math.Max(0,until-prev),decay=tau>0?Math.Exp(-dt/tau):0;
    total+=held*dt+(filtered-held)*tau*(1-decay);
    filtered=held+(filtered-held)*decay;prev=until;
   };
   bool any=false;
   foreach(var p in points){if(p.Time>t)break;integrate(p.Time);held=p.ResetR06?0:Scale(b,p.Value,center);any=!p.ResetR06;}
   integrate(t);return rate?total:i==6&&!any?double.NaN:filtered;
  }
  internal static bool Edit(Form owner,Montage model,GraphNode15 node){
   using(var f=new Form{Text="Pilotage MIDI du placement • "+node.Name,ClientSize=new Size(904,460),AutoScroll=true,StartPosition=FormStartPosition.CenterParent,AutoScaleMode=AutoScaleMode.None})
   using(var timer=new Timer{Interval=16}){
    var enabled=new CheckBox[8];var sources=new ComboBox[8];var channels=new NumericUpDown[8];
    var amp=new NumericUpDown[8];var reverse=new CheckBox[8];var dead=new NumericUpDown[8];var smooth=new NumericUpDown[8];
    int[] left={14,194,273,391,480,573,642,754};string[] headings={"Fonction","Canal","Message","Détecter","Ampl. %","Inv.","Zone %","Lissage ms"};
    for(int k=0;k<8;k++)f.Controls.Add(new Label{Left=left[k],Top=14,AutoSize=true,Text=headings[k]});
    var mode=new ComboBox{Left=14,Top=313,Width=265,DropDownStyle=ComboBoxStyle.DropDownList};
    mode.Items.AddRange(new[]{"Tremblement manuel XY","Tremblement automatique"});
    mode.SelectedIndex=node.ControlsR12.Any(b=>(b.Parameter==Motion25.Key(2)||b.Parameter==Motion25.Key(3))&&!b.Manual27)?1:0;
    var rate=new CheckBox{Left=308,Top=314,Width=355,Text="Zoom − / + cumulatif (amplitude en % par seconde)",Checked=node.ControlsR12.Any(b=>b.Rate27)};
    var status=new Label{Left=14,Top=354,Width=868,Height=46,Text="Canal 0 = tous. Zoom absolu : de 0 à l’amplitude choisie. Zoom centré : autour de la taille initiale.\nDécocher une ligne retire son assignation et sa courbe. Pour le jeu manuel, active Tremblement X et Y."};
    f.Controls.AddRange(new Control[]{mode,rate,status});
    ControllerInputR60 input=null;int learning=-1;
    Action<int,int> learned=(ch,id)=>{if(learning<0)return;int row=learning;learning=-1;channels[row].Value=ch;sources[row].SelectedIndex=id;enabled[row].Checked=true;status.Text="Appris • "+sources[row].Text+" / canal "+ch;};
    Action<int,int,int,double> cc=(ch,id,v,t)=>learned(ch,id);
    timer.Tick+=delegate{try{if(input!=null)input.Drain(cc);}catch(Exception ex){timer.Stop();LogR9.Write(ex.ToString());status.Text=ex.Message;}};
    for(int j=0;j<8;j++){
     int i=j,y=41+i*33;var b=node.ControlsR12.FirstOrDefault(x=>x.Parameter==Motion25.Key(i));
     enabled[i]=new CheckBox{Left=14,Top=y,Width=178,Text=i==2?"Tremblement X":i==3?"Tremblement Y":Motion25.Names[i],Checked=b!=null};
     channels[i]=new NumericUpDown{Left=194,Top=y,Width=65,Maximum=32,Value=b==null||b.Input==null?1:b.Input.Channel+1};
     var source=sources[i]=new ComboBox{Left=273,Top=y,Width=110,DropDownStyle=ComboBoxStyle.DropDownList};
     for(int n=0;n<128;n++)source.Items.Add("CC "+n);source.Items.Add("Pitch Bend");
     source.SelectedIndex=b==null||b.Input==null?(i==7?Pitch:i==6?74:20+i):b.Input.CC;
     var learn=new Button{Left=391,Top=y-2,Width=76,Height=26,Text="Learn"};
     learn.Click+=delegate{try{
      learning=-1;if(input==null){input=new ControllerInputR60(ProjectMidiR60.Settings(model),false);input.Pitch27=(ch,v,t)=>learned(ch,Pitch);}
      input.Drain(cc);learning=i;timer.Start();status.Text="Bouge le contrôleur pour "+enabled[i].Text+"…";
     }catch(Exception ex){LogR9.Write(ex.ToString());status.Text=ex.Message;}};
     amp[i]=new NumericUpDown{Left=480,Top=y,Width=82,Maximum=1000,DecimalPlaces=1,Value=b==null?(i<4?12:i==6?200:100):(decimal)b.Strength25};
     reverse[i]=new CheckBox{Left=580,Top=y,Width=32,Checked=b!=null&&b.Reverse27};
     dead[i]=new NumericUpDown{Left=642,Top=y,Width=83,Maximum=95,Value=b==null?0:(decimal)b.Dead27};
     smooth[i]=new NumericUpDown{Left=754,Top=y,Width=96,Maximum=3000,Increment=10,Value=b==null?0:(decimal)b.Smooth27};
     f.Controls.AddRange(new Control[]{enabled[i],channels[i],source,learn,amp[i],reverse[i],dead[i],smooth[i]});
    }
    for(int i=0;i<3;i++){int p=i*2;var btn=new Button{Left=14+i*166,Top=410,Width=158,Height=31,Text=new[]{"+ Déplacement XY","+ Tremblement XY","+ Zoom ±"}[i]};btn.Click+=delegate{enabled[p].Checked=enabled[p+1].Checked=true;};f.Controls.Add(btn);}
    var ok=new Button{Left=650,Top=410,Width=112,Height=31,Text="Appliquer",DialogResult=DialogResult.OK};
    var cancel=new Button{Left=770,Top=410,Width=112,Height=31,Text="Annuler",DialogResult=DialogResult.Cancel};
    f.Controls.AddRange(new Control[]{ok,cancel});f.CancelButton=cancel;
    try{if(f.ShowDialog(owner)!=DialogResult.OK)return false;}
    finally{timer.Stop();if(input!=null)input.Dispose();}
    for(int j=0;j<8;j++){
     int i=j;Motion25.Set(node,i,enabled[i].Checked,sources[i].SelectedIndex,(double)amp[i].Value);
     if(!enabled[i].Checked)continue;
     var b=node.ControlsR12.First(x=>x.Parameter==Motion25.Key(i));b.Input.Channel=(int)channels[i].Value-1;
     b.Manual27=mode.SelectedIndex==0;b.Rate27=(i==4||i==5)&&rate.Checked;b.Reverse27=reverse[i].Checked;
     b.Dead27=(double)dead[i].Value;b.Smooth27=(double)smooth[i].Value;
    }
    return true;
   }
  }
 }
}
