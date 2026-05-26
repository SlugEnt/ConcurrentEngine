using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcessQueueManager.DatetimeProvider;

/// <summary>
/// Provides access to the current local and UTC date and time as a <see cref="DateTimeOffset"/> value.
/// </summary>
public class DateTimeOffsetProvider : IDateTimeOffsetProvider
{
    /// <summary>
    /// Returns the current date time into the local time zone as a DateTimeOffset.  This is the same as DateTimeOffset.Now
    /// </summary>
    public DateTimeOffset Now => DateTimeOffset.Now;

    /// <summary>
    /// Gets the current date and time in Coordinated Universal Time (UTC).
    /// </summary>
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
