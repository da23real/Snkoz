using System.Drawing;using System.Windows.Forms;
namespace UrbanKaoz.DisplayRecorder {internal sealed partial class Surface {
 internal void Wheel75(Point point,int delta){OnMouseWheel(new MouseEventArgs(MouseButtons.None,0,point.X,point.Y,delta));}
}}
