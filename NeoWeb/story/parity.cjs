// Recorrer cuatro partidas de referencia con todas las misiones habilitadas.
global.window = {CAMPAIGN: require('./campaign.json')};
require('./story.js');
const story=window.STORY;
const routes=[];
for(let target=0;target<4;target++){
  const s=story.init();
  const steps=[];
  const exits=[];
  story.chapters.forEach((chapter,i)=>{
    for(const q of [...chapter.side,...chapter.personal,...chapter.main]){
      story.seen(s,q);
      const lines=story.lines(s,q);
      const index=Math.max(0,q.choices.findIndex(c=>c.vote===target));
      const result=story.choose(s,q,index);
      steps.push({id:q.id,index,result,lines});
    }
    exits.push(story.close(s,i));
  });
  routes.push({steps,exits,ending:story.ending(s),votes:s.votes});
}
process.stdout.write(JSON.stringify(routes));
