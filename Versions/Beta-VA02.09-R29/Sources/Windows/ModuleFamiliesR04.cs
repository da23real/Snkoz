using System;using System.Linq;using System.Drawing;using System.Windows.Forms;
namespace Synkoz {
 internal static class ModuleFamiliesR04 {
  internal static string Family(Effect936 e){if(e.Kind==EffectKind936.Texte)return e.TextR12.TransportCounter81?"Compteur de transport":"Texte / valeur";if(e.Kind!=EffectKind936.Animation)return e.Kind.ToString().Replace('_',' ');if(e.PanelR78.Enabled)return !string.IsNullOrEmpty(e.PanelR78.TransportStyle81)?"Transport animé":e.PanelR78.Name=="Clavier"?"Clavier MIDI":"Panneau MIDI";if(e.DrumR52.Enabled)return "Batteur";if(e.ReactiveR71.Enabled)return "Personnage réactif";if(e.BanksR16.Enabled)return e.BanksR16.VoiceMouth?"Parl’Anim":"Animation par banques";return "Animation classique";}
  internal static bool Matches(Effect936 e,OutputPresetR14 p){if(e.Kind!=p.Kind)return false;var candidate=new Effect936{Kind=p.Kind,PanelR78=p.PanelR78??new PanelSettingsR78(),DrumR52=p.DrumR52??new DrumSettingsR52(),ReactiveR71=p.ReactiveR71??new ReactiveSettingsR71(),BanksR16=p.BanksR16??new AnimationBanksR16()};candidate.TextR12.TransportCounter81=p.TransportCounter81;return Family(e)==Family(candidate)&&(e.PanelR78.Enabled&&string.IsNullOrEmpty(e.PanelR78.TransportStyle81)?e.PanelR78.Name==candidate.PanelR78.Name:true);}
  internal static bool HasSkin(PanelSettingsR78 p){return p.Enabled&&string.IsNullOrEmpty(p.TransportStyle81)&&(p.Name=="Clavier"||p.Name=="Urban Kaoz — modes");}
 }
 public sealed partial class EffectsForm936 {
  void ModuleHeadingR04(Effect936 e){editor.Controls.Add(new Label{Text=ModuleFamiliesR04.Family(e)+" — réglages complets",AutoSize=true,Font=new Font(Font,FontStyle.Bold),Tag="keepR10"});}
  bool SpecificFieldsR04(Effect936 e){
   if(e.Kind!=EffectKind936.Animation)return false;
   if(e.ReactiveR71.Enabled){ReactiveFieldsR71(e);return true;}
   if(e.DrumR52.Enabled){OutputPresetsFieldsR14(e);DrumFieldsR52(e);ActivationFieldsR4();return true;}
   if(!e.PanelR78.Enabled)return false;
   OutputPresetsFieldsR14(e);
   if(!string.IsNullOrEmpty(e.PanelR78.TransportStyle81)){var styles=Combo(PanelSkins80.Styles.Cast<object>().ToArray(),e.PanelR78.TransportStyle81);styles.SelectedIndexChanged+=delegate{e.PanelR78.TransportStyle81=(string)styles.SelectedItem;e.PanelR78.SkinStyle=(string)styles.SelectedItem;};Field("Habillage du transport",styles);editor.Controls.Add(new Label{Text="Suit le transport enregistré et la position musicale de la piste.",AutoSize=true});}
   else PanelFieldsR78(e);
   if(editingGraph15!=null)ActivationFieldsR4();Number("Avance / retard (ms)",e.OffsetMs941,-10000,10000,v=>e.OffsetMs941=v,0,e,"OffsetMs941");AnimationOpacityR19(e);Number("Largeur (%)",e.Size,1,400,v=>e.Size=v,1,e,"Size");Number("Position X (%)",e.X,-999,999,v=>e.X=v,1,e,"X");Number("Position Y (%)",e.Y,-999,999,v=>e.Y=v,1,e,"Y");SimpleButtonR64("Placement sur zone…",()=>PlaceSimpleR64(e));return true;
  }
 }
}
