# Targeted search at the boundary H=D and H=D+1 (L=H+2, H+3), using check134's functions
import sys, importlib.util, time
from collections import Counter
sys.argv=[sys.argv[0],'1','4']   # make the imported module's own search trivial
spec=importlib.util.spec_from_file_location('c134','check134.py'); c=importlib.util.module_from_spec(spec)
import io, contextlib
with contextlib.redirect_stdout(io.StringIO()): spec.loader.exec_module(c)
t0=time.time(); MM=int(sys.argv_saved) if False else 3000000
out=Counter(); ex={}; bad=[]
for m in range(7,MM,9):
    k,H,a,x=c.aux(1+2*m)
    if k!='enter': continue
    for L in (H+1,H+2,H+3):
        if L<4: continue
        r=c.full(m,L)
        if r is None: continue
        key=r if isinstance(r,str) else r[0]
        if key=='ok':
            dd=r[1]['d']; out[('ok',L-2-H,x,dd)]+=1; ex.setdefault(('ok',L-2-H,x,dd),r[1])
        else:
            out[(key if isinstance(key,str) else key,L-2-H,x)]+=1
print('outcomes keyed by (kind, D-H, x[, d]):')
for k,v in sorted(out.items(),key=str): print('  ',k,v)
print('first examples:')
for k,v in ex.items(): print('  ',k,v)
print('violations',len(c.viol),c.viol[:5])
print('%.1f s'%(time.time()-t0))
