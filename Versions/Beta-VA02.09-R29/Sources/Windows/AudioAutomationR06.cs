using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace Synkoz {
 public sealed class AudioAutomationPointR06 {
  public double Time;
  public double Value;public bool ResetR06;
 }
 public sealed class AudioAutomationR06 {
  public string Parameter="";
  public int Channel,CC;
  public bool Armed=true,Manual,CenterMappingR06,Reverse;
  public string RangeModeR06="Amplitude totale";
  public int InputMin=0,InputMax=127,InputCenter=64;
  public double OutputMin,OutputMax,OutputCenter;
  public List<AudioAutomationPointR06> Points=new List<AudioAutomationPointR06>();
  public void Validate(double minimum,double maximum){
   if(string.IsNullOrWhiteSpace(Parameter)||Channel<0||Channel>31||CC<0||CC>127||InputMin<0||InputMax>127||InputMin>=InputMax||InputCenter<InputMin||InputCenter>InputMax||CenterMappingR06&&(InputCenter<=InputMin||InputCenter>=InputMax)||Points==null||Points.Count>2000000)throw new InvalidOperationException("Assignation Audio FX invalide.");
   if(!Finite(OutputMin)||!Finite(OutputMax)||!Finite(OutputCenter)||OutputMin<minimum||OutputMin>maximum||OutputMax<minimum||OutputMax>maximum||OutputCenter<minimum||OutputCenter>maximum||OutputMin>OutputMax||CenterMappingR06&&(OutputCenter<OutputMin||OutputCenter>OutputMax))throw new InvalidOperationException("Plage d’automation Audio FX invalide.");
   if(Points.Any(p=>p==null||!Finite(p.Time)||p.Time<0||!Finite(p.Value)||!p.ResetR06&&(p.Value<minimum||p.Value>maximum))||Points.Zip(Points.Skip(1),(a,b)=>a.Time>=b.Time).Any(x=>x))throw new InvalidOperationException("Points d’automation Audio FX invalides.");
  }
  public double Map(int input){
   double value=Math.Max(InputMin,Math.Min(InputMax,input));
   if(Reverse)value=InputMin+InputMax-value;
   if(CenterMappingR06){
    if(value<=InputCenter)return OutputMin+(OutputCenter-OutputMin)*(value-InputMin)/Math.Max(1,InputCenter-InputMin);
    return OutputCenter+(OutputMax-OutputCenter)*(value-InputCenter)/Math.Max(1,InputMax-InputCenter);
   }
   return OutputMin+(OutputMax-OutputMin)*(value-InputMin)/(double)(InputMax-InputMin);
  }
  public bool ValueAt(double time,out double value){
   value=0;
   if(Points==null||Points.Count==0)return false;
   int lo=0,hi=Points.Count;
   while(lo<hi){int mid=lo+(hi-lo)/2;if(Points[mid].Time<=time)lo=mid+1;else hi=mid;}
   if(lo==0||Points[lo-1].ResetR06)return false;
   value=Points[lo-1].Value;
   return true;
  }
  static bool Finite(double value){return !double.IsNaN(value)&&!double.IsInfinity(value);}
 }
 internal static class AudioAutomationRangeR06 {
  internal static void SetMode(AudioAutomationR06 assignment,string mode,double current,double minimum,double maximum){
   assignment.RangeModeR06=mode;
   assignment.CenterMappingR06=mode=="Centre";
   assignment.OutputMin=mode=="Minimum"?current:minimum;
   assignment.OutputMax=mode=="Maximum"?current:maximum;
   assignment.OutputCenter=mode=="Centre"?current:(assignment.OutputMin+assignment.OutputMax)/2;
   if(mode=="Amplitude totale"||mode=="Centre"){assignment.OutputMin=minimum;assignment.OutputMax=maximum;if(mode=="Amplitude totale")assignment.OutputCenter=(minimum+maximum)/2;}
  }
  internal static bool Show(IWin32Window owner,AudioAutomationR06 assignment,double current,double minimum,double maximum){
   var edited=UiR2.Copy(assignment);
   using(var form=new Form{Text="Assignation Audio FX — "+assignment.Parameter,ClientSize=new System.Drawing.Size(440,330),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
    var channel=new NumericUpDown{Left=160,Top=14,Width=75,Minimum=1,Maximum=16,Value=edited.Channel+1};
    var cc=new NumericUpDown{Left=320,Top=14,Width=75,Minimum=0,Maximum=127,Value=edited.CC};
    form.Controls.Add(new Label{Text="Canal MIDI",Left=12,Top=17,AutoSize=true});form.Controls.Add(channel);form.Controls.Add(new Label{Text="CC",Left=270,Top=17,AutoSize=true});form.Controls.Add(cc);
    var mode=new ComboBox{Left=12,Top=54,Width=210,DropDownStyle=ComboBoxStyle.DropDownList};mode.Items.AddRange(new object[]{"Amplitude totale","Minimum","Maximum","Centre"});int selected=Array.IndexOf(new[]{"Amplitude totale","Minimum","Maximum","Centre"},edited.RangeModeR06);mode.SelectedIndex=selected<0?0:selected;
    var applyMode=new ComboBox{Left=230,Top=54,Width=195,DropDownStyle=ComboBoxStyle.DropDownList};applyMode.Items.AddRange(new object[]{"Appliquer à la valeur actuelle","Garder la plage actuelle"});applyMode.SelectedIndex=0;
    form.Controls.Add(new Label{Text="Plage de fonctionnement",Left=12,Top=34,AutoSize=true});form.Controls.Add(mode);form.Controls.Add(applyMode);
    var advanced=new CheckBox{Text="Paramètres avancés",Left=12,Top=88,AutoSize=true};form.Controls.Add(advanced);
    var panel=new Panel{Left=12,Top=112,Width=414,Height=148,Visible=false,BorderStyle=BorderStyle.FixedSingle};form.Controls.Add(panel);
    Func<string,double,double,double,int,int,NumericUpDown> number=(label,value,low,high,x,y)=>{
     panel.Controls.Add(new Label{Text=label,Left=x,Top=y+3,Width=125,AutoSize=false});
     var n=new NumericUpDown{Left=x+128,Top=y,Width=78,DecimalPlaces=3,Minimum=(decimal)low,Maximum=(decimal)high,Value=Math.Max((decimal)low,Math.Min((decimal)high,(decimal)value)),Increment=.1M};
     panel.Controls.Add(n);return n;
    };
    var inMin=number("Entrée min.",edited.InputMin,0,126,8,8);
    var inMax=number("Entrée max.",edited.InputMax,1,127,216,8);
    var inCenter=number("Centre d’entrée",edited.InputCenter,0,127,8,40);
    var outMin=number("Sortie min.",edited.OutputMin,minimum,maximum,216,40);
    var outMax=number("Sortie max.",edited.OutputMax,minimum,maximum,8,72);
    var outCenter=number("Sortie centre",edited.OutputCenter,minimum,maximum,216,72);
    var reverse=new CheckBox{Text="Sens inversé",Left=8,Top=112,AutoSize=true,Checked=edited.Reverse};panel.Controls.Add(reverse);
    advanced.CheckedChanged+=delegate{panel.Visible=advanced.Checked;form.Height=advanced.Checked?380:330;};
    var help=new Label{Left=12,Top=268,Width=410,Height=35,Text="Minimum / Maximum ancrent une borne sur la valeur actuelle. Centre conserve les deux courses jusqu’aux bornes autorisées, même si elles sont asymétriques."};form.Controls.Add(help);
    var ok=new Synkoz.RoundedButtonR15{Text="Valider",Left=246,Top=306,Width=82,DialogResult=DialogResult.OK};var cancel=new Synkoz.RoundedButtonR15{Text="Annuler",Left=338,Top=306,Width=82,DialogResult=DialogResult.Cancel};form.Controls.Add(ok);form.Controls.Add(cancel);form.AcceptButton=ok;form.CancelButton=cancel;
    if(Synkoz.DialogsR15.Show(form, owner)!=DialogResult.OK)return false;
    edited.Channel=(int)channel.Value-1;edited.CC=(int)cc.Value;
    if(applyMode.SelectedIndex==0)SetMode(edited,(string)mode.SelectedItem,current,minimum,maximum);
    if(advanced.Checked){edited.InputMin=(int)inMin.Value;edited.InputMax=(int)inMax.Value;edited.InputCenter=(int)inCenter.Value;edited.OutputMin=(double)outMin.Value;edited.OutputMax=(double)outMax.Value;edited.OutputCenter=(double)outCenter.Value;edited.CenterMappingR06=(string)mode.SelectedItem=="Centre";edited.RangeModeR06=(string)mode.SelectedItem;edited.Reverse=reverse.Checked;}
    edited.Validate(minimum,maximum);assignment.Channel=edited.Channel;assignment.CC=edited.CC;assignment.RangeModeR06=edited.RangeModeR06;assignment.InputMin=edited.InputMin;assignment.InputMax=edited.InputMax;assignment.InputCenter=edited.InputCenter;assignment.OutputMin=edited.OutputMin;assignment.OutputMax=edited.OutputMax;assignment.OutputCenter=edited.OutputCenter;assignment.CenterMappingR06=edited.CenterMappingR06;assignment.Reverse=edited.Reverse;return true;
   }
  }
 }
 internal static class AudioAutomationRenderR06 {
    internal static bool HasAutomation(AudioFxR2 fx){return fx!=null&&fx.AutomationsR06!=null&&((fx.Enabled&&(fx.ForceDspR06||fx.AutomationsR06.Count>0))||fx.AutomationsR06.Any(a=>a!=null&&a.Parameter=="Volume d’entrée (%)"));}
    internal static void ProcessFile(string input,string output,AudioFxR2 settings,double origin,CancellationToken token){
     settings.Validate();
     string rawInput=output+".input.f32",rawOutput=output+".output.f32";
     try{
      RenderRangeR3.Run("-v error -y -i "+Engine.Q(input)+" -vn -ac 2 -ar 48000 -f f32le "+Engine.Q(rawInput),token);
      var dsp=new Dsp941(settings);byte[] buffer=new byte[32768];float[] samples=new float[buffer.Length/4];long frames=0;
      using(var source=File.OpenRead(rawInput))using(var destination=new FileStream(rawOutput,FileMode.Create,FileAccess.Write,FileShare.None)){
       int carry=0,read;
       while((read=source.Read(buffer,carry,buffer.Length-carry))>0){
        token.ThrowIfCancellationRequested();int available=carry+read,usable=available-available%8;
        Buffer.BlockCopy(buffer,0,samples,0,usable);for(int i=0;i<usable/4;i+=2){double left=samples[i],right=samples[i+1];dsp.Process(ref left,ref right,origin+frames/48000.0);samples[i]=(float)left;samples[i+1]=(float)right;frames++;}Buffer.BlockCopy(samples,0,buffer,0,usable);
        destination.Write(buffer,0,usable);carry=available-usable;if(carry>0)Buffer.BlockCopy(buffer,usable,buffer,0,carry);
       }
       if(dsp.LatencyFramesR06>0){var tail=new float[dsp.LatencyFramesR06*2];for(int i=0;i<tail.Length;i+=2){double l=0,r=0;dsp.Process(ref l,ref r,origin+(frames+i/2)/48000.0);tail[i]=(float)l;tail[i+1]=(float)r;}var bytes=new byte[tail.Length*4];Buffer.BlockCopy(tail,0,bytes,0,bytes.Length);destination.Write(bytes,0,bytes.Length);}if(carry!=0)throw new InvalidDataException("Flux audio automatisé tronqué.");
      }
      if(frames==0)throw new InvalidDataException("Flux audio automatisé vide.");
      RenderRangeR3.Run("-v error -y -f f32le -ar 48000 -ac 2 -i "+Engine.Q(rawOutput)+(dsp.LatencyFramesR06>0?" -af atrim=start_sample="+dsp.LatencyFramesR06+":end_sample="+(dsp.LatencyFramesR06+frames):"")+" -c:a pcm_s16le "+Engine.Q(output),token);
     }finally{if(File.Exists(rawInput))File.Delete(rawInput);if(File.Exists(rawOutput))File.Delete(rawOutput);}
  }
 }
}
