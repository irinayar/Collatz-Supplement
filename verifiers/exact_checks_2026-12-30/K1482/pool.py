# Own analysis of the non-j=17 part of the j=19 shortcut pool (Claude, 2026-12-30).
import json, time
from collections import Counter
from ej import feasible
def Ej(a, j, Q=30, cap=30):
    best=None
    for q in range(min(a,Q)+1):
        r=q+j; z=(2*(pow(2,a-q,3**r)*pow(3,q,3**r)-1))%3**r
        for b in range(cap):
            if best is not None and b+1>=best: break
            if feasible(z,r,b,{}): best=b+1; break
    return best
P=lambda j: 2*3**(j-1)
claimed={11:33,12:46,13:33,14:26,15:19,16:5}
W={}
res=[]
def rec(name, ok, info=''):
    res.append(ok); print(('PASS ' if ok else 'FAIL ')+name+(' | '+info if info else ''))
for j in range(11,17):
    d=json.load(open('wit_j%d.json'%j)); W[j]=set(d['witnesses'])
    rec('j=%d: |W_j|=%d (source %d), no a in 1..P_j above B_j=%d'%(j,len(W[j]),claimed[j],d['B']), len(W[j])==claimed[j] and not d['exceed'])
rec('W_16 is contained in W_17 (source: all five B_16 witnesses are B_17 witnesses)', all(Ej(a,17)==20 for a in W[16]))
U=set().union(*W.values())|{86110168}
t=time.time()
in17={x for x in U if x<=P(17) and Ej(x,17)==20}
rest=sorted(U-in17)
print('INFO |U|=%d, in W_17 (E_17=20, a<=P_17): %d, not in W_17: %d (%.1fs)'%(len(U),len(in17),len(rest),time.time()-t))
rec('|U minus W_17| = 6137-6002 = 135', len(rest)==135, str(len(rest)))
rec('16726 and 173116 lie in W_17', 16726 in in17 and 173116 in in17)
t=time.time()
e19={x:Ej(x+P(18),19) for x in sorted(U)}
dist_rest=Counter(e19[x] for x in rest); dist_in=Counter(e19[x] for x in in17)
top_rest=[x for x in rest if e19[x]==22]
print('INFO E_19 after shift by P_18: not in W_17: %s; in W_17 (of U): %s (%.1fs)'%(dict(sorted(dist_rest.items())),dict(sorted(dist_in.items())),time.time()-t))
rec('max E_19 over shifted U is 22 (no value 23 or more)', max(e19.values())==22)
rec('among shifted values outside W_17 exactly one has E_19=22, the B_18 witness 86110168', top_rest==[86110168], str(top_rest))
rec('min E_19 over shifted U >= 19 (source minimum 19)', min(e19.values())>=19, str(min(e19.values())))
json.dump(dict(rest=rest,in17=sorted(in17),e19={str(k):v for k,v in e19.items()}),open('pool_result.json','w'))
print('summary: %d PASS %d FAIL'%(sum(res),len(res)-sum(res)))
