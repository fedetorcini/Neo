/* NEO · La memoria del cauce
   Guion y estado serializable. Los índices de capítulos y opciones empiezan en cero.
   En las opciones: texto, desenlace, postura, afinidad con el interlocutor, gotas.
   Posturas: 0 testimonio público, 1 intimidad, 2 custodia, 3 libertad del río.
*/
(() => {
  'use strict';
  const data = window.CAMPAIGN;
  const {lore,endings,rescue,medal} = data;
  const chapters = data.chapters.map(c=>({...c,main:[],side:[],personal:[]}));
  const byId = new Map(), chains = [];
  const own = (o,k) => Object.prototype.hasOwnProperty.call(o,k);
  for(const entry of data.quests) {
    const q = {...entry,lines:entry.lines.map(l=>[l.who,l.text,l.face])};
    byId.set(q.id,q);
    chapters[q.chapter][q.kind].push(q);
    if(q.chain) (chains[q.chain-1] ||= []).push(q);
  }
  function init() {
    return {done:{}, pending:{}, bonds:{}, votes:[0,0,0,0], closed:{}};
  }
  const finished = (s,q) => own(s.done,q.id);
  function available(s,i) {
    const c = chapters[i];
    if (!c || s.closed[i]) return [];
    const next = c.main.find(q => !finished(s,q));
    return [next, ...c.side, ...c.personal].filter(q =>
      q && !finished(s,q) && (!q.requires || own(s.done,q.requires)));
  }
  function ready(s,i) {
    return !!chapters[i] && chapters[i].main.every(q => finished(s,q));
  }
  function seen(s,q) {
    if ((q.id === 's11' || q.id === 's12') && !s.closed[0] && !finished(s,q) && !s.pending[q.id]) s.pending[q.id] = true;
  }
  const weights = q => q.weight;
  function winner(votes,preferred) {
    const highest = Math.max(...votes);
    return votes[preferred] === highest ? preferred : votes.indexOf(highest);
  }
  function lines(s,q) {
    if (s.pending[q.id] && !finished(s,q)) {
      // Al abrir un diálogo por primera vez la interfaz puede haber llamado ya a seen().
      if (s.pending[q.id] === 'later') return [[q.who,q.resume,q.id==='s11'?3:2]];
    }
    const before = [];
    for (const {id,who,a,b} of q.echoes) {
      const t = [a,b][s.done[id]];
      if (t) before.push([who,t,0]);
    }
    if (q.who !== 1 && (s.bonds[q.who] || 0) >= 4) {
      const trusted = data.trusted.find(t=>t.who===q.who);
      if(trusted) before.push([q.who,trusted.text,1]);
    }
    if (q.id === 'm93') {
      const lead = winner(s.votes);
      const names = data.wheelNames;
      const possible = s.votes.map((v,i) => v + 8 >= s.votes[lead] ? names[i] : '').filter(Boolean);
      before.push([36,data.wheel.replace('{0}',names[lead]).replace('{1}',possible.join(' / ')),0]);
    }
    return [...before, ...q.lines];
  }
  function choose(s,q,k) {
    if (!Number.isInteger(k) || !q.choices[k] || !available(s,q.chapter).some(x => x.id === q.id)) return null;
    const choice = q.choices[k];
    if (choice.defer) {
      s.pending[q.id] = 'later';
      return choice.result;
    }
    delete s.pending[q.id];
    s.done[q.id] = k;
    s.bonds[q.who] = (s.bonds[q.who] || 0) + choice.bond;
    if (choice.vote >= 0) s.votes[choice.vote] += weights(q);
    if (q.id === 'm93' && winner(s.votes,k) !== k) return data.resistance;
    return choice.result;
  }
  function close(s,i) {
    if (s.closed[i]) return s.closed[i].slice();
    if (!ready(s,i)) return [];
    if (i === 0) {
      for (const id of ['s11','s12']) {
        if (s.pending[id] && !own(s.done,id)) {
          const who = byId.get(id).who;
          s.done[id] = 1;
          s.bonds[who] = (s.bonds[who] || 0) - 2;
          delete s.pending[id];
        }
      }
      s.closed[0] = [rescue[s.done.s11 ?? 2], medal[s.done.s12 ?? 2]];
    } else {
      s.closed[i] = [chapters[i].departures[s.done['m'+(i+1)+'3']]];
    }
    return s.closed[i].slice();
  }
  function ending(s) {
    const id = winner(s.votes,s.done.m93);
    const epilogue = [];
    for(const entry of data.epilogues) {
      const text = entry.texts[s.done[entry.id] ?? 2];
      if(text) epilogue.push(text);
    }
    for(const chain of chains) {
      const last = chain.at(-1);
      if(finished(s,last)) epilogue.push(last.choices[s.done[last.id]].result);
    }
    if((s.bonds[6] || 0) >= 4) epilogue.push(data.nilo);
    epilogue.push(data.last);
    return {...endings[id],epilogue};
  }
  window.STORY = {chapters, endings, chains, lore, init, available, ready, seen, lines, choose, close, ending};
})();
