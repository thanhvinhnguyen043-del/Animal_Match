const sharp = require('C:/Program Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1209-1414-0_26.1209.1414.0_x64__3k8sg7r9htsxt/dependencies/node/node_modules/sharp');
const fs = require('fs');
fs.mkdirSync('Report Output/figures', {recursive:true});
sharp('C:/Users/ADMIN/Downloads/gemini-svg.svg').png().toFile('Report Output/figures/wireframes.png').then(()=>console.log('Rendered wireframe'));
