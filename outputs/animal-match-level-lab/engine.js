(function(root){
'use strict';
const dirs=[[0,1],[0,-1],[-1,0],[1,0]], clone=x=>JSON.parse(JSON.stringify(x));
function board(level){return {cols:level.columns,rows:level.rows,designed:level.useDesignedBoardRules!==0,voids:level.cells.map(c=>!!c.empty),cells:level.cells.map((c,i)=>c.empty?null:{id:c.animalID,state:c.state,uid:i})};}
function point(b,i){return [i%b.cols,Math.floor(i/b.cols)];}
function inside(b,x,y){return x>=0&&x<b.cols&&y>=0&&y<b.rows;}
function at(b,x,y){return inside(b,x,y)?b.cells[x+y*b.cols]:null;}
function empty(b,x,y){const c=at(b,x,y);return !c||c.state===2;}
function selectable(c){return c&&c.state!==2&&c.state!==3;}
function line(b,x1,y1,x2,y2){if(x1===x2&&y1===y2)return true;if(x1===x2){const s=y1<y2?1:-1;for(let y=y1+s;y!==y2;y+=s)if(!empty(b,x1,y))return false;return true;}if(y1===y2){const s=x1<x2?1:-1;for(let x=x1+s;x!==x2;x+=s)if(!empty(b,x,y1))return false;return true;}return false;}
function compress(p){const out=[];for(const q of p){const n=out.length;if(n&&out[n-1][0]===q[0]&&out[n-1][1]===q[1])continue;if(n>1&&((out[n-2][0]===q[0]&&out[n-1][0]===q[0])||(out[n-2][1]===q[1]&&out[n-1][1]===q[1])))out[n-1]=q;else out.push(q);}return out;}
function path(b,i,j){if(i===j||!b.cells[i]||!b.cells[j])return null;const a=b.cells[i],c=b.cells[j];if(!selectable(a)||!selectable(c)||a.id!==c.id||(b.designed&&a.state===1&&c.state===1))return null;
 const [x1,y1]=point(b,i),[x2,y2]=point(b,j),first=[x1,y1],last=[x2,y2];
 if((x1===x2||y1===y2)&&line(b,x1,y1,x2,y2))return [first,last];
 if(empty(b,x1,y2)&&line(b,x1,y1,x1,y2)&&line(b,x1,y2,x2,y2))return compress([first,[x1,y2],last]);
 if(empty(b,x2,y1)&&line(b,x1,y1,x2,y1)&&line(b,x2,y1,x2,y2))return compress([first,[x2,y1],last]);
 for(const s of [1,-1])for(let x=x1+s;x>=-1&&x<=b.cols;x+=s){if(!empty(b,x,y1))break;if(empty(b,x,y2)&&line(b,x,y1,x,y2)&&line(b,x,y2,x2,y2))return compress([first,[x,y1],[x,y2],last]);}
 for(const s of [1,-1])for(let y=y1+s;y>=-1&&y<=b.rows;y+=s){if(!empty(b,x1,y))break;if(empty(b,x2,y)&&line(b,x1,y,x2,y)&&line(b,x2,y,x2,y2))return compress([first,[x1,y],[x2,y],last]);}
 return null;
}
function pairs(b){const result=[];for(let i=0;i<b.cells.length;i++){const a=b.cells[i];if(!selectable(a))continue;for(let j=i+1;j<b.cells.length;j++){if(!selectable(b.cells[j])||a.id!==b.cells[j].id)continue;const p=path(b,i,j);if(p)result.push({a:i,b:j,path:p,turns:p.length-2});}}return result;}
function gravity(b,g){const moves=[];if(!g)return moves;const vertical=g===1||g===2,reverse=g===1||g===4,length=vertical?b.rows:b.cols,lanes=vertical?b.cols:b.rows,step=reverse?-1:1,start=reverse?length-1:0;
 for(let lane=0;lane<lanes;lane++){let target=start;for(let k=start;k>=0&&k<length;k+=step){const from=vertical?lane+k*b.cols:k+lane*b.cols,c=b.cells[from];if(b.voids[from]){target=k+step;continue;}if(!c)continue;if(c.state===3||(!b.designed&&c.state===1)){target=k+step;continue;}if(k!==target){const to=vertical?lane+target*b.cols:target+lane*b.cols;b.cells[to]=c;b.cells[from]=null;moves.push({from,to,uid:c.uid});}target+=step;}}return moves;
}
function removePair(b,a,j){const removed=[],water=[],soil=[];for(const i of [a,j]){const c=b.cells[i];if(c.state===1){c.state=0;water.push(i);}else{b.cells[i]=null;removed.push(i);}}
 for(const i of b.designed?removed:[a,j]){const [x,y]=point(b,i);for(const [dx,dy]of dirs){const c=at(b,x+dx,y+dy);if(c&&c.state===3){c.state=0;soil.push(x+dx+(y+dy)*b.cols);}}}return {removed,water,soil};
}
function findAuto(b,moves){for(const m of moves){const i=b.cells.findIndex(c=>c&&c.uid===m.uid);if(i<0)continue;const c=b.cells[i];if(!selectable(c))continue;const[x,y]=point(b,i);for(const[dx,dy]of dirs){if(!inside(b,x+dx,y+dy))continue;const j=x+dx+(y+dy)*b.cols,n=b.cells[j];if(!selectable(n)||n.id!==c.id)continue;if(b.designed&&(c.state===1||n.state===1))continue;const p=path(b,i,j);if(p)return {a:i,b:j,path:p,turns:p.length-2};}}return null;}
function simulate(input,pair,g,withAuto=true){let b=clone(input),next={...pair},events=0,water=0,soil=0;const stages=[{label:'Trước nối',board:clone(b),path:next.path,pair:[next.a,next.b],kind:'before'}];
 while(next&&events<512){events++;const action=removePair(b,next.a,next.b);water+=action.water.length;soil+=action.soil.length;stages.push({label:events===1?'Sau nối và mở cản':`Sau tự nối ${events-1}`,board:clone(b),kind:events===1?'match':'auto',action});const moves=gravity(b,g);if(moves.length)stages.push({label:events===1?'Sau trọng lực':`Trọng lực sau tự nối ${events-1}`,board:clone(b),kind:'gravity',moves});next=withAuto?findAuto(b,moves):null;if(next)stages[stages.length-1].path=next.path;}
 return {board:b,stages,events,auto:events-1,water,soil};
}
function metrics(b,g){const ps=pairs(b),counts={},waters={};let N=0,W=0,D=0;for(const c of b.cells){if(!c)continue;N++;counts[c.id]=(counts[c.id]||0)+1;if(c.state===1){W++;waters[c.id]=(waters[c.id]||0)+1;}if(c.state===3)D++;}
 let shifted=0,turns=0;for(const p of ps){turns+=p.turns;const next=clone(b);removePair(next,p.a,p.b);const remaining=next.cells.filter(c=>c&&c.state!==3).length;const moved=gravity(next,g);shifted+=remaining?moved.length/remaining:0;}
 return {N,W,D,K:Object.keys(counts).length,P:N/2,M:(N+W)/2,L:ps.length,angle:ps.length?turns/ps.length:0,shift:ps.length?shifted/ps.length:0,counts,waters,pairs:ps};
}
function active(level,source){return source==='excel'&&level.excel?{timer:level.excel.timer,gravity:level.excel.gravity,challenge:clone(level.excel.challenge)}:{timer:level.timeLimit,gravity:level.gravity,challenge:clone(level.challenge)};}
const clamp=(v,a=0,b=100)=>Math.max(a,Math.min(b,v));
function difficulty(m,cfg,model,role){const p=model.parameters,w=model.weights,read=(k)=>Number(p[String(k)]),P=m.P;
 const S=[clamp((P-read(16))/read(17)*100),clamp((m.K-read(18))/read(19)*100),clamp((1-m.L/read(20))*100),P?100*(read(11)*Math.min(1,m.W/(read(14)*P))+read(12)*Math.min(1,m.D/(read(15)*P))+read(13)*(cfg.gravity?1:0)*Math.min(1,m.D/(read(15)*P))):0,100*m.angle/2,100*m.shift];
 const B=S.reduce((sum,v,i)=>sum+v*w[i],0),Tref=read(21)*m.M+read(22)*m.K+read(23)*m.W+read(24)*m.D+read(25)*m.M*m.shift+read(26)/Math.max(1,m.L),pressure=100*Tref/cfg.timer;S.push(pressure);
 let goal=Number(cfg.challenge.goal);if(!goal)goal=m.W&&m.D?3:m.W?1:m.D?2:4;
 const missing=(goal===1&&!m.W)||(goal===2&&!m.D)||(goal===3&&!m.W&&!m.D);const actualGoal=missing?4:goal;
 const q=actualGoal===4?cfg.challenge.comboTarget-1:actualGoal===1?m.W:actualGoal===2?m.D:m.W+m.D,H=cfg.challenge.turnLimit,P2=100*Tref/(cfg.timer*(1-cfg.challenge.timeRemainingFraction));
 const target=model.roles[role]??55,raw=100*Tref/target,suggested=clamp(Math.round(raw/read(29))*read(29),read(27),read(28));
 return {S,B,Tref,P1:pressure,P2,q,H,goal:actualGoal,goalFallback:missing,D1:B+w[6]*pressure,D2:B+w[6]*P2,D3:B+w[6]*P2*(1+q/H),target,raw,suggested,silverSeconds:cfg.timer*cfg.challenge.timeRemainingFraction};
}
function warnings(b,m){const out=[];if(!m.N)out.push({type:'info',text:'Bàn đã dọn hết.'});else if(!m.L)out.push({type:'danger',text:'Trạng thái hiện tại không còn cặp hợp lệ (No More Moves).'});
 for(const [id,n]of Object.entries(m.counts)){if((n-(m.waters[id]||0))%2)out.push({type:'danger',text:`A${Number(id)+1}: số thú trừ số nước đang lẻ; không đạt điều kiện đếm cần thiết.`});if(m.waters[id]){const normal=b.cells.filter(c=>c&&c.id===Number(id)&&c.state===0).length,dirt=b.cells.filter(c=>c&&c.id===Number(id)&&c.state===3).length;if(!normal)out.push({type:dirt?'warn':'danger',text:`A${Number(id)+1}: còn nước nhưng không có thú thường tự do${dirt?'; đối tượng còn trong đất, cần xem thứ tự mở.':'; không còn đối tượng mở nước.'}`});}}
 if(m.D){const candidates=new Set();for(const p of m.pairs)for(const i of [p.a,p.b]){if(b.cells[i].state!==0)continue;const[x,y]=point(b,i);for(const [dx,dy]of dirs){if(at(b,x+dx,y+dy)?.state===3)candidates.add(x+dx+(y+dy)*b.cols);}}if(candidates.size<m.D)out.push({type:'warn',text:`${m.D-candidates.size}/${m.D} ô đất chưa có cặp mở ngay. Đây là cảnh báo trạng thái, chưa chứng minh bị kẹt vĩnh viễn.`});}
 return out;
}
function validate(levels,icons=16){if(!Array.isArray(levels)||!levels.length||levels.length>200)throw Error('Cần danh sách 1–200 level.');const ids=new Set();for(const l of levels){if(l.id){if(ids.has(String(l.id)))throw Error('ID level bị trùng.');ids.add(String(l.id));}if(!Number.isInteger(l.rows)||!Number.isInteger(l.columns)||l.rows<2||l.rows>20||l.columns<2||l.columns>20)throw Error('Kích thước cần trong 2–20.');if(!Array.isArray(l.cells)||l.cells.length!==l.rows*l.columns)throw Error('Số ô không khớp hàng × cột.');if(![0,1,2,3,4].includes(l.gravity))throw Error('Hướng trọng lực không hợp lệ.');if(!(l.timeLimit>0&&l.timeLimit<=36000))throw Error('Timer không hợp lệ.');for(const c of l.cells)if(!c||(!c.empty&&(!Number.isInteger(c.animalID)||c.animalID<0||c.animalID>=icons||![0,1,3].includes(c.state))))throw Error('ID thú hoặc trạng thái ô không hợp lệ.');const ch=l.challenge;if(!ch||!(ch.timeRemainingFraction>=0&&ch.timeRemainingFraction<1)||!Number.isInteger(ch.turnLimit)||ch.turnLimit<1||!Number.isInteger(ch.comboTarget)||ch.comboTarget<2||![0,1,2,3,4].includes(ch.goal))throw Error('Điều kiện huy hiệu không hợp lệ.');}return true;}
function parseAsset(text){const chunks=text.replace(/\r/g,'').split(/^  - id: /m).slice(1),levels=[];for(const chunk of chunks){const lines=chunk.split('\n'),l={id:lines[0].trim(),challenge:{},cells:[]};let cells=false,ch=false,c=null;for(const line of lines.slice(1)){if(line.trim()==='cells:'){cells=true;continue;}let m;if(cells){if((m=line.match(/^    - empty: (\d+)/))){c={empty:m[1]==='1',animalID:0,state:0};l.cells.push(c);}else if(c&&(m=line.match(/^      (animalID|state): (\d+)/)))c[m[1]]=+m[2];}else if(line.trim()==='challenge:')ch=true;else if(ch&&(m=line.match(/^      (\w+): (.*)/)))l.challenge[m[1]]=Number(m[2]);else if((m=line.match(/^    (\w+): (.*)/))){ch=false;const num=Number(m[2]);l[m[1]]=m[2].trim()!==''&&Number.isFinite(num)?num:m[2].replace(/^"|"$/g,'');}}l.number=levels.length+1;levels.push(l);}validate(levels);return levels;}
const api={board,point,path,pairs,gravity,removePair,simulate,metrics,active,difficulty,warnings,validate,parseAsset,clone};root.AMLabEngine=api;if(typeof module!=='undefined')module.exports=api;
})(globalThis);
