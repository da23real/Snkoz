using System;using System.Text;using System.Collections.Generic;
namespace UrbanKaoz.DisplayRecorder {
 internal static class GlyphProtocolR45 {
  internal static string Decode(string value,int screen,int row,ScreenState state){
   var text=new StringBuilder();for(int i=0;i<value.Length;){
    if(value[i]=='%'&&i+2<value.Length){
     char kind=value[i+1];if((kind=='I'||kind=='U')&&i+3<value.Length){byte code;if(byte.TryParse(value.Substring(i+2,2),System.Globalization.NumberStyles.HexNumber,null,out code)){text.Append((char)((kind=='I'?0xE000:0xE100)+code));i+=4;continue;}}
     if(kind=='G'&&i+17<value.Length){var pixels=new byte[8];bool valid=true;for(int r=0;r<8;r++){byte n;if(!byte.TryParse(value.Substring(i+2+r*2,2),System.Globalization.NumberStyles.HexNumber,null,out n)||n>31){valid=false;break;}pixels[r]=n;}if(valid&&text.Length<20){char cell=(char)(0xE200+screen*80+row*20+text.Length);state.Glyphs[cell]=pixels;text.Append(cell);i+=18;continue;}}
     string escape=value.Substring(i,3);if(escape.Equals("%7C",StringComparison.OrdinalIgnoreCase)){text.Append('|');i+=3;continue;}if(escape=="%25"){text.Append('%');i+=3;continue;}
    }text.Append(value[i++]);
   }return text.ToString();
  }
  internal static string Encode(string value,ScreenState state){var result=new StringBuilder();foreach(char c in value??""){byte[] pixels;if(state.Glyphs.TryGetValue(c,out pixels)){result.Append("%G");foreach(byte row in pixels)result.Append(row.ToString("X2"));}else if(c=='%')result.Append("%25");else if(c=='|')result.Append("%7C");else result.Append(c);}return result.ToString();}
 }
}
