using System.Collections;
using _Recomind.Scripts.Configs;
using _Recomind.Scripts.Entities;
using _Recomind.Scripts.EventsData;
using _Recomind.Scripts.InitableSystems;
using _Recomind.Scripts.Util;
using UnityEngine;

namespace _Recomind.Scripts.Player
{
    public class PlayerAttackController: MonoBehaviour
    {
        [SerializeField] private PlayerCharacterStats playerCharacterStats;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform attackPoint;

        [SerializeField] private LayerMask enemyLayer;
    
        [Header("Combo")]
        [SerializeField] private float comboWindowTime = 0.8f; // Окно для следующего удара
        [SerializeField] private float attackDuration = 0.4f; // Длительность анимации
        [SerializeField] private float hitboxActiveTime = 0.15f; // Когда хитбокс активен
    
        [Header("Damage")]
        [SerializeField] private float[] damagePerStep = { 10f, 12f, 20f };
    
        [SerializeField] private Collider2D hitboxCollider;

        private EventBus _eventBus;
        private AttackState _state = AttackState.None;
        private int _currentComboStep;
        private float _comboTimer;
        private float _attackTimer;
        private float _hitboxTimer;
        private bool _attackQueued;
        private Coroutine _attackCoroutine;

        private void OnEnable()
        {
            _eventBus = ServiceLocator.GetSystem<EventBus>();

            _eventBus.Subscribe<UserInputEvents.AttackRequestEvent>(OnAttackRequested);
        }


        private void OnDisable()
        {
            _eventBus.Unsubscribe<UserInputEvents.AttackRequestEvent>(OnAttackRequested);
        }

        private void Update()
        {
            if (_state == AttackState.None && _currentComboStep > 0)
            {
                _comboTimer -= Time.deltaTime;
                if (_comboTimer <= 0f)
                {
                    ResetCombo();
                }
            }

            if (_state == AttackState.None && _attackQueued)
            {
                _attackQueued = false;
                StartAttack();
            }
        }

        private void OnAttackRequested(UserInputEvents.AttackRequestEvent e)
        {
            if (_state == AttackState.Attacking)
            {
                _attackQueued = true;
            }
            else if (_state == AttackState.None)
            {
                StartAttack();
            }
        }

        private void StartAttack()
        {
            _currentComboStep++;
            if (_currentComboStep > damagePerStep.Length)
            {
                _currentComboStep = 1; //reset after end of steps
            }

            _state = AttackState.Attacking;
            _attackTimer = attackDuration;
            _hitboxTimer = hitboxActiveTime;

           
            animator.SetTrigger($"Attack_{_currentComboStep}");
            
            float damage = damagePerStep[_currentComboStep - 1];
            _eventBus.Publish(new UserInputEvents.AttackStartedEvent(
                _currentComboStep, 
                transform.position, 
                damage
            ));
            
            if (_attackCoroutine != null) StopCoroutine(_attackCoroutine);
            _attackCoroutine = StartCoroutine(AttackRoutine());
        }

private IEnumerator AttackRoutine()
    {
        yield return new WaitForSeconds(0.1f);
        
        EnableHitbox();

        yield return new WaitForSeconds(hitboxActiveTime);
        
        DisableHitbox();

        yield return new WaitForSeconds(attackDuration - 0.1f - hitboxActiveTime);

        _state = AttackState.Cooldown;
        _eventBus.Publish(new UserInputEvents.AttackEndedEvent(_currentComboStep));

        yield return new WaitForSeconds(0.1f);
        
        _state = AttackState.None;
        _comboTimer = comboWindowTime;
    }

    private void EnableHitbox()
    {
        Vector2 hitPos = attackPoint.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(hitPos, playerCharacterStats.AttackRange, enemyLayer);
        
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<IDamageable>(out var damageable))
            {
                float damage = damagePerStep[_currentComboStep - 1];
                damageable.TakeDamage(damage, DamageSource.Player);
            }
        }

        //event for vfx
        _eventBus.Publish(new UserInputEvents.HitboxActivatedEvent(hitPos, playerCharacterStats.AttackRange));
    }

    private void DisableHitbox()
    {
        hitboxCollider.enabled = false;
    }

    private void ResetCombo()
    {
        _currentComboStep = 0;
        _attackQueued = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, playerCharacterStats.AttackRange);
    }

        private enum AttackState { None, Attacking, Cooldown }
    }
}