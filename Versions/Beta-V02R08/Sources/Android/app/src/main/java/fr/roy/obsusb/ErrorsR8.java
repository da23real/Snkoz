package fr.roy.obsusb;
import android.app.Activity;import android.content.Context;import java.io.*;
public final class ErrorsR8 {
 static void show(Activity a,String message){log(a,message);}
 static synchronized void log(Context context,String message){android.util.Log.e("ObsUsbCamera",message);try{File dir=new File(context.getExternalFilesDir(null),"Logs");dir.mkdirs();File file=new File(dir,"errors.log");try(FileWriter writer=new FileWriter(file,true)){writer.write(new java.text.SimpleDateFormat("yyyy-MM-dd HH:mm:ss.SSS",java.util.Locale.US).format(new java.util.Date())+" R9 "+message+"\n");}}catch(Exception e){android.util.Log.e("ObsUsbCamera","Journal inaccessible",e);}}
}

