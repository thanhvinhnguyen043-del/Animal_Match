'use strict';
const fs=require('fs'),assert=require('assert/strict'),E=require('./engine.js');
const pack=JSON.parse(fs.readFileSync(__dirname+'/data.json','utf8'));
const report={levels:pack.levels.length,referenceComparisons:0,maxReferenceError:0,pathComparisons:0,openingSimulations:0,fixtures:0};
function close(a,b,label){const err=Math.abs(a-b);assert(err<1e-6,`${label}: ${a} != ${b}`);report.referenceComparisons++;report.maxReferenceError=Math.max(err,report.maxReferenceError);}
// Independent directional breadth-first search; it does not use engine line/corner scans.
function bfs(b,a,z){const c=b.cells[a],d=b.cells[z];if(!c||!d||c.state===3||d.state===3||c.state===2||d.state===2||c.id!==d.id||(b.designed&&c.state===1&&d.state===1))return null;
 const width=b.cols+2,height=b.rows+2,ds=[[1,0],[-1,0],[0,1],[0,-1]],ax=a%b.cols+1,ay=Math.floor(a/b.cols)+1,zx=z%b.cols+1,zy=Math.floor(z/b.cols)+1;
 const best=new Map(),q=[];for(let dir=0;dir<4;dir++)q.push([ax,ay,dir,0]);let result=Infinity;
 while(q.length){const[x,y,dir,t]=q.shift();for(let nd=0;nd<4;nd++){const nt=t+(nd!==dir?1:0);if(nt>2||nt>=result)continue;const nx=x+ds[nd][0],ny=y+ds[nd][1];if(nx<0||ny<0||nx>=width||ny>=height)continue;if(nx===zx&&ny===zy){result=nt;continue;}const i=nx-1+(ny-1)*b.cols;if(nx>0&&ny>0&&nx<=b.cols&&ny<=b.rows&&b.cells[i]&&b.cells[i].state!==2)continue;const k=`${nx},${ny},${nd}`;if(best.has(k)&&best.get(k)<=nt)continue;best.set(k,nt);q.push([nx,ny,nd,nt]);}}
 return Number.isFinite(result)?result:null;
}
for(const l of pack.levels){const b=E.board(l),m=E.metrics(b,l.excel.gravity),s=E.difficulty(m,E.active(l,'excel'),pack,l.role);for(const k of ['L','angle','shift'])close(m[k],l.reference[k],`Lv${l.number} ${k}`);for(const k of ['B','Tref','D1','D2','D3'])close(s[k],l.reference[k],`Lv${l.number} ${k}`);
 assert(s.D1<=s.D2&&s.D2<=s.D3);for(let i=0;i<b.cells.length;i++)for(let j=i+1;j<b.cells.length;j++){if(!b.cells[i]||!b.cells[j]||b.cells[i].id!==b.cells[j].id)continue;const p=E.path(b,i,j),other=bfs(b,i,j);assert.equal(p?p.length-2:null,other,`Lv${l.number}, pair ${i},${j}`);report.pathComparisons++;}
 for(const p of m.pairs){const frozen=JSON.stringify(b),sim=E.simulate(b,p,l.gravity);assert.equal(JSON.stringify(b),frozen,'Simulation mutated initial design');assert(sim.events>=1&&sim.events<512);assert.equal(sim.board.cells.filter(Boolean).length,m.N-2*sim.events+sim.water);assert.equal(new Set(sim.board.cells.filter(Boolean).map(c=>c.uid)).size,sim.board.cells.filter(Boolean).length);assert.equal(sim.board.cells.filter(c=>c?.state===1).length,m.W-sim.water);assert.equal(sim.board.cells.filter(c=>c?.state===3).length,m.D-sim.soil);for(let i=0;i<b.cells.length;i++)if(b.voids[i])assert.equal(sim.board.cells[i],null);report.openingSimulations++;}
 const cfg=E.active(l,'excel'),fast=E.clone(cfg);fast.timer*=.8;const f=E.difficulty(m,fast,pack,l.role);assert(f.D1>s.D1&&f.D2>s.D2&&f.D3>s.D3);const roomy=E.clone(cfg);roomy.challenge.turnLimit*=2;const r=E.difficulty(m,roomy,pack,l.role);assert.equal(r.D1,s.D1);assert.equal(r.D2,s.D2);assert(r.D3<=s.D3);
}
function board(cols,rows,entries,voids=[]){return {cols,rows,designed:true,voids:Array.from({length:cols*rows},(_,i)=>voids.includes(i)),cells:Array.from({length:cols*rows},(_,i)=>entries[i]?{id:entries[i][0],state:entries[i][1]||0,uid:i}:null)};}
{
 const b=board(3,2,{0:[0,1],1:[0],3:[1,3],4:[2,3]});const p=E.path(b,0,1);assert(p);const r=E.simulate(b,{a:0,b:1,path:p},0);assert.equal(r.board.cells[0].state,0);assert.equal(r.board.cells[1],null);assert.equal(r.board.cells[3].state,3,'Surviving water must not open neighboring soil');assert.equal(r.board.cells[4].state,0);assert.equal(r.water,1);assert.equal(r.soil,1);report.fixtures++;
}
{
 const b=board(2,2,{0:[0,1],1:[0,1]});assert.equal(E.path(b,0,1),null);report.fixtures++;
}
{
 const b=board(1,6,{0:[0],3:[1],5:[2,3]},[2]);const moves=E.gravity(b,1);assert.equal(b.cells[1].uid,0);assert.equal(b.cells[4].uid,3);assert.equal(b.cells[5].state,3);assert.equal(b.cells[2],null);assert.equal(moves.length,2);report.fixtures++;
}
{
 const b=board(2,3,{0:[1],1:[1],2:[0],3:[0]});const p={a:2,b:3,path:E.path(b,2,3)};const r=E.simulate(b,p,1);assert.equal(r.auto,1);assert.equal(r.board.cells.filter(Boolean).length,0);const plain=E.simulate(b,p,1,false);assert.equal(plain.auto,0);assert.equal(plain.board.cells.filter(Boolean).length,2);report.fixtures++;
}
{
 const b=board(2,3,{0:[1,1],1:[1],2:[0],3:[0]});const r=E.simulate(b,{a:2,b:3,path:E.path(b,2,3)},1);assert.equal(r.auto,0,'Water cannot participate in auto chain');report.fixtures++;
}
{
 const b=board(3,2,{0:[1],1:[1],3:[0],4:[0]});const r=E.simulate(b,{a:3,b:4,path:E.path(b,3,4)},0);assert.equal(r.auto,0,'Pre-existing adjacency alone cannot auto-match');report.fixtures++;
}
const asset=fs.readFileSync('Assets/Resources/LevelDatabase.asset','utf8'),parsed=E.parseAsset(asset);assert.equal(parsed.length,50);for(let i=0;i<50;i++)assert.deepEqual(E.board(parsed[i]),E.board(pack.levels[i]));report.assetImport='50 layouts identical';
const sha=require('crypto').createHash('sha256').update(asset).digest('hex');assert.equal(sha,pack.source.assetSha256);report.unityAssetUnchanged=true;
fs.writeFileSync(__dirname+'/verification.json',JSON.stringify(report,null,2));console.log(JSON.stringify(report,null,2));
