L = {
 3: [4,7,10,12,14,17,19,21,23,25,27,29],
 5: [8,13,18,23,25,30,33,36,39,43,46],
 11:[20,35,43,56,63,73,79],
 13:[24,43,52,69,76,87],
 19:[36,58,76,95,105],
 29:[56,111,140,175,193],  # now includes the new L_29(5)=193
 37:[72,143,180,210],
 53:[104,171,213],
 59:[116,228,282],
 61:[120,225,276],
 67:[132,247,301],
 83:[164,251],
 101:[200,311],
 107:[212,409],
}

live = []
settled = []
for q, arr in L.items():
    N = q - 1
    M = len(arr)
    LM = arr[-1]
    threshold_m = None
    m = M + 1
    while True:
        if LM < N * m:
            threshold_m = m
            break
        m += 1
    # settled-without-computation check at M+1
    settled_now = LM >= N * (M + 1)
    if settled_now:
        settled.append(q)
    else:
        live.append((q, M + 1, LM, N))
    print(f"q={q:4d} M={M} L_q(M)={LM:5d}  threshold m>={threshold_m}  settled_at_M+1={settled_now}")

print()
print("settled:", settled, "count", len(settled))
print("live:", live, "count", len(live))

# global smallest difference
mind = None
for q, arr in L.items():
    for i in range(1, len(arr)):
        d = arr[i] - arr[i-1]
        if mind is None or d < mind:
            mind = d
print("global smallest Delta_q(m):", mind)
