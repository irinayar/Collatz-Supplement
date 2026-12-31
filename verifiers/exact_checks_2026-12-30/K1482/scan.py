# Own full-period scan: witnesses a in 1..P_j with E_j(a) >= Bj (Claude, 2026-12-30).
import sys, time, json
from ej import feasible
j=int(sys.argv[1]); Bj=int(sys.argv[2]); Q=int(sys.argv[3]) if len(sys.argv)>3 else 30
P=2*3**(j-1); t=time.time(); wit=[]; over=[]
for a in range(1,P+1):
    low=True
    for q in range(min(a,Q)+1):
        r=q+j; m=3**r; z=(2*(pow(2,a-q,m)*pow(3,q,m)-1))%m
        if feasible(z,r,Bj-2,{}): low=False; break
    if low:
        exact=any(feasible((2*(pow(2,a-q,3**(q+j))*pow(3,q,3**(q+j))-1))%3**(q+j),q+j,Bj-1,{}) for q in range(min(a,Q)+1))
        (wit if exact else over).append(a)
print(json.dumps(dict(j=j,B=Bj,P=P,Q=Q,witnesses=len(wit),exceed=len(over),first=wit[:5],secs=round(time.time()-t,1))))
open('wit_j%d.json'%j,'w').write(json.dumps(dict(j=j,B=Bj,witnesses=wit,exceed=over)))
