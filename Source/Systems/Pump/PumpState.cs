using System;

namespace Rehydrated.Systems.Pump;

public class PumpState
{
    private float Current { get; set; }
    public float Max { get; }

    public float Progress => Math.Clamp(Current / Max, 0f, 1f);
    public bool Pumped => Current >= Max;

    public PumpState(float max)
    {
        if (max <= 0f)
        {
            throw new ArgumentException("max must be greater than 0", nameof(max));
        }

        Max = max;
    }

    public void Step(float delta)
    {
        Current = Math.Clamp(Current + delta, 0f, Max);
    }

    /// <summary>
    /// Tries to subtract the passed <see cref="amount"/> from <see cref="Current"/>. No-op if not enough to consume
    /// </summary>
    /// <param name="amount">positive value to subtract</param>
    /// <returns><c>true</c> if successfully subtracted the amount</returns>
    /// <exception cref="ArgumentException">if negative value is passed to <see cref="amount"/></exception>
    public bool TryConsume(float amount)
    {
        if (amount <= 0f)
        {
            throw new ArgumentException("amount must be greater than 0", nameof(amount));
        }

        if (Current < amount)
            return false;

        Current -= amount;
        return true;
    }

    public void Reset()
    {
        Current = 0f;
    }
}
