import itertools

L = 20
A = 8
MOD8 = 3**8   # 6561
MOD9 = 3**9   # 19683
MOD6 = 3**6   # 729
MOD5 = 3**5   # 243

pinned = [565, 1654, 2023, 4345, 4489, 6154]  # F mod 6561

inv2_20_mod6561 = pow(pow(2, 20, MOD8), -1, MOD8)

words = list(itertools.combinations(range(L), A))
print("total words:", len(words))

# raw U_w and F_w(0) mod 3^8 for every word, direct enumeration
pinned_words = {p: [] for p in pinned}
U_mod243 = {}
U_mod729 = {}
all_U243_count = {}
all_U729_count = {}

for w in words:
    U = sum(3**(A - h - 1) * (2 ** w[h]) for h in range(A))  # h=0-indexed -> exponent 8-h with h=1..8 means index0->8-1=7
    # careful: h runs 1..8, exponent 3^{8-h}; with 0-indexed loop variable hh=h-1 in 0..7, exponent = 3^{8-(hh+1)} = 3^{7-hh}
    pass

# redo correctly
def U_of(w):
    # w = (i_1,...,i_8) as a tuple, 0-indexed positions i_1<...<i_8
    s = 0
    for hh in range(A):
        h = hh + 1
        s += (3 ** (A - h)) * (2 ** w[hh])
    return s

Fmod8_counts = {}
for w in words:
    U = U_of(w)
    F8 = (U * inv2_20_mod6561) % MOD8
    u243 = U % MOD5
    u729 = U % MOD6
    all_U243_count[u243] = all_U243_count.get(u243, 0) + 1
    all_U729_count[u729] = all_U729_count.get(u729, 0) + 1
    if F8 in pinned_words:
        pinned_words[F8].append((w, U, u243, u729))

print()
print("Pinned class -> U mod243, U mod729 (direct enumeration, all matching words):")
for p in pinned:
    lst = pinned_words[p]
    print(p, "-> count:", len(lst), "entries:", [(x[2], x[3]) for x in lst])

# mod-243 restricted table: residues that are lifts of {1,19,73} mod 81
mod81_targets = {1, 19, 73}
print()
print("mod-243 table (restricted to residues lifting 1,19,73 mod 81), direct full enumeration:")
rows243 = []
total243 = 0
for v in sorted(all_U243_count.keys()):
    if v % 81 in mod81_targets:
        cnt = all_U243_count[v]
        rows243.append((v, cnt))
        total243 += cnt
for v, cnt in rows243:
    print(f"  v={v:4d}  words={cnt}")
print("  total words in these bins:", total243)

target243 = {1, 19, 73, 163}
sel = [(v, c) for v, c in rows243 if v in target243]
print("  target bins (1,19,73,163):", sel, "sum=", sum(c for _, c in sel))

# mod-729 restricted table: residues that are lifts of {1,19,73,163} mod 243
print()
print("mod-729 table (restricted to residues lifting 1,19,73,163 mod 243), direct full enumeration:")
rows729 = []
total729 = 0
for v in sorted(all_U729_count.keys()):
    if v % 243 in target243:
        cnt = all_U729_count[v]
        rows729.append((v, cnt))
        total729 += cnt
for v, cnt in rows729:
    print(f"  v={v:4d}  words={cnt}")
print("  total words in these bins:", total729)

target729 = {19, 73, 163, 262, 487}
sel2 = [(v, c) for v, c in rows729 if v in target729]
print("  target bins (19,73,163,262,487):", sel2, "sum=", sum(c for _, c in sel2))

print()
print("2^20 mod 243 =", pow(2, 20, MOD5), " inverse mod243 =", pow(pow(2,20,MOD5), -1, MOD5))
print("2^20 mod 729 =", pow(2, 20, MOD6))
print("2^20 mod 6561 =", pow(2, 20, MOD8))
