import itertools

L = 20
A = 8
MOD8 = 3**8
MOD7 = 3**7  # 2187
MOD6 = 3**6  # 729

pinned = [565, 1654, 2023, 4345, 4489, 6154]  # F mod 6561

inv2_20_mod6561 = pow(pow(2, 20, MOD8), -1, MOD8)

def U_of(w):
    s = 0
    for hh in range(A):
        h = hh + 1
        s += (3 ** (A - h)) * (2 ** w[hh])
    return s

words = list(itertools.combinations(range(L), A))
print("total words:", len(words))

all_U2187_count = {}
pinned_u_mod = {p: {} for p in pinned}

for w in words:
    U = U_of(w)
    F8 = (U * inv2_20_mod6561) % MOD8
    u2187 = U % MOD7
    all_U2187_count[u2187] = all_U2187_count.get(u2187, 0) + 1
    if F8 in pinned_u_mod:
        pinned_u_mod[F8].setdefault('mod2187', set()).add(u2187)

print()
print("2^20 mod 2187 =", pow(2,20,MOD7))
for p in pinned:
    print(p, pinned_u_mod[p])

target729 = {19, 73, 163, 262, 487}
pinned_mod2187 = set()
for p in pinned:
    pinned_mod2187 |= pinned_u_mod[p]['mod2187']
print("pinned U mod 2187 residues:", sorted(pinned_mod2187))

print()
print("mod-2187 table (restricted to residues lifting the mod-729 targets), direct full enumeration:")
rows = []
total = 0
for v in sorted(all_U2187_count.keys()):
    if v % MOD6 in target729:
        cnt = all_U2187_count[v]
        rows.append((v, cnt))
        total += cnt
for v, cnt in rows:
    marker = "  <-- pinned" if v in pinned_mod2187 else ""
    print(f"  v={v:5d}  words={cnt}{marker}")
print("  total words in these bins:", total)

sel = [(v, c) for v, c in rows if v in pinned_mod2187]
print("  target bins:", sel, "sum=", sum(c for _, c in sel))
