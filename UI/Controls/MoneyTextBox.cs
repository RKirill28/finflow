using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;


namespace FinFlow.UI.Controls;

public class MoneyTextBox : DefaultTextBox
{
    private const string Suffix = " ₽";

    private static readonly Regex AllowedPattern = new(@"^[0-9]{0,12}(\.[0-9]{0,2})?$");
    
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    private bool _updatingText;

    public MoneyTextBox()
    {
        DataObject.AddPastingHandler(this, OnPaste);

        Loaded += (_, _) =>
        {
            if (!IsKeyboardFocused) ShowFormatted();
        };
    }
    
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(decimal),
        typeof(MoneyTextBox),
        new FrameworkPropertyMetadata(
            0m,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnValueChanged));

    public decimal Value
    {
        get => (decimal)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var box = (MoneyTextBox)d;
        if (!box.IsKeyboardFocused)
            box.ShowFormatted();
    }

    protected override void OnPreviewTextInput(TextCompositionEventArgs e)
    {
        base.OnPreviewTextInput(e);
        
        var input = e.Text == "," ? "." : e.Text;

        if (!IsValidAfter(input))
        {
            e.Handled = true;
            return;
        }
        
        if (input != e.Text)
        {
            e.Handled = true;
            var start = SelectionStart;
            SelectedText = input;
            CaretIndex = start + input.Length;
        }
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (e.Key == Key.Space)
            e.Handled = true;
    }

    private void OnPaste(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is not string pasted || !IsValidAfter(pasted)) 
            e.CancelCommand();
    }

    private bool IsValidAfter(string input)
    {
        var text = Text.Remove(SelectionStart, SelectionLength).Insert(SelectionStart, input);
        return AllowedPattern.IsMatch(text);
    }

    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        base.OnTextChanged(e);
        
        if(IsKeyboardFocused && !_updatingText)
            Value = ParseOrZero(Text);
    }

    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        
        SetTextSilently(Value == 0 ? string.Empty : Value.ToString("F2", Culture));
        Dispatcher.BeginInvoke(new Action(SelectAll));
    }

    protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnLostKeyboardFocus(e);
        ShowFormatted();
    }
    
    private void ShowFormatted() => 
        SetTextSilently(Value.ToString("F2", Culture) + Suffix);

    private void SetTextSilently(string text)
    {
        _updatingText = true;
        try
        {
            Text = text;
        } 
        finally
        {
            _updatingText = false;
        }
    }
    
    private static decimal ParseOrZero(string text) =>
        decimal.TryParse(text, NumberStyles.AllowDecimalPoint, Culture, out var result) ? result : 0m;
}