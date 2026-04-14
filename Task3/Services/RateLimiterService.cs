using System;
using System.Collections.Generic;
using System.Collections.Concurrent;

public class RateLimiterService
{
    private readonly int _limit;
    private readonly ConcurrentDictionary<string, List<DateTime>> _requests = new();

    public RateLimiterService(int limit)
    {
        _limit = limit;
    }

    public bool IsAllowed(string ip)
    {
        var now = DateTime.UtcNow;

        var timestamps = _requests.GetOrAdd(ip, new List<DateTime>());

        lock (timestamps)
        {
            timestamps.RemoveAll(t => (now - t).TotalSeconds > 60);

            if (timestamps.Count >= _limit)
                return false;

            timestamps.Add(now);
        }

        return true;
    }
}
