from math import comb

def plain_bound(q, m):
    target = 2*(q-1)*q**(m-1)
    L = m
    while comb(L, m) < target:
        L += 1
    return L

def digit_bound(q, m):
    N = q-1
    target = 2*q**(m-1)
    # minimal L such that for EVERY residue l mod N, sum_{s=l,l+N,...,<L} comb(s,m-1) >= target
    L = m
    while True:
        ok = True
        for l in range(N):
            s = l
            total = 0
            while s < L:
                total += comb(s, m-1)
                s += N
            if total < target:
                ok = False
                break
        if ok:
            return L
        L += 1

tests = [(11,7,79), (19,5,105), (29,5,193), (37,4,210), (107,2,409)]
for q,m,exact in tests:
    pb = plain_bound(q,m)
    db = digit_bound(q,m)
    print(f"q={q:4d} m={m}: exact={exact} plain={pb} digit0={db}")

print()
print("Full sweep over all 54 (q,m) pairs with m>=2:")
Ldata = {
 3: [4,7,10,12,14,17,19,21,23,25,27,29],
 5: [8,13,18,23,25,30,33,36,39,43,46],
 11:[20,35,43,56,63,73,79],
 13:[24,43,52,69,76,87],
 19:[36,58,76,95,105],
 29:[56,111,140,175,193],
 37:[72,143,180,210],
 53:[104,171,213],
 59:[116,228,282],
 61:[120,225,276],
 67:[132,247,301],
 83:[164,251],
 101:[200,311],
 107:[212,409],
}
improve_count=0
equal_or_worse=[]
total=0
for q, arr in Ldata.items():
    for m in range(2, len(arr)+1):
        exact = arr[m-1]
        pb = plain_bound(q,m)
        db = digit_bound(q,m)
        total+=1
        if db>pb:
            improve_count+=1
        else:
            equal_or_worse.append((q,m,pb,db))
print("total pairs m>=2:", total)
print("improve (digit0 > plain):", improve_count)
print("not improved:", equal_or_worse)
