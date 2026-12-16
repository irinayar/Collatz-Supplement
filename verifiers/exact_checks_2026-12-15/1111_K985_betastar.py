import math

def h(b):
    if b<=0 or b>=1: return 0.0
    return -b*math.log(b) - (1-b)*math.log(1-b)

def f(b,q):
    return h(b) - b*math.log(q)

def find_root(q):
    # grid search for sign change in (1e-9, 1-1e-9)
    N=200000
    prev_b = 1e-9
    prev_f = f(prev_b,q)
    root=None
    for i in range(1,N+1):
        b = 1e-9 + (1-2e-9)*i/N
        fb = f(b,q)
        if prev_f==0:
            root=prev_b; break
        if prev_f*fb<0:
            # bisect between prev_b and b
            lo,hi=prev_b,b
            for _ in range(100):
                mid=(lo+hi)/2
                if f(lo,q)*f(mid,q)<=0:
                    hi=mid
                else:
                    lo=mid
            root=(lo+hi)/2
            break
        prev_b, prev_f = b, fb
    return root

for q in [3,5,11,13,19,29,37,53,59,61,67,83,101,107]:
    r = find_root(q)
    print(q, r, "1/r=", 1/r if r else None)
