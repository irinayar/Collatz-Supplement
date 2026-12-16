import time, sys

# Independent re-implementation (own code, not Codex's) of the block-kernel
# recurrence of Mod81HighDifferenceExplanationWeight8, to check the period-81
# lemma: K_s^[8](x+81) = K_s^[8](x) for s=1..4, all x mod 3^8=6561.
#
# K_s^[p](x) = # of s-subsets {b_1<...<b_s} of {0,...,Q-1} with
#   sum_{h=1}^s 3^{s-h} 2^{b_h} == x  (mod 3^p)
# built by the site recurrence: adding site q (value 2^q) either leaves an
# s-subset of {0..q-1} alone, or extends an (s-1)-subset of {0..q-1} by
# appending b_s=q as the NEW LARGEST element, contributing 3^0 * 2^q to the
# s-term sum and multiplying the old (s-1)-term sum by 3 (since the existing
# terms' exponents of 3 all increase by one once a new largest element joins).

t0 = time.time()
Q = 4374
D = 8
M = [3**p for p in range(D+1)]

# K[s][p] is a list of length M[p], for s=0..4, p=s..8
K = [[None]*(D+1) for _ in range(5)]
for p in range(D+1):
    K[0][p] = [0]*M[p]
    K[0][p][0] = 1
for s in range(1, 5):
    for p in range(s, D+1):
        K[s][p] = [0]*M[p]

power = 1  # 2^q mod M[D], will reduce per p inside loop
for q in range(Q):
    # update K[s][p] for s=4..2 (descending so we don't reuse the just-updated s-1 row... wait
    # we need K[s-1][p-1] at value BEFORE this site's update, so update s descending, since
    # K[s][p] depends on K[s-1][p-1], and we haven't touched K[s-1][*] yet this iteration if we go s=4,3,2,1 last)
    for s in range(min(4, q+1), 1, -1):
        for p in range(s, D+1):
            prev = K[s-1][p-1]
            out = K[s][p]
            mod = M[p]
            x = power % mod
            for y in range(len(prev)):
                v = prev[y]
                if v:
                    out[x] += v
                x += 3
                if x >= mod:
                    x -= mod
    # s=1 case: adding site q as a singleton subset, value 2^q mod M[p]
    for p in range(1, D+1):
        K[1][p][power % M[p]] += 1
    power = (2*power) % M[D]
    if time.time() - t0 > 280:
        print("TIME BUDGET exceeded at q=", q, file=sys.stderr)
        sys.exit(1)

print(f"recurrence built in {time.time()-t0:.1f}s")

# mass checks: sum K[s][p] == C(Q,s)
from math import comb
mass_ok = 0
for s in range(1, 5):
    for p in range(s, D+1):
        total = sum(K[s][p])
        if total != comb(Q, s):
            print("MASS FAIL", s, p, total, comb(Q,s))
        else:
            mass_ok += 1
print("mass checks ok:", mass_ok, "of", 4*(D+1-1))  # s=1..4, p=s..8 -> count below

# projection checks: reducing K[s][p] mod M[p-1] gives K[s][p-1]
proj_ok = 0
proj_total = 0
for s in range(1, 5):
    for p in range(s+1, D+1):
        proj_total += 1
        low = [0]*M[p-1]
        for x in range(M[p]):
            low[x % M[p-1]] += K[s][p][x]
        if low == K[s][p-1]:
            proj_ok += 1
        else:
            print("PROJECTION FAIL", s, p)
print("projection checks ok:", proj_ok, "of", proj_total)

# period-81 checks
period_ok = 0
period_total = 0
fails = 0
for s in range(1, 5):
    for p in range(4, D+1):
        arr = K[s][p]
        mp = M[p]
        for x in range(mp - 81):
            period_total += 1
            if arr[x] == arr[x+81]:
                period_ok += 1
            else:
                fails += 1
                if fails <= 5:
                    print("PERIOD FAIL", s, p, x, arr[x], arr[x+81])
print(f"period-81 checks: {period_ok} ok of {period_total} (expected 37584), fails={fails}")
print(f"total elapsed {time.time()-t0:.1f}s")
