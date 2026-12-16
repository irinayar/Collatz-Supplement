import itertools, time

m = 12
L = 29  # j*_12
mod = 3**(m+1)
qm = 3**m

t0 = time.time()
exps = [m-1-idx for idx in range(m)]
coeffs3 = [3**e for e in exps]

seen = [0]*qm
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
