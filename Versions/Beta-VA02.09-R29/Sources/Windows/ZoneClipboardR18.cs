using System;
using System.Collections.Generic;
using System.Linq;

namespace Synkoz {
 public sealed class ZoneClipR18 {
  public double X=50,Y=50,W=100,H=100,Angle;
  public bool Ellipse,Free,Invert,AngleValid,Keep,KeepValid;
  public double Feather;
  public List<ZonePointR20> Points=new List<ZonePointR20>();
 }

 public static class ZoneClipboardR18 {
  static ZoneClipR18 stored;

  public static bool Has{get{return stored!=null;}}
  public static bool Supports(Effect936 e){return e!=null&&e.Kind!=EffectKind936.Mute;}

  public static bool Copy(Effect936 e){
   if(!Supports(e)||!e.ZoneR8)return false;
   if(e.ZoneFreeR20&&(e.ZonePointsR20==null||e.ZonePointsR20.Count<3))return false;
   stored=new ZoneClipR18{X=e.ZoneXr8,Y=e.ZoneYr8,W=e.ZoneWr8,H=e.ZoneHr8,Ellipse=e.EllipseR8,Free=e.ZoneFreeR20,Invert=e.InvertR8,Feather=e.FeatherR8,Points=UiR2.Copy(e.ZonePointsR20??new List<ZonePointR20>())};
   return true;
  }

  public static bool Copy(GraphNode15 n){
   if(n==null||double.IsNaN(n.ZoneX)||double.IsNaN(n.ZoneY)||double.IsNaN(n.ZoneW)||double.IsNaN(n.ZoneH)||n.ZoneW<=0||n.ZoneH<=0)return false;
   if(n.ZoneFreeR20&&(n.ZonePointsR20==null||n.ZonePointsR20.Count<3))return false;
   stored=new ZoneClipR18{X=n.ZoneX+n.ZoneW/2,Y=n.ZoneY+n.ZoneH/2,W=n.ZoneW,H=n.ZoneH,Ellipse=n.ZoneEllipseR20,Free=n.ZoneFreeR20,Points=UiR2.Copy(n.ZonePointsR20??new List<ZonePointR20>())};
   return true;
  }

  public static bool Copy(PlacementR4 p){
   if(p==null||new[]{p.X,p.Y,p.Width,p.Height,p.AngleR19}.Any(v=>double.IsNaN(v)||double.IsInfinity(v))||p.Width<=0||p.Height<=0)return false;
   stored=new ZoneClipR18{X=p.X,Y=p.Y,W=p.Width,H=p.Height,Angle=p.AngleR19,AngleValid=true,Keep=p.Keep,KeepValid=true};
   return true;
  }

  public static bool Paste(Effect936 e){
   if(stored==null||!Supports(e))return false;
   e.ZoneR8=true;
   e.ZoneWr8=Range(stored.W,1,200);
   e.ZoneHr8=Range(stored.H,1,200);
   e.ZoneXr8=Range(stored.X,0,100);
   e.ZoneYr8=Range(stored.Y,0,100);
   e.ZoneFreeR20=stored.Free&&stored.Points!=null&&stored.Points.Count>=3;
   e.ZonePointsR20=e.ZoneFreeR20?UiR2.Copy(stored.Points):new List<ZonePointR20>();
   e.EllipseR8=stored.Ellipse&&!e.ZoneFreeR20;
   e.FeatherR8=Range(stored.Feather,0,100);
   e.InvertR8=stored.Invert;
   if(e.Kind==EffectKind936.Zoom||e.Kind==EffectKind936.Rotation||e.Kind==EffectKind936.Étirement_X||e.Kind==EffectKind936.Étirement_Y)e.CenterOnZoneR20=true;
   if(e.Kind==EffectKind936.Zoom){e.ZoomX=Range(stored.X,0,100);e.ZoomY=Range(stored.Y,0,100);}
   return true;
  }

  public static bool Paste(GraphNode15 n){
   if(stored==null||n==null)return false;
   n.ZoneW=Range(stored.W,1,200);
   n.ZoneH=Range(stored.H,1,200);
   n.ZoneX=Range(stored.X-n.ZoneW/2,0,100);
   n.ZoneY=Range(stored.Y-n.ZoneH/2,0,100);
   n.ZoneFreeR20=stored.Free&&stored.Points!=null&&stored.Points.Count>=3;
   n.ZonePointsR20=n.ZoneFreeR20?UiR2.Copy(stored.Points):new List<ZonePointR20>();
   n.ZoneEllipseR20=stored.Ellipse&&!n.ZoneFreeR20;
   n.ZoneMaskR20=null;
   return true;
  }

  public static bool Paste(PlacementR4 p){
   if(stored==null||p==null)return false;
   p.X=Range(stored.X,0,100);
   p.Y=Range(stored.Y,0,100);
   p.Width=Range(stored.W,.1,1000);
   p.Height=Range(stored.H,.1,1000);
   p.AngleR19=stored.AngleValid?WrapAngle(stored.Angle):0;
   p.Keep=stored.KeepValid&&stored.Keep;
   return true;
  }

  public static bool CopyPlacement(Effect936 e,double spriteWidth,double spriteHeight,double frameWidth,double frameHeight){
   if(e==null||spriteWidth<=0||spriteHeight<=0||frameWidth<=0||frameHeight<=0||e.Size<=0)return false;
   double width=e.Size;
   double height=e.Size*frameWidth/frameHeight*spriteHeight/spriteWidth*e.StretchYR2;
   double x=e.CenterPosition939?e.X:(100-width)*e.X/100+width/2;
   double y=e.CenterPosition939?e.Y:(100-height)*e.Y/100+height/2;
   stored=new ZoneClipR18{X=x,Y=y,W=width,H=height,Angle=e.PlacementAngleR19,AngleValid=true,Keep=false,KeepValid=false};
   return true;
  }

  public static bool PastePlacement(Effect936 e,double spriteWidth,double spriteHeight,double frameWidth,double frameHeight){
   if(stored==null||e==null||spriteWidth<=0||spriteHeight<=0||frameWidth<=0||frameHeight<=0)return false;
   double width=Range(stored.W,1,400);
   double height=Range(stored.H,.1,1000);
   e.CenterPosition939=true;
   e.X=Range(stored.X,-999,999);
   e.Y=Range(stored.Y,-999,999);
   e.Size=width;
   e.StretchYR2=Range(height/width*frameHeight/frameWidth*spriteWidth/spriteHeight,.1,5);
   e.PlacementAngleR19=stored.AngleValid?WrapAngle(stored.Angle):0;
   return true;
  }

  public static bool TryCopyPlacement(Montage m,Track track,TrackFx936 fx,Effect936 e,out string error){
   error=null;
   if(m==null||e==null){error="Placement absent.";return false;}
   try{
    using(var sprite=PlacementR2.SpriteR19(m,e)){
     if(sprite==null){error="Aucune image d’animation à mesurer.";return false;}
     double fw,fh;FrameSize15(track,fx,out fw,out fh);
     if(!CopyPlacement(e,sprite.Width,sprite.Height,fw,fh)){error="Placement vide.";return false;}
     return true;
    }
   }catch(Exception ex){error="Placement : "+ex.Message;return false;}
  }

  public static bool TryPastePlacement(Montage m,Track track,TrackFx936 fx,Effect936 e,out string error){
   error=null;
   if(stored==null){error="Aucune zone copiée.";return false;}
   if(m==null||e==null){error="Placement absent.";return false;}
   try{
    using(var sprite=PlacementR2.SpriteR19(m,e)){
     if(sprite==null){error="Aucune image d’animation à mesurer.";return false;}
     double fw,fh;FrameSize15(track,fx,out fw,out fh);
     if(!PastePlacement(e,sprite.Width,sprite.Height,fw,fh)){error="Placement impossible.";return false;}
     return true;
    }
   }catch(Exception ex){error="Placement : "+ex.Message;return false;}
  }

  static void FrameSize15(Track track,TrackFx936 fx,out double width,out double height){
   width=1920;height=1080;
   if(track!=null&&!string.IsNullOrWhiteSpace(track.CameraSize)){
    var parts=track.CameraSize.ToLowerInvariant().Split('x');
    double w,h;
    if(parts.Length==2&&double.TryParse(parts[0],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out w)&&double.TryParse(parts[1],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out h)&&w>0&&h>0){width=w;height=h;return;}
   }
   if(fx!=null&&fx.CanvasWidth>0&&fx.CanvasHeight>0){width=fx.CanvasWidth;height=fx.CanvasHeight;}
  }

  static double Range(double v,double min,double max){if(double.IsNaN(v)||double.IsInfinity(v))return Math.Max(min,Math.Min(max,0));return Math.Max(min,Math.Min(max,v));}
  static double WrapAngle(double a){if(double.IsNaN(a)||double.IsInfinity(a))return 0;a=(a+180)%360;if(a<0)a+=360;return a-180;}
 }
}
