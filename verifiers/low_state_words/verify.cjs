'use strict';
// Exact counts of coefficient-undescended binary words and two low-state rules.
const assert = require('node:assert/strict');
const K = 6000;
const p2=[1n],p3=[1n];
for(let i=1;i<=K+1;i++){p2.push(2n*p2[i-1]);p3.push(3n*p3[i-1]);}
// minOdd[i]: least a with 3^a>2^i; low[i]: least a with 3^a>=2^(i+1).
// pred[i]: least a with 2*3^a>=3*2^i.
const minOdd=[],low=[],pred=[];
let a=0,b=0,c=0;
for(let i=0;i<=K;i++){
  while(p3[a]<=p2[i])a++;
  while(p3[b]<2n*p2[i])b++;
  while(2n*p3[c]<3n*p2[i])c++;
  minOdd.push(a);low.push(b);pred.push(c);
}
function count(A,B){
  let v=Array.from({length:5},()=>Array(K+2).fill(0n));v[0][0]=1n;
  const totals=[1n];
  for(let i=0;i<K;i++){
    const w=Array.from({length:5},()=>Array(K+2).fill(0n));let total=0n;
    for(let a=(i===0?0:minOdd[i]);a<=i;a++)for(let m=0;m<5;m++){
      const z=v[m][a];if(z===0n)continue;
      if(a+1>=minOdd[i+1]){
        const t=m===1||m===2?m:A&&a<low[i]?2:1;
        w[t][a+1]+=z;total+=z;
      }
      if(m!==3&&a>=minOdd[i+1]){
        const t=m===2?3:m===1||m===0?4:0;
        if(!(B&&t===0&&a<pred[i+1])){w[t][a]+=z;total+=z;}
      }
    }
    totals.push(total);v=w;
  }
  return totals;
}
// Independent block enumeration: start[i][a] is a completed even run (or empty).
function blocks(L,A,B){
  const start=Array.from({length:L+1},()=>Array(L+1).fill(0n));start[0][0]=1n;
  const totals=Array(L+1).fill(0n);totals[0]=1n;
  for(let i=0;i<L;i++)for(let a=0;a<=i;a++){
    const w=start[i][a];if(w===0n)continue;
    const isLow=p3[a]<2n*p2[i];
    for(let q=1;i+q<=L;q++){
      const j=i+q,b=a+q;totals[j]+=w;
      for(let e=1;j+e<=L;e++){
        const k=j+e;if(p3[b]<=p2[k])break;
        if(A&&isLow&&e>=2)break;
        if(B&&e%2===0&&2n*p3[b]<3n*p2[k])break;
        totals[k]+=w;start[k][b]+=w;
      }
    }
  }
  return totals;
}
const N=count(false,false), A=count(true,false), M=count(true,true);
for(const [v,x,y] of [[N,false,false],[A,true,false],[M,true,true]]){
  const t=blocks(156,x,y);for(let i=0;i<=156;i++)assert.equal(t[i],v[i]);
}
const fixed=(a,b,d)=>{const s=(a*10n**BigInt(d)/b).toString().padStart(d+1,'0');return s.slice(0,-d)+'.'+s.slice(-d);};
console.log('length,N,A,M,A/N (truncated),M/N (truncated)');
for(const i of [6,20,22,50,100,200,500,1000,2000,4000,6000])console.log([i,N[i],A[i],M[i],fixed(A[i],N[i],12),fixed(M[i],N[i],12)].join(','));
for(let i=0;i<=150;i++)assert(M[i+6]>=N[i]);
for(let i=0;i<=K-5;i++)assert(M[i+5]>=N[i]);
console.log('independent block recurrence: all lengths 0..156 agree');
console.log('M(n+6)>=N(n): all n=0..150 PASS');
console.log('M(n+5)>=N(n): all n=0..5995 PASS');
// Independent actual representative controls, exact Number arithmetic (all values < 2^53).
function T(x){return x%2?(3*x+1)/2:x/2;}
function iterate(x,k){while(k--)x=T(x);return x;}
let n0=0,n1=0,badA=0,hitB=0,badB=0;
for(let r=0;r<2**22;r++){
  const x=r+2**22;let y=x,a=0,alive=true;const w=[],z=[x];
  for(let i=1;i<=22;i++){const bit=y%2;w.push(bit);a+=bit;y=T(y);z.push(y);if(a<minOdd[i]){alive=false;break;}}
  if(!alive)continue;n0++;let hit=false;a=0;
  for(let i=0;i<22&&!hit;i++){
    if(w[i]===1&&(i===0||w[i-1]===0)&&a<low[i]){
      let j=i;while(j<22&&w[j]===1)j++;
      if(j+1<22&&w[j]===0&&w[j+1]===0){hit=true;const m=(z[i]-1)/2;if(!(m>0&&m<x&&iterate(z[i],j-i+2)===iterate(m,j-i+1)))badA++;}
    }a+=w[i];
  }
  if(!hit)n1++;
}
for(let r=0;r<2**20;r++){
  const x=r+3*2**20;let y=x,a=0,e=0;
  for(let i=1;i<=20;i++){
    if(y%2){a++;e=0;}else e++;y=T(y);
    if(a<minOdd[i])break;
    if(e>=2&&e%2===0&&a<pred[i]){hitB++;const m=(2*y-1)/3;if(!(Number.isInteger(m)&&m%2===1&&m>0&&m<x&&T(m)===y))badB++;break;}
  }
}
assert.equal(BigInt(n0),N[22]);assert.equal(BigInt(n1),A[22]);assert.equal(badA,0);assert.equal(badB,0);
console.log(`2^22 representatives: N=${n0}, A=${n1}, failed meetings=${badA}`);
console.log(`2^20 representatives: rule B applications=${hitB}, failures=${badB}`);
