// R8 part 1: roster of the successful depth-27 children of 103 mod 8192; meeting definitions; output roster file.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text; using System.Security.Cryptography;
class P {
  static void Main(string[] args){
    string outDir=args[0]; const int D=27; long M=1L<<D; int N=16384; long PAR=103, STEP=8192;
    int[] cnt=new int[12]; // variant counts of meeting-successful children and overlap with descent
    string[] names={"V0 any j: x_j=2 mod 3, m<r, 2L<3*2^d (R2/CollatzSeven)","V1 as V0 but L_j>=2^d (window 1<=L/2^d<3/2)","V2 as V0 but x_j>=r","V3 as V0 but only first j with x_j=2 mod 3","V4 as V0 and not descent at same j (not(x_j<r && L_j<2^d))","V5 V0 with m odd-check and m<x_j","V6 V0 at j with a_j>=1 and L_j>=2^d and x_j>=r"};
    int nv=names.Length; int[] meetCount=new int[nv]; int[] overlap=new int[nv]; int[] meetOnly=new int[nv];
    int descTotal=0; var sb=new StringBuilder(); sb.AppendLine("residue_mod_2^27,kind,descent_step,meeting_step,meeting_partner_m,a_at_step,L_over_2^27_num/den");
    var roster=new List<long>();
    for(int i=0;i<N;i++){ long r=PAR+STEP*i; long x=r; long p3=1; int a=0;
      bool desc=false; int descJ=0; bool[] mv=new bool[nv]; int firstMeetJ=0; int meetJ=0; long meetM=0; int meetA=0; bool firstSeen=false; bool v3=false;
      for(int j=1;j<=D;j++){ if((x&1)==1){ x=(3*x+1)/2; a++; p3*=3; } else x/=2; long Lj=p3*(1L<<(D-j));
        if(!desc && x<r && Lj<M){ desc=true; descJ=j; }
        if(x%3==2){ long m=(2*x-1)/3; bool bs=(m>0&&m<r&&2*Lj<3*M);
          if(!firstSeen){ firstSeen=true; v3=bs; }
          if(bs){ mv[0]=true; if(meetJ==0){ meetJ=j; meetM=m; meetA=a; }
            if(Lj>=M) mv[1]=true; if(x>=r) mv[2]=true; if(!(x<r&&Lj<M)) mv[4]=true; if(m<x) mv[5]=true; if(a>=1&&Lj>=M&&x>=r) mv[6]=true; } } }
      mv[3]=v3;
      if(desc) descTotal++;
      for(int v=0;v<nv;v++){ if(mv[v]){ meetCount[v]++; if(desc) overlap[v]++; else meetOnly[v]++; } }
      if(desc||mv[0]){ roster.Add(r); string kind=desc&&mv[0]?"both":desc?"descent":"meeting"; sb.AppendLine($"{r},{kind},{descJ},{meetJ},{meetM},{meetA},{(desc?"":"")}"); }
    }
    Console.WriteLine($"descent successes: {descTotal}; roster size (V0): {roster.Count}");
    for(int v=0;v<nv;v++) Console.WriteLine($"{names[v]}: meeting {meetCount[v]}, overlap with descent {overlap[v]}, meeting-only {meetOnly[v]}, union with descent {descTotal+meetOnly[v]}");
    File.WriteAllText(Path.Combine(outDir,"roster_14402_certificates.csv"),sb.ToString());
    var canon=string.Join("\n",roster.Select(z=>z.ToString()))+"\n"; var h=SHA256.HashData(Encoding.ASCII.GetBytes(canon)); Console.WriteLine("SHA-256 of sorted roster residues (one per line, LF): "+Convert.ToHexString(h));
  }
}
