using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;using System.Text;using System.Threading;
namespace Synkoz {
 public sealed class GpuLayerR86 {public Bitmap Image;public RectangleF Destination;public double Angle,Opacity=1,Contrast=1,Bias;public bool Cache;}
 internal sealed class GpuDeviceR86:IDisposable {
  public string Renderer{get;private set;}public string Version{get;private set;}public int MaxTexture{get;private set;}
  readonly int thread=Thread.CurrentThread.ManagedThreadId;IntPtr window,dc,context;bool disposed;uint fbo,accumulated,output,transient,layerProgram,finalProgram;int width,height;long tick,bytes;
  sealed class Texture {internal uint Id;internal int W,H;internal long Used;}
  readonly Dictionary<Bitmap,Texture> cache=new Dictionary<Bitmap,Texture>();
  const uint TEX=0x0DE1,RGBA=0x1908,BGRA=0x80E1,BYTE=0x1401,FLOAT=0x1406,FBO=0x8D40,COLOR=0x8CE0;
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate void Gen(int n,out uint id);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate void Delete(int n,ref uint id);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate void Bind(uint target,uint id);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate void Attach(uint target,uint attachment,uint textureTarget,uint texture,int level);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate uint Status(uint target);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate uint Create(uint type);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate uint CreateProgram();
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate void One(uint id);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate void Pair(uint a,uint b);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate void Source(uint shader,int count,IntPtr strings,IntPtr lengths);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate void GetValue(uint id,uint name,out int value);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate void GetLog(uint id,int size,out int length,StringBuilder text);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate int Location(uint id,[MarshalAs(UnmanagedType.LPStr)]string name);
  [UnmanagedFunctionPointer(CallingConvention.Winapi)]delegate void Uniform(int location,float value);
  Gen genFbo;Delete deleteFbo;Bind bindFbo;Attach attach;Status status;Create createShader;CreateProgram createProgram;One compileShader,deleteShader,linkProgram,deleteProgram,useProgram;Pair attachShader;Source shaderSource;GetValue shaderValue,programValue;GetLog shaderLog,programLog;Location location;Uniform uniform;
  static T Proc<T>(string name,string alternate=null)where T:class{IntPtr p=GL.wglGetProcAddress(name);if(Bad(p)&&alternate!=null)p=GL.wglGetProcAddress(alternate);if(Bad(p))throw new NotSupportedException("OpenGL : "+name);return Marshal.GetDelegateForFunctionPointer(p,typeof(T)) as T;}
  static bool Bad(IntPtr p){long n=p.ToInt64();return n==0||n==1||n==2||n==3||n==-1;}
  public GpuDeviceR86(){try{window=GL.CreateWindowEx(0,"STATIC","Snkoz GPU",0,0,0,16,16,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);if(window==IntPtr.Zero)throw new InvalidOperationException("Fenetre GPU indisponible.");dc=GL.GetDC(window);var p=new GL.Pfd{Size=(ushort)Marshal.SizeOf(typeof(GL.Pfd)),Version=1,Flags=0x24,ColorBits=32,AlphaBits=8};int format=GL.ChoosePixelFormat(dc,ref p);if(format==0||!GL.SetPixelFormat(dc,format,ref p))throw new InvalidOperationException("Format GPU indisponible.");context=GL.wglCreateContext(dc);if(context==IntPtr.Zero||!GL.wglMakeCurrent(dc,context))throw new InvalidOperationException("Contexte GPU indisponible.");Renderer=Marshal.PtrToStringAnsi(GL.glGetString(0x1F01))??"";Version=Marshal.PtrToStringAnsi(GL.glGetString(0x1F02))??"";string name=Renderer.ToLowerInvariant();if(name.Contains("gdi generic")||name.Contains("basic")||name.Contains("llvmpipe")||name.Contains("softpipe")||name.Contains("software")||name.Contains("swiftshader"))throw new NotSupportedException("OpenGL logiciel : "+Renderer);int max;GL.glGetIntegerv(0x0D33,out max);MaxTexture=max;
   genFbo=Proc<Gen>("glGenFramebuffers","glGenFramebuffersEXT");deleteFbo=Proc<Delete>("glDeleteFramebuffers","glDeleteFramebuffersEXT");bindFbo=Proc<Bind>("glBindFramebuffer","glBindFramebufferEXT");attach=Proc<Attach>("glFramebufferTexture2D","glFramebufferTexture2DEXT");status=Proc<Status>("glCheckFramebufferStatus","glCheckFramebufferStatusEXT");createShader=Proc<Create>("glCreateShader");createProgram=Proc<CreateProgram>("glCreateProgram");compileShader=Proc<One>("glCompileShader");deleteShader=Proc<One>("glDeleteShader");linkProgram=Proc<One>("glLinkProgram");deleteProgram=Proc<One>("glDeleteProgram");useProgram=Proc<One>("glUseProgram");attachShader=Proc<Pair>("glAttachShader");shaderSource=Proc<Source>("glShaderSource");shaderValue=Proc<GetValue>("glGetShaderiv");programValue=Proc<GetValue>("glGetProgramiv");shaderLog=Proc<GetLog>("glGetShaderInfoLog");programLog=Proc<GetLog>("glGetProgramInfoLog");location=Proc<Location>("glGetUniformLocation");uniform=Proc<Uniform>("glUniform1f");
   layerProgram=Program("uniform sampler2D tex;uniform float opacity;uniform float contrast;uniform float bias;varying vec2 uv;void main(){vec4 p=texture2D(tex,uv);vec3 c=p.a>0.0?p.rgb/p.a:vec3(0.0);float a=p.a*opacity;gl_FragColor=vec4(clamp(c*contrast+bias,0.0,1.0)*a,a);}");finalProgram=Program("uniform sampler2D tex;varying vec2 uv;void main(){vec4 p=texture2D(tex,uv);gl_FragColor=p.a>0.0?vec4(clamp(p.rgb/p.a,0.0,1.0),p.a):vec4(0.0);}");genFbo(1,out fbo);GL.glGenTextures(1,out transient);Check("init");
  }catch{Dispose();throw;}}
  uint Shader(uint type,string text){uint shader=createShader(type);IntPtr source=IntPtr.Zero,strings=IntPtr.Zero;try{source=Marshal.StringToHGlobalAnsi("#version 120\n"+text);strings=Marshal.AllocHGlobal(IntPtr.Size);Marshal.WriteIntPtr(strings,source);shaderSource(shader,1,strings,IntPtr.Zero);compileShader(shader);int ok;shaderValue(shader,0x8B81,out ok);if(ok==0){var log=new StringBuilder(8192);int size;shaderLog(shader,8192,out size,log);throw new InvalidOperationException("Shader GPU : "+log);}return shader;}catch{deleteShader(shader);throw;}finally{if(strings!=IntPtr.Zero)Marshal.FreeHGlobal(strings);if(source!=IntPtr.Zero)Marshal.FreeHGlobal(source);}}
  uint Program(string fragment){uint vertex=0,pixel=0,program=0;try{vertex=Shader(0x8B31,"varying vec2 uv;void main(){gl_Position=gl_ModelViewProjectionMatrix*gl_Vertex;uv=gl_MultiTexCoord0.xy;}");pixel=Shader(0x8B30,fragment);program=createProgram();attachShader(program,vertex);attachShader(program,pixel);linkProgram(program);int ok;programValue(program,0x8B82,out ok);if(ok==0){var log=new StringBuilder(8192);int size;programLog(program,8192,out size,log);throw new InvalidOperationException("Programme GPU : "+log);}return program;}catch{if(program!=0)deleteProgram(program);throw;}finally{if(vertex!=0)deleteShader(vertex);if(pixel!=0)deleteShader(pixel);}}
  static bool Finite(double x){return !double.IsNaN(x)&&!double.IsInfinity(x);}
  void Owner(){if(disposed)throw new ObjectDisposedException("GpuDeviceR86");if(Thread.CurrentThread.ManagedThreadId!=thread)throw new InvalidOperationException("Thread GPU incorrect.");if(GL.wglGetCurrentContext()!=context&&!GL.wglMakeCurrent(dc,context))throw new InvalidOperationException("Contexte GPU perdu.");}
  void Size(int w,int h){if(w<=0||h<=0||w>Math.Min(8192,MaxTexture)||h>Math.Min(8192,MaxTexture)||(long)w*h>16000000)throw new ArgumentOutOfRangeException("size","Image hors limites du GPU.");}
  void TextureSettings(){GL.glTexParameteri(TEX,0x2801,0x2601);GL.glTexParameteri(TEX,0x2800,0x2601);GL.glTexParameteri(TEX,0x2802,0x812F);GL.glTexParameteri(TEX,0x2803,0x812F);}
  uint Target(int w,int h,bool floating){uint id;GL.glGenTextures(1,out id);try{GL.glBindTexture(TEX,id);TextureSettings();GL.glTexImage2D(TEX,0,floating?0x881A:0x8058,w,h,0,RGBA,floating?FLOAT:BYTE,IntPtr.Zero);Check("texture");return id;}catch{GL.glDeleteTextures(1,ref id);throw;}}
  void Targets(int w,int h){if(w==width&&h==height)return;DropTargets();try{accumulated=Target(w,h,true);output=Target(w,h,false);width=w;height=h;}catch{DropTargets();throw;}}
  void AttachTarget(uint id){bindFbo(FBO,fbo);attach(FBO,COLOR,TEX,id,0);if(status(FBO)!=0x8CD5)throw new NotSupportedException("Framebuffer GPU incomplet.");GL.glDrawBuffer(COLOR);GL.glReadBuffer(COLOR);}
  void DropTargets(){if(accumulated!=0)GL.glDeleteTextures(1,ref accumulated);if(output!=0)GL.glDeleteTextures(1,ref output);accumulated=output=0;width=height=0;}
  uint Upload(Bitmap image,bool keep){int w=image.Width,h=image.Height;Size(w,h);Texture found;if(keep&&cache.TryGetValue(image,out found)){found.Used=++tick;return found.Id;}uint id=transient;long size=(long)w*h*4;bool retain=keep&&size<=128L*1024*1024;if(retain){while(cache.Count>=64||bytes+size>128L*1024*1024)Evict();GL.glGenTextures(1,out id);}try{GL.glBindTexture(TEX,id);TextureSettings();GL.glPixelStorei(0x0CF5,4);var bits=image.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);try{if(bits.Stride==w*4)GL.glTexImage2D(TEX,0,0x8058,w,h,0,BGRA,BYTE,bits.Scan0);else{var data=new byte[w*h*4];for(int y=0;y<h;y++)Marshal.Copy(IntPtr.Add(bits.Scan0,y*bits.Stride),data,y*w*4,w*4);var pin=GCHandle.Alloc(data,GCHandleType.Pinned);try{GL.glTexImage2D(TEX,0,0x8058,w,h,0,BGRA,BYTE,pin.AddrOfPinnedObject());}finally{pin.Free();}}}finally{image.UnlockBits(bits);}Check("transfert");if(retain){cache.Add(image,new Texture{Id=id,W=w,H=h,Used=++tick});bytes+=size;}return id;}catch{if(retain)GL.glDeleteTextures(1,ref id);throw;}}
  void Evict(){Bitmap key=null;Texture oldest=null;foreach(var p in cache)if(oldest==null||p.Value.Used<oldest.Used){key=p.Key;oldest=p.Value;}if(oldest==null)return;uint id=oldest.Id;GL.glDeleteTextures(1,ref id);cache.Remove(key);bytes-=(long)oldest.W*oldest.H*4;}
  void PurgeDisposed(){var dead=new List<Bitmap>();foreach(var p in cache)try{int w=p.Key.Width;if(w!=p.Value.W)dead.Add(p.Key);}catch(ArgumentException){dead.Add(p.Key);}catch(InvalidOperationException){/* Another caller may be disposing a cached image. Retry its eviction next frame. */}foreach(var key in dead){var t=cache[key];uint id=t.Id;GL.glDeleteTextures(1,ref id);bytes-=(long)t.W*t.H*4;cache.Remove(key);}}
  static void Quad(float left,float top,float right,float bottom){GL.glBegin(7);GL.glTexCoord2f(0,0);GL.glVertex2f(left,top);GL.glTexCoord2f(1,0);GL.glVertex2f(right,top);GL.glTexCoord2f(1,1);GL.glVertex2f(right,bottom);GL.glTexCoord2f(0,1);GL.glVertex2f(left,bottom);GL.glEnd();}
  public Bitmap Render(int w,int h,IList<GpuLayerR86> layers){Owner();Size(w,h);if(layers==null||layers.Count>256)throw new ArgumentException("Calques GPU invalides.");foreach(var l in layers){if(l==null||l.Image==null||!Finite(l.Angle)||!Finite(l.Opacity)||!Finite(l.Contrast)||!Finite(l.Bias)||!Finite(l.Destination.X)||!Finite(l.Destination.Y)||!Finite(l.Destination.Width)||!Finite(l.Destination.Height)||l.Destination.Width<0||l.Destination.Height<0)throw new ArgumentException("Calque GPU invalide.");}PurgeDisposed();Targets(w,h);AttachTarget(accumulated);GL.glViewport(0,0,w,h);GL.glDisable(0x0B71);GL.glDisable(0x0BD0);GL.glMatrixMode(0x1701);GL.glLoadIdentity();GL.glOrtho(0,w,h,0,-1,1);GL.glMatrixMode(0x1700);GL.glLoadIdentity();GL.glClearColor(0,0,0,0);GL.glClear(0x4000);GL.glEnable(0x0BE2);GL.glBlendFunc(1,0x0303);useProgram(layerProgram);
   foreach(var l in layers){if(l.Opacity<=0||l.Destination.Width<=0||l.Destination.Height<=0)continue;uint id=Upload(l.Image,l.Cache);GL.glBindTexture(TEX,id);uniform(location(layerProgram,"opacity"),(float)Math.Min(1,l.Opacity));uniform(location(layerProgram,"contrast"),(float)l.Contrast);uniform(location(layerProgram,"bias"),(float)l.Bias);var d=l.Destination;GL.glLoadIdentity();GL.glTranslatef(d.X+d.Width/2,d.Y+d.Height/2,0);GL.glRotatef((float)l.Angle,0,0,1);Quad(-d.Width/2,-d.Height/2,d.Width/2,d.Height/2);}
   // Second pass unpremultiplies on GPU and flips FBO orientation for top-down Bitmap readback.
   AttachTarget(output);GL.glDisable(0x0BE2);useProgram(finalProgram);GL.glBindTexture(TEX,accumulated);GL.glLoadIdentity();Quad(0,0,w,h);Check("rendu");var result=new Bitmap(w,h,PixelFormat.Format32bppArgb);try{var bits=result.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);try{GL.glPixelStorei(0x0D05,4);GL.glReadPixels(0,0,w,h,BGRA,BYTE,bits.Scan0);Check("lecture");}finally{result.UnlockBits(bits);}return result;}catch{result.Dispose();throw;}finally{useProgram(0);bindFbo(FBO,0);}}
  static void Check(string step){uint e=GL.glGetError();if(e!=0)throw new InvalidOperationException("GPU "+step+" : 0x"+e.ToString("X"));}
  public void Dispose(){if(disposed)return;if(Thread.CurrentThread.ManagedThreadId!=thread)throw new InvalidOperationException("Liberation GPU sur mauvais thread.");disposed=true;if(context!=IntPtr.Zero){GL.wglMakeCurrent(dc,context);while(cache.Count>0)Evict();DropTargets();if(transient!=0)GL.glDeleteTextures(1,ref transient);if(fbo!=0&&deleteFbo!=null)deleteFbo(1,ref fbo);if(deleteProgram!=null){if(layerProgram!=0)deleteProgram(layerProgram);if(finalProgram!=0)deleteProgram(finalProgram);}GL.wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);GL.wglDeleteContext(context);context=IntPtr.Zero;}if(dc!=IntPtr.Zero){GL.ReleaseDC(window,dc);dc=IntPtr.Zero;}if(window!=IntPtr.Zero){GL.DestroyWindow(window);window=IntPtr.Zero;}}
  static class GL {
   [StructLayout(LayoutKind.Sequential)]internal struct Pfd{internal ushort Size,Version;internal uint Flags;internal byte PixelType,ColorBits,RedBits,RedShift,GreenBits,GreenShift,BlueBits,BlueShift,AlphaBits,AlphaShift,AccumBits,AccumRedBits,AccumGreenBits,AccumBlueBits,AccumAlphaBits,DepthBits,StencilBits,AuxBuffers,LayerType,Reserved;internal uint LayerMask,VisibleMask,DamageMask;}
   [DllImport("user32.dll",CharSet=CharSet.Unicode)]internal static extern IntPtr CreateWindowEx(uint ex,string cls,string title,uint style,int x,int y,int w,int h,IntPtr parent,IntPtr menu,IntPtr instance,IntPtr param);
   [DllImport("user32.dll")]internal static extern IntPtr GetDC(IntPtr hwnd);
   [DllImport("user32.dll")]internal static extern int ReleaseDC(IntPtr hwnd,IntPtr dc);
   [DllImport("user32.dll")]internal static extern bool DestroyWindow(IntPtr hwnd);
   [DllImport("gdi32.dll")]internal static extern int ChoosePixelFormat(IntPtr dc,ref Pfd pfd);
   [DllImport("gdi32.dll")]internal static extern bool SetPixelFormat(IntPtr dc,int format,ref Pfd pfd);
   [DllImport("opengl32.dll")]internal static extern IntPtr wglCreateContext(IntPtr dc);
   [DllImport("opengl32.dll")]internal static extern bool wglMakeCurrent(IntPtr dc,IntPtr context);
   [DllImport("opengl32.dll")]internal static extern bool wglDeleteContext(IntPtr context);
   [DllImport("opengl32.dll")]internal static extern IntPtr wglGetCurrentContext();
   [DllImport("opengl32.dll")]internal static extern IntPtr wglGetProcAddress(string name);
   [DllImport("opengl32.dll")]internal static extern IntPtr glGetString(uint name);
   [DllImport("opengl32.dll")]internal static extern void glGetIntegerv(uint name,out int value);
   [DllImport("opengl32.dll")]internal static extern uint glGetError();
   [DllImport("opengl32.dll")]internal static extern void glGenTextures(int count,out uint texture);
   [DllImport("opengl32.dll")]internal static extern void glDeleteTextures(int count,ref uint texture);
   [DllImport("opengl32.dll")]internal static extern void glBindTexture(uint target,uint texture);
   [DllImport("opengl32.dll")]internal static extern void glTexParameteri(uint target,uint name,int value);
   [DllImport("opengl32.dll")]internal static extern void glTexImage2D(uint target,int level,int format,int w,int h,int border,uint pixelFormat,uint type,IntPtr data);
   [DllImport("opengl32.dll")]internal static extern void glPixelStorei(uint name,int value);
   [DllImport("opengl32.dll")]internal static extern void glReadPixels(int x,int y,int w,int h,uint format,uint type,IntPtr data);
   [DllImport("opengl32.dll")]internal static extern void glDrawBuffer(uint buffer);
   [DllImport("opengl32.dll")]internal static extern void glReadBuffer(uint buffer);
   [DllImport("opengl32.dll")]internal static extern void glViewport(int x,int y,int w,int h);
   [DllImport("opengl32.dll")]internal static extern void glEnable(uint value);
   [DllImport("opengl32.dll")]internal static extern void glDisable(uint value);
   [DllImport("opengl32.dll")]internal static extern void glBlendFunc(uint source,uint dest);
   [DllImport("opengl32.dll")]internal static extern void glMatrixMode(uint mode);
   [DllImport("opengl32.dll")]internal static extern void glLoadIdentity();
   [DllImport("opengl32.dll")]internal static extern void glOrtho(double left,double right,double bottom,double top,double near,double far);
   [DllImport("opengl32.dll")]internal static extern void glTranslatef(float x,float y,float z);
   [DllImport("opengl32.dll")]internal static extern void glRotatef(float angle,float x,float y,float z);
   [DllImport("opengl32.dll")]internal static extern void glClearColor(float r,float g,float b,float a);
   [DllImport("opengl32.dll")]internal static extern void glClear(uint mask);
   [DllImport("opengl32.dll")]internal static extern void glBegin(uint mode);
   [DllImport("opengl32.dll")]internal static extern void glEnd();
   [DllImport("opengl32.dll")]internal static extern void glTexCoord2f(float x,float y);
   [DllImport("opengl32.dll")]internal static extern void glVertex2f(float x,float y);
  }
 }
}
