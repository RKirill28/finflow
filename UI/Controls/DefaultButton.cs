using System.Windows;
using System.Windows.Controls;

namespace FinFlow.UI.Controls;

public class DefaultButton : Button
{
    static DefaultButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(DefaultButton),
            new FrameworkPropertyMetadata(typeof(DefaultButton)));
    }
}
