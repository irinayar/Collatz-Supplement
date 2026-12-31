# My own O(sqrt q) test of Theorem Rqcond / Corollary halfproved for every admissible q < QMAX.
# Discrete logs base 2 by my own baby-step giant-step.  Closed forms validated against the bare
# definition for q<3000 (and q<20000) by rq_check.py.
import sys, json, math, time
from multiprocessing import Pool
QMAX=int(sys.argv[1]); NP=int(sys.argv[2]) if len(sys.argv)>2 else 4
def sieve_spf(n):
    spf=list(range(n+1))
    for p in range(2,int(n**.5)+1):
        if spf[p]==p:
            for m in range(p*p,n+1,p):
                if spf[m]==m: spf[m]=p
    return spf
def work(q):
    N=q-1; q2,q3,q4=q*q,q**3,q**4
    m=math.isqrt(N)+1
    baby={}; x=1
    for j in range(m):
        baby.setdefault(x,j); x=x*2%q
    gi=pow(pow(2,m,q),-1,q)
    def dlog(y):
        z=y
        for k in range(m+1):
            if z in baby: return (k*m+baby[z])%N
            z=z*gi%q
        raise ValueError
    T=pow(2,N,q3); assert (T-1)%q==0
    W2=((T-1)//q)%q2; w=W2%q
    assert w!=0
    i=dlog(w); assert pow(2,i,q)==w
    r=dict(q=q,i=i,half=(2*i>=N))
    if 2*i>=N: return r
    if i==0: r['izero']=True
    beta=((W2-pow(2,i,q2))%q2)//q
    g=(beta+2*w*w)%q
    r['g0']=(g==0)
    if g==0: return r
    iota=dlog(g); assert pow(2,iota,q)==g
    D0=(q2*(pow(2,iota,q4)-pow(2,2*i,q4))+q*pow(2,i+N,q4)+pow(2,2*N,q4)-pow(2,3*N,q4))%q4
    assert D0%q3==0
    d0=D0//q3; d1=(d0-g*w)%q
    wrapped=(iota>=2*i+1)
    r.update(d0z=(d0==0), wrapped=wrapped, d1z=(d1==0))
    return r
if __name__=='__main__':
    t0=time.time()
    spf=sieve_spf(QMAX)
    adm=[]
    for q in range(5,QMAX):
        if spf[q]!=q: continue
        fs={q}; n=q-1
        while n>1:
            p=spf[n]; fs.add(p)
            while n%p==0: n//=p
        nn=q*(q-1)
        if all(pow(2,nn//p,q*q)!=1 for p in fs): adm.append(q)
    with Pool(NP) as pool: res=pool.map(work,adm,chunksize=200)
    rngs=[(5,20000),(20000,200000),(200000,10**6),(10**6,4*10**6)]
    table=[]
    for lo,hi in rngs:
        R=[x for x in res if lo<=x['q']<hi]
        half=sum(x['half'] for x in R)
        fail=[x['q'] for x in R if not x['half'] and not x.get('izero') and (x.get('g0') or x.get('d0z') or (x.get('wrapped') and x.get('d1z')))]
        table.append(dict(range=[lo,hi],admissible=len(R),half=half,low=len(R)-half,
            wrapped=sum(1 for x in R if x.get('wrapped')),izero=[x['q'] for x in R if x.get('izero')],failures=fail))
    out=dict(qmax=QMAX,admissible=len(adm),table=table,time=round(time.time()-t0,1))
    print(json.dumps(out,indent=1))
    json.dump(out,open(f'big_check_{QMAX}.json','w'),indent=1)
