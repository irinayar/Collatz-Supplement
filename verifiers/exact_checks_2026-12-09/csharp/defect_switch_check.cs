// 2026-12-03 (Claude): second reading of the defect-switch law and of the bounded-reset construction.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class DefectLaw {
  class W { public string s; public int l,a; public long A,D,C,al; }
  static List<W> Words(int L){ var r=new List<W>(); for(int l=1;l<=L;l++) for(int m=0;m<(1<<l);m++){ var w=new W(); w.l=l; long A=1,C=0,D=1; var sb=new StringBuilder(); for(int i=0;i<l;i++){ int b=(m>>i)&1; sb.Append(b); if(b==1){ A*=3; C=3*C+D; w.a++; } D*=2; } w.s=sb.ToString(); w.A=A; w.D=D; w.C=C; w.al=D-A; r.Add(w); } return r; }
  static int V2(long v){ if(v==0) return 1000; if(v<0) v=-v; int k=0; while((v&1)==0){ v>>=1; k++; } return k; }
  static int V2(BigInteger v){ if(v.IsZero) return 1000000; if(v.Sign<0) v=-v; int k=0; while(v.IsEven){ v>>=1; k++; } return k; }
  static int Reps(W w,long n){ int r=0; while(true){ foreach(char c in w.s){ if((int)(n&1)!=c-'0') return r; n=(n&1)==1?(3*n+1)/2:n/2; } r++; if(r>60) return r; } }
  static string Primitive(string s){ for(int p=1;p<=s.Length;p++){ if(s.Length%p!=0) continue; bool ok=true; for(int i=p;i<s.Length&&ok;i++) if(s[i]!=s[i-p]) ok=false; if(ok) return s.Substring(0,p); } return s; }
  public static string Run(){
    var sb=new StringBuilder(); var ws=Words(6);
    long cases=0,bad=0; foreach(var w in ws) for(long n=1;n<=3000;n++){ long e=w.al*n-w.C; if(e==0) continue; cases++; if(Reps(w,n)!=V2(e)/w.l) bad++; }
    sb.AppendLine("legality r*l<=v2(E): cases "+cases+", failures "+bad);
    long sw=0,swBad=0,pairs=0,pBad=0; foreach(var u in ws) foreach(var v in ws){ long delta=u.al*v.C-v.al*u.C; bool same=Primitive(u.s)==Primitive(v.s); pairs++; if((delta==0)!=same) pBad++; if(delta==0) continue; int c=V2(delta);
        int common=0; while(common<100 && u.s[common%u.l]==v.s[common%v.l]) common++; if(common!=c || c>u.l+v.l-1) pBad++;
        for(long n=1;n<=300;n++){ long eu=u.al*n-u.C, ev=v.al*n-v.C; if(eu==0||ev==0) continue; int b=V2(eu), b2=V2(ev); sw++; if(b<c?b2!=b:(b>c?b2!=c:b2<=c)) swBad++; } }
    sb.AppendLine("word pairs "+pairs+", Delta/primitive/prefix failures "+pBad+"; switch rule cases "+sw+", failures "+swBad);
    // prefix family 1101^r
    int fam=0,famBad=0; for(int r=5;r<=59;r+=6){ fam++; BigInteger z=(BigInteger.Pow(2,r+3)-13)/9, x=z+2, q=3*x+1; if((BigInteger.Pow(2,r+3)-13)%9!=0||z.IsEven||3*z<2*x-1) famBad++; var c=z; var word="110"+new string('1',r); for(int i=0;i<word.Length;i++){ if((c.IsEven?0:1)!=word[i]-'0') famBad++; c=c.IsEven?c>>1:(3*c+1)>>1; if(c<x||c==q) famBad++; if(i==2 && (c!=BigInteger.Pow(2,r)-1 || V2(c)!=0 || V2(-c-1)!=r)) famBad++; } }
    sb.AppendLine("prefix family r=5..59: members "+fam+", failures "+famBad);
    return sb.ToString(); }
  static int Flog(int j){ var p=BigInteger.Pow(3,j); int b=0; while(p>1){ p>>=1; b++; } return b; }
  public static string Reset(int L,int nLo,int nHi){
    var sb=new StringBuilder(); var ws=Words(L); int DL=4; foreach(var w in ws){ for(int r=1;r<=2000;r++){ var num=BigInteger.Pow(w.A,r); var den=BigInteger.Pow(w.D,r); if(num<9*den && 9*num>den) DL=Math.Max(DL,w.l*r); else break; } }
    int H=DL+L; var z0=BigInteger.Pow(3,L)+1; int h=0; foreach(var w in ws){ var e=w.al*z0-w.C; int k=0; while(!e.IsZero && e%3==0){ e/=3; k++; } h=Math.Max(h,k); } h++;
    string vec0=null; int cases=0,bad=0;
    for(int n=nLo;n<=nHi;n++){ var p3=BigInteger.Pow(3,n); int En=Flog(n); var p2=BigInteger.Pow(2,En); if(!(3*p3>4*p2 && 2*p3<3*p2)) continue; cases++;
      var wb=new StringBuilder("1"); int prev=0; for(int j=1;j<=n;j++){ int E=Flog(j); wb.Append('1'); if(E-prev==2) wb.Append('0'); prev=E; } wb.Append("1110"); string word=wb.ToString(); int m=word.Length;
      string w0=word+"0"; BigInteger r=0,s=0; int a=0; for(int i=0;i<=m;i++){ int bit=w0[i]-'0'; if((int)(s&1)!=bit){ r+=BigInteger.One<<i; s+=BigInteger.Pow(3,a); } if((int)(s&1)==1){ s=(3*s+1)>>1; a++; } else s>>=1; }
      BigInteger P=BigInteger.One<<(m+1), T=BigInteger.Pow(3,h), Z=16*(m+1)*(BigInteger.One<<m);
      BigInteger z=r; while((z-z0)%T!=0) z+=P; while(z<Z) z+=P*T; while(z-P*T>=Z) z-=P*T;
      var states=new BigInteger[m+1]; states[0]=z; for(int i=0;i<m;i++){ var c=states[i]; if((c.IsEven?0:1)!=word[i]-'0') bad++; states[i+1]=c.IsEven?c>>1:(3*c+1)>>1; }
      var q=states[m]; var x=(q-1)/3; if(!q.IsEven||(q-1)%3!=0||x.IsEven||!(8*x>9*z&&3*x<4*z)) bad++; for(int i=1;i<=m;i++){ if(states[i]<x||states[i]>=10*z||(i<m&&states[i]==q)) bad++; }
      var vec=new StringBuilder(); int H0=0; foreach(var w in ws){ var e=w.al*z-w.C; int v2=V2(e); int v3=0; var f=e; while(!f.IsZero&&f%3==0){ f/=3; v3++; } vec.Append(v2+"."+v3+";"); H0=Math.Max(H0,v2); }
      if(vec0==null) vec0=vec.ToString(); else if(vec0!=vec.ToString()) bad++;
      var val=new int[m+1][]; for(int p=0;p<=m;p++){ val[p]=new int[ws.Count]; for(int k=0;k<ws.Count;k++){ var e=ws[k].al*states[p]-ws[k].C; val[p][k]=V2(e); if(p<=m-H && val[p][k]>=H) bad++; } }
      if(m>H+DL){ int cut=m-H; var best=new Dictionary<int,int>[cut+1]; for(int p=0;p<=cut;p++) best[p]=new Dictionary<int,int>();
        for(int p=0;p<cut;p++){ if(p>0 && best[p].Count==0) continue; for(int k=0;k<ws.Count;k++){ var w=ws[k]; int baseCost=int.MaxValue; if(p==0) baseCost=0; else foreach(var kv in best[p]){ int rho=val[p][k]-val[p][kv.Key]; int c=kv.Value+Math.Max(0,rho); if(c<baseCost) baseCost=c; }
              int end=p; while(end+w.l<=cut){ bool ok=true; for(int i=0;i<w.l&&ok;i++) if(word[end+i]!=w.s[i]) ok=false; if(!ok) break; end+=w.l; int cur; if(!best[end].TryGetValue(k,out cur)||baseCost<cur) best[end][k]=baseCost; } } }
        int min=int.MaxValue; foreach(var kv in best[cut]) min=Math.Min(min,kv.Value); int lower=m-H-DL-H0; if(min<lower) bad++; if(n>=295) sb.AppendLine("  n="+n+" m="+m+" H="+H+" H0="+H0+" lower bound "+lower+", exact minimum at cut "+(min==int.MaxValue?"none":min.ToString())); } }
    sb.Insert(0,"L="+L+": D_L="+DL+", admissible n in ["+nLo+","+nHi+"] "+cases+", failures "+bad+"\n");
    return sb.ToString(); }
}
