import time
exec(open('tqcensus_full.py').read().split('# All 47 pairs')[0])

table = {347:1325, 349:1188, 373:1121, 389:1402}

t0 = time.time()
for q, Lq_exp in table.items():
    r = census(q, 2, Lq_exp + 2)
    ok = (r['Lq'] == Lq_exp)
    print(f"q={q}: Lq={r['Lq']} (expected {Lq_exp}) {'OK' if ok else 'MISMATCH'}", flush=True)
print(f"elapsed {time.time()-t0:.1f}s")
