def a_q(q):
    N = q - 1
    return ((pow(2, N, q*q) - 1) // q) % q

def delta_q(q):
    N = q - 1
    a = a_q(q)
    # discrete log of a base 2 mod q
    l = 0
    x = 1 % q
    while x != a % q:
        x = x * 2 % q
        l += 1
        if l > q:  # safety
            raise RuntimeError("no discrete log found", q)
    d = (-l) % N
    return N, a, l, (d if d else N)

table = {
    3: (1, 2), 5: (3, 1), 11: (5, 6), 13: (3, 8), 19: (3, 5),
    29: (1, 28), 37: (1, 36), 53: (36, 16), 59: (8, 55), 61: (36, 46),
    67: (10, 50), 83: (48, 6), 101: (92, 12), 107: (13, 92),
}
print("q  a_q(table) a_q(mine)  delta(table) delta(mine)  match")
for q, (ta, td) in table.items():
    N, a, l, d = delta_q(q)
    print(q, ta, a, td, d, (a == ta and d == td))

LIMIT = 3000
print()
print(f"a_q=1 check for primes <={LIMIT} with 2 a primitive root mod q^2:")
def prime_factors(n):
    f = set()
    d = 2
    while d * d <= n:
        while n % d == 0:
            f.add(d); n //= d
        d += 1
    if n > 1:
        f.add(n)
    return f

def is_prim_root_mod_q2(q):
    N = q - 1
    Nq = N * q
    mod = q * q
    for p in prime_factors(Nq):
        if pow(2, Nq // p, mod) == 1:
            return False
    return True

ones = []
for q in range(3, LIMIT+1):
    # primality
    if q < 2: continue
    isprime = all(q % d for d in range(2, int(q**0.5)+1)) and q > 1
    if not isprime or q == 2:
        continue
    if not is_prim_root_mod_q2(q):
        continue
    N, a, l, d = delta_q(q)
    if a == 1:
        ones.append(q)
print("a_q=1 (admissible primes <=200):", ones)

print()
print("delta_q=1 (i.e. 2*a_q=1 mod q) check <=200:")
ones1 = []
for q in range(3, LIMIT+1):
    isprime = all(q % d for d in range(2, int(q**0.5)+1)) and q > 1
    if not isprime:
        continue
    if not is_prim_root_mod_q2(q):
        continue
    N, a, l, d = delta_q(q)
    if d == 1:
        ones1.append(q)
print("delta_q=1 (admissible primes <=200):", ones1)
