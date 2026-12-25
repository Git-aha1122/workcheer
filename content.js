/* 上班鼓励器 - 悬浮卡片 v1.2.2
   - 支持旧实例热替换：扩展更新后点工具栏「点亮/升级已开网页」即可生效，无需刷新
   - 拖拽改用 document 级指针监听，任意位置可拖
   - 伸缩胶囊 + 位置记忆 + 版本号显示 */
(function () {
  'use strict';
  var VER = '1.2.2';
  if (window.__WBQ_VER__ === VER) return;
  if (typeof window.__WBQ_DESTROY__ === 'function') {
    try { window.__WBQ_DESTROY__(); } catch (e) {}
  }
  window.__WBQ_VER__ = VER;
  if (!window.WB) return;

  var HOST_ID = 'wbq-host-root';
  var css = [
    '#' + HOST_ID + '{position:fixed;z-index:2147483647;top:14px;right:14px;font-family:-apple-system,"Segoe UI","Microsoft YaHei",sans-serif;}',
    '.wbq{width:264px;border-radius:16px;overflow:hidden;color:#fff;box-shadow:0 10px 34px rgba(20,20,60,.28);',
    'background:linear-gradient(150deg,#2b1e57 0%,#4a2a72 42%,#7b3f8f 100%);border:1px solid rgba(255,255,255,.16);}',
    '.wbq-h{display:flex;align-items:center;gap:6px;padding:9px 11px;background:rgba(255,255,255,.08);cursor:move;user-select:none;touch-action:none;}',
    '.wbq-dot{width:8px;height:8px;border-radius:50%;background:#38e0a0;box-shadow:0 0 8px #38e0a0;flex:none;}',
    '.wbq-t{font-size:12.5px;font-weight:700;letter-spacing:.5px;flex:1;}',
    '.wbq-v{font-size:9.5px;opacity:.55;font-weight:400;margin-left:2px;}',
    '.wbq-b{all:unset;cursor:pointer;font-size:12px;line-height:1;opacity:.72;padding:3px;}',
    '.wbq-b:hover{opacity:1;}',
    '.wbq-money{text-align:center;padding:12px 10px 8px;}',
    '.wbq-lab{font-size:10.5px;opacity:.7;letter-spacing:1.5px;}',
    '.wbq-val{font-size:29px;font-weight:800;font-variant-numeric:tabular-nums;line-height:1.15;',
    'background:linear-gradient(90deg,#ffe66d,#ff9f43,#ff6b81,#ffe66d);background-size:300% 100%;',
    '-webkit-background-clip:text;background-clip:text;color:transparent;animation:wbqflow 4s linear infinite;}',
    '.wbq-u{font-size:11px;opacity:.72;}',
    '@keyframes wbqflow{to{background-position:-300% 0}}',
    '.wbq-row{display:flex;justify-content:space-between;font-size:11.5px;padding:5px 14px;opacity:.94;}',
    '.wbq-row b{font-weight:700;font-variant-numeric:tabular-nums;}',
    '.wbq-bar{height:5px;margin:4px 14px 6px;border-radius:99px;background:rgba(255,255,255,.16);overflow:hidden;}',
    '.wbq-bar i{display:block;height:100%;border-radius:99px;background:linear-gradient(90deg,#38e0a0,#ffd166);transition:width .3s;}',
    '.wbq-grid{display:grid;grid-template-columns:1fr 1fr;gap:7px;padding:6px 12px 12px;}',
    '.wbq-c{background:rgba(255,255,255,.1);border:1px solid rgba(255,255,255,.12);border-radius:11px;padding:7px 9px;}',
    '.wbq-c span{display:block;font-size:10px;opacity:.68;margin-bottom:2px;}',
    '.wbq-c b{font-size:14.5px;font-weight:800;font-variant-numeric:tabular-nums;}',
    '.wbq-c.c1 b{color:#ffd166;}.wbq-c.c2 b{color:#7ce7ff;}.wbq-c.c3 b{color:#ff9eb5;}.wbq-c.c4 b{color:#9dffb0;}',
    '.wbq-tip{font-size:10.5px;opacity:.6;text-align:center;padding:0 12px 10px;line-height:1.5;}',
    '.wbq-off .wbq-val{font-size:22px;}',
    '.wbq-toast{position:absolute;top:50%;left:50%;transform:translate(-50%,-50%) scale(.9);opacity:0;pointer-events:none;',
    'background:linear-gradient(135deg,#ff9f43,#ff6b81);border-radius:14px;padding:12px 16px;text-align:center;',
    'font-size:13px;font-weight:700;box-shadow:0 8px 26px rgba(0,0,0,.35);transition:.28s;white-space:nowrap;z-index:2;}',
    '.wbq-toast.on{opacity:1;transform:translate(-50%,-50%) scale(1);}',
    '.wbq-toast small{display:block;font-weight:400;font-size:11px;opacity:.9;margin-top:3px;}',
    '.wbq-pill{display:none;align-items:center;gap:8px;padding:8px 15px 8px 11px;border-radius:99px;color:#fff;cursor:pointer;',
    'background:linear-gradient(135deg,#2b1e57,#7b3f8f);border:1px solid rgba(255,255,255,.22);',
    'box-shadow:0 8px 26px rgba(20,20,60,.32);user-select:none;touch-action:none;}',
    '.wbq-pill .pv{font-size:15.5px;font-weight:800;font-variant-numeric:tabular-nums;',
    'background:linear-gradient(90deg,#ffe66d,#ff9f43,#ff6b81);background-size:200% 100%;',
    '-webkit-background-clip:text;background-clip:text;color:transparent;animation:wbqflow 4s linear infinite;}',
    '.wbq-pill .pc{font-size:10px;opacity:.7;}'
  ].join('');

  var host = document.createElement('div');
  host.id = HOST_ID;
  // 清理旧版本残留实例（旧脚本没有热替换钩子，直接移除节点并复位标记）
  try {
    var olds = document.querySelectorAll('#' + HOST_ID);
    for (var oi = 0; oi < olds.length; oi++) olds[oi].remove();
    window.__WBQ_INSTALLED__ = false;
  } catch (e) {}
  var shadow = host.attachShadow({ mode: 'open' });
  var style = document.createElement('style');
  style.textContent = css;
  var card = document.createElement('div');
  card.className = 'wbq';
  card.innerHTML = [
    '<div class="wbq-h"><span class="wbq-dot"></span><span class="wbq-t">💪 上班鼓励器<span class="wbq-v">v' + VER + '</span></span>',
    '<button class="wbq-b" data-a="s" title="设置">⚙</button><button class="wbq-b" data-a="m" title="收起成胶囊">▾</button></div>',
    '<div class="wbq-body">',
    '<div class="wbq-money"><div class="wbq-lab">今日已赚</div><div class="wbq-val">0.000</div><div class="wbq-u">元</div></div>',
    '<div class="wbq-row"><span>📅 <b class="d"></b></span><span>今日计薪 <b class="w"></b> 天</span></div>',
    '<div class="wbq-bar"><i></i></div>',
    '<div class="wbq-grid">',
    '<div class="wbq-c c1"><span>离下班</span><b class="left"></b></div>',
    '<div class="wbq-c c2"><span>距离下一个节日</span><b class="holi"></b></div>',
    '<div class="wbq-c c3"><span>时薪</span><b class="hr"></b></div>',
    '<div class="wbq-c c4"><span>今日工资</span><b class="day"></b></div>',
    '</div>',
    '<div class="wbq-tip">💡 <span class="tip"></span>　拖动标题条可放任意位置</div>',
    '</div>',
    '<div class="wbq-toast"><span class="tt"></span><small class="ts"></small></div>'
  ].join('');
  var pill = document.createElement('div');
  pill.className = 'wbq-pill';
  pill.innerHTML = '<span class="wbq-dot"></span><span>💪</span><span class="pv">0.000</span><span class="pc">拖动 / 点开</span>';
  shadow.appendChild(style);
  shadow.appendChild(card);
  shadow.appendChild(pill);
  (document.body || document.documentElement).appendChild(host);

  var $ = function (s) { return card.querySelector(s); };
  var elVal = $('.wbq-val'), elD = $('.d'), elW = $('.w'), elBar = $('.wbq-bar i'),
      elLeft = $('.left'), elHoli = $('.holi'), elHr = $('.hr'), elDay = $('.day'),
      elTip = $('.tip'), elToast = $('.wbq-toast'), elPv = pill.querySelector('.pv');

  var cfg = Object.assign({}, WB.DEFAULTS);
  var pos = null;      // {x,y} 左上角
  var min = false;     // 胶囊模式
  var ready = false;

  try {
    chrome.storage.local.get(['wbq_cfg', 'wbq_pos', 'wbq_min'], function (r) {
      if (chrome.runtime.lastError) { ready = true; applyMode(); applyPos(); render(true); return; }
      if (r && r.wbq_cfg) Object.assign(cfg, r.wbq_cfg);
      if (r && r.wbq_pos && typeof r.wbq_pos.x === 'number') pos = r.wbq_pos;
      min = !!(r && r.wbq_min);
      ready = true;
      applyMode(); applyPos(); render(true);
    });
    chrome.storage.onChanged.addListener(function (ch, area) {
      if (area !== 'local') return;
      if (ch.wbq_cfg) { Object.assign(cfg, ch.wbq_cfg.newValue || {}); render(true); }
      if (ch.wbq_min && ch.wbq_min.newValue !== min) { min = !!ch.wbq_min.newValue; applyMode(); applyPos(); }
      if (ch.wbq_pos && ch.wbq_pos.newValue) { pos = ch.wbq_pos.newValue; applyPos(); }
    });
  } catch (e) { ready = true; }

  function widgetSize() {
    var el = min ? pill : card;
    return { w: el.offsetWidth || 264, h: el.offsetHeight || 60 };
  }
  function clamp(x, y) {
    var s = widgetSize();
    x = Math.max(2, Math.min(Math.max(2, window.innerWidth - s.w - 2), x));
    y = Math.max(2, Math.min(Math.max(2, window.innerHeight - s.h - 2), y));
    return { x: Math.round(x), y: Math.round(y) };
  }
  function applyPos() {
    var s = widgetSize();
    if (!pos) pos = clamp(window.innerWidth - s.w - 14, 14);
    else pos = clamp(pos.x, pos.y);
    host.style.left = pos.x + 'px';
    host.style.top = pos.y + 'px';
    host.style.right = 'auto';
    host.style.bottom = 'auto';
  }
  function applyMode() {
    card.style.display = min ? 'none' : '';
    pill.style.display = min ? 'flex' : 'none';
  }
  function savePos() { try { chrome.storage.local.set({ wbq_pos: pos }); } catch (e) {} }
  function saveMin() { try { chrome.storage.local.set({ wbq_min: min }); } catch (e) {} }

  /* ---------- 拖拽：document 级指针监听，最稳 ---------- */
  var drag = null;
  function onDown(handle, onTap) {
    return function (e) {
      if (e.pointerType === 'mouse' && e.button !== 0) return;
      if (e.target.closest && e.target.closest('.wbq-b')) return;
      drag = {
        px: e.clientX, py: e.clientY,
        ox: (pos ? pos.x : host.offsetLeft), oy: (pos ? pos.y : host.offsetTop),
        moved: false, onTap: onTap
      };
      e.preventDefault();
    };
  }
  function onMove(e) {
    if (!drag) return;
    var dx = e.clientX - drag.px, dy = e.clientY - drag.py;
    if (!drag.moved && Math.abs(dx) + Math.abs(dy) < 3) return;
    drag.moved = true;
    pos = clamp(drag.ox + dx, drag.oy + dy);
    applyPos();
  }
  function onUp() {
    if (!drag) return;
    var moved = drag.moved, onTap = drag.onTap;
    drag = null;
    if (moved) savePos();
    else if (onTap) onTap();
  }
  document.addEventListener('pointermove', onMove, true);
  document.addEventListener('pointerup', onUp, true);
  document.addEventListener('pointercancel', onUp, true);

  var hd = card.querySelector('.wbq-h');
  hd.addEventListener('pointerdown', onDown(hd, null));
  pill.addEventListener('pointerdown', onDown(pill, function () {
    min = false; applyMode(); saveMin(); applyPos(); render();
  }));

  window.addEventListener('resize', applyPos);

  card.addEventListener('click', function (e) {
    var a = e.target.getAttribute && e.target.getAttribute('data-a');
    if (a === 's') {
      try { chrome.runtime.sendMessage({ type: 'open-options' }, function () { void chrome.runtime.lastError; }); } catch (err) {}
    } else if (a === 'm') {
      min = true; applyMode(); saveMin(); applyPos();
    }
  });

  /* ---------- 渲染与提醒 ---------- */
  var TIPS = ['工资在涨，别停', '每一秒都在变现', '今天也是搞钱的一天', '离下班更近了一点', '搬砖人，搬砖魂', '再撑撑就到手了', '你赚的是时间，也是生活'];
  var lastDate = '', lastHour = -1, tipIdx = 0, toastTimer = null;

  function beep() {
    if (!cfg.sound) return;
    try {
      var AC = window.AudioContext || window.webkitAudioContext;
      var ac = new AC();
      [880, 1174].forEach(function (f, i) {
        var o = ac.createOscillator(), g = ac.createGain();
        o.type = 'triangle'; o.frequency.value = f;
        g.gain.value = 0.06;
        o.connect(g); g.connect(ac.destination);
        o.start(ac.currentTime + i * 0.18);
        o.stop(ac.currentTime + i * 0.18 + 0.16);
      });
      setTimeout(function () { ac.close(); }, 1200);
    } catch (e) {}
  }

  function toast(t, s) {
    if (!min) {
      $('.tt').textContent = t;
      $('.ts').textContent = s || '';
      elToast.classList.add('on');
      clearTimeout(toastTimer);
      toastTimer = setTimeout(function () { elToast.classList.remove('on'); }, 6000);
    }
    beep();
    try {
      chrome.runtime.sendMessage({ type: 'notify', title: t, body: s || '' }, function () { void chrome.runtime.lastError; });
    } catch (e) {}
  }

  function render(force) {
    var st = WB.buildStatus(cfg);
    var digits = cfg.digits == null ? 3 : cfg.digits;

    if (st.dateStr !== lastDate) { lastDate = st.dateStr; lastHour = -1; }
    if (force) lastHour = st.hourlyCount;

    var money;
    if (st.state === 'work' || st.state === 'lunch') money = st.totalWorkSec > 0 ? st.dayIncome / st.totalWorkSec * st.elapsedSec : 0;
    else if (st.state === 'pre') money = 0;
    else if (st.state === 'over') money = st.dayIncome;
    else money = st.earnedNow;
    var mStr = WB.fmtMoney(money, digits);
    elVal.textContent = mStr;
    elPv.textContent = mStr;

    elD.textContent = st.dateStr.slice(5).replace('-', '/') + ' ' + st.weekday;
    elW.textContent = st.workdays;
    elHr.textContent = st.totalWorkSec > 0 ? '¥' + WB.fmtMoney(st.dayIncome / (st.totalWorkSec / 3600), 2) : '—';
    elDay.textContent = '¥' + WB.fmtMoney(st.dayIncome, 2);

    if (st.rest) {
      card.classList.add('wbq-off');
      $('.wbq-lab').textContent = '今天不上班';
      $('.wbq-u').textContent = st.nextWorkIn > 0 ? st.nextWorkIn + ' 天后上班' : '好好休息';
      elLeft.textContent = '自由';
      elBar.style.width = '100%';
      elTip.textContent = '休息日也要开心';
    } else {
      card.classList.remove('wbq-off');
      $('.wbq-lab').textContent = st.state === 'over' ? '今日已到账' : '今日已赚';
      $('.wbq-u').textContent = '元 · 每 0.1 秒跳动';
      if (st.state === 'pre') {
        elLeft.textContent = '未上班';
        elBar.style.width = '0%';
        elTip.textContent = '上班 ' + cfg.st + '　下班 ' + cfg.et;
      } else if (st.state === 'lunch') {
        elLeft.textContent = '午休中';
        elBar.style.width = '62%';
        elTip.textContent = '吃完饭再搬砖';
      } else if (st.state === 'over') {
        elLeft.textContent = '已下班';
        elBar.style.width = '100%';
        elTip.textContent = '今天的钱赚完了';
      } else {
        elLeft.textContent = (st.remainSec / 3600).toFixed(1) + ' h';
        elBar.style.width = Math.max(1, Math.min(100, st.elapsedSec / st.totalWorkSec * 100)).toFixed(1) + '%';
        elTip.textContent = TIPS[tipIdx % TIPS.length];
      }
    }
    if (st.next) elHoli.textContent = st.next.days + ' 天·' + st.next.name;
    else elHoli.textContent = '—';

    if (st.now.getSeconds() === 0) tipIdx++;

    if (!st.rest && st.state === 'work' && cfg.hourly) {
      if (st.hourlyCount > 0 && st.hourlyCount !== lastHour && lastHour >= 0) {
        toast('🚬 满 1 小时啦，可以抽支烟', '已搬砖 ' + st.hourlyCount + ' 小时 · 到手 ¥' + WB.fmtMoney(money, 2));
      }
      lastHour = st.hourlyCount;
    } else if (st.hourlyCount === 0) {
      lastHour = 0;
    }
  }

  var timer = setInterval(render, 100);
  applyMode(); applyPos(); render(true);

  /* ---------- 销毁钩子：供新版脚本热替换 ---------- */
  window.__WBQ_DESTROY__ = function () {
    clearInterval(timer);
    document.removeEventListener('pointermove', onMove, true);
    document.removeEventListener('pointerup', onUp, true);
    document.removeEventListener('pointercancel', onUp, true);
    window.removeEventListener('resize', applyPos);
    if (host.parentNode) host.parentNode.removeChild(host);
    window.__WBQ_VER__ = null;
  };
})();
