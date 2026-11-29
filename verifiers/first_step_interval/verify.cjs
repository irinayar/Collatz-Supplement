'use strict';
// Exact first-step interval arithmetic, finite orbit-union controls, and an affine pullback.
const check=(ok,msg)=>{if(!ok)throw Error(msg);};
const two=n=>1n<<BigInt(n), p3=n=>3n**BigInt(n), ceil=(a,b)=>(a+b-1n)/b;
const sum=a=>a.reduce((x,y)=>x+y,0n);
const M=2075n*two(60),Q=M/2n,D=70,k=64,b=36;
let live=[1n];
for(let j=1;j<=D;j++){
 const next=Array(j+1).fill(0n);
 for(let a=0;a<live.length;a++)for(let bit=0;bit<=1;bit++)if(p3(a+bit)>two(j))next[a+bit]+=live[a];
 live=next;
}
const ND=sum(live);
// Independently propagate all trailing-zero budgets in a single triangular table.
let SD=0n;
for(let s=1;2*s+1<=D;s++){
 let row=[1n];
 for(let j=1;j+1+2*s<=D;j++){
  const next=Array(j+1).fill(0n);
  for(let c=0;c<row.length;c++){
   next[c]+=row[c];
   if(two(2*s+j)<p3(c+1))SD+=row[c];else next[c+1]+=row[c];
  }row=next;
 }
}
let hn=0n,hd=1n;
for(let i=1;i<=D;i++){const a=p3(i),z=two(a.toString(2).length),n=BigInt(i)*z,d=2n*(z-a);if(n*hd>hn*d){hn=n;hd=d;}}
const a0=ceil(2n*M-1n,3n),PD=ceil(2n*M-a0,two(D))*ND;
let comb=1n,bt=0n;
for(let r=0;r<=k;r++){if(r>b)bt+=comb;comb=comb*BigInt(k-r)/BigInt(r+1);}
const Y=3n*M-1n;
const low=(p3(b)*Y*two(b)+(p3(b)-two(b))*two(k))/(two(k)*two(b));
const V=low+ceil(Q,two(k))*bt;
const cn=7317203770900429527703n,cd=193710244500000000000000n,bn=22467302370527n,bd=500000000000000n;
check((bn*p3(18)-2774179n*bd)*cd===cn*bd*p3(18),'constant subtraction');
const uncovered=Q-ceil(cn*Q,cd)-SD-BigInt(k)*PD-V;
check(ND===1241503538986719152n&&SD===37296787882593159n,'word counts');
check(hn<1799n*hd&&hn<M*hd,'height');
check(PD===3724510616960157456n&&V===214532258029274356242n,'interval terms');
check(uncovered===698034270932397418216n,'uncovered count');
// For p=log_3 2, p>6309/10000. The positive series of binary entropy
// deficit gives ln(2)(1-H(p)) >= 2d^2+(4/3)d^4+(32/15)d^6, d=p-1/2.
check(p3(6309)<two(10000),'p lower');
// ln2 = 2 sum (1/3)^(2i+1)/(2i+1). Four terms and geometric tail.
let lnN=0n,lnD=1n;
for(let i=0;i<4;i++){let d=BigInt(2*i+1)*p3(2*i+1);lnN=lnN*d+2n*lnD;lnD*=d;}
// tail <= 2/(9*3^9)/(1-1/9)=1/(4*3^9)
const tailD=4n*p3(9);lnN=lnN*tailD+lnD;lnD*=tailD;
check(lnN*10000n<6932n*lnD,'ln2 upper');
const dn=1309n,dd=10000n;
const entN=30n*dn**2n*dd**4n+20n*dn**4n*dd**2n+32n*dn**6n,entD=15n*dd**6n;
check(20n*entN*10000n>6932n*entD,'entropy margin');
check(31n**20n<2n*30n**20n,'geometric bound');
const pop=x=>{let s=0;while(x){x&=x-1;s++;}return s;};
let cases=0;
for(let n=1;n<=4;n++)for(let code=0;code<n**n;code++){
 let c=code,f=[];for(let i=0;i<n;i++){f.push(c%n);c=Math.floor(c/n);}
 const img=mask=>{let v=0;for(let i=0;i<n;i++)if(mask&(1<<i))v|=1<<f[i];return v;};
 for(let seed=0;seed<1<<n;seed++){
  let union=seed;while((union|img(union))!==union)union|=img(union);
  for(let J=0;J<1<<n;J++){let v=J;for(let t=0;t<=5;t++){
   check(pop(union&J)<=pop(v)+t*pop(seed),'orbit union');cases++;v=img(v);
  }}
 }
}
const x0=6207957767832752623n,step=1494186269970473680896n;
check(step===81n*two(64)&&x0%2n===1n&&(2n*x0+1n)%81n===0n,'pullback phase');
const m0=32n*(2n*x0+1n)/81n-1n,ms=64n*step/81n;
check(m0>0n&&m0<=x0-2n&&ms<step,'affine affordability');
// Verify the full affine trajectory (not just sample points).
let a=m0,s=ms,word='';for(let j=0;j<7;j++){check(s%2n===0n,'fixed parity');let odd=a%2n===1n;word+=odd?'1':'0';a=odd?(3n*a+1n)/2n:a/2n;s=odd?3n*s/2n:s/2n;}
check(a===(3n*x0+1n)/2n&&s===3n*step/2n,'affine meeting');
const x2=x0+2n*step,m2=m0+2n*ms;
check(x2===2994580497708780114415n&&x2>M&&x2<2n*M&&m2<M,'base member');
for(const [key,value] of Object.entries({M,Q,ND,SD,hn,hd,PD,V,uncovered,cases,word,x2,m2}))console.log(key+'='+value);
console.log('PASS');
