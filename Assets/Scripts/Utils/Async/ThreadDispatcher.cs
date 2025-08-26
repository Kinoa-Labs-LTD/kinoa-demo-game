using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Utils.Async
{
    public class ThreadDispatcher
    {
        private volatile bool queued;
        private List<Action> backlog = new List<Action>(8);
        private List<Action> actions = new List<Action>(8);

        public void Update()
        {
            if(queued)
            {
                lock(backlog) {
                    (actions, backlog) = (backlog, actions);
                    queued = false;
                }

                foreach (var action in actions)
                {
                    Debug.Log("p");
                    action();
                }

                actions.Clear();
            }
        }

        public void RunOnUnityScheduler(Action action)
        {
            if (SynchronizationContext.Current == SyncContextUtil.UnitySynchronizationContext)
            {
                action();
            }
            else
            {
                SyncContextUtil.UnitySynchronizationContext.Post(_ => action(), null);
            }
        }

        public void RunOnMainThread(Action action)
        {
            lock (backlog)
            {
                backlog.Add(action);
                queued = true;
            }
        }

        public void RunAsync(Action action)
        {
            ThreadPool.QueueUserWorkItem(_ => action());
        }

        public void RunAsync(Action<object> action, object state)
        {
            ThreadPool.QueueUserWorkItem(o => action(o), state);
        }
    }
}