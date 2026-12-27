// 手機的選單
const toggle = document.querySelector('.menu-toggle');
toggle.addEventListener('click', () => {
  const isOpen = document.body.classList.toggle('menu-open');
  toggle.setAttribute('aria-expanded', String(isOpen));
  toggle.textContent = isOpen ? '關閉' : '選單';
});

// 刪除前確認：data-confirm 是要告訴使用者的影響
const dialog = document.getElementById('confirm');
document.addEventListener('click', (event) => {
  const button = event.target.closest('[data-confirm]');
  if (!button) return;
  event.preventDefault();
  dialog.querySelector('p').textContent = button.dataset.confirm;
  dialog.returnValue = '';
  dialog.onclose = () => {
    if (dialog.returnValue === 'yes') button.form.requestSubmit(Object.assign(button, { formNoValidate: true }));
  };
  dialog.showModal();
});

// 篩選選單一改就查詢
for (const control of document.querySelectorAll('[data-submit]')) {
  control.addEventListener('change', () => control.form.requestSubmit());
}

// 查詢時不把空白的條件放進網址
for (const form of document.querySelectorAll('form.filters')) {
  form.addEventListener('formdata', ({ formData }) => {
    for (const [name, value] of [...formData]) if (value === '') formData.delete(name);
  });
}

// 選了圖片先預覽
for (const input of document.querySelectorAll('[data-preview]')) {
  input.addEventListener('change', () => {
    const preview = input.parentElement.querySelector('.preview');
    if (!input.files[0]) return;
    preview.src = URL.createObjectURL(input.files[0]);
    preview.hidden = false;
    input.parentElement.querySelector('.image-missing')?.remove();
  });
}

// 送出後停用按鈕，避免重複新增
document.addEventListener('submit', (event) => {
  if (event.target.method !== 'post') return;
  setTimeout(() => event.target.querySelectorAll('button[type=submit]').forEach((button) => (button.disabled = true)));
});

// 圖檔不在伺服器上時說清楚，不顯示破圖
function showMissing(image) {
  if (image.hidden) return;
  const note = document.createElement('span');
  note.className = `${image.className} image-missing`;
  note.textContent = image.classList.contains('thumbnail') ? '缺檔' : '圖檔不存在';
  image.before(note);
  image.hidden = true;
}
document.addEventListener('error', (event) => event.target.tagName === 'IMG' && showMissing(event.target), true);
for (const image of document.images) if (image.getAttribute('src') && image.complete && !image.naturalWidth) showMissing(image);

// 選單上的未讀訊息數；在訊息頁由 messages.js 更新，其他頁面定時詢問
const unreadBadge = document.querySelector('.nav-link .badge');
const unreadLink = document.querySelector('.topbar-unread');
function showUnread(count) {
  unreadBadge.hidden = unreadLink.hidden = count === 0;
  unreadBadge.firstChild.textContent = count > 99 ? '99+' : count;
  unreadLink.textContent = `${count} 則新訊息`;
}
document.addEventListener('unread', (event) => showUnread(event.detail));
if (!document.getElementById('chat')) {
  const refreshUnread = async () => {
    if (document.hidden) return;
    try {
      const response = await fetch(unreadBadge.dataset.url);
      if (response.ok && !response.redirected) showUnread(await response.json());
    } catch {
      // 連不上時下次再試
    }
  };
  refreshUnread();
  setInterval(refreshUnread, 20_000);
  document.addEventListener('visibilitychange', refreshUnread);
}
