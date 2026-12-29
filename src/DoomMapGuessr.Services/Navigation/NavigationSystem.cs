using System;


namespace DoomMapGuessr.Services.Navigation;

public sealed class NavigationSystem : INavigationService
{
    /// <inheritdoc />
    public event EventHandler<NavigationRequestEventArgs>? NavigationRequested;

    /// <inheritdoc />
    public void NavigateTo(PageId id) => NavigateTo(null, id, null);

    /// <inheritdoc />
    public void NavigateTo(object? sender, PageId id, string? parameter) =>
        NavigationRequested?.Invoke(sender, new NavigationRequestEventArgs { NewPageId = id, Parameter = parameter });
}
