using System;
using System.Collections.Generic;
using System.IO;
namespace Synkoz {
 public sealed class CaptureConfig936 {public string MicroA01;public bool MicroOnTakeA01=true;public LatencySettingsA01 LatencyA01=new LatencySettingsA01();public List<Track> Tracks=new List<Track>();public string TakeFolder="";}
 public sealed partial class Preferences936 {public bool CaptureDefaultAppliedR70;public Length936 EffectLengthR70=Length936.Double_croche;public bool AnimationThumbnailsR70=true;public Dictionary<string,string> FoldersR68=new Dictionary<string,string>();public Dictionary<string,string> WindowLayoutsR11=new Dictionary<string,string>();public int AudioMixListWidthR11=240;public ControllerRouteR49 ControllerR49=new ControllerRouteR49();public GraphColors15 GraphColors15=new GraphColors15();public static event Action ChangedR2;public static void NotifyR2(){if(ChangedR2!=null)ChangedR2();}
  public int CleanTreeWidthR57=215,CleanFilesWidthR57=285;public GpuModeR86 GpuModeR86=GpuModeR86.Automatic;public int CleanSortR55;public bool CleanDescendingR55;public bool ShowClockR55=true;public int ClockColorR55=-1;public int ClockOpacityR55=85;public int CapturePreviewR55=320;public string MidiCaptureSourceR55="";public double CleanStartR54;public string CleanFolderR54="";public int CaptureLayoutR51;public bool FinalMidiR51;public string FinalPortR51="";public int PrepareParallelR30=1;public bool UseDefaultFolderR30;public bool KeepTablePreviewsR28;public bool SmartPresetsR19=true,MidiHelpR19=true;public string PersonalFontsR2="",PatchFolderR2="";public bool DeletePhoneR8;public string LastTakeR8;
  public string DefaultTakeFolder=Engine.Root;
  public string LastAnimationFolder="",LastExportFolder="",LastMontageFolder="",LastAudioPresetFolder="";public int PreviewMeasures=2,PreviewHeight=540;public string LastFxPresetFolder="",LastProjectFolder="";
  public string LastConfigFolder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"Snkoz","Config");
  public static string FilePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Snkoz","preferences.json");
  public static Preferences936 Load(){try{var p=Store934.Load<Preferences936>(FilePath)??new Preferences936();if(!p.CaptureDefaultAppliedR70){p.MidiCaptureSourceR55="Raspberry";p.FinalMidiR51=true;p.CaptureDefaultAppliedR70=true;}p.MarkGlobalR70();return p;}catch{var p=new Preferences936{CaptureDefaultAppliedR70=true,MidiCaptureSourceR55="Raspberry",FinalMidiR51=true};p.MarkGlobalR70();return p;}}
  bool baselineR70;Length936 initialDurationR70;bool initialThumbsR70;string initialCaptureR70;int initialAudioMixWidthR11;
  GpuModeR86 initialGpuModeR86;
  void MarkGlobalR70(){baselineR70=true;initialDurationR70=EffectLengthR70;initialThumbsR70=AnimationThumbnailsR70;initialCaptureR70=MidiCaptureSourceR55;initialGpuModeR86=GpuModeR86;initialAudioMixWidthR11=AudioMixListWidthR11;}
  public void Save(){if(baselineR70&&File.Exists(FilePath)){try{var latest=Load();if(EffectLengthR70==initialDurationR70)EffectLengthR70=latest.EffectLengthR70;if(AnimationThumbnailsR70==initialThumbsR70)AnimationThumbnailsR70=latest.AnimationThumbnailsR70;if(MidiCaptureSourceR55==initialCaptureR70){MidiCaptureSourceR55=latest.MidiCaptureSourceR55;FinalMidiR51=latest.FinalMidiR51;}if(GpuModeR86==initialGpuModeR86)GpuModeR86=latest.GpuModeR86;if(AudioMixListWidthR11==initialAudioMixWidthR11)AudioMixListWidthR11=latest.AudioMixListWidthR11;if(latest.WindowLayoutsR11!=null){if(WindowLayoutsR11==null)WindowLayoutsR11=new Dictionary<string,string>();foreach(var pair in latest.WindowLayoutsR11)if(!WindowLayoutsR11.ContainsKey(pair.Key))WindowLayoutsR11[pair.Key]=pair.Value;}CaptureDefaultAppliedR70=true;}catch(Exception ex){LogR9.Write(ex.ToString());}}Store934.Save(FilePath,this);MarkGlobalR70();}
 }
 public static class Sources936 {
  public static string Label(Track t){if(!string.IsNullOrWhiteSpace(t.ShortName))return t.ShortName.Trim();if(t.Video!=null){if(t.Video.TextSource=="EP")return "Raspberry écran principal";if(t.Video.TextSource=="ABCD")return "Raspberry quatre écrans";return t.Video.Name;}return t.Audio==null?"Sans source":t.Audio.Name;}
  public static string FileLabel(Track t){string name=Label(t)??"Source";foreach(char c in Path.GetInvalidFileNameChars())name=name.Replace(c,'_');name=name.Trim().TrimEnd('.');if(name.Length==0)name="Source";return name.Length>65?name.Substring(0,65):name;}
 }
}


