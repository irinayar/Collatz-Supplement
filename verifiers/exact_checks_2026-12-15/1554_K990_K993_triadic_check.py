import itertools, math

def word_residue(word):
    # word: string of 'D'/'O', length l. Returns (b, r) with r the admissible residue mod 3^b for n.
    # Track V and the residue r mod 3^b (b = O-count so far), using exact modular inverse.
    V = 0
    b = 0
    r = 0  # residue mod 3^0 = mod 1, trivial
    mod_b = 1
    for i, letter in enumerate(word, start=1):
        if letter == 'D':
            V = 2 * V
            # no new congruence; r, mod_b unchanged
        else:  # 'O'
            # new congruence: n == (2*V_old + 3^b) * inv(2^i) mod 3^(b+1)
            new_mod = mod_b * 3
            target = (2 * V + (3**b)) % new_mod
            inv2i = pow(2, -1, new_mod) ** i % new_mod  # inv(2)^i mod new_mod == inv(2^i) mod new_mod
            inv2i = pow(pow(2, i, new_mod), -1, new_mod)
            new_r = (target * inv2i) % new_mod
            # sanity: new_r mod mod_b should equal r (consistency / refinement)
            assert new_r % mod_b == r, (word, i, new_r, mod_b, r)
            r = new_r
            mod_b = new_mod
            b += 1
            V = 2 * V + 3**(b-1)
    return b, r

def max_l_for_b(b):
    # max l with 3^b > 2^l  <=>  l < b*log3/log2
    l = b
    while 3**b > 2**(l+1):
        l += 1
    return l

def compute_AK(K):
    AK = set()
    for b in range(1, K+1):
        lmax = max_l_for_b(b)
        for l in range(b, lmax+1):
            if 3**b <= 2**l:
                continue
            for positions in itertools.combinations(range(l), b):
                word = ['D']*l
                for p in positions:
                    word[p] = 'O'
                word = ''.join(word)
                bb, r = word_residue(word)
                assert bb == b
                # lift r (mod 3^b) to all residues mod 3^K agreeing with r mod 3^b
                step = 3**b
                k = 0
                while r + k*step < 3**K:
                    AK.add(r + k*step)
                    k += 1
    return AK

for K in range(1, 7):
    AK = compute_AK(K)
    print(f"K={K}  |A(K)|={len(AK)}  3^K={3**K}  density={len(AK)/3**K:.6f}")

for K in range(7, 10):
    AK = compute_AK(K)
    print(f"K={K}  |A(K)|={len(AK)}  3^K={3**K}  density={len(AK)/3**K:.6f}")
