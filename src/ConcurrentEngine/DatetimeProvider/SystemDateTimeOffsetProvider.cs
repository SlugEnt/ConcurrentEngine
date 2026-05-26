using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcessQueueManager.DatetimeProvider;

/// <summary>
/// Provides the .Net Core DateTime Standard Methods
/// </summary>
public class SystemDateTimeOffsetProvider : IDateTimeOffsetProvider
{
    /// <summary>
    /// Gets the current date and time in Coordinated Universal Time (UTC).
    /// </summary>
    public DateTimeOffset UtcNow
    {
        get { return DateTimeOffset.UtcNow; }
    }

    /// <summary>
    /// Returns Current DateTimeOffset with the offset of the local system.  This is the same as DateTimeOffset.Now
    /// </summary>
    public DateTimeOffset Now
    {
        get { return DateTimeOffset.Now; }
    }
}