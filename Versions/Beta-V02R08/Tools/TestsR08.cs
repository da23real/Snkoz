using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.Serialization;
using Synkoz;

internal static class TestsR08 {
 static string root;
 static int checks;
 static void Check(bool value,string message){if(!value)throw new Exception(message);checks++;Console.WriteLine("PASS "+message);}
 static Track VideoTrack(string name,bool montage=false){return new Track{ShortName=name,Video=new Device{Name=name,Video=true},MontageTbo15=montage};}
 static Track AudioTrack(string name){var t=new Track{ShortName=name,Audio=new Device{Name=name}};t.Fx.Audio.Enabled=true;return t;}
 static string Tone(string name,int frequency){string path=Path.Combine(root,name);Engine.Run(Engine.FF,"-v error -y -f lavfi -i "+Engine.Q("sine=frequency="+frequency+":sample_rate=48000:duration=1")+" -ac 2 -c:a pcm_s16le "+Engine.Q(path));return path;}
 static string ColorVideo(string name,string color){string path=Path.Combine(root,name);Engine.Run(Engine.FF,"-v error -y -f lavfi -i "+Engine.Q("color=c="+color+":s=160x120:r=30:d=1")+" -an -c:v libx264 -preset ultrafast -pix_fmt yuv420p "+Engine.Q(path));return path;}
 static string VideoTone(string name,string color,int frequency){string path=Path.Combine(root,name);Engine.Run(Engine.FF,"-v error -y -f lavfi -i "+Engine.Q("color=c="+color+":s=160x120:r=30:d=1")+" -f lavfi -i "+Engine.Q("sine=frequency="+frequency+":sample_rate=48000:duration=1")+" -map 0:v -map 1:a -shortest -c:v libx264 -preset ultrafast -pix_fmt yuv420p -c:a aac -b:a 192k "+Engine.Q(path));return path;}
 static string AlphaOverlay(string name){string path=Path.Combine(root,name);Engine.Run(Engine.FF,"-v error -y -f lavfi -i "+Engine.Q("color=c=black@0.0:s=160x120:r=30:d=1,format=rgba,drawbox=x=0:y=0:w=80:h=120:color=blue@1.0:t=fill:replace=1")+" -an -c:v qtrle -pix_fmt argb "+Engine.Q(path));return path;}
 static double Rms(byte[] data){double sum=0;for(int i=0;i+1<data.Length;i+=2){double x=BitConverter.ToInt16(data,i)/32768.0;sum+=x*x;}return data.Length<2?0:Math.Sqrt(sum/(data.Length/2));}
 static byte[] AudioBytes(string path){return CalibrationMediaR5.Pipe("-i "+Engine.Q(path)+" -f s16le -ac 2 pipe:1",CancellationToken.None);}
 static byte[] PixelAt(string path,double time,double xRatio,double yRatio){var info=Engine.ProbeMedia(path);int x=Math.Min(info.Width-1,(int)(info.Width*xRatio)),y=Math.Min(info.Height-1,(int)(info.Height*yRatio));return CalibrationMediaR5.Pipe("-ss "+time.ToString("F3",Engine.Inv)+" -i "+Engine.Q(path)+" -frames:v 1 -f rawvideo -pix_fmt rgb24 pipe:1",CancellationToken.None).Skip((y*info.Width+x)*3).Take(3).ToArray();}
 static byte[] RgbaAt(string path,double time,double xRatio,double yRatio){var info=Engine.ProbeMedia(path);int x=Math.Min(info.Width-1,(int)(info.Width*xRatio)),y=Math.Min(info.Height-1,(int)(info.Height*yRatio));return CalibrationMediaR5.Pipe("-ss "+time.ToString("F3",Engine.Inv)+" -i "+Engine.Q(path)+" -frames:v 1 -f rawvideo -pix_fmt rgba pipe:1",CancellationToken.None).Skip((y*info.Width+x)*4).Take(4).ToArray();}
 static byte[] Pixel(string path,double time){return PixelAt(path,time,.5,.5);}
 static bool ColorIs(byte[] pixel,byte[] rgb){return pixel.Length==3&&pixel[0]>70&&pixel[1]<70&&pixel[2]<70?rgb[0]>180:pixel.Length==3&&pixel[1]>70&&pixel[0]<70&&pixel[2]<70?rgb[1]>180:pixel.Length==3&&pixel[2]>70&&pixel[0]<70&&pixel[1]<70?rgb[2]>180:false;}
 static object Get(object value,string name){return value.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public).GetValue(value);}
 static object Call(object value,string name,params object[] args){return value.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public).Invoke(value,args);}
 static void AudioExportModes(string first,string second){
  var m=new Montage{Folder=root,WorkspaceR11=Path.Combine(root,"AudioWorkspace"),Duration=1,ReferenceAudio=0,PreviewAudio939=new TrackFx936{PreviewAudioMode=0}};
  m.Tracks.Add(AudioTrack("Preview synthetic"));m.Tracks.Add(AudioTrack("Other synthetic"));
  m.Blocks.Add(new MediaBlock{Track=0,File=first,RawFile=first,RawDuration=1,Audio=true,Start=0,Duration=1});
  m.Blocks.Add(new MediaBlock{Track=1,File=second,RawFile=second,RawDuration=1,Audio=true,Start=0,Duration=1});
  string preview=RenderAudio(m,true,"Preview"),mix=RenderAudio(m,false,"Mix");
  double previewRms=Rms(AudioBytes(preview)),mixRms=Rms(AudioBytes(mix));
  Check(previewRms>.04&&mixRms>previewRms*1.3&&mixRms<previewRms*1.6,"Export preview mode uses the selected audio track while mix mode combines all active tracks");
  m.Tracks[1].MuteAudioR21=true;string muted=RenderAudio(m,false,"Muted");double mutedRms=Rms(AudioBytes(muted));
  Check(Math.Abs(mutedRms-previewRms)<previewRms*.03,"Export mix excludes muted audio tracks");
  m.Tracks[1].MuteAudioR21=false;m.PreviewAudio939.PreviewAudioMode=2;m.PreviewAudio939.PreviewAudio.Clear();
  string silent=RenderAudio(m,true,"SilentPreview");Check(Rms(AudioBytes(silent))<.0001,"An empty preview selection exports silence rather than falling back to the mix");
 }
 static void TrackExportModes(string videoAudio,string secondAudio){
  var m=new Montage{Folder=root,WorkspaceR11=Path.Combine(root,"TrackExportWorkspace"),Duration=1,ReferenceAudio=0,PreviewAudio939=new TrackFx936{PreviewAudioMode=0}};
  var video=VideoTrack("Video with audio");video.Audio=new Device{Name="Embedded synthetic audio"};video.Fx.Audio.Enabled=true;
  var other=AudioTrack("Independent audio");var curve=new AudioAutomationR06{Parameter="Gain (dB)",OutputMin=-24,OutputMax=24,OutputCenter=0,Points=new List<AudioAutomationPointR06>{new AudioAutomationPointR06{Time=0,Value=6}}};other.Fx.Audio.AutomationsR06.Add(curve);
  m.Tracks.Add(video);m.Tracks.Add(other);
  m.Blocks.Add(new MediaBlock{Track=0,File=videoAudio,RawFile=videoAudio,RawDuration=1,Video=true,Audio=true,Start=0,Duration=1});
  m.Blocks.Add(new MediaBlock{Track=1,File=secondAudio,RawFile=secondAudio,RawDuration=1,Audio=true,Start=0,Duration=1});
  string preview=Path.Combine(root,"track-preview.mp4"),mix=Path.Combine(root,"track-mix.mp4");
  HardwareExportR1.Track(m,0,preview,144,ExportEncoderR1.Logiciel,CancellationToken.None,(text,value)=>{},true);
  HardwareExportR1.Track(m,0,mix,144,ExportEncoderR1.Logiciel,CancellationToken.None,(text,value)=>{},false);
  double previewRms=Rms(AudioBytes(preview)),mixRms=Rms(AudioBytes(mix));
  Check(mixRms>previewRms*1.8&&mixRms<previewRms*2.7,"Rendered track mix includes another active track and its automated gain");
  m.Tracks[1].MuteAudioR21=true;string muted=Path.Combine(root,"track-muted.mp4");
  HardwareExportR1.Track(m,0,muted,144,ExportEncoderR1.Logiciel,CancellationToken.None,(text,value)=>{},false);
  Check(Math.Abs(Rms(AudioBytes(muted))-previewRms)<previewRms*.08,"Rendered track mix respects track mute");
  m.Tracks[1].MuteAudioR21=false;m.PreviewAudio939.PreviewAudioMode=2;m.PreviewAudio939.PreviewAudio.Clear();
  string silent=Path.Combine(root,"track-preview-empty.mp4");
  HardwareExportR1.Track(m,0,silent,144,ExportEncoderR1.Logiciel,CancellationToken.None,(text,value)=>{},true);
  Check(!Engine.ProbeMedia(silent).Audio,"Video export with an empty preview selection remains silent");
  string audioOnly=Path.Combine(root,"audio-only-mix.wav");
  HardwareExportR1.Track(m,1,audioOnly,144,ExportEncoderR1.Logiciel,CancellationToken.None,(text,value)=>{},false);
  Check(Engine.ProbeMedia(audioOnly).Audio&&Rms(AudioBytes(audioOnly))>previewRms*1.8,"Audio-only track export uses the active mix and automated FX");
  string audioSilent=Path.Combine(root,"audio-only-preview-empty.wav");
  HardwareExportR1.Track(m,1,audioSilent,144,ExportEncoderR1.Logiciel,CancellationToken.None,(text,value)=>{},true);
  Check(Rms(AudioBytes(audioSilent))<.0001,"Audio-only export with an empty preview selection produces decoded silence");
 }
 static string RenderAudio(Montage m,bool preview,string folder){
  var work=Path.Combine(root,folder);Directory.CreateDirectory(work);RenderAudioR24.ConfigureExport(m,preview);
  string path=RenderRangeR3.ReferenceAudio(m,-1,m.Blocks[0].File,work,0,1,CancellationToken.None,false);
  return path;
 }
 static void CompositeAndRemix(string blue,string red,string blueAudio){
  var m=new Montage{Folder=root,WorkspaceR11=Path.Combine(root,"CompositeWorkspace"),Duration=1,LimitVideoR7=true,ReferenceAudio=0};
  var top=VideoTrack("Top blue");top.Audio=new Device{Name="Embedded audio"};top.Fx.Audio.Enabled=true;
  m.Tracks.Add(top);m.Tracks.Add(VideoTrack("Bottom red"));m.Tracks.Add(VideoTrack("TBO context",true));
  m.Blocks.Add(new MediaBlock{Track=0,File=blueAudio,RawFile=blueAudio,RawDuration=1,Video=true,Audio=true,Start=0,Duration=1});
  m.Blocks.Add(new MediaBlock{Track=1,File=red,RawFile=red,RawDuration=1,Video=true,Start=0,Duration=1});
  Check(Composite941.Visible(m,.5).SequenceEqual(new[]{0,1}),"Overlapping source tracks are both included in the composite layer stack");
  string output=Path.Combine(root,"composite.mp4");Composite941.Export(m,output,144,CancellationToken.None,(text,value)=>{},"x264",false);
  byte[] pixel=CalibrationMediaR5.Pipe("-ss 0.5 -i "+Engine.Q(output)+" -frames:v 1 -f rawvideo -pix_fmt rgb24 pipe:1",CancellationToken.None);
  int center=((Engine.ProbeMedia(output).Width/2)+(Engine.ProbeMedia(output).Height/2)*Engine.ProbeMedia(output).Width)*3;
  Check(pixel.Length>center+2&&pixel[center]<70&&pixel[center+1]<70&&pixel[center+2]>180,"Decoded composite places the first active layer above the second");
  double sourceRms=Rms(AudioBytes(blueAudio)),compositeRms=Rms(AudioBytes(output));
  Check(compositeRms>sourceRms*.9&&compositeRms<sourceRms*1.1,"Two visual layers export their shared audio mix only once");
  var remix=new Montage{Folder=root,Duration=1.5,RemixLimitR24=false};
  remix.Tracks.Add(VideoTrack("Original one",true));remix.Tracks.Add(VideoTrack("Original two",true));
  remix.Blocks.Add(new MediaBlock{Track=0,NumberR5=1,File=blue,Video=true,Start=0,Duration=1});
  remix.Blocks.Add(new MediaBlock{Track=1,NumberR5=2,File=red,Video=true,Start=.5,Duration=1});
  Check(!RemixModelR40.Explicit(remix)&&OrderR5.Duration(remix)==1.5&&OrderR5.Sequence(remix).Select(b=>b.NumberR5).SequenceEqual(new[]{1,2}),"Default overlapping blocks remain in the composite timeline");
  RemixModelR40.Sync(remix,new List<RemixItemR40>{
   new RemixItemR40{Parts=new List<RemixPartR40>{new RemixPartR40{Source=2}}},
   new RemixItemR40{Parts=new List<RemixPartR40>{new RemixPartR40{Source=1}}},
   new RemixItemR40{Parts=new List<RemixPartR40>{new RemixPartR40{Source=2}}}
  });
  var sequence=OrderR5.Sequence(remix);
  Check(RemixModelR40.Explicit(remix)&&sequence.Select(b=>b.NumberR5).SequenceEqual(new[]{2,1,2})&&Math.Abs(OrderR5.Duration(remix)-3)<.001,"An explicitly edited remix preserves its order and repeated passages");
 }
 static void CompositeAlternation(string green,string blue,string red){
  var m=new Montage{Folder=root,WorkspaceR11=Path.Combine(root,"AlternationWorkspace"),Duration=1,LimitVideoR7=true};
  m.Tracks.Add(VideoTrack("Green overlay"));m.Tracks.Add(VideoTrack("Blue overlay"));m.Tracks.Add(VideoTrack("Red base"));m.Tracks.Add(VideoTrack("TBO context",true));
  m.Blocks.Add(new MediaBlock{Track=0,File=green,RawFile=green,RawDuration=1,Video=true,Start=.5,Duration=1.0/6});
  m.Blocks.Add(new MediaBlock{Track=1,File=blue,RawFile=blue,RawDuration=1,Video=true,Start=.25,Duration=.5});
  m.Blocks.Add(new MediaBlock{Track=2,File=red,RawFile=red,RawDuration=1,Video=true,Start=0,Duration=1});
  Check(ColorIs(Pixel(red,.875),new byte[]{255,0,0}),"Synthetic red source remains readable near its end");
  string baseProbe=Path.Combine(root,"late-base-probe.mp4");Engine.Export936(Engine.Snapshot936(m),2,baseProbe,CancellationToken.None,null,.75,.25,144);
  Check(ColorIs(Pixel(baseProbe,.125),new byte[]{255,0,0}),"A late single-track segment still contains its source frame");
  var baseOnly=new Montage{Folder=root,WorkspaceR11=Path.Combine(root,"BaseOnlyWorkspace"),Duration=1,LimitVideoR7=true};baseOnly.Tracks.Add(VideoTrack("Red base"));baseOnly.Blocks.Add(new MediaBlock{Track=0,File=red,RawFile=red,RawDuration=1,Video=true,Start=0,Duration=1});
  string baseOnlyOutput=Path.Combine(root,"base-only-composite.mp4");Composite941.Export(baseOnly,baseOnlyOutput,144,CancellationToken.None,(text,value)=>{},"x264",false);
  Check(ColorIs(Pixel(baseOnlyOutput,.875),new byte[]{255,0,0}),"A single-track composite retains its final source frames");
  Check(Composite941.Visible(m,.125).SequenceEqual(new[]{2})&&Composite941.Visible(m,.375).SequenceEqual(new[]{1,2})&&Composite941.Visible(m,.58).SequenceEqual(new[]{0,1,2})&&Composite941.Visible(m,.708).SequenceEqual(new[]{1,2})&&Composite941.Visible(m,.875).SequenceEqual(new[]{2}),"Visible layer planning preserves gaps, partial overlaps and alternating durations");
  string output=Path.Combine(root,"alternating-composite.mp4");Composite941.Export(m,output,144,CancellationToken.None,(text,value)=>{},"x264",false);
  Check(ColorIs(Pixel(output,.125),new byte[]{255,0,0}),"Decoded composite exposes the base before overlays begin");
  Check(ColorIs(Pixel(output,.375),new byte[]{0,0,255}),"Decoded composite displays the first overlapping overlay");
  Check(ColorIs(Pixel(output,.58),new byte[]{0,255,0}),"Decoded composite displays the shorter overlay on top during overlap");
  Check(ColorIs(Pixel(output,.708),new byte[]{0,0,255}),"Decoded composite returns to the remaining overlay after partial overlap");
  var finalPixel=Pixel(output,.875);Check(ColorIs(finalPixel,new byte[]{255,0,0}),"Decoded composite returns to the base after both overlays end (RGB "+string.Join(",",finalPixel)+", duration "+Engine.ProbeMedia(output).Duration.ToString("F3",Engine.Inv)+"s)");
  m.Tracks[1].Muted940=true;string muted=Path.Combine(root,"alternating-muted.mp4");Composite941.Export(m,muted,144,CancellationToken.None,(text,value)=>{},"x264",false);
  var mutedPixel=Pixel(muted,.375);Check(Composite941.Visible(m,.375).SequenceEqual(new[]{2})&&mutedPixel.Length==3&&mutedPixel[0]>180&&mutedPixel[1]<70&&mutedPixel[2]<70,"Muted visual layers are excluded from both planning and decoded output");
 }
 static void CompositeTransparency(string overlay,string red){
  var m=new Montage{Folder=root,WorkspaceR11=Path.Combine(root,"TransparencyWorkspace"),Duration=1,LimitVideoR7=true};
  var graphic=VideoTrack("Transparent animation");graphic.Fx=new TrackFx936{Graphic=true};m.Tracks.Add(graphic);m.Tracks.Add(VideoTrack("Red base"));
  m.Blocks.Add(new MediaBlock{Track=0,File=overlay,RawFile=overlay,RawDuration=1,Video=true,Start=0,Duration=1});
  m.Blocks.Add(new MediaBlock{Track=1,File=red,RawFile=red,RawDuration=1,Video=true,Start=0,Duration=1});
  Check(Engine.ProbeMedia(overlay).Video&&Engine.ProbeMedia(overlay).Width==160,"Synthetic transparent animation source is a real decoded video");
  byte[] rgbaSolid=RgbaAt(overlay,.5,.25,.5),rgbaClear=RgbaAt(overlay,.5,.75,.5);
  Check(rgbaSolid.Length==4&&rgbaSolid[2]>150&&rgbaSolid[3]>240&&rgbaClear.Length==4&&rgbaClear[3]<15,"Synthetic animation contains both opaque and transparent pixels");
  string output=Path.Combine(root,"transparent-composite.mp4");Composite941.Export(m,output,144,CancellationToken.None,(text,value)=>{},"x264",false);
  byte[] opaqueSide=PixelAt(output,.5,.25,.5),transparentSide=PixelAt(output,.5,.75,.5);
  Check(opaqueSide.Length==3&&opaqueSide[2]>150&&opaqueSide[0]<90&&transparentSide.Length==3&&transparentSide[0]>150&&transparentSide[1]<90&&transparentSide[2]<90,"Decoded composite shows the transparent overlay and the underlying source simultaneously (left "+string.Join(",",opaqueSide)+"; right "+string.Join(",",transparentSide)+")");
 }
 static CompositionSettingsR21 CompositionSettings(double x){
  var settings=new CompositionSettingsR21();var source=new GraphNode15{Kind=GraphKind15.Video,Name="Editable source",MediaTrack="synthetic-source"};
  source.ControlsR12.Add(new SourceBindingR12{Parameter="Position X",LocalR67=true,PointsR06=new List<AudioAutomationPointR06>{new AudioAutomationPointR06{Time=.25,Value=x}}});
  settings.Steps[0].Sources.Add(source);return settings;
 }
 static TrackFx936 ModuleGraph(string name,bool withTool=false,double curve=31){
  var fx=new TrackFx936{Graphic=true,Graph15=GraphRules15.Empty()};
  var trigger=new GraphNode15{Kind=GraphKind15.Trigger,Name=name};
  var composition=StudioModelR49.Module(CompositionSettings(curve));
  composition.Name=name+" composition";
  fx.Graph15.Nodes.Add(trigger);fx.Graph15.Nodes.Add(composition);
  GraphRules15.Connect(fx,trigger.Id,composition.Id,GraphPort15.Trigger);
  string previous=composition.Id;
  if(withTool){var tool=new GraphNode15{Kind=GraphKind15.AttentionR78,Name=name+" tool"};fx.Graph15.Nodes.Add(tool);GraphRules15.Connect(fx,trigger.Id,tool.Id,GraphPort15.Trigger);GraphRules15.Connect(fx,previous,tool.Id,GraphPort15.Video);previous=tool.Id;}
  GraphRules15.Connect(fx,previous,fx.Graph15.Nodes.First(n=>n.Kind==GraphKind15.Output).Id,GraphPort15.Video);
  return fx;
 }
 static void MidiModuleInsertion(){
  var unrelated=ModuleGraph("Unrelated master",false,20);var montageFx=ModuleGraph("Existing composition",false,42);
  var model=new Montage{Folder=root,Duration=2,StudioModuleR49=null};
  model.Tracks.Add(new Track{ShortName="Unrelated",Video=new Device{Name="Unrelated",Video=true},Fx=unrelated});
  model.Tracks.Add(new Track{ShortName="Montage",Video=new Device{Name="Montage",Video=true},MontageTbo15=true,Fx=montageFx});
  var unrelatedBlock=new MediaBlock{Track=0,Video=true,Start=0,Duration=2,Fx939=unrelated};
  var targetBlock=new MediaBlock{Track=1,Video=true,Start=0,Duration=2,Fx939=montageFx};
  model.Blocks.Add(unrelatedBlock);model.Blocks.Add(targetBlock);
  var data=new Montage{Duration=2,ToolExportR78=ModuleGraph("Exported MIDI module",true,80)};
  ToolExportR78.InsertModules(model,data,0);
  Check(model.Tracks.Count==2&&model.Blocks.Count==2,"MIDI module insertion adds no track or block");
  Check(object.ReferenceEquals(unrelatedBlock.Fx939,unrelated)&&object.ReferenceEquals(model.Tracks[0].Fx,unrelated),"A null composition identifier does not merge MIDI modules into unrelated blocks");
  var insertedComposition=targetBlock.Fx939.Graph15.Nodes.Single(n=>n.CompositionR21!=null);
  var insertedSource=insertedComposition.CompositionR21.AllSourcesR24().Single();
  Check(targetBlock.Fx939!=montageFx&&targetBlock.Fx939.Graph15.Nodes.Any(n=>n.Name=="Exported MIDI module tool"),"Exported MIDI tool modules merge into the existing Montage graph");
  Check(insertedSource.ControlsR12.Single().PointsR06.Single().Value==42,"MIDI insertion preserves the existing Composition source automation curve");
 }
 static void TrackContentAndUndo(){
  var empty=new Track{ShortName="Empty",Audio=new Device{Name="Empty audio"}};
  var retained=VideoTrack("Retained");retained.Audio=new Device{Name="Retained audio"};
  var graph=ModuleGraph("Audio binding");var audioNode=new GraphNode15{Kind=GraphKind15.Audio,Name="Retained audio source",MediaTrack=retained.SourceKey15};graph.Graph15.Nodes.Add(audioNode);
  var m=new Montage{Folder=root,Duration=1,ReferenceAudio=1,PreviewAudio939=new TrackFx936{PreviewAudio=new List<AudioChoiceR3>{new AudioChoiceR3{Track=0},new AudioChoiceR3{Track=1}}}};
  m.Tracks.Add(empty);m.Tracks.Add(retained);m.Blocks.Add(new MediaBlock{Track=1,File="retained.mp4",Video=true,Audio=true,Start=0,Duration=1,Fx939=graph});
  var panel=(MontagePanel)FormatterServices.GetUninitializedObject(typeof(MontagePanel));
  typeof(MontagePanel).GetField("<Current>k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(panel,m);
  Check(!(bool)Call(panel,"TrackHasContentA01",0)&&(bool)Call(panel,"TrackHasContentA01",1),"An actually empty track is deletable while a media/graph-backed track is protected");
  var undo=new TrackUndoA01(m);
  m.Blocks.RemoveAll(b=>b.Track==0);m.Tracks.RemoveAt(0);foreach(var block in m.Blocks)if(block.Track>0)block.Track--;m.ReferenceAudio=0;m.PreviewAudio939.PreviewAudio.RemoveAll(a=>a.Track==0);foreach(var choice in m.PreviewAudio939.PreviewAudio)if(choice.Track>0)choice.Track--;
  undo.Restore(m);
  Check(m.Tracks.Count==2&&object.ReferenceEquals(m.Tracks[0],empty)&&object.ReferenceEquals(m.Tracks[1],retained)&&m.Blocks.Single().Track==1&&m.ReferenceAudio==1,"Undo restores the original track order and block/reference indices");
  Check(m.PreviewAudio939.PreviewAudio.Select(a=>a.Track).SequenceEqual(new[]{0,1})&&graph.Graph15.Nodes.Single(n=>n.Kind==GraphKind15.Audio).MediaTrack==retained.SourceKey15,"Undo restores preview audio and graph source bindings after deletion remapping");
 }
 static void Version(){
  string path=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","Windows","Snkoz-Beta-V02R08.exe"));
  var info=System.Diagnostics.FileVersionInfo.GetVersionInfo(path);
  Check(info.FileVersion=="2.8.0.0"&&info.ProductVersion=="Beta V02R08","Application metadata identifies Beta V02R08");
  var assembly=Assembly.LoadFile(path);var ctor=assembly.GetType("UrbanKaoz.DisplayRecorder.MainForm").GetConstructor(Type.EmptyTypes);var il=ctor.GetMethodBody().GetILAsByteArray();bool title=false;
  for(int i=0;i+4<il.Length;i++)if(il[i]==0x72&&il[i+4]==0x70)try{if(ctor.Module.ResolveString(BitConverter.ToInt32(il,i+1))=="Snkoz — Beta V02R08")title=true;}catch(ArgumentException){}
  Check(title,"Production window title identifies Beta V02R08");
 }
 static void MidiInputRelay(){
  var route=new ControllerRouteR49{Device="Synthetic MPK49",Enabled=true,LanesR51=new List<ControllerLaneR51>{new ControllerLaneR51{Destination=17,Enabled=true,Channel=1,Kind="CC",CC=74}}};
  var preferences=new Preferences936{ControllerR49=route};preferences.Save();
  using(var panel=new CapturePanel(()=>false,()=>{},s=>{})){
   var actual=(ControllerRouteR49)typeof(CapturePanel).GetField("controllerRouteR49",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(panel);
   actual.Enabled=true;actual.Device="Synthetic MPK49";actual.LanesR51=route.LanesR51;
   typeof(CapturePanel).GetField("recording",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(panel,true);
   var events=(List<Cc936>)typeof(CapturePanel).GetField("cc936",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(panel);
   MidiInputLeaseR85.Acquire(actual.Device);
   try{
    MidiInputRelayR85.PublishControl("Synthetic MPK49",1,74,90,12.5);
    MidiInputRelayR85.PublishControl("Different device",1,74,100,12.6);
    Check(events.Count==1&&events[0].Track940==17&&events[0].Channel==0&&events[0].Number==74&&events[0].Value==90&&Math.Abs(events[0].Time-12.5)<1e-8,"Composition MIDI relay feeds the matching controller route without duplicating other devices");
   }finally{MidiInputLeaseR85.Release(actual.Device);}
   Check(!MidiInputLeaseR85.IsLeased(actual.Device),"Closing a composition MIDI lease releases the shared input");
  }
 }
 [STAThread]static int Main(){
  root=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","Validation","TestsR08-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff")));
  Directory.CreateDirectory(root);Preferences936.FilePath=Path.Combine(root,"preferences.json");LogR9.PathName=Path.Combine(root,"errors.log");Application.EnableVisualStyles();
  try{
   var prefs=new Preferences936{DefaultTakeFolder=root};prefs.Save();
   string tone440=Tone("tone440.wav",440),tone880=Tone("tone880.wav",880),blue=ColorVideo("blue.mp4","blue"),red=ColorVideo("red.mp4","red"),green=ColorVideo("green.mp4","lime");
   string videoAudio=VideoTone("blue-with-audio.mp4","blue",440),transparent=AlphaOverlay("blue-alpha.mov");
   AudioExportModes(tone440,tone880);TrackExportModes(videoAudio,tone880);CompositeAndRemix(blue,red,videoAudio);CompositeAlternation(green,blue,red);CompositeTransparency(transparent,red);MidiModuleInsertion();TrackContentAndUndo();MidiInputRelay();Version();
   Console.WriteLine("TOTAL R08 "+checks+" PASS");return 0;
  }catch(Exception ex){Console.WriteLine(ex);LogR9.Write(ex.ToString());return 1;}
 }
}
