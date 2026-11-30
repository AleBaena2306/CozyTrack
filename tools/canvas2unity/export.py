#!/usr/bin/env python3
"""
Lienzo de diseño (HTML) -> Unity.

Abre cada artboard del lienzo en Chrome sin pantalla, deja que el navegador calcule la maquetación real
(flex, rejilla, márgenes, giros...) y la vuelca a un JSON que Unity reconstruye con uGUI:
  Assets/CozyTrack/Resources/UI/Layout/<Pantalla>.json
  Assets/CozyTrack/Resources/UI/Layout/<Pantalla>/<n>.png   (lo que no es una caja simple: SVG, degradados, cuadros...)

Uso:  python3 export.py <carpeta con los .dc.html> <repo de Unity> Home=HomeToybox HudRace=HudRaceToybox

Reglas del lienzo:
  data-u="id"   el código de Unity encuentra el elemento por ese id (textos, botones, barras...)
  data-mock     solo es de muestra en el lienzo (coche 3D, escena de carrera, avisos): no se exporta
                (si además lleva data-u, se exporta solo su caja vacía, para colocar algo en ese sitio)
"""
import json, os, re, shutil, sys, pathlib
from playwright.sync_api import sync_playwright

SCALE = 3  # resolución de las imágenes rasterizadas (3x)

SHIM = r"""
window.DCLogic = class { constructor(p){ this.props = p || {}; } };
function dcLookup(vals, expr) {
  expr = expr.trim();
  if (/^(true|false|null|-?\d+(\.\d+)?)$/.test(expr)) return JSON.parse(expr);
  if (/^'.*'$/.test(expr)) return expr.slice(1, -1);
  let v = vals; for (const k of expr.split('.')) { if (v == null) return ''; v = v[k]; }
  return v == null ? '' : v;
}
function dcRender(html, vals, comps, idSuffix) {
  // sc-for (sin anidar)
  html = html.replace(/<sc-for\s+([^>]*)>([\s\S]*?)<\/sc-for>/g, (m, attrs, inner) => {
    const list = dcLookup(vals, (attrs.match(/list="\{\{([^}]*)\}\}"/) || [])[1] || '[]');
    const as = (attrs.match(/as="([^"]*)"/) || [])[1] || 'item';
    return (list || []).map((it, i) => dcRender(inner.replace(/data-u="([^"]+)"/g, (mm, id) => `data-u="${id}.${i}"`), Object.assign({}, vals, {[as]: it}), comps)).join('');
  });
  html = html.replace(/<sc-if\s+value="\{\{([^}]*)\}\}"[^>]*>([\s\S]*?)<\/sc-if>/g, (m, e, inner) => dcLookup(vals, e) ? inner : '');
  html = html.replace(/\{\{([^}]*)\}\}/g, (m, e) => { const v = dcLookup(vals, e); return typeof v === 'object' ? '' : String(v); });
  // componentes importados: se pintan dentro de una caja que se rasteriza entera
  html = html.replace(/<dc-import\s+([^>]*)><\/dc-import>/g, (m, attrs) => {
    const name = (attrs.match(/name="([^"]*)"/) || [])[1]; const c = comps[name]; if (!c) return '';
    const props = {}; attrs.replace(/([a-zA-Z-]+)="([^"]*)"/g, (mm, k, v) => { if (k !== 'name' && !k.startsWith('hint-') && k !== 'data-u') props[k.replace(/-([a-z])/g, (x, l) => l.toUpperCase())] = v === 'true' ? true : v === 'false' ? false : v; });
    const du = (attrs.match(/data-u="([^"]*)"/) || [])[1];
    return `<div data-raster ${du ? `data-u="${du}"` : ''} style="display:inline-block">${dcComponent(c, props, comps)}</div>`;
  });
  return html;
}
function dcComponent(src, props, comps) {
  const doc = new DOMParser().parseFromString(src, 'text/html');
  const code = doc.querySelector('script[data-dc-script]').textContent;
  const C = new Function(code + '; return Component;')();
  const vals = new C(props).renderVals() || {};
  const x = doc.querySelector('x-dc'); const h = x.querySelector('helmet'); if (h) h.remove();
  return dcRender(x.innerHTML, vals, comps);
}
"""

FONTS = """
@font-face{font-family:'Fredoka';font-weight:400 700;src:url('{F}/Fredoka-Bold.ttf')}
@font-face{font-family:'Nunito';font-weight:400 800;src:url('{F}/Nunito-ExtraBold.ttf')}
@font-face{font-family:'Nunito';font-weight:900;src:url('{F}/Nunito-Black.ttf')}
*{animation:none !important;transition:none !important}
body.iso *{visibility:hidden !important}
body.iso .iso-on, body.iso .iso-on *{visibility:visible !important}
body.iso.bgonly .iso-on *{visibility:hidden !important}
body.iso.notext .iso-on{color:transparent !important}
"""

# Recoge el árbol: cajas sin transformar (la maquetación no depende de los giros) + giro/desplazamiento propio
COLLECT = r"""
(matrices) => {
  const root = document.querySelector('#dcroot > *');
  const out = []; let rasters = [];
  const px = v => parseFloat(v) || 0;
  const col = c => { const m = c.match(/rgba?\(([^)]+)\)/); if (!m) return null; const p = m[1].split(',').map(s => parseFloat(s)); return [p[0], p[1], p[2], p.length > 3 ? p[3] : 1]; };
  function textOf(el) {
    let s = '', rect = null;
    for (const n of el.childNodes) {
      if (n.nodeType !== 3 || !n.textContent.trim()) continue;
      const r = document.createRange(); r.selectNodeContents(n); const b = r.getBoundingClientRect();
      rect = rect ? { l: Math.min(rect.l, b.left), t: Math.min(rect.t, b.top), r: Math.max(rect.r, b.right), b: Math.max(rect.b, b.bottom) } : { l: b.left, t: b.top, r: b.right, b: b.bottom };
      s += n.textContent;
    }
    return rect ? { s: s.replace(/\s+/g, ' ').trim(), rect } : null;
  }
  // hacia dónde crece un texto dinámico: según la intención del CSS (text-align, justify/align de flex)
  function alignOf(el, tw) {
    let e = el;
    for (let d = 0; d < 5 && e && e !== root; d++) {
      const cs = getComputedStyle(e);
      const inner = e.clientWidth - px(cs.paddingLeft) - px(cs.paddingRight);
      if (inner - tw > 3) {
        if (cs.display.includes('flex') && !cs.flexDirection.startsWith('column')) { const j = cs.justifyContent; return /center/.test(j) ? 'c' : /end|right/.test(j) ? 'r' : 'l'; }
        if (cs.display.includes('flex')) { const a = cs.alignItems; return /center/.test(a) ? 'c' : /end|right/.test(a) ? 'r' : 'l'; }
        const ta = cs.textAlign; return ta === 'center' ? 'c' : (ta === 'right' || ta === 'end') ? 'r' : 'l';
      }
      const p = e.parentElement; if (!p) break; const ps = getComputedStyle(p);
      if (ps.display.includes('flex')) {
        const row = !ps.flexDirection.startsWith('column');
        const key = row ? ps.justifyContent : ps.alignItems;
        if (/center/.test(key)) return 'c';
        if (/end|right/.test(key)) return 'r';
        if (row && key === 'space-between') { const kids = [...p.children]; if (kids.indexOf(e) === kids.length - 1 && kids.length > 1) return 'r'; return 'l'; }
        if (row) return 'l';
        if (!/stretch|normal/.test(key)) return 'l';
      }
      e = p;
    }
    return 'l';
  }
  function walk(el, parentIdx, ox, oy) {
    if (el.hasAttribute && el.hasAttribute('data-mock') && !el.hasAttribute('data-u')) return;
    const cs = getComputedStyle(el); if (cs.display === 'none') return;
    const b = el.getBoundingClientRect();
    const m = matrices.get(el) || [1, 0, 0, 1, 0, 0];
    const rot = Math.atan2(m[1], m[0]) * 180 / Math.PI, sc = Math.hypot(m[0], m[1]);
    const node = { p: parentIdx, n: (el.getAttribute('data-u') || el.tagName.toLowerCase()), x: b.left - ox + m[4], y: b.top - oy + m[5], w: b.width, h: b.height, rot: Math.round(rot * 100) / 100, sc: Math.round(sc * 1000) / 1000, op: px(cs.opacity) };
    const id = el.getAttribute && el.getAttribute('data-u'); if (id) node.id = id;
    const mock = el.hasAttribute('data-mock');
    const idx = out.length; out.push(node);
    if (mock) return;
    if (el.tagName === 'A' || el.tagName === 'BUTTON') node.btn = 1;
    const isRoot = parentIdx < 0;
    const tag = el.tagName.toLowerCase();
    const bws = ['Top', 'Right', 'Bottom', 'Left'].map(s => px(cs['border' + s + 'Width']));
    const bst = ['Top', 'Right', 'Bottom', 'Left'].map(s => cs['border' + s + 'Style']);
    const uniformBorder = bws.every(w => w === bws[0]) && (bws[0] === 0 || bst.every(s => s === 'solid'));
    const hasBgImg = cs.backgroundImage && cs.backgroundImage !== 'none';
    const shadow = cs.boxShadow && cs.boxShadow !== 'none' ? cs.boxShadow : null;
    let sh = null;
    if (shadow) { const c = col(shadow); const nums = shadow.replace(/rgba?\([^)]*\)/, '').trim().split(/\s+/).map(px); sh = { c, dx: nums[0], dy: nums[1], blur: nums[2] || 0 }; }
    const fullRaster = !isRoot && (tag === 'svg' || tag === 'img' || tag === 'canvas' || el.hasAttribute('data-raster'));
    const bgRaster = !isRoot && !fullRaster && (hasBgImg || !uniformBorder || (sh && sh.blur > 0));
    if (fullRaster || bgRaster) {
      node.img = 1; rasters.push({ idx, el, bgOnly: bgRaster && el.children.length > 0, full: fullRaster, sh });
      if (fullRaster) return;
    } else if (!isRoot) {
      const bg = col(cs.backgroundColor); if (bg && bg[3] > 0) node.bg = bg;
      let r = cs.borderTopLeftRadius; node.r = r.endsWith('%') ? Math.min(b.width, b.height) * px(r) / 100 : Math.min(px(r), Math.min(b.width, b.height) / 2);
      if (bws[0] > 0) { node.bw = bws[0]; node.bc = col(cs.borderTopColor); }
      if (sh) node.sh = [sh.dx, sh.dy].concat(sh.c);
      if (cs.overflow === 'hidden' && node.r > 0) node.mask = 1;
    }
    // origen de los hijos: la caja de relleno (dentro del borde), sin el desplazamiento propio
    const cx = b.left + bws[3], cy = b.top + bws[0];
    const t = textOf(el);
    if (t && t.s) {
      const f = cs.fontFamily.toLowerCase(), wgt = px(cs.fontWeight);
      const font = f.includes('fredoka') ? 'big' : wgt >= 900 ? 'black' : 'extra';
      // alineación: si el texto está centrado en su caja, centrado; si está pegado a la derecha, derecha
      const align = alignOf(el, t.rect.r - t.rect.l);
      let s = t.s; if (cs.textTransform === 'uppercase') s = s.toUpperCase();
      out.push({ p: idx, n: 'text', x: t.rect.l - cx, y: t.rect.t - cy, w: t.rect.r - t.rect.l, h: t.rect.b - t.rect.t, rot: 0, sc: 1, op: 1,
        t: s, font, size: px(cs.fontSize), color: col(cs.color), align });
    }
    for (const c of el.children) walk(c, idx, cx, cy);
  }
  const rb = root.getBoundingClientRect();
  walk(root, -1, rb.left, rb.top);
  window.__rasters = rasters;
  return { nodes: out, w: rb.width, h: rb.height, rasters: rasters.map(r => ({ idx: r.idx, bgOnly: r.bgOnly, full: r.full })) };
}
"""

def js(v):
    return json.dumps(v).replace('</', '<\\/')

def load_board(page, src, comps, fontdir):
    doc = src
    m = re.search(r'<script type="text/x-dc" data-dc-script[^>]*>([\s\S]*?)</script>', doc)
    code = m.group(1)
    xdc = re.search(r'<x-dc>([\s\S]*)</x-dc>', doc).group(1)
    helmet = re.search(r'<helmet>([\s\S]*?)</helmet>', xdc)
    styles = ''.join(re.findall(r'<style>([\s\S]*?)</style>', helmet.group(1))) if helmet else ''
    body = xdc[helmet.end():] if helmet else xdc
    html = f"""<!doctype html><html><head><meta charset="utf-8"><style>{FONTS.replace('{F}', fontdir)}{styles}</style>
<script>{SHIM}</script></head><body style="margin:0;padding:240px"><div id="dcroot" style="width:max-content"></div>
<script>
const comps = {js(comps)};
const C = new Function({js(code)} + '; return Component;')();
const vals = new C({{}}).renderVals() || {{}};
document.getElementById('dcroot').innerHTML = dcRender({js(body)}, vals, comps);
</script></body></html>"""
    tmp = pathlib.Path('/tmp/c2u_board.html'); tmp.write_text(html, encoding='utf-8')
    page.goto('file://' + str(tmp)); page.wait_for_timeout(300)
    page.evaluate('document.fonts.ready')

def main():
    src_dir, repo = sys.argv[1], sys.argv[2]
    pairs = [a.split('=') for a in sys.argv[3:]]
    fontdir = 'file://' + os.path.join(os.path.abspath(repo), 'Assets/CozyTrack/Resources/Fonts')
    comps = {}
    for f in os.listdir(src_dir):
        if f.endswith('.dc.html'): comps[f[:-8]] = open(os.path.join(src_dir, f), encoding='utf-8').read()
    out_dir = os.path.join(repo, 'Assets/CozyTrack/Resources/UI/Layout')
    os.makedirs(out_dir, exist_ok=True)
    with sync_playwright() as p:
        br = p.chromium.launch(executable_path='/usr/bin/google-chrome', args=['--allow-file-access-from-files'])
        for screen, board in pairs:
            page = br.new_page(viewport={'width': 1000, 'height': 1400}, device_scale_factor=SCALE)
            load_board(page, comps[board], comps, fontdir)
            # 1) matrices de transformación de cada elemento (antes de anularlas)
            page.evaluate("""() => { window.__m = new Map(); for (const el of document.querySelectorAll('#dcroot *')) { const t = getComputedStyle(el).transform; if (t && t !== 'none') { const v = t.match(/matrix\\(([^)]+)\\)/); if (v) window.__m.set(el, v[1].split(',').map(parseFloat)); } } }""")
            # 2) sin transformaciones: cajas de maquetación exactas
            page.add_style_tag(content='*{transform:none !important}')
            data = page.evaluate('(() => { const f = ' + COLLECT + '; return f(window.__m); })()')
            img_dir = os.path.join(out_dir, screen)
            if os.path.isdir(img_dir): shutil.rmtree(img_dir)
            os.makedirs(img_dir)
            for k, r in enumerate(data['rasters']):
                n = data['nodes'][r['idx']]
                page.evaluate("""([k, bg, full]) => { const r = window.__rasters[k]; document.body.classList.add('iso'); document.body.classList.toggle('bgonly', bg); document.body.classList.toggle('notext', !full); r.el.classList.add('iso-on'); }""", [k, r['bgOnly'], r['full']])
                box = page.evaluate("""(k) => { const b = window.__rasters[k].el.getBoundingClientRect(); return {x:b.left, y:b.top, w:b.width, h:b.height}; }""", k)
                pad = 2
                clip = {'x': box['x'] - pad, 'y': box['y'] - pad, 'width': box['w'] + pad * 2, 'height': box['h'] + pad * 2}
                name = f"{k}.png"
                page.screenshot(path=os.path.join(img_dir, name), clip=clip, omit_background=True)
                page.evaluate("""(k) => { document.body.classList.remove('iso', 'bgonly', 'notext'); window.__rasters[k].el.classList.remove('iso-on'); }""", k)
                n['img'] = f"{screen}/{k}"; n['pad'] = pad
            for n in data['nodes']:
                for key in ('x', 'y', 'w', 'h', 'size'):
                    if key in n: n[key] = round(n[key], 2)
            json.dump({'screen': screen, 'board': board, 'w': data['w'], 'h': data['h'], 'nodes': data['nodes']},
                      open(os.path.join(out_dir, screen + '.json'), 'w', encoding='utf-8'), ensure_ascii=False, indent=0)
            print(screen, len(data['nodes']), 'nodos,', len(data['rasters']), 'imágenes')
            page.close()
        br.close()

if __name__ == '__main__':
    main()
