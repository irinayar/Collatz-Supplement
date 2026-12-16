import itertools

L = 20
A = 8

def U_of(w):
    s = 0
    for hh in range(A):
        h = hh + 1
        s += (3 ** (A - h)) * (2 ** w[hh])
    return s

words = list(itertools.combinations(range(L), A))
print("total words:", len(words))

Us = [U_of(w) for w in words]

pinned = [565, 1654, 2023, 4345, 4489, 6154]
inv2_20_mod6561 = pow(pow(2, 20, 6561), -1, 6561)
pinned_words_count = {p: 0 for p in pinned}
for U in Us:
    F8 = (U * inv2_20_mod6561) % 6561
    if F8 in pinned_words_count:
        pinned_words_count[F8] += 1
print("pinned class word counts (direct):", pinned_words_count, "sum=", sum(pinned_words_count.values()))

def bincount(mod):
    c = {}
    for U in Us:
        v = U % mod
        c[v] = c.get(v, 0) + 1
    return c

# stage mod 9
c9 = bincount(9)
print()
print("mod-9 bins:", sorted(c9.items()))
print("sum:", sum(c9.values()))

# the six classes are all ==7 mod9 -> need mapping via inverse of 2^20 mod 9 for F->U
inv2_20_mod9 = pow(pow(2,20,9), -1, 9)
print("2^20 mod9=", pow(2,20,9), "inv=", inv2_20_mod9)
target9 = (7 * pow(2,20,9)) % 9
print("pinned F=...7 mod9 -> U mod9 target:", target9, " count:", c9.get(target9,0))

# stage mod 27: restrict to words with U mod9 == target9
sub27 = [U for U in Us if U % 9 == target9]
c27 = bincount27 = {}
for U in sub27:
    v = U % 27
    c27[v] = c27.get(v,0)+1
print()
print("mod-27 bins (restricted to the mod-9 target residue), total", len(sub27), ":", sorted(c27.items()))

# stage mod 81: restrict further - need to know which mod27 residues are "targets" (lift of target9)
targets27 = sorted(c27.keys())
print("mod27 residues present:", targets27, "each count:", [c27[v] for v in targets27])

# the pinned classes' U mod 27:
inv2_20_mod27 = pow(pow(2,20,27), -1, 27)
pinned_u27 = sorted(set((p * pow(2,20,27)) % 27 for p in pinned)) if False else None
# direct: compute each pinned class's U mod27 from full enumeration match
pinned_u_mod = {p: {} for p in pinned}
for w, U in zip(words, Us):
    F8 = (U * inv2_20_mod6561) % 6561
    if F8 in pinned_words_count:
        pinned_u_mod[F8].setdefault('mod9', set()).add(U%9)
        pinned_u_mod[F8].setdefault('mod27', set()).add(U%27)
        pinned_u_mod[F8].setdefault('mod81', set()).add(U%81)
        pinned_u_mod[F8].setdefault('mod243', set()).add(U%243)
        pinned_u_mod[F8].setdefault('mod729', set()).add(U%729)

print()
for p in pinned:
    print(p, pinned_u_mod[p])

# mod 81 restricted to residues that are lifts of the pinned mod27 residues actually occurring
pinned_mod27_set = set()
for p in pinned:
    pinned_mod27_set |= pinned_u_mod[p]['mod27']
print("pinned mod27 residues:", pinned_mod27_set)

sub81 = [U for U in Us if (U % 27) in pinned_mod27_set]
c81 = {}
for U in sub81:
    v = U % 81
    c81[v] = c81.get(v,0)+1
print()
print("mod-81 bins restricted to pinned-lifting mod27 residues, total", len(sub81), ":", sorted(c81.items()))

pinned_mod81_set = set()
for p in pinned:
    pinned_mod81_set |= pinned_u_mod[p]['mod81']
print("pinned mod81 residues:", pinned_mod81_set, "counts:", {v:c81.get(v) for v in pinned_mod81_set}, "sum:", sum(c81.get(v,0) for v in pinned_mod81_set))
