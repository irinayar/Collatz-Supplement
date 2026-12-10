using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

// Disjointness of the 821 survivors and the j>=15 family from the earlier removals, and the finite-rule factor on the family.
// args: direct9.bin short_cylinders-free (not used) ledger.csv projected181.csv
class P {
 static BigInteger P2(int k)=>BigInteger.One<<k;
 static BigInteger P3(int k)=>BigInteger.Pow(3,k);
 static List<(BigInteger res,int j)> act;
 static F Unc(BigInteger pre,int d){
  bool deeper=false;
  foreach(var (res,j) in act){ if(j<=d){ if(pre%P3(j)==res) return new F(0,1); } else if(res%P3(d)==pre) deeper=true; }
  if(!deeper) return new F(1,1);
  F s=0; for(int c=0;c<3;c++) s+=Unc(pre+c*P3(d),d+1); return s/(F)3;
 }
 static int Lab(byte[] c,long i)=>(i&1)==0? c[i>>1]&15 : c[i>>1]>>4;

 static void Main(string[] args){
  // the 149 first-hit equal-count cylinders through depth 22 (regenerated)
  var hits=new List<(int L,long r)>();
  var p3=new long[24]; p3[0]=1; for(int i=1;i<24;i++)p3[i]=p3[i-1]*3;
  var Cp=new long[1]{0}; var ap=new byte[1]{0}; var okp=new bool[1]{true}; var dp=new bool[1]{false};
  for(int L=1;L<=22;L++){
   int n=1<<L; var C=new long[n]; var a=new byte[n]; var ok=new bool[n]; var dead=new bool[n]; long half=1L<<(L-1);
   for(int w=0;w<n;w++){ int pre=w&(int)(half-1), bit=w>>(L-1); a[w]=(byte)(ap[pre]+bit); C[w]=bit==1?3*Cp[pre]+half:Cp[pre];
    bool al=okp[pre]&&p3[a[w]]>(1L<<L); if(al){ int t=0; while(t<L&&((w>>t)&1)==1)t++; if(t>=1&&t+1<L&&((w>>t)&3)==0) al=false; } ok[w]=al; dead[w]=dp[pre]; }
   var max=new Dictionary<(int,long),long>();
   for(int w=0;w<n;w++){ var k=((int)a[w],C[w]%p3[a[w]]); if(!max.TryGetValue(k,out var m)||C[w]>m) max[k]=C[w]; }
   for(int w=0;w<n;w++){ if(!ok[w]||dead[w]) continue; if(max[((int)a[w],C[w]%p3[a[w]])]>C[w]){
     long mod=1L<<L; BigInteger inv=1; for(int it=0;it<6;it++) inv=(inv*(2-(BigInteger)p3[a[w]]*inv))%mod; inv=(inv+mod)%mod;
     long r=(long)(((-(BigInteger)C[w]*inv)%mod+mod)%mod); hits.Add((L,r)); dead[w]=true; } }
   Cp=C; ap=a; okp=ok; dp=dead;
  }
  Chk.A(hits.Count==149,"149 cylinders");
  var rows=File.ReadAllLines(args[1]).Skip(1).Select(l=>l.Split(',')).Select(f=>(id:f[0],res:BigInteger.Parse(f[1]),mod:BigInteger.Parse(f[2]))).ToList();
  var cyl=File.ReadAllLines(args[2]).Skip(1).Select(l=>l.Split(',')).Select(f=>(res:BigInteger.Parse(f[0]),e:int.Parse(f[1]))).ToList();
  var pure=new List<(string id,BigInteger res,int i)>(); var mixed=new List<(int i,BigInteger bres,int j,BigInteger tres)>();
  foreach(var (id,res,mod) in rows){ int i=0,j=0; var m=mod; while(m%2==0){m/=2;i++;} while(m%3==0){m/=3;j++;} if(j==0) pure.Add((id,res%P2(i),i)); else mixed.Add((i,res%P2(i),j,res%P3(j))); }
  // ---- the 821 survivors (extra refinements): rebuild from the saved reduced cylinders is avoided; take them from the labels
  var cls=File.ReadAllBytes(args[0]);
  var sc=File.ReadAllLines(args[3]); var head=sc[0].Split(',').ToList(); int iL=head.FindIndex(h=>h.Trim().Equals("L",StringComparison.OrdinalIgnoreCase)); int iR=head.FindIndex(h=>h.Trim().StartsWith("r",StringComparison.OrdinalIgnoreCase));
  var surv=File.ReadAllLines(args[4]).Skip(1).Where(l=>l.Length>0).Select(l=>long.Parse(l.Split(',')[0])).ToList();
  int in149=0,in181=0,partial=0,notExcluded=0,crossing=0;
  foreach(var r in surv){
   if(hits.Any(h=>(r&((1L<<h.L)-1))==h.r)) in149++;
   foreach(var c in cyl){ int m=Math.Min(c.e,41); if(((BigInteger)r-c.res)%P2(m)==0){ if(c.e<=41) in181++; else partial++; } }
   if(Lab(cls,(r-103)/8192)!=15) notExcluded++;
   long x=r; int a=0; BigInteger xb=r; for(int j=1;j<=41;j++){ if(!xb.IsEven){a++; xb=(3*xb+1)/2;} else xb/=2; if(P3(a)<P2(j)){crossing++; break;} }
  }
  Console.WriteLine($"821 set: count {surv.Count}; inside the 149: {in149}; inside a projection cylinder: {in181}; meeting a deeper cylinder partially: {partial}; already certified through nine: {notExcluded}; crossing: {crossing}");
  Chk.A(surv.Count==821&&surv.Distinct().Count()==821&&in149==0&&in181==0&&partial==0&&notExcluded==0&&crossing==0,"821 disjoint");
  // ---- the family 1^j 01000001, j>=15
  int ov149=0,ov181=0,ovPure=0,inC85=0; var tests=new List<string>();
  for(int j=15;j<=200;j++){
   var w=Enumerable.Repeat(1,j).Concat(new[]{0,1,0,0,0,0,0,1}).ToList(); int L=j+8;
   BigInteger C=0; int a=0; for(int i=0;i<L;i++) if(w[i]==1){ C=3*C+P2(i); a++; }
   BigInteger mod=P2(L), inv=1; for(int it=0;it<12;it++) inv=((inv*(2-P3(a)*inv))%mod+mod)%mod; var n=((-C*inv)%mod+mod)%mod;
   foreach(var h in hits) if((n-h.r)%P2(Math.Min(h.L,L))==0) ov149++;
   foreach(var c in cyl) if((n-c.res)%P2(Math.Min(c.e,L))==0) ov181++;
   foreach(var p in pure) if((n-p.res)%P2(Math.Min(p.i,L))==0) ovPure++;
   if((n-103)%8192==0) inC85++;
  }
  Console.WriteLine($"family j=15..200: overlaps with the 149: {ov149}; with the 181 projections: {ov181}; with pure binary rules: {ovPure}; inside 103 mod 8192: {inC85}; max pure exponent {pure.Max(p=>p.i)}, max mixed binary exponent {mixed.Max(m=>m.i)}");
  Chk.A(ov149==0&&ov181==0&&ovPure==0&&inC85==0,"family disjoint");
  // finite-rule factor on -1 mod 2^15 (the family's binary test for mixed rules)
  act=mixed.Where(m=>(-1-m.bres)%P2(m.i)==0).Select(m=>(m.tres,m.j)).ToList(); var qf=Unc(0,0);
  Console.WriteLine($"active mixed rules at -1: {act.Count}; factor {qf}; equals 2519180/4782969: {qf==new F(2519180,4782969)}");
  Chk.A(mixed.Max(m=>m.i)<=15&&qf==new F(2519180,4782969),"family factor Q");
  Console.WriteLine($"checks passed {Chk.pass}, failed {Chk.fail}");
 }
}
