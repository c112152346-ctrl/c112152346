# 抽籤人數資料檢視器

這是一個使用 C# 與 WPF 開發的桌面應用程式，用來檢視與分析臺北市抽籤人數統計資料。程式可以依年份、地區及兵種／代抽類別篩選資料，並透過全台地圖呈現臺北市的篩選結果。

## 專案功能

- 讀取 UTF-8 編碼的 CSV 統計資料
- 驗證 CSV 欄位、月份及數字格式
- 依年份篩選：113、114、115 年
- 依臺北市行政區篩選
- 依陸軍、海軍艦艇兵、海軍陸戰隊、空軍、替代役、家屬代抽及法定代抽篩選
- 將同一年、同一地區的月資料加總
- 在表格中顯示篩選後的明細資料
- 在全台地圖上顯示臺北市篩選結果
- 其他縣市顯示灰色及「無資料」
- 無符合資料或檔案讀取失敗時顯示明確提示

## 使用技術

- .NET 8
- WPF
- MVVM 架構
- C# 12
- xUnit
- GeoJSON

## 資料說明

目前使用的 `臺北市抽籤人數統計表.csv` 包含 113 至 115 年、臺北市 12 個行政區的月資料，共 420 筆。每筆資料包含：

- 年、月、區別
- 陸軍人數
- 海軍艦艇兵人數
- 海軍陸戰隊人數
- 空軍人數
- 替代役人數
- 家屬代抽人數
- 法定代抽人數

目前 CSV 只包含臺北市資料，因此地圖只會將臺北市連結到篩選結果；其他縣市仍為無資料狀態。

## 專案結構

```text
.
├── src/
│   ├── C112152346.CsvViewer.Core/
│   │   ├── Models/          # CSV、篩選與加總資料模型
│   │   └── Services/        # CSV 讀取、篩選、加總與地圖資料處理
│   └── C112152346.CsvViewer.App/
│       ├── Controls/        # 全台地圖控制項
│       ├── Converters/      # WPF 資料轉換器
│       ├── Models/          # 介面顯示模型
│       ├── Resources/       # 臺灣縣市 GeoJSON
│       ├── Services/        # GeoJSON 解析
│       └── ViewModels/      # WPF MVVM ViewModel
├── tests/
│   └── C112152346.CsvViewer.Core.Tests/
├── 臺北市抽籤人數統計表.csv
└── C112152346.CsvViewer.sln
```

## 執行方式

需要安裝 .NET 8 SDK。

```bash
git clone https://github.com/c112152346-ctrl/c112152346.git
cd c112152346
dotnet restore C112152346.CsvViewer.sln
dotnet build C112152346.CsvViewer.sln
dotnet run --project src/C112152346.CsvViewer.App
```

## 測試

```bash
dotnet test C112152346.CsvViewer.sln
```

目前核心邏輯測試涵蓋 UTF-8 CSV 讀取、錯誤月份驗證、年份與地區篩選、月份加總，以及空篩選結果的地圖處理。

## 地圖資料來源

縣市邊界資料使用 [g0v/twgeojson](https://github.com/g0v/twgeojson) 的臺灣縣市 GeoJSON。程式會自行解析縣市邊界並繪製於 WPF 畫布，不需要地圖 API 金鑰。
