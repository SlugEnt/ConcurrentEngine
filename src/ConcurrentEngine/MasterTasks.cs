using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SlugEnt.ConcurrentEngineQueue;

namespace SlugEnt.ConcurrentEngineQueue;

/// <summary>
/// A Dictionary of Tasks.  Provides more advanced capabilities to clone and add.
/// </summary>
public class MasterTasks : Dictionary<int, ProcessingTask>
{
    /// <summary>
    /// Constructor
    /// </summary>
    public MasterTasks() : base() { }


    /// <summary>
    /// Adds a task to the task list
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="id"> Id of the task</param>
    /// <param name="speed">How fast the task typically runs in</param>
    /// <param name="methodToRun">What method is to be run when the task is executed.</param>
    public void Add<T>(T id,
                       EnumProcessingTaskSpeed speed,
                       Func<Object, bool> methodToRun) where T : Enum
    {
        int keyId = Convert.ToInt32(id);

        ProcessingTask processingTask = ProcessingTask.CreateReferenceTask(
                                                                           Enum.GetName(typeof(T), id),
                                                                           keyId,
                                                                           speed,
                                                                           methodToRun
                                                                          );

        base.Add(keyId, processingTask);
    }


    /// <summary>
    /// Copies an existing task and creates a new instance of it with the same method and speed, but with a new payload.  This is used to create new tasks to be added to the processing queues based on the master task definitions.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="id"></param>
    /// <param name="payload"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public ProcessingTask Clone<T>(T id,
                                   Object payload) where T : Enum
    {
        int keyId = Convert.ToInt32(id);

        if (!base.TryGetValue(keyId, out ProcessingTask masterTask))
        {
            throw new ArgumentException("The Master Task ID [ " +
                                        keyId +
                                        " ] with name: [ " +
                                        id.ToString() +
                                        " ] was not found in the MasterTasks Dictionary.");
        }

        ProcessingTask newTask = masterTask.CloneTask(payload);
        return newTask;
    }
}