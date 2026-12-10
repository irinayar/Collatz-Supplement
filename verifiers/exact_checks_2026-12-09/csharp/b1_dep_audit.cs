using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
class P {
  static BigInteger M = 2075*BigInteger.Pow(2,60);
  static BigInteger S(BigInteger n)=>n.IsEven?n/2:(3*n+1)/2;
  static SortedDictionary<int,HashSet<BigInteger>> cls=new();
  static int badClass=0;
  static string Desc(BigInteger n){
    if(n.IsEven)return "even"; if(n%4==1)return "one_mod4"; if(n%16==3)return "three_mod16";
    int m32=(int)(n%32); if(m32==11||m32==23)return "11_or_23_mod32";
    int m128=(int)(n%128); if(m128==7||m128==15||m128==59)return "7_15_59_mod128";
    if(n%256==95)return "95_mod256";
    foreach(var kv in cls) if(kv.Value.Contains(n&((BigInteger.One<<kv.Key)-1)))return "adaptive_strict_descent";
    return null;
  }
  static bool allBranches=false;
  static IEnumerable<(string,BigInteger,int)> Rev(BigInteger y){
    if(y%6==5){yield return ("reverse_5mod6",(2*y-1)/3,1); if(!allBranches)yield break;}
    if(!y.IsEven&&y%9==4){var m=(8*y-5)/9; if(m>0&&m<y){yield return ("reverse_4mod9",m,3); if(!allBranches)yield break;}}
    if(!y.IsEven){BigInteger t=2*y+1;int j=0;while(t%3==0){t/=3;j++; if(allBranches?j>=2:false){var m2=(BigInteger.One<<j)*t - 1; var tt=t; if(m2>0&&m2<y) yield return ("reverse_valuation",m2,j+1);} }
      if(!allBranches&&j>=3){var m=(BigInteger.One<<j)*t-1; if(m>0&&m<y)yield return ("reverse_valuation",m,j+1);}}
  }
  static (string kind,BigInteger w,int rs)? Meet(BigInteger y,BigInteger x){
    if(y<M)return ("base_verified",y,0);
    if(y<x)return ("strong_induction_descent",y,0);
    if(y==x){var k=Desc(y); if(k!=null)return ("candidate_strict_descent:"+k,y,0);}
    foreach(var r in Rev(y)){
      var z=r.Item2; for(int i=0;i<r.Item3;i++)z=S(z); if(z!=y)throw new Exception("rev");
      if(r.Item2<x)return ("reverse_ancestor_below_start:"+r.Item1,r.Item2,r.Item3);
      if(!allBranches)break; }
    return null;
  }
  static void Main(string[] args){
    string src=args[0], theirs=args[1];
    string[] files={"Collatz_adaptive_distinct_progressions_audit.csv","Collatz_reconstructed_cumulative_frontier_100001_to_110000.csv","Collatz_bidirectional_cumulative_110001_to_130000.csv","Collatz_binary_ternary_next_candidate_130079.csv","Collatz_bidirectional_cumulative_130080_to_150000.csv","Collatz_binary_ternary_next_candidate_150127.csv","ABTC_candidate_150143_verified.csv"};
    foreach(var f in files){var L=File.ReadAllLines(Path.Combine(src,f)); var h=L[0].Split(',').ToList();
      int ik=new[]{"steps","depth_to_below_M","k"}.Select(n=>h.IndexOf(n)).First(i=>i>=0);
      int ir=new[]{"residue_mod_2pow_steps","residue"}.Select(n=>h.IndexOf(n)).First(i=>i>=0);
      foreach(var line in L.Skip(1)){if(line.Trim()=="")continue; var c=line.Split(',');   // key columns precede any quoted field
        int k=int.Parse(c[ik]); var r=BigInteger.Parse(c[ir]); if(!cls.ContainsKey(k))cls[k]=new(); cls[k].Add(r);} }
    int n=cls.Values.Sum(v=>v.Count);
    // verify every class is a global strict descent
    foreach(var kv in cls)foreach(var r in kv.Value){var z=r;int ell=0;for(int i=0;i<kv.Key;i++){if(!z.IsEven)ell++;z=S(z);}
      if(!(r>0&&r<(BigInteger.One<<kv.Key)&&z<r&&BigInteger.Pow(3,ell)<(BigInteger.One<<kv.Key)))badClass++;}
    Console.WriteLine($"M={M} classes={n} maxDepth={cls.Keys.Max()} failing={badClass}");
    // elementary classes
    foreach(var (r,mod,k) in new (int,int,int)[]{(3,16,4),(11,32,5),(23,32,5),(7,128,7),(15,128,7),(59,128,7),(95,256,8)}){var z=(BigInteger)r;int ell=0;for(int i=0;i<k;i++){if(!z.IsEven)ell++;z=S(z);}
      Console.WriteLine($"  elementary {r} mod {mod}: S^{k}={z}<{r}:{z<r} slope {Math.Pow(3,ell)}<{1<<k}");}
    Redundancy.Report(cls);
    foreach(bool all in new[]{false,true}){
      allBranches=all;
      var counts=new SortedDictionary<string,int>(); var rows=new StringBuilder("offset,certificate_type,forward_steps,forward_iterate,witness,reverse_steps,logical_status\r\n");
      var depth=new SortedDictionary<int,int>(); int nrows=0, root=0, later=0, unres=0; var unresList=new List<int>();
      for(int off=150175;off<150175+16384;off++){
        var x=M+off; var rt=Meet(x,x);
        if(rt!=null){root++; var key="root_"+rt.Value.kind; counts[key]=counts.GetValueOrDefault(key)+1; continue;}
        var y=x; bool found=false;
        for(int step=1;step<=18;step++){y=S(y); var mt=Meet(y,x);
          if(mt!=null){found=true;later++;counts[mt.Value.kind]=counts.GetValueOrDefault(mt.Value.kind)+1;depth[step]=depth.GetValueOrDefault(step)+1;
            rows.Append($"{off},{mt.Value.kind},{step},{y},{mt.Value.w},{mt.Value.rs},induction_relative_to_start_x\r\n");nrows++;
            if(!(mt.Value.w<x&&mt.Value.w>0))throw new Exception("witness");break;}}
        if(!found){unres++;unresList.Add(off);rows.Append($"{off},unresolved_depth18,18,{y},,0,unresolved\r\n");nrows++;}
      }
      Console.WriteLine($"allBranches={all}: root={root} investigated={nrows} later={later} unresolved={unres} total={root+later}");
      foreach(var kv in counts)Console.WriteLine($"  {kv.Key}={kv.Value}");
      Console.WriteLine("  depths: "+string.Join(",",depth.Select(d=>d.Key+":"+d.Value)));
      if(!all){var mine=Encoding.ASCII.GetBytes(rows.ToString()); var th=File.ReadAllBytes(theirs);
        Console.WriteLine($"  314-row CSV byte-identical to package output: {mine.SequenceEqual(th)} ({mine.Length} vs {th.Length})");}
    }
  }
}
static class Redundancy {
  public static void Report(System.Collections.Generic.SortedDictionary<int,System.Collections.Generic.HashSet<System.Numerics.BigInteger>> cls){
    int nested=0,total=0;
    foreach(var kv in cls)foreach(var r in kv.Value){total++;foreach(var o in cls){if(o.Key>=kv.Key)break; if(o.Value.Contains(r&((System.Numerics.BigInteger.One<<o.Key)-1))){nested++;break;}}}
    System.Console.WriteLine($"keys={total}, keys contained in a shallower key={nested}");
  }
}
