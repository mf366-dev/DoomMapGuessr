using System;


namespace DoomMapGuessr.Services.Navigation;

/// <summary>
/// A navigation service.
/// </summary>
public interface INavigationService
{
    /// <summary>
    /// An event that triggers when there's a navigation request.
    /// </summary>
    event EventHandler<NavigationRequestEventArgs>? NavigationRequested;

    /// <summary>
    /// Navigates to a page.
    /// </summary>
    /// <param name="id">The ID of the page.</param>
    void NavigateTo(PageId id);

    /// <summary>
    /// Navigates to a page.
    /// </summary>
    /// <param name="sender">The object firing the event.</param>
    /// <param name="id">The ID of the page.</param>
    /// <param name="parameter">A parameter to pass to the request.</param>
    void NavigateTo(object? sender, PageId id, string? parameter);
}
