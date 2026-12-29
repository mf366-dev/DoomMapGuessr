using System;
using System.Globalization;
using System.Linq;

using DoomMapGuessr.Services.Settings;


namespace DoomMapGuessr.Helpers;

internal static class SettingsSetupService
{
    public static void PrepareApplicationSettings(IIniSettingsService settings)
    {
        switch (settings)
        {
            case null:
                throw new ArgumentNullException(nameof(settings), "Settings service cannot be null.");

            case IniSettingsService { IsIniParsed: false } ini:
                ini.Load().Parse();

                break;
        }

        #region Language

        settings.CreateSectionIfNotFound("Language");

        if (!settings.Contains("Language.Culture") ||
            !CultureInfo.GetCultures(CultureTypes.AllCultures)
                        .Any(c => String.Equals(
                                 settings.GetString("Language.Culture"),
                                 c.Name,
                                 StringComparison.OrdinalIgnoreCase
                             )
                        )
           )
        {
            settings.SetValue(
                "Language.Culture",
                App.AllowedCultures.Contains(App.SystemCulture.Name, StringComparer.OrdinalIgnoreCase)
                    ? App.SystemCulture.Name
                    : App.AllowedCultures[0]
            );
        }

        #endregion

        #region GUI Settings

        settings.CreateSectionIfNotFound("GUI");

        string? followSystem = settings.GetString("GUI.FollowSystem");

        if (!settings.Contains("GUI.FollowSystem") || (followSystem != "0" && followSystem != "1"))
            settings.SetValue("GUI.FollowSystem", 1);

        string? darkTheme = settings.GetString("GUI.DarkTheme");

        if (!settings.Contains("GUI.DarkTheme") || (darkTheme != "0" && darkTheme != "1"))
            settings.SetValue("GUI.DarkTheme", 1);

        string? blurEffects = settings.GetString("GUI.BlurEffects");

        if (!settings.Contains("GUI.BlurEffects") || (blurEffects != "0" && blurEffects != "1"))
            settings.SetValue("GUI.BlurEffects", 1);

        #endregion

        #region Database Settings

        settings.CreateSectionIfNotFound("Database");

        if (!settings.Contains("Database.DateOfLastCheck") || settings.GetInt64("Database.DateOfLastCheck") == -1)
            settings.SetValue("Database.DateOfLastCheck", new DateTime(0, DateTimeKind.Utc).Ticks.ToString(CultureInfo.InvariantCulture));

        #endregion

        #region Screenshot Settings

        settings.CreateSectionIfNotFound("Screenshots");

        int aspectRatio = settings.GetInt32("Screenshots.AspectRatio");

        if (!settings.Contains("Screenshots.AspectRatio") || aspectRatio < 0 || aspectRatio > 3)
            settings.SetValue("Screenshots.AspectRatio", 0);

        int colorBlindness = settings.GetInt32("Screenshots.ColorBlindness");

        if (!settings.Contains("Screenshots.ColorBlindness") || colorBlindness < 0 || colorBlindness > 4)
            settings.SetValue("Screenshots.ColorBlindness", 0);

        #endregion

        #region Update Settings

        settings.CreateSectionIfNotFound("Update");

        string? checkUpd = settings.GetString("Update.Check");

        if (!settings.Contains("Update.Check") || (checkUpd != "1" && checkUpd != "0"))
            settings.SetValue("Update.Check", 1); // 1 for always check, 0 for never check

        #endregion
    }
}
