using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
namespace Synkoz {
 public enum WaterModeR41 { Flaque,Vitre,Pluie }
 public enum WaterRegionR41 { Toute_image,Intérieur,Extérieur }
 public enum StarModeR41 { Étoiles,Paillettes,Zones_claires }
 public sealed class NatureSettingsR41 {
  public WaterModeR41 Mode;public WaterRegionR41 Region;public StarModeR41 Stars;
  public bool Bounce,Velocity;public int Count=24,Color=System.Drawing.Color.FromArgb(210,235,255).ToArgb();
  public double Size=1,Life=.25,Fall=.25,Speed=30,Spacing=7,Direction,Spread=70;
 }
 public sealed partial class Effect936 {public NatureSettingsR41 Nature41=new NatureSettingsR41();public int LegacyAxisR41;public bool NewMovementR41;}
 static class NatureR41 {
  internal static void New(Effect936 e){e.LegacyAxisR41=0;if(e.Kind==EffectKind936.Mouvement){e.NewMovementR41=true;e.MoveXR19.Min=e.MoveYR19.Min=-100;e.MoveXR19.Max=e.MoveYR19.Max=100;e.MoveAmplitudeXR19=e.MoveAmplitudeYR19=0;}if(IsNature(e)){e.MoveXR19.Min=e.MoveYR19.Min=0;e.MoveXR19.Max=e.MoveYR19.Max=100;}}
  internal static bool IsNature(Effect936 e){return e.Kind==EffectKind936.Eau_Pluie||e.Kind==EffectKind936.Scintillement_étoilé;}
  internal static void Migrate(Effect936 e){if(e.Kind==EffectKind936.Déplacement_X||e.Kind==EffectKind936.Déplacement_Y){e.LegacyAxisR41=e.Kind==EffectKind936.Déplacement_X?1:2;e.Kind=EffectKind936.Mouvement;e.MoveAmplitudeXR19=e.MoveAmplitudeYR19=0;}}
  internal static void Validate(Effect936 e){Migrate(e);var n=e.Nature41;if(n==null||!Enum.IsDefined(typeof(WaterModeR41),n.Mode)||!Enum.IsDefined(typeof(WaterRegionR41),n.Region)||!Enum.IsDefined(typeof(StarModeR41),n.Stars)||e.LegacyAxisR41<0||e.LegacyAxisR41>2)throw new Exception("Réglages eau/lumière ou mouvement invalides.");double[] values={n.Size,n.Life,n.Fall,n.Speed,n.Spacing,n.Direction,n.Spread};if(values.Any(v=>double.IsNaN(v)||double.IsInfinity(v))||n.Count<1||n.Count>128||n.Size<.1||n.Size>10||n.Life<1.0/96||n.Life>64||n.Fall<1.0/96||n.Fall>16||n.Speed<1||n.Speed>200||n.Spacing<1||n.Spacing>30||Math.Abs(n.Direction)>80||n.Spread<0||n.Spread>100)throw new Exception("Réglages eau/lumière hors limites.");}
 }
 public sealed partial class EffectsForm936 {
  void LegacyMovementFieldsR41(Effect936 e){section15="Paramètres";editor.Controls.Add(new Label{AutoSize=true,Text="Ancien déplacement "+(e.LegacyAxisR41==1?"X":"Y")+" : commande et calcul conservés."});
   if(editingGraph15==null){ChannelsR9(e);NoteChoiceR15(e);var trigger=Combo(new object[]{TriggerKind936.Note,TriggerKind936.CC,TriggerKind936.Début_mesure,TriggerKind936.CC_As_note},e.Trigger);trigger.SelectedIndexChanged+=delegate{e.Trigger=(TriggerKind936)trigger.SelectedItem;QueueRefresh938(list.SelectedIndex);};Field("Déclencheur",trigger);if(e.Trigger==TriggerKind936.CC)CcChoiceR14("Numéro CC",e,e.CC,v=>e.CC=v);DriverFieldsA01(e);}
   BindingFields15("Amplitude",e.Amplitude15);Number("Amplitude de l’ancien axe (%)",e.Amount,-100,100,v=>e.Amount=v,2,e,"Amount");Number("Valeur à 0",e.At0,-100,100,v=>e.At0=v,2,e,"At0");Number("Valeur à 127",e.At127,-100,100,v=>e.At127=v,2,e,"At127");var duration=Combo(Enum.GetValues(typeof(Length936)).Cast<object>().ToArray(),e.Length);duration.SelectedIndexChanged+=delegate{e.Length=(Length936)duration.SelectedItem;};Field("Durée musicale",duration);Envelope(e);
   bool x=e.LegacyAxisR41==2;Number("Amplitude "+(x?"X":"Y")+" (%)",x?e.MoveAmplitudeXR19:e.MoveAmplitudeYR19,-1000,1000,v=>{if(x)e.MoveAmplitudeXR19=v;else e.MoveAmplitudeYR19=v;});if(editingGraph15!=null)MidiBindingFieldsR4("Mouvement "+(x?"X":"Y"),x?e.MoveXR19:e.MoveYR19);
  }
  void NatureFieldsR41(Effect936 e){if(!NatureR41.IsNature(e))return;var n=e.Nature41;section15="Paramètres";
   if(e.Kind==EffectKind936.Eau_Pluie){var mode=Combo(Enum.GetValues(typeof(WaterModeR41)).Cast<object>().ToArray(),n.Mode);mode.SelectedIndexChanged+=delegate{n.Mode=(WaterModeR41)mode.SelectedItem;QueueRefresh938(list.SelectedIndex);};Field("Comportement de l’eau",mode);
    Number("Point d’impact X (%)",e.X,0,100,v=>e.X=v,2,e,"X");Number("Point d’impact Y (%)",e.Y,0,100,v=>e.Y=v,2,e,"Y");
    if(editingGraph15!=null){MidiBindingFieldsR4("Position X",e.MoveXR19);MidiBindingFieldsR4("Position Y",e.MoveYR19);}
    Number("Dispersion pluie / vitre (%)",n.Spread,0,100,v=>n.Spread=v,2,n,"Spread");Number("Direction de chute (°)",n.Direction,-80,80,v=>n.Direction=v,1,n,"Direction");
    Field("Durée de chute",MusicalTimeR11.BeatsEditor(n.Fall,1.0/96,16,v=>n.Fall=v));Number("Propagation / glissement (%)",n.Speed,1,200,v=>n.Speed=v,1,n,"Speed");Number("Espacement des rides (%)",n.Spacing,1,30,v=>n.Spacing=v,1,n,"Spacing");
    var region=Combo(Enum.GetValues(typeof(WaterRegionR41)).Cast<object>().ToArray(),n.Region);region.SelectedIndexChanged+=delegate{n.Region=(WaterRegionR41)region.SelectedItem;};Field("Zone de visibilité",region);Check("Rebondir sur le corps / la zone",n.Bounce,v=>n.Bounce=v);
   }else{var mode=Combo(Enum.GetValues(typeof(StarModeR41)).Cast<object>().ToArray(),n.Stars);mode.SelectedIndexChanged+=delegate{n.Stars=(StarModeR41)mode.SelectedItem;};Field("Aspect du scintillement",mode);}
   Number("Quantité",n.Count,1,128,v=>n.Count=(int)v,0,n,"Count");Number("Taille des éclats / gouttes (%)",n.Size,.1m,10,v=>n.Size=v,2,n,"Size");Field("Durée des éclats / ondulations",MusicalTimeR11.BeatsEditor(n.Life,1.0/96,64,v=>n.Life=v));Check("Vélocité → force de l’impact / éclat",n.Velocity,v=>n.Velocity=v);
   var color=new Button{Text="Couleur…",AutoSize=true,BackColor=Color.FromArgb(n.Color)};color.Click+=delegate{using(var d=new ColorDialog{Color=Color.FromArgb(n.Color)})if(d.ShowDialog(this)==DialogResult.OK){n.Color=d.Color.ToArgb();color.BackColor=d.Color;}};Field("Couleur",color);
  }
 }
 sealed class ParticleR41 {internal double Age,X,Y,Power,Seed;internal int Copies=1;}
 sealed partial class EffectRun936 {
  internal byte[] BodyR41;internal bool ConnectedR41;
  internal double AxisInputR41(Binding15 binding,double time){double t=time-Fx.OffsetMs941/1000;if(binding.MidiR4.Kind!="Note")return MidiBoundR4(binding,t,0);List<GraphEvent15> data;if(!BindingEventsR4.TryGetValue(binding,out data))return 0;var ev=CcAtR14(data,t);if(ev==null)return 0;double length=Music936.Length(Fx.Length),age=MusicalBeat(t)-MusicalBeat(ev.Time);if(age<0||age>=length)return 0;double phase=age/length,attack=Fx.Attack/100,release=Fx.Release/100,envelope=attack>0&&phase<attack?phase/attack:release>0&&phase>1-release?(1-phase)/release:1;return MidiR4.Map(binding,ev,0)*envelope;}
  internal double MovementAxisR41(bool x,double time){if(Fx.LegacyAxisR41==(x?1:2))return ConnectedR41&&CurrentGraphEvent15==null?0:Value(time)*AttenuationR9;if(Fx.NewMovementR41){double amplitude=x?Fx.MoveAmplitudeXR19:Fx.MoveAmplitudeYR19;var b=x?Fx.MoveXR19:Fx.MoveYR19;return ((x?Fx.MoveCenterXR19:Fx.MoveCenterYR19)+(b.MidiR4==null?amplitude*GraphEnvelope15:amplitude*AxisInputR41(b,time)/100))*AttenuationR9;}return MovementR19(x?Fx.MoveXR19:Fx.MoveYR19,x?Fx.MoveCenterXR19:Fx.MoveCenterYR19,x?Fx.MoveAmplitudeXR19:Fx.MoveAmplitudeYR19,time);}
  internal List<ParticleR41> ParticlesR41(double time){var n=Fx.Nature41;double t=time-Fx.OffsetMs941/1000,beat=MusicalBeat(t),life=n.Life+(Fx.Kind==EffectKind936.Scintillement_étoilé?0:n.Fall);var result=new List<ParticleR41>();
   Action<double,int,double> add=(birth,id,velocity)=>{double age=beat-MusicalBeat(birth);if(age<0||age>life)return;double x=MidiBoundR4(Fx.MoveXR19,birth+Fx.OffsetMs941/1000,Fx.X),y=MidiBoundR4(Fx.MoveYR19,birth+Fx.OffsetMs941/1000,Fx.Y);result.Add(new ParticleR41{Age=age,X=Math.Max(0,Math.Min(100,x))/100,Y=Math.Max(0,Math.Min(100,y))/100,Power=n.Velocity?Math.Max(0,velocity)/127:1,Seed=id});};
   // Evaluate only recent events. No frame-dependent simulation state or replay history.
   if(notes.Length>0&&Fx.Trigger!=TriggerKind936.CC){int lo=0,hi=notes.Length;while(lo<hi){int mid=(lo+hi)/2;if(notes[mid].Time<=t)lo=mid+1;else hi=mid;}for(int i=lo-1;i>=0&&result.Count<n.Count;i--){var note=notes[i];if(beat-MusicalBeat(note.Time)>life)break;add(note.Time,i,note.VelocityA01<0?127:note.VelocityA01);if(result.Count>0&&Fx.Kind==EffectKind936.Scintillement_étoilé)result[result.Count-1].Copies=n.Count;}}
   else if(!ConnectedR41||Fx.Trigger==TriggerKind936.CC||Fx.Trigger==TriggerKind936.Début_mesure){if(Fx.Trigger==TriggerKind936.CC&&ConnectedR41&&!HasValueA01(time))return result;double interval=life/n.Count;long last=(long)Math.Floor(beat/interval);for(int i=0;i<n.Count;i++){long index=last-i;if(index<0)continue;double birthBeat=index*interval;add(music.Available?music.Time(birthBeat):birthBeat/2,(int)(index%1000000),127);}}
   return result;
  }
 }
 static class NatureRenderR41 {
  sealed class WarpR41 {internal double X,Y,Radius,Size,Spacing,Strength;internal bool Lens;}
  static double Noise(double seed){double v=Math.Sin(seed*12.9898+78.233)*43758.5453;return v-Math.Floor(v);}
  static double Clamp(double v,double a,double b){return Math.Max(a,Math.Min(b,v));}
  static bool Inside(byte[] mask,double x,double y){return mask!=null&&x>=0&&x<1&&y>=0&&y<1&&mask[Math.Min(255,(int)(y*256))*256+Math.Min(255,(int)(x*256))]>=128;}
  internal static byte[] Obstacle(EffectRun936 run){byte[] zone=run.Fx.ZoneR8?ZoneMaskR8.Make(run.Fx):null,body=run.Fx.BodyMask?run.BodyR41:null;if(body==null)return zone;if(zone==null)return body;var both=new byte[65536];for(int i=0;i<both.Length;i++)both[i]=(byte)(body[i]*zone[i]/255);return both;}
  internal static Bitmap Apply(Bitmap source,EffectRun936 run,double time){var e=run.Fx;var n=e.Nature41;var particles=run.ParticlesR41(time);if(particles.Count==0)return source;double level=e.Amount;if(e.Amplitude15.MidiR4!=null)level=run.MidiBoundR4(e.Amplitude15,time,e.Amount);else if(run.CurrentGraphEvent15!=null&&run.CurrentGraphEvent15.Kind=="CC")level=run.Value(time);double power=Clamp(Math.Abs(level)*e.AmplitudeScaleR12/100*run.AttenuationR9/100,0,4);if(power<=0)return source;
   byte[] mask=Obstacle(run);Bitmap before=null;if(e.Kind==EffectKind936.Eau_Pluie&&(n.Region!=WaterRegionR41.Toute_image||e.BodyMask))before=(Bitmap)source.Clone();
   var warps=new List<WarpR41>();try{foreach(var p in particles){if(e.Kind==EffectKind936.Scintillement_étoilé){Stars(source,p,n,power);continue;}Water(source,p,n,mask,power,warps);}
    ApplyWarps(source,warps);if(before!=null){byte[] clip=mask;if(clip==null)clip=new byte[65536];else clip=(byte[])clip.Clone();if(n.Region==WaterRegionR41.Extérieur)for(int i=0;i<clip.Length;i++)clip[i]=(byte)(255-clip[i]);if(n.Region!=WaterRegionR41.Toute_image)PixelsR2.Blend(before,source,clip);}
    return source;
   }finally{if(before!=null)before.Dispose();}
  }
  static void Stars(Bitmap image,ParticleR41 p,NatureSettingsR41 n,double power){double phase=p.Age/n.Life,light=Math.Pow(Math.Sin(Math.PI*Clamp(phase,0,1)),2)*p.Power*power;if(light<.005)return;int count=p.Copies;using(var g=Graphics.FromImage(image)){g.SmoothingMode=SmoothingMode.AntiAlias;for(int i=0;i<count;i++){float x=(float)(Noise(p.Seed*31+i*3)*image.Width),y=(float)(Noise(p.Seed*47+i*3+1)*image.Height),r=(float)(image.Width*n.Size/100*(.4+Noise(p.Seed+i)));double brightness=1;
    // Bright-zone selection follows the current source image.
    if(n.Stars==StarModeR41.Zones_claires)brightness=LumaR41(image,(int)x,(int)y);
    int alpha=(int)Clamp(light*brightness*220,0,255);Color c=Color.FromArgb(alpha,Color.FromArgb(n.Color));using(var glow=new SolidBrush(Color.FromArgb(alpha/5,c)))g.FillEllipse(glow,x-r,y-r,r*2,r*2);using(var pen=new Pen(c,Math.Max(.7f,r/8))){g.DrawLine(pen,x-r,y,x+r,y);g.DrawLine(pen,x,y-r,x,y+r);if(n.Stars!=StarModeR41.Paillettes){g.DrawLine(pen,x-r*.45f,y-r*.45f,x+r*.45f,y+r*.45f);g.DrawLine(pen,x-r*.45f,y+r*.45f,x+r*.45f,y-r*.45f);}}using(var core=new SolidBrush(Color.FromArgb(alpha,Color.White)))g.FillEllipse(core,x-r*.12f,y-r*.12f,r*.24f,r*.24f);}}}
  static double LumaR41(Bitmap image,int x,int y){Color c=image.GetPixel(Math.Max(0,Math.Min(image.Width-1,x)),Math.Max(0,Math.Min(image.Height-1,y)));return Clamp((.2126*c.R+.7152*c.G+.0722*c.B-150)/105,0,1);}
  static void Water(Bitmap image,ParticleR41 p,NatureSettingsR41 n,byte[] mask,double power,List<WarpR41> warps){double targetX=p.X,targetY=p.Y;if(n.Mode!=WaterModeR41.Flaque)targetX=Clamp(targetX+(Noise(p.Seed)-.5)*n.Spread/100,0,1);if(n.Mode==WaterModeR41.Vitre)targetY=Clamp(targetY+(Noise(p.Seed+8)-.5)*n.Spread/100,0,1);if(n.Mode==WaterModeR41.Pluie)targetY=1.05;
   double drift=Math.Tan(n.Direction*Math.PI/180)*image.Height/image.Width,startX=targetX-drift*targetY,hitY=targetY;bool hit=false;
   if(n.Bounce&&mask!=null){bool previous=Inside(mask,startX,0);for(int i=1;i<=256;i++){double y=i/256.0,x=startX+drift*y;bool current=Inside(mask,x,y);if(current&&!previous){hitY=y;targetX=x;hit=true;break;}previous=current;}}
   double impact=n.Fall*(hit?hitY/Math.Max(.01,targetY):1),age=p.Age-impact,xp=targetX,yp=hitY;
   if(age<0){double ratio=Clamp(p.Age/Math.Max(.001,impact),0,1);yp=hitY*ratio*ratio;xp=startX+drift*yp;DrawDrop(image,xp,yp,n,power*p.Power,drift);return;}
   if(age>n.Life)return;double fade=Math.Pow(1-age/n.Life,2)*power*p.Power;
   if(hit){double u=age/n.Life;xp=targetX+(Noise(p.Seed+5)<.5?-1:1)*.15*u;yp=hitY-.25*4*u*(1-u);DrawDrop(image,xp,yp,n,fade,drift);return;}
   if(n.Mode==WaterModeR41.Pluie)return;
   if(n.Mode==WaterModeR41.Vitre){yp+=age*n.Speed/100;xp+=Math.Sin(age*3+p.Seed)*.003;warps.Add(new WarpR41{X=xp,Y=yp,Radius=image.Width*n.Size/100*2,Spacing=n.Spacing,Strength=fade,Lens=true});DrawDrop(image,xp,yp,n,fade,.08);using(var g=Graphics.FromImage(image))using(var pen=new Pen(Color.FromArgb((int)Clamp(fade*50,0,150),Color.FromArgb(n.Color)),Math.Max(1,(float)(image.Width*n.Size/300))))g.DrawLine(pen,(float)(targetX*image.Width),(float)(hitY*image.Height),(float)(xp*image.Width),(float)(yp*image.Height));}
   else{double radius=age*n.Speed*image.Width/100;warps.Add(new WarpR41{X=xp,Y=yp,Radius=radius,Size=n.Size,Spacing=n.Spacing,Strength=fade});}
  }
  static void DrawDrop(Bitmap image,double x,double y,NatureSettingsR41 n,double power,double drift){if(y<0||y>1.1)return;float px=(float)(x*image.Width),py=(float)(y*image.Height),r=(float)Math.Max(1,image.Width*n.Size/200);using(var g=Graphics.FromImage(image)){g.SmoothingMode=SmoothingMode.AntiAlias;using(var pen=new Pen(Color.FromArgb((int)Clamp(power*200,0,255),Color.FromArgb(n.Color)),r)){g.DrawLine(pen,px-(float)drift*r*3,py-r*4,px,py);}using(var b=new SolidBrush(Color.FromArgb((int)Clamp(power*220,0,255),Color.White)))g.FillEllipse(b,px-r/2,py-r/2,r,r);}}
  // Sum deformations on a bounded grid, then resample the image once per frame.
  static unsafe void ApplyWarps(Bitmap image,List<WarpR41> warps){if(warps.Count==0)return;int w=image.Width,h=image.Height,gw=Math.Min(320,w/4+1),gh=Math.Max(2,(int)Math.Ceiling(gw*h/(double)w));var dxs=new float[gw*gh];var dys=new float[gw*gh];double stepX=(w-1.0)/(gw-1),stepY=(h-1.0)/(gh-1);
   foreach(var wave in warps){if(wave.Radius<.5||wave.Strength<.001)continue;double cx=wave.X*w,cy=wave.Y*h,band=Math.Max(2,w*wave.Spacing/100),limit=wave.Lens?wave.Radius:wave.Radius+band;int left=Math.Max(0,(int)((cx-limit)/stepX)),right=Math.Min(gw-1,(int)Math.Ceiling((cx+limit)/stepX)),top=Math.Max(0,(int)((cy-limit)/stepY)),bottom=Math.Min(gh-1,(int)Math.Ceiling((cy+limit)/stepY));for(int y=top;y<=bottom;y++)for(int x=left;x<=right;x++){double dx=x*stepX-cx,dy=y*stepY-cy,d=Math.Sqrt(dx*dx+dy*dy);if(d<.01||d>limit)continue;double displacement=wave.Lens?(1-d/wave.Radius)*wave.Radius*.25*wave.Strength:Math.Sin((d-wave.Radius)/band*Math.PI*2)*Math.Exp(-Math.Abs(d-wave.Radius)/band)*w*wave.Size/500*wave.Strength;dxs[y*gw+x]+=(float)(dx/d*displacement);dys[y*gw+x]+=(float)(dy/d*displacement);}}
   using(var original=(Bitmap)image.Clone()){var rect=new Rectangle(0,0,w,h);var a=original.LockBits(rect,ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var b=image.LockBits(rect,ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);try{for(int y=0;y<h;y++){double gy=y/stepY;int iy=Math.Min(gh-2,(int)gy);float fy=(float)(gy-iy);for(int x=0;x<w;x++){double gx=x/stepX;int ix=Math.Min(gw-2,(int)gx),i=iy*gw+ix;float fx=(float)(gx-ix);double dx=(dxs[i]*(1-fx)+dxs[i+1]*fx)*(1-fy)+(dxs[i+gw]*(1-fx)+dxs[i+gw+1]*fx)*fy,dy=(dys[i]*(1-fx)+dys[i+1]*fx)*(1-fy)+(dys[i+gw]*(1-fx)+dys[i+gw+1]*fx)*fy;int sx=(int)Clamp(x+dx,0,w-1),sy=(int)Clamp(y+dy,0,h-1);byte* p=(byte*)a.Scan0+sy*a.Stride+sx*4,q=(byte*)b.Scan0+y*b.Stride+x*4;*(int*)q=*(int*)p;}}}finally{original.UnlockBits(a);image.UnlockBits(b);}}
  }
 }
}
