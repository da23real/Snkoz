using System.Windows.Forms;
namespace Synkoz {public sealed partial class EffectsForm936 {static void CcMenuR15(Control control,ContextMenuStrip menu){control.ContextMenuStrip=menu;foreach(Control child in control.Controls)CcMenuR15(child,menu);}}}
