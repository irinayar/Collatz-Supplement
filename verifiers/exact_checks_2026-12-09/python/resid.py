import csv, sys, collections
path = sys.argv[1]
R = 8395937
xs = []; vs = set()
with open(path) as f:
    rd = csv.DictReader(f)
    for r in rd:
        if r["source_check"] != "OK": continue
        xs.append(int(r["source_x"]))
n = len(xs); print("compatible rows", n, "distinct sources", len(set(xs)))
for k in range(3, 25):
    m = 1 << k
    hit = sum(1 for x in xs if x % m == R % m)
    exp = n / (1 << (k - 3))   # all sources are = 1 mod 8
    print(k, "hits", hit, "expected", round(exp, 2))
# residues mod 16 and 3-adic info
c16 = collections.Counter(x % 16 for x in xs); print("x mod 16", dict(c16))
c3 = collections.Counter(x % 3 for x in xs); print("x mod 3", dict(c3))
c9 = collections.Counter(x % 9 for x in xs); print("x mod 9", dict(c9))
print("target mod 3", R % 3, "mod 9", R % 9, "mod 16", R % 16)