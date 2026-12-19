using System;
namespace UrbanKaoz.DisplayRecorder {internal sealed partial class MainForm {
 int songSnap76=1;
 void ConfigureTimeline76(UrbanKaoz.Timeline view){view.Feedback205=Notice;view.Snap75=songSnap76;view.SnapChanged76+=value=>{songSnap76=value;if(timeline!=null&&!timeline.IsDisposed)timeline.Snap75=value;if(bigTimeline!=null&&!bigTimeline.IsDisposed)bigTimeline.Snap75=value;};view.SelectionChanged76=()=>{if(timeline!=null)timeline.Invalidate();if(bigTimeline!=null)bigTimeline.Invalidate();};}
}}
