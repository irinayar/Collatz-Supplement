# max and mean of Psi_p for p<=10 (series in a truncated at a<=48, tail < 4^-46)
prev=[1.0]  # Psi_0 on Z/1
out=[]
for p in range(1,11):
    m=3**p; mc=3**(p-1); cur=[0.0]*m
    for z in range(m):
        if z%3==0: continue
        a0=0 if z%3==2 else 1
        s=0.0
        for a in range(a0,49,2):
            s+=2.25*4.0**(-a)*prev[((pow(2,a+1)*z-1)//3)%mc] if mc>1 else 2.25*4.0**(-a)
        cur[z]=s
    out.append((p,max(cur),sum(cur)/m,max(cur)**(1/p)))
    prev=cur
for r in out: print('p=%2d max Psi=%.4f mean=%.6f max^(1/p)=%.4f'%r)
