using System;using System.IO;using System.Collections.Generic;using System.Globalization;using System.Web.Script.Serialization;
namespace Synkoz {
 public sealed class DurationAssessmentR02 {public bool Unsafe,Warning;public string Detail;}
 internal static class MediaDurationR02 {
  internal static bool Positive(double value){return value>0&&!double.IsInfinity(value)&&!double.IsNaN(value);}
  internal static double Number(IDictionary<string,object> data,string key){object value;double result;return data!=null&&data.TryGetValue(key,out value)&&double.TryParse(Convert.ToString(value,Engine.Inv),NumberStyles.Float,Engine.Inv,out result)&&!double.IsNaN(result)&&!double.IsInfinity(result)?result:0;}
  static double Frame(IDictionary<string,object> data,string key){object raw;if(!data.TryGetValue(key,out raw))return 0;var parts=Convert.ToString(raw,Engine.Inv).Split('/');double n,d;if(parts.Length!=2||!double.TryParse(parts[0],NumberStyles.Float,Engine.Inv,out n)||!double.TryParse(parts[1],NumberStyles.Float,Engine.Inv,out d)||!Positive(n)||!Positive(d))return 0;return d/n;}
  static double StreamLength(IDictionary<string,object> data,double start){double length=Number(data,"duration");if(Positive(length))return length;object raw;var tags=data.TryGetValue("tags",out raw)?raw as IDictionary<string,object>:null;object duration;if(tags!=null&&tags.TryGetValue("DURATION",out duration)){var p=Convert.ToString(duration,Engine.Inv).Split(':');double h,m,s;if(p.Length==3&&double.TryParse(p[0],NumberStyles.Float,Engine.Inv,out h)&&double.TryParse(p[1],NumberStyles.Float,Engine.Inv,out m)&&double.TryParse(p[2],NumberStyles.Float,Engine.Inv,out s))return Math.Max(0,h*3600+m*60+s-Math.Max(0,start));}return 0;}
  internal static MediaInfo Parse(string json){
   var data=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(json);var result=new MediaInfo();object raw;var format=data.TryGetValue("format",out raw)?raw as IDictionary<string,object>:null;result.Duration=Number(format,"duration");
   if(data.TryGetValue("streams",out raw))foreach(var item in (System.Collections.IEnumerable)raw){var stream=item as IDictionary<string,object>;object type;if(stream==null||!stream.TryGetValue("codec_type",out type))continue;string kind=Convert.ToString(type,Engine.Inv);
    if(kind=="video"&&!result.Video){result.Video=true;result.Width=(int)Number(stream,"width");result.Height=(int)Number(stream,"height");result.VideoStart=Number(stream,"start_time");result.VideoDuration=StreamLength(stream,result.VideoStart);result.VideoFrameSeconds=Math.Max(Frame(stream,"avg_frame_rate"),Frame(stream,"r_frame_rate"));}
    if(kind=="audio"&&!result.Audio){result.Audio=true;result.AudioStart=Number(stream,"start_time");result.AudioDuration=StreamLength(stream,result.AudioStart);double rate=Number(stream,"sample_rate");result.AudioFrameSeconds=rate>0?1024/rate:0;}
   }
   if(!Positive(result.Duration))result.Duration=Math.Max(result.VideoStart+result.VideoDuration,result.AudioStart+result.AudioDuration);return result;
  }
  internal static double Length(MediaInfo info,bool video){double value=video?info.VideoDuration:info.AudioDuration;return Positive(value)?value:Math.Max(0,info.Duration-Math.Max(0,video?info.VideoStart:info.AudioStart));}
  internal static double Tolerance(MediaInfo info,bool video){double frame=video?info.VideoFrameSeconds:info.AudioFrameSeconds;return Math.Max(.05,Math.Min(1,2*Math.Max(video?1.0/30:.025,frame)));}
  internal static string Describe(MediaInfo info){return string.Format(Engine.Inv,"conteneur={0:F6}s vidéo={1:F6}s début vidéo={2:F6}s audio={3:F6}s début audio={4:F6}s pas vidéo={5:F6}s",info.Duration,info.VideoDuration,info.VideoStart,info.AudioDuration,info.AudioStart,info.VideoFrameSeconds);}
  internal static DurationAssessmentR02 Assess(MediaInfo info,double expected,bool video,bool audio,double tolerance){
   bool invalid=!Positive(expected)||(video&&(!info.Video||!Positive(Length(info,true))))||(audio&&(!info.Audio||!Positive(Length(info,false))));double delta=0;if(video)delta=Math.Max(delta,Math.Abs(Length(info,true)-expected));if(audio)delta=Math.Max(delta,Math.Abs(Length(info,false)-expected));
   return new DurationAssessmentR02{Unsafe=invalid||delta>tolerance+1e-6,Warning=!invalid&&delta>.04,Detail=string.Format(Engine.Inv,"attendu={0:F6}s ; {1} ; écart maximal={2:F6}s ; tolérance={3:F6}s",expected,Describe(info),delta,tolerance)};
  }
  internal static DurationAssessmentR02 Check(string output,MediaInfo info,double expected,bool video,bool audio,double tolerance,string journal,Action<string> warning=null){var result=Assess(info,expected,video,audio,tolerance);string text=(result.Unsafe?"ÉCHEC":result.Warning?"AVERTISSEMENT":"OK")+" durée : "+output+" ; "+result.Detail;Write(journal,text);if(result.Unsafe)throw new IOException("Durée ou flux incomplet : "+Path.GetFileName(output)+". Voir le journal .log.");if(result.Warning&&warning!=null)warning(text);return result;}
  internal static void Write(string journal,string message){try{Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(journal)));File.AppendAllText(journal,DateTime.Now.ToString("o")+" "+message+Environment.NewLine);}catch(Exception ex){LogR9.Write(message+Environment.NewLine+"Journal local indisponible : "+ex.Message);}}
 }
}
