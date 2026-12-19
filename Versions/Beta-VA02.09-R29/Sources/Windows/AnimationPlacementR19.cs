namespace Synkoz {
 public sealed partial class EffectsForm936 {
  internal bool TryCopyAnimationPlacementR19(Effect936 e){
   string error;
   var owner=model!=null&&track>=0&&track<model.Tracks.Count?model.Tracks[track]:null;
   if(!ZoneClipboardR18.TryCopyPlacement(model,owner,draft,e,out error)){status.Text=error;return false;}
   status.Text="Placement copié comme zone.";
   return true;
  }
  internal bool TryPasteAnimationPlacementR19(Effect936 e){
   string error;
   var owner=model!=null&&track>=0&&track<model.Tracks.Count?model.Tracks[track]:null;
   if(!ZoneClipboardR18.TryPastePlacement(model,owner,draft,e,out error)){status.Text=error;return false;}
   status.Text="Placement collé.";
   return true;
  }
 }
}
