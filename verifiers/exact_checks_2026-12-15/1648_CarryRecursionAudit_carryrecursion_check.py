import itertools, sys

# Independent re-implementation (own code) of the CarryRecursion claims from
# local_d9ff7f62's note, to check item 1 (the carry recursion theorem) and
# item 3 (the truncation-loss tightness table), by direct simulation of the
# Collatz shortcut map T(v) = v/2 (v even), (3v+1)/2 (v odd).

def direct_sequence(n, L):
    """v_0..v_L by direct simulation, plus the parity word w_0..w_{L-1} and A_k."""
    v = n
    vs = [v]
    ws = []
    A = 0
    As = [0]
    for k in range(L):
        if v % 2 == 0:
            w = 0
            v = v // 2
        else:
            w = 1
            v = (3*v+1)//2
            A += 1
        vs.append(v)
        ws.append(w)
        As.append(A)
    return vs, ws, As

def carry_sequence(n, L):
    """gamma_k, A_k, w_k by the claimed recursion only (no v computed directly)."""
    gamma = 0
    A = 0
    gammas = [0]
    As = [0]
    ws = []
    for k in range(L):
        b_k = (n >> k) & 1
        w = (gamma + b_k) % 2
        ws.append(w)
        if w == 0:
            num = gamma + (3**A)*b_k
            assert num % 2 == 0, f"odd numerator n={n} k={k}"
            gamma = num // 2
        else:
            num = 3*gamma + (3**(A+1))*b_k + 1
            assert num % 2 == 0, f"odd numerator n={n} k={k}"
            gamma = num // 2
            A += 1
        gammas.append(gamma)
        As.append(A)
    return gammas, As, ws

# --- Item 1: full check for L<=14 (16384 inputs x all k up to L=14) ---
maxL = 14
mismatches = 0
total_checks = 0
for L in range(1, maxL+1):
    for n in range(2**L):
        vs, ws_direct, As_direct = direct_sequence(n, L)
        gammas, As_carry, ws_carry = carry_sequence(n, L)
        total_checks += 1
        if ws_direct != ws_carry or As_direct != As_carry:
            mismatches += 1
            if mismatches <= 5:
                print("parity/A mismatch", n, L, ws_direct, ws_carry, As_direct, As_carry)
            continue
        # check v_k = gamma_k + 3^{A_k} * floor(n/2^k) for every k=0..L
        for k in range(L+1):
            A_k = As_carry[k]
            expected_v = gammas[k] + (3**A_k) * (n >> k)
            if expected_v != vs[k]:
                mismatches += 1
                if mismatches <= 5:
                    print("v_k mismatch", n, L, k, expected_v, vs[k])
        # endpoint check: for n < 2^L, c(n) = T^L(n) = gamma_L
        if n < 2**L:
            if gammas[L] != vs[L]:
                mismatches += 1
                print("endpoint mismatch", n, L, gammas[L], vs[L])

print(f"Item 1: checked L=1..{maxL}, total input-L pairs = {total_checks}, mismatches = {mismatches}")

# --- Growth check (item 2, spot check) ---
print("\nItem 2 spot check: max gamma_L and 3^L-1")
for L in [2,4,6,8,10,12,14]:
    mx = 0
    argmax = None
    distinct = set()
    for n in range(2**L):
        gammas, As, ws = carry_sequence(n, L)
        g = gammas[L]
        distinct.add(g)
        if g > mx:
            mx = g; argmax = n
    print(f"L={L}: max gamma_L={mx}, 3^L-1={3**L-1}, match={mx==3**L-1}, argmax={argmax}, expected argmax={2**L-1}, distinct count={len(distinct)}")

# --- Item 3: truncation-loss tightness table ---
# A machine carrying gamma mod 2^J (plus A exactly) -- simulate the truncated recursion
# and find, for each J, the largest L such that the truncated machine's w_k word
# matches the true one for ALL n < 2^L, for all k < L.

def truncated_sequence(n, L, J):
    gamma_mod = 0  # gamma_k mod 2^J
    A = 0
    ws = []
    mod = 2**J
    for k in range(L):
        b_k = (n >> k) & 1
        w = (gamma_mod + b_k) % 2
        ws.append(w)
        if w == 0:
            num = gamma_mod + (3**A)*b_k
            gamma_mod = (num // 2) % mod if num % 2 == 0 else None
            # if num is odd this would be a genuine error in the truncated machine's bookkeeping;
            # but since w is computed mod 2 correctly from gamma_mod (which agrees with true gamma mod 2^J
            # as long as no truncation error has occurred yet), num's parity should still be correct
            # UNTIL a truncation error already happened. We track correctness of w only.
        else:
            num = 3*gamma_mod + (3**(A+1))*b_k + 1
            gamma_mod = (num // 2) % mod
            A += 1
    return ws

results = {}
for J in range(2, 15):
    # find largest L such that for ALL n in [0, 2^L), the truncated machine (state gamma mod 2^J, A exact)
    # produces the correct full parity word w_0..w_{L-1}
    best_L = 0
    for L in range(1, J+3):
        ok = True
        bad_n = None
        bad_k = None
        for n in range(2**L):
            _, ws_true, _ = direct_sequence(n, L)
            ws_trunc = truncated_sequence(n, L, J)
            if ws_true != ws_trunc:
                ok = False
                if bad_n is None:
                    bad_n = n
                    for kk in range(L):
                        if ws_true[kk] != ws_trunc[kk]:
                            bad_k = kk
                            break
                break
        if ok:
            best_L = L
        else:
            break
    results[J] = best_L
    print(f"J={J}: largest correct L = {best_L} (predicted {J})")

print("\nAll J results:", results)

# Specific check: J=6, L=7, count wrong inputs out of 128, first wrong n, first wrong k
J, L = 6, 7
wrong = 0
first_n = None
first_k = None
for n in range(2**L):
    _, ws_true, _ = direct_sequence(n, L)
    ws_trunc = truncated_sequence(n, L, J)
    if ws_true != ws_trunc:
        wrong += 1
        if first_n is None:
            first_n = n
            for kk in range(L):
                if ws_true[kk] != ws_trunc[kk]:
                    first_k = kk
                    break
print(f"\nJ=6,L=7: wrong for {wrong} of 128 inputs (expected 46), first wrong n={first_n} (expected 1), first wrong k={first_k} (expected 6)")
