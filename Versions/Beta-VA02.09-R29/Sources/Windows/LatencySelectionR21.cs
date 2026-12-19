using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace Synkoz {
 internal sealed class LatencySelectionR21:Form {
  readonly CalibrationGroupR44 group;readonly Montage draft;readonly List<RowR21> rows=new List<RowR21>();internal bool ShiftChanged{get;private set;}
  sealed class RowR21 {
   internal CalibrationSourceR44 Source;internal RadioButton None,Reference,Shift;internal NumericUpDown Value;internal double InitialMs;
   internal CalibrationModeR44 Mode{get{return Shift.Checked?CalibrationModeR44.Decaler:Reference.Checked?CalibrationModeR44.Repere:CalibrationModeR44.Aucun;}}
   internal void SetMode(CalibrationModeR44 mode){None.Checked=mode==CalibrationModeR44.Aucun;Reference.Checked=mode==CalibrationModeR44.Repere;Shift.Checked=mode==CalibrationModeR44.Decaler;Value.Enabled=mode==CalibrationModeR44.Decaler;Value.BackColor=mode==CalibrationModeR44.Decaler?Color.White:Color.FromArgb(225,225,225);}
  }
  static Button ActionButton(string text,Action action){var button=new Synkoz.RoundedButtonR15{Text=text,AutoSize=true};button.Click+=delegate{action();};return button;}
  internal LatencySelectionR21(CalibrationGroupR44 group,Montage draft){this.group=group;this.draft=draft;Text="Sources de latence — Décaler / Repère / Aucun";Size=new Size(1040,680);MinimumSize=new Size(820,520);StartPosition=FormStartPosition.CenterParent;ShowInTaskbar=false;MaximizeBox=false;MinimizeBox=false;
   var list=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(10)};Controls.Add(list);
   list.Controls.Add(new Label{Text="Décaler : source déplaçable et décalage modifiable. Repère : source visible mais verrouillée. Aucun : source masquée.\nLes décalages MIDI sont mémorisés avec le projet. Les repères ne sont jamais déplacés par le Δ groupe.",AutoSize=true,ForeColor=Color.FromArgb(210,220,230),MaximumSize=new Size(980,0),Margin=new Padding(3,3,3,10)});
   AddSection(list,"Audio",group.Sources.Where(s=>!s.Video&&!s.Midi).OrderBy(s=>s.Track));
   AddSection(list,"Vidéo",group.Sources.Where(s=>s.Video).OrderBy(s=>s.Track));
   AddSection(list,"MIDI",group.Sources.Where(s=>s.Midi).OrderBy(s=>s.Track));
   var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=42,FlowDirection=FlowDirection.LeftToRight,WrapContents=false,Padding=new Padding(8,4,8,4)};var ok=ActionButton("Valider",ApplyAndClose);var cancel=ActionButton("Annuler",()=>{DialogResult=DialogResult.Cancel;Close();});footer.Controls.Add(ok);footer.Controls.Add(cancel);Controls.Add(footer);AcceptButton=ok;CancelButton=cancel;
  }
  void AddSection(FlowLayoutPanel list,string title,IEnumerable<CalibrationSourceR44> sources){
   var section=sources.ToArray();var header=new FlowLayoutPanel{Width=980,Height=32,WrapContents=false,FlowDirection=FlowDirection.LeftToRight,Margin=new Padding(0,8,0,2)};header.Controls.Add(new Label{Text=title,Width=70,Height=26,ForeColor=Color.White,Font=new Font(Font,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft});
   string allText=title=="Audio"?"Tous les audios":title=="Vidéo"?"Toutes les vidéos":"Tous les MIDI";string noneText=title=="Audio"?"Aucun audio":title=="Vidéo"?"Aucune vidéo":"Aucun MIDI";var sectionRows=new List<RowR21>();header.Controls.Add(ActionButton(allText,()=>{foreach(var row in sectionRows)row.SetMode(CalibrationModeR44.Decaler);}));header.Controls.Add(ActionButton(noneText,()=>{foreach(var row in sectionRows)row.SetMode(CalibrationModeR44.Aucun);}));list.Controls.Add(header);
   if(section.Length==0){list.Controls.Add(new Label{Text="Aucune source "+title.ToLowerInvariant(),AutoSize=true,ForeColor=Color.Silver,Margin=new Padding(12,2,0,4)});return;}
   foreach(var source in section){var row=new RowR21{Source=source,InitialMs=source.Value(draft)*1000};var panel=new Panel{Width=980,Height=32,Margin=new Padding(0,1,0,1),BackColor=Color.FromArgb(32,36,43)};
    string name=(source.Midi?MidiShiftR21Util.Label(draft,source.Track):(source.Track+1)+" · "+Sources936.Label(draft.Tracks[source.Track]))+" · "+(source.Midi?"MIDI":source.Video?"Vidéo":"Audio");
    var label=new Label{Text=name,Width=430,Height=26,ForeColor=Color.White,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(5,0,0,0)};
    row.None=new RadioButton{Text="Aucun",Width=72,Height=24,ForeColor=Color.White};row.Reference=new RadioButton{Text="Repère",Width=78,Height=24,ForeColor=Color.Gold};row.Shift=new RadioButton{Text="Décaler",Width=82,Height=24,ForeColor=Color.White};    row.Value=new NumericUpDown{Width=135,DecimalPlaces=3,Minimum=-3600000,Maximum=3600000,Increment=1,Value=Math.Max(-3600000,Math.Min(3600000,(decimal)Math.Round(row.InitialMs,3))),TextAlign=HorizontalAlignment.Right};
    row.None.Checked=source.Mode==CalibrationModeR44.Aucun;row.Reference.Checked=source.Mode==CalibrationModeR44.Repere;row.Shift.Checked=source.Mode==CalibrationModeR44.Decaler;
    row.None.CheckedChanged+=delegate{if(row.None.Checked)row.SetMode(CalibrationModeR44.Aucun);};row.Reference.CheckedChanged+=delegate{if(row.Reference.Checked)row.SetMode(CalibrationModeR44.Repere);};row.Shift.CheckedChanged+=delegate{if(row.Shift.Checked)row.SetMode(CalibrationModeR44.Decaler);};
    panel.Controls.AddRange(new Control[]{label,row.None,row.Reference,row.Shift,row.Value,new Label{Text="ms",Width=24,Height=24,ForeColor=Color.Silver}});label.Left=4;row.None.Left=438;row.Reference.Left=514;row.Shift.Left=596;row.Value.Left=690;panel.Controls[panel.Controls.Count-1].Left=830;
    list.Controls.Add(panel);rows.Add(row);sectionRows.Add(row);row.SetMode(source.Mode);
   }
  }
  void ApplyAndClose(){
   try{foreach(var row in rows){if(row.Mode!=row.Source.Mode)row.Source.Mode=row.Mode;if(row.Mode==CalibrationModeR44.Decaler&&Math.Abs((double)row.Value.Value-row.InitialMs)>0.0005){row.Source.SetValue(draft,(double)row.Value.Value/1000);ShiftChanged=true;}}group.Delta=0;DialogResult=DialogResult.OK;Close();}
   catch(Exception ex){ErrorR8.Show(this,ex.Message);}
  }
 }
}
