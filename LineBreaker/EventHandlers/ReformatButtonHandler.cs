#region

using System.Windows;
using LineBreaker.Validators;

#endregion

namespace LineBreaker.EventHandlers;

public static class ReformatButtonHandler
{
    public static void OnButtonClick(object sender, RoutedEventArgs args,
        string charactersLimit)
    {
        if (LimitValidator.Validate(charactersLimit, out int limit))
        {
            
        }
    }
}