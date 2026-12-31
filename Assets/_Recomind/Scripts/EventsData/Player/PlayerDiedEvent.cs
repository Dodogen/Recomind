using UnityEngine;

namespace _Recomind.Scripts.EventsData
{
    public readonly struct PlayerDiedEvent
    {
        public readonly Vector2 DeathPosition;

        public PlayerDiedEvent(Vector2 pos) => DeathPosition = pos;
    }
}