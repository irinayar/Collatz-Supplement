L = {
 3: [4,7,10,12,14,17,19,21,23,25,27,29],
 5: [8,13,18,23,25,30,33,36,39,43,46],
 11:[20,35,43,56,63,73,79],
 13:[24,43,52,69,76,87],
 19:[36,58,76,95,105],
 29:[56,111,140,175,193],
 37:[72,143,180,210],
 53:[104,171,213],
 59:[116,228,282],
 61:[120,225,276],
 67:[132,247,301],
 83:[164,251],
 101:[200,311],
 107:[212,409],
}

print("Strict monotonicity check (Delta_q(m)>=1) over all known data:")
ok=True
for q, arr in L.items():
    for i in range(1,len(arr)):
        if arr[i]-arr[i-1] < 1:
            ok=False
            print("VIOLATION", q, i)
print("strict monotonicity holds (Delta>=1) for all known data:", ok)

print()
print("Refined live-case check: need L_q(M)+1 <= L_q(M+1) <= (q-1)(M+1)-1 nonempty")
settled=[]
live=[]
for q, arr in L.items():
    N=q-1
    M=len(arr)
    LM=arr[-1]
    lo = LM+1
    hi = N*(M+1)-1
    if lo>hi:
        settled.append(q)
    else:
        live.append((q,M+1,lo,hi))
    print(f"q={q:4d} M={M} L_q(M)={LM:5d}  need L_q(M+1) in [{lo},{hi}]  {'EMPTY->settled' if lo>hi else 'nonempty->LIVE'}")
print()
print("settled:", settled, len(settled))
print("live:", live, len(live))
