using System;using System.IO;using System.Drawing;
namespace Synkoz {
 public sealed partial class Preview936 {
  public string CacheKeyR4;
  string cacheRootR28,cacheKindR28="Preview",cacheNameR28="Preview";internal Action CancelCompositionR28;
  internal void CacheContextR28(Montage model,string key,string kind,string name){cacheRootR28=PreviewStoreR28.Register(model);CacheKeyR4=key;cacheKindR28=kind;cacheNameR28=name;}
  void CacheTrackR28(Montage model,int track){var t=model.Tracks[track];bool table=cacheKindR28=="Tableau";CacheContextR28(model,table?CacheKeyR4:"track:"+t.SourceKey15,table?"Tableau":"Piste",table?"Tableau — "+Sources936.Label(t):Sources936.Label(t));}
  bool CachedFolderR4(){if(folder==null)return false;string kind=Path.GetDirectoryName(folder),cache=kind==null?null:Path.GetDirectoryName(kind),root=cache==null?null:Path.GetDirectoryName(cache);return root!=null&&Path.GetFileName(cache)=="Cache"&&PreviewStoreR28.Entries(root).Exists(e=>string.Equals(Path.GetDirectoryName(e.Path),folder,StringComparison.OrdinalIgnoreCase));}
  void RememberR4(){if(cacheRootR28==null||string.IsNullOrEmpty(CacheKeyR4)||string.IsNullOrEmpty(renderedR9))return;PreviewStoreR28.Commit(cacheRootR28,CacheKeyR4,cacheKindR28,cacheNameR28,renderedR9,timelineOrigin,duration);}
  internal void CommitCompositionR28(string path,double origin,double length){PreviewStoreR28.Commit(cacheRootR28,CacheKeyR4,cacheKindR28,cacheNameR28,path,origin,length);}
  public bool ReopenR4(Montage model){if(rendering||string.IsNullOrEmpty(CacheKeyR4))return false;if(cacheRootR28==null)cacheRootR28=PreviewStoreR28.Register(model);var item=PreviewStoreR28.Latest(cacheRootR28,CacheKeyR4);if(item==null)return false;OpenExternalR21(item.Path,model,item.Origin,item.Duration);folder=Path.GetDirectoryName(item.Path);if(CompositionModeR26)CompositionCursorR26=item.Origin;ControlPlayer(()=>player.Pause());status.Text="Dernier preview calculé — Actualiser pour appliquer les modifications.";return true;}
  internal void CancelStateR28(bool active){cancelButton.Enabled=active;cancelButton.UseVisualStyleBackColor=!active;cancelButton.BackColor=active?Color.Red:SystemColors.Control;cancelButton.AccessibleName=active?"Annuler le rendu":"Annuler le rendu (aucun calcul)";}
 }
}



