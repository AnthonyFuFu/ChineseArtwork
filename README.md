<div align="center">

# 🖌️ 墨山河 ChineseArtwork

**書法字典・歷代名家・古典詩詞，以 ASP.NET Core 打造的書畫藝術內容管理系統**

[![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC_|_Razor_Pages-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core)
[![EF Core](https://img.shields.io/badge/EF_Core-8-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Python](https://img.shields.io/badge/Python-資料爬取-3776AB?logo=python&logoColor=white)](https://www.python.org/)

🔗 前台 Angular 版本：[chinese-artwork](https://github.com/AnthonyFuFu/chinese-artwork)

[功能特色](#-功能特色) ・
[技術棧](#-技術棧) ・
[資料模型](#-資料模型) ・
[字典資料來源](#-字典資料來源) ・
[專案結構](#-專案結構) ・
[快速開始](#-快速開始)

</div>

---

## 📖 專案簡介

「墨山河」是一套以中華書畫為主題的網站，整理**漢字字典（部首、筆畫、歷代字形）**、**歷代書畫名家**與**古典詩詞**，並提供藝術家、社團與會員的管理功能。

- ⚙️ **本專案**：後台管理系統（ASP.NET Core MVC + Razor），以及提供給前台使用的 Web API
- 🖥️ **前台**：[chinese-artwork](https://github.com/AnthonyFuFu/chinese-artwork)，Angular 21 + SSR

## ✨ 功能特色

### 🗂️ 後台管理（`Areas/Admin`）

| | 模組 | 說明 |
|:---:|---|---|
| 🔐 | **登入 / 登出** | Cookie 驗證、「保持登入」（30 天）；每次請求依權限表（`Authority` → `Function`）重新讀取權限，停用帳號或換密碼會立即登出其他裝置；密碼使用 **PBKDF2 + 隨機 Salt** 雜湊 |
| 📊 | **總覽** | 貢獻排行（全部 / 近 30 天 / 近 7 天）、各書體收錄比例、各朝代與主題的詩詞數、詩詞完整度，以及詩詞用到但字典還沒有的字 |
| 📖 | **文字管理** | 一列一個字，直接看到各書體的字形與缺漏；可查整句、部首、筆畫、缺少的書體；編輯頁可一次上傳多張字形 |
| 🖋️ | **書體與風格** | 字典的書體與名作的風格，可停用；使用中的不能刪除 |
| 📜 | **詩詞 / 詩詞作者 / 朝代** | 依標題、作者、詩句、朝代、分類與待補項目搜尋；自動計算字數，並檢查用字是否已收錄；朝代可調整前台的排列順序 |
| 🧧 | **春聯** | 上下聯、橫批與四字吉語，可上架、下架；檢查字數是否符合春聯紙，以及用字是否已收錄 |
| 📅 | **月份雅稱** | 農曆各月的別稱，也收錄季節、每一天與節氣的說法；依類別、月份與關鍵字查詢 |
| 🎨 | **名家 / 名作 / 作品分類** | 歷代書畫名家與作品，作品可上傳多張圖片 |
| 📰 | **最新消息 / 首頁輪播** | 前台首頁與消息頁的內容，可上架、下架 |
| 👥 | **社團 / 會員** | 名稱、聯絡方式與狀態；社團成員的職務、入會日期與有效期限 |
| 🔑 | **後台帳號** | 新增帳號、重設密碼，並勾選每個帳號的權限（與選單的五個分組相同） |
| 🧑‍🎨 | **我的帳號** | 個人資料、四種印章、自己的貢獻數與變更密碼；「駐站藝術家」設為公開後，會員才能在前台看到並傳訊息 |
| 💬 | **訊息** | 每位藝術家閱讀並回覆會員傳給自己的訊息，和網站、App 的「訊息」是同一份對話；選單顯示未讀數。管理員看不到別人的對話 |
| 🖼️ | **我的作品** | 每位藝術家管理自己展示在前台的作品：多張圖片、價格與是否販售 |
| ✉️ | **意見回報** | 網站與 App 使用者寫給管理員的問題與建議，可標示處理狀態 |

所有頁面都要登入才能使用，並依權限顯示選單。還有關聯資料的項目（例如仍有詩詞的作者）不能刪除；刪除圖片只移除資料，圖檔會留在伺服器上。

#### 兩種伺服器端寫法

後台同時保留 ASP.NET Core 前後端不分離的兩種寫法，方便對照：

| | MVC | Razor Pages |
|---|---|---|
| 用在 | 大部分頁面 | 作品分類（`Areas/Admin/Pages/Category`） |
| 結構 | 一個 Controller 處理多個畫面，View 另外放 | 一個畫面一組 `.cshtml` 與 `.cshtml.cs` |
| 網址 | 由路由規則對應到 Controller 與 Action | 就是檔案的位置 |
| 處理請求 | Action 方法 | `OnGetAsync`、`OnPostAsync` |
| 表單資料 | Action 參數或模型繫結 | `[BindProperty]` 屬性 |
| 適合 | 多個畫面共用邏輯、同時提供 API | 各自獨立的表單頁 |

### 🔌 Web API（`Controllers`）

| 方法 | 路徑 | 說明 |
|------|------|------|
| `POST` | `/api/image/upload` | 上傳圖片並以 **ImageSharp** 壓縮縮圖（須先登入後台，未登入回 401） |
| `GET` | `/api/dictionary/characters?q=河林` | 每個字的字形圖片 |
| `GET` | `/api/dictionary/styles` | 字典收錄的書體 |
| `GET` | `/api/dictionary/radicals` | 214 部首與所屬的字 |
| `GET` | `/api/news`、`/api/news/banners` | 上架中的最新消息與首頁橫幅 |
| `GET` | `/api/famousArtist`、`/api/famousArtwork` | 知名藝術家與作品 |
| `GET` | `/api/poetry` | 各朝代的作者與詩詞（朝代 → 作者 → 詩詞） |
| `GET` | `/api/couplet` | 上架中的春聯、橫批與四字吉語 |
| `POST` | `/api/account/login` | 前台登入，會員與藝術家都可以；回傳 30 天有效的 Token 與個人資料 |
| `GET` | `/api/account/options` | 目前開放的註冊方式（信箱、Google） |
| `POST` | `/api/account/register`、`/verify`、`/verify/resend` | 會員以信箱註冊、輸入驗證碼開通、重寄驗證碼 |
| `POST` | `/api/account/password/forgot`、`/password/reset` | 會員忘記密碼：寄驗證碼到信箱、以驗證碼設定新密碼並登入（藝術家由管理者在後台重設） |
| `GET` | `/api/account/google/start`、`/callback` | 前往 Google 登入（OAuth 2.0 + OpenID Connect），再回到前台或 App |
| `POST` | `/api/account/google`、`/google/register` | 以 Google 帳號登入，或填完資料註冊 |
| `GET`、`PUT` | `/api/account` | 登入者自己的資料（`Authorization: Bearer`） |
| `PUT`、`DELETE` | `/api/account/images/{avatar,opening,corner,studio,name}` | 頭像、引首章、壓角章、落款章、姓名章 |
| `GET` | `/api/resident-artist` | 公開的駐站藝術家與作品、價格 |
| `GET` | `/api/chat/rooms` | 登入者的對話清單與未讀數 |
| `GET`、`POST` | `/api/chat/rooms/{id}/messages` | 讀取（同時標示已讀，`after` / `before` 分段）與回覆訊息 |
| `POST` | `/api/chat/artists/{id}/messages` | 會員傳訊息給駐站藝術家，可附上要詢問的作品；第一次會建立對話 |
| `POST` | `/api/feedback` | 寄給管理員的意見回報，不用登入 |
| `GET` | `/api/month-alias` | 月份、節氣、每一天與季節的雅稱，依所指的時間分組 |

## 🛠 技術棧

| 分類 | 技術 |
|------|------|
| 框架 | ASP.NET Core 10（MVC + Razor Pages + Areas） |
| 資料存取 | Entity Framework Core 8（**DB First**，`Scaffold-DbContext` 產生模型） |
| 資料庫 | SQL Server |
| 驗證 | Cookie Authentication、Claims、`KeyDerivation.Pbkdf2` |
| 分層 | Controller → Service（介面與實作分離，透過 DI 注入） |
| 圖片處理 | SixLabors.ImageSharp |
| 後台 UI | 自有樣式與原生 JavaScript（`wwwroot/css/admin`、`wwwroot/js/admin`），不使用前端框架 |
| 資料爬取 | Python（requests、BeautifulSoup、pandas） |

## 🗃️ 資料模型

<div align="center">
  <img src="ChineseArtwork/ER%20Model.png" alt="ER Model" width="85%" />
</div>

| 領域 | 資料表 |
|------|-------|
| 字典 | `Radical` 部首、`Dictionary` 字、`DictionaryPic` / `RadicalPic` 各書體字形圖 |
| 書畫 | `Category` 分類、`Style` 書體 / 畫風、`Artwork` 作品、`FamousArtist` / `FamousArtwork` 歷代名家與名作 |
| 詩詞 | `Dynasty` 朝代、`Author` 作者、`Poetry` 詩詞 |
| 春聯與時令 | `Couplet` 春聯、`MonthAlias` 月份雅稱 |
| 使用者 | `Artist` 藝術家（後台帳號）、`Authority` / `Function` 權限、`Member` 會員、`GroupInfo` / `Association` 社團 |
| 互動 | `News` 消息、`Banner` 輪播、`ChatRoom` / `Message` 會員與藝術家的對話、`Feedback` 意見回報 |

完整建表語法：[`ChineseArtworkSQL.sql`](ChineseArtwork/ChineseArtworkSQL.sql)

## 🕸️ 字典資料來源

字典的部首、筆畫、說文解字與歷代字形，是以 Python 腳本從**香港中文大學「漢語多功能字庫」**整理而來：

| 腳本 | 用途 |
|------|------|
| `radical.py` | 爬取 214 個部首頁面，取得每個部首下的漢字與筆畫，輸出 CSV |
| `word.py` | 逐字查詢總筆畫與**說文解字**，補進 CSV |
| `img.py` | 下載每個字的古文字字形圖（甲骨文、金文、篆書等） |
| `display.py` | 整理字形圖的顯示名稱與本機路徑，供匯入資料庫 |

> 腳本有逾時、重試與 User-Agent 設定；爬取的資料僅供學習使用。

## 📂 專案結構

```text
ChineseArtwork/
├── Areas/Admin/
│   ├── Controllers/        # 後台各模組，共用的繫結、分頁與圖片上傳在 AdminController
│   ├── Pages/Category/     # 作品分類：以 Razor Pages 實作的新增、刪除、修改、查詢
│   ├── TagHelpers/         # <field>：依資料庫欄位產生表單欄位
│   ├── ViewModels/         # 各頁面的資料
│   └── Views/              # 後台頁面與共用版面
├── Controllers/            # Web API
├── Services/               # 介面 + 實作：Password、Image；Contributions 統計貢獻
├── Models/                 # EF Core DB First 產生的實體與 DbContext
├── Utils/                  # 圖片壓縮、漢字判斷
├── wwwroot/                # 靜態資源、後台樣式、上傳圖片
├── radical.py / word.py / img.py / display.py   # 字典資料爬取
├── ChineseArtworkSQL.sql   # 資料庫建表語法
└── ER Model.png            # ER 圖
```

## 🚀 快速開始

### 環境需求

- .NET 10 SDK
- SQL Server（LocalDB / Express 皆可）
- Visual Studio 2026（2022 不支援 .NET 10） 或 VS Code + C# Dev Kit

### 1. 建立資料庫

在 SQL Server 執行 [`ChineseArtworkSQL.sql`](ChineseArtwork/ChineseArtworkSQL.sql)，建立 `chinese_artwork` 資料庫。連線字串設定在 `appsettings.json`：

```json
"ConnectionStrings": {
  "ChineseArtwork": "Server=localhost;Database=chinese_artwork;Trusted_Connection=True;TrustServerCertificate=True"
}
```

前台註冊需要下列設定（環境變數把 `:` 換成 `__`），沒有設定的註冊方式不會開放：

| 設定 | 說明 |
|------|------|
| `Site:Url` | 前台網址，用 Google 登入後回到這裡 |
| `Google:ClientId`、`Google:ClientSecret` | OAuth 用戶端；重新導向 URI 為 `<後端網址>/api/account/google/callback` |
| `Mail:Host`、`Mail:Port`、`Mail:User`、`Mail:Password` | 寄出驗證碼的 SMTP 信箱 |

### 2. 放入字典圖片

字典字形圖片存放在 Google Drive（[下載 dictionary.rar](https://drive.google.com/file/d/11fFFggjRU-KfiBxd6xyAIFTA-UFcb_d_/view?usp=sharing)），解壓縮後放到：

```text
ChineseArtwork/wwwroot/upload/images/dictionary
```

### 3. 啟動

```bash
cd ChineseArtwork
dotnet restore
dotnet run
```

| 頁面 | 網址 |
|------|------|
| 後台登入 | `https://localhost:<port>/Admin/Account/Login` |
| 後台首頁 | `https://localhost:<port>/Admin` |

### 測試與覆蓋率

測試專案是 [`ChineseArtwork.Tests`](ChineseArtwork.Tests)，使用 xUnit、Moq 與 `WebApplicationFactory`；資料庫以記憶體中的 SQLite 代替，不需要 SQL Server，也不會真的寄信或連到 Google。

```bash
dotnet test                                                       # 只執行測試

dotnet test --settings ChineseArtwork.Tests/coverage.runsettings --collect:"XPlat Code Coverage" --results-directory TestResults
dotnet tool install --global dotnet-reportgenerator-globaltool    # 只需要安裝一次
reportgenerator -reports:"TestResults/*/coverage.cobertura.xml" -targetdir:coverage
```

用瀏覽器開啟 `coverage/index.html`，可以點進每個類別看哪幾行沒有測到。每次 push 也會列在 GitHub → Actions → 該次執行 → Summary；核心 API（`Controllers`、`Services`、`Utils`）的行覆蓋率低於 70% 時建置失敗。

### 重新產生 EF Core 模型（DB First）

資料表有變動時，在 Visual Studio 的套件管理器主控台執行：

```powershell
Scaffold-DbContext "Name=ConnectionStrings:ChineseArtwork" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Force
```
