# My own check of TqThirdLayerShape r19 (29 Dec section), from the bare definition only:
# a word for the unit class t mod q^3 is R = q^2 2^{s1} + q 2^{s2} + 2^{s3}, 0<=s1<s2<s3, R = t (mod q^3);
# its top exponent a = (s3 - ind_q t)/(q-1); a_cov(t) = least a such that the words with a'<=a
# give >= 2 distinct residues mod q^4.  No formula of the source is used to build R_q or count words.
import sys, json, collections, time
def isprime(n):
    if n<2: return False
    d=2
    while d*d<=n:
        if n%d==0: return False
        d+=1
    return True
def pf(n):
    f=set(); d=2
    while d*d<=n:
        while n%d==0: f.add(d); n//=d
        d+=1
    if n>1: f.add(n)
    return f
def admissible(q):
    if q<5 or not isprime(q): return False
    n=q*(q-1); return all(pow(2,n//p,q*q)!=1 for p in pf(n))
QMAX=int(sys.argv[1]) if len(sys.argv)>1 else 3000
out=dict(primes=0,classes=0,regime=collections.Counter(),fails=[],acovmax=0,pattern=collections.Counter(),
         u21_checked=0,delta_checked=0,excluded=[])
t0=time.time()
for q in range(5,QMAX):
    if not admissible(q): continue
    out['primes']+=1
    N=q-1; q2,q3,q4=q*q,q**3,q**4
    ind={}; x=1
    for j in range(N): ind[x]=j; x=2*x%q
    P=[pow(2,s,q4) for s in range(5*N+2)]
    w=((pow(2,N,q2)-1)//q)%q; i=ind[w]
    W2=((pow(2,N,q3)-1)//q)%q2              # W mod q^2
    A=W2
    beta=((W2-pow(2,i,q2))%q2)//q
    g=(beta+2*w*w)%q
    iota=ind[g] if g else None
    def words(t,s3):
        # all words with this s3: returns dict s2 -> list of residues mod q^4 (s1 ascending)
        res={}
        v=((t-P[s3])%q2)//q
        if (t-P[s3])%q: return res
        if v==0: return res
        r=ind[v]
        s2=r
        while s2<s3:
            x=(t-P[s3]-q*P[s2])%q3
            assert x%q2==0
            u=x//q2
            L=[]
            if u:
                s1=ind[u]
                while s1<s2:
                    L.append((q2*P[s1]+q*P[s2]+P[s3])%q4); s1+=N
            res[s2]=(L,u)
            s2+=N
        return res
    for l in range(N):
        # R_q from the definition: a0=4 means no word at s3=l+4N (v_4=0); fix c by that, then d by "no word at
        # s2=r3+2N, s3=l+3N" (u=0 there).  Both conditions are affine in c resp. d with slope 1.
        c=(-(((P[l]-P[l+4*N])%q2)//q))%q
        t=(P[l]+q*c)%q3
        assert ((t-P[l+4*N])%q2)//q==0
        v3=((t-P[l+3*N])%q2)//q; r3=ind[v3]
        x=(t-P[l+3*N]-q*P[r3+2*N])%q3; d=(-(x//q2))%q
        t=(t+q2*d)%q3
        W3=words(t,l+3*N); assert W3[r3+2*N][1]==0
        # regime and predictions
        if l>=N-i: reg='A'
        elif l>=N-2*i: reg='B'
        else: reg='C'
        out['regime'][reg]+=1; out['classes']+=1
        nb={(s2-r3)//N: len(set(W3[s2][0])) for s2 in W3}
        ok=True
        if reg=='A': ok=nb.get(3,0)>=3
        elif reg=='B': ok=nb.get(1,0)==2
        else:
            ok = nb.get(1,0)==1 and nb.get(0,0)==(1 if l==N-1-2*i else 0) and all(nb.get(b,0)==0 for b in nb if b>=2)
        if not ok: out['fails'].append(('thmRq',q,l,reg,nb))
        # a_cov over a<=3 from the definition
        seen={}; acov=None
        for a in range(4):
            Wa=words(t,l+a*N)
            for s2 in Wa:
                for R in Wa[s2][0]:
                    if R not in seen: seen[R]=a
            if len(seen)>=2: acov=a; break
        if acov is None: out['fails'].append(('acov>3',q,l)); acov=9
        out['acovmax']=max(out['acovmax'],acov)
        if reg=='C':
            out['pattern'][(acov,tuple(sorted(set(seen.values()))))]+=1
            if i==0 and l==N-1: out['excluded'].append((q,l)); continue
            # Lemma u21: u at step (2,1) equals 2^l g
            W2w=words(t,l+2*N)
            v2=((t-P[l+2*N])%q2)//q; r2=ind[v2]
            if not (r2==i+l+1 and (r2+N) in W2w and W2w[r2+N][1]==(P[l]*g)%q): out['fails'].append(('u21',q,l))
            out['u21_checked']+=1
            if g:
                w21=W2w[r2+N][0][0]; w31=W3[r3+N][0][0]
                Dl=(w21-w31)%q4; assert Dl%q3==0
                eps=1 if iota+l>=N else 0
                D0=(q2*(pow(2,iota,q4)-pow(2,2*i,q4))+q*pow(2,i+N,q4)+pow(2,2*N,q4)-pow(2,3*N,q4))%q4
                assert D0%q3==0
                d0=D0//q3; d1=(d0-g*w)%q
                if (Dl//q3)%q != (P[l]*(d1 if eps else d0))%q: out['fails'].append(('delta',q,l))
                out['delta_checked']+=1
out['time']=round(time.time()-t0,1)
out['regime']=dict(out['regime']); out['pattern']={str(k):v for k,v in out['pattern'].items()}
print(json.dumps(out,indent=1,default=str))
json.dump(out,open(f'rq_check_{QMAX}.json','w'),indent=1,default=str)
