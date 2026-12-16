import time
from math import comb

def census(q, m, Lmax):
    M = q**(m+1)
    Mm = q**m
    need = 2 * q**(m-1) * (q-1)
    units_mask = bytearray(Mm)
    for t in range(Mm):
        if t % q != 0:
            units_mask[t] = 1
    levels = [set() for _ in range(m+1)]
    levels[0] = {0}
    L_q = None
    Lcnt = None
    history_sizeM = []
    for L in range(1, Lmax+1):
        a = pow(2, L-1, M)
        new_levels = [None]*(m+1)
        new_levels[0] = levels[0]
        for j in range(1, m+1):
            old_jm1 = levels[j-1]
            added = {(a + q*x) % M for x in old_jm1}
            new_levels[j] = levels[j] | added
        levels = new_levels
        sizeM = len(levels[m])
        history_sizeM.append(sizeM)
        if Lcnt is None and sizeM >= need:
            Lcnt = L
        if L_q is None:
            Sset = levels[m]
            counts = [0]*Mm
            for r in Sset:
                counts[r % Mm] += 1
            ok = all(counts[t] >= 2 for t in range(Mm) if units_mask[t])
            if ok:
                L_q = L
        if L_q is not None and Lcnt is not None:
            break
    Lcirc = m
    while comb(Lcirc, m) < need:
        Lcirc += 1
    return {
        'Lcirc': Lcirc, 'Lcnt': Lcnt, 'Lq': L_q, 'need': need,
        'sizeM_at_Lq': history_sizeM[L_q-1] if L_q else None,
        'sizeM_at_Lq_minus1': history_sizeM[L_q-2] if (L_q and L_q>=2) else None,
    }

# All 47 pairs of Table 1 (q, m, L_circ_expected, Lcnt_expected, Lq_expected)
table = [
(3,1,4,4,4),(3,2,6,6,7),(3,3,8,8,10),(3,4,9,10,12),(3,5,11,11,14),
(3,6,13,13,17),(3,7,14,15,19),(3,8,16,17,21),(3,9,18,19,23),(3,10,19,21,25),
(5,1,8,8,8),(5,2,10,10,13),(5,3,12,13,18),(5,4,14,15,23),(5,5,17,18,25),
(5,6,19,20,30),(5,7,22,23,33),
(11,1,20,20,20),(11,2,22,22,35),(11,3,26,26,43),(11,4,30,31,56),
(13,1,24,24,24),(13,2,26,26,43),(13,3,30,31,52),(13,4,36,36,69),
(19,1,36,36,36),(19,2,38,39,58),(19,3,44,45,76),
(29,1,56,56,56),(29,2,58,58,111),(29,3,67,67,140),
(37,1,72,72,72),(37,2,74,74,143),
(53,1,104,104,104),(53,2,106,106,171),
(59,1,116,116,116),(59,2,118,118,228),
(61,1,120,120,120),(61,2,122,122,225),
(67,1,132,132,132),(67,2,134,134,247),
(83,1,164,164,164),(83,2,166,167,251),
(101,1,200,200,200),(101,2,202,203,311),
(107,1,212,212,212),(107,2,214,215,409),
]

assert len(table) == 47, len(table)

t0 = time.time()
n_ok = 0
n_fail = 0
fails = []
for q,m,Lc_exp,Lcnt_exp,Lq_exp in table:
    r = census(q, m, Lq_exp + 2)
    ok = (r['Lcirc']==Lc_exp and r['Lcnt']==Lcnt_exp and r['Lq']==Lq_exp)
    if ok:
        n_ok += 1
    else:
        n_fail += 1
        fails.append((q,m,r,(Lc_exp,Lcnt_exp,Lq_exp)))
    if time.time()-t0 > 280:
        print("TIME BUDGET hit, stopping early")
        break

print(f"Checked {n_ok+n_fail} of 47 pairs in {time.time()-t0:.1f}s: {n_ok} match, {n_fail} mismatch")
for f in fails:
    print("MISMATCH:", f)
