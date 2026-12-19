using System;using System.Drawing;using System.Linq;using System.Windows.Forms;
namespace Synkoz {
 // Live Tee adapter for the existing montage curve editor and its double-buffered surface.
 internal sealed partial class AutomationCurveR61 {
  Atn205 atn205;Action<string> send205;bool suppressClose205;double begin205,end205;Atn205.Point drag205;Point mouse205;bool moved205;
  internal AutomationCurveR61(Atn205 state,Action<string> send){atn205=state;send205=send;Text=state.Title;Size=new Size(1050,620);StartPosition=FormStartPosition.CenterParent;AutoScaleMode=AutoScaleMode.None;
   surface=new Curve{Dock=DockStyle.Fill,BackColor=Color.FromArgb(27,29,33),ForeColor=Color.White};Controls.Add(surface);
   begin205=0;end205=Math.Max(1536,Math.Min(state.End,state.Points.Count==0?1536:state.Points.Last().Tick+384));
   var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=78,AutoScroll=true};Controls.Add(bar);
   Action<string,Action> button=(text,action)=>{var b=new Synkoz.RoundedButtonR15{Text=text,AutoSize=true};b.Click+=delegate{action();};bar.Controls.Add(b);};
   button("Courbe précédente",()=>send205("ATN,PREVIOUS"));button("Courbe suivante",()=>send205("ATN,NEXT"));button("Annuler",()=>Edit205("UNDO"));button("Abandonner les modifications",()=>Edit205("CANCEL"));button("Supprimer",()=>Edit205("DELETE"));button("Valider",()=>Edit205("COMMIT"));button("Vue entière",()=>{begin205=0;end205=state.End;surface.Invalidate();});
   foreach(int key in new[]{6,7,8,9,12,13}){int k=key;string name=k==6?"Double croche":k==7?"Tick":k==8?"10":k==9?"1":k==12?"Courbure":"Pivot";button(name+" −",()=>Edit205("TURN,"+k+",-1"));button(name+" +",()=>Edit205("TURN,"+k+",1"));}
   bar.Controls.Add(info);Controls.Add(new Label{Dock=DockStyle.Bottom,Height=40,Text="Clic dans la courbe : ajouter un point · clic sur un point : sélectionner/désélectionner · glisser : déplacer\nMolette : zoom · Maj + molette : déplacement horizontal · valeurs = écarts après PLX · Valider pour entendre les modifications"});
   surface.Paint+=(o,e)=>DrawAtn205(e.Graphics);surface.MouseDown+=(o,e)=>{if(!state.Ready||state.Lane<0||!Area.Contains(e.Location))return;surface.Focus();drag205=Nearest205(e.Location);mouse205=e.Location;moved205=false;if(e.Button==MouseButtons.Right){if(drag205!=null)Edit205("REMOVE,"+drag205.Id);drag205=null;return;}if(e.Button!=MouseButtons.Left)return;if(drag205==null)Edit205("ADD,"+Tick205(e.X)+","+Offset205(e.Y));else surface.Capture=true;};
   surface.MouseMove+=(o,e)=>{info.Text=(Tick205(e.X)/1536.0+1).ToString("0.###")+" mes. · "+Offset205(e.Y);if(drag205!=null&&Math.Abs(e.X-mouse205.X)+Math.Abs(e.Y-mouse205.Y)>4)moved205=true;};
   surface.MouseUp+=(o,e)=>{var p=drag205;drag205=null;surface.Capture=false;if(p==null||e.Button!=MouseButtons.Left)return;if(moved205)Edit205("SET,"+p.Id+","+Tick205(e.X)+","+Offset205(e.Y));else Edit205("SELECT,"+p.Id);};
   surface.MouseWheel+=(o,e)=>{double span=end205-begin205;if((ModifierKeys&Keys.Shift)!=0){begin205=Math.Max(0,Math.Min(Math.Max(0,state.End-span),begin205+span*(e.Delta>0?-.15:.15)));end205=begin205+span;}else{double at=Tick205(e.X),f=(at-begin205)/span;span=Math.Max(24,Math.Min(state.End,span*(e.Delta>0?.75:4.0/3)));begin205=Math.Max(0,Math.Min(Math.Max(0,state.End-span),at-f*span));end205=begin205+span;}surface.Invalidate();};
   state.Changed+=Refresh205;FormClosed+=delegate{state.Changed-=Refresh205;if(!suppressClose205)send205("ATN,CLOSE");};Refresh205();
  }
  internal void CloseFromTee205(){suppressClose205=true;Close();}
  void Edit205(string command){if(!atn205.Ready||atn205.Lane<0)return;send205(atn205.Edit(command));atn205.Ready=false;}
  void Refresh205(){if(IsDisposed)return;Text=atn205.Title;info.Text=atn205.Lane<0?"Maintenir ATN et tourner le paramètre à créer":atn205.Ready?atn205.Points.Count+" points · "+atn205.Points.Count(p=>p.Selected)+" sélectionnés":"Synchronisation…";surface.Invalidate();}
  float AtX205(long t){return Area.Left+(float)((t-begin205)/Math.Max(1,end205-begin205)*Area.Width);}int Range205{get{return Math.Max(1,atn205.Maximum-atn205.Minimum);}}
  float AtY205(double v){return Area.Top+(float)((Range205-v)*Area.Height/(Range205*2.0));}
  long Tick205(int x){return Math.Max(0,Math.Min(atn205.End,(long)Math.Round(begin205+(x-Area.Left)*(end205-begin205)/Area.Width)));}
  int Offset205(int y){return Math.Max(-Range205,Math.Min(Range205,(int)Math.Round(Range205-(y-Area.Top)*Range205*2.0/Area.Height)));}
  Atn205.Point Nearest205(Point p){return atn205.Points.Where(q=>Math.Abs(AtX205(q.Tick)-p.X)<=9&&Math.Abs(AtY205(q.Value)-p.Y)<=9).OrderBy(q=>Math.Abs(AtX205(q.Tick)-p.X)+Math.Abs(AtY205(q.Value)-p.Y)).FirstOrDefault();}
  void DrawAtn205(Graphics g){var a=Area;using(var pen=new Pen(Color.FromArgb(65,65,65))){for(int i=0;i<=4;i++){int v=(int)Math.Round(Range205*(1-i*.5));float y=AtY205(v);g.DrawLine(pen,a.Left,y,a.Right,y);g.DrawString(v.ToString(),Font,Brushes.White,2,y-7);}for(int i=0;i<=8;i++){long t=(long)(begin205+(end205-begin205)*i/8);float x=AtX205(t);g.DrawLine(pen,x,a.Top,x,a.Bottom);g.DrawString((t/1536.0+1).ToString("0.##"),Font,Brushes.White,x-10,a.Bottom+8);}}
   var save=g.Save();g.SetClip(a);using(var pen=new Pen(Color.DeepSkyBlue,2)){var points=atn205.Points;for(int i=0;i<points.Count;i++){var p=points[i];if(i+1<points.Count){var q=points[i+1];float x0=AtX205(p.Tick),x1=AtX205(q.Tick);if(x1>=a.Left&&x0<=a.Right){float prevX=Math.Max(a.Left,x0),prevY=AtY205(p.Value+(q.Value-p.Value)*Atn205.Shape((prevX-x0)/Math.Max(1e-8,x1-x0),p.Bend,p.Pivot));for(float x=prevX+2;x<=Math.Min(a.Right,x1)+2;x+=2){float next=Math.Min(x,Math.Min(a.Right,x1));float y=AtY205(p.Value+(q.Value-p.Value)*Atn205.Shape((next-x0)/Math.Max(1e-8,x1-x0),p.Bend,p.Pivot));g.DrawLine(pen,prevX,prevY,next,y);prevX=next;prevY=y;}}}else g.DrawLine(pen,AtX205(p.Tick),AtY205(p.Value),a.Right,AtY205(p.Value));g.FillEllipse(p.Selected?Brushes.Lime:Brushes.Orange,AtX205(p.Tick)-4,AtY205(p.Value)-4,8,8);}}g.Restore(save);
  }
 }
}
