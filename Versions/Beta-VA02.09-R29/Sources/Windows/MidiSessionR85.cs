using System;
using System.Collections.Generic;
namespace Synkoz {
 // The settings dialog owns the input while its nested WinForms message loop runs.
 internal static class MidiSettingsSessionR85 {
  static int depth;
  internal static bool Active {get{return depth>0;}}
  internal static event Action Opening,Completed;
  internal static IDisposable Begin(){depth++;try{if(Opening!=null)Opening();return new Scope();}catch{depth--;throw;}}
  sealed class Scope:IDisposable {bool disposed;public void Dispose(){if(disposed)return;disposed=true;depth--;if(depth==0&&Completed!=null)Completed();}}
 }
 internal static class MidiInputLeaseR85 {
  static readonly Dictionary<string,int> devices=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
  internal static void Acquire(string device){lock(devices){int count;devices.TryGetValue(device,out count);devices[device]=count+1;}}
  internal static void Release(string device){lock(devices){int count;if(!devices.TryGetValue(device,out count))return;if(count<=1)devices.Remove(device);else devices[device]=count-1;}}
  internal static bool IsLeased(string device){if(string.IsNullOrWhiteSpace(device))return false;lock(devices)return devices.ContainsKey(device);}
 }
 internal static class MidiInputRelayR85 {
  internal static event Action<string,int,int,int,double> Control;
  internal static event Action<string,int,int,bool,double> Note;
  internal static void PublishControl(string device,int channel,int cc,int value,double time){var handler=Control;if(handler!=null)handler(device,channel,cc,value,time);}
  internal static void PublishNote(string device,int channel,int note,bool on,double time){var handler=Note;if(handler!=null)handler(device,channel,note,on,time);}
 }
 internal sealed partial class CompositionLiveR60 {
  double nextMidiRetryR85;string midiErrorR85,midiLeaseR85;
  internal Func<ProjectControllersR60,ControllerInputR60> CreateMidiR85=settings=>new ControllerInputR60(settings,false);
  void OpenMidiR85(){if(MidiSettingsSessionR85.Active||input!=null)return;var settings=ProjectMidiR60.Settings(owner);bool lease=!string.IsNullOrWhiteSpace(settings.Input);if(lease&&!string.Equals(midiLeaseR85,settings.Input,StringComparison.OrdinalIgnoreCase)){if(!string.IsNullOrEmpty(midiLeaseR85))MidiInputLeaseR85.Release(midiLeaseR85);MidiInputLeaseR85.Acquire(settings.Input);midiLeaseR85=settings.Input;}try{input=CreateMidiR85(settings);input.Scene25=SceneNote25;input.Pitch27=(ch,v,t)=>Receive(ch,Motion27.Pitch,v,t);input.NoteR66=ReceiveNoteR66;if(lease)input.RawNoteR70=(ch,n,on,stamp)=>MidiInputRelayR85.PublishNote(settings.Input,ch,n,on,stamp);nextMidiRetryR85=0;midiErrorR85=null;}catch(Exception ex){if(lease&&!ex.Message.StartsWith("Port MIDI occupé :",StringComparison.Ordinal)){MidiInputLeaseR85.Release(midiLeaseR85);midiLeaseR85=null;}throw;}}
  internal void MidiFailureR85(Exception ex){nextMidiRetryR85=ControllerInputR60.Now+2;if(midiErrorR85==ex.Message)return;midiErrorR85=ex.Message;LogR9.Write(ex.ToString());WarnMidiR99(ex.Message);}
  void RetryMidiR85(){if(MidiSettingsSessionR85.Active||closed||ControllerInputR60.Now<nextMidiRetryR85)return;try{OpenMidiR85();}catch(Exception ex){MidiFailureR85(ex);}}
 }
}
