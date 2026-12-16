import time
exec(open('tqdeficient_check.py').read().split('table_Lq = {')[0]) if False else None

def full_profile(q, m, Lmax):
    M = q**(m+1); Mm = q**m
    levels = [set() for _ in range(m+1)]
    levels[0] = {0}
    phi = [None]*Mm
    units = [t for t in range(Mm) if t % q != 0]
    D_sizes = []; D_sets = []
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
        for t in units:
            if counts[t] < 2:
                D_L.add(t)
            elif phi[t] is None:
                phi[t] = L
        D_sizes.append(len(D_L)); D_sets.append(D_L)
        if len(D_L) == 0 and L_q is None:
            L_q = L
            break
    return {'q': q, 'm': m, 'Mm': Mm, 'phi': phi, 'D_sizes': D_sizes, 'D_sets': D_sets, 'L_q': L_q}

table_Lq = {(3,1):4,(3,2):7,(3,4):12,(3,5):14,(3,6):17,(5,1):8,(5,2):13,(5,5):25,
            (11,2):35,(13,2):43,(19,2):58,(29,2):111}
t0 = time.time()
total_checks = 0; total_violations = 0; plateau_examples = []
for (q, m), Lq_exp in table_Lq.items():
    r = full_profile(q, m, Lq_exp+2)
    assert r['L_q'] == Lq_exp
    U = q**(m-1)*(q-1)
    sizes = r['D_sizes']
    for i in range(len(sizes)-1):
        sL = sizes[i]; sLp1 = sizes[i+1]
        total_checks += 1
        if 0 < sL < U:
            if not (sLp1 < sL):
                total_violations += 1
                print('VIOLATION', q, m, 'L=', i+1, sL, sLp1)
        elif sL == U and sLp1 == U:
            plateau_examples.append((q, m, i+1, sL))
print('total checks', total_checks, 'violations', total_violations)
print('plateau examples (D_L = everything for consecutive L), first 5:', plateau_examples[:5], 'total', len(plateau_examples))
print(f'elapsed {time.time()-t0:.2f}s')
