using ChineseArtwork.Services;
using Microsoft.Extensions.Caching.Memory;

namespace ChineseArtwork.Tests.Services;

public class AttemptLimiterTests
{
    private readonly AttemptLimiter _limiter = new(new MemoryCache(new MemoryCacheOptions()));

    [Fact(DisplayName = "超過次數後拒絕，不同的對象分開計算")]
    public void TryTake_OverLimit_ReturnsFalse()
    {
        Assert.True(_limiter.TryTake("a", 2, TimeSpan.FromMinutes(1)));
        Assert.True(_limiter.TryTake("a", 2, TimeSpan.FromMinutes(1)));
        Assert.False(_limiter.TryTake("a", 2, TimeSpan.FromMinutes(1)));
        Assert.True(_limiter.TryTake("b", 2, TimeSpan.FromMinutes(1)));
    }

    [Fact(DisplayName = "重設後重新計算")]
    public void Reset_ClearsCount()
    {
        _limiter.TryTake("a", 1, TimeSpan.FromMinutes(1));

        _limiter.Reset("a");

        Assert.True(_limiter.TryTake("a", 1, TimeSpan.FromMinutes(1)));
    }

    [Fact(DisplayName = "時間到了重新計算")]
    public async Task TryTake_AfterWindow_StartsAgain()
    {
        _limiter.TryTake("a", 1, TimeSpan.FromMilliseconds(50));

        await Task.Delay(200);

        Assert.True(_limiter.TryTake("a", 1, TimeSpan.FromMilliseconds(50)));
    }
}
