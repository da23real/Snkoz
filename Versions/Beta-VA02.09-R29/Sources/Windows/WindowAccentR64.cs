using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace Synkoz {
 internal static class WindowAccentR64 {
  [DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr window,int attribute,ref int value,int size);
  internal static void Apply(Form window){
   if(!Synkoz.Language945.SourceR15(window).Contains("Échap pour annuler"))window.Text+=" — Échap pour annuler";
   Action paint=()=>{try{int color=ColorTranslator.ToWin32(Color.FromArgb(48,76,106));int result=DwmSetWindowAttribute(window.Handle,35,ref color,4);if(result<0)LogR9.Write("Couleur de sous-fenêtre non prise en charge : "+result);int text=ColorTranslator.ToWin32(Color.White);DwmSetWindowAttribute(window.Handle,36,ref text,4);}catch(Exception ex){LogR9.Write("Couleur de sous-fenêtre : "+ex.Message);}};
   window.HandleCreated+=delegate{paint();};if(window.IsHandleCreated)paint();
  }
 }
}
