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
                // Если уже атакуем — ставим в очередь (инвент-бас)
                _attackQueued = true;
            }
            else if (_state == AttackState.None)
            {
                StartAttack();
            }
            // В состоянии Cooldown ждём, пока Update() обработает queued
        }

        private void StartAttack()
        {
            _currentComboStep++;
            if (_currentComboStep > 3)
            {
                _currentComboStep = 1; // Сброс после 3-го удара
            }

            _state = AttackState.Attacking;
            _attackTimer = attackDuration;
            _hitboxTimer = hitboxActiveTime;

            // Запускаем анимацию
            animator.SetTrigger($"Attack{_currentComboStep}");

            // Публикуем событие начала атаки
            float damage = damagePerStep[_currentComboStep - 1];
            _eventBus.Publish(new UserInputEvents.AttackStartedEvent(
                _currentComboStep, 
                transform.position, 
                damage
            ));

            // Запускаем корутину для управления хитбоксом
            if (_attackCoroutine != null) StopCoroutine(_attackCoroutine);
            _attackCoroutine = StartCoroutine(AttackRoutine());
        }

private IEnumerator AttackRoutine()
    {
        // Ждём момент активации хитбокса (например, 0.1 сек после начала)
        yield return new WaitForSeconds(0.1f);
        
        // Активируем хитбокс
        EnableHitbox();

        // Ждём окончания активности хитбокса
        yield return new WaitForSeconds(hitboxActiveTime);
        
        // Деактивируем хитбокс
        DisableHitbox();

        // Ждём окончания всей анимации
        yield return new WaitForSeconds(attackDuration - 0.1f - hitboxActiveTime);

        // Завершаем атаку
        _state = AttackState.Cooldown;
        _eventBus.Publish(new UserInputEvents.AttackEndedEvent(_currentComboStep));

        // Короткая пауза перед следующим ударом
        yield return new WaitForSeconds(0.1f);

        // Готов к следующему удару
        _state = AttackState.None;
        _comboTimer = comboWindowTime; // Запускаем окно комбо
    }

    private void EnableHitbox()
    {
        // Проверяем попадание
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

        // Визуальный эффект (опционально)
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