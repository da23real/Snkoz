using System;using System.IO;namespace Synkoz {public static class LogR9 {static readonly object gate=new object();public static string PathName=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Snkoz","Logs","errors.log");public static void Write(string text){try{lock(gate){Directory.CreateDirectory(Path.GetDirectoryName(PathName));File.AppendAllText(PathName,DateTime.Now.ToString("o")+" Beta V02R08 "+text+Environment.NewLine);}}catch(System.Exception ex){System.Diagnostics.Trace.WriteLine(ex);}}}}





