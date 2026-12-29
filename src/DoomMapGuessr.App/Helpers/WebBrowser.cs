using System;
using System.Diagnostics;
using System.Threading.Tasks;


namespace DoomMapGuessr.Helpers;

/// <summary>
/// Helper class for default webbrowser usage.
/// </summary>
internal static class WebBrowser
{
    /// <summary>
    /// Opens a URL in the default browser.
    /// </summary>
    /// <param name="url">The URL</param>
    /// <returns><c>true</c> if successful</returns>
    public static bool OpenUrl(string url)
    {
        try
        {
            ProcessStartInfo psi = new() { FileName = url, UseShellExecute = true };

            using var _ = Process.Start(psi);

            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return false;
        }
    }

    /// <summary>
    /// Opens a URL in the default browser, async.
    /// </summary>
    /// <param name="url">The URL to open</param>
    /// <returns></returns>
    public static async Task<Process?> OpenUrlAsync(string url)
    {
        try
        {
            ProcessStartInfo psi = new() { FileName = url, UseShellExecute = true };

            return await Task.Run(() => Process.Start(psi)).ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            return null;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return null;
        }
    }
}
