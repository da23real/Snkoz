package fr.roy.obsusb;

import android.graphics.SurfaceTexture;
import android.opengl.*;
import android.os.Handler;
import android.view.Surface;
import java.nio.*;

/** All EGL calls, including SurfaceTexture callbacks, run on the camera handler. */
public final class FrameRenderer {
    private EGLDisplay display=EGL14.EGL_NO_DISPLAY;
    private EGLContext context=EGL14.EGL_NO_CONTEXT;
    private EGLConfig config;
    private EGLSurface idle=EGL14.EGL_NO_SURFACE,screen=EGL14.EGL_NO_SURFACE,encoder=EGL14.EGL_NO_SURFACE;
    private Surface screenSurface;
    public Surface input;
    private SurfaceTexture source;
    private int texture,program,position,uv,transform,sampler;
    private final float[] st=new float[16];
    private final FloatBuffer vertices=buffer(new float[]{-1,-1,1,-1,-1,1,1,1});
    private FloatBuffer coords;
    private int width,height,rawWidth,rawHeight,angle,nativeAngle=-1;
    private boolean visible=true,recording,closed;
    private final java.util.function.Consumer<Exception> failure;
    public long renderedFrames,encodedFrames;
    private static FloatBuffer buffer(float[] a){FloatBuffer b=ByteBuffer.allocateDirect(a.length*4).order(ByteOrder.nativeOrder()).asFloatBuffer();b.put(a).position(0);return b;}
    public FrameRenderer(SurfaceTexture destination,int rawWidth,int rawHeight,Handler handler,java.util.function.Consumer<Exception> failure){
        this.failure=failure;
        try{
            display=EGL14.eglGetDisplay(EGL14.EGL_DEFAULT_DISPLAY);
            if(!EGL14.eglInitialize(display,new int[2],0,new int[2],0))throw new IllegalStateException("EGL initialize");
            int[] attrs={EGL14.EGL_RED_SIZE,8,EGL14.EGL_GREEN_SIZE,8,EGL14.EGL_BLUE_SIZE,8,EGL14.EGL_ALPHA_SIZE,8,EGL14.EGL_RENDERABLE_TYPE,EGL14.EGL_OPENGL_ES2_BIT,EGL14.EGL_SURFACE_TYPE,EGL14.EGL_WINDOW_BIT|EGL14.EGL_PBUFFER_BIT,0x3142,1,EGL14.EGL_NONE};
            EGLConfig[] configs=new EGLConfig[1];int[] count=new int[1];
            if(!EGL14.eglChooseConfig(display,attrs,0,configs,0,1,count,0)||count[0]==0)throw new IllegalStateException("EGL recordable config");config=configs[0];
            context=EGL14.eglCreateContext(display,config,EGL14.EGL_NO_CONTEXT,new int[]{EGL14.EGL_CONTEXT_CLIENT_VERSION,2,EGL14.EGL_NONE},0);
            idle=EGL14.eglCreatePbufferSurface(display,config,new int[]{EGL14.EGL_WIDTH,1,EGL14.EGL_HEIGHT,1,EGL14.EGL_NONE},0);current(idle);
            int vs=shader(GLES20.GL_VERTEX_SHADER,"attribute vec2 p; attribute vec2 uv; uniform mat4 st; varying vec2 t; void main(){ gl_Position=vec4(p,0.,1.); t=(st*vec4(uv,0.,1.)).xy; }");
            int fs=shader(GLES20.GL_FRAGMENT_SHADER,"#extension GL_OES_EGL_image_external : require\nprecision mediump float; varying vec2 t; uniform samplerExternalOES image; void main(){gl_FragColor=texture2D(image,t);}");
            program=GLES20.glCreateProgram();GLES20.glAttachShader(program,vs);GLES20.glAttachShader(program,fs);GLES20.glLinkProgram(program);int[] ok=new int[1];GLES20.glGetProgramiv(program,GLES20.GL_LINK_STATUS,ok,0);if(ok[0]==0)throw new IllegalStateException(GLES20.glGetProgramInfoLog(program));GLES20.glDeleteShader(vs);GLES20.glDeleteShader(fs);
            position=GLES20.glGetAttribLocation(program,"p");uv=GLES20.glGetAttribLocation(program,"uv");transform=GLES20.glGetUniformLocation(program,"st");sampler=GLES20.glGetUniformLocation(program,"image");
            int[] id=new int[1];GLES20.glGenTextures(1,id,0);texture=id[0];GLES20.glBindTexture(GLES11Ext.GL_TEXTURE_EXTERNAL_OES,texture);
            GLES20.glTexParameteri(GLES11Ext.GL_TEXTURE_EXTERNAL_OES,GLES20.GL_TEXTURE_MIN_FILTER,GLES20.GL_LINEAR);GLES20.glTexParameteri(GLES11Ext.GL_TEXTURE_EXTERNAL_OES,GLES20.GL_TEXTURE_MAG_FILTER,GLES20.GL_LINEAR);GLES20.glTexParameteri(GLES11Ext.GL_TEXTURE_EXTERNAL_OES,GLES20.GL_TEXTURE_WRAP_S,GLES20.GL_CLAMP_TO_EDGE);GLES20.glTexParameteri(GLES11Ext.GL_TEXTURE_EXTERNAL_OES,GLES20.GL_TEXTURE_WRAP_T,GLES20.GL_CLAMP_TO_EDGE);
            source=new SurfaceTexture(texture);source.setDefaultBufferSize(rawWidth,rawHeight);input=new Surface(source);
            screenSurface=new Surface(destination);screen=window(screenSurface);
            source.setOnFrameAvailableListener(t->{if(closed)return;try{frame();}catch(Exception e){recording=false;failure.accept(e);}},handler);
        }catch(RuntimeException e){close();throw e;}
    }
    private int shader(int type,String text){int s=GLES20.glCreateShader(type);GLES20.glShaderSource(s,text);GLES20.glCompileShader(s);int[] ok=new int[1];GLES20.glGetShaderiv(s,GLES20.GL_COMPILE_STATUS,ok,0);if(ok[0]==0)throw new IllegalStateException(GLES20.glGetShaderInfoLog(s));return s;}
    private void current(EGLSurface s){if(!EGL14.eglMakeCurrent(display,s,s,context))throw new IllegalStateException("EGL current: "+EGL14.eglGetError());}
    private EGLSurface window(Surface s){EGLSurface v=EGL14.eglCreateWindowSurface(display,config,s,new int[]{EGL14.EGL_NONE},0);if(v==EGL14.EGL_NO_SURFACE)throw new IllegalStateException("EGL window: "+EGL14.eglGetError());return v;}
    public void geometry(int rw,int rh,int w,int h,int degrees){width=w;height=h;rawWidth=rw;rawHeight=rh;angle=degrees;nativeAngle=-1;}
    public void visible(boolean value){visible=value;}
    public void attachEncoder(Surface s){detachEncoder();encoder=window(s);encodedFrames=0;}
    public void recording(boolean value){recording=value;}
    public void detachEncoder(){recording=false;if(encoder!=EGL14.EGL_NO_SURFACE){current(idle);EGL14.eglDestroySurface(display,encoder);encoder=EGL14.EGL_NO_SURFACE;}}
    private void frame(){
        current(idle);source.updateTexImage();source.getTransformMatrix(st);if(width==0)return;
        int producer=FrameGeometry.producerRotation(st);
        if(producer!=nativeAngle){coords=buffer(FrameGeometry.producerCoordinates(rawWidth,rawHeight,width,height,angle,st));nativeAngle=producer;}
        if(visible){int[] w=new int[1],h=new int[1];EGL14.eglQuerySurface(display,screen,EGL14.EGL_WIDTH,w,0);EGL14.eglQuerySurface(display,screen,EGL14.EGL_HEIGHT,h,0);draw(screen,w[0],h[0],false);renderedFrames++;}
        if(recording&&encoder!=EGL14.EGL_NO_SURFACE){draw(encoder,width,height,true);encodedFrames++;}
    }
    private void draw(EGLSurface target,int w,int h,boolean video){
        current(target);GLES20.glViewport(0,0,w,h);GLES20.glUseProgram(program);GLES20.glActiveTexture(GLES20.GL_TEXTURE0);GLES20.glBindTexture(GLES11Ext.GL_TEXTURE_EXTERNAL_OES,texture);GLES20.glUniform1i(sampler,0);GLES20.glUniformMatrix4fv(transform,1,false,st,0);
        vertices.position(0);coords.position(0);GLES20.glEnableVertexAttribArray(position);GLES20.glEnableVertexAttribArray(uv);GLES20.glVertexAttribPointer(position,2,GLES20.GL_FLOAT,false,0,vertices);GLES20.glVertexAttribPointer(uv,2,GLES20.GL_FLOAT,false,0,coords);GLES20.glDrawArrays(GLES20.GL_TRIANGLE_STRIP,0,4);
        if(video)EGLExt.eglPresentationTimeANDROID(display,target,source.getTimestamp());
        if(!EGL14.eglSwapBuffers(display,target))throw new IllegalStateException("EGL swap: "+EGL14.eglGetError());
    }
    public void close(){closed=true;recording=false;
        if(source!=null)source.setOnFrameAvailableListener(null);
        if(display!=EGL14.EGL_NO_DISPLAY){if(context!=EGL14.EGL_NO_CONTEXT&&idle!=EGL14.EGL_NO_SURFACE){current(idle);if(program!=0)GLES20.glDeleteProgram(program);if(texture!=0)GLES20.glDeleteTextures(1,new int[]{texture},0);}
            if(encoder!=EGL14.EGL_NO_SURFACE)EGL14.eglDestroySurface(display,encoder);if(screen!=EGL14.EGL_NO_SURFACE)EGL14.eglDestroySurface(display,screen);
            EGL14.eglMakeCurrent(display,EGL14.EGL_NO_SURFACE,EGL14.EGL_NO_SURFACE,EGL14.EGL_NO_CONTEXT);if(idle!=EGL14.EGL_NO_SURFACE)EGL14.eglDestroySurface(display,idle);if(context!=EGL14.EGL_NO_CONTEXT)EGL14.eglDestroyContext(display,context);EGL14.eglTerminate(display);EGL14.eglReleaseThread();}
        if(input!=null)input.release();if(source!=null)source.release();if(screenSurface!=null)screenSurface.release();
    }
}
