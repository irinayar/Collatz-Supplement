// 2026-12-02 (Claude): independent check of explorer step 06 (two thirteen-step descents).
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Step06 {
  static long T(long x){ return (x&1)==1 ? (3*x+1)/2 : x/2; }
  static bool InitialC08(long n){ long m=n+1; int k=0; while((m&1)==0){ m>>=1; k++; } if(k>9) return false; return (m%4)==((k%2==0)?1:3); }
  static bool Pilot(long n){ return n%192==47 || n%576==175 || n%5184==303 || n%5184==1711; }
  static bool Old(long n){ return n%4==1 || n%16==3 || n%32==11 || n%32==23 || InitialC08(n) || n%3==2 || Pilot(n)
      || n%128==7 || n%128==59 || n%256==39 || n%2304==103 || n%20736==6247 || n%1024==615; }
  static bool N1(long n){ return n%73728==12391; }
  static bool N2(long n){ return n%73728==69991; }
  public static string Run(){
    var sb=new StringBuilder(); long P=663552; long old=0,neu=0,ov=0,p=0,pc=0,a=0,ac=0,t=0,tc=0,r=0,rc=0;
    for(long n=1;n<P;n+=2){
      bool o=Old(n), s=N1(n)||N2(n); if(o) old++; if(s&&!o) neu++; if(s&&o) ov++; bool u=o||s;
      if(n%32==7){ p++; if(u) pc++; } if(n%96==7){ a++; if(u) ac++; } if(n%768==103){ t++; if(u) tc++; } if(n%2304==871){ r++; if(u) rc++; }
    }
    sb.AppendLine("odd residues "+(P/2)+": old "+old+", new "+neu+", overlap "+ov+", tail 216 equivalents -> union "+(old+neu+216)+" / "+(P/2));
    sb.AppendLine("parent 7 mod 32 "+pc+"/"+p+"; 7 mod 96 "+ac+"/"+a+"; 103 mod 768 "+tc+"/"+t+"; 871 mod 2304 "+rc+"/"+r);
    var q=new List<int>(); for(int k=0;k<32;k++){ long n=871+2304L*k; if(!(k%4==3 || k%32==5 || k%32==30)) q.Add(k); }
    sb.AppendLine("remaining q mod 32 ("+q.Count+"): "+string.Join(",",q));
    var h=0; for(int k=0;k<864;k++){ if(k%3==0 || k%27==8 || k%4==2 || k%96==16 || k%96==91) h++; } sb.AppendLine("covered h atoms of 864: "+h+" (remaining "+(864-h)+")");
    long[] st={12391,69991}; long[] U={8249,7993}; string[] words={"1110111101000","1110111110000"}; int bad=0;
    for(int c=0;c<2;c++) for(long k=0;k<3000;k++){ long n=st[c]+73728*k, x=n; var w=""; int first=0;
        for(int i=1;i<=13;i++){ w+=(x&1); x=T(x); if(x<n && first==0) first=i; }
        if(w!=words[c] || first!=13 || 8192*x!=6561*n+U[c] || x!=(c==0?9925:56057)+59049*k) bad++; }
    sb.AppendLine("path failures (t<3000): "+bad);
    // bounded affine inverse search from the eleven source endpoints of the three residual branches
    foreach(long r0 in new long[]{871,3175,5479}){
      long A=r0, B=9216; var ends=new List<long[]>{ new long[]{A,B} }; var w=""; long x=A, y=B;
      for(int i=0;i<10;i++){ w+=(x&1); if((x&1)==1){ x=(3*x+1)/2; y=3*y/2; } else { x/=2; y/=2; } ends.Add(new long[]{x,y}); }
      long visits=0, hits=0;
      foreach(var e in ends){ var stack=new Stack<long[]>(); stack.Push(new long[]{e[0],e[1],0});
        while(stack.Count>0){ var s=stack.Pop(); visits++; if(s[0]>0 && s[0]<r0 && s[1]<=9216) hits++;
          if(s[2]==22) continue; stack.Push(new long[]{2*s[0],2*s[1],s[2]+1});
          if(s[0]%3==2 && s[1]%3==0) stack.Push(new long[]{(2*s[0]-1)/3,2*s[1]/3,s[2]+1}); } }
      sb.AppendLine("branch "+r0+" word "+w+": visits "+visits+", hits "+hits);
    }
    return sb.ToString();
  }
}
