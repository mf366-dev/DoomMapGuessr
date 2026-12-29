using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

using IniParser.Model;
using IniParser.Model.Configuration;
using IniParser.Model.Formatting;
using IniParser.Parser;


namespace DoomMapGuessr.Services.Settings;

/// <summary>
/// A service that handles storage of settings in INI format.
/// </summary>
public sealed class IniSettingsService : IIniSettingsService,
    IDisposable,
    IAsyncDisposable
{
    private readonly IniParserConfiguration defaultConfiguration = new()
    {
        AllowCreateSectionsOnFly = true,
        AllowDuplicateKeys = false,
        AllowDuplicateSections = false,
        AllowKeysWithoutSection = false,
        AssigmentSpacer = " ",
        CaseInsensitive = true,
        CommentString = ";",
        ConcatenateDuplicateKeys = true,
        KeyValueAssigmentChar = '=',
        NewLineStr = Environment.NewLine,
        OverrideDuplicateKeys = false,
        SectionEndChar = ']',
        SectionStartChar = '[',
        ThrowExceptionsOnError = true
    };

    private readonly string pathToSettings;

    private IniData? actualIni;

    private bool disposedValue;

    private string stringifiedData = "";

    /// <summary>
    /// Initializes this service with a path to the settings file.
    /// </summary>
    /// <param name="filepath">The filepath</param>
    public IniSettingsService(string filepath)
    {
        ArgumentException.ThrowIfNullOrEmpty(filepath);
        pathToSettings = filepath;
    }

    /// <summary>
    /// Initializes this service with a representation of the settings file.
    /// </summary>
    /// <param name="file">The file</param>
    public IniSettingsService(FileInfo? file)
    {
        ArgumentNullException.ThrowIfNull(file);
        pathToSettings = file.FullName;
    }

    /// <inheritdoc/>
    public event EventHandler<SettingsChangedEventArgs<object?>>? SettingsChanged;

    /// <summary>
    /// Whether the data has been loaded and parsed.
    /// </summary>
    [MemberNotNullWhen(true, nameof(actualIni))]
    public bool IsIniParsed => actualIni is not null;

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (!disposedValue)
        {
            await SaveAsync().ConfigureAwait(false);

            actualIni = null;
            stringifiedData = "";

            disposedValue = true;
        }

        GC.SuppressFinalize(this);

        await ValueTask.CompletedTask.ConfigureAwait(false);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (!disposedValue)
        {
            Save();

            actualIni = null;
            stringifiedData = "";

            disposedValue = true;
        }

        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public void Add<T>(
        string key,
        T value
    )
    {
        EnsureIniParsed();

        if (Contains(key))
            throw new ArgumentException("Key already has a value associated to it.");

        SetValue(key, value);
    }

    /// <inheritdoc />
    public bool Contains(string key)
    {
        EnsureIniParsed();

        return actualIni.TryGetKey(key, out _);
    }

    /// <inheritdoc />
    public bool ContainsSection(string sectionName)
    {
        EnsureIniParsed();

        return actualIni.Sections.ContainsSection(sectionName);
    }

    /// <inheritdoc />
    public void CreateSection(string sectionName)
    {
        EnsureIniParsed();
        actualIni.Sections.AddSection(sectionName);
    }

    /// <inheritdoc />
    public bool GetBoolean(string key)
    {

        string str = GetString(key);

        if (String.IsNullOrEmpty(str))
            return false;

        if (Boolean.TryParse(str, out bool b))
            return b;

        if (Double.TryParse(str, CultureInfo.InvariantCulture, out double d) && Math.Abs(Math.Abs(d) - 1.0) < Double.Epsilon)
            return true;

        return Int32.TryParse(str, out int i) && Math.Abs(i) != 0;

    }

    /// <inheritdoc />
    public double GetDouble(string key) =>
        Double.TryParse(GetString(key), CultureInfo.InvariantCulture, out double result)
            ? result
            : Double.NaN;

    /// <inheritdoc />
    public int GetInt32(string key) =>
        Int32.TryParse(GetString(key), out int result)
            ? result
            : -1;

    /// <inheritdoc />
    public long GetInt64(string key) =>
        Int64.TryParse(GetString(key), out long result)
            ? result
            : -1;

    /// <inheritdoc />
    public string GetString(string key)
    {
        EnsureIniParsed();

        return actualIni.TryGetKey(key, out string? value)
                   ? value
                   : "";
    }

    /// <inheritdoc />
    public void Save()
    {
        EnsureIniParsed();

        string? contents = actualIni.ToString(new DefaultIniDataFormatter(defaultConfiguration));

        File.WriteAllText(pathToSettings, contents);
    }

    /// <inheritdoc />
    public async Task SaveAsync()
    {
        EnsureIniParsed();

        string? contents = actualIni.ToString(new DefaultIniDataFormatter(defaultConfiguration));

        await File.WriteAllTextAsync(pathToSettings, contents).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public void SetValue<T>(
        string key,
        T value
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        EnsureIniParsed();
        string[] split = key.Split('.', 2);

        if (split.Length != 2)
            throw new ArgumentException("The key must be in <section>.<key> format.", nameof(key));

        string? oldValue = Contains(key) ? actualIni[split[0]][split[1]] : null;

        string? newValue = value is null ? "null" : value switch
        {
            double d => d.ToString(CultureInfo.InvariantCulture),
            long l   => l.ToString(CultureInfo.InvariantCulture),
            int i    => i.ToString(CultureInfo.InvariantCulture),
            bool b   => b ? "True" : "False",
            _        => value.ToString()
        };

        actualIni[split[0]][split[1]] = newValue;
        SettingsChanged?.Invoke(this, new SettingsChangedEventArgs<object?>(key, oldValue, newValue));
    }

    // ReSharper disable once EmptyDestructor
    /// <summary>
    /// <c>~IniSettingsService</c>
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    ~IniSettingsService() { }

    /// <summary>
    /// Loads the settings as a string.
    /// </summary>
    /// <returns>Self</returns>
    public IniSettingsService Load() => Load("; This file was created by DoomMapGuessr.Services.IniSettingsService");

    /// <summary>
    /// Loads the settings as a string.
    /// </summary>
    /// <param name="defaultData">The data to use if the file is missing</param>
    /// <returns>Self</returns>
    public IniSettingsService Load(string defaultData)
    {

        string? directoryPath = Path.GetDirectoryName(pathToSettings);

        if (!File.Exists(pathToSettings) && directoryPath is not null)
        {

            Directory.CreateDirectory(directoryPath);
            File.WriteAllText(pathToSettings, defaultData);

        }

        stringifiedData = File.ReadAllText(pathToSettings);

        return this;

    }

    /// <summary>
    /// Parses the settings and converts them to actual INI,
    /// using the default parser configuration.
    /// </summary>
    /// <returns>Self</returns>
    public IniSettingsService Parse() => Parse(defaultConfiguration);

    /// <summary>
    /// Parses the settings and converts them to actual INI.
    /// </summary>
    /// <param name="configuration">The parser configuration</param>
    /// <returns>Self</returns>
    public IniSettingsService Parse(IniParserConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        configuration.ThrowExceptionsOnError = true; // force this to be true
        IniDataParser parser = new(configuration);

        actualIni = parser.Parse(stringifiedData);

        return this;
    }

    [MemberNotNull(nameof(actualIni))]
    private void EnsureIniParsed()
    {
        if (!IsIniParsed)
            throw new InvalidDataException("The settings have not been parsed yet");
    }
}
