using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// Recompute page links between the Collatz articles from LaTeX .aux label data.
// mode "report": args report auxDir texDir      ; mode "apply": args apply auxDir texDir
class P {
 record L(string name,string num,int page,string anchor);
 static Dictionary<string,L> Aux(string path){
  var d=new Dictionary<string,L>();
  var rx=new Regex(@"^\\newlabel\{([^}]*)\}\{\{(.*?)\}\{(\d+)\}\{.*\}\{([^{}]*)\}\{[^{}]*\}\}\s*$");
  foreach(var line in File.ReadLines(path)){ var m=rx.Match(line.TrimEnd('\r')); if(m.Success) d[m.Groups[1].Value]=new L(m.Groups[1].Value,m.Groups[2].Value,int.Parse(m.Groups[3].Value),m.Groups[4].Value); }
  return d;
 }
 static void Main(string[] args){
  string mode=args[0], auxDir=args[1], texDir=args[2];
  var old1=Aux(Path.Combine(auxDir,"Collatz_v11.aux")); var new1=Aux(Path.Combine(auxDir,"Collatz.aux"));
  var old2=Aux(Path.Combine(auxDir,"CollatzTwo_v4.aux")); var new2=Aux(Path.Combine(auxDir,"CollatzTwo.aux"));
  Console.WriteLine($"labels parsed: I old {old1.Count} new {new1.Count}; II old {old2.Count} new {new2.Count}");
  Dictionary<int,L> Sections(Dictionary<int,L> _)=>_;
  // numbered top-level sections by number
  Dictionary<string,L> Sec(Dictionary<string,L> d)=>d.Values.Where(l=>l.anchor.StartsWith("section.")&&Regex.IsMatch(l.num,@"^\d+$")).GroupBy(l=>l.num).ToDictionary(g=>g.Key,g=>g.OrderBy(x=>x.page).First());
  var so1=Sec(old1); var so2=Sec(old2);
  foreach(var (tag,so,nw) in new[]{("I",so1,new1),("II",so2,new2)}){
   int same=0,moved=0,gone=0; foreach(var kv in so){ if(!nw.ContainsKey(kv.Value.name)) gone++; else if(nw[kv.Value.name].num==kv.Key) same++; else moved++; }
   Console.WriteLine($"{tag}: labelled sections in old {so.Count}; same number {same}; renumbered {moved}; label missing {gone}");
  }
  foreach(var kv in so2.OrderBy(k=>int.Parse(k.Key))) if(new2.ContainsKey(kv.Value.name)){ var t=new2[kv.Value.name]; if(t.page!=kv.Value.page||t.num!=kv.Key||int.Parse(kv.Key)>=22) Console.WriteLine($"  II sec {kv.Key} p{kv.Value.page} -> sec {t.num} p{t.page} ({kv.Value.name})"); }
  int apps=old1.Keys.Count(k=>k.StartsWith("app:")); int appsMissing=old1.Keys.Count(k=>k.StartsWith("app:")&&!new1.ContainsKey(k));
  Console.WriteLine($"approach labels old {apps}, missing in new {appsMissing}");
  var rx=new Regex(@"\\V(One|Two)PageLink\{(\d+)\}\{((?:[^{}]|\{[^{}]*\})*)\}");
  foreach(var file in new[]{"CollatzTwo.tex","CollatzThree.tex"}){
   var path=Path.Combine(texDir,file); var raw=File.ReadAllBytes(path); bool bom=raw.Length>2&&raw[0]==0xEF&&raw[1]==0xBB&&raw[2]==0xBF; var text=File.ReadAllText(path);
   // register rows: K number -> section cited in the same row
   var kRow=new Dictionary<(bool,string),string>();
   foreach(var line in text.Split('\n')){ var hk=Regex.Match(line,@"\\hypertarget\{cond:K(\d+)\}"); if(!hk.Success) continue; var s=Regex.Match(line,@"\\V(One|Two)PageLink\{\d+\}\{\\S(\d+)\}"); if(s.Success) kRow[(s.Groups[1].Value=="One",hk.Groups[1].Value)]=s.Groups[2].Value; }
   int total=0,changed=0,renum=0; var unresolved=new List<string>(); var byKind=new Dictionary<string,int>();
   string result=rx.Replace(text,m=>{
    total++; bool one=m.Groups[1].Value=="One"; int page=int.Parse(m.Groups[2].Value); string label=m.Groups[3].Value;
    var od=one?old1:old2; var nd=one?new1:new2; var so=one?so1:so2;
    int? np=null; string newText=label; string kind="";
    var app=Regex.Match(label,@"^(?:\\#\{\}|Approach~)(\d+)$");
    var proof=Regex.Match(label,@"^proof in \\#(\d+)$");
    var sec=Regex.Match(label,@"^(?:\\S)?(\d+)$");
    var kr=Regex.Match(label,@"^K(\d+)$");
    // offset-preserving move relative to a known section of the old version
    int? FromSection(string n){ if(so.ContainsKey(n)&&nd.ContainsKey(so[n].name)&&so[n].page<=page) return nd[so[n].name].page+(page-so[n].page); return null; }
    if(one&&app.Success){ var key="app:"+app.Groups[1].Value; if(nd.ContainsKey(key)){ kind="approach"; np=nd[key].page; } }
    else if(one&&proof.Success){ var key="app:"+proof.Groups[1].Value; if(nd.ContainsKey(key)&&od.ContainsKey(key)){ kind="proof inside approach"; np=nd[key].page+(page-od[key].page); } }
    else if(sec.Success){ var n=sec.Groups[1].Value; np=FromSection(n); if(np!=null){ kind="section"; var t=nd[so[n].name]; if(t.num!=n&&label.StartsWith("\\S")){ newText="\\S"+t.num; renum++; } } }
    else if(kr.Success&&kRow.ContainsKey((one,kr.Groups[1].Value))){ np=FromSection(kRow[(one,kr.Groups[1].Value)]); if(np!=null) kind="K by its register section"; }
    if(np==null){
     var enc=so.Values.Where(l=>l.page<=page&&l.name!="two:status").OrderByDescending(l=>l.page).ThenByDescending(l=>int.Parse(l.num)).FirstOrDefault();
     if(enc!=null&&nd.ContainsKey(enc.name)){ kind="by section offset"; np=nd[enc.name].page+(page-enc.page); }
    }
    if(np==null){ unresolved.Add(m.Value); return m.Value; }
    byKind[kind]=byKind.GetValueOrDefault(kind)+1;
    if(np.Value!=page||newText!=label){ changed++; if(changed<=6) Console.WriteLine($"  e.g. {m.Value} -> {np.Value} ({kind})"); byKind["changed:"+kind]=byKind.GetValueOrDefault("changed:"+kind)+1; }
    return $"\\V{m.Groups[1].Value}PageLink{{{np.Value}}}{{{newText}}}";
   });
   Console.WriteLine($"{file}: links {total}; to change {changed}; section numbers rewritten {renum}; unresolved {unresolved.Count}; by kind: "+string.Join(", ",byKind.Select(k=>k.Key+" "+k.Value)));
   foreach(var u in unresolved.Distinct().Take(5)) Console.WriteLine("  unresolved "+u);
   if(mode=="apply" && result!=text) File.WriteAllText(path,result,new System.Text.UTF8Encoding(bom));
  }
 }
}
