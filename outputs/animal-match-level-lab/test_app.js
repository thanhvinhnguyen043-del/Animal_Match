'use strict';
// Exercise application event handlers in a minimal document harness. Visual checks are separate.
const fs=require('fs'),vm=require('vm'),assert=require('assert/strict');
const pack=JSON.parse(fs.readFileSync(__dirname+'/data.json','utf8')),nodes=new Map(),downloads=[],stored=new Map();
const context2d=new Proxy({}, {get(t,k){return t[k]||(t[k]=()=>{});}});
class Element{
 constructor(id=''){this.id=id;this.value='';this.textContent='';this.innerHTML='';this.dataset={};this.style={};this.hidden=false;this.disabled=false;this.classList={toggle(){}};}
 setAttribute(){} click(){if(this.download)downloads.push({name:this.download,blob:blobs.get(this.href)});else this.onclick?.();}
 getContext(){return context2d;}getBoundingClientRect(){return {left:0,top:0,width:1000,height:this.height};}
}
const $=id=>{if(!nodes.has(id))nodes.set(id,new Element(id));return nodes.get(id);};
const nav=['workspace','curve','model'].map(t=>{const e=new Element();e.dataset.tab=t;return e;});
const blobs=new Map(),doc={getElementById:$,createElement:()=>new Element(),querySelectorAll(sel){if(sel==='nav button')return nav;if(sel==='.screen')return ['workspace','curve','model'].map($);if(sel==='.level-item')return [...$('levelList').innerHTML.matchAll(/data-i="(\d+)"/g)].map(m=>{const e=new Element();e.dataset.i=m[1];return e;});return [];}};
$('pack').textContent=JSON.stringify(pack);$('filter').value='all';$('brushAnimal').value='0';$('brushState').value='0';
const sandbox={document:doc,localStorage:{getItem:k=>stored.get(k)||null,setItem:(k,v)=>stored.set(k,v)},Image:class{constructor(){this.complete=true;this.naturalWidth=144;}},setTimeout:()=>1,clearTimeout(){},Blob,URL:{createObjectURL:b=>{const id='blob:'+blobs.size;blobs.set(id,b);return id;},revokeObjectURL(){}},console};
vm.createContext(sandbox);vm.runInContext(fs.readFileSync(__dirname+'/engine.js','utf8'),sandbox);vm.runInContext(fs.readFileSync(__dirname+'/app.js','utf8'),sandbox);
const readScores=()=>[...$('comparison').innerHTML.matchAll(/<td><b>(.*?)<\/b><\/td>/g)].map(m=>Number(m[1].replace(/\./g,'').replace(',','.')));
async function run(){
 assert.equal($('timer').value,130);assert($('stats').innerHTML.includes('18,89'));
 $('source').value='excel';$('source').onchange();assert.equal($('timer').value,160);assert($('stats').innerHTML.includes('16,08'));
 const original=readScores();$('timer').value='120';$('timer').onchange();const faster=readScores();faster.forEach((v,i)=>assert(v>original[i]));assert(stored.size===1);
 $('undoBtn').onclick();assert.deepEqual(readScores(),original);assert.equal($('timer').value,160);
 $('timer').value='0';$('timer').onchange();assert($('paramError').textContent.length);assert.deepEqual(readScores(),original);
 $('timer').value='160';$('timer').onchange();
 $('pairSelect').value='0';$('pairSelect').onchange();assert.equal($('simulateBtn').disabled,false);$('simulateBtn').onclick();assert($('stageLabel').textContent.includes('1/2'));$('nextStage').onclick();assert($('boardStatus').textContent.includes('còn 46 thú'));assert.deepEqual(readScores(),original);
 $('continueBtn').onclick();assert($('stageLabel').textContent.includes('thử tiếp'));$('resetSim').onclick();assert($('boardStatus').textContent.includes('còn 48 thú'));
 $('modeEdit').onclick();$('brushState').value='1';$('board').onclick({clientX:157,clientY:113});assert($('warnings').innerHTML.includes('đang lẻ'));assert.equal($('simulateBtn').disabled,true);
 $('undoBtn').onclick();assert(!$('warnings').innerHTML.includes('đang lẻ'));$('restoreBtn').onclick();
 nav[1].onclick();assert.equal(($('curveRows').innerHTML.match(/data-level=/g)||[]).length,50);assert.equal(($('curveSvg').innerHTML.match(/<path /g)||[]).length,6);
 nav[2].onclick();assert($('formulaList').innerHTML.includes('S1'));assert($('sourceInfo').innerHTML.includes('50/50'));
 $('exportBtn').onclick();const out=JSON.parse(await downloads.at(-1).blob.text());assert.equal(out.levels.length,50);assert.equal(out.levels[0].timeLimit,160);assert(!out.levels[0].excel);assert(!out.levels[0].reference);
 $('csvBtn').onclick();assert((await downloads.at(-1).blob.text()).includes('D1'));
 $('fileInput').files=[{name:'round-trip.json',size:1000,text:async()=>JSON.stringify(out)}];await $('fileInput').onchange();await new Promise(r=>setImmediate(r));assert.equal($('timer').value,160);assert($('packBadge').textContent.includes('50'));assert.deepEqual(readScores(),original);
 const broken=structuredClone(out);broken.levels[1].id=broken.levels[0].id;$('fileInput').files=[{name:'invalid.json',size:1000,text:async()=>JSON.stringify(broken)}];await $('fileInput').onchange();await new Promise(r=>setImmediate(r));assert($('toast').textContent.includes('ID level bị trùng'));assert.equal($('timer').value,160);
 const asset=fs.readFileSync('Assets/Resources/LevelDatabase.asset','utf8');$('fileInput').files=[{name:'LevelDatabase.asset',size:asset.length,text:async()=>asset}];await $('fileInput').onchange();await new Promise(r=>setImmediate(r));assert.equal($('timer').value,130);assert.equal($('levelCount').textContent,50);
 const result={initialRender:true,sourceSwitch:true,timerAndUndo:true,invalidInput:true,simulationSteps:true,designScoresStayFixed:true,paintAndParity:true,curve50Levels:true,jsonRoundTrip:true,invalidImport:true,unityAssetImport:true};fs.writeFileSync(__dirname+'/verification_app.json',JSON.stringify(result,null,2));console.log(JSON.stringify(result,null,2));
}
run().catch(e=>{console.error(e);process.exitCode=1;});
