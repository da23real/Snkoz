using System;using System.Linq;using System.Windows.Forms;
namespace Synkoz {
 internal static class DialogsR15 {
  internal static DialogResult Show(dynamic dialog,IWin32Window owner=null){var file=dialog as FileDialog;if(file!=null){file.Title=Language945.T(file.Title);var pieces=file.Filter.Split('|');for(int i=0;i<pieces.Length;i+=2)pieces[i]=Language945.T(pieces[i]);file.Filter=string.Join("|",pieces);}var form=dialog as Form;if(form!=null)Language945.Apply(form);return owner==null?dialog.ShowDialog():dialog.ShowDialog(owner);}
 }
 internal static class MessageR15 {
  public static DialogResult Show(string text){return MessageBox.Show(Language945.T(text));}
  public static DialogResult Show(string text,string caption){return MessageBox.Show(Language945.T(text),Language945.T(caption));}
  public static DialogResult Show(string text,string caption,MessageBoxButtons buttons){return MessageBox.Show(Language945.T(text),Language945.T(caption),buttons);}
  public static DialogResult Show(string text,string caption,MessageBoxButtons buttons,MessageBoxIcon icon){return MessageBox.Show(Language945.T(text),Language945.T(caption),buttons,icon);}
  public static DialogResult Show(string text,string caption,MessageBoxButtons buttons,MessageBoxIcon icon,MessageBoxDefaultButton def){return MessageBox.Show(Language945.T(text),Language945.T(caption),buttons,icon,def);}
  public static DialogResult Show(IWin32Window owner,string text){return MessageBox.Show(owner,Language945.T(text));}
  public static DialogResult Show(IWin32Window owner,string text,string caption){return MessageBox.Show(owner,Language945.T(text),Language945.T(caption));}
  public static DialogResult Show(IWin32Window owner,string text,string caption,MessageBoxButtons buttons){return MessageBox.Show(owner,Language945.T(text),Language945.T(caption),buttons);}
  public static DialogResult Show(IWin32Window owner,string text,string caption,MessageBoxButtons buttons,MessageBoxIcon icon){return MessageBox.Show(owner,Language945.T(text),Language945.T(caption),buttons,icon);}
  public static DialogResult Show(IWin32Window owner,string text,string caption,MessageBoxButtons buttons,MessageBoxIcon icon,MessageBoxDefaultButton def){return MessageBox.Show(owner,Language945.T(text),Language945.T(caption),buttons,icon,def);}
 }
 internal sealed class ContextMenuR15:ContextMenuStrip {internal ContextMenuR15(){Opening+=delegate{Language945.Menu(this);};}}
}
