import time
from collections import Counter

def build_SL(L):
    S = set(); E = set()
    for n in range(1 << L):
        v = n; A = 0
        for _ in range(L):
            if v & 1:
                v = (3*v+1) >> 1; A += 1
            else:
                v = v >> 1
        S.add((v, A)); E.add(v)
    return S, E

def children(g, A, b):
    w = (g + b) % 2
    if w == 0:
        num = g + (3**A) * b
        return (num // 2, A)
    else:
        num = 3*g + (3**(A+1)) * b + 1
        return (num // 2, A+1)

t0 = time.time()
S15, E15 = build_SL(15)
S16, E16 = build_SL(16)
print("E15 subset E16 (direct, no doubling):", E15 <= E16)
multiset = Counter()
for (g, A) in S15:
    for b in (0, 1):
        multiset[children(g, A, b)] += 1
constructed = set(multiset.keys())
print("constructed children match brute-force S16:", constructed == S16)
print("max multiplicity:", max(multiset.values()))
pairs = sum(1 for v in multiset.values() if v == 2)
triples = sum(1 for v in multiset.values() if v >= 3)
print("|S15|=", len(S15), "|S16|=", len(S16), "2|S15|-|S16|=", 2*len(S15)-len(S16),
      "pairs(M_L)=", pairs, "triples=", triples)
print("elapsed", time.time()-t0)
