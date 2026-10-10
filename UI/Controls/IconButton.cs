using System.Windows;
using System.Windows.Media;

namespace FinFlow.UI.Controls;

public class IconButton : DefaultButton
{
    static IconButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(IconButton),
            new FrameworkPropertyMetadata(typeof(IconButton)));
    }
    
    public static readonly DependencyProperty IconDataProperty = DependencyProperty.Register(
        nameof(IconData),
        typeof(Geometry),
        typeof(IconButton),
        new PropertyMetadata(null));
    
    public Geometry IconData 
    {
        get => (Geometry)GetValue(IconDataProperty);
        set => SetValue(IconDataProperty, value);
    }

    public static readonly DependencyProperty IconHorizontalAlignmentProperty = DependencyProperty.Register(
        nameof(IconHorizontalAlignment),
        typeof(HorizontalAlignment),
        typeof(IconButton),
        new PropertyMetadata(null));

    public HorizontalAlignment IconHorizontalAlignment
    {
        get => (HorizontalAlignment)GetValue(IconHorizontalAlignmentProperty);
        set => SetValue(IconHorizontalAlignmentProperty, value);
    }

    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(
            nameof(IsActive),
            typeof(bool),
            typeof(IconButton),
            new PropertyMetadata(false));

    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }
    
    public static readonly DependencyProperty IconSizeProperty = DependencyProperty.Register(
        nameof(IconSize),
        typeof(double),
        typeof(IconButton),
        new PropertyMetadata(16.0));

    public double IconSize
    {
        get => (double)GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }
    
    public static readonly DependencyProperty HoverBackgroundProperty = DependencyProperty.Register(
        nameof(HoverBackground),
        typeof(Brush),
        typeof(IconButton),
        new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BFBFBF"))));

    public Brush HoverBackground
    {
        get => (Brush)GetValue(HoverBackgroundProperty);
        set => SetValue(HoverBackgroundProperty, value);
    }
    
    public static readonly DependencyProperty IconMarginProperty = DependencyProperty.Register(
        nameof(IconMargin),
        typeof(Thickness),
        typeof(IconButton),
        new PropertyMetadata(new Thickness(0,0,8,0)));

    public Thickness IconMargin
    {
        get => (Thickness)GetValue(IconMarginProperty); 
        set => SetValue(IconMarginProperty, value);
    }
}