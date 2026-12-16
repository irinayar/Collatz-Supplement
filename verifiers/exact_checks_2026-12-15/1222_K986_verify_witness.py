import json
from fractions import Fraction as F

with open(r"./REPLAY_DATA") as f:
    w = json.load(f)

states = w["states"]
vals = w["valuations"]
source = w["source"]
print("num states:", len(states), "num valuations:", len(vals))
print("source matches a state:", source in states, "at index", states.index(source) if source in states else None)

M = 2075 * 2**60
X = F(5*M, 4)
print("M =", M)
print("X =", X)

x = source
print("x in [M,X]?", M <= x <= X)

# verify each reverse transition: states[i+1] == (2^a * states[i] - 1)/3
ok = True
for i in range(len(vals)):
    a = vals[i]
    s = states[i]
    sp = states[i+1]
    num = (2**a) * s - 1
    if num % 3 != 0:
        print("FAIL: not divisible by 3 at i=", i)
        ok = False
        break
    computed = num // 3
    if computed != sp:
        print("FAIL: transition mismatch at i=", i, computed, sp)
        ok = False
        break
    if sp <= 0 or sp % 2 == 0:
        print("FAIL: not positive odd at i=", i+1)
        ok = False
        break
print("all transitions valid:", ok)

# distinctness
print("all states distinct:", len(set(states)) == len(states))

# classify low/high relative to x
labels = []
for s in states:
    if x <= s <= 2*x:
        labels.append("low")
    elif s > 2*x:
        labels.append("high")
    else:
        labels.append("below-x")
from collections import Counter
print("label counts:", Counter(labels))

# print label sequence compactly
print("labels:", "".join("L" if l=="low" else ("H" if l=="high" else "?") for l in labels))

alpha = F(627,1000)
excess = sum(F(x, s) - alpha for s in states[:-1])  # N=44 charged inputs = all but the terminal reentry? or all but one
print("num states total:", len(states))
print("sum over all states except last (", len(states)-1, "terms):", float(excess))

excess_all = sum(F(x,s)-alpha for s in states)
print("sum over ALL", len(states), "states:", float(excess_all))

# try excluding first and last (interior states as "charged inputs")
excess_interior = sum(F(x,s)-alpha for s in states[1:-1])
print("sum over interior (", len(states)-2, "terms):", float(excess_interior))

print("reported excess_lower_Q:", w["excess_lower_Q"], "-> /1e9 =", w["excess_lower_Q"]/1e9)
