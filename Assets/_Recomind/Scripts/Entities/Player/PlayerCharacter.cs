using _Recomind.Scripts.Configs;
using _Recomind.Scripts.Entities;
using _Recomind.Scripts.EventsData;
using _Recomind.Scripts.InitableSystems;
using _Recomind.Scripts.Util;
using UnityEngine;

namespace _Recomind.Scripts.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Animator))]
    public class PlayerCharacter: MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerCharacterStats stats;
        [SerializeField] private Rigidbody2D rb;     
        [SerializeField] private Animator animator;

        private EventBus _eventBus;
        
        private float _currentHp;
        private float _invulnerabilityTimer;
        private bool _isDead;

        public float CurrentHp => _currentHp;
        public float MaxHp => stats.HealthPoints;
        public bool IsInvulnerable => _invulnerabilityTimer > 0f;
        public bool IsDead => _isDead;

        private static readonly int IsHit = Animator.StringToHash("IsHit");
        private static readonly int Dead = Animator.StringToHash("Dead");

        private void Awake()
        {
            _eventBus = ServiceLocator.GetSystem<EventBus>();

            _currentHp = stats.HealthPoints;
        }

        private void Update()
        { 
            if (_invulnerabilityTimer > 0f)
            {
                _invulnerabilityTimer -= Time.deltaTime;
            }
        }

        public void TakeDamage(float amount, Vector2 hitPoint, DamageSource source)
        {
            if (_isDead || IsInvulnerable) return;

            _currentHp = Mathf.Max(0, _currentHp - amount);
            _invulnerabilityTimer = stats.InvulnerabilityTimeSecondsAfterHit;

            ApplyKnockback(hitPoint);

            animator.SetTrigger(IsHit);
            
            _eventBus.Publish(new PlayerDamagedEvent(amount, hitPoint, _currentHp, source));

            if (_currentHp <= 0) Die();
        }

        private void ApplyKnockback(Vector2 hitPoint)
        {
            Vector2 knockbackDir = (rb.position - hitPoint).normalized;
            
            if (knockbackDir.magnitude < 0.1f) 
            {
                knockbackDir = Vector2.up;
            }

            rb.linearVelocity = new Vector2(
                knockbackDir.x * stats.KnockbackForceX, 
                stats.KnockbackForceY
            );
        }

        private void Die()
        {
            _isDead = true;
            
            animator.SetTrigger(Dead);

            _eventBus.Publish(new PlayerDiedEvent(transform.position));
        }

        public void Heal(float amount)
        {
            if (_isDead) return;
            _currentHp = Mathf.Min(stats.HealthPoints, _currentHp + amount);
            //_eventBus.Publish(new PlayerHealedEvent(amount, _currentHp));
        }
    }
}