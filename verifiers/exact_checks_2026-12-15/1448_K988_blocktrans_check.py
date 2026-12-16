import time

MAXM = 8
mods = [3**m for m in range(MAXM+1)]

def init_state():
    D = [[0]*mods[m] for m in range(MAXM+1)]
    D[0][0] = 1
    return D

def step(D):
    newD = [[0]*mods[m] for m in range(MAXM+1)]
    newD[0][0] = D[0][0]
    for m in range(1, MAXM+1):
        mod = mods[m]
        modp = mods[m-1]
        row = D[m]; rowp = D[m-1]
        out = newD[m]
        for c in range(mod):
            v = row[(2*c) % mod]
            if c % 3 == 2:
                cp = ((2*c - 1)//3) % modp
                v += rowp[cp]
            out[c] = v
    return newD

Q = 4374  # 2*3^7
phi = [0]+[2*3**(m-1) for m in range(1, MAXM+1)]
assert Q % phi[8] == 0

t0=time.time()
D = init_state()
snapshots = [D]
for k in range(1, MAXM+2):  # need t=0..m+1 ideally; let's do t=0..9 to see Delta^9=0
    for _ in range(Q):
        D = step(D)
    snapshots.append(D)
    print(f"t={k} done, elapsed {time.time()-t0:.1f}s")
    if time.time()-t0 > 140:
        print("stopping early due to time budget")
        break

# compute finite differences Delta^r D_{m,0}(c) using snapshots at t=0..len(snapshots)-1
def diffs(seq):
    # seq: list of values at t=0,1,2,...
    d = list(seq)
    all_d = [d]
    while len(d) > 1:
        d = [d[i+1]-d[i] for i in range(len(d)-1)]
        all_d.append(d)
    return all_d

ntimes = len(snapshots)
print("have", ntimes, "snapshots (t=0..", ntimes-1, ")")

# check top difference formula for each m: Delta^m D_{m,0}(c) = Q^m/phi(3^m) for units c, else 0
for m in range(1, MAXM+1):
    mod = mods[m]
    if ntimes < m+1:
        print(f"m={m}: not enough snapshots (need {m+1}, have {ntimes})")
        continue
    ok = True
    expected_unit = Q**m // phi[m]
    for c in range(mod):
        seq = [snapshots[t][m][c] for t in range(m+1)]
        dd = diffs(seq)
        topdiff = dd[m][0]
        exp = expected_unit if c % 3 != 0 else 0
        if topdiff != exp:
            ok = False
            print(f"  MISMATCH m={m} c={c} topdiff={topdiff} expected={exp}")
    print(f"m={m}: top difference check {'OK' if ok else 'FAILED'} (expected Q^m/phi={expected_unit})")

# check Delta^{m+1}=0 where we have enough snapshots
for m in range(1, MAXM+1):
    mod = mods[m]
    if ntimes < m+2:
        continue
    ok=True
    for c in range(mod):
        seq = [snapshots[t][m][c] for t in range(m+2)]
        dd = diffs(seq)
        if dd[m+1][0] != 0:
            ok=False
    print(f"m={m}: Delta^(m+1)=0 check {'OK' if ok else 'FAILED'}")
