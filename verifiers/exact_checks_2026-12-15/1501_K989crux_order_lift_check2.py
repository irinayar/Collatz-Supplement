def prime_factors(n):
    f = set()
    d = 2
    while d*d <= n:
        while n % d == 0:
            f.add(d); n //= d
        d += 1
    if n > 1:
        f.add(n)
    return f

def mult_order_fast(a, mod, phi, phi_factors):
    # order divides phi; find exact order by removing factors
    o = phi
    for p in phi_factors:
        while o % p == 0 and pow(a, o // p, mod) == 1:
            o //= p
    return o

admissible = [3,5,11,13,19,29,37,53,59,61,67,83,101,107]

print("Checking ord_{q^(j+1)}(2) == q^j * (q-1) for j=0..4, all 14 admissible primes:")
all_ok = True
for q in admissible:
    N = q-1
    Nfac = prime_factors(N)
    row = []
    for j in range(0, 5):
        mod = q**(j+1)
        phi = q**j * N
        phi_factors = Nfac | ({q} if j >= 1 else set())
        o = mult_order_fast(2, mod, phi, phi_factors)
        expected = phi
        ok = (o == expected)
        if not ok:
            all_ok = False
        row.append(f"j={j}:{'OK' if ok else ('FAIL ord='+str(o))}")
    print(q, row)

print()
print("ALL OK:", all_ok)
