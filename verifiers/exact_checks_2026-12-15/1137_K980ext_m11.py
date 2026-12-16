import itertools, time

m = 11
L = 27  # j*_11
mod = 3**(m+1)  # 3^12
qm = 3**m       # 3^11

t0 = time.time()
pow3 = [3**(m-h) for h in range(m)]  # h=0-indexed: exponent m-1-h ... careful
# raw U_w = sum_{h=1}^{m} 3^{m-h} 2^{s_h}, with s_1<...<s_m the chosen positions (0-indexed h=1..m)
# using 0-indexed loop: for idx in range(m): exponent = m-1-idx (since h=idx+1 -> m-h = m-1-idx)
exps = [m-1-idx for idx in range(m)]
coeffs3 = [3**e for e in exps]

seen = [0]*qm  # bitmask of which lifts (0,1,2) populated, per base class
count = 0
for combo in itertools.combinations(range(L), m):
    U = 0
    for idx in range(m):
        U += coeffs3[idx] * (1 << combo[idx])
    U %= mod
    base = U % qm
    lift = U // qm
    seen[base] |= (1 << lift)
    count += 1

singly = [c for c in range(qm) if c % 3 != 0 and bin(seen[c]).count("1") == 1]
not_reached = [c for c in range(qm) if c % 3 != 0 and seen[c] == 0]
print("words processed:", count, "elapsed:", time.time()-t0, "s")
print("units not reached:", len(not_reached))
print("singly lifted units:", len(singly))
