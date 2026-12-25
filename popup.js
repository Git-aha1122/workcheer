/* 上班鼓励器 - 弹出面板逻辑 */
(function () {
  'use strict';
  try {
    document.getElementById('ver').textContent = 'v' + chrome.runtime.getManifest().version;
  } catch (e) {}
  var cfg = Object.assign({}, WB.DEFAULTS);
  chrome.storage.local.get('wbq_cfg', function (r) {
    if (r && r.wbq_cfg) Object.assign(cfg, r.wbq_cfg);
    render();
  });
  chrome.storage.onChanged.addListener(function (ch, area) {
    if (area === 'local' && ch.wbq_cfg) { Object.assign(cfg, ch.wbq_cfg.newValue || {}); render(); }
  });

  var digits = 3;
  function render() {
    var st = WB.buildStatus(cfg);
    digits = cfg.digits == null ? 3 : cfg.digits;

    var money;
    if (st.state === 'work' || st.state === 'lunch') money = st.dayIncome / st.totalWorkSec * st.elapsedSec;
    else if (st.state === 'pre') money = 0;
    else if (st.state === 'over') money = st.dayIncome;
    else money = st.earnedNow;
    val.textContent = WB.fmtMoney(money, digits);

    if (st.rest) {
      document.querySelector('.lab').textContent = '今天不上班';
      u.textContent = st.nextWorkIn > 0 ? st.nextWorkIn + ' 天后上班 · 好好休息' : '好好休息';
      left.textContent = '自由';
    } else {
      document.querySelector('.lab').textContent = st.state === 'over' ? '今日已到账' : '今日已赚';
      u.textContent = '元 · 每 0.1 秒跳动';
      if (st.state === 'pre') left.textContent = '未上班';
      else if (st.state === 'lunch') left.textContent = '午休中';
      else if (st.state === 'over') left.textContent = '已下班';
      else left.textContent = (st.remainSec / 3600).toFixed(1) + ' 小时';
    }
    d.textContent = st.dateStr.slice(5).replace('-', '/') + ' ' + st.weekday;
    w.textContent = st.workdays;
    holi.textContent = st.next ? (st.next.days + ' 天·' + st.next.name) : '—';
  }
  setInterval(render, 100);

  settings.addEventListener('click', function () { chrome.runtime.openOptionsPage(); });

  inject.addEventListener('click', function () {
    stLine();
    chrome.runtime.sendMessage({ type: 'inject-all' }, function (resp) {
      stLine(resp && resp.tabs ? ('已向 ' + resp.tabs + ' 个网页注入卡片，切过去看看') : '注入指令已发送');
    });
  });
  var stEl = document.getElementById('st');
  function stLine(t) { stEl.textContent = t || '正在注入…'; }
})();
