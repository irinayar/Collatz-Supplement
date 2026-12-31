# Own check of Codex Phase 137 (written separately; source JS read, not run).
import math, json, time
import numpy as np
t0=time.time()
alpha=math.log(2,3); h=-alpha*math.log2(alpha)-(1-alpha)*math.log2(1-alpha)
NS=[3,6,10,13,14,18,20,22,24]
SRC={3:(2,2,0),6:(16,15,1),10:(202,158,44),13:(1182,925,257),14:(2137,1702,435),18:(22152,17946,4206),20:(72765,59425,13340),22:(238665,194909,43756),24:(788113,648344,139769)}
# Method A: generate all words bit by bit from W_0=42 (no residues), v_t=2^t W_t integer,
# eps=0: v->v ; eps=1: v->3(v-2^t); keep only v_t>2^t (W_t>1). Count words of length n by W_n.
def treecount(n):
    # only the two prefixes forced at bits 0..2 (checked below): reading order 100 and 110 -> v_3 = 123, 363
    level=np.array([123,363],dtype=np.int64)
    for t in range(3,n):
        d=1<<t
        a=level; b=3*(level-d)
        level=np.concatenate([a,b]); level=level[level>(d<<1)]  # W_{t+1}>1 <=> v_{t+1}>2^{t+1}
    d=1<<n
    return level.size, int((level>3*d).sum()), int(((level>d)&(level<=3*d)).sum())
# NB: method A counts all binary words with W_t>1 throughout; method B counts positions J.
# Method B: positions J in one full period 0<=J<2^{n-2}; bits forced by 3^{-J}=42-sum eps_t 2^t 3^{-K_t} mod 2^n.
def scancount(n,bins=0):
    mod=1<<n; P=1<<(n-2); inv3=pow(3,-1,mod)
    r=np.empty(P,dtype=np.int64); x=1
    for J in range(P): r[J]=x; x=x*inv3%mod
    X=(42-r)%mod; v=np.full(P,42,dtype=np.int64); alive=np.ones(P,bool)
    for t in range(n):
        d=1<<t; e=((X>>t)&1).astype(bool)
        X=np.where(e,(3*(X-d))%mod,X); v=np.where(e,3*(v-d),v)
        alive&=v>(d<<1)
    assert (X==0).all()
    d=1<<n; big=alive&(v>3*d); low=alive&(v<=3*d)
    out=(int(alive.sum()),int(big.sum()),int(low.sum()))
    if bins:
        bc=big.reshape(bins,-1).sum(axis=1); return out,(int(bc.min()),int(bc.max()),float(bc.mean()))
    return out,None
res={'rows':[]}
for n in NS:
    A=treecount(n); B,bs=scancount(n,2048 if n==24 else 0)
    assert A==B==SRC[n],(n,A,B,SRC[n])
    res['rows'].append([n,*A,round(A[1]*(n+1)**1.5/2**(n*h),4)])
    if bs: res['bins24']=bs
    print(n,A,'ratio',res['rows'][-1][-1],round(time.time()-t0,1),flush=True)
# first three bits: W_3 values
res['W3']=[]
# residues 3^{-J} mod 8 take only values 1,3 ; bits of 42-r mod 8 for r=1 (101 binary: 41 -> bits 1,0,0) and r=3 (39 -> 1,1,1?)
for r in (1,3):
    X=(42-r)%8; v=42; word=[]
    for t in range(3):
        e=(X>>t)&1; word.append(e)
        if e: X=3*(X-(1<<t))%8; v=3*(v-(1<<t))
    res['W3'].append((r,''.join(map(str,word)),f'{v}/8'))
print('W3',res['W3'])
assert sorted(x[2] for x in res['W3'])==['123/8','363/8']
# threshold inequality: exhaustive check that W_t<3 at bit t forces failure before R when t<=(1-alpha)R-alpha (tree, R<=26)
viol=0
for R in range(4,27):
    level=np.array([42],dtype=np.int64); seen_low=np.zeros(1,np.int64)-1
    for t in range(R):
        d=1<<t
        first=np.where((seen_low<0)&(level<3*d),t,seen_low)
        a=level; b=3*(level-d)
        level=np.concatenate([a,b]); seen_low=np.concatenate([first,first])
        keep=level>(d<<1); level=level[keep]; seen_low=seen_low[keep]
        if level.size>3_000_000: break
    else:
        bad=(seen_low>=0)&(seen_low<=(1-alpha)*R-alpha)
        viol+=int(bad.sum()); res.setdefault('threshold_R',[]).append(R)
res['threshold_violations']=viol; print('threshold violations',viol)
res['h']=h; res['seconds']=round(time.time()-t0,1)
json.dump(res,open('check137_output.json','w'),indent=1); print('ALL OK',res['seconds'],res.get('bins24'))
