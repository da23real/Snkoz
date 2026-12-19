using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace UrbanKaoz {
 public sealed partial class Timeline {
  readonly SlimSlider74 timeScroll59=new SlimSlider74(),trackScroll59=new SlimSlider74{Vertical=true};
  readonly SlimSlider74 timeZoom59=new SlimSlider74{Label="Zoom",Minimum=1,Maximum=60,Page=0},trackZoom59=new SlimSlider74{Label="Pistes",Minimum=16,Maximum=96,Page=0};
  readonly Button view74=new Synkoz.RoundedButtonR15{Text="Vue ▾",FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(37,43,59),ForeColor=Color.White,TabStop=false};
  readonly ExpandButton75 expand75=new ExpandButton75();readonly Button snap75=new Synkoz.RoundedButtonR15{FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=Color.FromArgb(37,43,59),TabStop=false};
  readonly ToolTip navigationTips59=new ToolTip();bool syncing59,showNavigation59=true;
  public bool ShowNavigation59{get{return showNavigation59;}set{showNavigation59=value;foreach(Control c in new Control[]{timeScroll59,trackScroll59,timeZoom59,trackZoom59,view74})c.Visible=value;LayoutNavigation59();Invalidate();}}
  public bool ShowTools75=true;
  public int ContentWidth59{get{return CanvasWidth59;}}public int ContentHeight59{get{return CanvasHeight59;}}
  int CanvasWidth59{get{return Math.Max(100,Width);}}int CanvasHeight59{get{return Math.Max(60,Height);}}
  void BuildNavigation59(){
   foreach(Control c in new Control[]{timeScroll59,trackScroll59,timeZoom59,trackZoom59,view74,snap75,expand75})Controls.Add(c);expand75.Click+=delegate{if(Expand75!=null)Expand75();};snap75.Click+=delegate{var menu=SnapMenu75();Synkoz.MenuLifetimeR13.Attach(menu,this);menu.Show(snap75,new Point(0,snap75.Height));};
   Synkoz.Language945.TipR15(navigationTips59,timeZoom59,"Zoom horizontal · Ctrl + molette");Synkoz.Language945.TipR15(navigationTips59,trackZoom59,"Hauteur des pistes · Ctrl + Maj + molette");Synkoz.Language945.TipR15(navigationTips59,timeScroll59,"Défilement horizontal · Maj + molette");Synkoz.Language945.TipR15(navigationTips59,trackScroll59,"Une ligne par cran · molette");Synkoz.Language945.TipR15(navigationTips59,view74,"Blocs / ZL / Condensée");
   timeScroll59.Changed=v=>{start=v;Invalidate();};trackScroll59.Changed=v=>{sy=(float)v;Clamp();Invalidate();};
   timeZoom59.Changed=v=>{double center=start+(CanvasWidth59-left)/step/2;step=(float)v;start=Math.Max(0,center-(CanvasWidth59-left)/step/2);Invalidate();};
   trackZoom59.Changed=v=>{float top=sy/row;row=(float)v;sy=top*row;Clamp();Invalidate();};
   view74.Click+=delegate{var menu=ViewMenu74();Synkoz.MenuLifetimeR13.Attach(menu,this);menu.Show(view74,new Point(0,view74.Height));};
   Resize+=delegate{LayoutNavigation59();};MouseEnter+=delegate{Focus();};LayoutNavigation59();
  }
  void LayoutNavigation59(){
   timeScroll59.SetBounds((int)left,Math.Max(0,Height-12),Math.Max(1,Width-(int)left-14),12);trackScroll59.SetBounds(Math.Max(0,Width-12),(int)header,12,Math.Max(1,Height-(int)header-14));
   timeZoom59.SetBounds(Math.Max((int)left,Width-320),Math.Max(0,Height-34),145,18);trackZoom59.SetBounds(Math.Max((int)left+150,Width-165),Math.Max(0,Height-34),145,18);expand75.SetBounds(Math.Max(0,Width-29),2,26,24);snap75.SetBounds(Math.Max(0,Width-246),2,110,24);view74.SetBounds(Math.Max(0,Width-134),2,102,24);SyncNavigation59();
  }
  void SyncNavigation59(){if(syncing59)return;syncing59=true;try{
   snap75.Text="Quantif : "+SnapLabel75(Snap75)+" ▾";expand75.Reduced75=Expanded75;snap75.Visible=ShowTools75;expand75.Visible=ShowTools75&&Expand75!=null;Clamp();double page=Math.Max(1,(CanvasWidth59-left)/step),end=Math.Max(64,m.End*16);foreach(var c in m.Clips.Values)end=Math.Max(end,c.Position+c.Length);foreach(var z in m.Zones.Values)end=Math.Max(end,(z.Tick+z.Gate)/96.0);
   timeScroll59.SetRange(0,Math.Min(SongModel.MaxStep,Math.Max(end,start)),page,4,start);trackScroll59.SetRange(0,Math.Max(0,rows.Count*row-(CanvasHeight59-header)),CanvasHeight59-header,row,sy);
   timeZoom59.SetRange(1,60,0,1,step);trackZoom59.SetRange(16,96,0,1,row);view74.Text=new[]{"Blocs ▾","ZL ▾","Condensée ▾"}[Math.Max(0,Math.Min(2,m.View))];
  }finally{syncing59=false;}}
  static string SnapLabel75(int value){return value==16?"1 mesure":value==64?"4 mesures":value==4?"1 temps":value==1?"1 pas":value+" pas";}
  internal ContextMenuStrip SnapMenu75(){var menu=new Synkoz.ContextMenuR15();foreach(int step75 in new[]{1,2,4,8,16,32,64}){int value75=step75;var item=new ToolStripMenuItem(SnapLabel75(value75)){Checked=Snap75==value75};item.Click+=delegate{Snap75=value75;Invalidate();};menu.Items.Add(item);}return menu;}
  internal ContextMenuStrip ViewMenu74(){var menu=new Synkoz.ContextMenuR15();AddViews74(menu.Items);return menu;}
  void AddViews74(ToolStripItemCollection items){string[] names={"Blocs","ZL","Condensée"};for(int i=0;i<3;++i){int mode=i;var item=new ToolStripMenuItem(names[i]){Checked=m.View==i,Enabled=m.Synced&&!ReadOnly};item.Click+=delegate{send("VIEW,"+mode);};items.Add(item);}}
  internal ContextMenuStrip Context59(Point point){
   if(point.X<left&&point.Y>=header&&point.Y<Height){int row=Key(point.Y);if(row>=0){var names=new Synkoz.ContextMenuR15();var item=names.Items.Add("Renommer la piste…");item.Enabled=m.Synced&&!ReadOnly;item.Click+=delegate{RenameTrack205(row/2);};return names;}}
   if(point.X<left||point.Y<header||point.Y>=Height)return ViewMenu74();var menu=new Synkoz.ContextMenuR15();int key=Key(point.Y);Clip clip=m.Clips.Values.FirstOrDefault(c=>c.Track*2==key&&point.X>=X(c.Position)&&point.X<X(c.Position+c.Length));Zone z=m.Zones.Values.FirstOrDefault(c=>c.Track*2+1==key&&point.X>=X(c.Tick/96.0)&&point.X<=X(c.Tick/96.0)+Math.Max(8,c.Gate/96f*step));
   Action<string,Action> add=(label,action)=>{var item=menu.Items.Add(label);item.Enabled=m.Synced&&!ReadOnly;item.Click+=delegate{action();};};
   if(clip!=null){var copy=clip.Copy();add("Modifier le bloc…",()=>EditClip59(copy));add("Supprimer le bloc",()=>send(Delete205(copy)));add("Convertir en données ZL",()=>send("CONVERT,"+copy.Id));var convert=menu.Items[menu.Items.Count-1];convert.Enabled=m.Synced&&!ReadOnly&&!m.Playing&&!m.Record&&!m.Delete;convert.ToolTipText="À l’arrêt : remplacer le bloc par ses notes ZL. Le Teensy refuse les sources non prises en charge.";}
   else if(key>=0&&key%2==1){var copy=z==null?null:z.Copy();long at=SnapAt205(start+(point.X-left)/step)*96;add(copy==null?"Ajouter une note / un CC…":"Modifier l’événement…",()=>EditZone(key/2,copy,copy==null?at:copy.Tick));if(copy!=null)add("Supprimer l’événement",()=>send(Delete205(copy)));}
   else if(key>=0){long at=SnapAt205(start+(point.X-left)/step);add("Ajouter le pattern actif de cette piste",()=>send("ADDACTIVE,"+key/2+","+at));}
   menu.Items.Add(new ToolStripSeparator());var views=new ToolStripMenuItem("Vue");AddViews74(views.DropDownItems);menu.Items.Add(views);var quant75=new ToolStripMenuItem("Quantification");using(var quantMenu75=SnapMenu75()){while(quantMenu75.Items.Count>0)quant75.DropDownItems.Add(quantMenu75.Items[0]);}menu.Items.Add(quant75);menu.Items.Add("Revenir au début",null,delegate{Start=0;Invalidate();});return menu;
  }
  void ShowContext59(Point point){var menu=Context59(point);Synkoz.MenuLifetimeR13.Attach(menu,this);menu.Show(this,point);}
  void EditClip59(Clip c){using(var f=new Form{Text="Bloc T"+(c.Track+1)+" · P"+(c.Pattern+1),Width=325,Height=225,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){var pos=Number(f,"Position (pas, départ 0)",15,0,SongModel.MaxStep-1,c.Position);var off=Number(f,"Départ dans le pattern",50,0,1023,c.Offset);var len=Number(f,"Longueur (pas)",85,1,1024,c.Length);var ok=new Synkoz.RoundedButtonR15{Text="Valider",Left=185,Top=130,DialogResult=DialogResult.OK};f.Controls.Add(ok);f.AcceptButton=ok;if(Synkoz.DialogsR15.Show(f, FindForm())==DialogResult.OK){var edited=c.Copy();edited.Position=(long)pos.Value;edited.Offset=(int)off.Value;edited.Length=(int)len.Value;if(!SongModel.Valid(edited)||edited.Offset+edited.Length>m.Lengths[edited.Track,edited.Pattern])Reject205("Le bloc dépasse les limites du pattern source.");else if(m.Overlaps(edited))Reject205("Cet emplacement est déjà occupé sur cette piste.");else send("EDIT,"+edited.Id+","+edited.Position+","+edited.Offset+","+edited.Length);}}}
  protected override void Dispose(bool disposing){if(disposing)navigationTips59.Dispose();base.Dispose(disposing);}
 }
}
