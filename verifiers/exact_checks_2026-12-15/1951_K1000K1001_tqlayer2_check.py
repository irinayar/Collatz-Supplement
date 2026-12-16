import time
exec(open('tqcensus_full.py').read().split('# All 47 pairs')[0])

table = {
131:476, 139:423, 149:499, 163:622, 173:660, 179:612, 181:691, 197:655, 211:701,
227:728, 269:987, 293:1058, 317:1043, 347:1325, 349:1188, 373:1121, 379:1510, 389:1402,
}

t0 = time.time()
mismatches = []
for q, Lq_exp in table.items():
    r = census(q, 2, Lq_exp + 2)
    ok = (r['Lq'] == Lq_exp)
    print(f"q={q}: Lq={r['Lq']} (expected {Lq_exp}) {'OK' if ok else 'MISMATCH'}")
    if not ok:
        mismatches.append(q)
    if time.time() - t0 > 280:
        print("time budget, stopping early")
        break
print(f"\nTotal mismatches: {len(mismatches)} of {len(table)} checked")
print(f"elapsed {time.time()-t0:.1f}s")
