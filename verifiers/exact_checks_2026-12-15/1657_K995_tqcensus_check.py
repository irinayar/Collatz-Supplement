import time, sys
from math import comb

# Independent re-implementation (own code, not the source's; pure Python, no
# numpy available in this environment) of the TqCensus recursion
# S^(j)_L = S^(j)_{L-1} u (2^{L-1} + q S^(j-1)_{L-1}) mod q^{m+1},
# to check: (i) L_q(m) matches the stored value, (ii) L^circ, L^cnt and the
# col/eq columns of Table 1, (iii) the slack ratio at L_q(m)-1 (Table 2).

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
        'q': q, 'm': m, 'need': need, 'Lcirc': Lcirc, 'Lcnt': Lcnt, 'Lq': L_q,
        'sizeM_at_Lq': history_sizeM[L_q-1] if L_q else None,
        'sizeM_at_Lq_minus1': history_sizeM[L_q-2] if (L_q and L_q>=2) else None,
    }

# Representative sample spanning the table, matching rows we can check against
# Table 1 / Table 2 of the source, chosen to cover small/medium/large and to hit
# both requested columns (Lcnt and the L_q(m)-1 slack row).
targets = [
    (3,1,10), (3,2,10), (3,3,12), (3,4,14), (3,6,20), (3,10,28),
    (5,1,10), (5,2,15), (5,3,20), (5,7,36),
    (11,1,22), (11,4,58),
    (13,2,28), (13,4,38),
    (19,1,38), (19,2,42),
    (29,1,58), (29,2,60),
]

expected = {
    (3,1):  dict(Lcirc=4, Lcnt=4, Lq=4),
    (3,2):  dict(Lcirc=6, Lcnt=6, Lq=7),
    (3,3):  dict(Lcirc=8, Lcnt=8, Lq=10),
    (3,4):  dict(Lcirc=9, Lcnt=10, Lq=12),
    (3,6):  dict(Lcirc=13, Lcnt=13, Lq=17),
    (3,10): dict(Lcirc=19, Lcnt=21, Lq=25),
    (5,1):  dict(Lcirc=8, Lcnt=8, Lq=8),
    (5,2):  dict(Lcirc=10, Lcnt=10, Lq=13),
    (5,3):  dict(Lcirc=12, Lcnt=13, Lq=18),
    (5,7):  dict(Lcirc=22, Lcnt=23, Lq=33),
    (11,1): dict(Lcirc=20, Lcnt=20, Lq=20),
    (11,4): dict(Lcirc=30, Lcnt=31, Lq=56),
    (13,2): dict(Lcirc=26, Lcnt=26, Lq=43),
    (13,4): dict(Lcirc=36, Lcnt=36, Lq=69),
    (19,1): dict(Lcirc=36, Lcnt=36, Lq=36),
    (19,2): dict(Lcirc=38, Lcnt=39, Lq=58),
    (29,1): dict(Lcirc=56, Lcnt=56, Lq=56),
    (29,2): dict(Lcirc=58, Lcnt=58, Lq=111),
}

t0 = time.time()
results = []
for q, m, Lmax in targets:
    exp = expected[(q,m)]
    if exp['Lq'] > Lmax:
        Lmax = exp['Lq'] + 2
    r = census(q, m, Lmax)
    ok_Lcirc = (r['Lcirc'] == exp['Lcirc'])
    ok_Lcnt = (r['Lcnt'] == exp['Lcnt'])
    ok_Lq = (r['Lq'] == exp['Lq'])
    need = r['need']
    ratio = (r['sizeM_at_Lq_minus1'] / need) if r['sizeM_at_Lq_minus1'] is not None else None
    print(f"q={q:3d} m={m:2d}: Lcirc={r['Lcirc']:3d}(exp {exp['Lcirc']:3d},{ok_Lcirc}) "
          f"Lcnt={r['Lcnt']:3d}(exp {exp['Lcnt']:3d},{ok_Lcnt}) Lq={r['Lq']:3d}(exp {exp['Lq']:3d},{ok_Lq}) "
          f"|S_Lq|={r['sizeM_at_Lq']} |S_Lq-1|={r['sizeM_at_Lq_minus1']} need={need} ratio@Lq-1={ratio}")
    results.append((q,m,ok_Lcirc,ok_Lcnt,ok_Lq, r['sizeM_at_Lq_minus1'] is not None and r['sizeM_at_Lq_minus1']>=need))
    if time.time() - t0 > 280:
        print("TIME BUDGET, stopping early")
        break

print(f"\nelapsed {time.time()-t0:.1f}s")
all_ok = all(a and b and c for (_,_,a,b,c,_) in results)
all_neg_ok = all(d for (*_, d) in results if True)
print("All Lcirc/Lcnt/Lq matches:", all_ok)
print("All negative-theorem (|S_{Lq-1}|>=need) checks (where m>=2... includes m=1 trivially true):", all_neg_ok)
