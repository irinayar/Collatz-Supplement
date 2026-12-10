// R6: search for the chat's counts 5,805 / 990 / 600 / 14,665 under natural readings (five-even, k=5).
using System;using System.Collections.Generic;
static class P{ const long INF=long.MaxValue;
 static long Pw(long b,int e){long r=1;for(int i=0;i<e;i++)r*=b;return r;}
 static long[] H(long x,int k){int a=0;long u=x+1;while(u%3==0){u/=3;a++;}
  if(k==0){var r0=new long[a+1];for(int r=0;r<=a;r++)r0[r]=Pw(2,r)*Pw(3,a-r)*u-1;return r0;}
  var list=new List<long>();for(int l=0;l<=a;l++){long y=2*(Pw(2,l)*Pw(3,a-l)*u-1);var ch=H(y,k-1);for(int s=0;s<ch.Length;s++){int idx=l+s;while(list.Count<=idx)list.Add(INF);if(ch[s]<list[idx])list[idx]=ch[s];}}return list.ToArray();}
 static int V3(long z){int a=0;while(z%3==0){z/=3;a++;}return a;}
 static void Main(){
  var targets=new long[]{5805,990,600,14665};
  // families: for each N<=20000 compute cumulative counts; report any hit
  long c_adj=0, c_adjA2=0, c_all=0, c_a2all=0, c_a2r0=0, c_a2ge=0, c_valid=0, c_x2=0, c_a2cnt=0, c_a1=0, c_a1pairs=0, c_a0=0;
  long c_rge=0; long c_a2_Rp2=0, c_infcmp=0;
  for(long x=1;x<=20000;x++){
    var h=H(x,5);int R=h.Length-1;long u=x+1;int a=0;while(u%3==0){u/=3;a++;}
    c_adj+=R; c_all+=R+1; if(a>=2){c_a2cnt++; c_adjA2+=R; c_a2all+=R+1; c_a2r0+=R-(a-2)+1; c_a2ge+=Math.Max(0,R-a+1); c_a2_Rp2+=(R+2)-(a-2)+1; }
    if(a==1){c_a1++; c_a1pairs+=R;}
    if(a==0){c_a0++;}
    long[] vals={c_adj,c_adjA2,c_all,c_a2all,c_a2r0,c_a2ge,c_a2cnt,c_a1pairs,c_a2_Rp2};
    string[] names={"sum R (adjacent pairs, all x)","sum R, a>=2","sum (R+1) all x","sum (R+1) a>=2","a>=2: r in [a-2,R]","a>=2: r in [a,R]","#x with a>=2","sum R, a==1","a>=2: r in [a-2,R+2]"};
    for(int i=0;i<vals.Length;i++) foreach(var t in targets) if(vals[i]==t) Console.WriteLine($"HIT x<={x}: {names[i]} = {vals[i]}");
  }
  // other: number of (x,r) with x<=N and x odd/even etc not tried
  Console.WriteLine("scan finished");
 }}
