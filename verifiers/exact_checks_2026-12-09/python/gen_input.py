import sys, time
sys.path.insert(0, sys.argv[1])
from fractions import Fraction as F
from common import input_rows
from verify import M
for k in map(int, sys.argv[3:]):
    t = time.time()
    raw = input_rows(48, 256, 4 * k, M, F(5 * M, 4))
    open(f"{sys.argv[2]}/input{k}.txt", "w").write(raw)
    print("input", k, len(raw), "bytes", round(time.time() - t, 1), "s", flush=True)