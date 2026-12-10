// single-rule and joint deletion effects of the finite mixed rules on the parent 103 mod 8192
using System; using System.Collections.Generic; using System.IO; using System.Linq;
class P { static void Main(string[] args){
 var led=File.ReadAllLines(args[0]).Skip(1).Select(l=>l.Split(',')).Select(q=>(id:q[0],r:long.Parse(q[1]),m:long.Parse(q[2]))).ToList();
 var rules=new List<(string id,long r,int a,int b)>(); foreach(var x in led){ long m=x.m; int a=0,b=0; while(m%2==0){m/=2;a++;} while(m%3==0){m/=3;b++;} rules.Add((x.id,x.r,a,b)); }
 var mixed=rules.Where(x=>x.b>0 && x.a<=13 && x.r%(1L<<x.a)==103%(1L<<x.a)).ToList();
 int K=mixed.Max(x=>x.b); long N=1; for(int i=0;i<K;i++) N*=3;
 var cover=new List<int>[N];
 for(int i=0;i<mixed.Count;i++){ long p=1; for(int k=0;k<mixed[i].b;k++) p*=3; for(long t=mixed[i].r%p;t<N;t+=p){ (cover[t]??=new()).Add(i); } }
 long un=0; var pat=new Dictionary<string,long>(); foreach(var c in cover){ if(c==null){un++; continue;} var k=string.Join("+",c); pat[k]=pat.GetValueOrDefault(k)+1; }
 // disjoint antichain
 var anti=mixed.Where((x,i)=>!mixed.Where((y,j)=>j!=i && (y.b<x.b || (y.b==x.b && j<i)) && (x.r-y.r)%(long)Math.Pow(3,y.b)==0).Any()).Count();
 Console.WriteLine($"compatible mixed rules={mixed.Count} disjoint cylinders={anti} max ternary exponent={K}");
 Console.WriteLine($"uncovered={un}/{N}  equals 2519180/4782969: {un*4782969==2519180L*N}");
 var single=pat.Where(kv=>!kv.Key.Contains("+")).ToDictionary(kv=>int.Parse(kv.Key),kv=>kv.Value);
 Console.WriteLine($"rules with positive single deletion effect={single.Count} zero={rules.Count-single.Count} (of {rules.Count})");
 var best=single.OrderByDescending(kv=>kv.Value).First(); Console.WriteLine($"largest single effect: {mixed[best.Key].id} {best.Value}/{N} = {(double)best.Value/N:F6}");
 Console.WriteLine($"support patterns incl. uncovered={pat.Count+1}: singles={single.Count}");
 foreach(var kv in pat.Where(kv=>kv.Key.Contains("+"))){ var ids=kv.Key.Split('+').Select(int.Parse).Select(i=>mixed[i].id); Console.WriteLine($"  joint {string.Join("+",ids)}: {kv.Value*531441.0/N/531441.0:F8} = {kv.Value}/{N}  *81={kv.Value*81.0/N}  *2187={kv.Value*2187.0/N}"); }
 long roster=1; foreach(var kv in pat.Where(kv=>kv.Key.Contains("+"))) {}
}}