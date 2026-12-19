using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Windows.Forms;using System.Globalization;using System.Text.RegularExpressions;using System.Web.Script.Serialization;
namespace Synkoz {
 public static class Language945 {
  public static string SettingsPathR15=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Snkoz","language.txt");
  internal static readonly string[] CodesR15={"fr","en","es","pt","id"};internal static readonly string[] NamesR15={"Français","English","Español","Português","Bahasa Indonesia"};
  public static bool Translating;static string current="fr";public static bool English{get{return current=="en";}}public static string CurrentR15{get{return current;}}
  static Dictionary<string,string> words=new Dictionary<string,string>();static readonly Dictionary<string,string> cache=new Dictionary<string,string>();static TranslationIndexR15 fragments;static bool started;static readonly Dictionary<string,Dictionary<string,string>> catalogCache=new Dictionary<string,Dictionary<string,string>>();static readonly Dictionary<string,TranslationIndexR15> regexCache=new Dictionary<string,TranslationIndexR15>();
  static readonly HashSet<Control> watched=new HashSet<Control>();static readonly HashSet<Form> forms=new HashSet<Form>();static readonly Dictionary<Control,string> originals=new Dictionary<Control,string>();sealed class OriginalR15 {internal string Text,Applied,Displayed;}static readonly System.Runtime.CompilerServices.ConditionalWeakTable<ToolStripItem,OriginalR15> menuOriginals=new System.Runtime.CompilerServices.ConditionalWeakTable<ToolStripItem,OriginalR15>();sealed class MenuHookR26 {}static readonly System.Runtime.CompilerServices.ConditionalWeakTable<ContextMenuStrip,MenuHookR26> menuHooksR26=new System.Runtime.CompilerServices.ConditionalWeakTable<ContextMenuStrip,MenuHookR26>();
  static readonly Dictionary<Tuple<ToolTip,Control>,string> tipOriginals=new Dictionary<Tuple<ToolTip,Control>,string>();sealed class TipR15Marker {}static readonly System.Runtime.CompilerServices.ConditionalWeakTable<ToolTip,TipR15Marker> tips=new System.Runtime.CompilerServices.ConditionalWeakTable<ToolTip,TipR15Marker>();
  internal static void TipR15(ToolTip tip,Control control,string text){TipR15Marker marker;if(!tips.TryGetValue(tip,out marker)){tips.Add(tip,new TipR15Marker());tip.Disposed+=delegate{tips.Remove(tip);foreach(var key in tipOriginals.Keys.Where(k=>k.Item1==tip).ToArray())tipOriginals.Remove(key);};}var pair=Tuple.Create(tip,control);if(!tipOriginals.ContainsKey(pair))control.Disposed+=delegate{tipOriginals.Remove(pair);};tipOriginals[pair]=text;tip.SetToolTip(control,T(text));}
  static void RefreshTipsR15(){foreach(var pair in tipOriginals.ToArray())if(!pair.Key.Item2.IsDisposed)pair.Key.Item1.SetToolTip(pair.Key.Item2,T(pair.Value));}
  internal static string PreferredR15(string culture){string code=(culture??"").Split('-','_')[0].ToLowerInvariant();return CodesR15.Contains(code)?code:"en";}
  internal static bool InitializeR15(string culture){bool exists=File.Exists(SettingsPathR15);string value=exists?File.ReadAllText(SettingsPathR15).Trim():PreferredR15(culture);current=CodesR15.Contains(value)?value:PreferredR15(culture);LoadR15();return !exists;}
  static string CatalogPath{get{return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"../Assets/Languages"));}}
  static void LoadR15(){cache.Clear();fragments=null;if(current=="fr"){words=new Dictionary<string,string>();return;}if(catalogCache.TryGetValue(current,out words)){fragments=regexCache[current];return;}words=new Dictionary<string,string>();string file=Path.Combine(CatalogPath,current+".json");if(File.Exists(file))words=new JavaScriptSerializer{MaxJsonLength=int.MaxValue}.Deserialize<Dictionary<string,string>>(File.ReadAllText(file));else LogR9.Write("Catalogue de langue absent : "+current);fragments=new TranslationIndexR15(words);catalogCache[current]=words;regexCache[current]=fragments;}
  public static void Set(bool english){SetR15(english?"en":"fr");}
  public static void SetR15(string code){if(!CodesR15.Contains(code))throw new ArgumentException("Unsupported language");Directory.CreateDirectory(Path.GetDirectoryName(SettingsPathR15));File.WriteAllText(SettingsPathR15,code);current=code;LoadR15();Translating=true;try{foreach(var pair in originals.ToArray())if(!pair.Key.IsDisposed){pair.Key.Text=T(pair.Value);pair.Key.Refresh();}foreach(var tool in originals.Keys.OfType<ToolStrip>().ToArray())if(!tool.IsDisposed)ItemsR15(tool.Items);foreach(var list in watched.OfType<ListControl>().ToArray())if(!list.IsDisposed)list.Invalidate();RefreshTipsR15();}finally{Translating=false;}}
  internal static bool ChooseR15(IWin32Window owner,bool first=false){using(var f=new Form{Text="Langue / Language / Idioma / Bahasa",ClientSize=new System.Drawing.Size(365,160),FormBorderStyle=FormBorderStyle.FixedDialog,StartPosition=FormStartPosition.CenterParent,MinimizeBox=false,MaximizeBox=false}){var label=new Label{Text=first?"Choisis ta langue / Choose your language":"Langue / Language",Left=15,Top=15,Width=335,Height=35};var list=new ComboBox{Left=15,Top=55,Width=335,DropDownStyle=ComboBoxStyle.DropDownList};list.Items.AddRange(NamesR15);list.SelectedIndex=Array.IndexOf(CodesR15,current);var ok=new RoundedButtonR15{Text="OK",Left=125,Top=105,Width=110,Height=32,DialogResult=DialogResult.OK};f.Controls.AddRange(new Control[]{label,list,ok});f.AcceptButton=ok;if(f.ShowDialog(owner)!=DialogResult.OK)return false;SetR15(CodesR15[list.SelectedIndex]);return true;}}
  public static void Start(){if(started)return;started=true;bool first=InitializeR15(CultureInfo.CurrentUICulture.Name);if(first&&!ChooseR15(null,true))SetR15(current);Application.Idle+=delegate{foreach(Form form in Application.OpenForms.Cast<Form>().ToArray())if(forms.Add(form)){Apply(form);form.FormClosed+=delegate{forms.Remove(form);};}};}
  public static string T(string text){if(current=="fr"||string.IsNullOrEmpty(text))return text;string result;if(words.TryGetValue(text,out result))return result;if(cache.TryGetValue(text,out result))return result;result=fragments==null?text:fragments.Translate(text);if(cache.Count>=4096)cache.Clear();cache[text]=result;return result;}
  internal static string SourceR15(Control control){string value;return originals.TryGetValue(control,out value)?value:control.Text;}
  internal static string SourceR15(ToolStripItem item){OriginalR15 value;return menuOriginals.TryGetValue(item,out value)?value.Text:item.Text;}
  static void ItemsR15(ToolStripItemCollection items){
   ToolStrip owner=null;
   try{
    foreach(ToolStripItem item in items){
     OriginalR15 original;
     if(!menuOriginals.TryGetValue(item,out original)){
      original=new OriginalR15{Text=item.Text};
      menuOriginals.Add(item,original);
      // Accéder à DropDownItems ici créerait même les menus vides des feuilles.
      var child=item as ToolStripDropDownItem;
      if(child!=null)child.DropDownOpening+=delegate{ItemsR15(child.DropDownItems);};
     }else if(item.Text!=original.Displayed){
      original.Text=item.Text;original.Applied=null;
     }
     if(original.Applied==current)continue;
     string translated=T(original.Text);
     if(item.Text!=translated){
      if(owner==null&&item.Owner!=null){owner=item.Owner;owner.SuspendLayout();}
      item.Text=translated;
     }
     original.Applied=current;original.Displayed=item.Text;
    }
   }finally{if(owner!=null)owner.ResumeLayout(true);}
  }
  static void WatchMenuR26(ContextMenuStrip menu){
   MenuHookR26 marker;
   if(menu==null||menu is ContextMenuR15||menuHooksR26.TryGetValue(menu,out marker))return;
   menuHooksR26.Add(menu,new MenuHookR26());
   menu.Opening+=delegate{ItemsR15(menu.Items);};
  }
  public static void Apply(Control control){if(!watched.Add(control))return;control.Disposed+=delegate{watched.Remove(control);originals.Remove(control);};if(control is TextBoxBase||control is NumericUpDown)return;var list=control as ListControl;if(list==null){originals[control]=control.Text;bool changing=false;control.Text=T(control.Text);control.TextChanged+=delegate{if(changing||Translating)return;originals[control]=control.Text;string translated=T(control.Text);if(translated!=control.Text){changing=true;try{control.Text=translated;}finally{changing=false;}}};}else LocalizedListsR15.Attach(list);var tool=control as ToolStrip;if(tool!=null)ItemsR15(tool.Items);WatchMenuR26(control.ContextMenuStrip);var grid=control as DataGridView;if(grid!=null)foreach(DataGridViewColumn column in grid.Columns)column.HeaderText=T(column.HeaderText);control.ControlAdded+=delegate(object s,ControlEventArgs e){if(!e.Control.IsDisposed)Apply(e.Control);};foreach(Control child in control.Controls)Apply(child);}
  public static void Menu(ToolStrip menu){ItemsR15(menu.Items);}
 }
}
