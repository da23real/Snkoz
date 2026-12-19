using System;using System.Drawing;using System.Windows.Forms;
namespace UrbanKaoz.DisplayRecorder {internal sealed partial class MainForm {
 Form debugWindow75;Surface debugSurface75;
 void OpenDebug75(bool graph){if(debugWindow75!=null){debugSurface75.GraphMode59=graph;debugSurface75.Invalidate();debugWindow75.Activate();return;}
 debugWindow75=new Form{Text="Snkoz · Debug",ClientSize=new Size(850,285),MinimumSize=new Size(700,260),StartPosition=FormStartPosition.CenterParent,BackColor=BackColor};
 debugSurface75=new Surface{Dock=DockStyle.Fill,DebugOnly75=true,GraphMode59=graph,Connected=surface.Connected,Send=Enqueue,Notice=Notice,Screens=surface.Screens};
 var button=new Synkoz.RoundedButtonR15{Text="Commandes / Courbes",ForeColor=Color.White,BackColor=Color.FromArgb(43,50,62),FlatStyle=FlatStyle.Flat,Dock=DockStyle.Top,Height=28};button.Click+=delegate{debugSurface75.GraphMode59=!debugSurface75.GraphMode59;debugSurface75.Invalidate();};debugWindow75.Controls.Add(debugSurface75);debugWindow75.Controls.Add(button);
 debugWindow75.FormClosed+=delegate{debugSurface75.ReleaseAll();debugSurface75=null;debugWindow75=null;};debugWindow75.Show(this);
 }
}}
