import math
r231=105447594; g=1.0590; rt=2.96e-9/ (1.0) ; cum=0.0; out=[]
for k in range(232,291):
    rk=r231*g**(k-231); cum+=rk*rt
    out.append("(%d,%.3f)"%(k,cum))
print("".join(out))