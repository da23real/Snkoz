using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
namespace Synkoz {
 public sealed class DrumHitR52 {
  public string Instrument=""; public int Note,Member,Frame,Priority;
 }
 public sealed class DrumSettingsR52 {
  public string KitR54="",KitHitsR54="";public string CameraTagR53="camera_face";
  public bool FullPoseR64;public bool Enabled; public string Tag="@rouille",Idle="",Hits="";
  public Length936 Hold=Length936.Double_croche;
  public List<DrumHitR52> Map=new List<DrumHitR52>();
  public void Validate(){if(!Enabled)return;if(!FullPoseR64&&CameraTagR53!="camera_face"&&CameraTagR53!="camera_profil_gauche")throw new InvalidDataException("Angle de caméra inconnu.");if(string.IsNullOrWhiteSpace(Idle)||string.IsNullOrWhiteSpace(Hits)||Map==null||Map.Count>128||!Enum.IsDefined(typeof(Length936),Hold)||Map.Any(x=>x==null||x.Note<0||x.Note>127||x.Member<0||x.Member>3||x.Frame<0||x.Frame>7))throw new InvalidDataException("Percussions : planches, notes ou membres invalides.");}
  public static DrumSettingsR52 Default(bool profile=false){var s=new DrumSettingsR52{Hold=GlobalDefaultsR70.Duration,Enabled=true,Idle=Path.Combine(DrummerR52.Folder,"Rouille_Attente.png"),Hits=Path.Combine(DrummerR52.Folder,"Rouille_Frappes.png")};
   Action<string,int,int,int,int> add=(name,n,m,f,p)=>s.Map.Add(new DrumHitR52{Instrument=name,Note=n,Member=m,Frame=f,Priority=p});
   add("Grosse caisse acoustique",35,3,6,10);add("Grosse caisse",36,3,6,10);add("Rimshot",37,0,0,7);add("Caisse claire",38,0,0,10);add("Clap",39,0,0,8);add("Caisse claire électrique",40,0,0,10);
   add("Tom basse grave",41,0,3,6);add("Charleston fermé",42,1,1,4);add("Tom basse aigu",43,0,3,6);add("Charleston pédale",44,2,7,10);add("Tom grave",45,0,3,6);add("Charleston ouvert",46,1,1,5);add("Tom médium",47,1,2,6);add("Tom aigu",48,1,2,7);add("Crash 1",49,1,4,10);add("Tom très aigu",50,1,2,7);add("Ride 1",51,1,5,8);add("China",52,1,4,10);add("Cloche ride",53,1,5,9);add("Tambourin",54,0,0,5);add("Splash",55,1,4,9);add("Cloche",56,1,5,8);add("Crash 2",57,1,4,10);add("Ride 2",59,1,5,8);if(profile)DrummerR52.SetCamera(s,true);return s;
  }
 }
 public sealed partial class Effect936 {public DrumSettingsR52 DrumR52=new DrumSettingsR52();}
 public sealed partial class OutputPresetR14 {public DrumSettingsR52 DrumR52;public Dictionary<string,string> DrumAssetsR52=new Dictionary<string,string>();}
 public static class DrummerR52 {
  public static string Folder{get{return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"../Assets/Percussions/Rouille"));}}
  public static void SetCamera(DrumSettingsR52 s,bool profile){s.CameraTagR53=profile?"camera_profil_gauche":"camera_face";s.Idle=Path.Combine(Folder,profile?"Profil_gauche/Rouille_ProfilGauche_Attente.png":"Rouille_Attente.png");s.Hits=Path.Combine(Folder,profile?"Profil_gauche/Rouille_ProfilGauche_Frappes.png":"Rouille_Frappes.png");}
  public static Effect936 Effect(bool profile=false){return new Effect936{Length=GlobalDefaultsR70.Duration,Kind=EffectKind936.Animation,DrumR52=DrumSettingsR52.Default(profile),Size=70,Opacity15=100,Release=0};}
  public static Bitmap Preview(DrumSettingsR52 s,string folder){var m=new Montage{Folder=folder,Beats=new List<Beat936>{new Beat936{Time=0,Beat=0},new Beat936{Time=2,Beat=4}}};var image=new Bitmap(640,640);try{using(var run=new DrumRunR52(s,m,new Music936(m)))using(var g=Graphics.FromImage(image))run.Draw(g,-1);return image;}catch{image.Dispose();throw;}}
  public static void Pack(DrumSettingsR52 s,Dictionary<string,string> assets,string folder){if(s==null||!s.Enabled)return;foreach(string path in new[]{s.Idle,s.Hits,s.KitR54,s.KitHitsR54}.Where(x=>!string.IsNullOrWhiteSpace(x)))if(!assets.ContainsKey(path))assets[path]=Convert.ToBase64String(File.ReadAllBytes(Store934.MediaPath(folder,path)));}
  public static void Unpack(DrumSettingsR52 s,Dictionary<string,string> assets,string folder){if(s==null||!s.Enabled)return;s.Validate();Func<string,string> extract=path=>{string data;if(!assets.TryGetValue(path,out data))throw new InvalidDataException("Planche de percussion absente du preset.");if(!Path.GetExtension(path).Equals(".png",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Planche PNG requise.");var bytes=Convert.FromBase64String(data);string hash;using(var sha=System.Security.Cryptography.SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","");Directory.CreateDirectory(folder);string target=Path.Combine(folder,hash+".png");if(!File.Exists(target))File.WriteAllBytes(target,bytes);return target;};s.Idle=extract(s.Idle);s.Hits=extract(s.Hits);if(!string.IsNullOrWhiteSpace(s.KitR54))s.KitR54=extract(s.KitR54);if(!string.IsNullOrWhiteSpace(s.KitHitsR54))s.KitHitsR54=extract(s.KitHitsR54);}
  public static OutputPresetR14 Preset(bool profile=false){return OutputPresetsR14.Pack(Effect(profile),"Batterie — notes GM","Note");}
  public static GraphPresetR6 Graph(bool profile=false){var e=Effect(profile);var n=new GraphNode15{Kind=GraphKind15.Animation,Name="Batterie",EffectId=e.IdR8,X=310,Y=70,ThresholdR4=false,ActivationR4=new MidiSelectR4{Kind="Note"}};var output=new GraphNode15{Kind=GraphKind15.Output,X=600,Y=70};var p=new GraphPresetR6{Nodes=new List<GraphNode15>{n,output},Effects=new List<Effect936>{e},Wires=new List<GraphWire15>{new GraphWire15{From=n.Id,To=output.Id,Port=GraphPort15.Video}}};Pack(e.DrumR52,p.Assets,"");return p;}
 }
 internal sealed partial class DrumRunR52:IDisposable {
  readonly DrumSettingsR52 settings;readonly Bitmap[] idle=new Bitmap[6],hits=new Bitmap[8];readonly Music936 clock;
  readonly List<Cue>[] cues={new List<Cue>(),new List<Cue>(),new List<Cue>(),new List<Cue>()};
  internal sealed class Cue {internal double Time;internal int Frame,Priority;}
  internal DrumRunR52(DrumSettingsR52 s,Montage m,Music936 music){settings=s;clock=music;s.Validate();if(!clock.Available)throw new InvalidDataException("Percussions : repères musicaux requis.");try{if(!s.FullPoseR64)using(var a=new AnimationAsset938(Store934.MediaPath(m.Folder,s.Idle)))for(int i=0;i<6;i++)idle[i]=a.Frame(i);using(var a=new AnimationAsset938(Store934.MediaPath(m.Folder,s.Hits)))for(int i=0;i<8;i++)hits[i]=a.Frame(i);InitKitR54(s,m);foreach(var n in m.Triggers.OrderBy(x=>x.Time))foreach(var hit in s.Map.Where(x=>x.Note==n.Note)){var list=cues[hit.Member];var last=list.LastOrDefault();if(last!=null&&Math.Abs(last.Time-n.Time)<.000001){if(hit.Priority>last.Priority){last.Frame=hit.Frame;last.Priority=hit.Priority;}}else list.Add(new Cue{Time=n.Time,Frame=hit.Frame,Priority=hit.Priority});}}catch{Dispose();throw;}}
  internal int Frame(int member,double time){var list=cues[member];int lo=0,hi=list.Count;while(lo<hi){int mid=(lo+hi)/2;if(list[mid].Time<=time+1e-9)lo=mid+1;else hi=mid;}if(lo==0)return -1;var c=list[lo-1];return clock.Beat(time)-clock.Beat(c.Time)<Music936.Length(settings.Hold)-1e-9?c.Frame:-1;}
  // All joints are expressed in the same 640 x 640 character canvas. No image file is rewritten.
  static void Part(Graphics g,Bitmap b,float x,float y,float pivotX,float pivotY,float scale){g.DrawImage(b,x-pivotX*b.Width*scale,y-pivotY*b.Height*scale,b.Width*scale,b.Height*scale);}
  static void Strike(Graphics g,Bitmap b,int frame,float x,float y){
   // Shoulder and stick tip landmarks measured on the supplied 4 x 2 atlas.
   float[] px={96,299,320,91,311,69,115,250},py={143,143,154,143,205,164,128,128};
   float[] tx={337,44,44,330,46,350,200,180},ty={430,394,277,416,61,279,450,450};
   float[] aimX={205,140,390,280,220,480,375,276},aimY={390,320,300,330,205,230,500,500};
   double a=Math.Atan2(aimY[frame]-y,aimX[frame]-x)-Math.Atan2(ty[frame]-py[frame],tx[frame]-px[frame]);
   float scale=(float)(Math.Sqrt(Math.Pow(aimX[frame]-x,2)+Math.Pow(aimY[frame]-y,2))/Math.Sqrt(Math.Pow(tx[frame]-px[frame],2)+Math.Pow(ty[frame]-py[frame],2)));
   var state=g.Save();try{g.TranslateTransform(x,y);g.RotateTransform((float)(a*180/Math.PI));g.ScaleTransform(scale,scale);g.DrawImage(b,-px[frame],-py[frame],384,512);}finally{g.Restore(state);}
  }
  internal void Draw(Graphics g,double time){
   if(settings.FullPoseR64){DrawFullPoseR64(g,time);return;}
   if(settings.CameraTagR53=="camera_profil_gauche"){DrawProfile(g,time);return;}
   Part(g,idle[0],195,0,0,0,.65f);
   int leftLeg=Frame(2,time),rightLeg=Frame(3,time);
   Part(g,leftLeg<0?idle[4]:hits[leftLeg],276,304,.65f,.25f,.65f);
   Part(g,rightLeg<0?idle[5]:hits[rightLeg],375,304,.30f,.25f,.65f);
   int left=Frame(0,time),right=Frame(1,time);
   if(left<0)Part(g,idle[2],273,181,.20f,.32f,.65f);else Strike(g,hits[left],left,273,181);
   if(right<0)Part(g,idle[3],378,181,.80f,.32f,.65f);else Strike(g,hits[right],right,378,181);
   Part(g,idle[1],80,30,0,0,1.25f);
  }
  void ProfileArm(Graphics g,int member,double time,float x,float y){int f=Frame(member,time);if(f<0){Part(g,idle[2+member],x,y,55f/384,185f/512,.52f);return;}
   float[] tx={333,340,350,335,345,365,330,330},ty={410,289,158,398,78,196,445,445};
   float[] ax={335,285,425,410,367,469,350,320},ay={390,325,320,355,214,259,530,530};
   if(kitR54!=null){ax=new float[]{322,288,420,380,410,484,375,275};ay=new float[]{387,338,324,353,228,285,520,505};}
   float px=70,py=145;double a=Math.Atan2(ay[f]-y,ax[f]-x)-Math.Atan2(ty[f]-py,tx[f]-px);
   float scale=(float)(Math.Sqrt(Math.Pow(ax[f]-x,2)+Math.Pow(ay[f]-y,2))/Math.Sqrt(Math.Pow(tx[f]-px,2)+Math.Pow(ty[f]-py,2)));
   var state=g.Save();try{g.TranslateTransform(x,y);g.RotateTransform((float)(a*180/Math.PI));g.ScaleTransform(scale,scale);g.DrawImage(hits[f],-px,-py,384,512);}finally{g.Restore(state);}
  }
  void DrawProfile(Graphics g,double time){if(kitR54!=null){DrawReactiveR54(g,time);return;}
   int far=Frame(2,time),near=Frame(3,time);
   Part(g,far<0?idle[4]:hits[far],210,362,95f/384,145f/512,.55f);
   Part(g,near<0?idle[5]:hits[near],190,372,95f/384,145f/512,.55f);
   ProfileArm(g,0,time,197,227);Part(g,idle[0],70,10,0,0,.75f);ProfileArm(g,1,time,187,227);
   Part(g,idle[1],230,115,0,0,.9f);
  }
  public void Dispose(){DisposeKitR54();foreach(var b in idle.Concat(hits))if(b!=null)b.Dispose();}
 }
 sealed partial class EffectRun936 {
  DrumRunR52 drumRunR52;Bitmap drumCanvasR52;
  bool DrawDrumR52(Graphics g,int width,int height,double time){if(drumRunR52==null)return false;if(drumCanvasR52==null)drumCanvasR52=new Bitmap(640,640);var b=drumCanvasR52;using(var d=Graphics.FromImage(b)){d.Clear(Color.Transparent);drumRunR52.Draw(d,time-Fx.OffsetMs941/1000);}float w=(float)(width*Fx.Size/100),h=w*(float)Fx.StretchYR2;var rect=new RectangleF((float)(Fx.CenterPosition939?width*Fx.X/100-w/2:(width-w)*Fx.X/100),(float)(Fx.CenterPosition939?height*Fx.Y/100-h/2:(height-h)*Fx.Y/100),w,h);DrawSpriteR9(g,b,rect,new Rectangle(0,0,640,640),time);return true;}
 }
 public sealed partial class EffectsForm936 {
  void AddDrumMenuR52(ToolStripMenuItem root,Point point){root.DropDownItems.Add("Batterie — notes GM",null,delegate{try{var p=DrummerR52.Graph();foreach(var node in p.Nodes){node.X+=point.X;node.Y+=point.Y;}PresetsR6.Import(model,draft,p);RefreshList(-1);graphCanvas15.Invalidate();}catch(Exception ex){ErrorR8.Show(this,ex.Message);}});}
  void DrumFieldsR52(Effect936 e){section15="Paramètres";var s=e.DrumR52;var tag=new TextBox{Text=s.Tag,Width=280};tag.TextChanged+=delegate{s.Tag=tag.Text;};Field("Personnage / tag",tag);
   var choose=new Synkoz.RoundedButtonR15{Text="Choisir une animation…",AutoSize=true};choose.Click+=delegate{using(var picker=new AnimationPickerA01("l’animation — Batterie"))if(Synkoz.DialogsR15.Show(picker, windowOwnerR12??this)==DialogResult.OK){try{DrumPackR54.Select(s,picker.FileName,true);QueueRefresh938(list.SelectedIndex);}catch(Exception ex){ErrorR8.Show(this,ex.Message);}}};editor.Controls.Add(choose);
   editor.Controls.Add(new Label{AutoSize=true,Text="Angle : "+s.CameraTagR53});
   foreach(int part in new[]{0,1,2,3}){int slot=part;var button=new Synkoz.RoundedButtonR15{Text=new[]{"Planche attente…","Planche membres / frappes…","Planche batterie / repos…","Planche batterie / frappes…"}[slot],AutoSize=true};button.Click+=delegate{using(var picker=new AnimationPickerA01(new[]{"l’animation d’attente — Batterie","les membres / frappes — Batterie","la batterie au repos","la batterie frappée"}[slot]))if(Synkoz.DialogsR15.Show(picker, windowOwnerR12??this)==DialogResult.OK){try{using(var a=new AnimationAsset938(picker.FileName)){if(a.Count!=8||!Path.GetExtension(picker.FileName).Equals(".png",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Planche PNG 4 × 2 requise.");}var tags=TagIndexR19.TagsR64(picker.FileName);if(tags.Contains("poses_completes")||tags.Contains("role_poses_completes")){if(slot>1)throw new InvalidDataException("Une pose complète ne remplace pas une planche de batterie seule.");CharacterCatalogR64.Apply(e,new CharacterSetR64{Folder=Path.GetDirectoryName(picker.FileName),Files=new[]{picker.FileName},Name=tags.FirstOrDefault(t=>t.StartsWith("@"))??Path.GetFileNameWithoutExtension(picker.FileName),Camera=tags.FirstOrDefault(t=>t.StartsWith("camera_"))??"angle non renseigné"},picker.FileName);QueueRefresh938(list.SelectedIndex);return;}if(s.FullPoseR64)throw new InvalidDataException("Pour passer aux membres séparés, choisis un ensemble complet.");if(slot==0)s.Idle=picker.FileName;else if(slot==1)s.Hits=picker.FileName;else if(slot==2)s.KitR54=picker.FileName;else s.KitHitsR54=picker.FileName;QueueRefresh938(list.SelectedIndex);}catch(Exception ex){ErrorR8.Show(this,ex.Message);}}};editor.Controls.Add(button);editor.Controls.Add(new Label{AutoSize=true,Text=Path.GetFileName(new[]{s.Idle,s.Hits,s.KitR54,s.KitHitsR54}[slot])});}
   var hold=Combo(Enum.GetValues(typeof(Length936)).Cast<object>().ToArray(),s.Hold);hold.SelectedIndexChanged+=delegate{s.Hold=(Length936)hold.SelectedItem;};Field("Frappe avant retour à l’attente",hold);
   editor.Controls.Add(new Label{AutoSize=true,MaximumSize=new Size(540,0),Text="Chaque membre revient à sa pose d’attente. Les frappes simultanées de membres différents se combinent. Pour un même membre, la frappe prioritaire est affichée ; aucune note sonore n’est supprimée."});
   var edit=new Synkoz.RoundedButtonR15{Text="Notes et gestes par instrument…",AutoSize=true};edit.Click+=delegate{using(var f=new Form{Text="@rouille — correspondances Drum",ClientSize=new Size(850,500),StartPosition=FormStartPosition.CenterParent}){var grid=new DataGridView{Dock=DockStyle.Fill,AutoGenerateColumns=false,AllowUserToAddRows=false,AllowUserToDeleteRows=false,RowHeadersVisible=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};grid.Columns.Add("Instrument","Instrument");grid.Columns[0].ReadOnly=true;grid.Columns.Add("Note","Note MIDI (0–127)");var member=new DataGridViewComboBoxColumn{Name="Member",HeaderText="Membre"};member.Items.AddRange("Bras à gauche","Bras à droite","Pied à gauche","Pied à droite");grid.Columns.Add(member);grid.Columns.Add("Frame","Image frappe (1–8)");grid.Columns.Add("Priority","Priorité");foreach(var hit in s.Map)grid.Rows.Add(hit.Instrument,hit.Note,member.Items[hit.Member],hit.Frame+1,hit.Priority);f.Controls.Add(grid);var bottom=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=40};var ok=new Synkoz.RoundedButtonR15{Text="Valider",AutoSize=true};bottom.Controls.Add(ok);bottom.Controls.Add(new Synkoz.RoundedButtonR15{Text="Annuler",DialogResult=DialogResult.Cancel,AutoSize=true});f.Controls.Add(bottom);ok.Click+=delegate{try{grid.EndEdit();var next=UiR2.Copy(s);next.Map.Clear();foreach(DataGridViewRow row in grid.Rows)next.Map.Add(new DrumHitR52{Instrument=Convert.ToString(row.Cells[0].Value),Note=Convert.ToInt32(row.Cells[1].Value),Member=member.Items.IndexOf(row.Cells[2].Value),Frame=Convert.ToInt32(row.Cells[3].Value)-1,Priority=Convert.ToInt32(row.Cells[4].Value)});next.Validate();s.Map=next.Map;f.DialogResult=DialogResult.OK;}catch(Exception ex){ErrorR8.Show(f,ex.Message);}};ThemeR52(f);Synkoz.DialogsR15.Show(f, windowOwnerR12??this);}};editor.Controls.Add(edit);
   Number("Largeur (%)",e.Size,1,400,v=>e.Size=v,0,e,"Size");Number("Position X (%)",e.X,-999,999,v=>e.X=v,0,e,"X");Number("Position Y (%)",e.Y,-999,999,v=>e.Y=v,0,e,"Y");AnimationOpacityR19(e);
  }
  internal static void ThemeR52(Control root){root.BackColor=Color.FromArgb(32,34,38);root.ForeColor=Color.WhiteSmoke;foreach(Control child in root.Controls)ThemeR52(child);var combo=root as ComboBox;if(combo!=null){combo.FlatStyle=FlatStyle.Flat;combo.BackColor=Color.FromArgb(43,45,49);combo.ForeColor=Color.White;}var grid=root as DataGridView;if(grid!=null){grid.EnableHeadersVisualStyles=false;grid.BackgroundColor=Color.FromArgb(32,34,38);grid.DefaultCellStyle.BackColor=Color.FromArgb(43,45,49);grid.DefaultCellStyle.ForeColor=Color.WhiteSmoke;grid.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(55,58,63);grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;}}
 }
}

