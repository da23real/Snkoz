using System;using System.Linq;using System.Drawing;using System.Windows.Forms;using System.Collections.Generic;
namespace Synkoz {
 internal sealed class ExportRangeR63:FlowLayoutPanel {
  readonly Montage model;readonly CheckBox entire=new CheckBox{Text="Toute la durée",Checked=true,AutoSize=true};readonly NumericUpDown[] start=new NumericUpDown[3],end=new NumericUpDown[3];
  internal ExportRangeR63(Montage m){model=m;AutoSize=true;FlowDirection=FlowDirection.TopDown;WrapContents=false;Controls.Add(new Label{Text="Zone à exporter — mesure / noire / tick",AutoSize=true});Controls.Add(entire);Build("Début",start,0);Build("Fin",end,m.Duration);entire.CheckedChanged+=delegate{foreach(var n in start.Concat(end))n.Enabled=!entire.Checked;};}
  void Build(string text,NumericUpDown[] fields,double at){var row=new FlowLayoutPanel{AutoSize=true,WrapContents=false};row.Controls.Add(new Label{Text=text,Width=55});long ticks=Math.Max(0,(long)Math.Round(MusicalTimeR11.Beat(model,at)*96));decimal[] values={ticks/384+1,ticks%384/96+1,ticks%96};for(int i=0;i<3;i++){var n=new NumericUpDown{Width=i==0?95:65,Minimum=i==2?0:1,Maximum=i==0?10000000:i==1?4:95,Value=values[i],Enabled=false};fields[i]=n;row.Controls.Add(n);}Controls.Add(row);}
  double Time(NumericUpDown[] n){return MusicalTimeR11.Time(model,((double)n[0].Value-1)*4+(double)n[1].Value-1+(double)n[2].Value/96);}
  internal double Begin{get{return entire.Checked?0:Math.Max(0,Time(start));}}
  internal double End{get{return entire.Checked?model.Duration:Math.Min(model.Duration,Time(end));}}
  internal void ValidateRange(){if(End<=Begin||Begin>=model.Duration)throw new InvalidOperationException("La fin doit être après le début de la zone à exporter.");}
 }
 internal static class AutomationRangeR63 {
  internal static Montage Slice(Montage m,double start,double end){var data=CompositionExportR62.AutomationData(m);data.Duration=end-start;data.CC=data.CC.Where(x=>x.Time<start).GroupBy(x=>new{x.Channel,x.Track940,x.Number}).Select(g=>g.OrderBy(x=>x.Time).Last()).Concat(data.CC.Where(x=>x.Time>=start&&x.Time<end)).Select(x=>{var c=x.CopyR58();c.Time=Math.Max(0,c.Time-start);return c;}).OrderBy(x=>x.Time).ToList();double beat=MusicalTimeR11.Beat(m,start);data.Beats=new List<Beat936>{new Beat936{Time=0,Beat=0}};data.Beats.AddRange(m.Beats.Where(x=>x.Time>start&&x.Time<end).Select(x=>new Beat936{Time=x.Time-start,Beat=x.Beat-beat}));data.Beats.Add(new Beat936{Time=end-start,Beat=MusicalTimeR11.Beat(m,end)-beat});return data;}
 }
}
