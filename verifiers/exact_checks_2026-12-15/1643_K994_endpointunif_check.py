import time, sys

# Independent re-implementation (own code, not copied from the Codex source) of the
# one-site recurrence for the weight-8 endpoint census, to check the
# HighOrderEndpointUniformityWeight8 claim: at L=20, stride Q=4374=phi(3^8), the 8th
# forward difference of D_{8,L}(c) is constant (=Q^7... wait Q^d/phi(3^d)) over units,
# while orders 5..7 are not, but ARE constant on classes mod 81 (54 classes -> 22 vectors).

t0 = time.time()
D = 8
M = [3**m for m in range(D + 1)]

# perm[m][c] = 2*c mod 3^m  (the "even ancestor" / doubling step)
# pred[m][c] = (2c-1)/3 mod 3^(m-1) if c % 3 == 2 else None (the "odd ancestor" carry)
perm = [[ (2*c) % M[m] for c in range(M[m]) ] for m in range(D+1)]
pred = []
for m in range(D+1):
    row = []
    for c in range(M[m]):
        if m >= 1 and c % 3 == 2:
            row.append(((2*c - 1)//3) % M[m-1])
        else:
            row.append(-1)
    pred.append(row)

a = [ [0]*M[m] for m in range(D+1) ]
a[0][0] = 1

def step(a):
    b = [None]*(D+1)
    b[0] = [a[0][0]]
    for m in range(1, D+1):
        row = a[m]; prevrow = a[m-1]
        pm = perm[m]; pr = pred[m]
        out = [0]*M[m]
        for c in range(M[m]):
            j = pr[c]
            v = row[pm[c]]
            if j >= 0:
                v += prevrow[j]
            out[c] = v
        b[m] = out
    return b

L0 = 20
Q = 4374
STRIDES = 8

for i in range(L0):
    a = step(a)

shots = [ [x for x in a[D]] ]
n = L0
target_n = L0 + STRIDES*Q
while n < target_n:
    a = step(a)
    n += 1
    if n >= L0 and (n - L0) % Q == 0:
        shots.append([x for x in a[D]])
    if time.time() - t0 > 280:
        print("TIME BUDGET EXCEEDED at n=", n, file=sys.stderr)
        break

print(f"collected {len(shots)} shots (need {STRIDES+1}), elapsed {time.time()-t0:.1f}s")
if len(shots) < STRIDES + 1:
    sys.exit(1)

sixth = M[D]
mod81 = {}
unit_count = 0
nonunit_zero_ok = 0
mismatches = 0
example = {}
for c in range(sixth):
    seq = [shots[k][c] for k in range(STRIDES+1)]
    deltas = []
    cur = seq[:]
    for r in range(STRIDES):
        cur = [cur[i+1]-cur[i] for i in range(len(cur)-1)]
        deltas.append(cur[0])
    is_unit = (c % 3 != 0)
    if is_unit:
        unit_count += 1
        expected_top = Q**D // (2*3**(D-1))
        if deltas[D-1] != expected_top:
            mismatches += 1
        key = tuple(deltas[4:7])  # orders 5,6,7 (0-indexed 4,5,6)
        k81 = c % 81
        if k81 in mod81 and mod81[k81] != key:
            mismatches += 1
            print("mod81 mismatch at", c, k81)
        mod81[k81] = key
        if c in (1,2):
            example[c] = deltas
    else:
        if all(d == 0 for d in deltas[4:8]):
            nonunit_zero_ok += 1

distinct_vectors = len(set(mod81.values()))
print("unit_count", unit_count, "expected 4374")
print("nonunit rows with zero deltas[4:8]:", nonunit_zero_ok, "expected 2187")
print("mod81 classes seen:", len(mod81), "expected 54")
print("distinct (d5,d6,d7) vectors:", distinct_vectors, "expected 22")
print("mismatches:", mismatches)
print("example c=1 deltas:", example.get(1))
print("example c=2 deltas:", example.get(2))
print("top difference value Q^8/phi(3^8):", Q**D // (2*3**(D-1)))
