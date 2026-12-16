import itertools, time
t0=time.time()
m=10; K=25  # j*_10
Qm=3**m; Qm1=3**(m+1)
pop={}
for s in itertools.combinations(range(K),m):
    U=sum(3**(m-h)*2**p for h,p in enumerate(s,1))
    r=U%Qm1; base=r%Qm
    pop.setdefault(base,set()).add(r)
units=[y for y in range(Qm) if y%3]
single=[y for y in units if len(pop.get(y,()))==1]
zero=[y for y in units if len(pop.get(y,()))==0]
print('m=10 K=25: units=%d reached=%d single-lift=%d zero-lift=%d  time=%.1fs'%(len(units),sum(1 for y in units if pop.get(y)),len(single),len(zero),time.time()-t0))
if single:
    pop2={}
    for s in itertools.combinations(range(K+1),m):
        U=sum(3**(m-h)*2**p for h,p in enumerate(s,1))
        r=U%Qm1; base=r%Qm
        pop2.setdefault(base,set()).add(r)
    s1=sum(1 for y in units if len(pop2.get(y,()))==1)
    print('  at K=26: single-lift remaining =',s1,'  L(10)=',26 if s1==0 else '>26')
else:
    print('  L(10)=25=j*_10 (no singly-lifted classes at the covering depth)')
