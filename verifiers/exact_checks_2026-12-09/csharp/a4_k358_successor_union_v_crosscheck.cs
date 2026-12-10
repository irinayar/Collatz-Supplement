using System; using System.Linq;
class P {
 static long Tl(long x)=> (x&1)==0? x/2 : (3*x+1)/2;
 static bool Desc(long t,int H){ long x=7+32*t, y=x; for(int j=1;j<=H;j++){ y=Tl(y); if(y<x) return true; } return false; }
 static long G(long a,long b){ while(b!=0){var r=a%b;a=b;b=r;} return a; }
 static void Main(){
  foreach(int H in new[]{14,16}){
   var bin=new bool[2048]; for(int r=0;r<2048;r++) bin[r]=Desc(r,H)||r%512==26;
   int nb=bin.Count(b=>b); long num=(long)2048*81-(long)(2048-nb)*43, den=2048L*81; long g=G(num,den);
   Console.WriteLine($"direct descent <= {H} + C74 + 4 ternary: binary residues {nb}/2048, union {num/g}/{den/g}");
  }
 }
}
