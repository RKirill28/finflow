namespace FinFlow.UI.Controls;
using System.Windows;
using System.Windows.Controls;

public class DefaultListBox : ListBox
{
    static DefaultListBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(DefaultListBox),
            new FrameworkPropertyMetadata(typeof(DefaultListBox)));
    } 
    
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(DefaultListBox),
        new PropertyMetadata(string.Empty));
 
    // Заголовок над строками. Пустой: заголовок скрыт
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }
 
    public static readonly DependencyProperty EmptyTextProperty = DependencyProperty.Register(
        nameof(EmptyText),
        typeof(string),
        typeof(DefaultListBox),
        new PropertyMetadata(string.Empty));
 
    // Надпись, когда в списке нет ни одной строки
    public string EmptyText
    {
        get => (string)GetValue(EmptyTextProperty);
        set => SetValue(EmptyTextProperty, value);
    }
}
    