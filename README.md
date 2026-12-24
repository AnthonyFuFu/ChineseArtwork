<div align="center">

# 🖌️ ChineseArtwork（中華書畫藝術網）

**書法字典・歷代名家・古典詩詞，以 ASP.NET Core MVC 打造的書畫藝術內容管理系統**

[![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC_|_Razor_Pages-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core)
[![EF Core](https://img.shields.io/badge/EF_Core-8-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-4-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)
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

ChineseArtwork 是一套以中華書畫為主題的網站，整理**漢字字典（部首、筆畫、歷代字形）**、**歷代書畫名家**與**古典詩詞**，並提供藝術家、社團與會員的管理功能。

- ⚙️ **本專案**：後台管理系統（ASP.NET Core MVC + Razor），以及提供給前台使用的 Web API
- 🖥️ **前台**：[chinese-artwork](https://github.com/AnthonyFuFu/chinese-artwork)，Angular 21 + SSR

## ✨ 功能特色

### 🗂️ 後台管理（`Areas/Admin`）

| | 模組 | 說明 |
|:---:|---|---|
| 🔐 | **登入 / 登出** | Cookie 驗證、「記住我」（30 天）、依權限表（`Authority` → `Function`）發放角色 Claims；密碼使用 **PBKDF2 + 隨機 Salt** 雜湊 |
| 📖 | **字典管理** | 依**字詞、部首、筆畫**組合搜尋，依總筆畫排序；新增 / 編輯字的部首、筆畫與說文解字 |
| 🎨 | **名家管理** | 歷代書畫名家的本名、字、號、生平與畫像，可依姓名、性別篩選 |
| 📜 | **詩詞管理** | 依標題、作者、朝代、分類搜尋；管理內容、字數、賞析與關鍵字 |
| 👥 | **社團管理** | 書畫社團的名稱、負責人與狀態 |
| 🧑‍🎨 | **會員管理** | 會員列表、詳細資料、新增與編輯，可依姓名、Email、狀態篩選 |
| 📰 | **最新消息** | 依關鍵字與狀態搜尋，新增與編輯消息 |
| 🧭 | **後台版面** | 以 **View Component** 實作側邊選單與麵包屑，所有頁面以 `[Authorize]` 保護 |

### 🔌 Web API（`Controllers`）

| 方法 | 路徑 | 說明 |
|------|------|------|
| `GET` | `/api/member` | 會員列表 |
| `GET` | `/api/member/{id}` | 單一會員 |
| `POST` | `/api/image/upload` | 上傳圖片並以 **ImageSharp** 壓縮縮圖（須先登入後台，未登入回 401） |
| `GET` | `/api/dictionary/characters?q=河林` | 每個字的字形圖片 |
| `GET` | `/api/dictionary/styles` | 字典收錄的書體 |
| `GET` | `/api/dictionary/radicals` | 214 部首與所屬的字 |
| `GET` | `/api/news`、`/api/news/banners` | 上架中的最新消息與首頁橫幅 |
| `GET` | `/api/famousArtist`、`/api/famousArtwork` | 知名藝術家與作品 |
| `GET` | `/api/poetry` | 各朝代的作者與詩詞（朝代 → 作者 → 詩詞） |

## 🛠 技術棧

| 分類 | 技術 |
|------|------|
| 框架 | ASP.NET Core 8（MVC + Razor Pages + Areas） |
| 資料存取 | Entity Framework Core 8（**DB First**，`Scaffold-DbContext` 產生模型） |
| 資料庫 | SQL Server |
| 驗證 | Cookie Authentication、Claims、`KeyDerivation.Pbkdf2` |
| 分層 | Controller → Service → Dao（介面與實作分離，透過 DI 注入） |
| 圖片處理 | SixLabors.ImageSharp |
| 後台 UI | Bootstrap 4、Font Awesome、Animate.css |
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
| 使用者 | `Artist` 藝術家（後台帳號）、`Authority` / `Function` 權限、`Member` 會員、`GroupInfo` / `Association` 社團 |
| 互動 | `News` 消息、`Banner` 輪播、`ChatRoom` / `Message` 聊天 |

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
│   ├── Controllers/        # 後台：Account、Dictionary、FamousArtist、Poetry、Group、Member、News…
│   ├── Components/         # View Component：SideMenu、Breadcrumb
│   ├── ViewModels/         # LoginViewModel
│   └── Views/              # 後台頁面與共用版面
├── Controllers/            # Web API：Member、Image
├── Services/               # 介面 + 實作：Member、Password、Image
├── Dao/                    # 介面 + 實作：MemberDao
├── Models/                 # EF Core DB First 產生的實體與 DbContext
├── Pages/Member/           # Razor Pages 範例（CRUD）
├── Utils/ImageUtils.cs     # 圖片壓縮
├── wwwroot/                # 靜態資源、後台樣式、上傳圖片
├── radical.py / word.py / img.py / display.py   # 字典資料爬取
├── ChineseArtworkSQL.sql   # 資料庫建表語法
└── ER Model.png            # ER 圖
```

## 🚀 快速開始

### 環境需求

- .NET 8 SDK
- SQL Server（LocalDB / Express 皆可）
- Visual Studio 2022 或 VS Code + C# Dev Kit

### 1. 建立資料庫

在 SQL Server 執行 [`ChineseArtworkSQL.sql`](ChineseArtwork/ChineseArtworkSQL.sql)，建立 `chinese_artwork` 資料庫。連線字串設定在 `appsettings.json`：

```json
"ConnectionStrings": {
  "ChineseArtwork": "Server=localhost;Database=chinese_artwork;Trusted_Connection=True;TrustServerCertificate=True"
}
```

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
| 會員 API | `https://localhost:<port>/api/member` |

### 重新產生 EF Core 模型（DB First）

資料表有變動時，在 Visual Studio 的套件管理器主控台執行：

```powershell
Scaffold-DbContext "Name=ConnectionStrings:ChineseArtwork" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Force
```
