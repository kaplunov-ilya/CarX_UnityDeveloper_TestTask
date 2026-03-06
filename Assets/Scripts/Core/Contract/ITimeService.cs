using System;

namespace Core.Contract
{
    public interface ITimeService
    {
        float DeltaTime { get; }
        Action<ECombatPhase> Tick { get; set; }
    }
}