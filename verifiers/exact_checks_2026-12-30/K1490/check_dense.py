# Own check of ChatGPT DenseCycles (written separately; source programs not run).
import math, json, time, sys
from fractions import Fraction
from itertools import combinations
t0=time.time()
def e(t): r=math.isqrt(t); return 1 if t>0 and r*r==t else 0
def vp(x,p):
    if x==0: return 10**9
    if p==2: return (x & -x).bit_length()-1
    v=0; pw=[p]
    while x%pw[-1]==0: pw.append(pw[-1]*pw[-1])
    for k in range(len(pw)-2,-1,-1):
        if x%pw[k]==0: x//=pw[k]; v+=1<<k
    while x%p==0: x//=p; v+=1
    return v
def pdet_val(M,p,P):
    # valuation of det of matrix with entries known mod p^P (p-adic elimination, min-valuation pivot)
    mod=p**P; A=[[x%mod for x in row] for row in M]; n=len(A); tot=0; prec=P
    for k in range(n):
        best=None
        for i in range(k,n):
            for j in range(k,n):
                v=vp(A[i][j],p)
                if best is None or v<best[0]: best=(v,i,j)
        v,i,j=best
        if v>=prec: return None
        assert v<prec  # precision exhausted
        A[k],A[i]=A[i],A[k]
        for row in A: row[k],row[j]=row[j],row[k]
        tot+=v; piv=A[k][k]; u=piv//p**v; inv=pow(u,-1,mod)
        for i2 in range(k+1,n):
            a=A[i2][k]
            if a%mod==0: continue
            f=(a//p**v)*inv%mod
            A[i2]=[(A[i2][c]-f*A[k][c])%mod for c in range(n)]
        prec-=v
    return tot
# ternary side: d_0 = 0 mod 3^P (3^8328 | d_0), forward recurrence
def dvals3(N,P):
    mod=3**P; d=[0]; 
    for t in range(1,N+1):
        h=94+6*t+e(t); d.append(pow(3,h,mod)*pow(pow(2,h+1,mod),-1,mod)*(1+d[-1])%mod)
    return d
# binary side: backward from an arbitrary odd tail value
def dvals2(N,P,tail=1):
    mod=2**P; d=[0]*(N+1); d[N]=tail
    for t in range(N-1,-1,-1):
        Pt=3-e(t+1); d[t]=(-1+pow(2,101+6*t,mod)*pow(pow(3,101+6*t,mod),-1,mod)*Pt*d[t+1])%mod
    return d
def base2(m): return (m-1)*(6*(m-1)+101)
def base3(m): return m*(6*m+94)
res={}
# Theorem 4: direct determinant det(d_{1+i+j}) for all m<=MMAX
MMAX=int(sys.argv[1]) if len(sys.argv)>1 else 28
assert base3(MMAX)+400<=8328
P3=base3(MMAX)+400; P2=base2(MMAX)+400; N=2*MMAX+3
d3=dvals3(N,P3); d2=dvals2(N,P2); d2b=dvals2(N,P2,tail=12345677)
rows=[]
for m in range(1,MMAX+1):
    M3=[[d3[1+i+j] for j in range(m)] for i in range(m)]
    M2=[[d2[1+i+j] for j in range(m)] for i in range(m)]
    M2b=[[d2b[1+i+j] for j in range(m)] for i in range(m)]
    v3=pdet_val(M3,3,P3); v2=pdet_val(M2,2,P2); v2b=pdet_val(M2b,2,P2)
    assert v2==v2b, (m,v2,v2b)
    rows.append((m,v2-base2(m),v3-base3(m),v2,v3))
res['direct']=rows
print('direct m<=%d done %.1fs'%(MMAX,time.time()-t0))
print([r for r in rows if r[0] in (1,2,3,7,8,28,MMAX)])
assert all(0<=r[1]<=13 for r in rows)
assert all((0<=r[2]<=6) or r[0] in (7,28) for r in rows)
# Proposition 5 exceptions: kernel of B=(Q_{1+i+j}), c0 = last principal cofactor
def Q(t): return 2+e(t)
def kernel_info(m):
    B=[[Fraction(Q(1+i+j)) for j in range(m)] for i in range(m)]
    # rank / kernel by Gauss-Jordan
    A=[row[:] for row in B]; piv=[]; r=0
    for c in range(m):
        k=next((i for i in range(r,m) if A[i][c]!=0),None)
        if k is None: continue
        A[r],A[k]=A[k],A[r]; pv=A[r][c]; A[r]=[x/pv for x in A[r]]
        for i in range(m):
            if i!=r and A[i][c]!=0:
                f=A[i][c]; A[i]=[A[i][x]-f*A[r][x] for x in range(m)]
        piv.append(c); r+=1
    free=[c for c in range(m) if c not in piv]
    if len(free)!=1: return dict(nullity=len(free))
    f0=free[0]; u=[Fraction(0)]*m; u[f0]=Fraction(1)
    for i,c in enumerate(piv): u[c]=-A[i][f0]
    u=[x/u[m-1] for x in u]
    # c0 = det of B without last row and column
    C=[[int(B[i][j]) for j in range(m-1)] for i in range(m-1)]
    c0=int(round(float(Fraction(det_frac(C)))))
    return dict(nullity=1,u=[str(x) for x in u],support=[i for i in range(m) if u[i]!=0],c0=c0)
def det_frac(M):
    A=[[Fraction(x) for x in row] for row in M]; n=len(A); D=Fraction(1)
    for k in range(n):
        p=next((i for i in range(k,n) if A[i][k]!=0),None)
        if p is None: return Fraction(0)
        if p!=k: A[k],A[p]=A[p],A[k]; D=-D
        D*=A[k][k]
        for i in range(k+1,n):
            f=A[i][k]/A[k][k]; A[i]=[A[i][c]-f*A[k][c] for c in range(n)]
    return D
k7=kernel_info(7); k28=kernel_info(28)
print('m=7',k7['support'],k7['c0'],k7['u']); print('m=28',k28['u'][:5],k28['c0'])
res['kernel7']=k7; res['kernel28']=dict(first5=k28['u'][:5],c0=k28['c0'],nullity=k28['nullity'])
# Lemma 2 table: V,W, pairs, distinct rows, rectangles with four distinct pair rows
def table(m,z=1):
    L=math.isqrt(m-2); C=L*L; ss=list(range(-(-3*L//4),L+1)); V=[s*s for s in ss[0::2]]; W=[s*s for s in ss[1::2]]
    rowof={(v,w):v+w-C-1-z for v in V for w in W}
    for (v,w),i in rowof.items(): assert 0<=i<m and 0<=C-v<m and 0<=C-w<m
    distinct=len(set(rowof.values()))
    rect=0
    for v1,v2 in combinations(V,2):
        for w1,w2 in combinations(W,2):
            rs={rowof[(v1,w1)],rowof[(v1,w2)],rowof[(v2,w1)],rowof[(v2,w2)]}
            if len(rs)==4: rect+=1
    return (m,len(V),len(W),len(V)*len(W),distinct,rect)
tab=[table(m) for m in (256,512,1024,1536,4096,65536)]
print(tab); res['lemma2_table']=tab
assert tab==[(256,2,2,4,4,1),(512,3,3,9,9,9),(1024,4,4,16,16,36),(1536,5,5,25,25,100),(4096,8,8,64,64,784),(65536,32,32,1024,1009,246001)], tab
# Lemma 2 rank claim on a random instance (X nonzero), m=1536 z=1, exact rank over Q
import random
random.seed(1)
def lemma2_rank(m,z):
    L=math.isqrt(m-2); C=L*L; ss=list(range(-(-3*L//4),L+1)); V=[s*s for s in ss[0::2]]; W=[s*s for s in ss[1::2]]
    X={s:Fraction(random.randint(1,10**6)) for s in V+W}; cols=V+W; R={}
    for v in V:
        for w in W:
            i=v+w-C-1-z; r=R.setdefault(i,{c:Fraction(0) for c in cols})
            r[v]+=X[w]; r[w]+=X[v]   # entries at (i,C-v) has time w-z, value X_w; at (i,C-w) value X_v
    M=[[R[i][c] for c in cols] for i in sorted(R)]
    # rank
    A=[row[:] for row in M]; rk=0
    for c in range(len(cols)):
        k=next((i for i in range(rk,len(A)) if A[i][c]!=0),None)
        if k is None: continue
        A[rk],A[k]=A[k],A[rk]
        for i in range(len(A)):
            if i!=rk and A[i][c]!=0:
                f=A[i][c]/A[rk][c]; A[i]=[A[i][x]-f*A[rk][x] for x in range(len(cols))]
        rk+=1
    return len(V)+len(W),rk
res['lemma2_rank']=[(m,)+lemma2_rank(m,1) for m in (512,1536,4096)]
print(res['lemma2_rank'])
for m,n,rk in res['lemma2_rank']: assert rk==n-1
res['seconds']=round(time.time()-t0,1)
json.dump(res,open('check_dense_output.json','w'),indent=1)
print('ALL OK %.1fs'%(time.time()-t0))
