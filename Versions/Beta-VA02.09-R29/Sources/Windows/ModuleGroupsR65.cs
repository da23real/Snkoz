using System;using System.Linq;using System.Drawing;using System.Windows.Forms;using System.Collections.Generic;
namespace Synkoz {public sealed partial class EffectsForm936 {
 bool evidenceGroupsR65,animationOptionsR65;internal string groupR65="";readonly HashSet<string> openR66=new HashSet<string>();
 void SectionR66(Effect936 e,string label,string key){var section=new AccordionSectionR66(label,()=>{var save=editor;var content=new FlowLayoutPanel{Width=740,AutoSize=true,WrapContents=true,FlowDirection=FlowDirection.LeftToRight};editor=content;try{BuildGroupR66(e,key);foreach(Control field in content.Controls){field.MaximumSize=new Size(360,int.MaxValue);if(field is Panel){field.Width=355;foreach(Control c in field.Controls)if(c is Label)c.Width=350;}}}finally{editor=save;}return content;},openR66.Contains(key));section.OpenChanged=expanded=>{if(expanded)openR66.Add(key);else openR66.Remove(key);};editor.Controls.Add(section);}
 bool GroupsR65(Effect936 e){
  evidenceGroupsR65=true;section15="Paramètres";var n=editingGraph15;var b=e.Amplitude15;
  bool animation=e.Kind==EffectKind936.Animation,text=e.Kind==EffectKind936.Texte;
  if(animation)AnimationEssentialsR70(e);
  else if(e.Kind==EffectKind936.Placement_2D){BuildGroupR66(e,"source");DelayFields07(e);SimpleButtonR64("Placement sur zone…",()=>PlaceSimpleR64(e));}
  else if(text)TextEssentialsR70(e);
  else if(e.Kind==EffectKind936.Mouvement&&e.LegacyAxisR41==0){MidiBindingFieldsR4("Source X",e.MoveXR19);MidiBindingFieldsR4("Source Y",e.MoveYR19);Number("Amplitude X (%)",e.MoveAmplitudeXR19,-1000,1000,v=>e.MoveAmplitudeXR19=v,2,e,"MoveAmplitudeXR19");Number("Amplitude Y (%)",e.MoveAmplitudeYR19,-1000,1000,v=>e.MoveAmplitudeYR19=v,2,e,"MoveAmplitudeYR19");}
  else{
   BuildGroupR66(e,"source");
   if(b.MidiR4==null){Number(BoundsR3.Label(e.Kind),e.Amount,(decimal)BoundsR3.Min(e.Kind),(decimal)BoundsR3.Max(e.Kind),v=>e.Amount=v,2,e,"Amount");if(Rest936.Allowed(e.Kind))Number("Valeur au repos",e.RestValue15,(decimal)BoundsR3.Min(e.Kind),(decimal)BoundsR3.Max(e.Kind),v=>e.RestValue15=v,2,e,"RestValue15");}
   else Number("Amplitude",b.CenterR19?b.AmplitudeR19:b.Max-b.Min,-1000000,1000000,v=>{if(b.CenterR19)b.AmplitudeR19=v;else b.Max=b.Min+v;},2);
  }

  if(!animation&&!text)ExtraEssentialsR70(e);
  if(!e.ReactiveR71.Enabled)SectionR66(e,"Durée / déclenchement","duration");if(!animation&&!text&&e.Kind!=EffectKind936.Mute)SectionR66(e,"Zone / corps","zone");
  if(!animation&&!text&&b.MidiR4!=null)SectionR66(e,"Réponse / Auto","response");
  SectionR66(e,"Sélection MIDI","midi");SectionR66(e,"Filtrage","filter");
  if(!e.ReactiveR71.Enabled)SectionR66(e,animation?"Planches et animation":"Réglages de l’effet","effect");SectionR66(e,"Conditions d’activation","condition");
  SimpleButtonR64("Tous les réglages…",()=>{advancedR64.Add(n.Id);if(AdvancedChangedR64!=null)AdvancedChangedR64(true);ShowEffect();});return true;
 }
 void BuildGroupR66(Effect936 e,string key){var n=editingGraph15;var b=e.Amplitude15;bool animation=e.Kind==EffectKind936.Animation,text=e.Kind==EffectKind936.Texte;
  if(key=="source"){
   var mode=Combo(new object[]{"Notes","Valeur continue : CC / enveloppe / LFO / enregistrement"},b.MidiR4==null?"Notes":"Valeur continue : CC / enveloppe / LFO / enregistrement");
   mode.SelectedIndexChanged+=delegate{if(mode.SelectedIndex==0){b.MidiR4=null;b.Source=-1;n.ActivationR4=new MidiSelectR4{Kind="Note"};e.Gate=true;e.Trigger=TriggerKind936.Note;}else{b.MidiR4=new MidiSelectR4{Kind="CC",CC=0};b.Source=-1;b.Min=e.Kind==EffectKind936.Opacité?-100:0;b.Max=e.Kind==EffectKind936.Opacité?0:e.Amount;b.CenterR19=false;b.InputMinR4=0;b.InputMaxR4=1;b.GainR4=1;b.ClampR4=true;n.ActivationR4=UiR2.Copy(b.MidiR4);n.ThresholdR4=false;}ShowEffect();};Field("Type de la source connectée",mode);
   SimpleInputR64(b.MidiR4??n.ActivationR4,v=>{n.ActivationR4=UiR2.Copy(v);if(b.MidiR4!=null)b.MidiR4=v;},b.MidiR4!=null);
   editor.Controls.Add(new Label{AutoSize=true,MaximumSize=new Size(650,0),Text="Connecte la source au module dans le tableau. Les enveloppes, LFO et enregistrements transmettent leurs valeurs par cette connexion. Les notes utilisent leur durée ; les détails restent dans Durée et Sélection MIDI."});
  }
  if(key=="duration"){
   Check("Gate — suivre la durée de la note",e.Gate,v=>{e.Gate=v;e.ClampRelease15();ShowEffect();});var duration=Combo(Enum.GetValues(typeof(Length936)).Cast<object>().ToArray(),e.Length);duration.Enabled=!e.Gate;duration.SelectedIndexChanged+=delegate{e.Length=(Length936)duration.SelectedItem;};Field("Durée musicale",duration);Envelope(e);Number("Avance / retard (ms)",e.OffsetMs941,-10000,10000,v=>e.OffsetMs941=v,0,e,"OffsetMs941");if(animation)SpeedFieldsTbo15(e);
  }
  if(key=="zone"){ZoneFieldsR8(e);Check("Corps / contour — expérimental",e.BodyMask,v=>{e.BodyMask=v;ShowEffect();});if(e.BodyMask)MaskFields(e);}
  if(key=="response"){
   if(b.MidiR4==null)editor.Controls.Add(new Label{Text="Choisis une valeur continue dans Source pour régler sa réponse.",AutoSize=true});
   else{
    Number("Entrée départ (0–127)",b.InputMinR4*127,0,127,v=>{if(v/127!=b.InputMaxR4)b.InputMinR4=v/127;},2);Number("Entrée arrivée (0–127)",b.InputMaxR4*127,0,127,v=>{if(v/127!=b.InputMinR4)b.InputMaxR4=v/127;},2);
    Check("Centre et amplitude",b.CenterR19,v=>{if(v&&!b.CenterR19){b.OutputCenterR19=(b.Min+b.Max)/2;b.AmplitudeR19=(b.Max-b.Min)/2;b.InputCenterR19=(b.InputMinR4+b.InputMaxR4)/2;}b.CenterR19=v;ShowEffect();});
    if(b.CenterR19){Number("Centre entrée",b.InputCenterR19*127,0,127,v=>b.InputCenterR19=v/127,2);Number("Centre sortie",b.OutputCenterR19,-1000000,1000000,v=>b.OutputCenterR19=v,2);}else{Number("Sortie départ",b.Min,-1000000,1000000,v=>b.Min=v,2);Number("Sortie arrivée",b.Max,-1000000,1000000,v=>b.Max=v,2);}
    Number("Multiplicateur",b.GainR4,-10000,10000,v=>b.GainR4=v,3);Check("Limiter à la plage",b.ClampR4,v=>b.ClampR4=v);
    SimpleButtonR64("Auto — analyser la source",()=>{var candidate=UiR2.Copy(b);candidate.MidiR4=MidiFixR10.Resolve(b.MidiR4,draft.Graph15);System.Collections.Generic.List<GraphEvent15> input;using(var run=new GraphRun15(draft,MidiScopeR9.ForEditor(model)))input=run.Events(n.Id).ToList();if(!AutoCcR64.Fit(candidate,input)){Synkoz.MessageR15.Show(windowOwnerR12??this,"Variation insuffisante : réglage conservé.","Auto");return;}b.InputMinR4=candidate.InputMinR4;b.InputMaxR4=candidate.InputMaxR4;b.InputCenterR19=candidate.InputCenterR19;b.ClampR4=true;ShowEffect();});
   }
  }
  if(key=="midi"){editor.Controls.Add(AssistanceR19.Toggle("Seulement les données MIDI disponibles",model.AssistanceR20.Midi,v=>{model.AssistanceR20.Midi=v;incomingCacheR19=null;ShowEffect();},"Utilise le catalogue de la source ; décocher autorise les données absentes."));SourceFields15(e);if(e.Kind==EffectKind936.Mouvement){MidiBindingFieldsR4("Mouvement X",e.MoveXR19);MidiBindingFieldsR4("Mouvement Y",e.MoveYR19);}}
  if(key=="filter"){Check("Antiparasite du module (désactivé par défaut)",n.MidiR4.NoiseR51.Enabled,v=>{n.MidiR4.NoiseR51.Enabled=v;ShowEffect();});if(n.MidiR4.NoiseR51.Enabled){var f=n.MidiR4.NoiseR51;Number("Tolérance",f.Tolerance,0,16,v=>f.Tolerance=(int)v,0);Number("Saut",f.Jump,1,127,v=>f.Jump=(int)v,0);Number("Confirmation (ms)",f.ConfirmMs,0,250,v=>f.ConfirmMs=(int)v,0);}CcPlaybackFieldsR14(e);}
  if(key=="effect"){if(text)TextFieldsR12(e);else if(e.Kind==EffectKind936.Placement_2D){SourceFields15(e);DelayFields07(e);}else if(animation){if(e.DrumR52.Enabled)DrumFieldsR52(e);else {PanelFieldsR78(e);AnimationSetFieldsR9(e);SimpleButtonR64("Changer une planche…",()=>{if(Import(e))ShowEffect();});AnimationOpacityR19(e);AnimationFrames938(e);}}else if(e.Kind==EffectKind936.Mouvement)MovementFieldsR19(e);else{NatureFieldsR41(e);EchoFieldsR24(e);DelayFields07(e);ExtraFields(e);}}
  if(key=="condition"){var c=n.ConditionR20;Check("Condition CC activée",c.Enabled,v=>{c.Enabled=v;ShowEffect();});if(c.Enabled){Number("Canal (0 = tous)",c.Channel,0,32,v=>c.Channel=(int)v,0);Number("CC",c.CC,0,127,v=>c.CC=(int)v,0);Number("Minimum inclus",c.Min,0,127,v=>c.Min=(int)v,0);Number("Maximum inclus",c.Max,0,127,v=>c.Max=(int)v,0);}}

 }
}}
