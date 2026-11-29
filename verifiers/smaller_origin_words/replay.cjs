'use strict';
const assert = require('node:assert/strict');
const L=23, B=16, P=2n**23n, A=3n**16n, H=3n**7n, C=3n**9n;
const mod=(x,m)=>((x%m)+m)%m;
const T=x=>x%2n===0n?x/2n:(3n*x+1n)/2n;
function orbit(x,k){let word='';for(let i=0;i<k;i++){word+=String(x%2n);x=T(x);}return [x,word];}
let inv=0n;for(let i=0n;i<H;i++)if(mod(i*P,H)===1n){inv=i;break;}
assert(inv>0n);
let tested=0,integral=0,rows=[];
function visit(word,b,u,p){
  const remaining=L-word.length;
  if(b>B||b+remaining<B)return;
  if(remaining===0){
    tested++;
    const delta=u-P*17192n;
    if(delta%C!==0n)return;
    integral++;
    const r=mod(delta/C*inv,H);
    const n=4527n+5184n*r, y=17192n+C*r;
    assert.equal((P*y-u)%A,0n);
    const m=(P*y-u)/A;
    assert(m>0n&&m<n);
    assert.deepEqual(orbit(n,6),[y,'111101']);
    assert.deepEqual(orbit(m,L),[y,word]);
    const dn=5184n*H;
    assert.equal(dn%64n,0n);assert.equal(dn/64n*243n,A);
    assert(dn>P);
    rows.push({r:Number(r),n:Number(n),m:Number(m),word,old:r%243n===97n});
    return;
  }
  visit(word+'0',b,u,p*2n);
  visit(word+'1',b+1,3n*u+p,p*2n);
}
visit('',0,0n,1n);
rows.sort((a,b)=>a.r-b.r||a.word.localeCompare(b.word));
assert.equal(tested,245157);assert.equal(integral,10);
assert.equal(rows.filter(x=>!x.old).length,6);
assert.deepEqual(rows.filter(x=>!x.old).map(x=>x.r),[537,670,718,803,1564,1636]);
console.log('words='+tested+'; compatible='+integral+'; old='+rows.filter(x=>x.old).length+'; further='+rows.filter(x=>!x.old).length);
console.log('r,n,m,word,previous_class');
for(const x of rows)console.log([x.r,x.n,x.m,x.word,x.old?1:0].join(','));
