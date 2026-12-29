---
paths:
  - "**/Models/**"
  - "**/Controllers/**"
  - "**/Services/**"
  - "**/*.sql"
  - "**/Areas/Admin/**"
---

# 資料存取與資料庫

- 全部使用非同步方法；只讀的查詢加 `AsNoTracking()`。
- 在資料庫篩選、排序、分頁，不要先 `ToList()` 再篩選。
- 不在迴圈裡查詢（N+1）；用投影或 `Include`，包含多個集合時加 `AsSplitQuery()`。
- 一次修改多張表用同一次 `SaveChangesAsync` 或交易。
- 必須唯一的資料用唯一索引保證，並處理 `DbUpdateException`，例如同時建立對話。
- 不用字串串接 SQL；需要原生 SQL 時用 `FromSqlInterpolated`。

## 本專案的做法

- 建表與示範資料只寫在 `ChineseArtwork/ChineseArtworkSQL.sql`，資料表改了就更新這份檔案，不另開檔案。
- **這份檔案是給空的資料庫用的，不能對既有資料庫整份重跑**。正式站另外執行這次變更的語句（先備份），並把結果同步回檔案。
- 不使用 EF Migration。`Models/` 的實體由 `Scaffold-DbContext -Force` 產生，會被覆蓋；自訂內容寫在 partial class，例如 `ChineseArtworkContext.Defaults.cs`。
- 資料庫預設值不是 0 的狀態欄位，EF 會把 0 存成預設值；`Defaults.cs` 已處理名稱以 `Status` 結尾的欄位，其他名稱要自己加。
- 測試跑在 SQLite，SQL Server 專用的語法測不出來，要另外確認。
