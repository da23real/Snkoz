using System;using System.IO;using System.Linq;using System.Drawing;using System.Collections.Generic;using System.Windows.Forms;
namespace Synkoz {
 public sealed class PanelSkin80 {public string Style,Kind;public string[] Tags;public override string ToString(){return (Kind=="Clavier"?"Clavier":"Modes Tee")+" — "+Style;}}
 public static class PanelSkins80 {
  public static string RootOverride;
  public static string Root {get{return RootOverride??Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"../Assets/Skins"));}}
  public static readonly string[] Styles={"Normal","Cyberpunk","Kawai","Classique","Dub"};
  public static List<PanelSkin80> All(){return new[]{"Clavier","Urban Kaoz — modes"}.SelectMany(k=>Styles.Select(s=>new PanelSkin80{Style=s,Kind=k,Tags=k=="Clavier"?new[]{"clavier","midi",s.ToLowerInvariant()}:new[]{"urban-kaoz","modes","midi",s.ToLowerInvariant()}})).ToList();}
  public static PanelSettingsR78 Make(PanelSkin80 skin){var p=PanelSettingsR78.Create(skin.Kind,skin.Kind=="Clavier"?24:16,8);Apply(p,skin);return p;}
  public static void Apply(PanelSettingsR78 p,PanelSkin80 skin){if(p.Name!=skin.Kind)throw new InvalidOperationException("Choisis un skin correspondant au type de panneau.");string dir=Path.Combine(Root,skin.Style);p.Enabled=true;p.Background="";p.SkinStyle=skin.Style;p.SkinTags=skin.Tags.ToArray();
   if(skin.Kind=="Clavier"){p.WhiteImage=Path.Combine(dir,"white.png");p.BlackImage=Path.Combine(dir,"black.png");p.WhitePressed=Path.Combine(dir,"white-pressed.png");p.BlackPressed=Path.Combine(dir,"black-pressed.png");p.Inactive=.88;foreach(var z in p.Zones){z.Image=z.PressedImage="";}}
   else{p.Inactive=.48;foreach(var z in p.Zones){if(!PanelSettingsR78.Modes.Contains(z.Tag))continue;z.Image=Path.Combine(dir,z.Tag+".png");z.PressedImage="";}}
   foreach(string file in PanelRunR78.Paths(p).Where(x=>!string.IsNullOrWhiteSpace(x)))if(!File.Exists(file))throw new FileNotFoundException("Image du skin absente",file);p.Validate();
  }
  public static Effect936 Effect(PanelSkin80 skin){return new Effect936{Kind=EffectKind936.Animation,PanelR78=Make(skin),Size=90,X=50,Y=50};}
  static string cachedRoot;static List<OutputPresetR14> cached;
  public static void AddPresets(List<OutputPresetR14> list){if(cached==null||cachedRoot!=Root){var built=new List<OutputPresetR14>();foreach(var skin in All())built.Add(OutputPresetsR14.Pack(Effect(skin),skin.ToString(),"Any"));cached=built;cachedRoot=Root;}list.AddRange(cached);}
 }
 public sealed partial class EffectsForm936 {
  void AddSkinsMenu80(ToolStripMenuItem root,Point point){var category=new ToolStripMenuItem("Skins — claviers et modes Tee");foreach(string kind in new[]{"Clavier","Urban Kaoz — modes"}){var group=new ToolStripMenuItem(kind=="Clavier"?"Claviers":"Modes Tee");foreach(var item in PanelSkins80.All().Where(x=>x.Kind==kind)){var skin=item;group.DropDownItems.Add(skin.Style,null,delegate{try{var e=PanelSkins80.Effect(skin);var n=new GraphNode15{Kind=GraphKind15.Animation,Name=skin.ToString(),EffectId=e.IdR8,X=point.X,Y=point.Y,ActivationR4=new MidiSelectR4{Kind="Any"}};draft.Effects.Add(e);draft.Graph15.Nodes.Add(n);RefreshList(-1);graphCanvas15.Invalidate();}catch(Exception ex){LogR9.Write(ex.ToString());}});}category.DropDownItems.Add(group);}root.DropDownItems.Add(category);}
  void ChoosePanelSkin80(Effect936 effect){if(!ModuleFamiliesR04.HasSkin(effect.PanelR78))return;using(var f=new Form{Text="Choisir un skin",Width=960,Height=590,StartPosition=FormStartPosition.CenterParent}){var list=new ListBox{Dock=DockStyle.Left,Width=220};foreach(var skin in PanelSkins80.All().Where(s=>s.Kind==effect.PanelR78.Name))list.Items.Add(skin);var preview=new PictureBox{Dock=DockStyle.Fill,BackColor=Color.FromArgb(28,28,30)};var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48};var tags=new Label{AutoSize=true};var apply=new Synkoz.RoundedButtonR15{Text="Appliquer",AutoSize=true};bar.Controls.Add(apply);bar.Controls.Add(new Synkoz.RoundedButtonR15{Text="Annuler",DialogResult=DialogResult.Cancel,AutoSize=true});bar.Controls.Add(tags);f.Controls.Add(preview);f.Controls.Add(list);f.Controls.Add(bar);
   list.SelectedIndexChanged+=delegate{tags.Text=string.Join(" · ",((PanelSkin80)list.SelectedItem).Tags);preview.Invalidate();};preview.Paint+=(sender,a)=>{if(list.SelectedItem==null)return;try{using(var run=new PanelRunR78(PanelSkins80.Effect((PanelSkin80)list.SelectedItem),new Montage()))run.Draw(a.Graphics,preview.Width,preview.Height,0);}catch(Exception ex){LogR9.Write(ex.ToString());}};
   apply.Click+=delegate{try{var skin=(PanelSkin80)list.SelectedItem;var p=effect.PanelR78.Name==skin.Kind?UiR2.Copy(effect.PanelR78):PanelSkins80.Make(skin);PanelSkins80.Apply(p,skin);using(var check=new PanelRunR78(new Effect936{PanelR78=p},model)){}effect.PanelR78=p;effect.BanksR16.Enabled=effect.DrumR52.Enabled=effect.ReactiveR71.Enabled=false;effect.ImagesR7.Enabled=false;effect.AnimationsR9.Clear();f.DialogResult=DialogResult.OK;}catch(Exception ex){LogR9.Write(ex.ToString());}};
   list.SelectedIndex=Math.Max(0,list.Items.Cast<PanelSkin80>().ToList().FindIndex(s=>s.Style==effect.PanelR78.SkinStyle));Synkoz.DialogsR15.Show(f, this);}
  }
 }
}
