---
paths:
  - "**/Areas/Admin/**"
  - "**/wwwroot/css/**"
  - "**/wwwroot/js/**"
---

# 後台：版型、響應式與無障礙

## 版型與元件

- 外框只在 `_Layout.cshtml` 與 `_Head.cshtml`；頁面只寫自己的內容，並設定 `ViewData["Title"]`。
- 兩頁以上使用的區塊寫成 Partial View；側欄由 `Permissions.Menu` 產生，不手寫連結。
- 沒有 JavaScript 時，新增、修改、刪除仍要能使用；JavaScript 只用來加強。
- 篩選與分頁放網址參數，重新整理後維持不變。
- 刪除要先確認，完成後說明結果。整個後台不讓搜尋引擎收錄。

## 響應式

- 每次改畫面都在 1440、768、375 寬度各看一次：標題與內容對齊、沒有橫向捲動、文字沒有被切掉。
- 版面用 Grid、Flexbox 與 `minmax(0, 1fr)`、`clamp()` 自然伸縮，內容放不下時才加斷點；不寫死寬高。
- 沿用檔案裡已有的斷點，不為單一裝置新增特殊寬度。
- 手機上可點的範圍至少 44×44px；只有滑鼠移過才出現的功能，觸控也要能使用。
- 用長標題、空資料與大量資料各檢查一次，不要只看剛好的內容。

## 無障礙

- 用正確的 HTML：換頁用連結，動作用 `<button type="button">`，不要在 `div` 上綁點擊。
- 每頁只有一個 `h1`，標題層級不跳級；主要內容放在唯一的 `<main>`。
- 每個輸入欄位都有 `<label>` 或 `aria-label`，不能只靠 placeholder。只有圖示的按鈕要有 `aria-label`，裝飾圖示加 `aria-hidden="true"`。
- 有意義的圖片寫 `alt`，裝飾圖片用 `alt=""`。
- 只用鍵盤要能完成所有操作：Tab 順序合理、看得到焦點、Esc 能關閉選單與對話框，關閉後焦點回到原本的按鈕。
- 開關與選取狀態用 `aria-expanded`、`aria-pressed`、`aria-current` 表示；狀態更新用 `role="status"`，錯誤用 `role="alert"`。
- 文字與背景對比至少 4.5:1（大字 3:1）；不能只用顏色表達意思。
- 尊重 `prefers-reduced-motion`；會自動播放的內容要能暫停。
