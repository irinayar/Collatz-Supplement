# Own lower bound for the ghost measure in the fibre {x_r} x Z_3, with the capped Haar input (K1474 capped recursion)
# at p=0 instead of min(1,e^{2G}). Derived from my K1486 program ghost_own.py; the tail uses the corrected factor pi(w+1)^2.
# Written separately; only the decomposition (Prop. cover, basin reindexing) follows the source.
import sys, math, time
from functools import lru_cache
L1=math.log(1.5); L2=math.log(2); L3=math.log(3)
EPS=float(sys.argv[4]) if len(sys.argv)>4 else 1e-7
UP=1+1e-9   # round every float sum up


import numpy as np
DELTA=float(__import__('os').environ.get('GPC_DELTA','0.001')); GMAX=22.0; NIT=int(__import__('os').environ.get('GPC_NIT','60'))
def capped_table():
    N=int(round(GMAX/DELTA)); G=-np.arange(N+1)*DELTA     # grid G_k=-k*delta, k=0..N
    h=np.minimum(1.0,np.exp(2*G))
    AMAX=int((GMAX+L1)/L2)+3
    for it in range(NIT):
        sums=[np.zeros(N+1),np.zeros(N+1)]
        for a in range(AMAX+1):
            hh=G+L1-a*L2
            F=np.empty(N+1)
            pos=hh>0
            F[pos]=1.0
            k=np.floor(-hh/DELTA+1e-12).astype(np.int64)    # round argument UP to grid: G_k >= hh
            inside=(~pos)&(k<=N)
            F[inside]=h[k[inside]]
            out=(~pos)&(k>N)
            F[out]=np.exp(2*hh[out])
            sums[a%2]+=F
        # geometric tail beyond AMAX (all arguments below -GMAX there): e^{2h} terms, ratio 1/16
        for par in (0,1):
            a1=AMAX+1 if (AMAX+1)%2==par else AMAX+2
            sums[par]+=np.exp(2*(G+L1-a1*L2))/(1-1/16)
        new=(np.minimum(1,sums[0])+np.minimum(1,sums[1]))/3
        h=np.minimum(h,new*(1+1e-12))
    return h
HCAP=capped_table()
def Hcap(G):
    if G>-1e-9: return 1.0
    k=int(np.floor(-G/DELTA+1e-12))
    if k>len(HCAP)-1: return min(1.0,math.exp(2*G))
    return float(HCAP[k])

def T(n): return n//2 if n%2==0 else (3*n+1)//2

def parities(r,K):
    e=[]; n=r
    for _ in range(K): e.append(n%2); n=T(n)
    return e

# crossing bound: value known mod 3^p (higher digits uniform), surplus G<=0 (need gain -G).
# first: None (free), 'a>=1' (first letter not O), 'a=0' (first letter not D)
def crude(p,G):  # valid when G+p*L1<=0 : e^{2G} 2.4^p
    return math.exp(2*G)*2.4**p

@lru_cache(maxsize=None)
def bound(p,z,Gk,first=None):
    G=Gk/1e12
    if p==0:
        return Hcap(G)                          # capped recursion (K1474), <= min(1,e^{2G})
    if G+p*L1<=0 and first is None and crude(p,G)<EPS:
        return crude(p,G)
    m=3**p; s=0.0
    zr=z%3
    if zr==0: return 0.0                         # no O is ever legal
    a0=0 if zr==2 else 1                         # 2^a z = 2 mod 3
    if first=='a>=1' and a0==0: a0=2
    amax=None
    if first=='a=0':
        if a0!=0: return 0.0
        amax=0
    a=a0
    while True:
        if amax is not None and a>amax: break
        Gc=G+L1-a*L2
        if Gc>=-1e-9: s+=1.0   # gain 0 (equality case) counted as covered; nonzero gains are >=0.0135 from 0
        else:
            if Gc+(p-1)*L1<=0 and crude(p-1,Gc)<EPS:
                # geometric tail for this and all further a of the same parity (crude bound valid)
                if amax is None:
                    s+=crude(p-1,Gc)/(1-1/16)
                    break
                s+=crude(p-1,Gc)
            else:
                zc=((pow(2,a+1,3*m)*z-1)//3)%(m//3) if False else (((pow(2,a+1)*z-1)//3)%(m//3))
                s+=bound(p-1,zc,round(Gc*1e12))
        if s>=1: return 1.0
        a+=2
    return min(1.0,s*UP)

def basin(M):
    out=[]
    for u in range(3,M+1,2):
        n=-u; o=e=0; seen=0
        while n!=-1:
            if n in (-5,-7,-10) or n in CYC17: break
            if n%2: o+=1
            else: e+=1
            n=T(n)
        else:
            out.append((u,o,e))
    return out
CYC17=set()
n=-17
while True:
    CYC17.add(n); n=T(n)
    if n==-17: break

def ghost(r,K,V,BAS,M):
    eps=parities(r,K)
    o=[0]; c=[0]
    for x in eps:
        if x: o.append(o[-1]+1); c.append(3*c[-1]+2**(len(c)-1))
        else: o.append(o[-1]); c.append(c[-1])
    B=[o[j]*L3-j*L2 for j in range(K+1)]
    assert all(B[j]>0 for j in range(1,K+1)), 'slope'
    oK=o[K]; cK=c[K]
    num=2**K+cK; w=0
    while num%3==0: num//=3; w+=1
    assert w<oK
    pp=oK+V-w
    tot=0.0; parts=[0,0,0,0]
    piw=1.0
    for mm in range(1,w+2): piw*=1+1/(6*mm+2)
    tau=piw**2*(4/9)*math.exp(-2*B[K])*2.4**pp/(2*(M-1))   # weight lemma: 3^o/2^n <= pi(o)/u
    for (u,ou,eu) in BAS:   # every deterministic or boundary node beyond time K has gain < 0
        mmin=max(1,ou-w)
        assert (ou-mmin)*L1-eu*L2-B[K] < 0, ('gain',u)
    for y0 in range(3**V):
        S0=bound(V,y0,0)
        Sk=0.0
        for j in range(1,K+1):
            mod=3**(o[j]+V)
            yj=((3**o[j]*y0+c[j])*pow(2,-j,mod))%mod
            Sk+=bound(o[j]+V,yj,round(-B[j]*1e12),'a>=1' if eps[j-1] else 'a=0')
        modK=3**(oK+V)
        yK=((3**oK*y0+cK)*pow(2,-K,modK))%modK
        mp=3**pp
        eta=((yK+1)//3**w)%mp  # y_K+1 = 3^w*eta exactly as residues: (yK+1) divisible by 3^w mod 3^{oK+V}
        assert (yK+1)%3**w==0 and ((yK+1)//3**w)%3!=0
        xi=(pow(2,w)*eta)%mp
        Sg=0.0
        for (u,ou,eu) in BAS:
            if ou<w+1: continue
            Gu=w*L1-B[K]-eu*L2
            z=(-u+pow(2,eu,mp)*xi)%mp
            Sg+=min(1.0,bound(pp,z,round(Gu*1e12)))
            if Sg>1: break
        S=min(1.0,(S0+Sk+Sg+tau)*UP)
        parts=[parts[0]+S0,parts[1]+Sk,parts[2]+Sg,parts[3]+S]
        tot+=S
    cov=tot/3**V
    return dict(r=r,K=K,V=V,oK=oK,w=w,BK=B[K],minB=min(B[1:]),S0=parts[0]/3**V,Sk=parts[1]/3**V,Sg=parts[2]/3**V,tau=tau,ghost=1-cov)

if __name__=='__main__':
    t=time.time()
    V=int(sys.argv[1]); M=int(sys.argv[2]); cls=(open(sys.argv[3][1:]).read() if sys.argv[3].startswith('@') else sys.argv[3]).strip().split(',')
    BAS=basin(M)
    print('basin odd u<=%d reaching -1: %d'%(M,len(BAS)))
    for rc in cls:
        r,K=map(int,rc.split('/'))
        for cyc in (-1,-5,-17): assert (cyc-r)%2**K!=0
        g=ghost(r,K,V,BAS,M)
        print('%d mod 2^%d V=%d: o_K=%d w=%d B_K=%.4f minB=%.4f S0=%.4f S<=K=%.4f S>K=%.4f tau=%.1e  ghost >= %.6f'%(g['r'],g['K'],V,g['oK'],g['w'],g['BK'],g['minB'],g['S0'],g['Sk'],g['Sg'],g['tau'],math.floor(g['ghost']*1e6)/1e6),flush=True)
    print('time %.1f s'%(time.time()-t))
