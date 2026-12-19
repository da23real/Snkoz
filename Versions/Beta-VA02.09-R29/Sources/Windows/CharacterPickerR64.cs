using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
namespace Synkoz {
 internal sealed class CharacterSetR64 {
  internal string Name,Camera,Folder;internal string[] Files;
  public override string ToString(){return Name+" · "+Camera+" · "+Path.GetFileName(Folder);}
 }
 internal static class CharacterCatalogR64 {
  internal static List<CharacterSetR64> Read(string root,bool drum){
   var files=TagIndexR19.Find(root,"");
   return files.Select(p=>new{Path=p,Tags=TagIndexR19.IndexedTagsR64(p)})
    .Where(x=>!drum||x.Tags.Any(t=>t=="batteur"))
    .GroupBy(x=>Path.GetDirectoryName(x.Path)+"|"+(x.Tags.FirstOrDefault(t=>t.StartsWith("@"))??"")+"|"+(x.Tags.FirstOrDefault(t=>t.StartsWith("camera_"))??""),StringComparer.OrdinalIgnoreCase)
    .Select(g=>new CharacterSetR64{Folder=Path.GetDirectoryName(g.First().Path),Name=g.SelectMany(x=>x.Tags).FirstOrDefault(t=>t.StartsWith("@"))??Path.GetFileName(Path.GetDirectoryName(g.First().Path)),Camera=g.SelectMany(x=>x.Tags).FirstOrDefault(t=>t.StartsWith("camera_"))??"angle non renseigné",Files=g.Select(x=>x.Path).ToArray()}).OrderBy(x=>x.Name).ThenBy(x=>x.Camera).ToList();
  }
  internal static string Role(CharacterSetR64 set,string role){var matches=set.Files.Where(p=>TagIndexR19.TagsR64(p).Contains(role)).ToArray();if(matches.Length!=1)throw new InvalidDataException(matches.Length==0?"Planche manquante : "+role:"Plusieurs planches portent le rôle "+role+". Précise les tags avant l’affectation globale.");return matches[0];}
  internal static void Apply(Effect936 effect,CharacterSetR64 set,string selectedSheet=null){
   if(effect.ReactiveR71.Enabled){string path=selectedSheet??set.Files.Single();using(var a=new AnimationAsset938(path,6))if(a.Count!=12)throw new InvalidDataException("Planche réactive 6 × 2 requise.");effect.Asset=path;return;}if(effect.DrumR52.Enabled){
    var next=UiR2.Copy(effect.DrumR52);string manifest=Path.Combine(set.Folder,"BatterieR54.json");
    if(File.Exists(manifest)){var pack=Store934.Load<DrumPackR54>(manifest);DrumPackR54.Select(next,Store934.MediaPath(set.Folder,pack.Idle),true);next.FullPoseR64=false;}
    else if(set.Files.Any(p=>TagIndexR19.TagsR64(p).Contains("poses_completes"))){var candidates=set.Files.Where(p=>TagIndexR19.TagsR64(p).Contains("role_poses_completes")).ToArray();if(candidates.Length==0)candidates=set.Files.Where(p=>TagIndexR19.TagsR64(p).Contains("poses_completes")).ToArray();if(selectedSheet!=null&&candidates.Contains(selectedSheet))candidates=new[]{selectedSheet};if(candidates.Length!=1)throw new InvalidDataException("Choisis un ensemble contenant une seule planche de poses complètes.");if(!TagIndexR19.TagsR64(candidates[0]).Contains("disposition_batterie8"))throw new InvalidDataException("Les rôles des huit poses de ce personnage restent à identifier. Aucun remplacement partiel effectué.");next.Idle=next.Hits=candidates[0];next.KitR54=next.KitHitsR54="";next.FullPoseR64=true;next.Tag=set.Name;next.CameraTagR53=set.Camera;DrumPackR54.Validate(next,set.Folder);}
    else {next.Idle=Role(set,"role_attente");next.Hits=Role(set,"role_membres");next.KitR54=next.KitHitsR54="";next.FullPoseR64=false;next.Tag=set.Name;next.CameraTagR53=set.Camera;DrumPackR54.Validate(next,set.Folder);}
    effect.DrumR52=next;return;
   }
   // Resolve every role first: never leave a half-replaced character.
   if(effect.BanksR16.Enabled){var next=UiR2.Copy(effect.BanksR16);for(int i=0;i<next.Items.Count;i++)next.Items[i].Asset=Role(set,next.VoiceMouth&&next.Items.Count==3?"role_banque_"+(i+1):RoleName(next.Items[i].Name));string waiting=effect.WaitingR20.Enabled||set.Files.Any(p=>TagIndexR19.TagsR64(p).Contains("role_attente"))?Role(set,"role_attente"):"";next.Validate();foreach(var bank in next.Items)using(var asset=new AnimationAsset938(bank.Asset)){if(next.VoiceMouth&&asset.Count!=9)throw new InvalidDataException("Une banque Parl anim doit contenir neuf images.");}effect.BanksR16=next;effect.Asset=next.Items[0].Asset;effect.WaitingR20.Asset=waiting;return;}
   if(effect.AnimationsR9.Count>1){var resolved=effect.AnimationsR9.Select(p=>{var roles=TagIndexR19.TagsR64(p).Where(t=>t.StartsWith("role_")).ToArray();if(roles.Length!=1)throw new InvalidDataException("Rôle absent ou ambigu sur une ancienne planche : "+Path.GetFileName(p));return Role(set,roles[0]);}).ToList();effect.AnimationsR9=resolved;effect.Asset=resolved[0];return;}
   if(selectedSheet!=null&&set.Files.Contains(selectedSheet))effect.Asset=selectedSheet;
   else if(set.Files.Length==1)effect.Asset=set.Files[0];
   else throw new InvalidDataException("Choisis une planche du personnage dans la liste à droite.");
  }
  internal static bool ApplySelected(Effect936 effect,CharacterSetR64 set,string selectedSheet=null){if(effect==null||set==null)return false;Apply(effect,set,selectedSheet);return true;}
  internal static string RoleName(string name){return "role_"+new string(name.ToLowerInvariant().Select(c=>char.IsLetterOrDigit(c)?c:'_').ToArray()).Trim('_');}
 }
 internal sealed class CharacterPickerR64:Form {
  readonly ListBox choices=new ListBox{Dock=DockStyle.Fill};readonly PictureBox preview=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.FromArgb(35,35,40)};
  readonly TextBox details=new TextBox{Dock=DockStyle.Bottom,Height=75,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical};readonly ListBox sheets=new ListBox{Dock=DockStyle.Bottom,Height=90,FormattingEnabled=true};List<CharacterSetR64> sets;internal CharacterSetR64 Selected;
  internal string SelectedSheet{get{return sheets.SelectedItem as string;}}
  internal CharacterPickerR64(bool drum){Text="Choisir personnage";Width=950;Height=650;StartPosition=FormStartPosition.CenterParent;
   var query=new TextBox{Dock=DockStyle.Top};var split=new SplitContainer{Dock=DockStyle.Fill,Size=new Size(900,550),SplitterDistance=350};split.Panel1.Controls.Add(choices);split.Panel2.Controls.Add(preview);split.Panel2.Controls.Add(details);split.Panel2.Controls.Add(sheets);Controls.Add(split);Controls.Add(query);
   var done=new Synkoz.RoundedButtonR15{Text="Choisir ce personnage",Dock=DockStyle.Bottom,Height=32,Enabled=false};Controls.Add(done);var prompt=new Synkoz.RoundedButtonR15{Text="Prompt de création…",Dock=DockStyle.Bottom,Height=30};prompt.Click+=delegate{PromptR67.Show(this,drum?"batteur":"personnage à plusieurs planches");};Controls.Add(prompt);var status=new Label{Text="Chargement du catalogue…",Dock=DockStyle.Bottom,Height=25};Controls.Add(status);
   Action filter=()=>{choices.Items.Clear();if(sets!=null)choices.Items.AddRange(sets.Where(s=>TagIndexR19.MatchR16(TagIndexR19.Words(s.ToString()).Concat(s.Files.SelectMany(TagIndexR19.IndexedTagsR64)),query.Text)).Cast<object>().ToArray());};
   query.TextChanged+=delegate{filter();};
   Shown+=async delegate{try{await TagIndexR19.Loading;if(IsDisposed)return;sets=CharacterCatalogR64.Read(AnimationPickerA01.PackFolder,drum).Concat(CharacterCatalogR64.Read(DrummerR52.Folder,drum)).GroupBy(s=>s.Folder,StringComparer.OrdinalIgnoreCase).Select(g=>g.First()).OrderBy(s=>s.Name).ThenBy(s=>s.Camera).ToList();filter();status.Text="Sans nom : tous les ensembles. Avec un nom : ses variantes et angles.";}catch(Exception ex){LogR9.Write(ex.ToString());status.Text=ex.Message;}};
   sheets.Format+=(sender,args)=>{args.Value=Path.GetFileName(Convert.ToString(args.ListItem));};
   sheets.SelectedIndexChanged+=delegate{var old=preview.Image;preview.Image=null;if(old!=null)old.Dispose();string path=sheets.SelectedItem as string;if(path==null){details.Text="";return;}details.Text=string.Join(" · ",TagIndexR19.TagsR64(path));try{preview.Image=AnimationPickerA01.ThumbR19(path);}catch(Exception ex){LogR9.Write(ex.ToString());details.Text+="\nAperçu indisponible : "+ex.Message;}};
   choices.SelectedIndexChanged+=delegate{Selected=choices.SelectedItem as CharacterSetR64;done.Enabled=Selected!=null;sheets.Items.Clear();if(Selected==null)return;sheets.Items.AddRange(Selected.Files);if(sheets.Items.Count>0)sheets.SelectedIndex=0;};
   done.Click+=delegate{if(Selected!=null){DialogResult=DialogResult.OK;Close();}};
   FormClosed+=delegate{if(preview.Image!=null)preview.Image.Dispose();};
  }
 }
 public sealed partial class EffectsForm936 {
  void ChooseCharacterR64(Effect936 effect){using(var picker=new CharacterPickerR64(effect.DrumR52.Enabled)){if(Synkoz.DialogsR15.Show(picker, windowOwnerR12??this)!=DialogResult.OK)return;CharacterCatalogR64.Apply(effect,picker.Selected,picker.SelectedSheet);ShowEffect();}}
 }
}




