using _Recomind.Scripts.Entities;
using UnityEngine;

namespace _Recomind.Scripts.EventsData
{
    public readonly struct PlayerDamagedEvent
    {
        public readonly float Amount;
        public readonly Vector2 HitPoint;
        public readonly float RemainingHp;
        public readonly DamageSource Source;

        public PlayerDamagedEvent(float amount, Vector2 hitPoint, float remainingHp, DamageSource source)
        {
            Amount = amount;
            HitPoint = hitPoint;
            RemainingHp = remainingHp;
            Source = source;
        }
    }
}