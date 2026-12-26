using System;
using System.Threading;
using System.Threading.Tasks;

namespace Werewolf.Helpers
{
    /// <summary>
    /// Multithreaded (async proof) locking mechanism.
    /// Alows you to lock an object 'using lock.LockAsync()'.
    /// The lock gets automatically removed at the end of the using statement,
    /// or can be released early by calling the Release method.
    /// </summary>
    public sealed class AsyncLock
    {
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public async ValueTask<LockHandle> LockAsync(
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            return new LockHandle(_semaphore);
        }

        public sealed class LockHandle : IDisposable, IAsyncDisposable
        {
            private readonly SemaphoreSlim _semaphore;
            private int _released;

            internal LockHandle(SemaphoreSlim semaphore)
            {
                _semaphore = semaphore;
            }

            /// <summary>
            /// Releases the lock immediately.
            /// Safe to call multiple times.
            /// </summary>
            public void Release()
            {
                if (Interlocked.Exchange(ref _released, 1) == 0)
                {
                    _semaphore.Release();
                }
            }

            public void Dispose()
            {
                Release();
            }

            public ValueTask DisposeAsync()
            {
                Release();
                return ValueTask.CompletedTask;
            }
        }
    }
}
