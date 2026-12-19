using System;using System.IO;using System.Linq;using System.Text;using System.Collections.Generic;
namespace Synkoz {
 internal static class ToolExportR78 {
  internal static Montage Build(Montage model,CompositionSettingsR21 composition,double begin,double end){var data=AutomationRangeR63.Slice(model,begin,end);var settings=UiR2.Copy(composition);settings.CutStart(begin);var tools=settings.AttentionR66;double length=end-begin;var used=new HashSet<int>(data.CC.Select(c=>c.Track940>=17?c.Track940:c.Channel+1));var channels=Enumerable.Range(1,32).Reverse().Where(c=>!used.Contains(c)).ToArray();var banks=new Dictionary<int,AttentionBankR78>();var slots=new Dictionary<string,int>();var free=new SortedSet<int>();for(int i=0;i<channels.Length*128;i++)free.Add(i);var raw=data.ToolMidiR78;int seq=0;var serializer=new System.Web.Script.Serialization.JavaScriptSerializer{MaxJsonLength=int.MaxValue};var presetMaps=new Dictionary<int,Dictionary<string,int>>();var sharedPresets=new List<AttentionToolR66>();var sharedMap=new Dictionary<string,int>();
   Action<double,int,string,int,int> emit=(time,ch,kind,a,b)=>raw.Add(new GraphEvent15{Time=time,End=time,Channel=ch<=16?ch-1:0,Track=ch>16?ch:-1,Kind=kind,CC=kind=="CC"?a:-1,Note=kind=="NoteOn"||kind=="NoteOff"?a:-1,Value=kind=="Program"?a:b,Velocity=b,SequenceR78=seq,Identity="tool/"+(seq++)});
   var active=new Dictionary<string,AttentionToolR66>();foreach(var e in tools.Events.Where(e=>e.Time>=0&&e.Time<length).OrderBy(e=>e.Time)){string id=e.InstanceR67??"slot:"+e.Slot;int slot;if(!e.Active){if(slots.TryGetValue(id,out slot)){emit(e.Time,channels[slot/128],"NoteOff",slot%128,0);free.Add(slot);slots.Remove(id);active.Remove(id);}continue;}bool fresh=!slots.TryGetValue(id,out slot);if(fresh){if(free.Count==0)throw new Exception("Pas assez de canaux MIDI libres pour les occurrences simultanées. Libère des canaux globaux.");slot=free.Min;free.Remove(slot);slots[id]=slot;}
    int ch=channels[slot/128],note=slot%128;AttentionBankR78 bank;if(!banks.TryGetValue(ch,out bank)){banks[ch]=bank=new AttentionBankR78{Channel=ch,Protocol=true,Gate=true};bank.Presets=sharedPresets;presetMaps[ch]=sharedMap;}AttentionToolR66 tool;if(e.Tool!=null)tool=UiR2.Copy(e.Tool);else if(!active.TryGetValue(id,out tool))tool=UiR2.Copy(tools.AllToolsR67().First(t=>t.Slot==e.Slot));else tool=UiR2.Copy(tool);active[id]=tool;tool.StartAgeR78=e.Age;
    
    string key=serializer.Serialize(tool);int program;if(!presetMaps[ch].TryGetValue(key,out program)){program=bank.Presets.Count;if(program>=16384)throw new Exception("Trop de variantes de presets pour une banque MIDI.");presetMaps[ch][key]=program;bank.Presets.Add(tool);}emit(e.Time,ch,"CC",119,note);int x=(int)Math.Round(Math.Max(0,Math.Min(100,e.X))*16383/100),y=(int)Math.Round(Math.Max(0,Math.Min(100,e.Y))*16383/100);emit(e.Time,ch,"CC",20,x/128);emit(e.Time,ch,"CC",52,x%128);emit(e.Time,ch,"CC",21,y/128);emit(e.Time,ch,"CC",53,y%128);if(fresh||e.Tool!=null){if(!fresh)emit(e.Time,ch,"NoteOff",note,0);emit(e.Time,ch,"CC",0,program/16384);emit(e.Time,ch,"CC",32,(program/128)%128);emit(e.Time,ch,"Program",program%128,0);emit(e.Time,ch,"NoteOn",note,100);}else emit(e.Time,ch,"CC",117,1);
   }foreach(var slot in slots.Values)emit(length,channels[slot/128],"NoteOff",slot%128,0);
   bool hasTake=composition.LiveInputR77!=null&&model.Tracks.Any(t=>t.SourceKey15==composition.LiveInputR77.TrackKey&&model.Blocks.Any(b=>b.Track==model.Tracks.IndexOf(t)&&b.Video));bool hasDetached=composition.AllSourcesR24().Any(n=>!string.IsNullOrEmpty(n.DetachedModuleR12));settings.LayoutCallsR93.RemoveAll(c=>c.Time>=length);if(settings.LayoutCallsR93.Count>0||settings.AllSourcesR24().Any(n=>n.ControlsR12.Any(b=>b.Add25||b.Parameter.StartsWith("Pad25 ")))||banks.Count>0||hasTake||hasDetached){var sourceBlock=model.Blocks.FirstOrDefault(b=>b.Fx939!=null&&b.Fx939.Graph15!=null&&b.Fx939.Graph15.Nodes.Any(n=>n.CompositionR21!=null&&(string.IsNullOrEmpty(model.StudioModuleR49)||n.Id==model.StudioModuleR49)));var fx=sourceBlock==null?new TrackFx936{Graphic=true,Graph15=GraphRules15.Empty()}:UiR2.Copy(sourceBlock.Fx939);if(fx.Graph15==null)fx.Graph15=GraphRules15.Empty();var compositionNode=fx.Graph15.Nodes.FirstOrDefault(n=>n.CompositionR21!=null);if(compositionNode==null){compositionNode=StudioModelR49.Module(settings);compositionNode.Name="Composition — sources éditables";compositionNode.X=250;compositionNode.Y=120;fx.Graph15.Nodes.Add(compositionNode);}else{compositionNode.CompositionR21=UiR2.Copy(settings);compositionNode.Name="Composition — sources éditables";}CompositionDetachR12.Synchronize(fx,compositionNode.CompositionR21);compositionNode.CompositionR21.AttentionR66.Events.Clear();var trigger=fx.Graph15.Nodes.FirstOrDefault(n=>n.Kind==GraphKind15.Trigger);if(trigger==null){trigger=new GraphNode15{Kind=GraphKind15.Trigger,Name="Automations et outils MIDI",X=20,Y=20};fx.Graph15.Nodes.Add(trigger);}if(!fx.Graph15.Wires.Any(w=>w.From==trigger.Id&&w.To==compositionNode.Id&&w.Port==GraphPort15.Trigger))GraphRules15.Connect(fx,trigger.Id,compositionNode.Id,GraphPort15.Trigger);var output=fx.Graph15.Nodes.First(n=>n.Kind==GraphKind15.Output);string previous=compositionNode.Id;if(banks.Count>0){fx.Graph15.Wires.RemoveAll(w=>w.From==compositionNode.Id&&w.To==output.Id&&w.Port==GraphPort15.Video);var combined=UiR2.Copy(banks.First().Value);combined.Channel=0;combined.ChannelsR78=banks.Keys.ToList();var node=new GraphNode15{Kind=GraphKind15.AttentionR78,Name="Outils MIDI — occurrences",AttentionBankR78=combined,X=450,Y=120};fx.Graph15.Nodes.Add(node);GraphRules15.Connect(fx,trigger.Id,node.Id,GraphPort15.Trigger);GraphRules15.Connect(fx,previous,node.Id,GraphPort15.Video);previous=node.Id;}if(!fx.Graph15.Wires.Any(w=>w.From==previous&&w.To==output.Id&&w.Port==GraphPort15.Video))GraphRules15.Connect(fx,previous,output.Id,GraphPort15.Video);GroupsR78.Create(fx,fx.Graph15.Nodes.Where(n=>n.Kind!=GraphKind15.Output).Select(n=>n.Id),"Composition MIDI");data.ToolExportR78=fx;}return data;
  }
  static void MergeModules(TrackFx936 target,TrackFx936 source,string targetComposition){
   if(target.Graph15==null)target.Graph15=GraphRules15.Empty();
   var sourceOutput=source.Graph15.Nodes.Single(n=>n.Kind==GraphKind15.Output);
   var targetOutput=target.Graph15.Nodes.Single(n=>n.Kind==GraphKind15.Output);
   var composition=source.Graph15.Nodes.FirstOrDefault(n=>n.CompositionR21!=null);
   var copies=new List<GraphNode15>();var ids=new Dictionary<string,string>();var copiedEffects=new List<Effect936>();
   foreach(var node in source.Graph15.Nodes.Where(n=>n.Kind!=GraphKind15.Output)){
    if(composition!=null&&node.Id==composition.Id&&!string.IsNullOrEmpty(targetComposition)){ids[node.Id]=targetComposition;continue;}
    var copy=UiR2.Copy(node);copy.Id=Guid.NewGuid().ToString("N");ids[node.Id]=copy.Id;copies.Add(copy);
    if(!string.IsNullOrEmpty(copy.EffectId)){var original=source.Effects.FirstOrDefault(e=>e.IdR8==copy.EffectId);if(original!=null){var effect=UiR2.Copy(original);effect.IdR8=Guid.NewGuid().ToString("N");copy.EffectId=effect.IdR8;copiedEffects.Add(effect);}}
   }
   foreach(var copy in copies)if(copy.CompositionR21!=null)foreach(var item in copy.CompositionR21.Steps.SelectMany(s=>s.Sources.Concat(s.TransitionFromR24??Enumerable.Empty<GraphNode15>()))){string mapped;if(!string.IsNullOrEmpty(item.DetachedModuleR12)&&ids.TryGetValue(item.DetachedModuleR12,out mapped))item.DetachedModuleR12=mapped;}
   if(composition!=null&&composition.CompositionR21!=null&&!string.IsNullOrEmpty(targetComposition)&&composition.CompositionR21.AllSourcesR24().Any(n=>!string.IsNullOrEmpty(n.DetachedModuleR12))){var targetCompositionNode=target.Graph15.Nodes.FirstOrDefault(n=>n.Id==targetComposition);if(targetCompositionNode!=null){var mergedSettings=UiR2.Copy(composition.CompositionR21);foreach(var item in mergedSettings.Steps.SelectMany(s=>s.Sources.Concat(s.TransitionFromR24??Enumerable.Empty<GraphNode15>()))){string mapped;if(!string.IsNullOrEmpty(item.DetachedModuleR12)&&ids.TryGetValue(item.DetachedModuleR12,out mapped))item.DetachedModuleR12=mapped;}targetCompositionNode.CompositionR21=mergedSettings;}}
   GroupsR78.Remap(copies);target.Effects.AddRange(copiedEffects);target.Graph15.Nodes.AddRange(copies);
   foreach(var wire in source.Graph15.Wires){
    string from,to;
    if(wire.From==sourceOutput.Id)from=targetOutput.Id;
    else if(!ids.TryGetValue(wire.From,out from))continue;
    if(wire.To==sourceOutput.Id)to=targetOutput.Id;
    else if(!ids.TryGetValue(wire.To,out to))continue;
    if(!target.Graph15.Wires.Any(w=>w.From==from&&w.To==to&&w.Port==wire.Port))GraphRules15.Connect(target,from,to,wire.Port);
   }
   GraphRules15.Validate(target);
  }
  internal static void InsertModules(Montage model,Montage data,double origin){
   if(data.ToolExportR78==null)return;
   var source=UiR2.Copy(data.ToolExportR78);
   var midiTrack=model.Tracks.LastOrDefault(t=>t.MidiDataR8==data);
   if(midiTrack!=null)foreach(var trigger in source.Graph15.Nodes.Where(n=>n.Kind==GraphKind15.Trigger))trigger.MidiTrackR52=midiTrack.SourceKey15;
   double end=origin+data.Duration;
   int montageTrack=MontageTbo15.EnsureMontage(model);
   if(montageTrack<0)throw new InvalidOperationException("Aucune piste Montage disponible pour intégrer les modules MIDI.");
   var targets=model.Blocks.Where(b=>b.Track==montageTrack&&b.Video&&b.Start<end&&b.Start+b.Duration>origin).ToArray();
   if(targets.Length==0){
    var block=new MediaBlock{Track=montageTrack,Start=origin,Duration=Math.Max(.001,data.Duration),Video=true,TransparentR7=true};
    model.Blocks.Add(block);targets=new[]{block};
   }
   if(targets.Length==0)throw new InvalidOperationException("Aucun bloc Montage ne couvre la plage de l’export MIDI.");
   var merged=new Dictionary<TrackFx936,TrackFx936>();
   foreach(var block in targets){
    var current=block.Fx939??model.Tracks[block.Track].Fx;
    if(current==null)current=new TrackFx936{Graphic=true,Graph15=GraphRules15.Empty()};
    TrackFx936 target;
    if(!merged.TryGetValue(current,out target)){
     target=UiR2.Copy(current);
     var compositionNode=target.Graph15==null?null:target.Graph15.Nodes.FirstOrDefault(n=>n.CompositionR21!=null);
     if(compositionNode!=null){var exported25=source.Graph15.Nodes.FirstOrDefault(x=>x.CompositionR21!=null);if(exported25!=null&&(exported25.CompositionR21.LayoutCallsR93.Count>0||exported25.CompositionR21.AllSourcesR24().Any(n=>n.ControlsR12.Any(b=>b.Add25||b.Parameter.StartsWith("Pad25 ")))))compositionNode.CompositionR21=UiR2.Copy(exported25.CompositionR21);}MergeModules(target,source,compositionNode==null?null:compositionNode.Id);
     merged[current]=target;
    }
    block.Fx939=target;
    if(object.ReferenceEquals(model.Tracks[block.Track].Fx,current))model.Tracks[block.Track].Fx=target;
   }
   OrderR5.Ensure(model);
  }
  internal static void SavePreset(Montage model,Montage data,string midiPath){if(data.ToolExportR78!=null)Store934.Save(Path.ChangeExtension(midiPath,".uktbo"),PresetsR6.Pack(model,data.ToolExportR78,data.ToolExportR78.Graph15.Nodes.Select(n=>n.Id)));}
  static void BE(Stream s,int value,int count){for(int i=count-1;i>=0;i--)s.WriteByte((byte)(value>>(8*i)));}static void Var(Stream s,int v){uint n=(uint)Math.Max(0,v),b=n&127;while((n>>=7)>0)b=(b<<8)|((n&127)|128);while(true){s.WriteByte((byte)b);if((b&128)==0)break;b>>=8;}}
  internal static byte[] Midi(Montage data){var plain=CompositionExportR62.Midi(data);bool protocol=data.ToolMidiR78.Count>0;var source=protocol?data.ToolMidiR78:ToolMidiStateR78.Ordinary(data);if(source.Count==0)return plain;var tracks=new List<byte[]>();foreach(var group in source.GroupBy(MidiChannelR9.Number)){using(var stream=new MemoryStream()){byte[] name=Encoding.UTF8.GetBytes(protocol?"Snkoz outils R78 "+group.Key:group.Key>16?"Snkoz V"+group.Key:"Snkoz canal "+group.Key);stream.Write(new byte[]{0,255,3},0,3);Var(stream,name.Length);stream.Write(name,0,name.Length);int last=0;foreach(var e in group.OrderBy(x=>x.Time).ThenBy(x=>x.SequenceR78)){int tick=Math.Max(last,(int)Math.Round(e.Time*1000));Var(stream,tick-last);last=tick;int kind=e.Kind=="CC"?176:e.Kind=="Program"?192:e.Kind=="NoteOn"?144:128;stream.WriteByte((byte)(kind|((group.Key-1)%16)));stream.WriteByte((byte)(e.Kind=="CC"?e.CC:e.Kind=="Program"?(int)e.Value:e.Note));if(kind!=192)stream.WriteByte((byte)(kind==176?(int)e.Value:kind==144?Math.Max(1,e.Velocity):0));}Var(stream,Math.Max(0,(int)Math.Round(data.Duration*1000)-last));stream.Write(new byte[]{255,47,0},0,3);tracks.Add(stream.ToArray());}}using(var output=new MemoryStream()){int count=(plain[10]<<8|plain[11])+tracks.Count;plain[10]=(byte)(count>>8);plain[11]=(byte)count;output.Write(plain,0,plain.Length);foreach(var t in tracks){output.Write(Encoding.ASCII.GetBytes("MTrk"),0,4);BE(output,t.Length,4);output.Write(t,0,t.Length);}return output.ToArray();}}
 }
}
