using System;using System.Collections.Generic;using System.Linq;using System.Reflection;using System.Windows.Forms;
namespace Synkoz {
 internal sealed class CommitDelayR44:IDisposable {
  readonly Timer timer=new Timer{Interval=220};readonly Func<bool> commit;bool dirty,busy;internal int Attempts;
  internal CommitDelayR44(Func<bool> action){commit=action;timer.Tick+=delegate{Flush();};}
  internal void Changed(){if(busy)return;dirty=true;timer.Stop();timer.Start();}
  internal void Flush(){timer.Stop();if(!dirty||busy)return;if(Control.MouseButtons!=MouseButtons.None){timer.Start();return;}busy=true;try{Attempts++;if(commit())dirty=false;}finally{busy=false;}}
  internal void Reset(){timer.Stop();dirty=false;}public void Dispose(){timer.Dispose();}
 }
 internal static class CancelSettingsR44 {
  static readonly HashSet<Form> cancelled=new HashSet<Form>();
  internal static bool Cancelled(Form f){return f!=null&&cancelled.Contains(f);}
  internal static void Copy(object source,object target){foreach(var f in source.GetType().GetFields())if(!f.IsInitOnly)f.SetValue(target,f.GetValue(source));foreach(var p in source.GetType().GetProperties())if(p.CanRead&&p.CanWrite&&p.GetIndexParameters().Length==0)p.SetValue(target,p.GetValue(source,null),null);}
  internal static Button Add(Form window,Action restore=null){var existing=All(window).OfType<Button>().FirstOrDefault(b=>Synkoz.Language945.SourceR15(b)=="Annuler");if(existing!=null)return existing;var button=new Synkoz.RoundedButtonR15{Text="Annuler",Dock=DockStyle.Bottom,Height=30,CausesValidation=false};button.Visible=false;window.Controls.Add(button);window.KeyPreview=true;window.KeyDown+=(sender,args)=>{if(args.KeyCode==Keys.Escape&&!args.Handled){args.Handled=true;args.SuppressKeyPress=true;cancelActionR64(button);}};WindowAccentR64.Apply(window);button.Click+=delegate{cancelled.Add(window);window.AutoValidate=AutoValidate.Disable;foreach(var child in WindowFocusR15.ChildrenR20(window).ToArray())if(!child.IsDisposed)child.Dispose();if(restore!=null)restore();cancelled.Add(window);window.DialogResult=DialogResult.Cancel;window.Close();};window.Disposed+=delegate{cancelled.Remove(window);};return button;}
  static void cancelActionR64(Button button){button.Visible=true;button.PerformClick();if(!button.IsDisposed)button.Visible=false;}
  internal static IEnumerable<Control> All(Control root){foreach(Control c in root.Controls){yield return c;foreach(var x in All(c))yield return x;}}
 }
 public sealed partial class EffectsForm936 {
  void InstallCancelR44(Form window,Func<bool> commit,GraphNode15 scope){
   GraphNode15 originalNode=null;Effect936 originalEffect=null;TrackFx936 originalFx=null;Action capture=()=>{if(scope==null){originalFx=UiR2.Copy(draft);return;}originalNode=UiR2.Copy(scope);var effect=draft.Effects.FirstOrDefault(e=>e.IdR8==scope.EffectId);originalEffect=effect==null?null:UiR2.Copy(effect);};capture();window.VisibleChanged+=delegate{if(window.Visible)capture();};
   CancelSettingsR44.Add(window,()=>{if(scope==null)CancelSettingsR44.Copy(originalFx,draft);else{CancelSettingsR44.Copy(originalNode,scope);if(originalEffect!=null){var effect=draft.Effects.FirstOrDefault(e=>e.IdR8==originalEffect.IdR8);if(effect!=null)CancelSettingsR44.Copy(originalEffect,effect);}}commit();});
  }
 }
}
