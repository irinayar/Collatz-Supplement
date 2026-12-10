// words of length j <-> least realizers r in [1,2^j]; E = T^j(r). count E<=j^2 (all-even word counted as E=0), and guards at every k in 8..j
using System;
class P{ static void Main(){ for(int j=8;j<=16;j++){ long only=0, all=0;
 for(long r=1;r<=(1L<<j);r++){ long x=r; bool guard=true, odd=false;
  // prefix k of this word has its own least realizer r mod 2^k
  for(int k=8;k<=j;k++){ long rk=((r-1)%(1L<<k))+1, y=rk; bool o=false; for(int i=0;i<k;i++){ if((y&1)==1){ y=(3*y+1)/2; o=true; } else y/=2; } long R=o?y:0; if(R>(long)k*k){ guard=false; } if(k==j && R<=(long)j*j) only++; }
  if(guard) all++; }
 Console.WriteLine($"j={j}: R<=j^2: {only}; all guards 8..j: {all}"); } } }
