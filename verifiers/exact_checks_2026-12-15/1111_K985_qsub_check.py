L = {
 3: [4,7,10,12,14,17,19,21,23,25,27,29],
 5: [8,13,18,23,25,30,33,36,39,43,46],
 11:[20,35,43,56,63,73,79],
 13:[24,43,52,69,76,87],
 19:[36,58,76,95,105],
 29:[56,111,140,175],
 37:[72,143,180,210],
 53:[104,171,213],
 59:[116,228,282],
 61:[120,225,276],
 67:[132,247,301],
 83:[164,251],
 101:[200,311],
 107:[212,409],
}

def Lq(q,m):
    arr = L[q]
    if 1 <= m <= len(arr):
        return arr[m-1]
    return None

total_pairs = 0
violations = 0
strict_ok = 0
tightest = None
for q, arr in L.items():
    n = len(arr)
    for m in range(1, n+1):
        for mp in range(1, n+1):
            M = m+mp
            if M > n: continue
            total_pairs += 1
            lhs = Lq(q,M)
            rhs = Lq(q,m)+Lq(q,mp)
            if lhs > rhs:
                violations += 1
                print("VIOLATION", q, m, mp, lhs, rhs)
            else:
                if lhs < rhs:
                    strict_ok += 1
                slack = rhs - lhs
                if tightest is None or slack < tightest[0]:
                    tightest = (slack, q, m, mp, lhs, rhs)

print("total pairs (ordered, m,m' both counted):", total_pairs)
print("violations:", violations)
print("strict (lhs<rhs) count:", strict_ok, "of", total_pairs)
print("tightest (slack,q,m,mp,lhs,rhs):", tightest)

# L_q(1) = 2(q-1) check
fails = [q for q in L if L[q][0] != 2*(q-1)]
print("L_q(1)=2(q-1) failures:", fails)

# counting bound check: C(L_q(m), m) >= 2(q-1)*q^(m-1)
from math import comb
count_fail = []
for q, arr in L.items():
    for m, val in enumerate(arr, start=1):
        if comb(val, m) < 2*(q-1)*q**(m-1):
            count_fail.append((q,m,val))
print("counting bound failures:", count_fail)
