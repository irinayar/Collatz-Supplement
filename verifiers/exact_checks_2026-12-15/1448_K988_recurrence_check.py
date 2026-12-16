import itertools, time

MAXM = 8
MAXL = 20

def brute_D(m, L):
    mod = 3**m
    if m == 0:
        return {0: 1}
    if m > L:
        return {}
    counts = {}
    inv2L = pow(2, L, mod) if mod > 1 else 1
    inv2L = pow(inv2L, -1, mod) if mod > 1 else 0
    for combo in itertools.combinations(range(L), m):
        U = sum((3**(m-h-1)) * (2**combo[h]) for h in range(m))  # h=0-indexed, exponent m-1-h matches 3^{m-h} with h=1..m
        # careful: formula U_{m,I}=sum_{h=1}^m 3^{m-h} 2^{i_h}; 0-indexed hh=h-1, exponent m-h = m-1-hh
        c = (U * inv2L) % mod if mod > 1 else 0
        counts[c] = counts.get(c, 0) + 1
    return counts

def recurrence_D(maxm, maxL):
    # D[m] is a dict over residues mod 3^m, indexed by L via iteration
    D_prev_L = [dict() for _ in range(maxm+1)]  # D at current L
    D_prev_L[0][0] = 1
    for m in range(1, maxm+1):
        D_prev_L[m] = {}  # D_{m,0} = 0 (empty)
    history = {0: {m: dict(D_prev_L[m]) for m in range(maxm+1)}}
    cur = D_prev_L
    for L in range(0, maxL):
        nxt = [dict() for _ in range(maxm+1)]
        # m=0 always D_{0,L}(0)=1
        nxt[0][0] = 1
        for m in range(1, maxm+1):
            mod = 3**m
            mod_prev = 3**(m-1)
            # D_{m,L+1}(c) = D_{m,L}(2c mod mod) + [D_{m-1,L}((2c-1)/3 mod mod_prev) if c%3==2 else 0]
            newdict = {}
            for c in range(mod):
                val = cur[m].get((2*c) % mod, 0)
                if c % 3 == 2:
                    cprev = ((2*c - 1)//3) % mod_prev
                    val += cur[m-1].get(cprev, 0)
                if val:
                    newdict[c] = val
            nxt[m] = newdict
        cur = nxt
        history[L+1] = {m: dict(cur[m]) for m in range(maxm+1)}
    return history

t0=time.time()
rec_hist = recurrence_D(MAXM, MAXL)
print("recurrence built in", time.time()-t0, "s")

mismatches = 0
checked = 0
for L in range(0, MAXL+1):
    for m in range(0, MAXM+1):
        if m > L:
            continue
        bf = brute_D(m, L)
        rec = rec_hist[L][m]
        # normalize: remove zero entries
        bf_clean = {k:v for k,v in bf.items() if v}
        rec_clean = {k:v for k,v in rec.items() if v}
        checked += 1
        if bf_clean != rec_clean:
            mismatches += 1
            print("MISMATCH m=",m,"L=",L)
            print(" brute:", sorted(bf_clean.items())[:10])
            print(" rec  :", sorted(rec_clean.items())[:10])

print(f"checked {checked} (m,L) pairs, mismatches: {mismatches}")

# specific known totals check
for L in [8,9,10,11]:
    tot = sum(rec_hist[L][8].values())
    occ = len(rec_hist[L][8])
    print(f"L={L} m=8 total={tot} occupied={occ}")
