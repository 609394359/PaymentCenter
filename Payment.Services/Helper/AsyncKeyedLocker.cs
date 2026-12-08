/*
* ==============================================================================
*
* FileName: AsyncKeyedLocker.cs
* Created: 2026/12/1 14:05:45
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Services.Helper
{
    /// <summary>
    /// 线程安全的异步分段本地锁（带引用计数防内存泄漏）
    /// </summary>
    public class AsyncKeyedLocker
    {
        private class RefCountedSemaphore
        {
            public SemaphoreSlim Semaphore { get; } = new(1, 1);
            public int RefCount;
        }

        private static readonly ConcurrentDictionary<string, RefCountedSemaphore> _locks = new();

        public static async Task<IDisposable> LockAsync(string key, int millisecondsTimeout = 0)
        {
            var entry = _locks.GetOrAdd(key, _ => new RefCountedSemaphore());
            Interlocked.Increment(ref entry.RefCount);

            try
            {
                bool acquired = millisecondsTimeout > 0
                    ? await entry.Semaphore.WaitAsync(millisecondsTimeout)
                    : await WaitInfiniteAsync(entry.Semaphore);

                if (acquired)
                {
                    return new Releaser(key, entry);
                }

                // 超时未拿到锁，归还引用计数
                Cleanup(key, entry);
                return null;
            }
            catch
            {
                Cleanup(key, entry);
                throw;
            }
        }

        private static async Task<bool> WaitInfiniteAsync(SemaphoreSlim semaphore)
        {
            await semaphore.WaitAsync();
            return true;
        }

        private static void Cleanup(string key, RefCountedSemaphore entry)
        {
            if (Interlocked.Decrement(ref entry.RefCount) == 0)
            {
                // 仅当字典中的值仍然是当前 entry 实例时才移除
                _locks.TryRemove(new KeyValuePair<string, RefCountedSemaphore>(key, entry));
            }
        }

        public static int Count() => _locks.Count;

        private sealed class Releaser : IDisposable
        {
            private readonly string _key;
            private readonly RefCountedSemaphore _entry;
            private int _disposed;

            public Releaser(string key, RefCountedSemaphore entry)
            {
                _key = key;
                _entry = entry;
            }

            public void Dispose()
            {
                if (Interlocked.Exchange(ref _disposed, 1) == 1) return;
                try
                {
                    _entry.Semaphore.Release();
                }
                finally
                {
                    Cleanup(_key, _entry);
                }
            }
        }
    }
}
