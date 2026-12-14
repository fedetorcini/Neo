'use strict';
(function (root) {
  const maxLevel = 60;
  const clamp = (n, min, max) => Math.max(min, Math.min(max, Math.trunc(n) || 0));
  const unit = id => root.RPG.units.find(entry => entry.id === id) || null;
  const required = level => level >= maxLevel ? 0 : 40 + 5 * clamp(level, 1, maxLevel);

  function create(id, level = 1, bond = 0, xp = 0) {
    level = clamp(level, 1, maxLevel);
    xp = clamp(xp, 0, 2147483647);
    while (level < maxLevel && xp >= required(level)) {
      xp -= required(level++);
    }
    return {id, level, bond: clamp(bond, 0, 100), xp: level === maxLevel ? 0 : xp};
  }

  function train(member, xp, bond = 0) {
    return create(member.id, member.level, member.bond + clamp(bond, 0, 100),
      member.xp + clamp(xp, 0, 2147483647));
  }

  function canEvolve(member, item = '') {
    const species = unit(member.id);
    return !!species && species.evolves > 0 && member.level >= species.evolutionLevel &&
      (!species.evolutionItem || species.evolutionItem === item);
  }

  function evolve(member, item = '') {
    return {...member, id: canEvolve(member, item) ? unit(member.id).evolves : member.id};
  }

  function stats(member) {
    const species = unit(member.id);
    const level = clamp(member.level, 1, maxLevel);
    const factor = (100 + Math.floor((level - 1) * 10 / 3)) *
      (100 + Math.floor(clamp(member.bond, 0, 100) / 10));
    const scale = base => Math.floor((base * factor + 5000) / 10000);
    return {hp: scale(species.hp), attack: scale(species.attack),
      defense: scale(species.defense), speed: scale(species.speed)};
  }

  function learned(member) {
    return unit(member.id).skills.filter(skill => skill.level <= member.level);
  }

  // Tres ventajas y tres resistencias por tipo. En parejas se compensan antes de aplicar el factor.
  const advantages = {
    Planta: 'Agua Roca Tierra', Agua: 'Fuego Tierra Roca', Fuego: 'Planta Hielo Bicho',
    Roca: 'Fuego Volador Bicho', Bicho: 'Planta Psíquico Siniestro', Lucha: 'Acero Normal Roca',
    Volador: 'Lucha Planta Bicho', Hielo: 'Volador Fantasma Tierra', Tierra: 'Eléctrico Acero Veneno',
    Eléctrico: 'Agua Volador Acero', Acero: 'Hielo Hada Normal', Hada: 'Dragón Lucha Siniestro',
    Dragón: 'Fuego Agua Eléctrico', Normal: 'Fantasma Hada Eléctrico', Fantasma: 'Psíquico Dragón Veneno',
    Psíquico: 'Veneno Lucha Normal', Veneno: 'Hada Hielo Siniestro', Siniestro: 'Fantasma Psíquico Dragón'
  };
  function matchup(attackerType, defenderType) {
    let score = 0;
    for (const a of attackerType.split(/\s*\/\s*/)) {
      for (const d of defenderType.split(/\s*\/\s*/)) {
        if (advantages[a]?.split(' ').includes(d)) score++;
        if (advantages[d]?.split(' ').includes(a)) score--;
      }
    }
    return score > 0 ? 125 : score < 0 ? 80 : 100;
  }

  root.GROWTH = Object.freeze({unit, create, train, required, canEvolve, evolve, stats, learned, matchup, maxLevel});
})(window);
