using System;using System.Linq;using System.Drawing;using System.Drawing.Drawing2D;using System.Windows.Forms;
namespace Synkoz {
 sealed partial class TextRunR12 {
  System.Collections.Generic.Dictionary<Cc936,Cc936> rollAnchorsR71;
  double RollStartR71(Cue cue){if(cue.CC==null)return cue.Start;if(rollAnchorsR71==null){rollAnchorsR71=new System.Collections.Generic.Dictionary<Cc936,Cc936>();Cc936 previous=null,anchor=null;foreach(var c in starts){if(previous==null||c.Number!=previous.Number||c.Channel!=previous.Channel||c.Track940!=previous.Track940||c.Value!=previous.Value)anchor=c;rollAnchorsR71[c]=anchor;previous=c;}}Cc936 a;return rollAnchorsR71.TryGetValue(cue.CC,out a)?a.Time:cue.Start;}
  internal double RollProgressR71(double time){var cue=At(time-fx.OffsetMs941/1000);return cue==null?1:Math.Max(0,Math.Min(1,(time-fx.OffsetMs941/1000-RollStartR71(cue))/text.RollSecondsR71));}
  bool DrawRollR71(Graphics g,int width,int height,double t,Cue cue,string value,double size,double stroke,double x,double y,Color fill,Color outline,double alpha){
   if(!text.MechanicalR71||text.Content!=TextContentR12.Valeur_directe&&!text.TransportCounter81)return false;
   double start=text.TransportCounter81?Transport81.Transition(transportModel81,t):RollStartR71(cue);var previous=At(start-1e-7);string old=previous==null?value:Content(previous,start-1e-7);double p=Math.Max(0,Math.Min(1,(t-start)/text.RollSecondsR71));p=p*p*(3-2*p);
   int length=Math.Max(old.Length,value.Length);old=old.PadLeft(length);value=value.PadLeft(length);float em=(float)(size*height/1080),cell=em*.68f,row=em*1.4f,line=(float)(stroke*height/1080);
   var state=g.Save();try{g.SmoothingMode=SmoothingMode.AntiAlias;g.TranslateTransform((float)(width*x/100),(float)(height*y/100));g.RotateTransform((float)fx.PlacementAngleR19);g.ScaleTransform((float)text.StretchXR2,(float)text.StretchYR2);fill=Color.FromArgb((int)(fill.A*alpha),fill);outline=Color.FromArgb((int)(outline.A*alpha),outline);
    for(int i=0;i<length;i++){float left=(i-length/2f)*cell;var clip=g.Save();g.SetClip(new RectangleF(left,-row/2,cell,row),CombineMode.Intersect);bool roll=p<1&&old[i]!=value[i]&&(char.IsDigit(old[i])||char.IsDigit(value[i]));if(roll){RollGlyphR71(g,old[i],left,cell,-(float)p*row,em,line,fill,outline);RollGlyphR71(g,value[i],left,cell,(1-(float)p)*row,em,line,fill,outline);}else RollGlyphR71(g,value[i],left,cell,0,em,line,fill,outline);g.Restore(clip);}
   }finally{g.Restore(state);}return true;
  }
  void RollGlyphR71(Graphics g,char c,float left,float cell,float dy,float em,float line,Color fill,Color outline){if(c==' ')return;using(var path=new GraphicsPath()){var style=(FontStyle)text.FontStyle;if(!family.IsStyleAvailable(style))style=FontStyle.Regular;path.AddString(c.ToString(),family,(int)style,em,PointF.Empty,StringFormat.GenericTypographic);var b=path.GetBounds();using(var shift=new Matrix()){shift.Translate(left+(cell-b.Width)/2-b.X,dy-b.Y-b.Height/2);path.Transform(shift);}if(line>0)using(var pen=new Pen(outline,line*2)){pen.LineJoin=LineJoin.Round;g.DrawPath(pen,path);}using(var brush=new SolidBrush(fill))g.FillPath(brush,path);}}
 }
 public sealed partial class EffectsForm936 {
  void MechanicalFieldsR71(Effect936 e){var t=e.TextR12;if(t.Content!=TextContentR12.Valeur_directe&&t.Content!=TextContentR12.Position_musicale)return;if(t.Content==TextContentR12.Position_musicale)Check("Mesures seules — transport MIDI",t.TransportCounter81,v=>{t.TransportCounter81=v;ShowEffect();});Check("Compteur mécanique — chiffres défilants",t.MechanicalR71,v=>{t.MechanicalR71=v;ShowEffect();});if(t.MechanicalR71){Number("Défilement des chiffres (s)",t.RollSecondsR71,.02m,10,v=>t.RollSecondsR71=v,2);editor.Controls.Add(new Label{AutoSize=true,MaximumSize=new Size(700,0),Text="Chaque chiffre modifié défile verticalement vers sa nouvelle valeur. À privilégier pour des valeurs lentes, notamment le timelapse MIDI."});}}
 }
}
