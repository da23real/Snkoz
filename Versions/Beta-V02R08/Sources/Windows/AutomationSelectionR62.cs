using System;using System.Linq;using System.Drawing;using System.Collections.Generic;using System.Windows.Forms;
namespace Synkoz {
 internal sealed partial class AutomationCurveR61 {
  readonly HashSet<Cc936> selectedR62=new HashSet<Cc936>();Func<List<Cc936>> undoPassR62;bool rangeR62;double rangeBeginR62;
  internal void SelectAllR62(){selectedR62.Clear();foreach(var p in Points())selectedR62.Add(p);surface.Invalidate();}
  internal void DeleteSelectedR62(){var removed=selectedR62.Where(x=>Take.Contains(x)).ToArray();if(removed.Length==0)return;var set=new HashSet<Cc936>(removed);Take.RemoveAll(set.Contains);Remember(()=>Take.AddRange(removed));selectedR62.Clear();surface.Invalidate();}
  void UndoR62(){if(undo.Count>0){var action=undo.Last();undo.RemoveAt(undo.Count-1);action();}else if(undoPassR62!=null){var take=undoPassR62();if(take!=null)Take=take;}selectedR62.Clear();surface.Invalidate();}
  void FitR62(){var p=Points().ToArray();if(p.Length==0)return;double a=p.Min(x=>x.Time),z=p.Max(x=>x.Time),pad=Math.Max(.05,(z-a)*.05);left=Math.Max(0,a-pad);right=Math.Min(model.Duration,Math.Max(left+.05,z+pad));surface.Invalidate();}
  void PanR62(double amount){double span=right-left;left=Math.Max(0,Math.Min(Math.Max(0,model.Duration-span),left+amount*span));right=left+span;surface.Invalidate();}
  void EditingR62(FlowLayoutPanel bar,Func<List<Cc936>> undoPass){undoPassR62=undoPass;bar.Height=70;bar.WrapContents=true;KeyPreview=true;Action<string,Action> add=(text,action)=>{var b=new Button{Text=text,AutoSize=true};b.Click+=delegate{action();};bar.Controls.Add(b);};add("Tout supprimer",()=>{SelectAllR62();DeleteSelectedR62();});add("Voir points",FitR62);add("◀",()=>PanR62(-.3));add("▶",()=>PanR62(.3));
   lane.SelectedIndexChanged+=delegate{selectedR62.Clear();FitR62();};FitR62();
   surface.MouseDown+=(o,e)=>{if(e.Button!=MouseButtons.Left)return;var point=Nearest(e.Location);if(point==null){rangeR62=true;rangeBeginR62=Time(e.X);if((ModifierKeys&Keys.Control)==0)selectedR62.Clear();}else{if((ModifierKeys&Keys.Control)==0)selectedR62.Clear();if(!selectedR62.Add(point)&&(ModifierKeys&Keys.Control)!=0)selectedR62.Remove(point);}surface.Invalidate();};
   surface.MouseMove+=(o,e)=>{if(!rangeR62)return;double at=Time(e.X);selectedR62.Clear();foreach(var p in Points().Where(x=>x.Time>=Math.Min(at,rangeBeginR62)&&x.Time<=Math.Max(at,rangeBeginR62)))selectedR62.Add(p);surface.Invalidate();};surface.MouseUp+=delegate{rangeR62=false;};
   KeyDown+=(o,e)=>{if(e.Control&&e.KeyCode==Keys.A)SelectAllR62();else if(e.KeyCode==Keys.Delete)DeleteSelectedR62();else if(e.Control&&e.KeyCode==Keys.Z)UndoR62();else if(e.KeyCode==Keys.Left)PanR62(-.15);else if(e.KeyCode==Keys.Right)PanR62(.15);else if(e.KeyCode==Keys.Home)FitR62();else return;e.Handled=e.SuppressKeyPress=true;};
   foreach(var label in Controls.OfType<Label>())label.Text="Ctrl+A / Suppr : sélectionner / effacer la courbe · glisser le fond : sélectionner une plage · Ctrl+clic : sélection multiple\nTout supprimer = automation affichée · Annuler : deux gestes, puis dernière passe · molette : zoom · Maj+molette / flèches : naviguer.";
  }
 }
}
