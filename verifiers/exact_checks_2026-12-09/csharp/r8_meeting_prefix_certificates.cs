// R8 part 6: the 78 meeting-only prefixes with their certificates (step j, partner m, slope 3^a/2^j), read from first_certified_prefixes.csv
using System; using System.IO; using System.Linq; using System.Numerics;
class P { static void Main(string[] args){
  var rows=File.ReadAllLines(args[0]).Skip(1).Select(l=>l.Split(',')).Select(q=>(r:long.Parse(q[0]),d:int.Parse(q[1]),desc:q[2]=="1",meet:q[3]=="1")).Where(p=>p.d<=27&&!p.desc&&p.meet).OrderBy(p=>p.d).ThenBy(p=>p.r).ToList();
  Console.WriteLine($"meeting-only prefixes of depth <= 27: {rows.Count}");
  Console.WriteLine("depth,residue,j,a_j,x_j,m,slope 3^a/2^j (L_j/2^d),2L_j/(3*2^d)");
  foreach(var p in rows){ long x=p.r,p3=1; int a=0; string best=null;
    for(int j=1;j<=p.d&&best==null;j++){ if((x&1)==1){ x=(3*x+1)/2; a++; p3*=3; } else x>>=1; long L=p3*(1L<<(p.d-j)); if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<p.r&&2*L<3*(1L<<p.d)) best=$"{p.d},{p.r},{j},{a},{x},{m},{p3}/{1L<<j},{(2.0*L)/(3.0*(1L<<p.d)):F4}"; } }
    Console.WriteLine(best??$"{p.d},{p.r},none"); }
}}
