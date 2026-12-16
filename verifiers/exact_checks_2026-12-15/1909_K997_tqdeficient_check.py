import time, sys

# Independent re-implementation (own code, not the source's) to check TqDeficient's
# nesting theorem, its corollaries, the m=1 closed form, and the two computational
# blocks (singleton count at L_q(m)-1, and the m=2 staircase).

def full_profile(q, m, Lmax):
    M = q**(m+1)
    Mm = q**m
    levels = [set() for _ in range(m+1)]
    levels[0] = {0}
    phi = [None]*Mm  # phi[t] = first L at which unit class t is covered
    units = [t for t in range(Mm) if t % q != 0]
    D_sizes = []  # |D_L| for L=1..
    D_sets = []   # D_L as a set of t's, for nesting checks (only keep last few to save memory if needed)
    L_q = None
    for L in range(1, Lmax+1):
        a = pow(2, L-1, M)
        new_levels = [None]*(m+1)
        new_levels[0] = levels[0]
        for j in range(1, m+1):
            old_jm1 = levels[j-1]
            added = {(a + q*x) % M for x in old_jm1}
            new_levels[j] = levels[j] | added
        levels = new_levels
        Sset = levels[m]
        counts = [0]*Mm
        for r in Sset:
            counts[r % Mm] += 1
        D_L = set()
        newly_covered = []
        for t in units:
            if counts[t] < 2:
                D_L.add(t)
            else:
                if phi[t] is None:
                    phi[t] = L
        D_sizes.append(len(D_L))
        D_sets.append(D_L)
        if len(D_L) == 0 and L_q is None:
            L_q = L
            break
    return {
        'q': q, 'm': m, 'Mm': Mm, 'units': units, 'phi': phi,
        'D_sizes': D_sizes, 'D_sets': D_sets, 'L_q': L_q,
    }

def ind2(t, q):
    # index of t base 2 mod q (2 is primitive root mod q since admissible)
    v = 1
    for i in range(q-1):
        if v == t % q:
            return i
        v = (v*2) % q
    raise ValueError("not found")

table_Lq = {
(3,1):4,(3,2):7,(3,3):10,(3,4):12,(3,5):14,(3,6):17,(3,7):19,(3,8):21,(3,9):23,(3,10):25,
(5,1):8,(5,2):13,(5,3):18,(5,4):23,(5,5):25,(5,6):30,(5,7):33,
(11,1):20,(11,2):35,(11,3):43,(11,4):56,
(13,1):24,(13,2):43,(13,3):52,(13,4):69,
(19,1):36,(19,2):58,(19,3):76,
(29,1):56,(29,2):111,(29,3):140,
(37,1):72,(37,2):143,
(53,1):104,(53,2):171,
(59,1):116,(59,2):228,
(61,1):120,(61,2):225,
(67,1):132,(67,2):247,
(83,1):164,(83,2):251,
(101,1):200,(101,2):311,
(107,1):212,(107,2):409,
}

assert len(table_Lq) == 47

t0 = time.time()

# Selected sample spanning small/medium/large, including the m=2 rows (staircase)
# and a few m=1 rows (closed form) and several near the "singleton" exceptions.
sample = [(3,1),(3,2),(3,4),(3,5),(3,6),(3,8),(5,1),(5,2),(5,5),(11,1),(11,2),(11,4),
          (13,2),(19,1),(19,2),(29,2),(37,2),(53,2),(59,2),(61,2),(67,2),(83,2),(101,2),(107,2)]

nest_ok = 0
nest_fail = 0
mono_ok = 0
mono_fail = 0
double_ok = 0
double_fail = 0
m1_ok = 0
m1_fail = 0
single_results = {}
stair_results = {}

for (q,m) in sample:
    Lq_exp = table_Lq[(q,m)]
    r = full_profile(q, m, Lq_exp+2)
    assert r['L_q'] == Lq_exp, (q,m,r['L_q'],Lq_exp)
    Dsets = r['D_sets']  # D_sets[0] = D_1, D_sets[i] = D_{i+1}
    Mm = r['Mm']
    # nesting: D_{L+1} subseteq 2*D_L  (mod Mm)
    for i in range(len(Dsets)-1):
        D_L = Dsets[i]
        D_Lp1 = Dsets[i+1]
        twoD_L = {(2*t) % Mm for t in D_L}
        if D_Lp1 <= twoD_L:
            nest_ok += 1
        else:
            nest_fail += 1
            print("NEST FAIL", q, m, "L=", i+2)
    # monotone sizes
    sizes = r['D_sizes']
    if all(sizes[i+1] <= sizes[i] for i in range(len(sizes)-1)):
        mono_ok += 1
    else:
        mono_fail += 1
        print("MONO FAIL", q, m)
    # doubling when singleton
    for i in range(len(Dsets)-1):
        if len(Dsets[i]) == 1 and len(Dsets[i+1]) == 1:
            tL = list(Dsets[i+1])[0]
            tLm1 = list(Dsets[i])[0]
            if tL == (2*tLm1) % Mm:
                double_ok += 1
            else:
                double_fail += 1
                print("DOUBLE FAIL", q, m, i)
    # m=1 closed form
    if m == 1:
        phi = r['phi']
        units = r['units']
        ok = True
        for t in units:
            expected = ind2(t, q) + q
            if phi[t-0] != expected:  # phi indexed by t directly since Mm=q here, units list uses actual t values but phi array indexed 0..Mm-1
                ok = False
                print("M1 FAIL", q, t, phi[t], expected)
        if ok:
            m1_ok += 1
        else:
            m1_fail += 1
    # singleton at Lq-1
    if r['D_sizes'][-2] is not None and len(r['D_sizes']) >= 2:
        pass
    size_at_Lqm1 = len(Dsets[-2]) if len(Dsets) >= 2 else None
    single_results[(q,m)] = size_at_Lqm1
    # m=2 staircase
    if m == 2:
        phi = r['phi']
        J = Lq_exp - q
        g = [phi[pow(2,j,q*q)] - j for j in range(0, J+1)]
        vals = set(g)
        # find transition
        trans = [j for j in range(len(g)-1) if g[j] != g[j+1]]
        stair_results[q] = (vals, trans, g[0], g[-1])

print(f"nesting checks: {nest_ok} ok, {nest_fail} fail")
print(f"monotone checks: {mono_ok} ok, {mono_fail} fail")
print(f"doubling checks: {double_ok} ok, {double_fail} fail")
print(f"m=1 closed-form pairs: {m1_ok} ok, {m1_fail} fail")
print(f"singleton sizes at L_q(m)-1: {single_results}")
print(f"m=2 staircases: {stair_results}")
print(f"elapsed {time.time()-t0:.1f}s")
