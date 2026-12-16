from itertools import combinations

Lx = {
 (3,1):4, (3,2):7, (3,3):10,
 (5,1):8, (5,2):13, (5,3):18,
 (11,1):20,
 (13,1):24,
}

def split_cover(q, m, mp):
    L, Lp = Lx[(q,m)], Lx[(q,mp)]
    M = m + mp; mod = q**(M+1); qM = q**M
    seen = {}
    lows  = [sum(q**(m-j)  * pow(2, s[j-1], mod) for j in range(1,m+1))  % mod
             for s in combinations(range(Lp, Lp+L), m)]
    highs = [q**m * sum(q**(mp-i) * pow(2, s[i-1], mod)
                        for i in range(1,mp+1)) % mod
             for s in combinations(range(0, Lp), mp)]
    for A in lows:
        for B in highs:
            R = (A + B) % mod; t = R % qM
            if t % q: seen.setdefault(t, set()).add(R)
    uncovered = [t for t in range(qM) if t % q and len(seen.get(t, ())) < 2]
    nunits = sum(1 for t in range(qM) if t % q)
    return uncovered, nunits

triples = [(3,1,1),(3,2,1),(3,1,2),(3,2,2),(3,3,1),(3,1,3),(3,3,2),(3,2,3),
           (5,1,1),(5,2,1),(5,1,2),(5,2,2),(5,3,1),(5,1,3),
           (11,1,1),(13,1,1)]
for q,m,mp in triples:
    try:
        uncov, nunits = split_cover(q,m,mp)
        print(q,m,mp,"units=",nunits,"uncovered=",len(uncov))
    except KeyError as e:
        print(q,m,mp,"SKIP (missing L value)", e)
