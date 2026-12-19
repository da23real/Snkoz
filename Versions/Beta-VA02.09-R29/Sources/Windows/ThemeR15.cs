using System;using System.Drawing;using System.Windows.Forms;
namespace Synkoz {
 internal sealed class RoundedStripR15:ToolStripProfessionalRenderer {
  static void Paint(ToolStripItemRenderEventArgs e){bool check=e.Item is ToolStripButton&&((ToolStripButton)e.Item).Checked;Color fill=e.Item.Pressed?SystemColors.ControlDark:e.Item.Selected||check?Color.LightBlue:e.Item.BackColor;var rect=new RectangleF(1,1,Math.Max(1,e.Item.Width-2),Math.Max(1,e.Item.Height-2));e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var path=RoundedButtonR15.Outline(rect,4)){using(var brush=new SolidBrush(fill))e.Graphics.FillPath(brush,path);using(var pen=new Pen(e.Item.Selected||check?SystemColors.Highlight:SystemColors.ControlDark))e.Graphics.DrawPath(pen,path);}}
  protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e){Paint(e);}protected override void OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs e){Paint(e);}protected override void OnRenderSplitButtonBackground(ToolStripItemRenderEventArgs e){Paint(e);}
 }
}
