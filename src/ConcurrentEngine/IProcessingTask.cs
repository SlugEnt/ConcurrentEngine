using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SlugEnt.ConcurrentEngineQueue;

/// <summary>
/// Represents a processing task that can be executed within the concurrent engine.  This interface defines the properties and methods that a processing task must implement to be compatible with the engine's processing framework.
/// </summary>	
public interface IProcessingTask
	
{
	/// <summary>
	/// Name of the task
	/// </summary>
	public string Name { get; }

	/// <summary>
	/// Gets the unique identifier for the task type.
	/// </summary>
	public int TaskTypeId { get; }

	/// <summary>
	/// Gets the speed setting used for processing tasks.
	/// </summary>
	public EnumProcessingTaskSpeed TaskSpeed { get; }

	/// <summary>
	/// Gets the current processing status of the task.
	/// </summary>
	public EnumProcessingTaskStatus Status { get; }


    /// <summary>
    /// Gets the payload associated with the task, which can be any object containing relevant data or information needed for processing.
    /// </summary>
    public object Payload { get; }


	/// <summary>
	/// When the task started running.
	/// </summary>
	public DateTimeOffset ExecutionStart { get; }

	/// <summary>
	/// The Time when the task should be killed, because it has run too long
	/// </summary>
	public DateTimeOffset KillTime { get; }

	/// <summary>
	/// Runs the task
	/// </summary>
	/// <returns></returns>
	public bool Execute ();
}

