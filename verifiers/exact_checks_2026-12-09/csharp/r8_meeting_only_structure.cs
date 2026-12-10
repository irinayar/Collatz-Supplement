// R8 part 7: structure of the meeting-only first certificates: at which steps j does the meeting test hold, with which odd count a_j,
// and the depths d at which a power of 3 lies in [2^d, 1.5*2^d).
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Numerics;
class P { static void Main(string[] args){
  var rows=File.ReadAllLines(args[0]).Skip(1).Select(l=>l.Split(',')).Select(q=>(r:long.Parse(q[0]),d:int.Parse(q[1]),desc:q[2]=="1",meet:q[3]=="1")).Where(p=>!p.desc&&p.meet).ToList();
  var stat=new SortedDictionary<string,int>(); int anyEarlier=0;
  foreach(var p in rows){ long x=p.r,p3=1; int a=0; var steps=new List<(int j,int a)>();
    for(int j=1;j<=p.d;j++){ if((x&1)==1){ x=(3*x+1)/2; a++; p3*=3; } else x>>=1; long L=p3*(1L<<(p.d-j)); if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<p.r&&2*L<3*(1L<<p.d)) steps.Add((j,a)); } }
    if(steps.Any(s=>s.j<p.d)) anyEarlier++; string key=$"d={p.d}: meeting steps {string.Join("+",steps.Select(s=>s.j==p.d?"j=d,a="+s.a:"j="+s.j+",a="+s.a).Distinct())}"; stat[key]=stat.GetValueOrDefault(key)+1; }
  Console.WriteLine($"meeting-only first-certified prefixes (all depths up to 36): {rows.Count}; with a meeting step j<d: {anyEarlier}");
  foreach(var kv in stat) Console.WriteLine($"  {kv.Key}: {kv.Value}");
  var win=new List<string>(); for(int d=14;d<=36;d++){ for(int a=0;a<=d;a++){ BigInteger t=BigInteger.Pow(3,a), lo=BigInteger.One<<d; if(t>=lo&&2*t<3*lo) win.Add($"d={d}(a={a})"); } }
  Console.WriteLine("depths 14..36 where some 3^a lies in [2^d, 1.5*2^d): "+string.Join(" ",win));
}}
