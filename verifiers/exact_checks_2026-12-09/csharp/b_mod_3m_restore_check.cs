// distribution of B mod 3^m over all compositions (e_1..e_g) of E into positive parts; B = sum_{i<g} 3^(g-1-i) 2^(E_i), E_0 = 0
using System;
class P{ static long[] c; static int g,E,mod;
 static void Rec(int i,int Ei,long B){ // B = affine numerator after i letters
  if(i==g){ if(Ei==E) c[(int)(B%mod)]++; return; }
  for(int e=1; Ei+e<=E-(g-1-i); e++){ if(i==g-1 && Ei+e!=E) continue; long p=1; for(int k=0;k<Ei;k++) p=p*2%mod; Rec(i+1,Ei+e,(3*B+p)%mod); } }
 static void Main(){
  foreach(var q in new[]{new[]{12,19,27},new[]{12,19,81},new[]{14,22,243}}){ g=q[0];E=q[1];mod=q[2]; c=new long[mod]; Rec(0,0,0);
   long tot=0,min=long.MaxValue,max=0,units=0,nonunit=0; for(int r=0;r<mod;r++){ if(r%3==0){ nonunit+=c[r]; continue;} units++; tot+=c[r]; min=Math.Min(min,c[r]); max=Math.Max(max,c[r]); }
   Console.WriteLine($"g={g} E={E} mod {mod}: words {tot}, in non-units {nonunit}, unit classes {units}, mean {(double)tot/units:F0}, min {min}, max {max}"); }
  for(int G=10;G<=160;G*=2){ int J=(int)Math.Floor(G*Math.Log(3,2)+Math.Log(47.0/32,2)); double best=double.NegativeInfinity; for(int e=G;e<=J;e++){ double lc=0; for(int k=1;k<=G-1;k++) lc+=Math.Log((double)(e-k)/k); best=Math.Max(best,lc-G*Math.Log(3)); } Console.WriteLine($"g={G} J={J} ratio {Math.Exp(best):G3} root {Math.Exp(best/G):F3}"); }
  double al=Math.Log(2)/Math.Log(3); double H=-al*Math.Log(al,2)-(1-al)*Math.Log(1-al,2); Console.WriteLine($"H2 {H:F4}; 2^-(1-H2)log2 3 = {Math.Pow(2,-(1-H)*Math.Log(3,2)):F4}"); } }
