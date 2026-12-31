# My own Python program, written separately rather than ported.
# Cut equation 42*3^J-1 = 2^R + sum_{r<J} 3^(J-r) 2^(d_r): greedy deletion of the lowest
# bit.  X_r = A_r*3^(J+1-r)-1, B_r = lowest set bit of X_r, A_{r+1} = 3A_r-B_r (exact,
# small), X_{r+1} = X_r - B_r*3^(J-r) tracked mod 2^K.  Reject when A_{r+1} <= 0.
import sys, json, time
from multiprocessing import Pool
K=640; M=1<<K; MASK=M-1; INV3=pow(3,-1,M)
def chunk(args):
    lo,hi=args
    P=pow(3,lo+1,M)          # 3^(J+1) mod M
    hist={}; finals=[]; steps=0; longest=0
    for J in range(lo,hi+1):
        T=P*INV3&MASK        # 3^(J-r) for r=0
        X=(14*P-1)&MASK; A=14; r=0; ok=True
        while r<J:
            if X==0:
                assert 3*A<=M,('precision',J)
                ok=False; r+=1; break       # B >= 2^K >= 3A: reject
            B=X&-X
            A=3*A-B; X=(X-B*T)&MASK; T=T*INV3&MASK; r+=1
            if A<=0: ok=False; break
        steps+=r; longest=max(longest,r); hist[r]=hist.get(r,0)+(0 if ok else 1)
        if ok:
            assert X==(3*A-1)&MASK,('consistency',J)
            finals.append((J,3*A-1))
        P=P*3&MASK
    return steps,longest,hist,finals
if __name__=='__main__':
    N=int(sys.argv[1]); W=int(sys.argv[2]); t0=time.time()
    cuts=[1+(N*i)//W for i in range(W)]+[N+1]
    parts=[(cuts[i],cuts[i+1]-1) for i in range(W)]
    with Pool(W) as pool: res=pool.map(chunk,parts)
    steps=sum(x[0] for x in res); longest=max(x[1] for x in res)
    hist={}
    for x in res:
        for k,v in x[2].items(): hist[k]=hist.get(k,0)+v
    finals=[f for x in res for f in x[3]]
    live=[(J,v.bit_length()-1) for J,v in finals if v>0 and v&(v-1)==0 and (v.bit_length()-1)%2==1]
    out={'N':N,'steps':steps,'longest':longest,'rejected':sum(hist.values()),
         'finals':[(J,str(v)) for J,v in finals],'live':live,'hist':sorted(hist.items()),'sec':round(time.time()-t0,1)}
    json.dump(out,open('scan135_%d.json'%N,'w'))
    print({k:out[k] for k in ['N','steps','longest','rejected','finals','live','sec']})
