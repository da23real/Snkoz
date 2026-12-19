using System;
using System.Drawing;
using System.Windows.Forms;
namespace Synkoz {
 // Cadre déplaçable et repliable du panneau de rendu. La barre de titre reste
 // visible quand le panneau est replié, afin de rendre les modules cachés accessibles.
 internal sealed class DockFrameR16 : Panel {
  internal const int HeaderHeightR16 = 24;
  internal readonly Panel BodyR16;
  internal readonly Panel HeadR16;
  internal readonly Label CaptionR16;
  internal readonly Label ArrowR16;
  internal int ExpandedHeightR16;
  internal bool CollapsedR16;
  internal bool MovedR16;
  bool draggingR16;
  Point dragScreenR16;
  int dragLeftR16, dragTopR16;
  public DockFrameR16(string caption, int width, int height) {
   Name = "PreviewDockR16";
   Width = width; Height = height; ExpandedHeightR16 = height;
   BorderStyle = BorderStyle.FixedSingle; BackColor = SystemColors.Control;
   BodyR16 = new Panel { Name = "PreviewDockBodyR16", Dock = DockStyle.Fill, BackColor = SystemColors.Control };
   HeadR16 = new Panel { Name = "PreviewDockHeadR16", Dock = DockStyle.Top, Height = HeaderHeightR16, BackColor = Color.FromArgb(64, 68, 76), Cursor = Cursors.SizeAll };
   CaptionR16 = new Label { Name = "PreviewDockCaptionR16", Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.White, Padding = new Padding(6, 0, 0, 0), Cursor = Cursors.SizeAll, AutoEllipsis = true };
   ArrowR16 = new Label { Name = "PreviewDockToggleR16", Text = "▴", Dock = DockStyle.Right, Width = 26, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.White, Cursor = Cursors.Hand, AccessibleName = "Replier ou déplier le panneau de rendu" };
   HeadR16.Controls.Add(CaptionR16);
   HeadR16.Controls.Add(ArrowR16);
   Controls.Add(BodyR16);
   Controls.Add(HeadR16);
   ArrowR16.Click += delegate { ToggleR16(); };
   HeadR16.MouseDown += DragDownR16;
   HeadR16.MouseMove += DragMoveR16;
   HeadR16.MouseUp += DragUpR16;
   CaptionR16.MouseDown += DragDownR16;
   CaptionR16.MouseMove += DragMoveR16;
   CaptionR16.MouseUp += DragUpR16;
   CaptionR16.DoubleClick += delegate { ResetR16(Parent); };
  }
  internal void ToggleR16() { if (CollapsedR16) ExpandR16(); else CollapseR16(); }
  internal void CollapseR16() {
   if (CollapsedR16) return;
   ExpandedHeightR16 = Math.Max(HeaderHeightR16 + 2, Height);
   CollapsedR16 = true; BodyR16.Visible = false;
   Height = HeaderHeightR16 + 2; ArrowR16.Text = "▾";
   ClampR16(Parent);
  }
  internal void ExpandR16() {
   if (!CollapsedR16) return;
   CollapsedR16 = false; BodyR16.Visible = true;
   Height = Math.Max(HeaderHeightR16 + 2, ExpandedHeightR16); ArrowR16.Text = "▴";
   ClampR16(Parent);
  }
  internal void BeginDragR16(Point screen) {
   if (Parent == null) return;
   draggingR16 = true; dragScreenR16 = screen; dragLeftR16 = Left; dragTopR16 = Top;
   HeadR16.Capture = true;
  }
  internal void DragToR16(Point screen) {
   if (!draggingR16 || Parent == null) return;
   int left = dragLeftR16 + (screen.X - dragScreenR16.X);
   int top = dragTopR16 + (screen.Y - dragScreenR16.Y);
   if (left == Left && top == Top) return;
   MovedR16 = true;
   Left = left;
   Top = top;
   ClampR16(Parent);
  }
  internal void EndDragR16() { draggingR16 = false; HeadR16.Capture = false; }
  internal void ClampR16(Control host) {
   if (host == null || host.IsDisposed || host.ClientSize.Width <= 0 || host.ClientSize.Height <= 0) return;
   int maxWidth = Math.Max(80, host.ClientSize.Width - 2);
   if (Width > maxWidth) Width = maxWidth;
   int minHeight = HeaderHeightR16 + 2;
   int maxHeight = Math.Max(minHeight, host.ClientSize.Height);
   int wantedHeight = CollapsedR16 ? minHeight : Math.Max(minHeight, Height);
   Height = Math.Min(wantedHeight, maxHeight);
   int maxLeft = Math.Max(0, host.ClientSize.Width - Width);
   int maxTop = Math.Max(0, host.ClientSize.Height - Height);
   Left = Math.Max(0, Math.Min(Left, maxLeft));
   Top = Math.Max(0, Math.Min(Top, maxTop));
  }
  internal void PlaceDefaultR16(Control host) {
   if (host == null || host.IsDisposed || host.ClientSize.Width <= 0 || host.ClientSize.Height <= 0) return;
   int width = Math.Min(440, Math.Max(280, host.ClientSize.Width / 2));
   Width = Math.Min(width, Math.Max(80, host.ClientSize.Width - 2));
   int height = Math.Min(315, Math.Max(200, host.ClientSize.Height / 2));
   ExpandedHeightR16 = height;
   Height = CollapsedR16 ? HeaderHeightR16 + 2 : height;
   Left = Math.Max(0, host.ClientSize.Width - Width - 8);
   Top = Math.Max(0, host.ClientSize.Height - Height - 8);
   ClampR16(host);
  }
  internal void ResetR16(Control host) {
   MovedR16 = false; CollapsedR16 = false; BodyR16.Visible = true; ArrowR16.Text = "▴";
   PlaceDefaultR16(host);
  }
  internal void HostResizeR16(Control host) {
   if (host == null || host.IsDisposed) return;
   if (CollapsedR16) {
    ClampR16(host);
    return;
   }
   if (!MovedR16) PlaceDefaultR16(host); else ClampR16(host);
  }
  void DragDownR16(object sender, MouseEventArgs e) {
   if (e.Button != MouseButtons.Left) return;
   if (sender == HeadR16 && ArrowR16.Bounds.Contains(e.Location)) return;
   BeginDragR16(Cursor.Position);
  }
  void DragMoveR16(object sender, MouseEventArgs e) { if ((e.Button & MouseButtons.Left) != 0) DragToR16(Cursor.Position); }
  void DragUpR16(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) EndDragR16(); }
 }
}
