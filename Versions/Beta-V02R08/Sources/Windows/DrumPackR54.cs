using System;using System.IO;using System.Linq;using System.Drawing;using System.Collections.Generic;
namespace Synkoz {
 public sealed class DrumPackR54 {
  public string Idle="",Hits="",Kit="",KitHits="",Tag="",Camera="camera_face";
  public static void Select(DrumSettingsR52 s,string path,bool whole){string folder=Path.GetDirectoryName(path);string manifest=Path.Combine(folder,"BatterieR54.json");if(!File.Exists(manifest))throw new InvalidDataException("Choisis une planche d’un pack Batterie, ou affecte ses planches séparément avec les boutons ci-dessous.");var pack=Store934.Load<DrumPackR54>(manifest);Func<string,string> resolve=p=>string.IsNullOrWhiteSpace(p)?"":Store934.MediaPath(folder,p);var next=UiR2.Copy(s);next.Idle=resolve(pack.Idle);next.Hits=resolve(pack.Hits);next.KitR54=resolve(pack.Kit);next.KitHitsR54=resolve(pack.KitHits);if(!new[]{next.Idle,next.Hits,next.KitR54,next.KitHitsR54}.Contains(Path.GetFullPath(path),StringComparer.OrdinalIgnoreCase))throw new InvalidDataException("Cette image ne fait pas partie du pack Batterie.");next.Tag=pack.Tag;next.CameraTagR53=pack.Camera;Validate(next,folder);s.Idle=next.Idle;s.Hits=next.Hits;s.KitR54=next.KitR54;s.KitHitsR54=next.KitHitsR54;s.Tag=next.Tag;s.CameraTagR53=next.CameraTagR53;s.FullPoseR64=false;}
  public static void Validate(DrumSettingsR52 s,string folder){s.Validate();if(!string.IsNullOrWhiteSpace(s.KitR54)&&(s.CameraTagR53!="camera_profil_gauche"||string.IsNullOrWhiteSpace(s.KitHitsR54)))throw new InvalidDataException("Batterie réactive : vue de profil gauche et deux planches de batterie requises.");foreach(string path in new[]{s.Idle,s.Hits,s.KitR54,s.KitHitsR54}.Where(p=>!string.IsNullOrWhiteSpace(p)))using(var a=new AnimationAsset938(Store934.MediaPath(folder,path))){if(a.Count!=8||!Path.GetExtension(path).Equals(".png",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Chaque planche Batterie doit être un PNG 4 × 2.");}}
 }
 internal sealed partial class DrumRunR52 {
  Bitmap[] kitR54,kitHitsR54;readonly List<double>[] kitCuesR54=Enumerable.Range(0,8).Select(_=>new List<double>()).ToArray();
  void InitKitR54(DrumSettingsR52 s,Montage m){if(string.IsNullOrWhiteSpace(s.KitR54))return;DrumPackR54.Validate(s,m.Folder);kitR54=new Bitmap[8];kitHitsR54=new Bitmap[8];using(var a=new AnimationAsset938(Store934.MediaPath(m.Folder,s.KitR54)))using(var b=new AnimationAsset938(Store934.MediaPath(m.Folder,s.KitHitsR54)))for(int i=0;i<8;i++){kitR54[i]=a.Frame(i);kitHitsR54[i]=b.Frame(i);}foreach(var note in m.Triggers.OrderBy(n=>n.Time))foreach(var hit in s.Map.Where(h=>h.Note==note.Note))kitCuesR54[hit.Frame].Add(note.Time);}
  internal bool KitActiveR54(int frame,double time){var list=kitCuesR54[frame];int i=list.BinarySearch(time);if(i<0)i=~i-1;return i>=0&&clock.Beat(time)-clock.Beat(list[i])<Music936.Length(settings.Hold)-1e-9;}
  void DisposeKitR54(){if(kitR54!=null)foreach(var b in kitR54.Concat(kitHitsR54??new Bitmap[0]))if(b!=null)b.Dispose();}
  void KitPartR54(Graphics g,int cell,int trigger,double t,float x,float y,float scale){bool hit=KitActiveR54(trigger,t);var state=g.Save();if(cell==6)g.SetClip(new RectangleF(x,y,360*scale,512*scale));Part(g,hit?kitHitsR54[cell]:kitR54[cell],x,y,0,0,scale);g.Restore(state);}
  void ReactiveLegsR54(Graphics g,int far,int near){var saved=g.Save();g.TranslateTransform(230,360);g.ScaleTransform(.20f,.47f);g.DrawImage(far<0?idle[4]:hits[far],-95,-145,384,512);g.Restore(saved);saved=g.Save();g.TranslateTransform(245,372);g.ScaleTransform(.55f,.47f);g.DrawImage(near<0?idle[5]:hits[near],-95,-145,384,512);g.Restore(saved);}
  void DrawReactiveR54(Graphics g,double time){
   // Each instrument reacts independently, even when another note has priority for the same hand.
   KitPartR54(g,3,4,time,270,185,.66f);KitPartR54(g,4,5,time,365,225,.62f);
   int far=Frame(2,time),near=Frame(3,time);
   ReactiveLegsR54(g,far,near);
   ProfileArm(g,0,time,197,227);Part(g,idle[0],70,10,0,0,.75f);ProfileArm(g,1,time,187,227);
   KitPartR54(g,2,3,time,285,300,.49f);KitPartR54(g,1,2,time,335,245,.48f);
   KitPartR54(g,6,6,time,330,260,.60f);
   KitPartR54(g,0,0,time,235,320,.45f);
   bool hh=KitActiveR54(1,time)||KitActiveR54(7,time);Part(g,hh?kitHitsR54[5]:kitR54[5],200,280,0,0,.50f);var front=g.Save();g.SetClip(new Rectangle(180,465,220,100));ReactiveLegsR54(g,far,near);g.Restore(front);
  }
 }
}

