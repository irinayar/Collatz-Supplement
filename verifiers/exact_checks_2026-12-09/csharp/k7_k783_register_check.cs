// k7_k783_register_check.cs  (Claude, writer, 2026-12-08) - independent check of the register automaton
// (1) the eight rules against actual integers; (2) the run-of-ones lemma; (3) continuation counts N_s(L), L<=18.
using System; using System.Numerics;
class P {
  static BigInteger Pow3(int e){ return BigInteger.Pow(3,e); }
  static BigInteger T(BigInteger x){ return x.IsEven ? x/2 : (3*x+1)/2; }
  // one automaton step from (c,R) given the letter lm of m; returns false if a division is not exact (must not happen)
  static bool Step(ref int c, ref BigInteger R, int lm, out int ln){
    int r = (int)(((R % 2) + 2) % 2); ln = lm ^ r; int e = Math.Abs(c);
    if(ln==lm){ BigInteger num = ln==0 ? R : 3*R+1-Pow3(e); if(!num.IsEven) return false; R = num/2; return true; }
    BigInteger nm;
    if(c>=0 && ln==1){ nm=3*R+1; if(!nm.IsEven) return false; c=c+1; R=nm/2; return true; }
    if(c>=1 && ln==0){ nm=R-Pow3(c-1); if(!nm.IsEven) return false; c=c-1; R=nm/2; return true; }
    if(c==0 && ln==0){ nm=1-3*R; if(!nm.IsEven) return false; c=-1; R=nm/2; return true; }
    if(c<0 && ln==0){ nm=3*R+1; if(!nm.IsEven) return false; c=c-1; R=nm/2; return true; }
    if(c<=-2 && ln==1){ nm=R-Pow3(e-1); if(!nm.IsEven) return false; c=c+1; R=nm/2; return true; }
    /* c==-1, ln==1 */ nm=R-1; if(!nm.IsEven) return false; c=0; R=-nm/2; return true;
  }
  static long[] cnt = new long[40]; static long[] cnt6 = new long[40];
  static void Dfs(int c, BigInteger R, int depth, int zerosN, int maxL, bool first){
    if(depth==maxL) return;
    for(int lm=0; lm<2; lm++){
      if(first && lm==1) continue; // the first letter of m after the run is 0 (lemma)
      int c2=c; BigInteger R2=R; int ln; if(!Step(ref c2, ref R2, lm, out ln)) throw new Exception("non-integer");
      int z2 = zerosN + (ln==0?1:0);
      if(c2==0 && R2.IsZero){ cnt[depth+1]++; if(z2==6) cnt6[depth+1]++; continue; } // first merge: stop this path
      Dfs(c2,R2,depth+1,z2,maxL,false);
    }
  }
  static void Main(){
    var rng=new Random(81208); long trans=0, neg=0, fail=0, meetMismatch=0;
    for(int t=0;t<20000;t++){
      var bytes=new byte[12]; rng.NextBytes(bytes); bytes[11]&=0x7F; BigInteger n=new BigInteger(bytes)+(BigInteger.One<<80);
      int d=1+rng.Next(2000); BigInteger m=n-d; BigInteger x=n,z=m; int a=0,a2=0; int c=0; BigInteger R=d;
      for(int j=0;j<40;j++){
        int lm=z.IsEven?0:1, lnTrue=x.IsEven?0:1; int ln;
        if(!Step(ref c, ref R, lm, out ln)){ fail++; break; }
        if(ln!=lnTrue){ fail++; break; }
        if(lnTrue==1) a++; if(lm==1) a2++; x=T(x); z=T(z); trans++; if(c<0) neg++;
        BigInteger reg = c>=0 ? x-Pow3(c)*z : z-Pow3(-c)*x;
        if(c!=a-a2 || reg!=R){ fail++; break; }
        bool meet = (x==z && a==a2); if(meet != (c==0 && R.IsZero)) meetMismatch++;
      }
    }
    Console.WriteLine("rules: transitions "+trans+" (c<0: "+neg+") failures "+fail+" meeting mismatches "+meetMismatch);
    // (2) run-of-ones lemma
    int lf=0, lc=0;
    for(int s=1;s<=5;s++) for(int k=s+1;k<=30;k++) for(int t=1;t<60;t+=2){
      BigInteger n=(BigInteger.One<<k)*t-1, m=n-((1<<s)-1); BigInteger x=n,z=m; int a=0,a2=0; string wn="",wm="";
      for(int j=0;j<k;j++){ wn+= x.IsEven?"0":"1"; wm+= z.IsEven?"0":"1"; if(!x.IsEven)a++; if(!z.IsEven)a2++; x=T(x); z=T(z); }
      lc++; bool ok = a-a2==s && x-Pow3(s)*z==Pow3(s)-1 && x.IsEven && z.IsEven && wn==new string('1',k) && wm==new string('0',s)+new string('1',k-s);
      if(!ok) lf++;
    }
    Console.WriteLine("run lemma: cases "+lc+" failures "+lf);
    // (3) continuation counts
    for(int s=1;s<=2;s++){
      Array.Clear(cnt,0,cnt.Length); Array.Clear(cnt6,0,cnt6.Length);
      Dfs(s, Pow3(s)-1, 0, 0, 18, true);
      var sb=new System.Text.StringBuilder("N_"+s+":"); for(int L=1;L<=18;L++) if(cnt[L]>0) sb.Append(" L"+L+"="+cnt[L]+"("+cnt6[L]+")");
      Console.WriteLine(sb.ToString());
    }
  }
}
