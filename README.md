# 期末作業專案

本倉庫用於開發與提交期末作業。專案目前正在開發 C# CSV 檢視器。

## 專案狀態

- [x] 建立 GitHub 倉庫
- [x] 新增專案 README
- [x] 確認專案類型與技術棧
- [x] 建立 .NET 8 WPF Solution
- [x] 實作 UTF-8 CSV 讀取與驗證
- [x] 實作年份、地區、兵種篩選
- [x] 實作月份年度加總
- [x] 加入全台地圖
- [x] 補充地圖操作與最終測試

## 專案架構

- `src/C112152346.CsvViewer.Core`：CSV 讀取、篩選與加總核心邏輯
- `src/C112152346.CsvViewer.App`：WPF 使用者介面
- `tests/C112152346.CsvViewer.Core.Tests`：核心邏輯測試

地圖縣市邊界資料來自
[g0v/twgeojson](https://github.com/g0v/twgeojson)，目前只將臺北市資料連到地圖；
其他縣市顯示「無資料」。

## 開發與執行

需要 .NET 8 SDK。

```bash
dotnet restore C112152346.CsvViewer.sln
dotnet build C112152346.CsvViewer.sln
dotnet test C112152346.CsvViewer.sln
dotnet run --project src/C112152346.CsvViewer.App
```

目前程式會讀取 `臺北市抽籤人數統計表.csv`，可依年份、地區及兵種／代抽類別篩選，並顯示符合條件的明細資料。
介面會在無符合資料或 CSV／地圖讀取失敗時顯示明確提示。

## 開發方式

1. 複製此倉庫：

   ```bash
   git clone https://github.com/c112152346-ctrl/c112152346.git
   cd c112152346
   ```

2. 建立功能分支：

   ```bash
   git switch -c feature/功能名稱
   ```

3. 完成修改後提交：

   ```bash
   git add .
   git commit -m "新增功能"
   git push -u origin feature/功能名稱
   ```

## 後續說明

專案程式碼加入後，請在此 README 補充：

- 專案目的與主要功能
- 使用的程式語言、框架與工具
- 安裝、設定、執行與測試指令
- 專案目錄結構與重要模組說明
- 作者與授權資訊
