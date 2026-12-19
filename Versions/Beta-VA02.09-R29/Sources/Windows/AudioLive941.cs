using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
namespace Synkoz {
 public sealed class AudioLive941:IDisposable { internal const int BufferCountR14=4;
  [StructLayout(LayoutKind.Sequential,Pack=2)]struct Format{public ushort tag,channels;public uint rate,bytes;public ushort align,bits,extra;}
  [StructLayout(LayoutKind.Sequential)]struct Header{public IntPtr data;public uint length,recorded;public UIntPtr user;public uint flags,loops;public IntPtr next;public UIntPtr reserved;}
  [DllImport("winmm.dll")]static extern int waveOutOpen(out IntPtr h,int device,ref Format format,IntPtr callback,IntPtr instance,uint flags);
  [DllImport("winmm.dll")]static extern int waveOutPrepareHeader(IntPtr h,IntPtr header,int size);
  [DllImport("winmm.dll")]static extern int waveOutWrite(IntPtr h,IntPtr header,int size);
  [DllImport("winmm.dll")]static extern int waveOutUnprepareHeader(IntPtr h,IntPtr header,int size);
  [DllImport("winmm.dll")]static extern int waveOutReset(IntPtr h);
  [DllImport("winmm.dll")]static extern int waveOutClose(IntPtr h);
  [StructLayout(LayoutKind.Sequential)]struct PositionR06{public uint type,value,reserved;}[DllImport("winmm.dll")]static extern int waveOutGetPosition(IntPtr h,ref PositionR06 position,int size);IntPtr outputHandleR06;internal Func<byte[]> RenderR06;internal double OriginR06;internal double OutputSecondsR06{get{var h=outputHandleR06;if(h==IntPtr.Zero)return 0;var p=new PositionR06{type=2};if(waveOutGetPosition(h,ref p,Marshal.SizeOf(typeof(PositionR06)))!=0)return 0;return p.type==2?p.value/48000.0:p.type==4?p.value/192000.0:p.value/1000.0;}}readonly CancellationTokenSource cancel=new CancellationTokenSource();Task task;public volatile string Error;public volatile AudioFxR2 Settings;public bool Running{get{return task!=null&&!task.IsCompleted;}}
  public void Start(byte[] pcm){if(Running)return;task=Task.Run(()=>{try{Play(pcm,cancel.Token);}catch(Exception ex){Error=ex.GetBaseException().Message;}});}
  static void Check(int error){if(error!=0)throw new Exception("Lecture audio Windows : "+error);}
  void Play(byte[] pcm,CancellationToken token){IntPtr h;var format=new Format{tag=1,channels=2,rate=48000,bytes=192000,align=4,bits=16};Check(waveOutOpen(out h,-1,ref format,IntPtr.Zero,IntPtr.Zero,0));outputHandleR06=h;int size=Marshal.SizeOf(typeof(Header));var headers=new IntPtr[BufferCountR14];var buffers=new IntPtr[BufferCountR14];var prepared=new bool[BufferCountR14];var bytes=new byte[3840];AudioFxR2 previous=null;Dsp941 dsp=null;double nextControl206=double.NegativeInfinity;int position=0;try{for(int i=0;i<BufferCountR14;i++){headers[i]=Marshal.AllocHGlobal(size);buffers[i]=Marshal.AllocHGlobal(bytes.Length);}int turn=0;while(!token.IsCancellationRequested){int slot=turn++%BufferCountR14;IntPtr header=headers[slot];if(prepared[slot]){while(!token.IsCancellationRequested&&(((Header)Marshal.PtrToStructure(header,typeof(Header))).flags&1)==0)Thread.Sleep(1);if(token.IsCancellationRequested)break;Check(waveOutUnprepareHeader(h,header,size));prepared[slot]=false;}var settings=Settings;if(settings!=previous){if(dsp==null)dsp=new Dsp941(settings??new AudioFxR2());else dsp.Update(settings??new AudioFxR2());previous=settings;nextControl206=double.NegativeInfinity;}if(RenderR06!=null){var rendered=RenderR06();Buffer.BlockCopy(rendered,0,bytes,0,bytes.Length);}else for(int i=0;i<bytes.Length;i+=4){if(position+3>=pcm.Length){position=0;nextControl206=double.NegativeInfinity;}double left=BitConverter.ToInt16(pcm,position)/32768.0,right=BitConverter.ToInt16(pcm,position+2)/32768.0;position+=4;double controlTime206=(position/4.0-1)/48000+OriginR06;if(controlTime206>=nextControl206){dsp.PreviewUpdate(controlTime206,null,false);nextControl206=controlTime206+1;}dsp.ProcessPreview(ref left,ref right);short l=(short)Math.Round(Math.Max(-1,Math.Min(.99996,left))*32768),r=(short)Math.Round(Math.Max(-1,Math.Min(.99996,right))*32768);bytes[i]=(byte)l;bytes[i+1]=(byte)(l>>8);bytes[i+2]=(byte)r;bytes[i+3]=(byte)(r>>8);}Marshal.Copy(bytes,0,buffers[slot],bytes.Length);Marshal.StructureToPtr(new Header{data=buffers[slot],length=(uint)bytes.Length},header,false);Check(waveOutPrepareHeader(h,header,size));prepared[slot]=true;Check(waveOutWrite(h,header,size));}}finally{outputHandleR06=IntPtr.Zero;waveOutReset(h);for(int i=0;i<BufferCountR14;i++){if(prepared[i])waveOutUnprepareHeader(h,headers[i],size);if(buffers[i]!=IntPtr.Zero)Marshal.FreeHGlobal(buffers[i]);if(headers[i]!=IntPtr.Zero)Marshal.FreeHGlobal(headers[i]);}waveOutClose(h);}}
  public void Dispose(){cancel.Cancel();try{if(task!=null)task.GetAwaiter().GetResult();}finally{cancel.Dispose();}}
 }
}
