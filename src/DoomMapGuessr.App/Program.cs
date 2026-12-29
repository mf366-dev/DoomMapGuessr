/*
 * ________                   ______  ___           _________
 * ___  ___\_______________ _____   |/ _/_____________  ____/__  ________________________
 * __  / /_/ ___\ ___\  __ `___\  /|_/ /  __ `/_  ___\ / ___  / /_/ __\  ___/  ___/  ___/
 * _  /_/ / /_////_/_/ / / / /_/ /  / // /_/ /_  /_////_/ // /_/ /  __(__  )(__  )  /
 * /_____/\____\____/_/ /_/ /_/_/  /_/ \__,_/_  .___\____/ \__,_/\___/____//____//_/
 *                                           /_/
 *
 * Copyright (c) 2024-2026 Matthew
 * MIT License
 *
 * DoomMapGuessr - the geo-guessing game of DOOM
 *
 */

using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

using Avalonia;

using DoomMapGuessr.Data.Connection;
using DoomMapGuessr.Helpers;
using DoomMapGuessr.Models;
using DoomMapGuessr.Services.Cache;
using DoomMapGuessr.Services.Cache.Abstractions;
using DoomMapGuessr.Services.Navigation;
using DoomMapGuessr.Services.Settings;
using DoomMapGuessr.ViewModels;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


namespace DoomMapGuessr;

#pragma warning disable CA1515

// ReSharper disable once ConvertToStaticClass
internal sealed class Program
{
    private static readonly Uri databaseUri = new("https://raw.githubusercontent.com/MF366-Coding/DoomMapGuessr/refs/heads/main/data/MAPDAT4.db");

    private static readonly Uri dateOfLastUpdateUri = new("https://raw.githubusercontent.com/MF366-Coding/DoomMapGuessr/refs/heads/main/data/MAPDAT4.dolu");

    public static IHost Host { get; private set; } = null!;

    public static string AppDataDirectory => Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "dev.mf366.doommapguessr");

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
                  .UsePlatformDetect()
                  .WithInterFont()
                  .LogToTrace();

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args)
                 .ConfigureServices((
                                        ctx,
                                        services
                                    ) =>
                                    {
                                        services.AddSingleton<IIniSettingsService>(_ => new IniSettingsService(Path.Join(AppDataDirectory, "config.ini")));

                                        services.AddSingleton<IFullCachingService>(_ => new CachingService(Path.Join(AppDataDirectory, "AppCache")));

                                        services.AddSingleton<MainWindowViewModel>();
                                        services.AddSingleton<HomePageViewModel>();
                                        services.AddSingleton<ClassicModeViewModel>();
                                        services.AddSingleton<PrecisionModeViewModel>();
                                        services.AddSingleton<AchievementsUnlockablesViewModel>();
                                        services.AddSingleton<SettingsPageViewModel>();

                                        services.AddSingleton<SqLiteConnectionFactory>();

                                        services.AddSingleton<INavigationService, NavigationSystem>();
                                    }
                 );

    public static void PrepareApplicationSettings(IIniSettingsService settings)
    {
        SettingsSetupService.PrepareApplicationSettings(settings);
        settings.Save();
    }

    private static async Task PrepareApplicationSettingsAsync(IIniSettingsService settings)
    {
        SettingsSetupService.PrepareApplicationSettings(settings);
        await settings.SaveAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// DoomMapGuessr entry point.
    /// </summary>
    /// <param name="args">Commandline arguments</param>
    /// <remarks>
    /// Initialization code. Don't use any Avalonia, third-party APIs or any
    /// SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    /// yet and stuff might break.
    /// </remarks>
    [STAThread]
    public static async Task<int> Main(string[] args)
    {
        // DoomMapGuessr [DbZeroSource] [DoluZeroSource]
        await PrepareRequirementsAsync(args).ConfigureAwait(false);

        BuildAvaloniaApp()
            #if DEBUG
            .WithDeveloperTools()
            #endif
            .StartWithClassicDesktopLifetime(args);

        return 0;
    }

    private static void PrepareDependencyInjection(string[] args)
    {
        Host = CreateHostBuilder(args).Build();
        Host.Start();
        ApplicationServices.Root = Host.Services;
    }

    private static async Task PrepareDependencyInjectionAsync(string[] args)
    {
        Host = CreateHostBuilder(args).Build();
        await Host.StartAsync().ConfigureAwait(false);
        ApplicationServices.Root = Host.Services;
    }

    public static void PrepareRequirements(string[] args)
    {
        // Host and DI
        PrepareDependencyInjection(args);
        ApplicationServices.VersionInfo = new ApplicationVersioningInformation(Assembly.GetExecutingAssembly());

        PrepareApplicationSettings(ApplicationServices.Get<IIniSettingsService>());

        // Fetch latest release
        if (ApplicationServices.Get<IIniSettingsService>().GetBoolean("Update.Check"))
            ApplicationServices.SavedRelease = ReleaseFetcher.FetchLatest("mf366-dev", "DoomMapGuessr");
    }

    public static async Task PrepareRequirementsAsync(string[] args)
    {
        // Host and DI
        await PrepareDependencyInjectionAsync(args).ConfigureAwait(false);
        ApplicationServices.VersionInfo = new ApplicationVersioningInformation(Assembly.GetExecutingAssembly());

        await PrepareApplicationSettingsAsync(ApplicationServices.Get<IIniSettingsService>()).ConfigureAwait(false);

        // Fetch latest release
        if (ApplicationServices.Get<IIniSettingsService>().GetBoolean("Update.Check"))
            ApplicationServices.SavedRelease = await ReleaseFetcher.FetchLatestAsync("mf366-dev", "DoomMapGuessr").ConfigureAwait(false);
    }
}
#pragma warning restore CA1515
