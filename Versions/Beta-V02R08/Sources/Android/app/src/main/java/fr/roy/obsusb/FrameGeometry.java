package fr.roy.obsusb;

/** One pixel geometry for preview and encoder. Coordinates use OpenGL's bottom-left origin. */
public final class FrameGeometry {
    public static int producerRotation(float[] transform) {
        // SurfaceTexture includes the producer's rotation and the usual GL vertical flip.
        return ((int)Math.round(Math.atan2(-transform[1],transform[0])*2/Math.PI)*90+360)%360;
    }
    public static float[] producerCoordinates(int rw,int rh,int w,int h,int angle,float[] transform){
        int nativeAngle=producerRotation(transform);boolean swap=nativeAngle%180!=0;
        return coordinates(swap?rh:rw,swap?rw:rh,w,h,(angle-nativeAngle+360)%360);
    }
    public static int rotation(int sensor, boolean front, int device, int correction) {
        return (sensor+(front?device:-device)+correction+720)%360;
    }
    public static float[] coordinates(int sourceWidth,int sourceHeight,int outputWidth,int outputHeight,int angle) {
        if(sourceWidth<=0||sourceHeight<=0||outputWidth<=0||outputHeight<=0||angle%90!=0)throw new IllegalArgumentException("Geometry");
        boolean swap=angle%180!=0;
        float rw=swap?sourceHeight:sourceWidth,rh=swap?sourceWidth:sourceHeight;
        float scale=Math.max(outputWidth/rw,outputHeight/rh);
        float sx=outputWidth/(rw*scale),sy=outputHeight/(rh*scale);
        float[] corners={0,0,1,0,0,1,1,1},out=new float[8];
        for(int i=0;i<8;i+=2){float x=.5f+(corners[i]-.5f)*sx,y=.5f+(corners[i+1]-.5f)*sy;
            switch((angle+360)%360){case 90:out[i]=1-y;out[i+1]=x;break;case 180:out[i]=1-x;out[i+1]=1-y;break;case 270:out[i]=y;out[i+1]=1-x;break;default:out[i]=x;out[i+1]=y;}}
        return out;
    }
}
