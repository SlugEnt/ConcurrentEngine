using System;

namespace ProcessQueueManager.DatetimeProvider;

/// <summary>
/// Provides access to the current local and UTC date and time as a <see cref="DateTimeOffset"/> value.  
/// This allows you to mock the current date and time in your unit tests, which is not possible with the standard DateTimeOffset class.  
/// You can use this interface to create a custom implementation that returns a fixed date and time for testing purposes, or to return the actual current date and time in production code.
/// </summary>
public interface IDateTimeOffsetProvider
{
    /// <summary>
    /// Gets the current date and time in local time zone
    /// </summary>
    DateTimeOffset Now { get; }

    /// <summary>
    /// // Gets the current date and time in Coordinated Universal Time (UTC)
    /// </summary>
    DateTimeOffset UtcNow { get; }
}