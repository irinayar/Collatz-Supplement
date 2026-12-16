import sys

# Second attempt (own code, written after reading the SOURCE's own description of the
# precision-degrading model in truncation_loss.py, since my first naive "fixed mod 2^J
# forever" model was NOT what the theorem's tightness claim is about -- their model
# deliberately shrinks the trusted-precision window by one bit per step, modelling
# worst-case information loss, not an honest best-effort truncated machine).

def true_word(n, L):
    x = n
    w = []
    for _ in range(L):
        if x & 1:
            w.append(1)
            x = (3*x+1) >> 1
        else:
            w.append(0)
            x = x >> 1
    return w

def degrading_word(n, L, J):
    """State: g (an integer, but only the lowest `prec` bits are trusted/kept; prec
    starts at J and drops by 1 every step, so after J steps prec=0 and g is forced
    to a fixed known value, e.g. 0, carrying no information at all)."""
    prec = J
    g = 0
    A = 0
    w = []
    for k in range(L):
        b = (n >> k) & 1
        bit0 = (g + b) & 1
        w.append(bit0)
        if bit0 == 0:
            num = g + pow(3, A) * b
            g = num // 2
        else:
            num = 3*g + pow(3, A+1) * b + 1
            g = num // 2
            A += 1
        prec -= 1
        if prec < 0:
            prec = 0
        g = g % (1 << prec) if prec > 0 else 0
    return w

results = {}
for J in range(2, 15):
    best = 0
    for L in range(1, J + 6):
        ok = True
        for n in range(1 << L):
            if degrading_word(n, L, J) != true_word(n, L):
                ok = False
                break
        if ok:
            best = L
        else:
            break
    results[J] = best
    print(f"J={J}: largest correct L = {best} (source predicts {J})")

print()
J, L = 6, 7
wrong = 0
first_n = None
first_k = None
for n in range(1 << L):
    t = true_word(n, L)
    d = degrading_word(n, L, J)
    if t != d:
        wrong += 1
        if first_n is None:
            first_n = n
            first_k = next(i for i in range(L) if t[i] != d[i])
print(f"J=6, L=7: wrong for {wrong} of 128 (source: 46), first wrong n={first_n} (source: 1), first wrong k={first_k} (source: 6)")
