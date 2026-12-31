using UnityEngine;

namespace _Recomind.Scripts.Configs
{
    [CreateAssetMenu(fileName = "PlayerCharacterConfig", menuName = "Configs/PlayerCharacter Config")]
    public class PlayerCharacterStats: ScriptableObject
    {
        [Header("Health & Damage")]
        public int HealthPoints;
        public float InvulnerabilityTimeSecondsAfterHit;

        [Header("Knockback")]
        public float KnockbackForceX;
        public float KnockbackForceY;

        [Header("Movement")]
        public int MoveSpeed;
        public float Acceleration;
        public float Deceleration;
        public float AirDragCoef;

        [Header("Jump")] 
        public float JumpForce;
        public float GravityScale;
        public float FallGravityMultiplier;
        public float CoyoteTime;
        public float JumpBufferTime;

        [Header("Dash")]
        public int DashMaxSpeed;
        public float DashDurationSeconds;
        public float DashCooldownSeconds;
        public bool DashIgnoresGravity;
        public bool DashGrantsInvulnerability;

        [Header("Ground check")]
        public LayerMask GroundLayer;
        public Vector2 GroundCheckSize;

        [Header("Attack")]
        public float AttackRange;
    }
}