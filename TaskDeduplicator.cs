using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ComputerCraft_WS {
    public class TaskDeduplicator {
        private Dictionary<string, CancellationTokenSource> _inFlightRequests = new Dictionary<string, CancellationTokenSource>();

        public int DefaultDelayMs { get; set; } = 3000;

        public bool QueueTask(string key, Action<Task> action) {
            return this.QueueTask(key, action, TaskScheduler.Default, this.DefaultDelayMs);
        }

        public bool QueueTask(string key, Action<Task> action, int delayMs) {
            return this.QueueTask(key, action, TaskScheduler.Default, delayMs);
        }

        public bool QueueTask(string key, Action<Task> action, TaskScheduler taskScheduler) {
            return this.QueueTask(key, action, taskScheduler, this.DefaultDelayMs);
        }

        public bool QueueTask(string key, Action<Task> action, TaskScheduler taskScheduler, int delayMs) {
            lock (this._inFlightRequests) {
                // Remove existing
                var wasInFlight = this.CancelTask(key);

                // Restart
                var cts = new CancellationTokenSource();
                this._inFlightRequests.Add(key, cts);
                Task.Delay(delayMs, cts.Token)
                    .ContinueWith(action, cts.Token, TaskContinuationOptions.OnlyOnRanToCompletion, taskScheduler);

                return wasInFlight;
            }
        }

        public bool CancelTask(string key) {
            lock (this._inFlightRequests) {
                if (this._inFlightRequests.TryGetValue(key, out var existingCts)) {
                    existingCts.Cancel();
                    this._inFlightRequests.Remove(key);
                    return true;
                }
                return false;
            }
        }

        public bool HasPendingTask(string key) {
            lock (this._inFlightRequests) {
                return this._inFlightRequests.ContainsKey(key);
            }
        }
    }
}
