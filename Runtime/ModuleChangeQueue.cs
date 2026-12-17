using System;
using System.Threading.Tasks;

namespace RPGFramework.Core
{
    /// <summary>Runs module changes one at a time, in the order they were asked for.</summary>
    internal sealed class ModuleChangeQueue
    {
        private Task m_LastEnded;

        internal ModuleChangeQueue()
        {
            m_LastEnded = Task.CompletedTask;
        }

        /// <summary>
        /// Runs the change once every one asked for before it has ended, whether or not it failed. The task is the
        /// change's own, so a failure is seen by whoever asked for it.
        /// </summary>
        internal Task RunAsync(Func<Task> change)
        {
            Task                       previousEnded = m_LastEnded;
            TaskCompletionSource<bool> ended         = new TaskCompletionSource<bool>();

            // Before the change begins, as a module may ask for another while it is being left.
            m_LastEnded = ended.Task;

            return RunAfterAsync(previousEnded, change, ended);
        }

        private static async Task RunAfterAsync(Task previousEnded, Func<Task> change, TaskCompletionSource<bool> ended)
        {
            await previousEnded;

            try
            {
                await change();
            }
            finally
            {
                ended.SetResult(true);
            }
        }
    }
}
