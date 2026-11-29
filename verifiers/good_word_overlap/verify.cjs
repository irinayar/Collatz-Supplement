'use strict';
const assert = require('node:assert/strict');
const pow3 = n => 3n ** BigInt(n), pow2 = n => 1n << BigInt(n);
const mod=(a,m)=>((a%m)+m)%m;
function inv(a,m) {let [r,s,u,v]=[m,mod(a,m),0n,1n]; while(s){const q=r/s; [r,s,u,v]=[s,r-q*s,v,u-q*v];} assert.equal(r,1n);return mod(u,m);}
function choose(n,k){let v=1n;for(let i=1;i<=k;i++)v=v*BigInt(n-i+1)/BigInt(i);return v;}
function len(k,L){let l=0;while(pow2(l+1+L)<=pow3(k))l++;return l;}
function good(k,l,B){const res=[];function rec(pos,U){let i=pos.length;if(i===k){res.push({pos,U});return;}for(let p=(i?pos[i-1]+1:0);p<=l-(k-i)&&2*p<=3*(i+1)+2*B;p++)rec([...pos,p],3n*U+pow2(p));}rec([],0n);return res;}
let cases=0,words=0,pairs=0n,overlaps=0;
for(const B of [1,2])for(const L of [1,2])for(let k=4;k<=9;k++)for(let t=1;t<=5&&k+t<=13;t++){
 const q=k+t,l=len(k,L),l2=len(q,L);if(l<k||l2<q)continue;
 const G=good(k,l,B),H=good(q,l2,B);if(!G.length||!H.length)continue;
 const m=pow3(k),M=pow3(q),i1=inv(pow2(l),m),i2=inv(pow2(l2),M), A=new Map(), C=new Set();
 for(const w of G){const r=mod(w.U*i1,m);if(!A.has(r))A.set(r,[]);A.get(r).push(w.U);}
 let compatible=0n;
 for(const w of H){const r=mod(w.U*i2,M),p=w.pos[t],ls=l2-p;C.add(r);let U=0n;for(const a of w.pos.slice(t))U=3n*U+pow2(a-p);
  assert(pow2(p)*U<=w.U);const s=mod(U*inv(pow2(ls),m),m);assert.equal(r%m,s);
  for(const v of A.get(s)||[]){const d=ls-l;assert.equal(mod(d>=0?U-pow2(d)*v:pow2(-d)*U-v,m),0n);compatible++;}
 }
 let both=0;for(const r of C)if(A.has(r%m))both++;
 const K=17n*pow2(B);let bound=0n; // compare in units 1/(3^(k+t)*2^l2)
 for(let p=t;2*p<=3*(t+1)+2*B&&p<l2;p++)bound+=BigInt(G.length)*choose(p,t)*(4n*K*pow3(t)+(4n*K+1n)*pow2(p))*pow2(l2-p);
 assert(BigInt(both)*pow2(l2)<=bound);cases++;words+=H.length;pairs+=compatible;overlaps+=both;
 if(B===2&&L===2&&k===8)console.log(`k=${k} t=${t}: G=${G.length},${H.length} overlap=${both}/${M} bound=${bound}/${M*pow2(l2)} product=${BigInt(A.size)*BigInt(C.size)}/${m*M} pairs=${compatible}`);
}
console.log(`overlap cases=${cases} longer words=${words} compatible pairs=${pairs} overlap residues (sum over cases)=${overlaps}`);
for(let m=55n;m<81n;m+=2n){let v=m,r=0,odd=0,runs=0,prev=false;const seen=new Set();do{assert(!seen.has(v));seen.add(v);const o=v%2n===1n;if(o){odd++;if(!prev)runs++;}prev=o;v=o?(3n*v+1n)/2n:v/2n;r++;if(v===244n){console.log(`x=81 origin=${m} reaches=244 proper length=${r+1} odd inputs=${odd} odd runs=${runs}`);break;}}while(v>=81n);}
for(const x of [81n,100001n]){let U=x-1n,A=0;const a=[];for(let R=1;R<=6;R++){const K=U.toString(2).length-1;A+=K;a.push(2*A-1);U=(pow3(K)+1n)/2n;}console.log(`cutoffs x=${x}: ${a.join(', ')}`);}
console.log('PASS');
