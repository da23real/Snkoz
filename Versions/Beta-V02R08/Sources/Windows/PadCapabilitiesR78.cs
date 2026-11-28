using System;using System.Runtime.InteropServices;
namespace Synkoz {
 internal static class PadCapabilitiesR78 {
  [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]internal struct Caps {internal ushort Mid,Pid;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]internal string Name;internal uint XMin,XMax,YMin,YMax,ZMin,ZMax,Buttons,PeriodMin,PeriodMax,RMin,RMax,UMin,UMax,VMin,VMax,Flags,MaxAxes,Axes,MaxButtons;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]internal string Registry;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)]internal string Oem;}
  [DllImport("winmm.dll",CharSet=CharSet.Unicode)]static extern uint joyGetDevCapsW(UIntPtr id,out Caps caps,uint size);
  internal static Caps Get(int index){Caps caps;uint error=joyGetDevCapsW((UIntPtr)(uint)index,out caps,(uint)Marshal.SizeOf(typeof(Caps)));if(error!=0)return new Caps();return caps;}
  internal static string Name(int index){var c=Get(index);return (c.Name??"Joystick Windows")+" · "+c.Buttons+" boutons / "+c.Axes+" axes";}
 }
}
