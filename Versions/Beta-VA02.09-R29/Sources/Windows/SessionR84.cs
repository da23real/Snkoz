using System;using System.Linq;using System.Drawing;using System.Drawing.Imaging;using System.Collections.Generic;using System.Windows.Forms;
namespace Synkoz {
 internal static class LampRenderR84 {
  sealed class Light {internal double X,Y,R2,Brightness,Dark;}
  internal static unsafe void Apply(Bitmap image,CompositionSettingsR21 settings,List<AttentionEventR66> active,double at,Func<GraphNode15,GraphNode15> evaluate){
   var lamps=new List<Light>();foreach(var e in active){var t=e.Tool;if(t==null||t.Kind!="Lampe")continue;var p=AttentionRendererR66.Point(t,e.X,e.Y,settings,at,evaluate);if(float.IsNaN(p.X))continue;double r=t.Size*image.Width/200;lamps.Add(new Light{X=p.X*image.Width/100,Y=p.Y*image.Height/100,R2=r*r,Brightness=(t.TargetLightR84??0)/100,Dark=t.Strength/100});}if(lamps.Count==0)return;
   double dark=lamps.Max(l=>l.Dark);if(dark==0&&lamps.All(l=>l.Brightness==0))return;
   var bits=image.LockBits(new Rectangle(0,0,image.Width,image.Height),ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);
   try{for(int y=0;y<image.Height;y++){byte* row=(byte*)bits.Scan0+y*bits.Stride;for(int x=0;x<image.Width;x++){bool inside=false;double light=0;foreach(var lamp in lamps){double dx=x+.5-lamp.X,dy=y+.5-lamp.Y;if(dx*dx+dy*dy<=lamp.R2){inside=true;light=Math.Max(light,lamp.Brightness);}}if(row[x*4+3]==0)continue;for(int c=0;c<3;c++){double value=row[x*4+c];row[x*4+c]=(byte)Math.Max(0,Math.Min(255,Math.Round(inside?value+(255-value)*light:value*(1-dark))));}}}}finally{image.UnlockBits(bits);}
  }
 }
 internal sealed partial class CompositionLiveR60 {
  readonly CheckBox rehearsalR84=new CheckBox{Text="Répétition",AutoSize=true};readonly Dictionary<string,GraphEvent15> rehearsalValuesR84=new Dictionary<string,GraphEvent15>();readonly ContextMenuStrip eraseMenuR84=new Synkoz.ContextMenuR15();bool switchRehearsalR84;
  void SetupSessionR84(){rehearsalR84.Checked=!PlaybackOnlyR86;rehearsalR84.Margin=new Padding(4,8,3,0);Synkoz.Language945.TipR15(tipsR82,rehearsalR84,"Essayer les faders sans enregistrer. Les paramètres touchés remplacent temporairement leurs automations ; quitter Répétition rétablit la lecture enregistrée.");
   bool previous=false;rehearsalR84.CheckedChanged+=delegate{if(switchRehearsalR84)return;if(!CanConfigureR82()){switchRehearsalR84=true;rehearsalR84.Checked=previous;switchRehearsalR84=false;return;}previous=rehearsalR84.Checked;rehearsalValuesR84.Clear();pendingEvents.Clear();filters.Clear();modeR67=0;recR67.Enabled=!previous;Disconnect();events=StudioModelR49.Events(eventsModel);lastDraw=-1;TransportR67();};
   eraseMenuR84.Items.Add("CC des sources armées",null,(s,e)=>ClearSourcesR84(false));eraseMenuR84.Items.Add("Tous les CC de la composition",null,(s,e)=>ClearSourcesR84(true));eraseMenuR84.Items.Add(new ToolStripSeparator());eraseMenuR84.Items.Add("Tous les gestes d’outils / repères / texte",null,(s,e)=>ClearToolsR84());
  }
  void ShowEraseR84(){if(CanConfigureR82())eraseMenuR84.Show(Cursor.Position);}
  void ApplyRehearsalR84(CompositionSettingsR21 copy){if(!rehearsalR84.Checked)return;foreach(var b in copy.AllSourcesR24().SelectMany(n=>n.ControlsR12)){if(b.Input==null)continue;var value=rehearsalValuesR84.Values.Where(e=>b.Input.Matches(e)).OrderBy(e=>e.Time).LastOrDefault();if(value==null)continue;var temporary=value.Copy();temporary.Time=0;temporary.End=.001;if(b.Rate27&&b.Parameter.StartsWith("Pad25 ")){b.LocalR67=false;continue;}b.LocalR67=true;b.PointsR06=null;b.TakeR67=new List<GraphEvent15>{temporary};b.CachedTakeR67=null;}}
  void ClearSourcesR84(bool all){if(!CanConfigureR82())return;if(!all){var clear=new AutomationPassR67(model,composition,events,begin,true);clear.Advance(begin,end);}else{LayoutsR91.ClearCalls(composition);
    var targets=composition.AllSourcesR24().SelectMany(n=>n.ControlsR12).Where(b=>b.Input!=null&&b.Input.Kind=="CC").Distinct().ToArray();var prior=targets.Select(b=>Tuple.Create(b,b.LocalR67,b.TakeR67)).ToArray();if(prior.Length==0){ShowNoticeR82("Aucun CC affecté aux sources de composition.");return;}
    owner.AutomationHistoryR62.Remember(()=>{foreach(var p in prior){p.Item1.LocalR67=p.Item2;p.Item1.TakeR67=p.Item3;p.Item1.CachedTakeR67=null;}});foreach(var b in targets){b.LocalR67=true;b.TakeR67=new List<GraphEvent15>();b.CachedTakeR67=null;}
   }rehearsalValuesR84.Clear();ReloadR62();ShowNoticeR82(all?"CC de composition effacés — assignations et MIDI d’origine conservés.":"CC des sources armées effacés — gestes d’outils conservés.");}
  void ClearToolsR84(){if(!CanConfigureR82())return;attentionR66.ReleaseAll();var old=composition.AttentionR66.Events;var ids=new HashSet<string>(composition.AttentionR66.AllToolsR67().Select(t=>t.IdR67));var points=owner.MarkerTakeR67.Where(e=>ids.Contains(e.Id)).ToArray();owner.AutomationHistoryR62.Remember(()=>{composition.AttentionR66.Events=old;composition.AttentionR66.compiledR78=null;owner.MarkerTakeR67.AddRange(points);});composition.AttentionR66.Events=new List<AttentionEventR66>();composition.AttentionR66.compiledR78=null;owner.MarkerTakeR67.RemoveAll(e=>ids.Contains(e.Id));ReloadR62();ShowNoticeR82("Gestes effacés — outils, assignations et coupures conservés.");}
 }
}
