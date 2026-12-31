# 偽社政系統（練習版）

ASP.NET Core Razor Pages + SQLite，全部使用假資料。

## 執行方式

在專案資料夾開啟終端機：

```powershell
dotnet run
```

瀏覽器開啟 http://localhost:5274

第一次執行會自動建立 `fake-social-clean.db`，並塞入三筆假個案。
資料存在 SQLite，重啟伺服器不會消失。

## 目前功能

- 個案列表（狀態彩色標籤）
- 依編號查詢（不分大小寫、部分比對）
- 新增個案（姓名必填驗證、服務類型下拉選單、編號自動產生且不重用）
- 編輯個案（姓名、服務類型、狀態）
- 刪除個案（確認頁）
- 深藍導覽列外框

## API

登入後可用，權限與個案頁面一致（Admin／User，Engineer 無法存取）：

| 方法 | 路徑 | 說明 |
| --- | --- | --- |
| GET | `/api/cases` | 全部個案 JSON |
| GET | `/api/cases/{id}` | 單一個案 JSON，查無回傳 404 |
| POST | `/api/cases` | 新增個案（JSON：applicantName、serviceType），成功回傳 201，空白回傳 400 |
| PUT | `/api/cases/{id}` | 更新個案（JSON：applicantName、serviceType、status），狀態僅限待審核／審核中／已核准／已駁回 |