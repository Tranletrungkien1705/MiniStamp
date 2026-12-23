// Máy in tem cuộn trong studio màu: mỗi làn là một lô tem. Giấy trắng chạy từ cuộn trên giá, qua trống in thành dải tem QR, tuôn ra trước máy.
// data: [{ name, qty, active }]. Tem ánh vàng trên dải là phần đã kích hoạt của lô đó.
import {
  BoxGeometry, BufferGeometry, CanvasTexture, Color, CylinderGeometry, DoubleSide, Float32BufferAttribute, Group, Mesh, MeshBasicMaterial, MeshPhysicalMaterial, MeshStandardMaterial,
  PlaneGeometry, RepeatWrapping, SphereGeometry, SRGBColorSpace, TorusGeometry,
} from 'three';
import { mergeGeometries } from 'three/examples/jsm/utils/BufferGeometryUtils.js';
import { RoundedBoxGeometry } from 'three/examples/jsm/geometries/RoundedBoxGeometry.js';
import { box, clamp, noise, normalsOf, paint, rnd } from './stage.js';

const FONT = '"Bricolage Grotesque Variable", "Be Vietnam Pro", Arial, sans-serif';
const LANES = 6; const GAP = 2.42; const WIDE = 1.34; const laneX = (i) => (i - (LANES - 1) / 2) * GAP;
const INK = ['#e6479c', '#7a3fd0', '#f08a24', '#1f9fb5', '#c8385a', '#4a57d6'];

// Dải giấy ôm qua các con lăn: tiếp tuyến chung giữa từng cặp tròn, dấu bán kính là chiều quấn.
function wrap(circles) {
  const pts = []; let last = null;
  const cut = (a, b) => { const dx = b[0] - a[0]; const dy = b[1] - a[1]; const D = Math.hypot(dx, dy); const k = (b[2] - a[2]) / D; const q = Math.sqrt(Math.max(0, 1 - k * k)); const nx = (dx * k - dy * q) / D; const ny = (dy * k + dx * q) / D; return [[a[0] - a[2] * nx, a[1] - a[2] * ny], [b[0] - b[2] * nx, b[1] - b[2] * ny]]; };
  circles.forEach((c, i) => {
    const out = circles[i + 1] ? cut(c, circles[i + 1]) : null;
    if (last && out && c[2]) { const a0 = Math.atan2(last[1] - c[1], last[0] - c[0]); let d = Math.atan2(out[0][1] - c[1], out[0][0] - c[0]) - a0; if (c[2] > 0) while (d < 0) d += Math.PI * 2; else while (d > 0) d -= Math.PI * 2; for (let k = 0; k <= 16; k++) pts.push([c[0] + Math.cos(a0 + (d * k) / 16) * Math.abs(c[2]), c[1] + Math.sin(a0 + (d * k) / 16) * Math.abs(c[2])]); }
    else if (out) pts.push(out[0]); else pts.push(last);
    last = out && out[1];
  });
  return pts;
}
function ribbon(pts, w) { const pos = []; const uv = []; const idx = []; let len = 0; pts.forEach(([z, y], i) => { if (i) len += Math.hypot(z - pts[i - 1][0], y - pts[i - 1][1]); pos.push(-w / 2, y, z, w / 2, y, z); uv.push(0, len / w, 1, len / w); if (i) { const k = i * 2; idx.push(k - 2, k - 1, k, k, k - 1, k + 1); } }); const g = new BufferGeometry(); g.setAttribute('position', new Float32BufferAttribute(pos, 3)); g.setAttribute('uv', new Float32BufferAttribute(uv, 2)); g.setIndex(idx); g.computeVertexNormals(); return g; }

export function build({ scene, camera, key, lamp, redraw }) {
  scene.traverse((o) => { if (o.isMesh && o.material.type === 'ShadowMaterial') o.visible = false; });
  scene.background = new Color('#8f3f9f'); scene.environmentIntensity = 0.55;
  key.color.set('#fff1df'); key.intensity = 3; key.position.set(-7, 11, 9); Object.assign(key.shadow.camera, { left: -11, right: 11, top: 8, bottom: -7, far: 40 }); key.shadow.mapSize.set(2048, 1024); key.shadow.radius = 6; key.shadow.camera.updateProjectionMatrix();
  const std = (o) => new MeshStandardMaterial(o); const put = (geo, mat, parent = scene, cast = true) => { const m = new Mesh(geo, mat); m.castShadow = cast; m.receiveShadow = true; parent.add(m); return m; };
  const merge = (list) => mergeGeometries(list.map((g) => (g.index ? g.toNonIndexed() : g)));

  /* ---- phông cuộn liền tường xuống sàn ---- */
  const sweep = []; for (let i = 0; i <= 30; i++) { const a = (i / 30) * (Math.PI / 2); sweep.push([-4.2 - Math.sin(a) * 3.2, 3.2 - Math.cos(a) * 3.2]); } const cyc = ribbon([[12, 0], ...sweep, [-7.4, 14]], 60);
  const wash = paint(1024, 512, (g, w, h) => { const q = g.createLinearGradient(0, 0, w, 0); [[0, '#5b2a86'], [0.24, '#9a3f9c'], [0.5, '#d8578a'], [0.74, '#f0885f'], [1, '#f6b95c']].forEach(([s, c]) => q.addColorStop(s, c)); g.fillStyle = q; g.fillRect(0, 0, w, h); for (let i = 0; i < 5000; i++) { g.fillStyle = `rgba(255,255,255,${rnd() * 0.035})`; g.fillRect(rnd() * w, rnd() * h, 2, 2); } }); wash.wrapS = wash.wrapT = RepeatWrapping; const uvs = cyc.attributes.uv; for (let i = 0; i < uvs.count; i++) uvs.setXY(i, clamp((uvs.getX(i) - 0.5) * 2.6 + 0.5, 0.01, 0.99), 0.5); put(cyc, std({ map: wash, roughness: 0.85, side: DoubleSide }), scene, false);

  /* ---- thân máy ---- */
  const enamel = new MeshPhysicalMaterial({ color: '#f7efe6', roughness: 0.32, clearcoat: 0.7, clearcoatRoughness: 0.25 }); const plum = new MeshPhysicalMaterial({ color: '#5a2470', roughness: 0.35, clearcoat: 0.7 }); const steel = std({ color: '#ced3dc', roughness: 0.2, metalness: 0.95 }); const rubber = std({ color: '#2b2233', roughness: 0.7 }); const brass = std({ color: '#e8b04a', roughness: 0.3, metalness: 0.8 }); const dark = std({ color: '#38243f', roughness: 0.55 });
  const LONG = LANES * GAP + 0.6; const half = LONG / 2; const bar = (y, z, r, mat) => { const m = put(new CylinderGeometry(r, r, LONG, 26).rotateZ(Math.PI / 2), mat); m.position.set(0, y, z); return m; };
  put(new RoundedBoxGeometry(LONG + 0.3, 1.02, 1.9, 4, 0.1).translate(0, 0.62, -0.85), enamel); put(box(LONG + 0.34, 0.16, 1.94, 0, 0.92, -0.85), plum); put(box(LONG, 0.12, 1.7, 0, 0.06, -0.85), dark);
  const cheek = []; for (const s of [-1, 1]) cheek.push(new RoundedBoxGeometry(0.26, 2.5, 1.5, 4, 0.12).translate(s * (half + 0.2), 1.9, -0.7)); put(merge(cheek), enamel);
  put(merge([-1, 1].map((s) => new CylinderGeometry(0.34, 0.34, 0.06, 40).rotateZ(Math.PI / 2).translate(s * (half + 0.35), 1.78, -0.35))), plum);
  put(new RoundedBoxGeometry(LONG, 0.44, 0.62, 4, 0.07).translate(0, 2.05, -0.12), plum); put(box(LONG, 0.03, 0.03, 0, 1.81, 0.2), brass, scene, false); // xà mang đầu in
  put(merge(Array.from({ length: LANES + 1 }, (_, i) => box(0.05, 1.4, 0.7, -half + 0.3 + i * GAP, 1.6, -0.55))), steel); // vách ngăn từng làn
  const screws = []; for (let i = 0; i < 22; i++) screws.push(new CylinderGeometry(0.035, 0.035, 0.03, 10).rotateX(Math.PI / 2).translate(-half + 0.4 + i * ((LONG - 0.8) / 21), 0.45, 0.11)); put(merge(screws), steel, scene, false);
  put(merge(Array.from({ length: 5 }, (_, i) => new RoundedBoxGeometry(1.9, 0.34, 0.03, 2, 0.05).translate((i - 2) * 2.9, 0.42, 0.11))), std({ color: '#eadfd2', roughness: 0.5 }), scene, false);
  const rods = [bar(1.55, -0.95, 0.12, steel), bar(1.62, 0.34, 0.2, rubber), bar(1.18, 0.86, 0.13, steel)]; const shaft = bar(3.05, -1.6, 0.075, steel);
  put(merge([-1, 1].flatMap((s) => [box(0.14, 1.9, 0.2, s * (half + 0.1), 2.6, -1.6)])), plum);
  const gears = [0, 1, 2].map((i) => { const g = new Group(); g.position.set(half + 0.4, [2.45, 1.86, 1.3][i], [-0.2, 0.02, -0.4][i]); scene.add(g); const r = [0.32, 0.26, 0.3][i]; const T = Math.round(r * 44); put(merge([new CylinderGeometry(r, r, 0.1, 30).rotateZ(Math.PI / 2), ...Array.from({ length: T }, (_, k) => { const a = (k / T) * 6.2832; return new BoxGeometry(0.1, 0.07, 0.06).rotateX(-a + 0).translate(0, Math.cos(a) * (r + 0.03), -Math.sin(a) * (r + 0.03)); })]), brass, g); return { g, r, s: i % 2 ? -1 : 1 }; });
  /* bình mực trên xà */
  const glass = new MeshPhysicalMaterial({ color: '#ffffff', transparent: true, opacity: 0.32, roughness: 0.05, clearcoat: 1 }); const inks = [];
  for (let i = 0; i < LANES; i++) { const x = laneX(i); const ink = std({ color: INK[i], roughness: 0.25 }); const q = put(new CylinderGeometry(0.15, 0.15, 0.3, 24).translate(0, 0.15, 0), ink); q.position.set(x + 0.78, 2.28, -0.12); put(new CylinderGeometry(0.17, 0.17, 0.42, 24).translate(x + 0.78, 2.48, -0.12), glass, scene, false); put(new CylinderGeometry(0.12, 0.17, 0.08, 24).translate(x + 0.78, 2.73, -0.12), steel); inks.push(q); }

  /* ---- mặt tem in ra ---- */
  const cell = (g, x, y, s, hue, gold) => {
    g.fillStyle = '#fffdf9'; g.beginPath(); g.roundRect(x + 10, y + 8, s * 2 - 20, s - 16, 18); g.fill(); g.strokeStyle = 'rgba(70,30,80,.28)'; g.lineWidth = 2; g.stroke();
    g.fillStyle = gold ? '#e2a21f' : hue; g.beginPath(); g.roundRect(x + 10, y + 8, 26, s - 16, [18, 0, 0, 18]); g.fill();
    const k = (s - 44) / 11; for (let a = 0; a < 11; a++) for (let b = 0; b < 11; b++) { const eye = (a < 3 && b < 3) || (a < 3 && b > 7) || (a > 7 && b < 3); if (eye ? a % 8 !== 1 || b % 8 !== 1 || (a % 8 === 1 && b % 8 === 1) : rnd() > 0.5) { g.fillStyle = '#2a1230'; g.fillRect(x + 48 + a * k, y + 22 + b * k, k + 0.4, k + 0.4); } }
    const tx = x + s + 28; g.fillStyle = gold ? '#e2a21f' : hue; g.beginPath(); g.roundRect(tx, y + 24, s - 56, 20, 8); g.fill(); g.fillStyle = 'rgba(50,20,60,.35)'; for (let i = 0; i < 3; i++) g.fillRect(tx, y + 56 + i * 15, (s - 60) * (0.95 - i * 0.2), 7);
    if (gold) { g.beginPath(); g.arc(x + s * 2 - 38, y + s - 36, 17, 0, 7); g.fillStyle = '#f7cf62'; g.fill(); g.strokeStyle = '#8a5a00'; g.lineWidth = 4; g.beginPath(); g.moveTo(x + s * 2 - 46, y + s - 36); g.lineTo(x + s * 2 - 40, y + s - 30); g.lineTo(x + s * 2 - 29, y + s - 43); g.stroke(); }
  };
  const side = paint(256, 256, (g) => { g.fillStyle = '#efe6d8'; g.fillRect(0, 0, 256, 256); for (let r = 126; r > 20; r -= 1.6) { g.strokeStyle = `rgba(${rnd() > 0.5 ? '150,120,96' : '255,255,255'},${0.12 + rnd() * 0.32})`; g.lineWidth = 0.9; g.beginPath(); g.arc(128, 128, r, 0, 7); g.stroke(); } g.fillStyle = 'rgba(120,80,60,.25)'; g.beginPath(); g.moveTo(128, 128); g.arc(128, 128, 126, 0, 0.05); g.fill(); });
  const paper = std({ color: '#fbf6ee', roughness: 0.82, side: DoubleSide, normalMap: normalsOf(noise(128, 32, 3), 128, 0.4) }); const paperSide = std({ map: side, roughness: 0.85 });
  const invisible = new MeshBasicMaterial({ visible: false });
  const lanes = Array.from({ length: LANES }, (_, i) => {
    const g = new Group(); g.position.x = laneX(i); g.userData.i = i; scene.add(g);
    const roll = new Group(); roll.position.set(0, 3.05, -1.6); g.add(roll); const body = put(new CylinderGeometry(1, 1, WIDE, 72).rotateZ(Math.PI / 2), [paper, paperSide, paperSide], roll); const core = put(merge([new CylinderGeometry(0.2, 0.2, WIDE + 0.14, 30).rotateZ(Math.PI / 2), ...[-1, 1].flatMap((s) => [0, 1, 2].map((k) => box(0.03, 0.62, 0.07, s * (WIDE / 2 + 0.05), 0, 0, 0, (k * Math.PI) / 3)))]), std({ color: INK[i], roughness: 0.45 }), roll);
    const c = document.createElement('canvas'); c.width = 320; c.height = 1280; const tex = new CanvasTexture(c); tex.colorSpace = SRGBColorSpace; tex.wrapS = tex.wrapT = RepeatWrapping; tex.anisotropy = 8; tex.repeat.set(1, 0.25); const printed = std({ map: tex, roughness: 0.48, side: DoubleSide });
    const blank = put(new BufferGeometry(), paper, g); const strip = put(new BufferGeometry(), printed, g);
    const head = put(new RoundedBoxGeometry(WIDE + 0.12, 0.2, 0.3, 3, 0.04).translate(0, 0, 0), dark, g); head.position.set(0, 1.92, 0.34); const beam = put(box(WIDE, 0.014, 0.02, 0, -0.1, 0.13), new MeshBasicMaterial({ color: INK[i], toneMapped: false }), head, false); const glow = lamp(0, 1.82, 0.5, 0.9, INK[i], g);
    const tc = document.createElement('canvas'); tc.width = 640; tc.height = 216; const tagTex = new CanvasTexture(tc); tagTex.colorSpace = SRGBColorSpace; tagTex.anisotropy = 8; const tag = new Mesh(new PlaneGeometry(2.24, 0.756), new MeshBasicMaterial({ map: tagTex, transparent: true, toneMapped: false })); tag.position.set(0, 2.33, 0.62); tag.rotation.x = -0.16; g.add(tag);
    const hit = new Mesh(new BoxGeometry(GAP, 6.4, 1), invisible); hit.position.set(0, 2.2, 0.9); g.add(hit);
    return { g, roll, body, core, c, tex, strip, blank, head, beam, glow, tc, tag, tagTex, R: 0.6, on: 0, run: rnd() * 9 };
  });
  const shape = (l) => { const R = l.R; l.body.scale.set(1, R, R); const front = [0.86, 1.18, -0.145]; l.blank.geometry.dispose(); l.blank.geometry = ribbon(wrap([[-1.6, 3.05, -R - 0.004], [-0.95, 1.55, 0.128], [0.34, 1.62, -0.212], front]).slice(0, 34), WIDE - 0.02); l.strip.geometry.dispose(); const tail = wrap([[0.34, 1.62, -0.212], front, [2.05, 0.62, 0.6], [4.6, 0.02, 0]]); l.strip.geometry = ribbon(tail, WIDE); };
  const print = (l, it, i) => { const g = l.c.getContext('2d'); g.fillStyle = '#f3ead9'; g.fillRect(0, 0, 320, 1280); const gold = Math.round(clamp(it.active / Math.max(1, it.qty), 0, 1) * 8); for (let k = 0; k < 8; k++) cell(g, 0, k * 160, 160, INK[i], (k * 3) % 8 < gold); l.tex.needsUpdate = true; };
  const label = (l, it, i) => { const g = l.tc.getContext('2d'); g.clearRect(0, 0, 640, 216); g.fillStyle = '#fffaf3'; g.beginPath(); g.roundRect(4, 4, 632, 208, 30); g.fill(); g.fillStyle = INK[i]; g.beginPath(); g.roundRect(4, 4, 20, 208, [30, 0, 0, 30]); g.fill(); g.textBaseline = 'alphabetic'; g.fillStyle = '#3a1547'; const words = it.name.split(' '); let f = 60; let rows; do { g.font = `600 ${f}px ${FONT}`; rows = ['']; for (const w of words) { const t = `${rows.at(-1)} ${w}`.trim(); if (g.measureText(t).width > 570 && rows.at(-1)) rows.push(w); else rows[rows.length - 1] = t; } f -= 3; } while (rows.length > 2 && f > 34); rows.slice(0, 2).forEach((t, k) => g.fillText(t, 46, (rows.length > 1 ? 62 : 82) + k * (f + 8))); g.font = `500 42px ${FONT}`; g.fillStyle = '#6b4a75'; g.fillText(`${it.active}/${it.qty} đã kích hoạt`, 46, 190); l.tagTex.needsUpdate = true; };

  /* ---- chồng tem, kéo và cuộn dự phòng dưới sàn hai đầu máy ---- */
  for (const [x, z, r, i] of [[-half - 1.5, 0.6, 0.62, 0], [-half - 2.7, -0.4, 0.8, 3], [half + 1.6, 0.9, 0.55, 2], [half + 2.8, -0.2, 0.86, 1]]) { const g = new Group(); g.position.set(x, 0.42, z); g.rotation.z = Math.PI / 2; scene.add(g); const m = put(new CylinderGeometry(r, r, 0.84, 60).rotateZ(Math.PI / 2), [paper, paperSide, paperSide], g); m.position.x = 0; put(new CylinderGeometry(0.17, 0.17, 0.88, 28).rotateZ(Math.PI / 2), std({ color: INK[i], roughness: 0.5 }), g); put(new TorusGeometry(0.17, 0.03, 8, 28).rotateY(Math.PI / 2).translate(0.43, 0, 0), dark, g); }
  const post = new Group(); post.position.set(-half - 0.75, 0, 0.95); scene.add(post); put(new CylinderGeometry(0.05, 0.07, 1.7, 16).translate(0, 0.85, 0), steel, post); const scr = put(new RoundedBoxGeometry(0.95, 0.66, 0.09, 3, 0.04).translate(0, 1.95, 0), dark, post); scr.rotation.x = -0.12; const wave = document.createElement('canvas'); wave.width = 256; wave.height = 168; const waveTex = new CanvasTexture(wave); waveTex.colorSpace = SRGBColorSpace; const face = new Mesh(new PlaneGeometry(0.85, 0.56).translate(0, 1.95, 0.05), new MeshBasicMaterial({ map: waveTex, toneMapped: false })); face.rotation.x = -0.12; post.add(face);
  const tower = [['#53c07a', 0], ['#f2b13b', 1], ['#d94a4a', 2]].map(([c, i]) => { const m = put(new CylinderGeometry(0.09, 0.09, 0.15, 20).translate(half + 0.2, 3.24 + i * 0.16, -0.7), std({ color: c, emissive: c, emissiveIntensity: i ? 0.05 : 1.4, roughness: 0.3 })); return m; }); put(new SphereGeometry(0.09, 18, 10).translate(half + 0.2, 3.64, -0.7), steel);

  let items = []; let tick = 0;
  return {
    eye: [0, 4.7, 13.4], look: [0, 1.78, 0], fov: 24, aspect: 3.25, sway: 1.5, hot: lanes.map((l) => l.g),
    setData(list) { items = (list || []).slice(0, LANES); const top = Math.max(1, ...items.map((x) => x.qty)); const mid = ((LANES - items.length) / 2) * GAP; lanes.forEach((l, i) => { const it = items[i]; l.g.visible = !!it; if (!it) return; l.g.position.x = laneX(i) + mid; inks[i].position.x = l.g.position.x + 0.78; l.R = 0.42 + 0.44 * Math.sqrt(it.qty / top); shape(l); print(l, it, i); label(l, it, i); }); document.fonts?.load?.(`600 60px ${FONT}`).then(() => items.forEach((it, i) => label(lanes[i], it, i)), () => {}); redraw(); },
    update(t, dt, { open }) {
      const e = 1 - Math.pow(0.9, dt);
      lanes.forEach((l, i) => { if (!l.g.visible) return; l.on += ((open === i ? 1 : 0) - l.on) * e; l.run += dt * (0.0075 + l.on * 0.012); l.tex.offset.y = -((l.run / WIDE) * 0.25) % 1; l.roll.rotation.x = l.run / l.R; l.head.position.y = 1.92 + Math.max(0, Math.sin(t * 5 + i * 1.7)) * 0.03; const b = 0.55 + Math.max(0, Math.sin(t * 5 + i * 1.7)) * 0.5 + l.on * 0.8; l.glow.material.opacity = Math.min(1, b * 0.7); l.tag.scale.setScalar(1 + l.on * 0.1); l.tag.position.z = 0.62 + l.on * 0.22; l.roll.position.y = 3.05; });
      rods.forEach((r, i) => { r.rotation.x = t * (i === 1 ? -2.2 : 3.4); }); shaft.rotation.x = t * 0.8; gears.forEach((g) => { g.g.rotation.x = (t * 0.9 * g.s) / g.r; }); tower[0].material.emissiveIntensity = 1.1 + Math.sin(t * 3) * 0.5;
      tick += dt; if (tick > 5) { tick = 0; const g = wave.getContext('2d'); g.fillStyle = '#2b1238'; g.fillRect(0, 0, 256, 168); INK.forEach((c, i) => { const h = 34 + Math.abs(Math.sin(t * 1.3 + i * 1.1)) * 92; g.fillStyle = c; g.beginPath(); g.roundRect(22 + i * 37, 146 - h, 24, h, 5); g.fill(); }); waveTex.needsUpdate = true; }
      redraw();
    },
  };
}
