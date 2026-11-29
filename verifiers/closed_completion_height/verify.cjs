"use strict";
function replay(){
 const A=(c,d)=>[BigInt(c),BigInt(d)], add=(a,b)=>[a[0]+b[0],a[1]+b[1]], sub=(a,b)=>[a[0]-b[0],a[1]-b[1]],mul=(a,k)=>a.map(v=>v*BigInt(k));
 const div=(a,k)=>{k=BigInt(k);if(a.some(v=>v%k!==0n))throw Error("nonintegral affine pair");return a.map(v=>v/k)};
 const ge=(a,b)=>a[0]>=b[0]&&a[1]>=b[1],gt=(a,b)=>a[0]>b[0]&&a[1]>=b[1],eq=(a,b)=>a[0]===b[0]&&a[1]===b[1],check=(p,msg)=>{if(!p)throw Error(msg)},pow=(b,k)=>BigInt(b)**BigInt(k);
 const c=pow(4,28),d=pow(3,28);
 // Prefix states are affine in u=1+t, t>=0.
 const H=A(2n+6n*c,6n*c),at=(s,j,i)=>A(s+pow(2,j)*pow(3,29-i),pow(2,j)*pow(3,29-i));
 let nodes=0,roots=[];
 function prefix(s,j,i,word,states){
   nodes++; const w=at(s,j,i),path=[...states,w];
   if(i===29){const peaks=path.filter(a=>path.every(b=>ge(a,b)));check(peaks.length>0,"no uniform peak");roots.push({s,j,word,peak:peaks[0]});return;}
   for(const odd of [0,1]){if(odd&&s%3n!==2n)continue;const J=j+1,I=i+odd;if(pow(2,J)*d>2n*c*pow(3,I))continue;check(J<=58,"prefix depth");prefix(odd?(2n*s-1n)/3n:2n*s,J,I,word+(odd?"O":"E"),path);}
 }
 prefix(1n,0,0,"",[]);check(nodes===9210&&roots.length===12,"prefix census");
 const active=roots.filter(r=>gt(H,r.peak));check(active.length===7&&roots.every(r=>gt(H,r.peak)||ge(r.peak,H)),"prefix cap separation");
 const u=A(7543,13122),x=mul(u,d),cap=add(A(2,0),mul(u,6n*c));let count={expanded:0,cap:0,div3:0,maxDepth:0};
 function forest(w,depth){check(ge(w,x),"source floor");count.maxDepth=Math.max(count.maxDepth,depth);check(depth<=64,"unresolved depth guard");if(gt(w,cap)){count.cap++;return}check(gt(cap,w),"unresolved cap");check(w[1]%3n===0n,"unresolved residue");if(w[0]%3n===0n){count.div3++;return}count.expanded++;forest(mul(w,2),depth+1);if(w[0]%3n===2n)forest(div(sub(mul(w,2),A(1,0)),3),depth+1);}
 for(const r of active)forest(add(A(r.s,0),mul(u,pow(2,r.j))),0);
 check(count.expanded===37&&count.cap===15&&count.div3===9&&count.maxDepth===13,"forest census");
 // Attaining progression; every check is for all nonnegative parameters.
 const v=A(471322236493n,564859072962n),X=mul(v,d),Q=add(mul(X,3),A(1,0)),HH=add(A(2,0),mul(v,6n*c));
 check(v[0]%6561n===982n&&v[1]%6561n===0n&&v[0]%2n===1n&&v[1]%2n===0n,"progression");
 let z=sub(div(mul(add(A(1,0),mul(v,pow(2,57))),pow(2,25)),pow(3,24)),A(1,0));
 check(gt(z,A(0,0))&&gt(X,z)&&ge(add(mul(z,3),A(1,0)),mul(X,2)),"source band");
 const word="1".repeat(25)+"01".repeat(28)+"0";let w=z,peakAt=[];check(w[0]%2n===1n&&w[1]%2n===0n,"odd source");
 for(let i=0;i<word.length;i++){const odd=word[i]==="1";check(w[1]%2n===0n&&w[0]%2n===(odd?1n:0n),"parity");w=div(odd?add(mul(w,3),A(1,0)):w,2);check(ge(w,X)&&ge(HH,w),"floor or height");if(eq(w,HH))peakAt.push(i+1);if(i+1<word.length)check(gt(w,Q)||gt(Q,w),"early hit not excluded");}
 check(eq(w,Q)&&peakAt.includes(25)&&word.length===82,"attainment");
 return {prefixNodes:nodes,terminalPrefixes:roots.length,competitivePrefixes:active.length,forest:count,forestNodes:count.expanded+count.cap+count.div3,witnessSteps:word.length,peakAt};
}
console.log(JSON.stringify(replay(), null, 2));
