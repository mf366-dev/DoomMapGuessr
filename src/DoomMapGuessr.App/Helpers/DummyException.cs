using System;


namespace DoomMapGuessr.Helpers;

/// <summary>
/// An exception with the sole purpose of being thrown in
/// order to force <c>catch</c> statements to run.
/// </summary>
#pragma warning disable CA1032
internal sealed class DummyException(string message) : Exception(message);
#pragma warning restore CA1032
