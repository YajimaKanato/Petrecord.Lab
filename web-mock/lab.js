'use strict';

const byId = id => document.getElementById(id);
const canvas = byId('dish');
const ctx = canvas.getContext('2d');
const center = 280;
const rim = 257;
const species = [
  { name:'ミント', color:'#74f2c8', radius:10, speed:16, cost:0,
    description:'自律分裂する基本種。アンバーの近くで融合する。' },
  { name:'アンバー', color:'#ffc36c', radius:12, speed:13, cost:0,
    description:'ミントと近くにいると融合し、新種を生む基本種。' },
  { name:'オルビス', color:'#aeb5ff', radius:16, speed:11, cost:8,
    description:'融合で生まれる。光量70%以上でルーメンを放出する。' },
  { name:'ルーメン', color:'#ff93c8', radius:13, speed:23, cost:14,
    description:'ミントを放出して増殖を支える。約45秒で消滅する。' },
];
const found = new Set([0, 1]);
const studied = new Set();
const hints = [
  null, null,
  { sources:[0, 1], text:'ミントとアンバーを隣り合う位置に投入。近傍状態が0.6秒続くと融合する。' },
  { sources:[2], text:'光量70%以上でオルビスを観測。条件の成立が5秒続くと発現する。' },
];
const cells = [];
const arrivals = [];
const bursts = [];
let contacts = new Map();
let balance = 0;
let charges = 3;
let chargeTime = 0;
let selected = null;
let elapsed = 0;
let nextId = 0;
let mode;
let focusSpecies;
const env = { temp:24, light:45, ph:7 };
const panel = byId('panel');

function log(message) {
  const line = document.createElement('li');
  const stamp = document.createElement('time');
  const minutes = Math.floor(elapsed / 60);
  const seconds = String(Math.floor(elapsed % 60)).padStart(2, '0');
  stamp.textContent = `${minutes}:${seconds}`;
  line.append(stamp, message);
  byId('log').prepend(line);
  if (byId('log').children.length > 3) byId('log').lastElementChild.remove();
}

function hud() {
  const research = byId('research');
  if (research) research.disabled = balance < 4;
  byId('balance').textContent = balance;
  byId('count').textContent = cells.length;
  byId('discovered').textContent = `${found.size} / ${species.length}`;
  byId('charge').textContent = `${charges} / 3`;
}

function spawn(type, x, y) {
  const limit = rim - species[type].radius - 4;
  const distance = Math.hypot(x - center, y - center);
  const scale = distance > limit ? limit / distance : 1;
  cells.push({
    id:nextId++, type, x:center + (x-center)*scale, y:center + (y-center)*scale,
    angle:Math.random()*2*Math.PI, phase:Math.random()*2*Math.PI, age:0, activity:0,
  });
  if (!found.has(type)) {
    found.add(type);
    log(`新種発見 · ${species[type].name}の直接投入を解放`);
    if (panel.open && mode !== 'environment') renderSpecies();
  }
  hud();
}

function react(type, x, y, reward, message) {
  balance += reward;
  bursts.push({x,y,color:species[type].color,age:0});
  log(`${message} · +${reward} ペトリン`);
  spawn(type, x, y);
}

function update(dt) {
  elapsed += dt;
  if (charges < 3) {
    chargeTime += dt;
    if (chargeTime >= 4) {
      charges++;
      chargeTime = 0;
      hud();
    }
  }
  for (let i = arrivals.length - 1; i >= 0; i--) {
    const arrival = arrivals[i];
    arrival.age += dt;
    if (arrival.age >= .36) {
      spawn(arrival.type, arrival.x, arrival.y);
      bursts.push({...arrival,color:species[arrival.type].color,age:0});
      arrivals.splice(i, 1);
    }
  }
  for (let i = bursts.length - 1; i >= 0; i--) {
    bursts[i].age += dt;
    if (bursts[i].age >= .8) bursts.splice(i, 1);
  }
  const speedFactor = 1 + (env.temp - 24) * .035;
  for (const cell of cells) {
    const kind = species[cell.type];
    cell.age += dt;
    cell.angle += Math.sin(elapsed * 1.6 + cell.phase) * dt * 1.1;
    cell.x += Math.cos(cell.angle) * kind.speed * speedFactor * dt;
    cell.y += Math.sin(cell.angle) * kind.speed * speedFactor * dt;
    const distance = Math.hypot(cell.x - center, cell.y - center);
    const limit = rim - kind.radius - 4;
    if (distance > limit) {
      cell.x = center + (cell.x - center) * limit / distance;
      cell.y = center + (cell.y - center) * limit / distance;
      cell.angle = Math.atan2(center - cell.y, center - cell.x) + (Math.random() - .5) * 1.5;
    }
  }
  const counts = species.map((_, type) => cells.filter(cell => cell.type === type).length);
  for (const cell of [...cells]) {
    if (cell.type === 3 && cell.age >= 45) {
      cells.splice(cells.indexOf(cell), 1);
      counts[3]--;
      bursts.push({...cell,color:species[3].color,age:0});
      log('ルーメンが寿命を迎えた');
      hud();
      continue;
    }
    if (cell.type === 2 && env.light >= 70 && counts[3] < 8) {
      cell.activity += dt;
      if (cell.activity >= 5) {
        cell.activity = 0;
        counts[3]++;
        react(3, cell.x, cell.y, 10, 'オルビスがルーメンを放出');
      }
    } else if ((cell.type === 0 || cell.type === 3) && counts[0] < 16) {
      cell.activity += dt * Math.max(.5, 1 - Math.abs(env.ph - 7) * .25);
      if (cell.activity >= (cell.type === 0 ? 11 : 6)) {
        cell.activity = 0;
        counts[0]++;
        react(0, cell.x + 18, cell.y, 2, cell.type === 0 ? 'ミントが分裂' : 'ルーメンがミントを放出');
      }
    } else {
      cell.activity = 0;
    }
  }

  const nearby = new Map();
  const consumed = new Set();
  const amber = cells.filter(cell => cell.type === 1);
  for (const mint of cells.filter(cell => cell.type === 0)) {
    for (const partner of amber) {
      if (consumed.has(partner) || Math.hypot(mint.x-partner.x,mint.y-partner.y) > 48) continue;
      const key = `${mint.id}:${partner.id}`;
      const duration = (contacts.get(key) ?? 0) + dt;
      if (duration >= .6) {
        consumed.add(mint);
        consumed.add(partner);
        react(2, (mint.x+partner.x)/2, (mint.y+partner.y)/2, 12, 'ミントとアンバーが融合');
        break;
      }
      nearby.set(key, duration);
    }
  }
  contacts = nearby;
  if (consumed.size) {
    for (let i = cells.length - 1; i >= 0; i--) {
      if (consumed.has(cells[i])) cells.splice(i, 1);
    }
    hud();
  }
}

function circle(x, y, radius, color, stroke = false) {
  ctx.beginPath();
  ctx.arc(x, y, radius, 0, 2 * Math.PI);
  if (stroke) {
    ctx.strokeStyle = color;
    ctx.stroke();
  } else {
    ctx.fillStyle = color;
    ctx.fill();
  }
}

const glass = ctx.createRadialGradient(235, 215, 25, center, center, rim);
glass.addColorStop(0, '#173d3c');
glass.addColorStop(.7, '#102626');
glass.addColorStop(1, '#0d191c');

function drawCell(cell) {
  const kind = species[cell.type];
  const r = kind.radius;
  ctx.save();
  ctx.translate(cell.x, cell.y);
  ctx.rotate(cell.angle);
  ctx.scale(1 + .13 * Math.sin(elapsed * 5 + cell.phase), cell.type === 1 ? .68 : .89);
  ctx.shadowColor = kind.color;
  ctx.shadowBlur = 13;
  circle(0, 0, r, kind.color + '48');
  ctx.lineWidth = 1.6;
  circle(0, 0, r, kind.color, true);
  ctx.shadowBlur = 0;
  circle(-r*.18, 0, r*.32, kind.color);
  if (cell.type >= 2) {
    for (let i = 0; i < cell.type + 1; i++) {
      const angle = i * Math.PI * 2 / (cell.type + 1) + elapsed * 2;
      circle(Math.cos(angle)*r*.69, Math.sin(angle)*r*.69, 1.8, '#f4fffa');
    }
  }
  ctx.restore();
}

function draw() {
  ctx.clearRect(0, 0, 560, 560);
  circle(center, center, 273, '#142b2d');
  ctx.lineWidth = 1.5;
  circle(center, center, 272, '#577875', true);
  circle(center, center, 265, '#2b5955', true);
  circle(center, center, rim, glass);
  ctx.save();
  ctx.clip();
  for (let x = 20; x < 560; x += 24) {
    for (let y = 20; y < 560; y += 24) circle(x, y, .8, '#aef3dc25');
  }
  circle(center, center, 174, '#9fdfc61a', true);
  circle(center, center, 88, '#9fdfc61a', true);
  for (const cell of cells) drawCell(cell);
  for (const burst of bursts) {
    const progress = burst.age / .8;
    ctx.globalAlpha = 1 - progress;
    circle(burst.x, burst.y, 8 + progress * 52, burst.color, true);
    for (let i = 0; i < 8; i++) {
      const angle = i * Math.PI / 4;
      const radius = 10 + 66 * progress;
      circle(burst.x + Math.cos(angle)*radius, burst.y + Math.sin(angle)*radius, 2, burst.color);
    }
  }
  ctx.globalAlpha = 1;
  for (const arrival of arrivals) {
    const amount = arrival.age / .36;
    circle(arrival.x, arrival.y, 17 - 12 * amount, species[arrival.type].color, true);
    circle(arrival.x, arrival.y - 140*(1-amount)**2, 4, species[arrival.type].color);
  }
  ctx.restore();
  if (selected !== null) circle(center, center, rim, species[selected].color, true);
}

function arm(type) {
  selected = type;
  canvas.classList.toggle('armed', type !== null);
  byId('cancel-placement').hidden = type === null;
  byId('notice').textContent = type === null
    ? '「投入」から種を選び、皿の中に置いてみよう。'
    : `${species[type].name}を選択中。皿をタップして投入。`;
}

function deploy(x, y) {
  if (selected === null || Math.hypot(x-center,y-center) > rim) return;
  const kind = species[selected];
  if (kind.cost === 0 && charges === 0) {
    byId('notice').textContent = '無料投入のチャージを回復中。';
    return;
  }
  if (balance < kind.cost) {
    byId('notice').textContent = `${kind.name}の投入には ${kind.cost} ペトリン必要です。`;
    return;
  }
  if (kind.cost === 0) charges--;
  balance -= kind.cost;
  arrivals.push({type:selected,x,y,age:0});
  hud();
  arm(selected);
}

byId('cancel-placement').addEventListener('click', () => {
  arm(null);
  byId('inject').focus();
});
canvas.addEventListener('click', event => {
  const rect = canvas.getBoundingClientRect();
  deploy((event.clientX - rect.left) * 560 / rect.width, (event.clientY - rect.top) * 560 / rect.height);
});
canvas.addEventListener('keydown', event => {
  if (event.key === 'Enter') deploy(center, center);
});
document.addEventListener('keydown', event => {
  if (event.key === 'Escape' && !panel.open) arm(null);
});

function renderSpecies(restoreFocus = false) {
  const list = byId('species');
  const detail = byId('detail');
  list.replaceChildren();
  detail.replaceChildren();
  for (const [type, kind] of species.entries()) {
    if (mode === 'inject' && !found.has(type)) continue;
    const button = document.createElement('button');
    const dot = document.createElement('span');
    dot.className = 'dot';
    dot.style.background = found.has(type) ? kind.color : '#677f7c';
    button.append(dot, found.has(type) ? kind.name : `未発見 #${type+1}`);
    button.setAttribute('aria-pressed', String(focusSpecies === type));
    button.addEventListener('click', () => {
      focusSpecies = type;
      renderSpecies(true);
    });
    list.append(button);
    if (restoreFocus && focusSpecies === type) button.focus();
  }
  if (focusSpecies === null) return;
  const kind = species[focusSpecies];
  const description = document.createElement('p');
  if (found.has(focusSpecies)) {
    description.textContent = kind.description;
    detail.append(description);
    if (mode === 'inject') {
      const pick = document.createElement('button');
      pick.className = 'primary';
      pick.textContent = kind.cost ? `投入位置を選ぶ · ${kind.cost} ペトリン` : '投入位置を選ぶ · 無料';
      pick.addEventListener('click', () => {
        arm(focusSpecies);
        panel.close();
        canvas.focus();
      });
      detail.append(pick);
    }
    return;
  }
  const hint = hints[focusSpecies];
  const related = hint.sources.every(type => found.has(type));
  description.textContent = studied.has(focusSpecies) ? hint.text
    : related ? `発現元：${hint.sources.map(type => species[type].name).join(' ＋ ')}`
    : '発現元は未確認。関連種を発見すると手掛かりが開示されます。';
  detail.append(description);
  if (related && !studied.has(focusSpecies)) {
    const research = document.createElement('button');
    research.id = 'research';
    research.textContent = '発現条件を研究 · 4 ペトリン';
    research.disabled = balance < 4;
    research.addEventListener('click', () => {
      if (balance < 4) return;
      balance -= 4;
      studied.add(focusSpecies);
      hud();
      renderSpecies(true);
    });
    detail.append(research);
  }
}

function openPanel(nextMode, title) {
  mode = nextMode;
  focusSpecies = mode === 'inject' ? selected : null;
  byId('panel-title').textContent = title;
  byId('env').hidden = mode !== 'environment';
  byId('species').hidden = byId('detail').hidden = mode === 'environment';
  if (mode !== 'environment') renderSpecies();
  panel.showModal();
}

byId('inject').addEventListener('click', () => openPanel('inject', '投入する生命体'));
byId('environment').addEventListener('click', () => openPanel('environment', '培養環境'));
byId('catalog').addEventListener('click', () => openPanel('catalog', '図鑑 Petrecord'));
byId('close').addEventListener('click', () => panel.close());

function showEnvironment() {
  byId('temp-value').textContent = `${env.temp} °C`;
  byId('light-value').textContent = `${env.light}%`;
  byId('ph-value').textContent = env.ph.toFixed(1);
  byId('conditions').textContent = `${env.temp} °C / 光 ${env.light}% / pH ${env.ph.toFixed(1)}`;
}
for (const key of Object.keys(env)) {
  byId(key).addEventListener('input', event => {
    env[key] = Number(event.target.value);
    showEnvironment();
  });
}

spawn(0, 243, 280);
spawn(1, 354, 280);
showEnvironment();
log('観測開始 · ミントとアンバーを近くに置くと融合する');
let lastFrame;
let accumulator = 0;
const step = 1 / 60;
function frame(now) {
  if (lastFrame !== undefined && !document.hidden) {
    accumulator += Math.min((now - lastFrame) / 1000, .1);
    while (accumulator >= step) {
      update(step);
      accumulator -= step;
    }
  }
  lastFrame = now;
  draw();
  requestAnimationFrame(frame);
}
requestAnimationFrame(frame);
