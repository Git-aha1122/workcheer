/* 上班鼓励器 - 设置页逻辑（外链脚本，符合 MV3 CSP） */
(function () {
  'use strict';

  var $ = function (id) { return document.getElementById(id); };
  var salary = $('salary'), st = $('st'), et = $('et'), lunch = $('lunch'),
      hourly = $('hourly'), sound = $('sound'), save = $('save'), ok = $('ok'),
      pDay = $('p-day'), pWd = $('p-wd'), pHoli = $('p-holi');

  var cfg = Object.assign({}, WB.DEFAULTS);

  try {
    document.getElementById('ver').textContent = 'v' + chrome.runtime.getManifest().version;
  } catch (e) {}

  function segVal(id) {
    var on = document.querySelector('#' + id + ' button.on');
    return on ? on.getAttribute('data-v') : null;
  }

  function grab() {
    return {
      salary: Number(salary.value) || 0,
      we: segVal('we') || 'double',
      st: st.value || '09:00',
      et: et.value || '18:00',
      lunch: Number(lunch.value) || 0,
      hourly: hourly.checked,
      sound: sound.checked,
      digits: Number(segVal('dg') || 3),
      nudge: true
    };
  }

  function preview() {
    var s = WB.buildStatus(grab());
    pDay.textContent = '¥' + WB.fmtMoney(s.dayIncome, 2);
    pWd.textContent = s.workdays + ' 天';
    pHoli.textContent = s.next ? (s.next.days + ' 天后 ' + s.next.name) : '—';
  }

  function paint() {
    salary.value = cfg.salary;
    st.value = cfg.st;
    et.value = cfg.et;
    lunch.value = cfg.lunch;
    hourly.checked = !!cfg.hourly;
    sound.checked = !!cfg.sound;
    var dg = String(cfg.digits == null ? 3 : cfg.digits);
    document.querySelectorAll('#we button').forEach(function (b) {
      b.classList.toggle('on', b.getAttribute('data-v') === cfg.we);
    });
    document.querySelectorAll('#dg button').forEach(function (b) {
      b.classList.toggle('on', b.getAttribute('data-v') === dg);
    });
    preview();
  }

  document.querySelectorAll('.segs').forEach(function (g) {
    g.addEventListener('click', function (e) {
      var b = e.target.closest('button');
      if (!b) return;
      g.querySelectorAll('button').forEach(function (x) { x.classList.remove('on'); });
      b.classList.add('on');
      preview();
    });
  });
  [salary, st, et, lunch].forEach(function (i) { i.addEventListener('input', preview); });
  hourly.addEventListener('change', preview);
  sound.addEventListener('change', preview);

  save.addEventListener('click', function () {
    cfg = grab();
    chrome.storage.local.set({ wbq_cfg: cfg }, function () {
      if (chrome.runtime.lastError) {
        ok.textContent = '　✗ 保存失败：' + chrome.runtime.lastError.message;
        ok.style.color = '#ff9eb5';
      } else {
        ok.textContent = '　✓ 已保存，所有网页立即生效';
        ok.style.color = '#9dffb0';
      }
      ok.classList.add('on');
      setTimeout(function () { ok.classList.remove('on'); }, 2600);
    });
  });

  chrome.storage.local.get('wbq_cfg', function (r) {
    if (r && r.wbq_cfg) Object.assign(cfg, r.wbq_cfg);
    paint();
  });
})();
