using System;
using System.Threading;
using UnityEngine;

namespace Utils.Async
{
    /// <summary>
    ///     Synchronization context utility.
    /// </summary>
    public static class SyncContextUtil
    {
        /// <summary>
        ///     Unity main thread Id.
        /// </summary>
        public static int UnityThreadId { get; private set; }

        /// <summary>
        ///     Unity synchronization context.
        /// </summary>
        public static SynchronizationContext UnitySynchronizationContext { get; private set; }

        /// <summary>
        ///     Installs utility.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
            UnitySynchronizationContext = SynchronizationContext.Current;
            UnityThreadId = Thread.CurrentThread.ManagedThreadId;
        }

        /// <summary>
        ///     Runs action in UnitySynchronizationContext.
        /// </summary>
        /// <param name="action">The action.</param>
        /// <returns>True - is ran successfully, else - False.</returns>
        public static bool Run(Action action)
        {
            if (action == null)
                return false;

            if (SynchronizationContext.Current == UnitySynchronizationContext) action();
            else UnitySynchronizationContext.Post(_ => action(), null);

            return true;
        }
    }
}