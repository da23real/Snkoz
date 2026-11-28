using System;using System.Linq;using System.Collections.Generic;using System.Collections.Concurrent;using System.Runtime.InteropServices;using System.Diagnostics;
namespace Synkoz {
 public sealed partial class Midi941 {
  [StructLayout(LayoutKind.Sequential)]struct Header81 {public IntPtr Data;public uint Length,Recorded;public UIntPtr User;public uint Flags;public IntPtr Next;public UIntPtr Reserved;public uint Offset;[MarshalAs(UnmanagedType.ByValArray,SizeConst=8)]public UIntPtr[] Extra;}
  [DllImport("winmm.dll")]static extern uint midiInPrepareHeader(IntPtr h,IntPtr header,uint size);
  [DllImport("winmm.dll")]static extern uint midiInUnprepareHeader(IntPtr h,IntPtr header,uint size);
  [DllImport("winmm.dll")]static extern uint midiInAddBuffer(IntPtr h,IntPtr header,uint size);
  readonly List<IntPtr> buffers81=new List<IntPtr>();readonly ConcurrentQueue<IntPtr> returned81=new ConcurrentQueue<IntPtr>();readonly List<byte> sysex81=new List<byte>();volatile bool closing81;
  public readonly ConcurrentQueue<TransportEvent81> Transport81=new ConcurrentQueue<TransportEvent81>();
  void OpenTransport81(){closing81=false;for(int i=0;i<4;i++){var header=new Header81{Data=Marshal.AllocHGlobal(4096),Length=4096,Extra=new UIntPtr[8]};IntPtr ptr=Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Header81)));Marshal.StructureToPtr(header,ptr,false);buffers81.Add(ptr);Check(midiInPrepareHeader(input,ptr,(uint)Marshal.SizeOf(typeof(Header81))));Check(midiInAddBuffer(input,ptr,(uint)Marshal.SizeOf(typeof(Header81))));}}
  void Received81(UIntPtr data){if(closing81)return;try{IntPtr ptr=new IntPtr(unchecked((long)data.ToUInt64()));var header=(Header81)Marshal.PtrToStructure(ptr,typeof(Header81));var bytes=new byte[Math.Min(header.Recorded,4096)];Marshal.Copy(header.Data,bytes,0,bytes.Length);lock(sysex81){foreach(byte b in bytes){if(b>=248){Queue(b);continue;}if(b==240)sysex81.Clear();if(sysex81.Count<8192)sysex81.Add(b);else sysex81.Clear();if(b==247){var ev=Synkoz.Transport81.Decode(sysex81.ToArray(),epoch+Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency-mono);if(ev!=null&&Transport81.Count<32768)Transport81.Enqueue(ev);sysex81.Clear();}}}returned81.Enqueue(ptr);}catch(Exception ex){Error=ex.Message;LogR9.Write(ex.ToString());}}
  public void RefillTransport81(){IntPtr ptr;while(returned81.TryDequeue(out ptr))if(!closing81&&input!=IntPtr.Zero){uint code=midiInAddBuffer(input,ptr,(uint)Marshal.SizeOf(typeof(Header81)));if(code!=0)Error="MIDI SysEx : "+code;}}
  void CloseTransport81(){foreach(var ptr in buffers81){var header=(Header81)Marshal.PtrToStructure(ptr,typeof(Header81));uint result=midiInUnprepareHeader(input,ptr,(uint)Marshal.SizeOf(typeof(Header81)));if(result!=0){LogR9.Write("MIDI SysEx unprepare: "+result);continue;}Marshal.FreeHGlobal(header.Data);Marshal.FreeHGlobal(ptr);}buffers81.Clear();IntPtr ignored;while(returned81.TryDequeue(out ignored)){}lock(sysex81)sysex81.Clear();TransportEvent81 item;while(Transport81.TryDequeue(out item)){} }
 }
 public partial class CapturePanel {
  readonly List<TransportEvent81> transportEvents81=new List<TransportEvent81>();
  void AcceptTransport81(TransportEvent81 e){if(e==null)return;if(recording)transportEvents81.Add(e);if(direct939!=null)direct939.Packet("SKTR81,"+e.Command+","+e.Position.ToString(System.Globalization.CultureInfo.InvariantCulture));}
 }
 public sealed partial class SegmentStampR45 {public List<TransportEvent81> TransportEvents81=new List<TransportEvent81>();}
}
