using System.Drawing;using System.Windows.Forms;
namespace UrbanKaoz {internal sealed class ExpandButton75:Control {
 internal bool Reduced75;internal ExpandButton75(){SetStyle(ControlStyles.SupportsTransparentBackColor|ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer,true);BackColor=Color.Transparent;Cursor=Cursors.Hand;AccessibleName="Agrandir / réduire Song";}
 protected override void OnPaint(PaintEventArgs e){using(var p=new Pen(Color.White,2)){if(!Reduced75){e.Graphics.DrawLine(p,5,18,20,5);e.Graphics.DrawLines(p,new[]{new Point(13,5),new Point(20,5),new Point(20,12)});e.Graphics.DrawLines(p,new[]{new Point(5,11),new Point(5,18),new Point(12,18)});}else{e.Graphics.DrawLines(p,new[]{new Point(4,19),new Point(11,12),new Point(4,12)});e.Graphics.DrawLine(p,11,12,11,19);e.Graphics.DrawLines(p,new[]{new Point(21,4),new Point(14,11),new Point(21,11)});e.Graphics.DrawLine(p,14,11,14,4);}}}
}}
