def T(n): return (3*n+1)//2 if n % 2 else n//2
def chain(n, stop=None, maxs=10**6):
    out = [n]
    while len(out) < maxs and out[-1] != stop:
        out.append(T(out[-1]))
        if stop is None and out[-1] == 1: break
    return out
print("K692:", chain(1001, 1127), chain(2003, 1127))
print("K677:", chain(119, 101))
def steps_to(n, target):
    s = 0; o = 0
    while n != target:
        if n % 2: o += 1
        n = T(n); s += 1
        if s > 10**5: return None
    return s, o
print("K672: 891793 -> 7:", steps_to(891793, 7), " -> 4:", steps_to(891793, 4), "; 7 -> 4:", steps_to(7, 4))
# K666 b=2 remark: ceil(log2 b) for b=2 is 1
import math; print("ceil(log2 2) =", math.ceil(math.log2(2)))
# K683 absorption constants as exact fractions (sanity: values listed in the report)
from fractions import Fraction as F
print("K683:", [str(F(x)) for x in ("7", "179/17", "517/31", "22009/139", "410081/3299", "7486249/46075")], [float(F(x)) for x in ("7", "179/17", "517/31", "22009/139", "410081/3299", "7486249/46075")])