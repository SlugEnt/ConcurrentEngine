using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SlugEnt.ConcurrentEngineQueue;

/// <summary>
/// Enum listing the possible startuses of a task.
/// </summary>
public enum EnumProcessingTaskStatus
{
	/// <summary>
	/// Indicates that the entity has been created but not yet processed further.
	/// </summary>
	Created = 0,        

	/// <summary>
	/// Indicates that the operation or item is scheduled to occur or be processed.
	/// </summary>
    Scheduled = 50,

    /// <summary>
    /// Indicates that the task has been started
    /// </summary>
    Started = 100,

	/// <summary>
	/// Indicates that an operation has completed with an error state.
	/// </summary>
	Errored = 200,

	/// <summary>
	/// Indicates that the operation has completed successfully and no further action is required.
	/// </summary>
	Completed = 254
}

