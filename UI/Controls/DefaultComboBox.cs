using System.Windows;
using System.Windows.Controls;

namespace FinFlow.UI.Controls;

public class DefaultComboBox : ComboBox
{
    static DefaultComboBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(DefaultComboBox),
            new FrameworkPropertyMetadata(typeof(DefaultComboBox)));
    } 
    
    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
        nameof(Placeholder),
        typeof(string),
        typeof(DefaultComboBox),
        new PropertyMetadata(""));
    
    public string Placeholder 
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }
}