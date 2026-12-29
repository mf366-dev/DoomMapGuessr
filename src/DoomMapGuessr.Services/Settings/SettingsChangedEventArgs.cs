using System;
using System.Diagnostics.CodeAnalysis;


namespace DoomMapGuessr.Services.Settings;

/// <summary>
/// Arguments to be passed to a settings event
/// when a setting is altered.
/// </summary>
/// <typeparam name="T">The value type</typeparam>
/// <param name="key">See <see cref="Key"/>.</param>
/// <param name="oldValue">See <see cref="OldValue"/>.</param>
/// <param name="newValue">See <see cref="NewValue"/>.</param>
/// <param name="wasOperationSuccessful">See <see cref="WasOperationSuccessful"/>.</param>
public class SettingsChangedEventArgs<T>(
    string key,
    T oldValue,
    T newValue,
    bool wasOperationSuccessful = true
) : EventArgs, IEquatable<SettingsChangedEventArgs<T>>
{

    /// <summary>
    /// The key whose value was altered.
    /// </summary>
    public string Key { get; init; } = key;

    /// <summary>
    /// The key's old value.
    /// </summary>
    public T OldValue { get; init; } = oldValue;

    /// <summary>
    /// The key's new value.
    /// </summary>
    public T NewValue { get; init; } = newValue;

    /// <summary>
    /// Whether the settings edit operation was successful.
    /// </summary>
    public bool WasOperationSuccessful { get; init; } = wasOperationSuccessful;

    /// <inheritdoc />
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is SettingsChangedEventArgs<T> args && Equals(args);

    /// <summary>
    /// Checks if the instance is equal to another instance.
    /// </summary>
    /// <param name="eventArgs">The other instance.</param>
    /// <returns>True if equals.</returns>
    public bool Equals(SettingsChangedEventArgs<T>? eventArgs) =>
        eventArgs is not null &&
        Key.Equals(eventArgs.Key, StringComparison.Ordinal) &&
        OldValue != null &&
        OldValue.Equals(eventArgs.OldValue) &&
        NewValue != null &&
        NewValue.Equals(eventArgs.NewValue) &&
        WasOperationSuccessful == eventArgs.WasOperationSuccessful;

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Key, OldValue, NewValue);

    /// <summary>
    /// Checks if the event's arguments are equals.
    /// </summary>
    /// <param name="left"></param>
    /// <param name="right"></param>
    /// <returns>True if they are equals.</returns>
    public static bool operator ==(SettingsChangedEventArgs<T>? left, SettingsChangedEventArgs<T>? right) => (left?.Equals(right)) ?? false;

    /// <summary>
    /// Checks if the event's arguments are different.
    /// </summary>
    /// <param name="left"></param>
    /// <param name="right"></param>
    /// <returns>True if they are different.</returns>
    public static bool operator !=(SettingsChangedEventArgs<T>? left, SettingsChangedEventArgs<T>? right) => !(left == right);
}
