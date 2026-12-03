#region

using LineBreaker.Notifications;
using Serilog;

#endregion

namespace LineBreaker.Validators;

public static class LimitValidator
{
    public static bool Validate(string charactersLimit, out int intLimit)
    {
        intLimit = 0;
        
        if (string.IsNullOrWhiteSpace(charactersLimit))
        {
            NotificationService.ShowError("Empty limit", "You must enter a characters limit");
            Log.Warning("CharactersLimit is empty");
            return false;
        }

        if (!int.TryParse(charactersLimit, out int limit) || limit <= 0)
        {
            NotificationService.ShowError("Invalid limit", "Limit must be a positive number");
            Log.Warning("CharactersLimit is invalid or zero");
            return false;
        }
        
        intLimit = limit;

        return true;
    }
}