using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SlugEnt.ConcurrentEngineQueue;

/// <summary>
/// Specifies the available processing speeds for a task.
/// </summary>
/// <remarks>Use this enumeration to indicate the desired speed at which a processing task should be performed.
/// The selected value may affect performance characteristics such as resource usage or completion time, depending on
/// the implementation.</remarks>
public enum EnumProcessingTaskSpeed
{
    /// <summary>
    /// The Task executes in a short amount of time, typically less than 3 seconds.  This is for tasks that are expected to complete very quickly and have minimal resource requirements.
    /// </summary>
    Fast,

    /// <summary>
    /// The task executes in a moderate amount of time, typically between 3 seconds and 30 seconds.  This is for tasks that are expected to take a bit longer than fast tasks but still complete within a reasonable timeframe.
    /// </summary>
	Moderate,

    /// <summary>
    /// Indicates that the task executes in a long amount of time, typically more than 30 seconds.  This is for tasks that are expected to take a significant amount of time to complete and may have higher resource requirements.
    /// </summary>
	Slow
}

