#define TSF_IMPLEMENTATION
#include "tsf204.h"
#include <stdint.h>
extern "C" {
__declspec(dllexport) void* gm_create204(const char*path){
 tsf*f=tsf_load_filename(path);if(!f)return 0;
 tsf_set_output(f,TSF_STEREO_INTERLEAVED,44100,-12);
 if(!tsf_set_max_voices(f,128)){tsf_close(f);return 0;}
 for(int c=0;c<16;c++)if(!tsf_channel_set_presetnumber(f,c,0,c==9)){tsf_close(f);return 0;}
 return f;
}
__declspec(dllexport) void gm_destroy204(void*p){if(p)tsf_close((tsf*)p);}
__declspec(dllexport) void gm_panic204(void*p){if(p)for(int c=0;c<16;c++){tsf_channel_midi_control((tsf*)p,c,64,0);tsf_channel_sounds_off_all((tsf*)p,c);}}
__declspec(dllexport) int gm_midi204(void*p,int s,int a,int b){
 if(!p||s<128||s>239||a<0||a>127||b<0||b>127)return 0;tsf*f=(tsf*)p;int c=s&15;
 switch(s&240){
 case 128:tsf_channel_note_off(f,c,a);break;
 case 144:if(b)return tsf_channel_note_on(f,c,a,b/127.0f);else tsf_channel_note_off(f,c,a);break;
 case 176:return tsf_channel_midi_control(f,c,a,b);
 case 192:return tsf_channel_set_presetnumber(f,c,a,c==9);
 case 224:return tsf_channel_set_pitchwheel(f,c,a|(b<<7));
 }return 1;
}
__declspec(dllexport) int gm_render204(void*p,short*pcm,int frames){if(!p||!pcm||frames<0||frames>4096)return 0;tsf_render_short((tsf*)p,pcm,frames,0);return 1;}
__declspec(dllexport) int gm_voices204(void*p){return p?tsf_active_voice_count((tsf*)p):0;}
}
