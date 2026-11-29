"use strict";
function run(){
const lists=[[243,18,[68]],[2187,21,[91,357,719,743,1166,1202,1879]],[6561,23,[296,314,421,490,820,1086,1229,1895,1931,2338,2365,2471,2525,2737,2764,3003,3030,3039,3305,3571,3635,3643,3661,3776,3794,3812,3839,3875,4042,4060,4308,4326,4513,4646,4912,5135,5178,5552,5579,5846,6519]]];
const chk=(a,s)=>{if(!a)throw Error(s)};
const step=([a,b])=>{chk(b%2n===0n,"nonfixed parity");return a%2n===0n?[a/2n,b/2n]:[(3n*a+1n)/2n,3n*b/2n]};
const cert=[], seen=new Set(),hist={};let calls=0;
for(const [mod,lim,rs] of lists) for(const r of rs){
 for(let j=r;j<6561;j+=mod){chk(!seen.has(j),"overlap");seen.add(j)}
 chk(r%9!==0,"multiple of nine");
 const x=[27n+10368n*BigInt(r),10368n*BigInt(mod)];let y=x;for(let j=0;j<4;j++)y=step(y);
 function search(a,b,w){calls++;if(w.length&&a>0n&&a<x[0]&&b<x[1])return {a,b,w};if(w.length===lim)return null;return search(2n*a,2n*b,"0"+w)||((2n*a-1n)%3n===0n&&2n*b%3n===0n&&((2n*a-1n)/3n)%2n===1n&&(2n*b/3n)%2n===0n?search((2n*a-1n)/3n,2n*b/3n,"1"+w):null)}
 const q=search(...y,"");chk(q,"missing witness "+r);let z=[q.a,q.b];for(const bit of q.w){chk(Number(z[0]%2n)===Number(bit),"word");z=step(z)}chk(z[0]===y[0]&&z[1]===y[1],"affine equality");hist[q.w.length]=(hist[q.w.length]||0)+1;cert.push([mod,r,q.w,q.a.toString(),q.b.toString()]);
}
const P=h=>{let v=2+729*h,s=0;while(v%2===0){v/=2;s++}return v%4===(s%2===0?1:3)};
const extra=h=>h%16===1||[16,25,29].includes(h%64);
let count=0;for(let h=0;h<2**20;h++){chk(!(P(h)&&extra(h)),"overlap dyadic");if(P(h)||extra(h))count++}
const desc=[];for(let r=0;r<128;r++){let x=[27n+10368n*BigInt(r),10368n*128n],v=x;for(let j=1;j<=14;j++){v=step(v);let a=v[0]-x[0],b=v[1]-x[1];if(b<0n&&a+b<0n){desc.push([r,j]);break}chk(b>=0n&&a+b>=0n,"nonuniform descent threshold");}}
const outside=desc.filter(([r])=>r%16!==1&&!Array.from({length:64},(_,t)=>P(r+128*t)).every(Boolean));
for(const [r] of desc){if(extra(r))continue;let v=2+729*r,s=0;while(v%2===0){v/=2;s++}chk(s<=5&&P(r),"P not fixed modulo128");}
chk(64n*6561n*32263n===(64n*6561n-25n*(6561n-89n))*52488n,"fraction");
chk(seen.size===89,"union size");
for(let h=0;h<5000*288;h+=288)chk(!P(h)&&!extra(h)&&!seen.has(h%6561),"avoidance");
return {cylinders:cert.length,union:seen.size,hist,calls,dyadic:count,descent:desc,outside,cert};
}
console.log(JSON.stringify(run(),null,2));
