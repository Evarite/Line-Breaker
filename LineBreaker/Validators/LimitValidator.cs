#region

using LineBreaker.Notifications;
using Serilog;

#endregion

namespace LineBreaker.Validators;

public static class LimitValidator
{
    public static int Validate(string charactersLimit)
    {
        switch (charactersLimit)
        {
            case "":
                NotificationService.ShowError("Empty limit", "You must enter a characters limit");
                Log.Warning("CharactersLimit is empty");
                break;
            case "0":
                NotificationService.ShowError("Limit is zero", "Limit cannot be a zero");
                Log.Warning("CharactersLimit is zero");
                break;
        }

        var limit = 0;

        try
        {
            limit = int.Parse(charactersLimit);
        }
        catch (FormatException e)
        {
            NotificationService.ShowError("Invalid limit", "Limit must be a number");
            Log.Error($"Invalid limit {charactersLimit}: {e}");
        }

        return limit;
    }
}