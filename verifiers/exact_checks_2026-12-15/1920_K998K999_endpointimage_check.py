import time, sys
from collections import Counter, defaultdict

# Independent check (own code, direct brute-force simulation, not the source's
# endpoint_image.py / carry automaton) of EndpointImage's claims.
# T(n) = n/2 (n even), (3n+1)/2 (n odd); for n < 2^L, v = T^L(n), A = number of
# odd steps taken. Since gamma_L (the carry-recursion state) equals T^L(n) exactly
# when n < 2^L (floor(n/2^L)=0), S_L = {(v,A)} and E_L = {v} as defined by the source.

def build_SL(L):
    S = set()
    E = set()
    fiber = defaultdict(set)  # v -> set of distinct A values achieving it
    for n in range(1 << L):
        v = n
        A = 0
        for _ in range(L):
            if v & 1:
                v = (3*v+1) >> 1
                A += 1
            else:
                v = v >> 1
        S.add((v, A))
        E.add(v)
        fiber[v].add(A)
    return S, E, fiber

t0 = time.time()
Ls = [10, 13, 15, 18, 20]
results = {}
for L in Ls:
    S, E, fiber = build_SL(L)
    results[L] = (S, E, fiber)
    print(f"L={L}: |E_L|={len(E)}, |S_L|={len(S)}, elapsed {time.time()-t0:.1f}s")
    if time.time() - t0 > 250:
        print("time budget approaching, stopping further L's")
        break

# (c) multiples-of-3 exclusion: check no v in E_L is a multiple of 3, for every L tested
print("\n(c) multiples-of-3 exclusion:")
for L in results:
    _, E, _ = results[L]
    bad = [v for v in E if v % 3 == 0 and v != 0]
    print(f"  L={L}: nonzero multiples of 3 in E_L: {len(bad)} (expect 0)", bad[:5] if bad else "")

# (a) exact recursion check |S_{L+1}| = 2|S_L| - M_L, and no triple-collision
print("\n(a) recursion check across consecutive L's computed:")
Ls_sorted = sorted(results.keys())
for i in range(len(Ls_sorted)-1):
    L = Ls_sorted[i]
    Lp1 = Ls_sorted[i+1]
    if Lp1 != L+1:
        continue
    S_L, _, _ = results[L]
    S_Lp1, _, _ = results[Lp1]
    M_L = 2*len(S_L) - len(S_Lp1)
    print(f"  L={L}->{L+1}: |S_L|={len(S_L)}, |S_{{L+1}}|={len(S_Lp1)}, M_L (implied)={M_L}, consistent={0<=M_L<=len(S_L)}")

# directly check: building the two "children" of each (g,A) in S_L by appending a new
# bit, using the verified carry-recursion transition, and confirming (i) each child set
# matches S_{L+1} exactly, (ii) no state has multiplicity > 2 among the 2|S_L| children.
def children(g, A, b, mod_free=True):
    # transition for appending bit b at position (current length), using the proved
    # recursion: w = (g+b) mod 2
    w = (g + b) % 2
    if w == 0:
        num = g + (3**A) * b
        assert num % 2 == 0
        return (num // 2, A)
    else:
        num = 3*g + (3**(A+1)) * b + 1
        assert num % 2 == 0
        return (num // 2, A+1)

print("\n(a-ii) direct child-construction check (own transition fn) vs brute force S_{L+1}:")
for i in range(len(Ls_sorted)-1):
    L = Ls_sorted[i]
    Lp1 = Ls_sorted[i+1]
    if Lp1 != L+1:
        continue
    S_L, _, _ = results[L]
    S_Lp1, _, _ = results[Lp1]
    multiset = Counter()
    for (g, A) in S_L:
        for b in (0, 1):
            multiset[children(g, A, b)] += 1
    max_mult = max(multiset.values())
    constructed = set(multiset.keys())
    match = (constructed == S_Lp1)
    M_L_direct = sum(1 for v in multiset.values() if v == 2)
    triples = sum(1 for v in multiset.values() if v >= 3)
    print(f"  L={L}->{L+1}: constructed set matches brute-force S_{{L+1}}: {match}, "
          f"max multiplicity={max_mult}, pairs(M_L)={M_L_direct}, triples={triples}, "
          f"|constructed|={len(constructed)} vs |S_L+1|={len(S_Lp1)}")

# (b) geometric law at L=20
print("\n(b) geometric law for #distinct A per endpoint, at L=20:")
if 20 in results:
    _, E20, fiber20 = results[20]
    counts = Counter(len(fiber20[v]) for v in E20)
    total = len(E20)
    for k in range(1, 7):
        share = counts.get(k, 0) / total
        pred = (2/3) * (1/3)**(k-1)
        print(f"  k={k}: observed share={share:.6f}, predicted (2/3)(1/3)^(k-1)={pred:.6f}, count={counts.get(k,0)}")
    S20 = results[20][0]
    print(f"  |S_20|/|E_20| = {len(S20)/len(E20):.6f} (predicted mean 1/(2/3)=1.5)")

print(f"\ntotal elapsed {time.time()-t0:.1f}s")
