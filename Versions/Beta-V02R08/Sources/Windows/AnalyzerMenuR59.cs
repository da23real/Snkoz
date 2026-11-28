using System;using System.Linq;using System.Windows.Forms;
namespace UrbanKaoz.DisplayRecorder {
 partial class MainForm {
  readonly ToolStripMenuItem analyzerEditR59=new ToolStripMenuItem("Éditer");
  void InstallAnalyzerMenuR59(MenuStrip menu){EnsureAnalyzerMenuR59(menu);}
  internal void EnsureAnalyzerMenuR59(MenuStrip menu){
   var edit=menu.Items.OfType<ToolStripMenuItem>().FirstOrDefault(x=>x.Text.Replace("&","")=="Éditer"||x.Text.Replace("&","")=="Edit");
   if(edit==null){edit=analyzerEditR59;menu.Items.Add(edit);}
   if(!edit.DropDownItems.Cast<ToolStripItem>().Any(x=>x.Name=="AnalyzerR59")){
    var item=new ToolStripMenuItem("MIDI analyser"){Name="AnalyzerR59"};item.Click+=delegate{tabs933.SelectedIndex=3;};if(edit.DropDownItems.Count>0&&!(edit.DropDownItems[edit.DropDownItems.Count-1] is ToolStripSeparator))edit.DropDownItems.Add(new ToolStripSeparator());edit.DropDownItems.Add(item);
   }
  }
 }
}
