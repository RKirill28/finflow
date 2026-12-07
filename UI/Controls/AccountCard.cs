using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace FinFlow.UI.Controls;

public class AccountCard : Control
{
    static AccountCard()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(AccountCard),
            new FrameworkPropertyMetadata(typeof(AccountCard)));
    }

    public static readonly DependencyProperty AccountNameProperty = DependencyProperty.Register(
        nameof(AccountName),
        typeof(string),
        typeof(AccountCard),
        new PropertyMetadata(null));
    
    public string AccountName 
    {
        get => (string)GetValue(AccountNameProperty);
        set => SetValue(AccountNameProperty, value);
    }
    
    public static readonly DependencyProperty PlaceHolderButtonContentProperty = DependencyProperty.Register(
        nameof(PlaceHolderButtonContent),
        typeof(string),
        typeof(AccountCard),
        new PropertyMetadata(null));
    
    public string PlaceHolderButtonContent 
    {
        get => (string)GetValue(PlaceHolderButtonContentProperty);
        set => SetValue(PlaceHolderButtonContentProperty, value);
    }
    
    public static readonly DependencyProperty BalanceColorProperty = DependencyProperty.Register(
        nameof(BalanceColor),
        typeof(Brush),
        typeof(AccountCard),
        new PropertyMetadata(new SolidColorBrush(Colors.Black)));
    
    public Brush BalanceColor 
    {
        get => (Brush)GetValue(BalanceColorProperty);
        set => SetValue(BalanceColorProperty, value);
    }
    
    public static readonly DependencyProperty TitleColorProperty = DependencyProperty.Register(
        nameof(TitleColor),
        typeof(Brush),
        typeof(AccountCard),
        new PropertyMetadata(new SolidColorBrush(Colors.Black)));
    
    public Brush TitleColor 
    {
        get => (Brush)GetValue(TitleColorProperty);
        set => SetValue(TitleColorProperty, value);
    }
    
    public static readonly DependencyProperty IsPlaceholderProperty =
        DependencyProperty.Register(
            nameof(IsPlaceholder), 
            typeof(bool), 
            typeof(AccountCard), 
            new PropertyMetadata(false));

    public bool IsPlaceholder
    {
        get => (bool)GetValue(IsPlaceholderProperty);
        set => SetValue(IsPlaceholderProperty, value);
    }
    
    public static readonly DependencyProperty OnActionBtnProperty =
        DependencyProperty.Register(
            nameof(OnActionBtn), 
            typeof(bool), 
            typeof(AccountCard), 
            new PropertyMetadata(false));

    public bool OnActionBtn
    {
        get => (bool)GetValue(OnActionBtnProperty);
        set => SetValue(OnActionBtnProperty, value);
    }
    
    public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register(
        nameof(ImageSource),
        typeof(ImageSource),
        typeof(AccountCard),
        new PropertyMetadata(default(ImageSource)));
    
    public ImageSource ImageSource 
    {
        get => (ImageSource)GetValue(ImageSourceProperty);
        set => SetValue(ImageSourceProperty, value);
    }
    
    public static readonly DependencyProperty SelectCommandProperty = DependencyProperty.Register(
        nameof(SelectCommand),
        typeof(ICommand),
        typeof(AccountCard),
        new PropertyMetadata(null));
    
    public ICommand? SelectCommand 
    {
        get => (ICommand?)GetValue(SelectCommandProperty);
        set => SetValue(SelectCommandProperty, value);
    }
    
    
    public static readonly DependencyProperty AddAccountCommandProperty = DependencyProperty.Register(
        nameof(AddAccountCommand),
        typeof(ICommand),
        typeof(AccountCard),
        new PropertyMetadata(null));
    
    public ICommand? AddAccountCommand 
    {
        get => (ICommand?)GetValue(AddAccountCommandProperty);
        set => SetValue(AddAccountCommandProperty, value);
    }
    
    public static readonly DependencyProperty AccountAmountProperty = DependencyProperty.Register(
        nameof(AccountAmount),
        typeof(decimal),
        typeof(AccountCard),
        new PropertyMetadata(0m));
    
    public decimal AccountAmount 
    {
        get => (decimal)GetValue(AccountAmountProperty);
        set => SetValue(AccountAmountProperty, value);
    }
    
    public static readonly DependencyProperty IconMarginProperty = DependencyProperty.Register(
        nameof(IconMargin),
        typeof(Thickness),
        typeof(AccountCard),
        new PropertyMetadata(new Thickness(0,0,0,0)));

    public Thickness IconMargin
    {
        get => (Thickness)GetValue(IconMarginProperty); 
        set => SetValue(IconMarginProperty, value);
    }
    
    public static readonly DependencyProperty IconSizeProperty = DependencyProperty.Register(
        nameof(IconSize),
        typeof(double),
        typeof(AccountCard),
        new PropertyMetadata(16.0));

    public double IconSize
    {
        get => (double)GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }
    
    public static readonly DependencyProperty IconPathProperty = DependencyProperty.Register(
        nameof(IconPath),
        typeof(Uri),
        typeof(AccountCard),
        new PropertyMetadata(null));
    
    public Uri? IconPath 
    {
        get => (Uri?)GetValue(IconPathProperty);
        set => SetValue(IconPathProperty, value);
    }

    public static readonly DependencyProperty IconHorizontalAlignmentProperty = DependencyProperty.Register(
        nameof(IconHorizontalAlignment),
        typeof(HorizontalAlignment),
        typeof(AccountCard),
        new PropertyMetadata(null));

    public HorizontalAlignment IconHorizontalAlignment
    {
        get => (HorizontalAlignment)GetValue(IconHorizontalAlignmentProperty);
        set => SetValue(IconHorizontalAlignmentProperty, value);
    }

}