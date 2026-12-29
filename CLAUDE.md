# 墨山河 ChineseArtwork（後端 API 與管理後台）

書畫網站的 Web API 與後台。.NET 8、ASP.NET Core MVC、EF Core（DB First）、SQL Server。功能與 API 一覽見 `README.md`。

三個前端共用這裡的 API：`chinese-artwork`（Angular 網站）、`chinese_artwork`（iOS，底線）、`ChineseArtworkApp`（Android）。

## 指令

- 啟動：在 `ChineseArtwork/` 執行 `dotnet run`，後台在 `/Admin`，需要本機 SQL Server
- 完成前必跑：在根目錄執行 `dotnet test`；用記憶體中的 SQLite，不需要 SQL Server
- 單一測試類別：`dotnet test --filter FullyQualifiedName~FeedbackControllerTests`

## 必須遵守

- **先問再做**：push、部署、修改正式資料庫，每次都要使用者同意；上一次的同意不能沿用。
- **改 API 要顧到三個前端**：已安裝的 App 不會立刻更新，欄位只增加，不改名、不刪除、不改型別。前台的新功能要三個前端一起做。
- **拉下來就要能跑**：這是面試展示專案，不要移除 `appsettings.json` 的本機連線字串、示範資料或範例程式；要動先問。
- 後台刻意保留 MVC 與 Razor Pages 兩種寫法對照（`Areas/Admin/Pages/Category`），不要統一成一種。
- 正式環境的密碼與金鑰不能寫進 Git，也不要顯示在輸出裡。

## 資料庫

- 建表與示範資料只寫在 `ChineseArtwork/ChineseArtworkSQL.sql`，資料表改了就更新這份檔案，不另開檔案。
- **這份檔案是給空的資料庫用的，不能對既有資料庫整份重跑**。正式站另外執行這次變更的語句（先備份），並把結果同步回檔案。
- 不使用 EF Migration。`Models/` 的實體由 `Scaffold-DbContext -Force` 產生，會被覆蓋；自訂內容寫在 partial class，例如 `ChineseArtworkContext.Defaults.cs`。
- 資料庫預設值不是 0 的狀態欄位，EF 會把 0 存成預設值；`Defaults.cs` 已處理名稱以 `Status` 結尾的欄位，其他名稱要自己加。
- 測試跑在 SQLite，SQL Server 專用的語法測不出來，要另外確認。

## 程式慣例

- 前台與 App 的登入（`SiteTokens.Scheme`，Bearer）和後台的登入（Cookie）是兩套，前台的 Token 不能進後台。會員與藝術家都能登入前台，只有藝術家能登入後台。
- API 的錯誤回傳 `{ message }`，內容是可以直接給使用者看的中文。
- 不用登入就能寫入的 API，要用 `AttemptLimiter` 限制次數。
- 後台 Controller 繼承 `AdminController`，表單用 `BindAsync` 列出允許的欄位，不要直接繫結整個實體。
- 新增後台頁面時，`Permissions.Menu` 與 SQL 的 `function` 第 2 層要一起改，Controller 加上 `[Authorize(Roles = Permissions.X)]`。
- 圖片存在 `wwwroot/upload`，不進 Git；資料庫只存 `/upload/...` 路徑。

## 畫面與測試

- 後台不使用前端框架，樣式在 `wwwroot/css/admin/admin.css`；改完在 1440、768、375 寬度各看一次。介面不使用 emoji。
- `Controllers`、`Services`、`Utils` 的行覆蓋率要在 70% 以上，CI 會檢查，本機的 `dotnet test` 不會。
- 測試用 `ApiFactory` 啟動網站，不會真的寄信或連到 Google。

## 發布

push 到 `master` 後，CI 會測試並建立版本 tag `1.0.N`；正式站由 `ApplicationDelivery` 專案的 `scripts/release.sh chinese-artwork 1.0.N` 部署。API 有變動時，先部署後端再發布前端。
