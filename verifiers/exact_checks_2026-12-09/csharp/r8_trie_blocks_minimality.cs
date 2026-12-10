// R8 part 2: full trie of the parent 103 mod 8192 down to depth 36 (2^24-1 nodes). First certified prefixes, up-set check,
// minimal dyadic block representations (maximal full blocks) of the success mask truncated at depths 27, 32, 36.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text;
class P {
  static readonly int[] DT={27,32,36};
  struct Res{ public bool d,m; public bool[] full; }
  static long violations=0, nodes=0;
  static SortedDictionary<(int d,string t),long> firstCert=new();
  static List<(long r,int d,string t)>[] blocks={new(),new(),new()};
  static long tstCount=0;
  static (bool desc,bool meet) Test(long r,int d){
    long x=r,M=1L<<d,p3=1; bool desc=false,meet=false;
    for(int j=1;j<=d;j++){ if((x&1)==1){ x=(3*x+1)/2; p3*=3; } else x>>=1; long L=p3*(1L<<(d-j));
      if(x<r&&L<M) desc=true; if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<r&&2*L<3*M) meet=true; } if(desc&&meet) break; }
    return (desc,meet); }
  static string Typ(bool d,bool m)=> d&&m?"both":d?"descent-only":m?"meeting-only":"none";
  static Res Rec(long r,int d,bool anc){
    nodes++; var t=Test(r,d); bool cert=anc||t.desc||t.meet;
    if(anc&&!(t.desc||t.meet)) violations++;
    if(!anc&&(t.desc||t.meet)){ var key=(d,Typ(t.desc,t.meet)); firstCert[key]=firstCert.GetValueOrDefault(key)+1; }
    var res=new Res{d=t.desc,m=t.meet,full=new bool[3]};
    if(d>=36){ for(int k=0;k<3;k++) res.full[k]=cert; return res; }
    var a=Rec(r,d+1,cert); var b=Rec(r+(1L<<d),d+1,cert);
    for(int k=0;k<3;k++){ if(d==DT[k]) { res.full[k]=cert; continue; } if(d>DT[k]) continue;
      if(a.full[k]&&b.full[k]) res.full[k]=true; else { if(a.full[k]) blocks[k].Add((r,d+1,Typ(a.d,a.m))); if(b.full[k]) blocks[k].Add((r+(1L<<d),d+1,Typ(b.d,b.m))); } }
    return res; }
  static void Main(string[] args){
    string outDir=args[0];
    var root=Rec(103,13,false);
    Console.WriteLine($"nodes visited {nodes} (expected {(1L<<24)-1}); Lemma-3 violations (ancestor certified but node fails its own test): {violations}");
    for(int k=0;k<3;k++) if(root.full[k]) blocks[k].Add((103,13,Typ(root.d,root.m)));
    Console.WriteLine("first certified prefixes (depth, type): count");
    foreach(var kv in firstCert) Console.WriteLine($"  d={kv.Key.d} {kv.Key.t}: {kv.Value}");
    long fc27=firstCert.Where(p=>p.Key.d<=27).Sum(p=>p.Value), fc2832=firstCert.Where(p=>p.Key.d>=28&&p.Key.d<=32).Sum(p=>p.Value), fc3336=firstCert.Where(p=>p.Key.d>=33).Sum(p=>p.Value);
    Console.WriteLine($"first-certified prefixes: depth<=27: {fc27}; 28-32: {fc2832}; 33-36: {fc3336}; total {fc27+fc2832+fc3336}");
    for(int k=0;k<3;k++){ var bl=blocks[k]; long cover=bl.Sum(b=>1L<<(DT[k]-b.d));
      Console.WriteLine($"truncation depth {DT[k]}: maximal blocks (= minimum disjoint dyadic cylinders) {bl.Count}; leaves covered {cover}; by own-depth test type: "+string.Join(", ",bl.GroupBy(b=>b.t).Select(g=>g.Key+":"+g.Count())));
      Console.WriteLine("   by depth: "+string.Join(" ",bl.GroupBy(b=>b.d).OrderBy(g=>g.Key).Select(g=>g.Key+":"+g.Count())));
      Console.WriteLine("   meeting-only by depth: "+string.Join(" ",bl.Where(b=>b.t=="meeting-only").GroupBy(b=>b.d).OrderBy(g=>g.Key).Select(g=>g.Key+":"+g.Count()))+"; blocks whose own test fails (merged blocks): "+bl.Count(b=>b.t=="none"));
      using var w=new StreamWriter(Path.Combine(outDir,$"blocks_T{DT[k]}.csv")); w.WriteLine("residue,depth,own_test"); foreach(var b in bl.OrderBy(b=>b.d).ThenBy(b=>b.r)) w.WriteLine($"{b.r},{b.d},{b.t}"); }
  }
}
