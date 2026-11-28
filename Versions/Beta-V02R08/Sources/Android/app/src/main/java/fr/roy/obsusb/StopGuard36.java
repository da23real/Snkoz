package fr.roy.obsusb;
public final class StopGuard36 {
 public static boolean pcRecording(String state,String session){return ("recording".equals(state)||"paused".equals(state))&&session!=null&&!session.isEmpty()&&!session.startsWith("local_");}
}
