# 系統設計：分層與責任

| 層 | 位置 | 負責 | 不可以 |
| --- | --- | --- | --- |
| API | `Controllers/` | 路徑、輸入檢查、狀態碼、公開欄位 | 寄信、複雜規則 |
| 後台 | `Areas/Admin/` | 頁面、表單、權限 | 複製 API 的規則 |
| 規則 | `Services/` | 商業規則、外部服務、限制次數 | 回傳 `IActionResult` |
| 資料 | `Models/` | EF Core 實體 | 直接回傳給前台 |

- 簡單的公開查詢可以在 Controller 直接用 `DbContext`，例如 `CoupletController`；不要為了形式再包一層 Repository。
- API 與後台共用的功能只寫一份 Service，例如 `ChatService`。
- 服務回傳結果物件（例如 `ChatResult`），由 Controller 轉成狀態碼。
- 注入的生命週期：使用 `DbContext` 的服務用 Scoped；Singleton 不能注入 Scoped。
- `AttemptLimiter` 存在記憶體，只適用單一實例。要增加實例之前，必須先改為共用儲存。
- 寄信等較慢的工作不能讓使用者等待，失敗也不能讓主要操作失敗。

## 本專案的做法

- 前台與 App 的登入（`SiteTokens.Scheme`，Bearer）和後台的登入（Cookie）是兩套，前台的 Token 不能進後台。會員與藝術家都能登入前台，只有藝術家能登入後台。
- API 的錯誤回傳 `{ message }`，內容是可以直接給使用者看的中文。
- 不用登入就能寫入的 API，要用 `AttemptLimiter` 限制次數。
- 後台 Controller 繼承 `AdminController`，表單用 `BindAsync` 列出允許的欄位，不要直接繫結整個實體。
- 新增後台頁面時，`Permissions.Menu` 與 SQL 的 `function` 第 2 層要一起改，Controller 加上 `[Authorize(Roles = Permissions.X)]`。
- 圖片存在 `wwwroot/upload`，不進 Git；資料庫只存 `/upload/...` 路徑。
