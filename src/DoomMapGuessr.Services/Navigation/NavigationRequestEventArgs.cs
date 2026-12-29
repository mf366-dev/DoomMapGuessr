using System;


namespace DoomMapGuessr.Services.Navigation;

public class NavigationRequestEventArgs : EventArgs
{
    public PageId NewPageId { get; set; }

    public string? Parameter { get; set; }
}
