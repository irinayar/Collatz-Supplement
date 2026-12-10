// k654_mask_replay.cs  (Claude, writer, 2026-12-09)
// Independent exact replay of the K654 prefix-mask extension (ChatGPT):
// words with A_t <= d(t)=floor(t log2 3) for all t<=J, cylinder r mod 2^(A+1) from 3^J r + c_J = 2^A (mod 2^(A+1)),
// lifted to P=2^(d(J)+1) and to 3P keeping units mod 3; maximal number of labels in W consecutive integers (cyclic).
using System; using System.Collections.Generic;
class P {
  static int J; static int[] d; static ulong inv3 = 0xAAAAAAAAAAAAAAABUL; static ulong[] inv3pow;
  static long words = 0; static List<long> labels = new List<long>(); static long Pmod;
  static void Dfs(int t, int A, long c){
    if(t==J){
      words++;
      ulong rr = (ulong)((1L<<A) - c); // 2^A - c_J, may wrap: use unsigned arithmetic
      ulong r = (inv3pow[J] * rr) & ((1UL<<(A+1)) - 1UL);
      long step = 1L<<(A+1); long lifts = 1L<<(d[J]-A);
      for(long k=0;k<lifts;k++){ long y = (long)r + step*k; for(int q=0;q<3;q++){ long z = y + q*Pmod; if(z%3!=0) labels.Add(z); } }
      return; }
    int dn = d[t+1];
    for(int a = A+1; a <= dn; a++) Dfs(t+1, a, 3*c + (1L<<A));
  }
  static void Main(string[] args){
    int[] Js = new int[]{1,2,3,4,5,6,7,8,9,10,11,12};
    foreach(int jj in Js){
      J=jj; d=new int[J+2]; for(int t=0;t<=J+1;t++) d[t]=(int)Math.Floor(t*Math.Log(3,2)+1e-12);
      // exact integer check of floors: 2^d <= 3^t < 2^(d+1)
      for(int t=1;t<=J;t++){ long p3=1; for(int i=0;i<t;i++) p3*=3; if(!((1L<<d[t])<=p3 && p3<(1L<<(d[t]+1)))) throw new Exception("floor"); }
      inv3pow=new ulong[J+1]; inv3pow[0]=1; for(int t=1;t<=J;t++) inv3pow[t]=inv3pow[t-1]*inv3;
      words=0; labels.Clear(); Pmod = 1L<<(d[J]+1);
      Dfs(0,0,0);
      var arr = labels.ToArray(); Array.Sort(arr);
      long M = 3*Pmod; var uniq=new HashSet<long>(arr).Count;
      string res = "J="+J+" P="+Pmod+" words="+words+" labels="+arr.Length+" distinct="+uniq;
      foreach(int W in new int[]{2100,2101,2102}){
        long whole = W / M; long rem = W % M; int best=0; long bestStart=-1; int n=arr.Length; int j=0;
        // two pointers over two periods
        long[] ext=new long[2*n]; for(int i=0;i<n;i++){ ext[i]=arr[i]; ext[i+n]=arr[i]+M; }
        for(int i=0;i<n;i++){ if(j<i) j=i; while(j+1<2*n && ext[j+1]-ext[i] < rem) j++; int cnt= rem>0 ? j-i+1 : 0; if(cnt>best){best=cnt; bestStart=arr[i];} }
        res += " | W="+W+": max "+(whole*n+best)+" (periods "+whole+" x "+n+" + "+best+")";
      }
      Console.WriteLine(res);
    }
  }
}
