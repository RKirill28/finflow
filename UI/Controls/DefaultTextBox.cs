using System.Windows;
using System.Windows.Controls;

namespace FinFlow.UI.Controls;

public class DefaultTextBox : TextBox
{
    static DefaultTextBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(DefaultTextBox),
            new FrameworkPropertyMetadata(typeof(DefaultTextBox)));
    } 
    
    public static readonly DependencyProperty PlaceholderAProperty = DependencyProperty.Register(
        nameof(PlaceholderA),
        typeof(string),
        typeof(DefaultTextBox),
        new PropertyMetadata(""));
    
    public string PlaceholderA 
    {
        get => (string)GetValue(PlaceholderAProperty);
        set => SetValue(PlaceholderAProperty, value);
    }
}