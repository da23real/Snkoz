using System;using System.Drawing;using System.Windows.Forms;using System.Collections.Generic;
namespace Synkoz {
 // Repair low-contrast inherited colours without replacing video, waveforms or track colours.
 internal static class ReadabilityR51 {
  static readonly HashSet<Control> attached=new HashSet<Control>();static bool changing;
  internal static double Light(Color c){Func<double,double> f=x=>{x/=255;return x<=.04045?x/12.92:Math.Pow((x+.055)/1.055,2.4);};return .2126*f(c.R)+.7152*f(c.G)+.0722*f(c.B);}
  internal static double Contrast(Color a,Color b){double x=Light(a),y=Light(b);return (Math.Max(x,y)+.05)/(Math.Min(x,y)+.05);}
  internal static Color Ink(Color background){return Light(background)>.179?Color.Black:Color.White;}
  internal static void Attach(Control c){if(!attached.Add(c))return;c.Disposed+=delegate{attached.Remove(c);};c.BackColorChanged+=delegate{Apply(c);};c.ForeColorChanged+=delegate{Apply(c);};c.EnabledChanged+=delegate{Apply(c);c.Invalidate();};c.ParentChanged+=delegate{Apply(c);};
   var b=c as Button;if(b!=null){b.UseVisualStyleBackColor=false;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=1;b.FlatAppearance.BorderColor=Color.Gray;b.FlatAppearance.MouseOverBackColor=b.BackColor;b.FlatAppearance.MouseDownBackColor=ControlPaint.Light(b.BackColor);
    b.Paint+=delegate(object sender,PaintEventArgs e){if(b.Enabled||string.IsNullOrEmpty(b.Text))return;var rect=b.ClientRectangle;rect.Inflate(-4,-3);using(var fill=new SolidBrush(b.BackColor))e.Graphics.FillRectangle(fill,rect);TextRenderer.DrawText(e.Graphics,b.Text,b.Font,rect,Ink(b.BackColor),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.WordBreak);};
   }var check=c as CheckBox;if(check!=null){check.Paint+=delegate(object sender,PaintEventArgs e){if(check.Enabled)return;var rect=check.ClientRectangle;bool button=check.Appearance==Appearance.Button;if(button)rect.Inflate(-4,-3);else{rect.X+=20;rect.Width-=20;}using(var fill=new SolidBrush(check.BackColor))e.Graphics.FillRectangle(fill,rect);TextRenderer.DrawText(e.Graphics,check.Text,check.Font,rect,Ink(check.BackColor),TextFormatFlags.VerticalCenter|(button?TextFormatFlags.HorizontalCenter:TextFormatFlags.Left));};}Apply(c);
  }
  internal static void Apply(Control c){if(changing||c.IsDisposed)return;changing=true;try{if(c is Label||c is ButtonBase||c is GroupBox||c is TextBoxBase||c is ListControl||c is UpDownBase||c is TabPage){Color bg=c.BackColor;if(bg.A<255&&c.Parent!=null)bg=c.Parent.BackColor;if(Contrast(c.ForeColor,bg)<4.5)c.ForeColor=Ink(bg);}var grid=c as DataGridView;if(grid!=null){grid.DefaultCellStyle.BackColor=SystemColors.Window;grid.DefaultCellStyle.ForeColor=SystemColors.WindowText;grid.ColumnHeadersDefaultCellStyle.BackColor=SystemColors.Control;grid.ColumnHeadersDefaultCellStyle.ForeColor=SystemColors.ControlText;}}finally{changing=false;}}
 }
}
