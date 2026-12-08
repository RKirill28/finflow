using CommunityToolkit.Mvvm.ComponentModel;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace FinFlow.UI.ViewModels;

public partial class AnalyticViewModel : ViewModelBase, IAsyncInitializable
{
    private readonly ITransactionService _transactionService;
    private readonly INotificationService _notifications;
    private readonly ILogger<HomeViewModel> _logger;

    [ObservableProperty] private ISeries[] _cartesianChartSeries = []; // декартова диаграмма
    [ObservableProperty] private ISeries[] _pieChartSeries = []; // круговая диаграмма 

    [ObservableProperty] private Axis[] xAxes = [];

    [ObservableProperty] private IOrderedEnumerable<DailyExpense> _dailyExpenses;
    [ObservableProperty] private IOrderedEnumerable<CategoryExpense> _categoryExpenses;

    [ObservableProperty] private bool _hasDailyExpenses;
    [ObservableProperty] private bool _hasCategoryExpenses;
    
    [ObservableProperty] private bool _isCartesianChartVisible;
    [ObservableProperty] private bool _isPieChartVisible;

    [ObservableProperty] private DiagramTypeOption _selectedDiagramTypeOption;
    [ObservableProperty] private AnalyticsPeriodOption _selectedPeriodOption;
    
    [ObservableProperty] private IReadOnlyList<ExpenseLegendItem> _legendItems = [];
    
    public IReadOnlyList<AnalyticsPeriodOption> PeriodOptions { get; } =
    [
        new AnalyticsPeriodOption(AnalyticsPeriod.Year, "Год"),
        new AnalyticsPeriodOption(AnalyticsPeriod.Month, "Месяц"),
        new AnalyticsPeriodOption(AnalyticsPeriod.Week, "Неделя"),
    ];

    public IReadOnlyList<DiagramTypeOption> DiagramTypeOptions { get; } =
    [
        new DiagramTypeOption(AnalyticsDiagramType.Line, "Точечная диаграмма"),
        new DiagramTypeOption(AnalyticsDiagramType.Pie, "Круговая")
    ];

    public AnalyticViewModel(
        ITransactionService transactionService,
        INotificationService notifications,
        ILogger<HomeViewModel> logger)
    {
        _transactionService = transactionService;
        _logger = logger;
        _notifications = notifications;

        _selectedDiagramTypeOption = DiagramTypeOptions[0];
        _selectedPeriodOption = PeriodOptions[1];
    }

    public async Task InitializeAsync()
    {
        try
        {
            await LoadDiagramsAsync();
            
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось проинициализировать аналитику");
            _notifications.ShowError("Не удалось проинициализировать страницу аналитики, смотри логи");
        }
    }

    private async Task LoadDiagramsAsync()
    {
        IsCartesianChartVisible = SelectedDiagramTypeOption.Value == AnalyticsDiagramType.Line;
        IsPieChartVisible = SelectedDiagramTypeOption.Value == AnalyticsDiagramType.Pie;
        
        var today = DateTime.Today;
        var from = SelectedPeriodOption.Value switch
        {
            AnalyticsPeriod.Week => today.AddDays(-6),
            AnalyticsPeriod.Month => new DateTime(today.Year, today.Month, 1),
            _ => new DateTime(today.Year, 1, 1)
        };
        var toUtc = DateTime.UtcNow;
        var fromUtc = from.ToUniversalTime();
        
        CategoryExpenses = await _transactionService.GetExpenseSum(fromUtc, toUtc);
        PieChartSeries = CategoryExpenses.Select(e => (ISeries)new PieSeries<double>
        
        {
            Values = new[] { (double)e.Total },
            Name = e.Name,
            Fill = new SolidColorPaint(ParseColor(e.Color))
        }).ToArray();
        
        LegendItems = CategoryExpenses.Select(e => new ExpenseLegendItem(e.Name, ToHex(ParseColor(e.Color)))).ToArray();
        
        DailyExpenses = await _transactionService.GetExpensesByDay(fromUtc, toUtc);
            
        // Это кароче надо чтобы когда мы получали из него день через GetValueOrDefault, то если дня нет, то он вернет ноль
        // Потомучто нужно чтобы на графике были даже те дни, в которые не выполнилось ни одной транзакции
        // Иначе график будет врать
        var byDay = DailyExpenses.ToDictionary(x => x.Day, x => x.Total);
        var days = Enumerable.Range(0, (today - from).Days + 1).Select(i => from.AddDays(i)).ToArray();

        CartesianChartSeries =
        [
            new LineSeries<double>()
            {
                Values = days.Select(d => (double)byDay.GetValueOrDefault(d)).ToArray(),
                Fill = null,
                Stroke = new SolidColorPaint(SKColors.DeepSkyBlue) {StrokeThickness = 1},
                GeometrySize = 3
            }
        ];
        XAxes = [new Axis { Labels = days.Select(d => d.ToString("dd.MM")).ToList() }];
    }
    
    private static string ToHex(SKColor c) => $"#{c.Red:X2}{c.Green:X2}{c.Blue:X2}";
    
    private static SKColor ParseColor(string hex) =>
        SKColor.TryParse(hex, out var color) ? color : SKColors.Gray;

    partial void OnSelectedPeriodOptionChanged(AnalyticsPeriodOption option)
    {
        _ = LoadDiagramsAsync();
    }

    partial void OnSelectedDiagramTypeOptionChanged(DiagramTypeOption option)
    {
        _ = LoadDiagramsAsync();
    }
}