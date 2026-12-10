# Published copy: table.csv (layer table of the residual-layer enumeration) is in this folder.
import csv, math
rows = {}
with open("table.csv") as f:
    for r in csv.DictReader(f): rows[int(r["layer"])] = int(r["allrows"])
rows[231] = 105447594
# measured per-row distinct-source rate at residue modulus 2^19 (sources hit / rows)
meas = {160: 12114/2**16/1382860, 202: 160057/2**16/20016022, 231: 10/105447594}
for k, v in meas.items(): print("layer", k, "distinct-source rate per row at 2^19:", "%.3g" % v, " -> at 2^24: %.3g" % (v/32))
def rate(k):  # piecewise linear in k, constant extrapolation
    ks = sorted(meas)
    if k <= ks[0]: return meas[ks[0]]
    if k >= ks[-1]: return meas[ks[-1]]
    for a, b in zip(ks, ks[1:]):
        if a <= k <= b: return meas[a] + (meas[b]-meas[a])*(k-a)/(b-a)
E = sum(rows[k]*rate(k)/32 for k in range(202, 232))
print("sum rows 202..231 = %d" % sum(rows[k] for k in range(202, 232)))
print("expected distinct surviving sources over layers 202..231: %.2f ; P(none) = %.4f" % (E, math.exp(-E)))
ratio = rows[231]/rows[215]; g = ratio**(1/16); print("row growth per layer 215->231: %.4f" % g)
r231 = rows[231]; rt = meas[231]/32
cum = 0.0
for k in range(232, 291):
    rk = r231*g**(k-231); e = rk*rt; cum += e
    if k in (232, 235, 240, 250, 260, 270, 280, 290): print("layer", k, "rows %.3g" % rk, "expected per layer %.2f" % e, "cumulative from 232 %.1f" % cum, "P(no survivor through k) %.3g" % math.exp(-cum))