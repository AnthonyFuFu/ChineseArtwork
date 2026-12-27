// 訊息頁：左邊是對話清單，右邊是正在看的對話；手機上一次只顯示一邊
const ROOMS_INTERVAL = 20_000;
const MESSAGES_INTERVAL = 4000;
const PAGE_SIZE = 100; // 後端一次最多回傳的訊息數

const chat = document.getElementById('chat');
const base = chat.dataset.url.replace(/\/Index$/, '');
const roomList = chat.querySelector('.chat-rooms');
const hint = chat.querySelector('.chat-hint');
const head = chat.querySelector('.chat-head');
const list = chat.querySelector('.chat-list');
const form = chat.querySelector('.chat-form');
const input = form.elements.text;
const submit = form.querySelector('button');
const problem = form.querySelector('.error');

let rooms = null;
let roomId = null;
/** 正在看的對話，由舊到新；還沒載入時為 null */
let messages = null;
let hasEarlier = false;
/** 每個對話還沒送出的文字 */
const drafts = new Map();

/** 建立元素；內容一律當成文字，不解析 HTML */
function element(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text !== undefined) node.textContent = text;
  return node;
}

/** 今天的訊息只顯示時間，其他加上日期 */
function formatTime(time) {
  const date = new Date(time);
  const now = new Date();
  const clock = `${date.getHours()}:${String(date.getMinutes()).padStart(2, '0')}`;
  if (date.toDateString() === now.toDateString()) return clock;
  const day = `${date.getMonth() + 1}/${date.getDate()}`;
  return date.getFullYear() === now.getFullYear() ? `${day} ${clock}` : `${date.getFullYear()}/${day} ${clock}`;
}

/** 失敗時丟出可以給使用者看的原因 */
async function request(path, options) {
  let response;
  try {
    response = await fetch(`${base}/${path}`, options);
  } catch {
    throw new Error('連不上伺服器，請稍後再試');
  }
  if (response.redirected) { // 登入已經過期，被轉到登入頁
    location.reload();
    throw new Error('登入已經過期');
  }
  if (response.ok) return response.json();
  const reason = await response.json().then((body) => body.message, () => null);
  throw new Error(reason ?? (response.status === 404 ? '找不到這個對話' : '發生問題，請重新整理後再試'));
}

function avatar(room) {
  const box = element('span', 'chat-avatar', [...room.name.trim()][0] ?? '');
  box.ariaHidden = 'true';
  if (room.avatarUrl) {
    const image = new Image();
    image.alt = '';
    image.onload = () => box.replaceChildren(image);
    image.src = room.avatarUrl;
  }
  return box;
}

function showRooms() {
  document.dispatchEvent(new CustomEvent('unread', { detail: rooms.reduce((sum, room) => sum + room.unread, 0) }));
  if (rooms.length === 0) {
    roomList.replaceChildren(element('p', 'empty', '還沒有人傳訊息給你。'));
    return;
  }
  const focused = document.activeElement?.closest('.chat-room')?.href;
  roomList.replaceChildren(...rooms.map((room) => {
    const link = element('a', 'chat-room');
    link.href = `${base}?room=${room.id}`;
    link.dataset.room = room.id;
    if (room.id === roomId) link.setAttribute('aria-current', 'true');
    const text = element('span', 'chat-room-text');
    text.append(element('b', '', room.name), element('span', 'chat-last', room.lastText));
    const side = element('span', 'chat-room-side');
    side.append(element('time', '', formatTime(room.lastTime)));
    if (room.unread) {
      const badge = element('span', 'badge', room.unread);
      badge.append(element('span', 'sr-only', ' 則未讀'));
      side.append(badge);
    }
    link.append(avatar(room), text, side);
    return link;
  }));
  if (focused) [...roomList.children].find((link) => link.href === focused)?.focus();
  showHead();
}

function showHead() {
  const name = rooms?.find((room) => room.id === roomId)?.name;
  if (name) head.querySelector('h2').textContent = name;
}

function bubble(message) {
  const item = element('div', message.isMine ? 'chat-message is-mine' : 'chat-message');
  const body = element('div', 'chat-bubble');
  if (message.artwork) body.append(element('small', '', `詢問作品〈${message.artwork}〉`));
  body.append(element('p', '', message.text));
  item.append(body, element('time', '', formatTime(message.time)));
  return item;
}

function showMessages() {
  const nodes = messages.map(bubble);
  if (hasEarlier) {
    const earlier = element('button', 'button button-small chat-earlier', '看更早的訊息');
    earlier.type = 'button';
    earlier.onclick = loadEarlier;
    nodes.unshift(earlier);
  }
  list.replaceChildren(...nodes);
}

/** 定時更新和送出可能拿到同一則，以編號去除重複 */
function add(added) {
  const known = new Set(messages?.map((message) => message.id));
  const fresh = added.filter((message) => !known.has(message.id));
  if (messages && fresh.length === 0) return;
  // 往上翻看舊訊息時，不因為對方傳來新訊息而被拉到最下面
  const isAtEnd = !messages || list.scrollHeight - list.scrollTop - list.clientHeight < 80 || fresh.some((message) => message.isMine);
  const top = list.scrollTop;
  form.hidden = false;
  messages = [...(messages ?? []), ...fresh].sort((a, b) => a.id - b.id);
  showMessages();
  list.scrollTop = isAtEnd ? list.scrollHeight : top;
}

async function refreshRooms() {
  try {
    rooms = await request('Rooms');
    showRooms();
  } catch (error) {
    if (!rooms) roomList.replaceChildren(element('p', 'empty', error.message)); // 已經有內容時，下次再試就好
  }
}

async function refreshMessages() {
  const id = roomId;
  if (id === null) return;
  try {
    const isFirst = messages === null;
    const last = messages?.at(-1);
    const loaded = await request(`Room/${id}${last ? `?after=${last.id}` : ''}`);
    if (id !== roomId) return; // 等待期間換了對話
    if (isFirst && messages === null) hasEarlier = loaded.length === PAGE_SIZE;
    add(loaded);
    const room = rooms?.find((item) => item.id === id);
    if (loaded.length > 0 && (isFirst || room?.unread || !loaded.at(-1).isMine)) await refreshRooms();
  } catch (error) {
    if (id === roomId && messages === null) list.replaceChildren(element('p', 'empty', error.message));
  }
}

async function loadEarlier() {
  const id = roomId;
  hasEarlier = false;
  try {
    const earlier = await request(`Room/${id}?before=${messages[0].id}`);
    if (id !== roomId) return;
    const fromBottom = list.scrollHeight - list.scrollTop;
    hasEarlier = earlier.length === PAGE_SIZE;
    messages = [...earlier, ...messages];
    showMessages();
    list.scrollTop = list.scrollHeight - fromBottom; // 原本看到的那一則留在同樣的位置
  } catch {
    if (id === roomId) hasEarlier = true;
  }
}

/** 依網址的 ?room= 開啟對話 */
function open() {
  const value = Number(new URLSearchParams(location.search).get('room'));
  const next = Number.isInteger(value) && value > 0 ? value : null;
  if (roomId !== null) drafts.set(roomId, input.value);
  roomId = next;
  messages = null;
  hasEarlier = false;
  problem.textContent = '';
  input.value = drafts.get(roomId) ?? '';
  chat.classList.toggle('is-open', roomId !== null);
  hint.hidden = roomId !== null;
  head.hidden = list.hidden = roomId === null;
  form.hidden = true; // 載入後才能回覆
  head.querySelector('h2').textContent = '';
  list.replaceChildren(element('p', 'empty', '載入中…'));
  if (rooms) showRooms();
  refreshMessages();
}

function go(room) {
  history.pushState(null, '', room ? `${base}?room=${room}` : base);
  open();
}

roomList.addEventListener('click', (event) => {
  const link = event.target.closest('.chat-room');
  if (!link || event.ctrlKey || event.metaKey || event.shiftKey) return;
  event.preventDefault();
  go(link.dataset.room);
});
head.querySelector('.chat-close').addEventListener('click', () => go(null));
window.addEventListener('popstate', open);

// 注音等輸入法選字時的 Enter 不算送出
input.addEventListener('keydown', (event) => {
  if (event.key !== 'Enter' || event.shiftKey || event.isComposing) return;
  event.preventDefault();
  if (!submit.disabled) form.requestSubmit();
});

form.addEventListener('submit', async (event) => {
  event.preventDefault();
  event.stopPropagation(); // 不套用整頁送出時停用按鈕的處理
  const id = roomId;
  if (!input.value.trim() || submit.disabled) return;
  submit.disabled = true;
  problem.textContent = '';
  try {
    const { message } = await request(`Send/${id}`, { method: 'POST', body: new FormData(form) });
    drafts.delete(id);
    if (id === roomId) {
      input.value = '';
      add([message]);
    }
    await refreshRooms();
  } catch (error) {
    if (id === roomId) problem.textContent = error.message;
  } finally {
    submit.disabled = false;
  }
});

setInterval(() => document.hidden || refreshRooms(), ROOMS_INTERVAL);
setInterval(() => document.hidden || refreshMessages(), MESSAGES_INTERVAL);
document.addEventListener('visibilitychange', () => {
  if (document.hidden) return;
  refreshRooms();
  refreshMessages();
});

refreshRooms();
open();
