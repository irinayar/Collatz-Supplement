import time
from collections import defaultdict
import math

# Independent check (own code, direct brute-force T-simulation, not the source's
# carry_bound.py) of CarryBound's claims.

def build_SL(L):
    S = set()
    for n in range(1 << L):
        v = n; A = 0
        for _ in range(L):
            if v & 1:
                v = (3*v+1) >> 1; A += 1
            else:
                v = v >> 1
        S.add((v, A))
    return S

t0 = time.time()
Ls = [10, 13, 15, 18, 20, 22]
SLs = {}
for L in Ls:
    SLs[L] = build_SL(L)
    print(f"L={L}: |S_L|={len(SLs[L])}, elapsed {time.time()-t0:.1f}s")

# (1) size bound 0<=gamma<=3^A-1, check violations and equality-attainment
print("\n(1) size bound 0<=gamma<=3^A-1:")
for L in Ls:
    viol = 0
    max_by_A = defaultdict(int)
    min_by_A = defaultdict(lambda: 10**18)
    for (g, A) in SLs[L]:
        if not (0 <= g <= 3**A - 1):
            viol += 1
        max_by_A[A] = max(max_by_A[A], g)
        min_by_A[A] = min(min_by_A[A], g)
    equality_all = all(max_by_A[A] == 3**A - 1 for A in max_by_A)
    print(f"  L={L}: violations={viol}, equality at every A: {equality_all}, min always 0: {all(v==0 for v in min_by_A.values())}")

# range/3^A ratio
print("\n  range(gamma at fixed A)/3^A, rising towards 1:")
for L in [13,15,18,20,22]:
    ratios = []
    max_by_A = defaultdict(int); min_by_A = defaultdict(lambda:10**18)
    for (g,A) in SLs[L]:
        max_by_A[A]=max(max_by_A[A],g); min_by_A[A]=min(min_by_A[A],g)
    for A in max_by_A:
        if A>0:
            ratios.append((max_by_A[A]-min_by_A[A]+1)/3**A)
    print(f"  L={L}: max ratio over A = {max(ratios):.6f}")

# (2) cross-bit collisions: two states same A differing by exactly 3^A
print("\n(2) cross-bit collisions (same A, difference exactly 3^A):")
for L in Ls:
    by_A = defaultdict(set)
    for (g,A) in SLs[L]:
        by_A[A].add(g)
    crossbit = 0
    for A, gs in by_A.items():
        for g in gs:
            if (g + 3**A) in gs:
                crossbit += 1
    print(f"  L={L}: cross-bit pairs = {crossbit}")

# (3) divisibility: A>=1 => 3 does not divide gamma
print("\n(3) A>=1 => 3 nmid gamma:")
for L in Ls:
    bad = sum(1 for (g,A) in SLs[L] if A>=1 and g%3==0)
    print(f"  L={L}: violations={bad}")

# (4) completeness at small A: set equality {g<3^A : 3 nmid g}
print("\n(4) completeness thresholds theta(A) for A=1..7 (own search within built L range):")
target_theta = {1:2,2:6,3:9,4:11,5:14,6:16,7:18}
maxL = max(Ls)
# build incrementally up to maxL once, tracking per-A achieved sets as L grows
S_by_L = {}
Sset = set(); A0=0
# simpler: just use already-built SLs at increasing L, check at each L whether equality holds
for A, exp_theta in target_theta.items():
    full = {g for g in range(3**A) if g % 3 != 0}
    found_theta = None
    for L in sorted(Ls):
        if L < exp_theta:
            continue
        achieved = {g for (g,AA) in SLs[L] if AA==A}
        if achieved == full:
            found_theta = L
            break
    print(f"  A={A}: expected theta={exp_theta}, full set size={len(full)}, "
          f"equality holds at L={exp_theta} (checked against nearest L in {sorted(Ls)}): ", end="")
    # direct check: build exactly at L=exp_theta if not already built
    if exp_theta not in SLs:
        SLs[exp_theta] = build_SL(exp_theta)
    achieved_exact = {g for (g,AA) in SLs[exp_theta] if AA==A}
    print(achieved_exact == full)

# (6) the crossing alpha*, H(alpha*) = alpha* log2(3), via own bisection
print("\n(6) crossing alpha* via own bisection (independent root-finder):")
def H(a):
    if a<=0 or a>=1: return 0.0
    return -a*math.log2(a) - (1-a)*math.log2(1-a)
def f(a):
    return H(a) - a*math.log2(3)
lo, hi = 0.5, 0.9
for _ in range(300):
    mid = (lo+hi)/2
    if f(lo)*f(mid) <= 0:
        hi = mid
    else:
        lo = mid
alpha_star = (lo+hi)/2
Hstar = H(alpha_star)
print(f"  alpha* = {alpha_star:.10f}")
print(f"  H(alpha*) = {Hstar:.10f}")
print(f"  alpha*log2(3) = {alpha_star*math.log2(3):.10f}")
print(f"  2^H(alpha*) = {2**Hstar:.10f}")
print(f"  3^alpha* = {3**alpha_star:.10f}")

print(f"\ntotal elapsed {time.time()-t0:.1f}s")
