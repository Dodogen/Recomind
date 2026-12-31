using UnityEngine;

namespace _Recomind.Scripts.EventsData
{
    public class UserInputEvents
    {
        public struct JumpRequestEvent { }        
        
        public struct MoveInputEvent
        {
            public Vector2 Value;

            public MoveInputEvent(Vector2 value)
            {
                Value = value;
            }
        }

        public struct DashRequestedEvent { }

        public struct PlayerJumpedEvent 
        { 
            public Vector2 Position; 
            public PlayerJumpedEvent(Vector2 pos) => Position = pos;
        }

        public struct PlayerDashEvent 
        { 
            public Vector2 Direction;
            public PlayerDashEvent(Vector2 dir) => Direction = dir;
        }

        public struct PlayerLandedEvent
        {
            public Vector2 Position;
            public float FallingVelocity;

            public PlayerLandedEvent(Vector2 pos, float fallingVelocity)
            {
                Position = pos;
                FallingVelocity = fallingVelocity;
            }
        }

        public readonly struct AttackRequestEvent { }
    
        public readonly struct AttackStartedEvent 
        { 
            public readonly int ComboStep;
            public readonly Vector2 Position;
            public readonly float Damage;
            public AttackStartedEvent(int step, Vector2 pos, float dmg) 
            { ComboStep = step; Position = pos; Damage = dmg; }
        }
    
        public readonly struct AttackEndedEvent 
        { 
            public readonly int ComboStep;
            public AttackEndedEvent(int step) => ComboStep = step;
        }
    
        public readonly struct HitboxActivatedEvent 
        { 
            public readonly Vector2 Position;
            public readonly float Radius;
            public HitboxActivatedEvent(Vector2 pos, float radius) 
            { Position = pos; Radius = radius; }
        }
    }
}