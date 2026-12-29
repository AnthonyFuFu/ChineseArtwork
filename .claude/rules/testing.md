---
paths:
  - "ChineseArtwork.Tests/**"
---

# 測試

- 每個 API 至少測：成功、輸入錯誤、沒登入、不是本人。
- 回應的欄位名稱要有測試；改名會讓已安裝的 App 壞掉。
- 修正錯誤時，先寫一個會失敗的測試再修。

## 本專案的做法

- 後台不使用前端框架，樣式在 `wwwroot/css/admin/admin.css`；改完在 1440、768、375 寬度各看一次。介面不使用 emoji。
- `Controllers`、`Services`、`Utils` 的行覆蓋率要在 70% 以上，CI 會檢查，本機的 `dotnet test` 不會。
- 測試用 `ApiFactory` 啟動網站，不會真的寄信或連到 Google。
