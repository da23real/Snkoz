using System;
using System.Drawing;
using System.Windows.Forms;
namespace Synkoz {
 internal static class AnalyzerColorsR46 {
  static void Refresh(Control c) {
   Color background=c.BackColor;
   Control parent=c.Parent;
   while(background.A<255&&parent!=null){background=parent.BackColor;parent=parent.Parent;}
   double light=.2126*Linear(background.R)+.7152*Linear(background.G)+.0722*Linear(background.B);
   Color dark=Color.FromArgb(0,40,0),bright=Color.FromArgb(190,255,195);
   double dl=.7152*Linear(40),bl=.2126*Linear(190)+.7152+.0722*Linear(195);
   double dc=(Math.Max(light,dl)+.05)/(Math.Min(light,dl)+.05);
   double bc=(Math.Max(light,bl)+.05)/(Math.Min(light,bl)+.05);
   Color green=dc>=bc?dark:bright;
   if(Math.Max(dc,bc)<4.5){c.BackColor=Color.FromArgb(24,24,24);green=bright;}
   if(c.ForeColor!=green)c.ForeColor=green;
  }
  static double Linear(byte value){double v=value/255.0;return v<=.04045?v/12.92:Math.Pow((v+.055)/1.055,2.4);}
  internal static void Apply(Control root){
   root.ForeColorChanged+=delegate{Refresh(root);};root.BackColorChanged+=delegate{Refresh(root);};
   root.ParentChanged+=delegate{Refresh(root);};root.ControlAdded+=delegate(object sender,ControlEventArgs e){Apply(e.Control);};
   foreach(Control child in root.Controls)Apply(child);Refresh(root);
  }
 }
}
