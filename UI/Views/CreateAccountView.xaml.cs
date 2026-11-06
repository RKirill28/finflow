using System.Windows.Controls;
using System.Windows.Input;
using FinFlow.UI.ViewModels;

using System.Text.RegularExpressions;
namespace FinFlow.UI.Views;

public partial class CreateAccountView : UserControl
{
    public CreateAccountView()
    {
        InitializeComponent();
    }

    private void UIElement_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        Regex regex = new Regex("[^0-9]+");
        e.Handled = regex.IsMatch(e.Text);
    }
}