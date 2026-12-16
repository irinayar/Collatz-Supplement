import itertools

L = 20
A = 8
MOD8 = 3**8   # 6561
MOD7 = 3**7   # 2187

pinned = [565, 1654, 2023, 4345, 4489, 6154]
inv2_20_mod6561 = pow(pow(2, 20, MOD8), -1, MOD8)

def U_of(w):
    s = 0
    for hh in range(A):
        h = hh + 1
        s += (3 ** (A - h)) * (2 ** w[hh])
    return s

# precompute d_c, r_c for each pinned class via the note's formula
pow2_20_mod6561 = pow(2, 20, MOD8)
pinned_info = {}
for c in pinned:
    Vc = (pow2_20_mod6561 * c) % MOD8   # note defines V_c = (5377*c) mod 6561; 5377=2^20 mod 6561
    rc = Vc % MOD7
    tc = Vc // MOD7
    pinned_info[c] = (Vc, rc, tc)
    print(c, "Vc=", Vc, "rc=", rc, "tc=", tc)

words = list(itertools.combinations(range(L), A))
print("total words:", len(words))

# direct full-enumeration ground truth: which words land in each pinned class (by actual F_w(0) mod 6561)
ground_truth_count = {c: 0 for c in pinned}
# symbolic-formula predicted count
formula_count = {c: 0 for c in pinned}

for w in words:
    a = w[0]
    j = w[1]
    S = sum((3 ** (A - h)) * (2 ** w[h-1]) for h in range(2, A+1))  # h=2..8, using 0-indexed w[h-1]
    r = S % MOD7
    floorS = S // MOD7
    U = S + MOD7 * (2 ** a)
    F8 = (U * inv2_20_mod6561) % MOD8
    if F8 in ground_truth_count:
        ground_truth_count[F8] += 1

    for c in pinned:
        Vc, rc, tc = pinned_info[c]
        if r != rc:
            continue
        dc = (tc - (floorS % 3)) % 3
        parity_ok = False
        if dc == 1 and a % 2 == 0:
            parity_ok = True
        elif dc == 2 and a % 2 == 1:
            parity_ok = True
        if parity_ok:
            formula_count[c] += 1

print()
print("ground truth counts (direct F_w(0) mod 6561):", ground_truth_count, "sum=", sum(ground_truth_count.values()))
print("formula-predicted counts:", formula_count, "sum=", sum(formula_count.values()))
print("match:", ground_truth_count == formula_count)
