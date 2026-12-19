using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Collections.Generic;
using Synkoz;
internal static class TestsR29 {
 static int n;
 static void Check(bool v,string label){if(!v)throw new Exception(label);Console.WriteLine("OK "+label);n++;}
 static BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 static object Get(object p,string k){return p.GetType().GetField(k,flags).GetValue(p);}
 static object Call(object p,string k,params object[] args){return p.GetType().GetMethod(k,flags).Invoke(p,args);}
 [STAThread] static int Main(){try{
  string root=Path.GetFullPath("Build/Tests29-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
  Preferences936.FilePath=Path.Combine(root,"prefs.json");LogR9.PathName=Path.GetFullPath("Validation/test-errors29.log");
  Language945.SettingsPathR15=Path.Combine(root,"lang");Language945.InitializeR15("fr");Application.EnableVisualStyles();
  foreach(int rate in new[]{44100,48000}){
   var track=new Track{Audio=new Device{Name="Test",Id="test"},Master29=true};
   var c=Engine.Start(track,root,1,false,"-hide_banner -f lavfi -i sine=sample_rate="+rate+":duration=4 -af ashowinfo -f null NUL");
   if(!c.Process.WaitForExit(10000))throw new Exception("FFmpeg timeout");c.Process.WaitForExit();
   Check(c.Process.ExitCode==0&&c.Samples29.Rate==rate&&c.Samples29.Frames==4L*rate,"FFmpeg "+rate);
   Check(Math.Abs(c.Samples29.Position(c.AudioOrigin)-c.AudioOrigin-4)<0.00001,"duration");
   Check(c.Samples29.Lost(c.Samples29.Last+3.1)&&!c.Samples29.Lost(c.Samples29.Last+1),"loss");
   c.Samples29.Observe("rate:32000 nb_samples:1",0);Check(c.Samples29.Error!=null,"rate change");
   c.Process.Dispose();
  }
  using(var host=new Form{ClientSize=new Size(1280,680),ShowInTaskbar=false,Opacity=0})using(var panel=new CapturePanel(()=>false,()=>{throw new Exception("connect");},s=>{throw new Exception("send");})){
   var tracks=(List<Track>)Get(panel,"tracks");tracks.Clear();Call(panel,"Render");host.Controls.Add(panel);host.Show();Application.DoEvents();
   var mode=(ComboBox)Get(panel,"midiMode941");Check(mode.SelectedIndex==3&&mode.Items.Count==5,"internal default");
   mode.SelectedIndex=4;Check(!(bool)Call(panel,"SelectMaster29"),"no input");
   tracks.Add(new Track{Audio=new Device{Name="A",Id="a"}});tracks.Add(new Track{Audio=new Device{Name="B",Id="b"}});
   Call(panel,"Render");Application.DoEvents();
   var choice=(ComboBox)Get(panel,"audioChoice29");choice.SelectedIndex=1;
   var bpm=(NumericUpDown)Get(panel,"bpm941");bpm.Value=115;
   Check(choice.Visible&&choice.Enabled&&choice.Right<=choice.Parent.ClientSize.Width&&bpm.Visible,"selector + BPM");
   Check((bool)Call(panel,"SelectMaster29")&&tracks[1].Master29&&!tracks[0].Master29,"chosen input B");
   var c=new Capture{Track=tracks[1],AudioOrigin=Engine.Epoch()};c.Samples29.Observe("rate:48000 nb_samples:480",Engine.Epoch());
   ((List<Capture>)Get(panel,"active")).Add(c);((Task)Call(panel,"AttachMaster29")).GetAwaiter().GetResult();
   Call(panel,"BeginInternalR06");var clock=(InternalClockR06)Get(panel,"internalClockR06");
   Check(Math.Abs(clock.Begin-c.AudioOrigin-2.01)<.00001,"2 s countdown");
   int pulses=0;Action<int,double> sink=(m,t)=>{if(m==248)pulses++;};
   clock.Drain((double)Call(panel,"InternalNowR06"),sink);Check(pulses==0,"no sample no pulse");
   c.Samples29.Observe("rate:48000 nb_samples:143999",Engine.Epoch());
   clock.Drain((double)Call(panel,"InternalNowR06"),sink);Check(pulses==46,"115 BPM");
   Call(panel,"ClearMaster29");Check(!tracks[1].Master29,"release");
   mode.SelectedIndex=0;Check(!choice.Visible&&((CheckBox)Get(panel,"startTee")).Visible,"Arduino");
   mode.SelectedIndex=3;Check(!choice.Visible,"internal");
   panel.GetType().GetField("shutting",flags).SetValue(panel,true);host.Close();
  }
  Console.WriteLine(n+" PASS");return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}}
}
