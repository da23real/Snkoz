using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Synkoz {
 internal sealed class MultipartBlocksR13 : Form {
  sealed class BlockItem {
   internal readonly MultipartExportR13.Segment Segment;
   internal BlockItem(MultipartExportR13.Segment segment) { Segment = segment; }
   public override string ToString() {
    double length = Math.Max(0, Segment.End - Segment.Start);
    return "Bloc " + (Segment.Index + 1) + " · " + Clock(Segment.Start) + " → " + Clock(Segment.End) + " · " + length.ToString("0.0", Engine.Inv) + " s";
   }
   static string Clock(double seconds) {
    var value = TimeSpan.FromSeconds(Math.Max(0, seconds));
    return value.TotalHours >= 1 ? value.ToString(@"h\:mm\:ss") : value.ToString(@"m\:ss");
   }
  }

  readonly CheckedListBox list;
  internal int[] Selected = new int[0];

  internal MultipartBlocksR13(MultipartExportR13.Plan plan) {
   Text = "Blocs à rendre — Snkoz";
   ClientSize = new Size(640, 500);
   StartPosition = FormStartPosition.CenterParent;
   FormBorderStyle = FormBorderStyle.Sizable;
   MinimizeBox = false;
   MaximizeBox = true;
   var intro = new Label {
    Dock = DockStyle.Top,
    Height = 48,
    Padding = new Padding(10, 8, 10, 0),
    Text = "Coche les blocs à rendre. Les longs blocs sont découpés en sous-blocs de 5 min ; les blocs déjà terminés sont ignorés et l’assemblage final se fait seulement quand tous les blocs sont terminés."
   };
   list = new CheckedListBox { Dock = DockStyle.Fill, CheckOnClick = true, IntegralHeight = false, Font = new Font("Segoe UI", 9f) };
   foreach (var segment in plan.Segments) list.Items.Add(new BlockItem(segment), true);
   var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(6), WrapContents = false };
   var all = new Synkoz.RoundedButtonR15 { Text = "Tout cocher", AutoSize = true };
   all.Click += delegate { for (int i = 0; i < list.Items.Count; i++) list.SetItemChecked(i, true); };
   var none = new Synkoz.RoundedButtonR15 { Text = "Tout décocher", AutoSize = true };
   none.Click += delegate { for (int i = 0; i < list.Items.Count; i++) list.SetItemChecked(i, false); };
   var ok = new Synkoz.RoundedButtonR15 { Text = "Rendre les blocs sélectionnés", AutoSize = true, DialogResult = DialogResult.OK };
   var cancel = new Synkoz.RoundedButtonR15 { Text = "Annuler", AutoSize = true, DialogResult = DialogResult.Cancel };
   bottom.Controls.Add(all);
   bottom.Controls.Add(none);
   bottom.Controls.Add(ok);
   bottom.Controls.Add(cancel);
   Controls.Add(list);
   Controls.Add(bottom);
   Controls.Add(intro);
   AcceptButton = ok;
   CancelButton = cancel;
   Shown += delegate { list.Focus(); };
  }

  protected override void OnFormClosing(FormClosingEventArgs e) {
   if (DialogResult == DialogResult.OK) {
    var selected = new List<int>();
    foreach (int index in list.CheckedIndices) if (index >= 0 && index < list.Items.Count) selected.Add(((BlockItem)list.Items[index]).Segment.Index);
    Selected = selected.Distinct().OrderBy(i => i).ToArray();
   }
   base.OnFormClosing(e);
  }
 }

 internal sealed class MultipartTimelineR13 : Control {
  readonly HashSet<int> completed = new HashSet<int>();
  readonly Dictionary<int, double> fractions = new Dictionary<int, double>();
  internal MultipartExportR13.Plan Plan;
  int current = -1;

  internal MultipartTimelineR13() {
   SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
   BackColor = Color.FromArgb(35, 35, 38);
   ForeColor = Color.Gainsboro;
   Height = 62;
  }

  internal void Mark(int index, bool done) {
   if (done) completed.Add(index); else completed.Remove(index);
   Invalidate();
  }

  internal void Progress(int index, double fraction) {
   current = index;
   fractions[index] = Math.Max(0, Math.Min(1, fraction));
   Invalidate();
  }

  internal void Reset() {
   completed.Clear();
   fractions.Clear();
   current = -1;
   Invalidate();
  }

  protected override void OnPaint(PaintEventArgs e) {
   e.Graphics.Clear(BackColor);
   if (Plan == null || Plan.Segments.Count == 0 || Plan.Duration <= 0) return;
   float left = 8, right = Math.Max(left + 1, Width - 8), top = 8, height = Math.Max(18, Height - 28);
   using (var pending = new SolidBrush(Color.FromArgb(68, 68, 76)))
   using (var done = new SolidBrush(Color.FromArgb(54, 156, 90)))
   using (var active = new SolidBrush(Color.FromArgb(70, 138, 210)))
   using (var activeFill = new SolidBrush(Color.FromArgb(105, 184, 244)))
   using (var border = new Pen(Color.FromArgb(130, 130, 140)))
   using (var label = new SolidBrush(Color.FromArgb(225, 225, 230)))
   using (var font = new Font("Segoe UI", 7f)) {
    for (int i = 0; i < Plan.Segments.Count; i++) {
     var segment = Plan.Segments[i];
     float x0 = left + (right - left) * (float)(Math.Max(0, segment.Start) / Plan.Duration);
     float x1 = left + (right - left) * (float)(Math.Min(Plan.Duration, segment.End) / Plan.Duration);
     float width = Math.Max(1, x1 - x0);
     bool isDone = completed.Contains(i);
     bool isCurrent = current == i;
     e.Graphics.FillRectangle(isDone ? done : isCurrent ? active : pending, x0, top, width, height);
     if (isCurrent && fractions.ContainsKey(i)) {
      double fraction = fractions[i];
      e.Graphics.FillRectangle(activeFill, x0, top, width * (float)fraction, height);
     }
     e.Graphics.DrawRectangle(border, x0, top, width, height);
     if (width >= 24) {
      string text = (i + 1).ToString();
      var size = e.Graphics.MeasureString(text, font);
      e.Graphics.DrawString(text, font, label, x0 + (width - size.Width) / 2, top + (height - size.Height) / 2);
     }
    }
   }
   using (var font = new Font("Segoe UI", 7.5f))
   using (var brush = new SolidBrush(Color.FromArgb(190, 190, 195))) {
    e.Graphics.DrawString(Synkoz.Language945.T("0:00"), font, brush, left, top + height + 3);
    string end = Plan.Duration.ToString("0.0", Engine.Inv) + " s";
    var size = e.Graphics.MeasureString(end, font);
    e.Graphics.DrawString(end, font, brush, right - size.Width, top + height + 3);
   }
  }
 }
}
