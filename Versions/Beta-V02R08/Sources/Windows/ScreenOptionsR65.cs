using System;using System.Drawing;using System.Windows.Forms;using UrbanKaoz.DisplayRecorder;
namespace Synkoz {
 internal static class ScreenOptionsR65 {
  internal static void Add(FlowLayoutPanel row,Track t){
   var style=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=110};style.Items.AddRange(new object[]{"Réaliste","Net"});style.SelectedIndex=t.PicranCleanR65?1:0;
   var skin=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=120};skin.Items.AddRange(new object[]{"LCD","Free Party","Kawaii","Bling Bling","Futuristic","Minimal"});skin.SelectedIndex=Math.Max(0,Math.Min(5,t.PicranSkinR65));
   style.SelectedIndexChanged+=delegate{t.PicranCleanR65=style.SelectedIndex==1;};skin.SelectedIndexChanged+=delegate{t.PicranSkinR65=skin.SelectedIndex;};
   row.Controls.Add(new Label{Text="Rendu / skin",AutoSize=true});row.Controls.Add(style);row.Controls.Add(skin);
  }
 }
}
