namespace UrbanKaoz.DisplayRecorder {
 internal sealed partial class MainForm {
  readonly Synkoz.Atn205 atn205=new Synkoz.Atn205();Synkoz.AutomationCurveR61 atnWindow205;
  void OpenAtn205(){SendSong("ATN,SYNC");}
  bool AcceptAtn205(string packet){if(!packet.StartsWith("SONG,ATN,"))return false;atn205.Accept(packet.Substring(5));
   if(atn205.Phase==2){if(atnWindow205==null||atnWindow205.IsDisposed){atnWindow205=new Synkoz.AutomationCurveR61(atn205,SendSong);atnWindow205.Show(this);}}
   else if(atnWindow205!=null&&!atnWindow205.IsDisposed){atnWindow205.CloseFromTee205();atnWindow205=null;}return true;
  }
 }
}
