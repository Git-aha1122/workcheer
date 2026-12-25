/* 上班鼓励器 - 后台：自动注入、通知、面板指令 */

// 向所有已打开的普通网页注入卡片（重复注入由 content.js 自行去重）
function injectAll(cb) {
  chrome.tabs.query({ url: ['http://*/*', 'https://*/*'] }, function (tabs) {
    var n = 0;
    (tabs || []).forEach(function (t) {
      if (!t.id) return;
      chrome.scripting.executeScript({
        target: { tabId: t.id },
        files: ['engine.js', 'content.js']
      }).catch(function () {});
      n++;
    });
    if (cb) cb(n);
  });
}

// 安装 / 更新 / 浏览器启动后，自动点亮已有标签页
chrome.runtime.onInstalled.addListener(function () { injectAll(); });
chrome.runtime.onStartup.addListener(function () { injectAll(); });

chrome.runtime.onMessage.addListener(function (msg, sender, sendResponse) {
  if (msg && msg.type === 'open-options') {
    chrome.runtime.openOptionsPage();
    sendResponse({ ok: true });
  } else if (msg && msg.type === 'inject-all') {
    injectAll(function (n) { sendResponse({ tabs: n }); });
    return true; // 异步回复
  } else if (msg && msg.type === 'notify') {
    try {
      chrome.notifications.create({
        type: 'basic',
        iconUrl: 'icons/icon128.png',
        title: msg.title || '上班鼓励器',
        message: msg.body || '',
        priority: 2
      });
    } catch (e) {}
    sendResponse({ ok: true });
  }
  return false;
});
