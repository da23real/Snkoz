using System;using System.Linq;using System.Collections.Generic;using System.Drawing;using System.Windows.Forms;
namespace Synkoz {
 internal sealed partial class CompositionLiveR60 {
  readonly List<Button> layoutButtonsR91=new List<Button>();
  internal bool CanRecallR91{get{return !PlaybackOnlyR86;}}
  void SetupLayoutsR91(Panel tools){
   LayoutsR91.Ensure(composition);
   var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=28,WrapContents=false,AutoSize=false};
   for(int i=0;i<LayoutsR91.Count;i++){int idx=i;var b=new Button{Text="S"+(i+1),Width=30,Height=23,Enabled=false,Margin=new Padding(1,2,1,2)};b.Click+=delegate{RecallSlotR91(idx);};layoutButtonsR91.Add(b);bar.Controls.Add(b);}
   tools.Controls.Add(bar);
   UpdateLayoutsR91();
  }
  internal void UpdateLayoutsR91(){
   bool can=CanRecallR91;
   for(int i=0;i<layoutButtonsR91.Count;i++){
    var b=layoutButtonsR91[i];if(b==null||b.IsDisposed)continue;
    bool has=LayoutsR91.Has(composition,i),active=i==LayoutsR91.ActiveSlotR99(composition);
    b.Enabled=can&&has;
    b.UseVisualStyleBackColor=false;
    b.BackColor=!has?Color.Gainsboro:active?Color.LightSkyBlue:SystemColors.Control;
    b.ForeColor=b.Enabled?SystemColors.ControlText:Color.Gray;
   }
  }
  internal void RecallSlotR91(int i){
   if(!CanRecallR91||!LayoutsR91.Has(composition,i))return;
   double atR93=Math.Max(0,Position-begin);
   composition.ActiveLayoutR99=i;
   LayoutsR91.ApplyStep(composition,i,atR93);
   if((recording||modeR67>0)&&composition.RecordLayoutsR95)LayoutsR91.RecordCall(composition,i,atR93);
   events=StudioModelR49.Events(eventsModel);pendingEvents.Clear();filters.Clear();revision++;lastDraw=-1;
   UpdateLayoutsR91();
   if(changed!=null)changed();
  }
 }
}
