using System;using System.IO;using System.Linq;using System.Runtime.InteropServices;using System.Threading;using System.Diagnostics;
namespace Synkoz {
 internal sealed class GmAudioStatsR1 {
  internal long SubmittedFrames,Underruns,MaxRefillUs;internal volatile bool Mmcss;internal volatile int Queued;
  internal void Refill(long ticks){long us=ticks*1000000/Stopwatch.Frequency;if(us>MaxRefillUs)MaxRefillUs=us;}
  internal string Summary{get{return "ruptures "+Interlocked.Read(ref Underruns)+" · réserve "+Queued+" blocs";}}
 }
 internal sealed class GmPriorityR1:IDisposable {
  [DllImport("avrt.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern IntPtr AvSetMmThreadCharacteristics(string task,out uint index);
  [DllImport("avrt.dll",SetLastError=true)]static extern bool AvSetMmThreadPriority(IntPtr handle,int priority);
  [DllImport("avrt.dll")]static extern bool AvRevertMmThreadCharacteristics(IntPtr handle);
  IntPtr handle;internal GmPriorityR1(GmAudioStatsR1 stats){uint index;handle=AvSetMmThreadCharacteristics("Pro Audio",out index);stats.Mmcss=handle!=IntPtr.Zero;if(handle!=IntPtr.Zero)AvSetMmThreadPriority(handle,1);else LogR9.Write("GM AUDIO : MMCSS indisponible, erreur "+Marshal.GetLastWin32Error()+" ; priorité AboveNormal utilisée.");}
  public void Dispose(){if(handle!=IntPtr.Zero){AvRevertMmThreadCharacteristics(handle);handle=IntPtr.Zero;}}
 }
 // All methods run on the owning audio thread. The event wakes on buffer returns.
 // Headers are prepared once; playback starts only after the complete reserve exists.
 internal sealed class GmWave204:IDisposable {
  [StructLayout(LayoutKind.Sequential,Pack=2)]struct Format{public ushort tag,channels;public uint rate,bytes;public ushort align,bits,extra;}
  [StructLayout(LayoutKind.Sequential)]struct Header{public IntPtr data;public uint length,recorded;public UIntPtr user;public uint flags,loops;public IntPtr next;public UIntPtr reserved;}
  [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Auto)]struct Caps{public ushort mid,pid;public uint version;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string name;public uint formats;public ushort channels,reserved;public uint support;}
  [DllImport("winmm.dll")]static extern int waveOutGetNumDevs();[DllImport("winmm.dll",CharSet=CharSet.Auto)]static extern int waveOutGetDevCaps(IntPtr d,out Caps c,int size);
  [DllImport("winmm.dll")]static extern int waveOutOpen(out IntPtr h,int device,ref Format f,IntPtr cb,IntPtr instance,uint flags);
  [DllImport("winmm.dll")]static extern int waveOutPrepareHeader(IntPtr h,IntPtr b,int n);[DllImport("winmm.dll")]static extern int waveOutWrite(IntPtr h,IntPtr b,int n);[DllImport("winmm.dll")]static extern int waveOutUnprepareHeader(IntPtr h,IntPtr b,int n);[DllImport("winmm.dll")]static extern int waveOutReset(IntPtr h);[DllImport("winmm.dll")]static extern int waveOutClose(IntPtr h);
  [DllImport("winmm.dll")]static extern int waveOutPause(IntPtr h);[DllImport("winmm.dll")]static extern int waveOutRestart(IntPtr h);
  internal const int BufferCount=6;const int Count=BufferCount;static readonly int Size=Marshal.SizeOf(typeof(Header)),Flags=(int)Marshal.OffsetOf(typeof(Header),"flags");
  readonly AutoResetEvent returned=new AutoResetEvent(false);readonly IntPtr[] headers=new IntPtr[Count],buffers=new IntPtr[Count];readonly bool[] prepared=new bool[Count],inFlight=new bool[Count];readonly GmAudioStatsR1 stats;
  IntPtr handle;int slot;bool started,disposed;internal readonly int Frames;
  static void Check(int n){if(n!=0)throw new IOException("Sortie GM Windows : erreur "+n);}
  public static string[] Outputs(){return LiveMonitorR46.Outputs().ToArray();}
  internal GmWave204(string device):this(device,882,new GmAudioStatsR1()){}
  internal GmWave204(string device,int frames,GmAudioStatsR1 counters){if(frames!=441&&frames!=882&&frames!=1764)throw new ArgumentOutOfRangeException("frames");Frames=frames;stats=counters;
   try{int found=-2;for(int i=0;i<waveOutGetNumDevs();i++){Caps c;if(waveOutGetDevCaps((IntPtr)i,out c,Marshal.SizeOf(typeof(Caps)))==0&&c.name==device){found=i;break;}}if(found==-2)throw new IOException("Sortie GM absente : "+device);
    var f=new Format{tag=1,channels=2,rate=44100,bytes=176400,align=4,bits=16};Check(waveOutOpen(out handle,found,ref f,returned.SafeWaitHandle.DangerousGetHandle(),IntPtr.Zero,0x50000));Check(waveOutPause(handle));
    for(int i=0;i<Count;i++){headers[i]=Marshal.AllocHGlobal(Size);buffers[i]=Marshal.AllocHGlobal(frames*4);Marshal.StructureToPtr(new Header{data=buffers[i],length=(uint)(frames*4)},headers[i],false);Check(waveOutPrepareHeader(handle,headers[i],Size));prepared[i]=true;}
   }catch{Dispose();throw;}
  }
  int Collect(){int queued=0;for(int i=0;i<Count;i++)if(inFlight[i]){if((Marshal.ReadInt32(headers[i],Flags)&1)!=0)inFlight[i]=false;else queued++;}stats.Queued=queued;return queued;}
  internal void Wait(CancellationToken token){
   if(disposed)throw new ObjectDisposedException("GmWave204");
   var handles=new WaitHandle[]{returned,token.WaitHandle};long began=Stopwatch.GetTimestamp();
   while(true){token.ThrowIfCancellationRequested();int queued=Collect();
    if(started&&queued==0){Interlocked.Increment(ref stats.Underruns);Check(waveOutPause(handle));started=false;}
    if(!inFlight[slot])return;
    int result=WaitHandle.WaitAny(handles,1000);if(result==1)token.ThrowIfCancellationRequested();if(result==WaitHandle.WaitTimeout||Stopwatch.GetTimestamp()-began>2*Stopwatch.Frequency)throw new IOException("Sortie GM bloquée ou débranchée.");
   }
  }
  internal void Submit(short[] pcm){if(pcm==null||pcm.Length!=Frames*2)throw new ArgumentException("Taille PCM GM incorrecte.");if(inFlight[slot])throw new InvalidOperationException("Buffer GM encore en lecture.");
   Marshal.Copy(pcm,0,buffers[slot],pcm.Length);Check(waveOutWrite(handle,headers[slot],Size));inFlight[slot]=true;Interlocked.Add(ref stats.SubmittedFrames,Frames);slot=(slot+1)%Count;
   int queued=0;foreach(bool busy in inFlight)if(busy)queued++;stats.Queued=queued;if(!started&&queued==Count){Check(waveOutRestart(handle));started=true;}
  }
  public void Dispose(){if(disposed)return;disposed=true;if(handle!=IntPtr.Zero)waveOutReset(handle);for(int i=0;i<Count;i++){if(prepared[i]&&handle!=IntPtr.Zero)waveOutUnprepareHeader(handle,headers[i],Size);if(headers[i]!=IntPtr.Zero){Marshal.FreeHGlobal(headers[i]);headers[i]=IntPtr.Zero;}if(buffers[i]!=IntPtr.Zero){Marshal.FreeHGlobal(buffers[i]);buffers[i]=IntPtr.Zero;}}if(handle!=IntPtr.Zero){waveOutClose(handle);handle=IntPtr.Zero;}returned.Dispose();stats.Queued=0;}
 }
}
