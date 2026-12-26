using Microsoft.Extensions.Caching.Memory;

namespace ChineseArtwork.Services
{
    /// <summary>限制一段時間內的次數，避免有人不停猜密碼、猜驗證碼或大量寄信</summary>
    public class AttemptLimiter(IMemoryCache cache)
    {
        private class Attempts
        {
            public int Count;
        }

        /// <summary>算一次並回傳是否還在次數內；先算再做事，同時送出很多次也擋得住</summary>
        public bool TryTake(string key, int max, TimeSpan window)
        {
            var attempts = cache.GetOrCreate("limit:" + key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = window;
                return new Attempts();
            })!;
            return Interlocked.Increment(ref attempts.Count) <= max;
        }

        public void Reset(string key) => cache.Remove("limit:" + key);
    }
}
