# 墨山河 ChineseArtwork（後端 API 與管理後台）

書畫網站的 Web API 與後台。.NET 10、ASP.NET Core MVC、EF Core（DB First）、SQL Server。功能與 API 一覽見 `README.md`。

三個前端共用這裡的 API：`chinese-artwork`（Angular 網站）、`chinese_artwork`（iOS，底線）、`ChineseArtworkApp`（Android）。

## 開發憲法

- 這裡同時服務網站、iOS 與 Android：API 是三方的約定，穩定比漂亮重要。
- Controller 處理 HTTP 與簡單查詢；有規則、跨資料表或兩處以上使用的邏輯放 `Services/`。
- 後台是 Razor 伺服器渲染，只用少量 JavaScript 加強，不引入前端框架。
- 每個會讀取資料的畫面都要處理四種狀態：載入中、沒有資料、失敗、成功。四種都要實際看過。
- 規範互相衝突時的順序：安全與資料正確、使用者能不能用（含無障礙）、效能、寫法一致。
- 先用最簡單的做法。同樣的東西出現第二次才抽共用，真的有多種做法才用設計模式。
- 新寫的程式必須符合規範。各份規範最後的「尚未達到」是舊程式的落差：改到那裡時提出來，由使用者決定要不要一起改；補好後刪掉那一行。

各主題的規範，改到相關檔案時會自動載入；設計新功能前，先讀相關的幾份：

- `.claude/rules/architecture.md`：系統設計：分層與責任
- `.claude/rules/api-design.md`：API 設計
- `.claude/rules/data-access.md`：資料存取與資料庫
- `.claude/rules/error-handling.md`：錯誤處理與紀錄
- `.claude/rules/security.md`：安全設計
- `.claude/rules/admin-ui.md`：後台：版型、響應式與無障礙
- `.claude/rules/testing.md`：測試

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

## 發布

push 到 `master` 後，CI 會測試並建立版本 tag `1.0.N`；正式站由 `ApplicationDelivery` 專案的 `scripts/release.sh chinese-artwork 1.0.N` 部署。API 有變動時，先部署後端再發布前端。
