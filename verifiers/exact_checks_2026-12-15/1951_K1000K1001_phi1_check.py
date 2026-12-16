import time

def lifts_count(q, L, t_mod_qm, m=2):
    """Build S_L for modulus q^(m+1) up to length L (small L, e.g. 2q-1), return
    number of distinct lifts of t_mod_qm (mod q^m) present in S_L (mod q^(m+1))."""
    M = q**(m+1)
    levels = [set() for _ in range(m+1)]
    levels[0] = {0}
    for Lp in range(1, L+1):
        a = pow(2, Lp-1, M)
        new_levels = [None]*(m+1)
        new_levels[0] = levels[0]
        for j in range(1, m+1):
            old_jm1 = levels[j-1]
            added = {(a + q*x) % M for x in old_jm1}
            new_levels[j] = levels[j] | added
        levels = new_levels
    Mm = q**m
    count = sum(1 for r in levels[m] if r % Mm == t_mod_qm)
    return count

primes18 = [131,139,149,163,173,179,181,197,211,227,269,293,317,347,349,373,379,389]
t0 = time.time()
results = {}
for q in primes18:
    c_before = lifts_count(q, 2*(q-1), 1, m=2)   # L = 2(q-1), should be < 2 (not covered)
    c_at = lifts_count(q, 2*q-1, 1, m=2)          # L = 2q-1, should be >= 2 (covered)
    results[q] = (c_before, c_at)
    print(f"q={q}: lifts at L=2(q-1)={c_before} (expect <2), lifts at L=2q-1={c_at} (expect >=2)")
    if time.time() - t0 > 250:
        print("time budget, stopping early")
        break
print(f"elapsed {time.time()-t0:.1f}s")
