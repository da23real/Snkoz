using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Synkoz {
 public sealed class EqBandR2 {
  public string IdR06=Guid.NewGuid().ToString("N");
  public bool Enabled{get;set;}public double Frequency{get;set;}public double GainDb{get;set;}public double Q{get;set;}
  public EqBandR2(){Enabled=true;Frequency=1000;Q=1;}
  public override string ToString(){return (Enabled?"● ":"○ ")+Frequency+" Hz / "+GainDb+" dB";}
 }
 public sealed class AudioFxR2 {public List<string> OrderR21=new List<string>{"Gain","Égaliseur","Compresseur","Limiteur"}; public string[] OrderedR21(){return (OrderR21??new List<string>()).Concat(new[]{"Gain","Égaliseur","Compresseur","Limiteur"}).Distinct().Where(x=>x=="Gain"||x=="Égaliseur"||x=="Compresseur"||x=="Limiteur").ToArray();} internal bool ForceDspR06;public bool GainEnabled941;public List<AudioAutomationR06> AutomationsR06=new List<AudioAutomationR06>();
  [DisplayName("Volume d’entrée (%)")]public double InputVolumeR06{get;set;}
  [DisplayName("Traitements audio actifs")]public bool Enabled{get;set;}
  [DisplayName("Gain d’entrée (dB)")]public double GainDb{get;set;}
  [DisplayName("Bandes de l’égaliseur")]public List<EqBandR2> Bands{get;set;}
  [DisplayName("Compresseur actif")]public bool Compressor{get;set;}
  [DisplayName("Seuil compresseur (dB)")]public double ThresholdDb{get;set;}
  [DisplayName("Ratio compresseur")]public double Ratio{get;set;}
  [DisplayName("Attaque (ms)")]public double AttackMs{get;set;}
  [DisplayName("Relâchement (ms)")]public double ReleaseMs{get;set;}
  [DisplayName("Gain après compression (dB)")]public double MakeupDb{get;set;}
  [DisplayName("Limiteur actif")]public bool Limiter{get;set;}
  [DisplayName("Plafond limiteur (dB)")]public double LimitDb{get;set;}
  public AudioFxR2(){InputVolumeR06=100;ThresholdDb=-18;Ratio=3;AttackMs=20;ReleaseMs=250;LimitDb=-1;Bands=new List<EqBandR2>();}
  static string F(double x){return x.ToString("0.########",Engine.Inv);}
  static void Range(double x,double a,double b,string name){if(double.IsNaN(x)||double.IsInfinity(x)||x<a||x>b)throw new Exception(name+" : "+a+".."+b);}
  public void Validate(){Range(InputVolumeR06,0,100,"Volume d’entrée");Range(GainDb,-120,120,"Gain");Range(ThresholdDb,-60,0,"Seuil");Range(Ratio,1,20,"Ratio");Range(AttackMs,.01,2000,"Attaque");Range(ReleaseMs,.01,9000,"Relâchement");Range(MakeupDb,0,24,"Gain de compensation");Range(LimitDb,-24,0,"Plafond");if(Bands==null)throw new Exception("Liste EQ absente.");foreach(var b in Bands){Range(b.Frequency,20,20000,"Fréquence");Range(b.GainDb,-24,24,"Gain EQ");Range(b.Q,.1,20,"Q");}if(AutomationsR06==null)throw new Exception("Liste d’automations Audio FX absente.");foreach(var a in AutomationsR06){double min,max;if(a==null)throw new InvalidOperationException("Automation audio absente.");AudioParameterR06(a.Parameter,out min,out max);if(a.Parameter.StartsWith("EQ/")&&!Bands.Any(b=>b.IdR06==a.Parameter.Split('/')[1]))throw new InvalidOperationException("Bande EQ de lautomation absente.");a.Validate(min,max);}}
  public static void AudioParameterR06(string parameter,out double min,out double max){min=0;max=1;if(parameter=="Volume d’entrée (%)"){min=0;max=100;}else if(parameter=="Gain (dB)"){min=-120;max=120;}else if(parameter=="Seuil (dB)"){min=-60;max=0;}else if(parameter=="Ratio"){min=1;max=20;}else if(parameter=="Attaque (ms)"){min=.01;max=2000;}else if(parameter=="Relâchement (ms)"){min=.01;max=9000;}else if(parameter=="Compensation (dB)"){min=0;max=24;}else if(parameter=="Plafond (dB)"){min=-24;max=0;}else if(parameter.StartsWith("EQ/")){if(parameter.EndsWith("/Gain (dB)")){min=-24;max=24;}else if(parameter.EndsWith("/Fréquence (Hz)")){min=20;max=20000;}else if(parameter.EndsWith("/Q")){min=.1;max=20;}else throw new InvalidOperationException("Paramètre EQ inconnu : "+parameter);}else throw new InvalidOperationException("Paramètre Audio FX inconnu : "+parameter);}
  public bool ApplyParameterR06(string parameter,double value){if(parameter=="Volume d’entrée (%)")InputVolumeR06=value;else if(parameter=="Gain (dB)")GainDb=value;else if(parameter=="Seuil (dB)")ThresholdDb=value;else if(parameter=="Ratio")Ratio=value;else if(parameter=="Attaque (ms)")AttackMs=value;else if(parameter=="Relâchement (ms)")ReleaseMs=value;else if(parameter=="Compensation (dB)")MakeupDb=value;else if(parameter=="Plafond (dB)")LimitDb=value;else if(parameter.StartsWith("EQ/")){var parts=parameter.Split('/');var band=Bands.FirstOrDefault(b=>b.IdR06==parts[1]);if(band==null)return false;if(parts[2]=="Gain (dB)")band.GainDb=value;else if(parts[2]=="Fréquence (Hz)")band.Frequency=value;else if(parts[2]=="Q")band.Q=value;return true;}return true;}
  public static string Filter(AudioFxR2 fx){if(fx==null)return "";fx.Validate();var chain=new List<string>();if(fx.InputVolumeR06<10)chain.Add("volume=0");else if(Math.Abs(fx.InputVolumeR06-100)>1e-9)chain.Add("volume="+F(fx.InputVolumeR06/100.0));if(!fx.Enabled)return chain.Count==0?"":","+string.Join(",",chain);foreach(string stage in fx.OrderedR21()){if(stage=="Gain")chain.Add("volume="+F(fx.GainDb)+"dB");if(stage=="Égaliseur")foreach(var band in fx.Bands)if(band.Enabled)chain.Add("equalizer=f="+F(band.Frequency)+":t=q:w="+F(band.Q)+":g="+F(band.GainDb));if(stage=="Compresseur"&&fx.Compressor)chain.Add("acompressor=threshold="+F(Math.Pow(10,fx.ThresholdDb/20))+":ratio="+F(fx.Ratio)+":attack="+F(fx.AttackMs)+":release="+F(fx.ReleaseMs)+":makeup="+F(Math.Pow(10,fx.MakeupDb/20)));if(stage=="Limiteur"&&fx.Limiter)chain.Add("alimiter=limit="+F(Math.Pow(10,fx.LimitDb/20))+":level=false:latency=true");}return ","+string.Join(",",chain);}
 }
 public sealed class LegacyAudioFormR2:Form {
  AudioFxR2 draft;readonly PropertyGrid grid=new PropertyGrid();readonly Label status=new Label();
  public LegacyAudioFormR2(Montage m,int track){draft=UiR2.Copy(m.Tracks[track].Fx.Audio??new AudioFxR2());Text="Audio FX — "+Sources936.Label(m.Tracks[track]);UiR2.Fit(this,760,565);var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3};layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,78));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,42));Controls.Add(layout);grid.Dock=DockStyle.Fill;grid.SelectedObject=draft;layout.Controls.Add(grid,0,0);var actions=new FlowLayoutPanel{Dock=DockStyle.Fill};Action<string,Action> button=(name,action)=>{var b=new Synkoz.RoundedButtonR15{Text=name,AutoSize=true};b.Click+=delegate{try{action();}catch(Exception ex){status.Text=ex.Message;Synkoz.ErrorR8.Show(this,ex.Message,"Erreur");}};actions.Controls.Add(b);};
   Action apply=()=>{draft.Validate();m.Tracks[track].Fx.Audio=UiR2.Copy(draft);m.Save();status.Text="Audio mémorisé. Ordre : gain → EQ → compresseur → limiteur.";};button("Appliquer",apply);button("Preview piste",()=>{apply();var p=new Preview936();p.Show();p.Render(m,track);});
   button("Sauver preset",()=>{draft.Validate();using(var d=new SaveFileDialog{AutoUpgradeEnabled=true,InitialDirectory=FoldersR2.Get("audio"),Filter="Preset audio Snkoz|*.snkozaudio",FileName="Audio.snkozaudio"})if(Synkoz.DialogsR15.Show(d, this)==DialogResult.OK){Store934.Save(d.FileName,draft);FoldersR2.Set("audio",Path.GetDirectoryName(d.FileName));}});
   button("Charger preset",()=>{using(var d=new OpenFileDialog{AutoUpgradeEnabled=true,InitialDirectory=FoldersR2.Get("audio"),Filter="Preset audio Snkoz|*.snkozaudio"})if(Synkoz.DialogsR15.Show(d, this)==DialogResult.OK){var loaded=Store934.Load<AudioFxR2>(d.FileName);loaded.Validate();draft=loaded;grid.SelectedObject=draft;FoldersR2.Set("audio",Path.GetDirectoryName(d.FileName));}});button("Fermer",()=>Close());layout.Controls.Add(actions,0,1);status.Text="Effets intégrés sans MIDI. Bandes EQ : ouvrir la liste […] pour les éditer. Preset = chaîne complète.";status.Dock=DockStyle.Fill;layout.Controls.Add(status,0,2);
  }
 }
}

