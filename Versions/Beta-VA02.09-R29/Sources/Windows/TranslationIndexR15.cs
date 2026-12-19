using System;using System.Collections.Generic;using System.Text;
namespace Synkoz {internal sealed class TranslationIndexR15 {
 sealed class Node{internal readonly Dictionary<char,Node> Children=new Dictionary<char,Node>();internal string Key;}
 readonly Node root=new Node();readonly Dictionary<string,string> words;
 internal TranslationIndexR15(Dictionary<string,string> values){words=values;foreach(var key in values.Keys){if(key.Length<3)continue;var n=root;foreach(char c in key){Node next;if(!n.Children.TryGetValue(c,out next))n.Children[c]=next=new Node();n=next;}n.Key=key;}}
 static bool Word(char c){return char.IsLetterOrDigit(c)||c=='_';}
 internal string Translate(string text){var output=new StringBuilder(text.Length);for(int i=0;i<text.Length;){var n=root;string best=null;int length=0;for(int j=i;j<text.Length;j++){Node next;if(!n.Children.TryGetValue(text[j],out next))break;n=next;if(n.Key!=null&&(!Word(n.Key[0])||i==0||!Word(text[i-1]))&&(!Word(n.Key[n.Key.Length-1])||j+1==text.Length||!Word(text[j+1]))){best=n.Key;length=j-i+1;}}if(best==null)output.Append(text[i++]);else{output.Append(words[best]);i+=length;}}return output.ToString();}
}}
