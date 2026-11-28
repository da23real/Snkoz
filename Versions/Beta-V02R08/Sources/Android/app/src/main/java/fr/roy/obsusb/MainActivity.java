package fr.roy.obsusb;

import android.Manifest;
import android.app.*;
import android.content.*;
import android.content.pm.PackageManager;
import android.graphics.Color;
import android.graphics.Matrix;
import android.graphics.SurfaceTexture;
import android.hardware.camera2.*;
import android.net.Uri;
import android.os.*;
import android.view.*;
import android.widget.*;
import org.json.JSONObject;
import java.security.SecureRandom;
import java.util.*;

public final class MainActivity extends Activity implements TextureView.SurfaceTextureListener {
    private CameraEngine engine;
    private CameraService service;
    private boolean bound;
    private TextureView texture;
    private LinearLayout previewRoot;
    private ScrollView controlsPanel;
    private TextView previewBadge;
    private boolean fullscreenPreview, localPending;
    private Button recordLocal, stopLocal;
    private TextView liveState, screenState;
    private LinearLayout screenSettings;
    private final ArrayList<Button> screenChoices=new ArrayList<>();
    private int normalSystemUi;
    private TextView status, detail, folderLabel, link;
    private Button folderButton, defaultButton, stopButton;
    private Spinner cameras, quality, previewRotation; private Button rotateR8,formatR8; private String lastErrorR8="";
    private final ArrayList<String> cameraIds = new ArrayList<>();
    private final Handler ui = new Handler(Looper.getMainLooper());
    private SharedPreferences prefs;
    private boolean resumed, changingUi;
    private String token, serverError = "";
    private int previousWidth,previousHeight,previousRotation=-1,previousRawWidth,previousRawHeight;
    private static void changedText(TextView view,String value){if(!value.contentEquals(view.getText()))view.setText(value);}
    private final ServiceConnection connection=new ServiceConnection(){
        @Override public void onServiceConnected(ComponentName name,IBinder binder){
            service=((CameraService.LocalBinder)binder).getService();engine=service.engine;serverError=service.error;
            if(engine==null){status.setText("SERVICE NOT READY");detail.setText(serverError);return;}
            if(service.retainedTexture!=null && texture.getSurfaceTexture()!=service.retainedTexture)texture.setSurfaceTexture(service.retainedTexture);
            configure();activate();
            engine.previewSource=thisPreview();
            if(Build.VERSION.SDK_INT>=33 && checkSelfPermission(Manifest.permission.POST_NOTIFICATIONS)!=PackageManager.PERMISSION_GRANTED && !prefs.getBoolean("notificationAsked",false)){
                prefs.edit().putBoolean("notificationAsked",true).apply();requestPermissions(new String[]{Manifest.permission.POST_NOTIFICATIONS},3);
            }
        }
        @Override public void onServiceDisconnected(ComponentName name){engine=null;service=null;bound=false;}
    };
    private final Runnable refresh = new Runnable() {
        @Override public void run() { if (engine != null) { engine.tick(); render(); } ui.postDelayed(this, 500); }
    };
    @Override public void onCreate(Bundle saved) {
        super.onCreate(saved);
        prefs = getSharedPreferences("config", MODE_PRIVATE);
        if(!prefs.getBoolean("defaultDestination43",false))prefs.edit().remove("folder").putBoolean("defaultDestination43",true).apply();
        token = prefs.getString("token", "");
        if (token.isEmpty()) {
            byte[] bytes = new byte[6]; new SecureRandom().nextBytes(bytes); StringBuilder b = new StringBuilder();
            for (byte value : bytes) b.append(String.format(Locale.US, "%02X", value));
            token = b.toString(); prefs.edit().putString("token", token).apply();
        }
        getWindow().addFlags(android.view.WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON);buildUi();
        ui.post(refresh);
    }
    private int dp(int n) { return (int)(n*getResources().getDisplayMetrics().density+.5f); }
    private CameraEngine.PreviewSource thisPreview() {
        return () -> {
            java.util.concurrent.CompletableFuture<byte[]> result=new java.util.concurrent.CompletableFuture<>();
            ui.post(() -> {
                android.graphics.Bitmap bitmap=null;
                try {
                    if(!resumed || engine==null || !texture.isAvailable() || !new JSONObject(engine.status()).optString("state").equals("stopped"))throw new IllegalStateException("Open the phone app with recording stopped");
                    int width=texture.getWidth(),height=texture.getHeight();bitmap=texture.getBitmap(480,Math.max(1,480*height/Math.max(1,width)));
                    if(bitmap==null)throw new IllegalStateException("Preview not ready");
                    java.io.ByteArrayOutputStream bytes=new java.io.ByteArrayOutputStream();bitmap.compress(android.graphics.Bitmap.CompressFormat.JPEG,65,bytes);
                    if(!new JSONObject(engine.status()).optString("state").equals("stopped"))throw new IllegalStateException("Preview disabled during recording");
                    result.complete(bytes.toByteArray());
                }catch(Exception e){result.completeExceptionally(e);}finally{if(bitmap!=null)bitmap.recycle();}
            });
            return result;
        };
    }
    private TextView text(String value, int size, int color) {
        TextView t = new TextView(this); t.setText(value); t.setTextSize(size); t.setTextColor(color); t.setPadding(0, dp(3), 0, dp(3)); return t;
    }
    private void buildUi() {
        LinearLayout root = new LinearLayout(this); root.setOrientation(LinearLayout.HORIZONTAL); root.setBackgroundColor(Color.rgb(15, 23, 34)); root.setPadding(dp(12),dp(12),dp(12),dp(12));
        previewRoot=root;
        root.setOnApplyWindowInsetsListener((view, insets) -> {
            if(fullscreenPreview)view.setPadding(0,0,0,0);
            else view.setPadding(dp(12)+insets.getSystemWindowInsetLeft(), dp(12)+insets.getSystemWindowInsetTop(), dp(12)+insets.getSystemWindowInsetRight(), dp(12)+insets.getSystemWindowInsetBottom());
            return insets;
        });
        FrameLayout frame = new FrameLayout(this); frame.setBackgroundColor(Color.BLACK);
        texture = new TextureView(this); texture.setSurfaceTextureListener(this);
        GestureDetector taps=new GestureDetector(this,new GestureDetector.SimpleOnGestureListener(){
            @Override public boolean onDown(MotionEvent e){return true;}
            @Override public boolean onDoubleTap(MotionEvent e){setPreviewFullscreen(!fullscreenPreview);return true;}
        });
        texture.setOnTouchListener((view,event)->taps.onTouchEvent(event));
        texture.addOnLayoutChangeListener((v,l,t,r,b,ol,ot,or,ob)->{previousWidth=-1;render();});
        texture.setImportantForAccessibility(View.IMPORTANT_FOR_ACCESSIBILITY_NO);
        frame.addView(texture, new FrameLayout.LayoutParams(-1,-1));
        TextView badge = text("  LOCAL RECORDING · OPTIONAL USB PC PREVIEW  ", 11, Color.WHITE); badge.setBackgroundColor(0xAA000000);
        previewBadge=badge;badge.setText("  Plein écran  ");badge.setOnClickListener(v->setPreviewFullscreen(true));
        FrameLayout.LayoutParams badgeParams = new FrameLayout.LayoutParams(-1,-2,Gravity.BOTTOM); frame.addView(badge,badgeParams);
        LinearLayout overlay=new LinearLayout(this);overlay.setOrientation(LinearLayout.VERTICAL);overlay.setBackgroundColor(0xAA000000);
        liveState=text("Caméra en préparation",14,Color.WHITE);overlay.addView(liveState);
        LinearLayout actions=new LinearLayout(this);overlay.addView(actions);
        recordLocal=new Button(this);recordLocal.setText("Filmer");actions.addView(recordLocal);
        stopLocal=new Button(this);stopLocal.setText("Arrêter");actions.addView(stopLocal);
        Button display=new Button(this);display.setText("Écran");actions.addView(display);
        recordLocal.setOnClickListener(v->localCommand(true));stopLocal.setOnClickListener(v->localCommand(false));
        screenSettings=new LinearLayout(this);screenSettings.setOrientation(LinearLayout.VERTICAL);screenSettings.setVisibility(View.GONE);overlay.addView(screenSettings);
        screenState=text("",14,Color.WHITE);screenSettings.addView(screenState);
        LinearLayout angles=new LinearLayout(this);screenSettings.addView(angles);
        for(int angle:new int[]{0,90,180,270}){Button b=new Button(this);b.setText(angle+"°");angles.addView(b,new LinearLayout.LayoutParams(0,-2,1));screenChoices.add(b);b.setOnClickListener(v->selectAngle(angle));}
        LinearLayout formats=new LinearLayout(this);screenSettings.addView(formats);
        for(boolean portrait:new boolean[]{true,false}){Button b=new Button(this);b.setText(portrait?"9/16":"16/9");formats.addView(b,new LinearLayout.LayoutParams(0,-2,1));screenChoices.add(b);b.setOnClickListener(v->selectFormat(portrait));}
        display.setOnClickListener(v->screenSettings.setVisibility(screenSettings.getVisibility()==View.VISIBLE?View.GONE:View.VISIBLE));
        frame.addView(overlay,new FrameLayout.LayoutParams(-1,-2,Gravity.TOP));
        root.addView(frame,new LinearLayout.LayoutParams(0,-1,1));
        ScrollView scroll = new ScrollView(this); LinearLayout panel = new LinearLayout(this); panel.setOrientation(LinearLayout.VERTICAL); panel.setPadding(dp(14),0,0,0); scroll.addView(panel);
        controlsPanel=scroll;
        root.addView(scroll,new LinearLayout.LayoutParams(dp(310),-1));
        panel.addView(text("PRISE USB · VA01.36 R44 · 10003644", 22, Color.WHITE));
        panel.addView(text("USB: automatic pairing with Snkoz", 18, Color.rgb(84,214,188)));
        status = text("PREPARING",24,Color.WHITE); panel.addView(status);
        detail = text("",13,Color.LTGRAY); panel.addView(detail);
        link = text("Waiting for the Windows application",13,Color.LTGRAY); panel.addView(link);
        panel.addView(text("Camera",13,Color.LTGRAY)); cameras = new Spinner(this); panel.addView(cameras);
        ArrayList<String> labels = new ArrayList<>();
        try {
            CameraManager manager = (CameraManager)getSystemService(CAMERA_SERVICE);
            for (String id : manager.getCameraIdList()) {
                Integer facing = manager.getCameraCharacteristics(id).get(CameraCharacteristics.LENS_FACING);
                cameraIds.add(id); labels.add((facing != null && facing == CameraCharacteristics.LENS_FACING_FRONT ? "Front" : "Rear") + " · " + id);
            }
        } catch (Exception e) { labels.add("Camera unavailable"); }
        cameras.setAdapter(new ArrayAdapter<>(this,android.R.layout.simple_spinner_dropdown_item,labels));
        int selected = cameraIds.indexOf(prefs.getString("camera",""));
        if (selected < 0) { selected = 0; for(int i=0;i<labels.size();i++) if(labels.get(i).startsWith("Rear")) { selected=i; break; } }
        cameras.setSelection(selected);
        panel.addView(text("Target quality · H.264 + AAC audio",13,Color.LTGRAY));
        quality = new Spinner(this); quality.setAdapter(new ArrayAdapter<>(this,android.R.layout.simple_spinner_dropdown_item,new String[]{"720p · high quality · 6 Mbit/s", "720p · smaller files · 3 Mbit/s", "480p · 1,5 Mbit/s", "360p · 0,8 Mbit/s"}));
        quality.setSelection(Math.max(0,Math.min(3,prefs.getInt("quality939",0)))); panel.addView(quality);
        rotateR8=new Button(this);rotateR8.setText("Rotation ↻ 90°");panel.addView(rotateR8);
        formatR8=new Button(this);formatR8.setText("Format : paysage / portrait");panel.addView(formatR8);
        rotateR8.setOnClickListener(v->{try{selectAngle((new JSONObject(engine.status()).optInt("orientationR8")+90)%360);}catch(Exception e){ErrorsR8.log(this,e.toString());}});
        formatR8.setOnClickListener(v->{try{selectFormat(!portraitFrame());}catch(Exception e){ErrorsR8.log(this,e.toString());}});
        folderLabel = text("",12,Color.LTGRAY); panel.addView(folderLabel); updateFolder();
        folderButton = new Button(this); folderButton.setText("Choose folder / SD card"); panel.addView(folderButton);
        panel.addView(text("Par défaut : DCIM/Camera sur la SD autorisée, sinon sur le téléphone. Choisir un dossier permet de définir une autre destination pour les nouvelles prises.",12,Color.LTGRAY));
        folderButton.setOnClickListener(v -> {
            Intent intent = new Intent(Intent.ACTION_OPEN_DOCUMENT_TREE);
            intent.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION | Intent.FLAG_GRANT_WRITE_URI_PERMISSION | Intent.FLAG_GRANT_PERSISTABLE_URI_PERMISSION);
            startActivityForResult(intent,2);
        });
        defaultButton = new Button(this); defaultButton.setText("DCIM/Camera : SD puis téléphone"); panel.addView(defaultButton);
        defaultButton.setOnClickListener(v -> { prefs.edit().remove("folder").apply(); updateFolder(); configure(); });
        Button sdAccess=new Button(this);sdAccess.setText("Autoriser DCIM sur la SD");panel.addView(sdAccess);
        sdAccess.setOnClickListener(v->{Intent access=VideoDestination.sdAccess(this);if(access!=null)startActivityForResult(access,4);else Toast.makeText(this,"SD déjà autorisée, gérée automatiquement ou absente",Toast.LENGTH_LONG).show();});
        stopButton = new Button(this); stopButton.setText("ARRÊTER LA PRISE SUR CE TÉLÉPHONE"); panel.addView(stopButton);
        stopButton.setOnClickListener(v -> localCommand(false));
        panel.addView(text("Recording continues in the background with the screen off. Use the notification to close the USB camera. Wi-Fi and Bluetooth can remain disabled.",12,Color.LTGRAY));
        Button close=new Button(this);close.setText("Close USB camera");panel.addView(close);
        close.setOnClickListener(v->new AlertDialog.Builder(this).setTitle("Close USB camera ?").setMessage("Any active recording will stop on this phone only.").setNegativeButton("Cancel",null).setPositiveButton("Close",(d,w)->{stopService(new Intent(this,CameraService.class));finish();}).show());
        AdapterView.OnItemSelectedListener listener = new AdapterView.OnItemSelectedListener() {
            @Override public void onItemSelected(AdapterView<?> parent, View view, int position, long id) { if (!changingUi) configure(); }
            @Override public void onNothingSelected(AdapterView<?> parent) {}
        };
        cameras.setOnItemSelectedListener(listener); quality.setOnItemSelectedListener(listener);
        setContentView(root); configure();
    }
    private void localCommand(boolean start){
        if(!start&&engine!=null){try{JSONObject st=new JSONObject(engine.status());if(StopGuard36.pcRecording(st.optString("state"),st.optString("session"))){new AlertDialog.Builder(this).setTitle("PC still recording. Are you sure?").setMessage("Stopping here only stops this phone. Other PC tracks keep recording.").setNegativeButton("Cancel",null).setPositiveButton("Stop",(d,w)->localCommandConfirmed36(false)).show();return;}}catch(Exception e){ErrorsR8.log(this,e.toString());return;}}
        localCommandConfirmed36(start);
    }
    private void localCommandConfirmed36(boolean start){
        if(engine==null||localPending)return;
        try{JSONObject st=new JSONObject(engine.status());localPending=true;render();
            engine.command(start?"start":"stop",start?"local_"+UUID.randomUUID().toString():st.optString("session"))
                .whenComplete((result,error)->ui.post(()->{localPending=false;if(error!=null){ErrorsR8.log(this,error.toString());Toast.makeText(this,error.getMessage(),Toast.LENGTH_LONG).show();}render();}));
        }catch(Exception e){localPending=false;ErrorsR8.log(this,e.toString());}
    }
    private void selectAngle(int angle){
        if(engine==null)return;
        try{JSONObject st=new JSONObject(engine.status());if(!st.optString("state").equals("stopped"))return;
            String id=cameraIds.get(Math.max(0,cameras.getSelectedItemPosition()));
            int current=st.optInt("orientationR8"),correction=prefs.getInt("correctionR8_"+id,0);
            engine.displaySettings(angle,portraitFrame());
            previousRotation=-1;engine.tick();
        }catch(Exception e){ErrorsR8.log(this,e.toString());}
    }
    private boolean portraitFrame(){
        String id=cameraIds.isEmpty()?"":cameraIds.get(Math.max(0,cameras.getSelectedItemPosition()));
        return prefs.getBoolean("portraitFrame42_"+id,true);
    }
    private void selectFormat(boolean portrait){
        if(engine==null||cameraIds.isEmpty())return;
        try{if(!new JSONObject(engine.status()).optString("state").equals("stopped"))return;
            String id=cameraIds.get(Math.max(0,cameras.getSelectedItemPosition()));
            engine.displaySettings(new JSONObject(engine.status()).optInt("orientationR8"),portrait);previousWidth=-1;
        }catch(Exception e){ErrorsR8.log(this,e.toString());}
    }
    private void setPreviewFullscreen(boolean enabled){
        if(fullscreenPreview==enabled)return;
        View decor=getWindow().getDecorView();
        if(enabled)normalSystemUi=decor.getSystemUiVisibility();
        if(enabled && engine!=null){try{selectAngle(new JSONObject(engine.status()).optInt("orientationR8"));}catch(Exception e){ErrorsR8.log(this,e.toString());}}
        fullscreenPreview=enabled;
        if(!enabled)setRequestedOrientation(android.content.pm.ActivityInfo.SCREEN_ORIENTATION_LANDSCAPE);
        controlsPanel.setVisibility(enabled?View.GONE:View.VISIBLE);
        previewBadge.setVisibility(enabled?View.GONE:View.VISIBLE);
        previewRoot.setPadding(enabled?0:dp(12),enabled?0:dp(12),enabled?0:dp(12),enabled?0:dp(12));
        decor.setSystemUiVisibility(enabled?View.SYSTEM_UI_FLAG_FULLSCREEN|View.SYSTEM_UI_FLAG_HIDE_NAVIGATION|View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY|View.SYSTEM_UI_FLAG_LAYOUT_FULLSCREEN|View.SYSTEM_UI_FLAG_LAYOUT_HIDE_NAVIGATION|View.SYSTEM_UI_FLAG_LAYOUT_STABLE:normalSystemUi);
        previewRoot.requestApplyInsets();previousWidth=-1;texture.requestLayout();
    }
    @Override public void onBackPressed(){if(fullscreenPreview)setPreviewFullscreen(false);else super.onBackPressed();}
    private int rotation() {
        int value = getWindowManager().getDefaultDisplay().getRotation();
        return value == Surface.ROTATION_90 ? 90 : value == Surface.ROTATION_180 ? 180 : value == Surface.ROTATION_270 ? 270 : 0;
    }
    private void configure() {
        if (cameraIds.isEmpty()) return;
        int pos = Math.max(0,cameras.getSelectedItemPosition()); String id = cameraIds.get(pos); int q=Math.max(0,quality.getSelectedItemPosition()); int height=new int[]{720,720,480,360}[q];int bitrate=new int[]{6000000,3000000,1500000,800000}[q];
        prefs.edit().putString("camera",id).putInt("height",height).putInt("quality939",q).apply();
        if(engine!=null)engine.configure(id,height,prefs.getString("folder",""),rotation(),bitrate);
    }
    private void updateFolder() {
        String folder = prefs.getString("folder","");
        folderLabel.setText(folder.isEmpty()?"Destination : SD/DCIM/Camera, sinon téléphone/DCIM/Camera":"Destination : "+Uri.decode(folder));
    }
    @Override protected void onActivityResult(int request,int result,Intent data) {
        super.onActivityResult(request,result,data);
        if(request==4 && result==RESULT_OK && data!=null && data.getData()!=null){try{getContentResolver().takePersistableUriPermission(data.getData(),data.getFlags() & (Intent.FLAG_GRANT_READ_URI_PERMISSION|Intent.FLAG_GRANT_WRITE_URI_PERMISSION));updateFolder();}catch(Exception e){ErrorsR8.log(this,e.toString());}}
        if(request==2 && result==RESULT_OK && data!=null && data.getData()!=null) {
            try {
                Uri uri=data.getData(); getContentResolver().takePersistableUriPermission(uri,data.getFlags() & (Intent.FLAG_GRANT_READ_URI_PERMISSION|Intent.FLAG_GRANT_WRITE_URI_PERMISSION));
                prefs.edit().putString("folder",uri.toString()).apply(); updateFolder(); configure();
            } catch(Exception e) { Toast.makeText(this,"Folder rejected: " + e.getMessage(),Toast.LENGTH_LONG).show(); }
        }
    }
    private void render() {
        if(engine==null)return;
        try {
            JSONObject j=new JSONObject(engine.status()); String state=j.optString("state"); boolean idle=state.equals("stopped");
            String label=state.equals("recording")?"RECORDING":state.equals("paused")?"PAUSED":state.equals("starting")?"STARTING":j.optBoolean("ready")?"READY FOR PC":"CAMERA NOT READY";
            changedText(status,label);int color=state.equals("recording")?Color.rgb(255,105,110):Color.rgb(84,214,188);if(status.getCurrentTextColor()!=color)status.setTextColor(color);
            long seconds=j.optLong("durationMs")/1000;
            String message=String.format(Locale.FRANCE,"%02d:%02d · %d × %d\n%s",seconds/60,seconds%60,j.optInt("width"),j.optInt("height"),j.optString("file"));
            if(!j.optString("error").isEmpty()) message+="\n"+j.optString("error");
            if(!j.optString("destination").isEmpty())message+="\n"+j.optString("destination");
            if(!serverError.isEmpty()) message+="\n"+serverError;
            JSONObject timing=j.optJSONObject("timing");JSONObject marker=timing==null?null:timing.optJSONObject("musicMarker");
            if(marker!=null && marker.has("pcEpoch"))message+="\nMusical start: "+new java.text.SimpleDateFormat("HH:mm:ss.SSS",Locale.FRANCE).format(new Date((long)(marker.optDouble("pcEpoch")*1000)));
            changedText(detail,message);String errorR8=j.optString("error");if(!errorR8.isEmpty()&&!errorR8.equals(lastErrorR8))ErrorsR8.show(this,errorR8);lastErrorR8=errorR8;
            View frame=(View)texture.getParent();float ratio=portraitFrame()?9f/16f:16f/9f;
            int fw=frame.getWidth(),fh=frame.getHeight();
            if(fw>0&&fh>0){int tw=Math.min(fw,Math.round(fh*ratio)),th=Math.min(fh,Math.round(fw/ratio));
                FrameLayout.LayoutParams lp=(FrameLayout.LayoutParams)texture.getLayoutParams();
                if(lp.width!=tw||lp.height!=th){lp.width=tw;lp.height=th;lp.gravity=Gravity.CENTER;texture.setLayoutParams(lp);}}
            int angle=j.optInt("orientationR8");
            if(fullscreenPreview){int requested=!portraitFrame()?android.content.pm.ActivityInfo.SCREEN_ORIENTATION_LANDSCAPE:android.content.pm.ActivityInfo.SCREEN_ORIENTATION_PORTRAIT;if(getRequestedOrientation()!=requested)setRequestedOrientation(requested);}
            String format=portraitFrame()?"9/16":"16/9";
            changedText(rotateR8,"Rotation : "+angle+"°");
            changedText(screenState,"Rotation : "+angle+"° · Format : "+format);
            changedText(liveState,(state.equals("recording")?"● ENREGISTREMENT ":state.equals("paused")?"PAUSE ":idle?"PRÊT ":"DÉMARRAGE ")+String.format(Locale.FRANCE,"%02d:%02d",seconds/60,seconds%60)+" · "+angle+"° · "+format);
            liveState.setTextColor(state.equals("recording")?Color.RED:Color.WHITE);
            recordLocal.setEnabled(idle&&j.optBoolean("ready")&&!localPending);stopLocal.setEnabled((state.equals("recording")||state.equals("paused"))&&!localPending);
            for(int n=0;n<screenChoices.size();n++){Button choice=screenChoices.get(n);choice.setEnabled(idle&&!localPending);choice.setTextColor((n<4?n*90==angle:(n==4)==portraitFrame())?Color.rgb(84,214,188):Color.WHITE);}
            long age=j.optLong("linkAgeMs",-1);
            changedText(link,age<0?"Waiting for PC software":"Prise locale : le câble USB peut être débranché");
            rotateR8.setEnabled(idle);formatR8.setEnabled(idle);formatR8.setText(portraitFrame()?"Format : 9/16":"Format : 16/9");cameras.setEnabled(idle); quality.setEnabled(idle); folderButton.setEnabled(idle); defaultButton.setEnabled(idle); stopButton.setEnabled(!idle);
        } catch(Exception ignored) {}
    }
    private boolean permissions() { return checkSelfPermission(Manifest.permission.CAMERA)==PackageManager.PERMISSION_GRANTED && checkSelfPermission(Manifest.permission.RECORD_AUDIO)==PackageManager.PERMISSION_GRANTED; }
    private void ensureService(){
        if(!resumed || !permissions())return;
        if(service!=null && !service.running){if(bound)unbindService(connection);bound=false;service=null;engine=null;}
        if(!bound){Intent intent=new Intent(this,CameraService.class);startForegroundService(intent);bound=bindService(intent,connection,BIND_AUTO_CREATE);}
        else activate();
    }
    private void activate() {
        if(resumed && engine!=null && service!=null && texture.isAvailable() && permissions()) {
            engine.previewSource=thisPreview();
            if(service.retainedTexture==null)service.retainedTexture=texture.getSurfaceTexture();
            else if(texture.getSurfaceTexture()!=service.retainedTexture)texture.setSurfaceTexture(service.retainedTexture);
            engine.activate(service.retainedTexture,rotation());
        }
    }
    @Override protected void onResume() { super.onResume(); resumed=true; if(!permissions() || (Build.VERSION.SDK_INT<=28 && checkSelfPermission(Manifest.permission.WRITE_EXTERNAL_STORAGE)!=PackageManager.PERMISSION_GRANTED)) requestPermissions(Build.VERSION.SDK_INT<=28?new String[]{Manifest.permission.CAMERA,Manifest.permission.RECORD_AUDIO,Manifest.permission.WRITE_EXTERNAL_STORAGE}:new String[]{Manifest.permission.CAMERA,Manifest.permission.RECORD_AUDIO},1); else ensureService(); }
    @Override protected void onPause() { resumed=false; if(engine!=null){engine.previewSource=null;engine.setPreviewVisible(false);} super.onPause(); }
    @Override protected void onDestroy() { ui.removeCallbacks(refresh);if(bound)unbindService(connection);bound=false;super.onDestroy(); }
    @Override public void onRequestPermissionsResult(int request,String[] names,int[] grants) {
        super.onRequestPermissionsResult(request,names,grants);
        if(permissions())ensureService();else Toast.makeText(this,"Camera et microphone requis pour enregistrer avec le son",Toast.LENGTH_LONG).show();
    }
    @Override public void onSurfaceTextureAvailable(SurfaceTexture t,int w,int h) { activate(); }
    @Override public void onSurfaceTextureSizeChanged(SurfaceTexture t,int w,int h) {}
    @Override public boolean onSurfaceTextureDestroyed(SurfaceTexture t) { if(engine!=null)engine.setPreviewVisible(false); return service==null || service.retainedTexture!=t; }
    @Override public void onSurfaceTextureUpdated(SurfaceTexture t) {}
}



