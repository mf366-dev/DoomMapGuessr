namespace DoomMapGuessr.Services.Navigation;

/// <summary>
/// Represents the ID of a page.
/// </summary>
public enum PageId
{
    /// <summary>
    /// The home page.
    /// </summary>
    Home = 0,

    /// <summary>
    /// The page containing the classic game mode.
    /// </summary>
    ClassicMode,

    /// <summary>
    /// The page containing the precision game mode.
    /// </summary>
    PrecisionMode,

    /// <summary>
    /// The achievements page.
    /// </summary>
    Unlockables,

    /// <summary>
    /// The settings page.
    /// </summary>
    Settings
}
