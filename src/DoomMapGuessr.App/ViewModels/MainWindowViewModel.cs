using CommunityToolkit.Mvvm.ComponentModel;

using DoomMapGuessr.Services.Navigation;
using DoomMapGuessr.Views;


namespace DoomMapGuessr.ViewModels;

/// <summary>
/// View model for the <see cref="MainWindow" />.
/// </summary>
internal partial class MainWindowViewModel : ViewModelBase
{
    /// <summary>
    /// Initializes the ViewModel for the <see cref="MainWindow" />.
    /// </summary>
    public MainWindowViewModel() => ApplicationServices.Get<INavigationService>().NavigationRequested += OnNavigationRequested;

    private void OnNavigationRequested(object? sender, NavigationRequestEventArgs e) => CurrentPageIndex = (int)e.NewPageId;

    /// <summary>
    /// The currently shown page.
    /// </summary>
    public ViewModelBase CurrentPage =>
        (PageId)CurrentPageIndex switch
        {
            PageId.Home          => ApplicationServices.Get<HomePageViewModel>(),
            PageId.ClassicMode   => ApplicationServices.Get<ClassicModeViewModel>(),
            PageId.PrecisionMode => ApplicationServices.Get<PrecisionModeViewModel>(),
            PageId.Unlockables   => ApplicationServices.Get<AchievementsUnlockablesViewModel>(),
            PageId.Settings      => ApplicationServices.Get<SettingsPageViewModel>(),
            _                    => ApplicationServices.Get<HomePageViewModel>()
        };

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentPage))]
    public partial int CurrentPageIndex { get; set; } = 0;
}
