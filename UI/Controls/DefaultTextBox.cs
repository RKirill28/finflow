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
    
    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
        nameof(Placeholder),
        typeof(string),
        typeof(DefaultTextBox),
        new PropertyMetadata(""));
    
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }
}