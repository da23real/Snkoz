using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Synkoz {
 internal static class WindowLayoutR11 {
  internal static void Restore(Form form,string key,Size fallback){
   try{
    if(form==null||!form.TopLevel)return;var prefs=Preferences936.Load();string raw;
    if(prefs.WindowLayoutsR11==null||!prefs.WindowLayoutsR11.TryGetValue(key,out raw))return;
    var parts=raw.Split('|');int x,y,w,h,state;
    if(parts.Length<5||!int.TryParse(parts[0],out x)||!int.TryParse(parts[1],out y)||!int.TryParse(parts[2],out w)||!int.TryParse(parts[3],out h)||!int.TryParse(parts[4],out state))return;
    if(w<200||h<150)return;var bounds=new Rectangle(x,y,w,h);
    if(!Screen.AllScreens.Any(s=>s.WorkingArea.IntersectsWith(bounds)))return;
    form.StartPosition=FormStartPosition.Manual;form.Bounds=bounds;
    if(state==1)form.WindowState=FormWindowState.Maximized;
   }catch(Exception ex){LogR9.Write(ex.ToString());}
  }
  internal static void Save(Form form,string key){
   try{
    if(form==null||form.IsDisposed||!form.TopLevel||form.WindowState==FormWindowState.Minimized)return;
    var bounds=form.WindowState==FormWindowState.Maximized?form.RestoreBounds:form.Bounds;
    if(bounds.Width<200||bounds.Height<150)return;var prefs=Preferences936.Load();
    if(prefs.WindowLayoutsR11==null)prefs.WindowLayoutsR11=new System.Collections.Generic.Dictionary<string,string>();
    prefs.WindowLayoutsR11[key]=bounds.X+"|"+bounds.Y+"|"+bounds.Width+"|"+bounds.Height+"|"+(form.WindowState==FormWindowState.Maximized?1:0);
    prefs.Save();
   }catch(Exception ex){LogR9.Write(ex.ToString());}
  }
 }
}
