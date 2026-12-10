from fractions import Fraction as F
from itertools import product
M=2075*2**60; b0=72057431978
rho=1+F(1,10**17); lam=F(23,20)
L=9600; Q=64; R=3*2**20
Supper=F(721577528,10**9)*L; Slower=F(721577527,10**9)*L

def cells(w):
    p=[3**i for i in range(w)]; d=[v.bit_length()-1 for v in p]; f=[F(2**d[i],p[i]) for i in range(w)]
    order=sorted(range(1,w),key=lambda i:f[i]); prev=F(1); out=[]
    for i in order+[0]:
        c=1/(2*f[i]) if i else F(1,2)
        ratios=[F(2**d[k],p[k]) for k in range(w)]
        lo=[c*r for r in ratios]; hi=[prev*r for r in ratios]
        assert all(F(1,2)<=a<=b<=1 for a,b in zip(lo,hi))
        intervals=[(max(F(1),1/(rho*b)),min(2*rho*lam,rho*lam/a)) for a,b in zip(lo,hi)]
        out.append((d[:],lo,intervals)); prev=c
        if i:d[i]+=1
    return out

def hist(w,q,K,X):
    T=K//(q//4); assert K<(w-1)*q//4
    cs=cells(w); A={}; B={}
    for edge in (False,True):
        out=B if edge else A
        for t,(d,f,iv) in enumerate(cs[:-1] if edge else cs):
            wt=[[int(q*v*(1-F(1,2**g))) for g in range(T+2)] for v in f]
            pre=[row[1] for row in wt]; cut=-1
            if edge:
                e,h,jv=cs[t+1]; diff=[j for j in range(w) if d[j]!=e[j]]
                assert len(diff)==1 and e[diff[0]]==d[diff[0]]+1
                cut=diff[0]
                ww=[[int(q*v*(1-F(1,2**g))) for g in range(T+2)] for v in h]
                pre=[max(a[1],b[1]) for a,b in zip(wt,ww)]
                wt=[[max(wt[j][g],ww[j][g+(j==cut)]) for g in range(T+1)] for j in range(w)]
            pref=[0]
            for n in pre:pref.append(pref[-1]+n)
            for i in range(w-1):
                if pref[i]>=K:break
                if i==cut:continue
                a,b=iv[i]
                if edge:a,b=max(a,jv[i][0]),min(b,jv[i][1])
                if a>b:continue
                dp=[{} for _ in range(T+1)];dp[0][pref[i]]=1
                for j in range(i+1,w):
                    step=d[j]-d[j-1];new=[{} for _ in range(T+1)]
                    for g,row in enumerate(dp):
                        for k in range(min(g+step-1,T)+1):
                            v=wt[j][k];nr=new[k]
                            for c,n in row.items():
                                if c+v<K:nr[c+v]=nr.get(c+v,0)+n
                    dp=new
                for g,row in enumerate(dp):
                    if not row:continue
                    s=d[-1]-d[i]-g
                    assert s>=w-1-i
                    val=R*(b-a)*X/2**(s+1)
                    mul=val//1 if edge else -((-val)//1)
                    C,V=out.setdefault((i,s),([0]*K,[0]*K))
                    for c,n in row.items():C[c]+=n;V[c]+=mul*n
    return A,B

def caps(w,q,K,X):
    A,B=hist(w,q,K,X)
    out={mode:[0]*(K+1) for mode in ('length','mod3','joint')}
    for key,(C,V) in A.items():
        D,U=B.get(key,([0]*K,[0]*K)); c=v=0
        for k in range(1,K+1):
            c+=C[k-1]-D[k-1];v+=V[k-1]-U[k-1]
            assert c>=0 and v>=0
            length=(c*R+v)//R
            mod3=(4*c*R+2*v)//(3*R)
            out['length'][k]+=length;out['mod3'][k]+=mod3;out['joint'][k]+=min(length,mod3)
    assert set(B)<=set(A)
    return out

def scan(w,X,Kmax):
    C=caps(w,Q,Kmax,X)
    for mode,H in C.items():
        best=None; a=0
        for K in range(1,Kmax+1):
            a+=H[K]
            U=F((L-w+1)*K,w*Q)
            if Slower*(1-1/lam)<U:continue
            cap=rho*(Supper/L-U/L+(F(a,w*Q)+L)/b0)
            if best is None or cap<best[0]:best=cap,K,a,H[K]
        c,K,a,n=best
        print(w,str(F(X,M)),mode,'K',K,'A',a,'N',n,'cap',c*10**9//1,c*10**9//1+1,flush=True)
        if mode=='joint': result=best
    return result

def phase_certificate():
    P=[3**k for k in range(L)]; a=[v.bit_length()-1 for v in P]
    assert 1/(1-F(L,3*M))<rho
    for k in range(1,L):
        assert 2**(a[k]+1)*rho.denominator>P[k]*rho.numerator
        assert P[k]*rho.denominator>2**a[k]*rho.numerator
    u=L-1; D=2**(a[u]+1)*P[u]
    ws=[(D//2**(a[-k]+1))*P[-k] if k<0 else (D//P[k])*2**a[k] for k in range(-u,u+1)]
    sm=sum(ws[:L]); mx=sm
    for k in range(1,L):
        sm+=ws[k+L-1]-ws[k-1];mx=max(mx,sm)
    assert Slower*D<=mx<=Supper*D
    print('PASS phase envelope and all',2*(L-1),'signed gaps',flush=True)

def logs(d):
    t=F(1,d);lo=2*sum((t**(2*i+1)/(2*i+1) for i in range(120)),F(0))
    return lo,lo+2*t**241/(241*(1-t*t))

def other_checks():
    l2,u2=logs(3);l3,u3=logs(2)
    A,B,E,D=103768467013,65470613321,10439860591,6586818670
    assert E*B-A*D==1 and 2*A+E==217976794617
    for m,n,x,c in [(2000,2179,M,F(633915,1000000)),(1,1,F(11547,10000)*M,F(633761,1000000)),(1,1,F(5*M,4),F(633915,1000000))]:
        j,p=A*m+E*n,B*m+D*n
        assert j*l2-p*u3>c*p/(3*x)
    # Actual starting odd state w is not a multiple of 3, from source identity.
    assert 18708%3==0 and 2**22%3==1
    vals=[]
    for h in range(5):
        d=F(1,2)*(1-F(1,2**(h+1)))
        r=F(290,64)/d; ceil=-((-r)//1)
        vals.append(48+1-ceil)
    assert vals==[30,36,38,39,39]
    assert F(10-1,2)+F(1,2**11)<F(290,64)<F(11-1,2)+F(1,2**12)
    print('PASS cone n/m<2179/2000; x>=11547M/10000 gives n<m; nested reservations',vals,'post-anchor deficit<=10',flush=True)

def small():
    w,q,K,x=7,16,15,1000;T=K//(q//4); rows=[set() for _ in range(K)]; rows_all=[set() for _ in range(K)]
    for d,f,iv in cells(w):
        wt=[[int(q*v*(1-F(1,2**g))) for g in range(T+1)] for v in f]
        for i in range(w-1):
            for tail in product(range(T+1),repeat=w-1-i):
                g=(0,)+tail
                a=tuple(d[j+1]-d[j]+g[j-i]-g[j-i+1] for j in range(i,w-1))
                if min(a)<1:continue
                c=sum(wt[j][1] for j in range(i))+sum(wt[j][g[j-i]] for j in range(i,w))
                if c>=K:continue
                C,s=0,0
                for e in a:C,s=3*C+2**s,s+e
                m=2**(s+1);res=pow(3**len(a),-1,m)*(2**s-C)%m
                lo,hi=(v*x for v in iv[i]); low=-((-lo)//1);high=hi//1
                for v in range(low+(res-low)%m,high+1,m):
                    u=v
                    for e in a:
                        N=3*u+1; assert N%2**e==0 and N//2**e%2==1
                        u=N//2**e
                    rows_all[c].add((i,a,v))
                    if v%3:rows[c].add((i,a,v))
    C=caps(w,q,K,x)
    for k in range(1,K+1):
        n=len(set.union(*rows[:k]))
        for H in C.values():assert n<=H[k]
        assert len(set.union(*rows_all[:k]))<=C['length'][k]
    print('PASS small seven-position full-word residue union, all three caps',flush=True)

if __name__=='__main__':
    phase_certificate(); small()
    for X, expected, target in [(2*M+2,(290,1389096194136,64812550088),F(633915,1000000)),(F(5*M,4),(290,1355030721330,63078514342),F(633761,1000000))]:
        cap,k,a,n=scan(48,X,320)
        assert (k,a,n)==expected and cap<target
    other_checks()
