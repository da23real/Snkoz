using System;
namespace UrbanKaoz.DisplayRecorder {
 internal static class SpecialGlyphR45 {
  // Picran VA01.36 logical note codes, with the same eight rows as its CGRAM.
  internal static byte[] Rows(char c){switch(c){
   case '\x12':case '♩':return new byte[]{2,2,2,2,2,14,30,12};
   case '\x13':case '♪':return new byte[]{6,5,5,4,4,12,28,8};
   case '\x14':case '♫':return new byte[]{6,5,6,5,4,12,28,8};
   case '#':case '♯':return new byte[]{10,10,31,10,31,10,10,0};
   case '=':return new byte[]{0,0,31,0,31,0,0,0};
   case '!':return new byte[]{4,4,4,4,4,0,4,0};
   case '?':return new byte[]{14,17,1,2,4,0,4,0};
   case '(':return new byte[]{2,4,8,8,8,4,2,0};
   case ')':return new byte[]{8,4,2,2,2,4,8,0};
   case '[':return new byte[]{14,8,8,8,8,8,14,0};
   case ']':return new byte[]{14,2,2,2,2,2,14,0};
   case ',':return new byte[]{0,0,0,0,0,4,4,8};
   case ';':return new byte[]{0,4,0,0,4,4,8,0};
   case '*':return new byte[]{0,21,14,31,14,21,0,0};
   case '\'':return new byte[]{4,4,8,0,0,0,0,0};
   case '"':return new byte[]{10,10,10,0,0,0,0,0};
   case '\\':return new byte[]{16,8,4,2,1,0,0,0};
   case '^':return new byte[]{4,10,17,0,0,0,0,0};
   case '→':case '\x7e':return new byte[]{0,4,2,31,2,4,0,0};
   case '←':case '\x7f':return new byte[]{0,4,8,31,8,4,0,0};
   case '°':case '\xdf':return new byte[]{6,9,9,6,0,0,0,0};
   case '█':case '\xff':return new byte[]{31,31,31,31,31,31,31,31};
   default:return null;
  }}
 }
}
