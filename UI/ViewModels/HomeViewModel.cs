using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;

namespace FinFlow.UI.ViewModels;


public class HomeViewModel : ViewModelBase
{
    
    public ISeries[] Series { get; set; } =
    {
        new PieSeries<int>()
        {
            Values = new int[] { 5 },
            Name = "Home",
        },
        new PieSeries<int>()
        {
            Values = new int[] { 2 },
            Name = "Food",
        },
        new PieSeries<int>()
        {
            Values = new int[] { 1 },
            Name = "Entertainment",
        },
    };
}