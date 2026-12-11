using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using C112152346.CsvViewer.App.Models;
using C112152346.CsvViewer.Core.Models;
using C112152346.CsvViewer.Core.Services;

namespace C112152346.CsvViewer.App.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly string _csvPath;
    private readonly CsvDataService _csvDataService = new();
    private readonly FilterService _filterService = new();
    private IReadOnlyList<CsvRecord> _records = [];
    private int? _selectedYear;
    private string? _selectedDistrict;
    private CategoryOption _selectedCategory;
    private string _statusMessage = "尚未載入資料。";
    private IReadOnlyDictionary<string, int>? _mapValues;
    private string _mapStatusText = "尚未載入地圖資料。";
    private bool _isEmpty;
    private bool _statusIsError;

    public MainViewModel(string csvPath)
    {
        _csvPath = csvPath;
        _selectedCategory = CategoryOptions[0];
        RefreshCommand = new RelayCommand(LoadData);
        LoadData();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<CsvDisplayRow> Rows { get; } = [];

    public IReadOnlyDictionary<string, int>? MapValues
    {
        get => _mapValues;
        private set => SetProperty(ref _mapValues, value);
    }

    public string MapStatusText
    {
        get => _mapStatusText;
        private set => SetProperty(ref _mapStatusText, value);
    }

    public bool IsEmpty
    {
        get => _isEmpty;
        private set => SetProperty(ref _isEmpty, value);
    }

    public bool StatusIsError
    {
        get => _statusIsError;
        private set => SetProperty(ref _statusIsError, value);
    }

    public IReadOnlyList<int?> Years { get; } =
        [null, 113, 114, 115];

    public IReadOnlyList<string?> Districts { get; } =
        [null, "松山", "信義", "大安", "中山", "中正", "大同", "萬華",
         "文山", "南港", "內湖", "士林", "北投"];

    public IReadOnlyList<CategoryOption> CategoryOptions { get; } =
        [
            new("全部", CountCategory.All),
            new("陸軍", CountCategory.Army),
            new("海軍艦艇兵", CountCategory.NavyVessel),
            new("海軍陸戰隊", CountCategory.NavyMarine),
            new("空軍", CountCategory.AirForce),
            new("替代役", CountCategory.AlternativeService),
            new("家屬代抽", CountCategory.FamilySubstitute),
            new("法定代抽", CountCategory.LegalSubstitute)
        ];

    public ICommand RefreshCommand { get; }

    public int? SelectedYear
    {
        get => _selectedYear;
        set
        {
            if (SetProperty(ref _selectedYear, value))
            {
                ApplyFilters();
            }
        }
    }

    public string? SelectedDistrict
    {
        get => _selectedDistrict;
        set
        {
            if (SetProperty(ref _selectedDistrict, value))
            {
                ApplyFilters();
            }
        }
    }

    public CategoryOption SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (SetProperty(ref _selectedCategory, value))
            {
                ApplyFilters();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    private void LoadData()
    {
        StatusIsError = false;
        StatusMessage = "正在載入資料...";

        try
        {
            _records = _csvDataService.Load(_csvPath);
            ApplyFilters();
            StatusMessage = $"已載入 {_records.Count} 筆資料。";
        }
        catch (FileNotFoundException exception)
        {
            SetLoadError(exception.Message);
        }
        catch (IOException exception)
        {
            SetLoadError($"讀取 CSV 失敗：{exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            SetLoadError($"沒有權限讀取 CSV：{exception.Message}");
        }
        catch (InvalidDataException exception)
        {
            SetLoadError($"CSV 格式錯誤：{exception.Message}");
        }
    }

    private void SetLoadError(string message)
    {
        _records = [];
        Rows.Clear();
        MapValues = new Dictionary<string, int>();
        MapStatusText = "台北市：無資料";
        IsEmpty = true;
        StatusIsError = true;
        StatusMessage = message;
    }

    private void ApplyFilters()
    {
        Rows.Clear();

        var filtered = _filterService.Filter(
            _records,
            new FilterCriteria(SelectedYear, SelectedDistrict, SelectedCategory.Category));

        foreach (var record in filtered)
        {
            Rows.Add(new CsvDisplayRow(
                record.Year,
                record.Month,
                record.District,
                SelectedCategory.Name,
                record.GetCount(SelectedCategory.Category)));
        }

        var mapValues = new MapAggregationService().Aggregate(
            filtered,
            SelectedCategory.Category);
        MapValues = mapValues;
        IsEmpty = Rows.Count == 0;
        MapStatusText = IsEmpty
            ? "台北市：無符合資料"
            : $"台北市：{mapValues[MapAggregationService.TaipeiCityName]:N0} 人";
        StatusIsError = false;
        StatusMessage = $"顯示 {Rows.Count} 筆資料。";
    }

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }

    private sealed class RelayCommand(Action execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => execute();
    }
}
