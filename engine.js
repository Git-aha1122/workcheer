/* 上班鼓励器 - 共享计算引擎（纯函数，无副作用） */
(function (global) {
  'use strict';

  // 国务院办公厅发布的 2026 / 2027 年节假日安排（含调休补班日）
  // 值：'休' + 节日名 = 放假；'班' = 周末调休上班
  var WEEKEND_ER = {
    // ---- 2026 ----
    '2026-01-01': '元旦', '2026-01-02': '元旦', '2026-01-03': '元旦',
    '2026-02-15': '春节', '2026-02-16': '春节', '2026-02-17': '春节', '2026-02-18': '春节',
    '2026-02-19': '春节', '2026-02-20': '春节', '2026-02-21': '春节', '2026-02-22': '春节', '2026-02-23': '春节',
    '2026-04-04': '清明节', '2026-04-05': '清明节', '2026-04-06': '清明节',
    '2026-05-01': '劳动节', '2026-05-02': '劳动节', '2026-05-03': '劳动节', '2026-05-04': '劳动节', '2026-05-05': '劳动节',
    '2026-06-19': '端午节', '2026-06-20': '端午节', '2026-06-21': '端午节',
    '2026-09-25': '中秋节', '2026-09-26': '中秋节', '2026-09-27': '中秋节',
    '2026-10-01': '国庆节', '2026-10-02': '国庆节', '2026-10-03': '国庆节', '2026-10-04': '国庆节',
    '2026-10-05': '国庆节', '2026-10-06': '国庆节', '2026-10-07': '国庆节',
    '2026-01-04': '班', '2026-02-14': '班', '2026-02-28': '班', '2026-05-09': '班', '2026-09-20': '班', '2026-10-10': '班',
    // ---- 2027 ----
    '2027-01-01': '元旦', '2027-01-02': '元旦', '2027-01-03': '元旦',
    '2027-02-05': '春节', '2027-02-06': '春节', '2027-02-07': '春节', '2027-02-08': '春节',
    '2027-02-09': '春节', '2027-02-10': '春节', '2027-02-11': '春节', '2027-02-12': '春节', '2027-02-13': '春节',
    '2027-04-03': '清明节', '2027-04-04': '清明节', '2027-04-05': '清明节',
    '2027-05-01': '劳动节', '2027-05-02': '劳动节', '2027-05-03': '劳动节', '2027-05-04': '劳动节', '2027-05-05': '劳动节',
    '2027-06-09': '端午节',
    '2027-09-15': '中秋节',
    '2027-10-01': '国庆节', '2027-10-02': '国庆节', '2027-10-03': '国庆节', '2027-10-04': '国庆节',
    '2027-10-05': '国庆节', '2027-10-06': '国庆节', '2027-10-07': '国庆节',
    '2027-01-31': '班', '2027-02-14': '班', '2027-05-08': '班', '2027-09-26': '班', '2027-10-09': '班'
  };

  var WD = ['周日', '周一', '周二', '周三', '周四', '周五', '周六'];
  var DEFAULTS = {
    salary: 8000,        // 月薪（元）
    we: 'double',        // double=双休 single=单休(周日休) none=全年无休
    st: '09:00',         // 上班点
    et: '18:00',         // 下班点
    lunch: 1,            // 午休小时
    hourly: true,        // 每小时整点提醒
    nudge: true,         // 每 60 分钟轻提醒
    sound: false,        // 提示音
    digits: 3            // 金额小数位
  };

  function pad2(n) { return n < 10 ? '0' + n : '' + n; }
  function fmtKey(d) { return d.getFullYear() + '-' + pad2(d.getMonth() + 1) + '-' + pad2(d.getDate()); }

  function parseTime(str, def) {
    var m = /^(\d{1,2}):(\d{2})$/.exec(String(str || '').trim());
    if (!m) return def;
    var h = Math.min(23, +m[1]), mi = Math.min(59, +m[2]);
    return h * 3600 + mi * 60;
  }

  // 当天是否休息（we: double/single/none）
  function isRest(d, we) {
    var v = WEEKEND_ER[fmtKey(d)];
    if (v) return v !== '班' ? v : false;      // 节假日=休；调休班日=上班
    var g = d.getDay();
    if (we === 'none') return false;
    if (we === 'single') return g === 0 ? '周末' : false;
    return (g === 0 || g === 6) ? '周末' : false;
  }

  // 某月计薪上班天数（按法定调休 + 单双休）
  function calcWorkdays(y, m, we) {
    var last = new Date(y, m + 1, 0).getDate(), n = 0;
    for (var i = 1; i <= last; i++) if (!isRest(new Date(y, m, i), we)) n++;
    return n;
  }

  // 下一个法定节假日
  function nextHoliday(from) {
    var d = new Date(from.getFullYear(), from.getMonth(), from.getDate() + 1);
    for (var i = 0; i < 400; i++) {
      var v = WEEKEND_ER[fmtKey(d)];
      if (v && v !== '班') return { name: v, date: new Date(d.getTime()) };
      d = new Date(d.getFullYear(), d.getMonth(), d.getDate() + 1);
    }
    return null;
  }

  function fmtMoney(v, digits) {
    digits = digits == null ? 3 : digits;
    return Number(v || 0).toLocaleString('zh-CN', { minimumFractionDigits: digits, maximumFractionDigits: digits });
  }

  function fmtDur(sec) {
    sec = Math.max(0, Math.round(sec));
    var h = Math.floor(sec / 3600), m = Math.floor((sec % 3600) / 60);
    if (h > 0) return h + ' 小时 ' + pad2(m) + ' 分';
    return m + ' 分 ' + pad2(sec % 60) + ' 秒';
  }
  function fmtDurSec(sec) {
    sec = Math.max(0, Math.round(sec));
    return Math.floor(sec / 3600) + ':' + pad2(Math.floor((sec % 3600) / 60)) + ':' + pad2(sec % 60);
  }

  // 核心：当前时刻的完整状态
  function buildStatus(cfg) {
    cfg = Object.assign({}, DEFAULTS, cfg || {});
    var now = new Date();
    var we = cfg.we;
    var workdays = calcWorkdays(now.getFullYear(), now.getMonth(), we);
    var dayIncome = (Number(cfg.salary) > 0 && workdays > 0) ? Number(cfg.salary) / workdays : 0;
    var perSec = dayIncome / 86400;

    var start = parseTime(cfg.st, 9 * 3600);
    var end = parseTime(cfg.et, 18 * 3600);
    var lunch = Math.max(0, Number(cfg.lunch) || 0) * 3600;

    var rest = isRest(now, we);
    var restName = (typeof rest === 'string') ? rest : '';
    var secs = now.getHours() * 3600 + now.getMinutes() * 60 + now.getSeconds() + now.getMilliseconds() / 1000;

    var sessions = [];
    var scheduled = end > start;
    if (!rest && scheduled) {
      if (lunch > 0 && (end - start) > lunch + 120) {
        var ls = Math.min(Math.max(12 * 3600, start + 1800), end - lunch - 1800);
        var le = ls + lunch;
        sessions.push([start, ls], [le, end]);
      } else {
        sessions.push([start, end]);
      }
    }
    var totalWorkSec = sessions.reduce(function (t, s) { return t + (s[1] - s[0]); }, 0);
    var elapsedSec = sessions.reduce(function (t, s) { return t + Math.min(Math.max(secs - s[0], 0), s[1] - s[0]); }, 0);
    var remainSec = sessions.reduce(function (t, s) { return t + Math.min(Math.max(s[1] - secs, 0), s[1] - s[0]); }, 0);

    var inSession = sessions.some(function (s) { return secs >= s[0] && secs < s[1]; });
    var state;
    if (rest || !scheduled) state = 'off';
    else if (secs < start) state = 'pre';
    else if (inSession) state = 'work';
    else if (secs > end) state = 'over';
    else state = 'lunch';

    var hourlyCount = 0;
    if (state !== 'off') {
      hourlyCount = sessions.reduce(function (t, s) { return t + Math.floor(Math.min(Math.max(secs - s[0], 0), s[1] - s[0]) / 3600); }, 0);
    }

    // 下一个工作日距今天数
    var nextWorkIn = 0;
    if (state === 'off' || state === 'over') {
      for (var i = 1; i <= 14; i++) {
        var d = new Date(now.getFullYear(), now.getMonth(), now.getDate() + i);
        if (!isRest(d, we)) { nextWorkIn = i; break; }
      }
    }

    var nh = nextHoliday(now);
    var nhd = 0;
    if (nh) {
      var a = new Date(now.getFullYear(), now.getMonth(), now.getDate());
      var b = new Date(nh.date.getFullYear(), nh.date.getMonth(), nh.date.getDate());
      nhd = Math.round((b - a) / 86400000);
    }

    return {
      cfg: cfg, now: now, dateStr: fmtKey(now), weekday: WD[now.getDay()],
      workdays: workdays, dayIncome: dayIncome, perSec: perSec,
      earnedNow: perSec * secs,           // 按自然日口径的“今日已赚”
      rest: !!rest, restName: restName, state: state,
      start: start, end: end, lunch: lunch,
      totalWorkSec: totalWorkSec, elapsedSec: elapsedSec, remainSec: remainSec,
      inSession: inSession, hourlyCount: hourlyCount,
      nextWorkIn: nextWorkIn,
      next: nh ? { name: nh.name, days: nhd, md: (nh.date.getMonth() + 1) + '月' + nh.date.getDate() + '日' } : null
    };
  }

  global.WEEKEND_ER = WEEKEND_ER;
  global.WB = {
    DEFAULTS: DEFAULTS, WD: WD,
    fmtKey: fmtKey, parseTime: parseTime, isRest: isRest,
    calcWorkdays: calcWorkdays, nextHoliday: nextHoliday,
    buildStatus: buildStatus, fmtMoney: fmtMoney, fmtDur: fmtDur, fmtDurSec: fmtDurSec, pad2: pad2
  };
})(typeof window !== 'undefined' ? window : globalThis);
