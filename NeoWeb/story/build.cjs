// file:// no admite fetch local. Empaquetar el mismo JSON que lee Unity.
const fs = require('node:fs');
const path = require('node:path');
const campaign = require('./campaign.json');
fs.writeFileSync(path.join(__dirname,'campaign.js'),
  '// Generado desde campaign.json mediante node story/build.cjs\nwindow.CAMPAIGN = ' +
  JSON.stringify(campaign) + ';\n');
