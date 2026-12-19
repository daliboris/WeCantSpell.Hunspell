using System;
using System.Diagnostics;
using System.Threading;

namespace WeCantSpell.Hunspell;

[DebuggerDisplay("HasBeenCanceled = {HasBeenCanceled}")]
internal struct OperationTimedLimiter
{
    public OperationTimedLimiter(TimeSpan timeLimit, CancellationToken cancellationToken)
    {
        _timer = new ExpirationTimer(timeLimit);
        _cancellationToken = cancellationToken;
        _sparingQueryCount = 0;
        _hasTriggeredCancellation = false;
    }

    /// <summary>
    /// The number of calls to <see cref="QueryForCancellationSparingly"/> per one query made against the clock.
    /// </summary>
    private const uint SparingQueryPeriod = 16;

    private readonly ExpirationTimer _timer;
    private readonly CancellationToken _cancellationToken;
    private uint _sparingQueryCount;
    private bool _hasTriggeredCancellation;

    public readonly bool HasBeenCanceled => _hasTriggeredCancellation || _cancellationToken.IsCancellationRequested;

    public bool QueryForCancellation()
    {
        if (!_hasTriggeredCancellation)
        {
            if (_cancellationToken.IsCancellationRequested || _timer.QueryForExpiration())
            {
                _hasTriggeredCancellation = true;
            }
        }

        return _hasTriggeredCancellation;
    }

    /// <summary>
    /// Queries for cancellation in a tight loop of cheap operations, where a query against the clock each time would be too slow.
    /// </summary>
    public bool QueryForCancellationSparingly() =>
        unchecked(++_sparingQueryCount) % SparingQueryPeriod == 0
            ? QueryForCancellation()
            : HasBeenCanceled;
}

struct OperationTimedCountLimiter
{
    /// <summary>
    /// This is the number of operations that are added to a limiter if it runs out of operations before the time limit has expired.
    /// </summary>
    /// <remarks>
    /// The prupose of this mechanism seems to be a reduction in the number of slow queries made against the clock.
    /// </remarks>
    private const int MaxPlusTimer = 100;

    public OperationTimedCountLimiter(TimeSpan timeLimit, int countLimit, CancellationToken cancellationToken)
    {
        _timer = new ExpirationTimer(timeLimit);
        _cancellationToken = cancellationToken;
        _counter = countLimit;
        _hasTriggeredCancellation = false;
    }

    private readonly ExpirationTimer _timer;
    private readonly CancellationToken _cancellationToken;
    private int _counter;
    private bool _hasTriggeredCancellation;

    public readonly bool HasBeenCanceled => _hasTriggeredCancellation || _cancellationToken.IsCancellationRequested;

    public bool QueryForCancellation()
    {
        if (!_hasTriggeredCancellation)
        {
            if (_cancellationToken.IsCancellationRequested)
            {
                _hasTriggeredCancellation = true;
            }
            else if (_counter > 1)
            {
                _counter--;
            }
            else if (_timer.QueryForExpiration())
            {
                _counter = 0;
                _hasTriggeredCancellation = true;
            }
            else
            {
                _counter = MaxPlusTimer;
            }
        }

        return _hasTriggeredCancellation;
    }
}

readonly struct ExpirationTimer
{
    private static readonly DateTime DisabledSentinelValue = DateTime.MinValue;

    internal ExpirationTimer(TimeSpan timeLimit)
    {
        if (timeLimit < TimeSpan.Zero)
        {
            _expiresAt = DisabledSentinelValue;
        }
        else
        {
            _expiresAt = DateTime.UtcNow + timeLimit;
            if (DateTime.MinValue >= _expiresAt || DateTime.MaxValue <= _expiresAt)
            {
                _expiresAt = DisabledSentinelValue;
            }
        }
    }

    private readonly DateTime _expiresAt;

    public readonly bool QueryForExpiration() => _expiresAt != DisabledSentinelValue && DateTime.UtcNow >= _expiresAt;
}
