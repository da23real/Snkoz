using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace Synkoz {
 public sealed partial class Montage {internal long GlobalRevision28;}
 public sealed partial class CompositionSettingsR21 {public int GlobalModeR28=1;}
 internal sealed class GlobalTakeR28 {
  readonly Dictionary<int,List<AudioAutomationPointR06>> batch=new Dictionary<int,List<AudioAutomationPointR06>>();
  readonly Dictionary<int,List<AudioAutomationPointR06>> before=new Dictionary<int,List<AudioAutomationPointR06>>();
  readonly Montage owner;
  bool registered;
  internal GlobalTakeR28(Montage m){owner=m;}
  internal static bool Accept(int mode,bool declared,int ch,int cc,int value){
   return (mode==2||mode==1&&declared)&&ch>=1&&ch<=32&&cc>=0&&cc<128&&value>=0&&value<=127;
  }
  internal void Add(int ch,int cc,int value,double time){
   int id=ch*128+cc;List<AudioAutomationPointR06> points;
   if(!batch.TryGetValue(id,out points))batch[id]=points=new List<AudioAutomationPointR06>();
   points.Add(new AudioAutomationPointR06{Time=time,Value=value});
  }
  void Undo(){
   owner.GlobalRevision28++;var list=GlobalCcCurveStoreR07.All(owner);
   foreach(var kv in before){
    int ch=kv.Key/128,cc=kv.Key%128;
    list.RemoveAll(g=>g.Channel==ch&&g.CC==cc);
    if(kv.Value!=null)list.Add(new GlobalCcCurveR07{Channel=ch,CC=cc,Points=kv.Value});
   }
  }
  internal bool Commit(){
   if(batch.Count==0)return false;
   var prior=StudioModelR49.Events(owner.Blocks.Count==0?owner:MidiProjection942.Build(owner));
   foreach(var kv in batch){
    int ch=kv.Key/128,cc=kv.Key%128;
    var existing=GlobalCcCurveStoreR07.Find(owner,ch,cc);
    if(!before.ContainsKey(kv.Key))before[kv.Key]=existing==null?null:existing.Points;
    var baseline=existing!=null?existing.Points:prior.Where(e=>e.Kind=="CC"&&e.CC==cc&&MidiChannelR9.Number(e)==ch&&e.Value>=0&&!e.StateOnly)
     .Select(e=>new AudioAutomationPointR06{Time=e.Time,Value=Math.Round(TboSignal15.Normalize(e)*127)}).ToList();
    double from=kv.Value.Min(p=>p.Time),until=kv.Value.Max(p=>p.Time);
    var merged=baseline.Where(p=>p.Time<from||p.Time>until).Concat(kv.Value).GroupBy(p=>p.Time).Select(g=>g.Last());
    if(!registered){owner.AutomationHistoryR62.Remember(Undo);registered=true;}
    GlobalCcCurveStoreR07.Set(owner,ch,cc,merged);
   }
   batch.Clear();return true;
  }
 }
 internal sealed partial class CompositionLiveR60 {
  GlobalTakeR28 global28;
  readonly ComboBox mode28=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=170,AccessibleName="CC à enregistrer",DropDownWidth=230};
  void SetupGlobal28(){
   mode28.Items.AddRange(new[]{"CC attribués seuls","CC déclarés","Tous les CC reçus"});
   mode28.SelectedIndex=composition.GlobalModeR28>=0&&composition.GlobalModeR28<=2?composition.GlobalModeR28:1;
   mode28.SelectedIndexChanged+=delegate{if(mode28.SelectedIndex<0)return;composition.GlobalModeR28=mode28.SelectedIndex;if(changed!=null)changed();};
   toolbarR82.Controls.Add(mode28);
   tipsR82.SetToolTip(mode28,"Les CC déclarés ou tous les CC reçus créent des courbes globales indépendantes pendant REC. Les assignations locales restent actives.");
  }
 }
}
