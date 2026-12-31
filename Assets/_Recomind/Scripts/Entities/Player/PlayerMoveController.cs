using _Recomind.Scripts.Configs;
using _Recomind.Scripts.EventsData;
using _Recomind.Scripts.InitableSystems;
using _Recomind.Scripts.Util;
using UnityEngine;

namespace _Recomind.Scripts.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMoveController: MonoBehaviour
    {
        [SerializeField] private PlayerCharacterStats stats;
        [SerializeField] private PlayerCharacter _playerCharacter;
        [SerializeField] private Transform groundChecker;

        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private Animator animator;


        private EventBus _eventBus;

        private Vector2 _moveInput;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private float _dashCooldownTimer; // more than zero equals counting down to return ability to dash 
        private float _dashTimer;
        private float _lastLinearYVelocity;
        private bool _isGrounded;
        private bool _wasGrounded;
        private bool _isDashing;
        private Vector2 _lastDirection = Vector2.right;

        private static readonly int Speed = Animator.StringToHash("Speed");
        private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
        private static readonly int IsDashing = Animator.StringToHash("IsDashing");
        private static readonly int VelocityY = Animator.StringToHash("VelocityY");

        private void Awake()
        {
            rb.gravityScale = stats.GravityScale;

            _playerCharacter ??= GetComponent<PlayerCharacter>();
        }

        private void OnEnable()
        {
            _eventBus = ServiceLocator.GetSystem<EventBus>();

            _eventBus.Subscribe<UserInputEvents.JumpRequestEvent>(JumpRequested);
            _eventBus.Subscribe<UserInputEvents.DashRequestedEvent>(DashRequested);
        }
        private void OnDisable()
        {
            _eventBus.Unsubscribe<UserInputEvents.JumpRequestEvent>(JumpRequested);
            _eventBus.Unsubscribe<UserInputEvents.DashRequestedEvent>(DashRequested);
        }

        private void Update()
        {
            if(_playerCharacter.IsDead) return;

            UpdateTimers();
            CheckGround();
            HandleJump();

            _lastLinearYVelocity = rb.linearVelocityY;
        }

        private void FixedUpdate()
        {
            if (_playerCharacter.IsDead) return;

            if (_isDashing)
            {
                HandleDash();
            }
            else
            {
                HandleMovement();
                ApplyGravity();
            }
            FlipSprite();
            SetAnimatorStates();
        }

        private void UpdateTimers()
        {
            _coyoteTimer = _isGrounded ? stats.CoyoteTime : _coyoteTimer - Time.deltaTime;
            _jumpBufferTimer -= Time.deltaTime;
            _dashCooldownTimer -= Time.deltaTime;
        }

        private void CheckGround()
        {
            _wasGrounded = _isGrounded;

            _isGrounded = Physics2D.OverlapBox(
                groundChecker.position,
                stats.GroundCheckSize, 
                0f,
                stats.GroundLayer);

            if (_isGrounded && !_wasGrounded && _lastLinearYVelocity < 0f)
            {
                _eventBus.Publish(new UserInputEvents.PlayerLandedEvent(
                    rb.position,
                    _lastLinearYVelocity
                ));
            }
        }

        private void HandleMovement()
        {
            if (_playerCharacter.IsInvulnerable && rb.linearVelocityY > 0) return; // skip input handle after hit

            float targetSpeed = _moveInput.x * stats.MoveSpeed;
            float accel = _isGrounded ? stats.Acceleration : stats.Acceleration * stats.AirDragCoef;
            float decel = _isGrounded ? stats.Deceleration : stats.Deceleration * stats.AirDragCoef;

            float rate = Mathf.Abs(targetSpeed) > Mathf.Abs(rb.linearVelocityX) ? accel : decel;
            float newSpeed = Mathf.MoveTowards(rb.linearVelocityX, targetSpeed, rate * Time.fixedDeltaTime);

            rb.linearVelocity = new Vector2(newSpeed, rb.linearVelocityY);

            if (_moveInput.x != 0) _lastDirection = new Vector2(Mathf.Sign(_moveInput.x), 0);
        }

        private void ApplyGravity()
        {
            if (rb.linearVelocityY < 0)
            {
                rb.gravityScale = stats.GravityScale * stats.FallGravityMultiplier;
            }
            else
            {
                rb.gravityScale = stats.GravityScale;
            }
        }

        private void FlipSprite()
        {
            if (_moveInput.x == 0) return;

            float curScaleX = Mathf.Sign(_lastDirection.x);

            if (!Mathf.Approximately(Mathf.Sign(transform.localScale.x), curScaleX))
                transform.localScale = new Vector3(curScaleX, transform.localScale.y, transform.localScale.z);
        }

        private void HandleJump()
        {
            if (_jumpBufferTimer > 0 && _coyoteTimer > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityX, stats.JumpForce);
                _jumpBufferTimer = 0;
                _coyoteTimer = 0;
                _eventBus.Publish(new UserInputEvents.PlayerJumpedEvent(transform.position));
            }
        }

        private void TryDash()
        {
            if (_isDashing || _dashCooldownTimer > 0 || _playerCharacter.IsInvulnerable) return;

            _isDashing = true;
            _dashTimer = stats.DashCooldownSeconds; //time player will be dashing
            _dashCooldownTimer = stats.DashCooldownSeconds; //time until next dash

            if (stats.DashIgnoresGravity) rb.gravityScale = 0;
            rb.linearVelocity = _lastDirection * stats.DashMaxSpeed;

            _eventBus.Publish(new UserInputEvents.PlayerDashEvent(_lastDirection));
        }

        private void HandleDash()
        {
            _dashTimer -= Time.fixedDeltaTime;
            if (_dashTimer <= 0f)
            {
                _isDashing = false;
                rb.gravityScale = stats.GravityScale;
                rb.linearVelocity = new Vector2(rb.linearVelocityX * 0.3f, rb.linearVelocityY);
            }
        }

        private void SetAnimatorStates()
        {
            animator.SetFloat(Speed, Mathf.Abs(rb.linearVelocity.x));
            animator.SetBool(IsGrounded, _isGrounded);
            animator.SetBool(IsDashing, _isDashing);
            animator.SetFloat(VelocityY, rb.linearVelocity.y);
        }

        private void JumpRequested(UserInputEvents.JumpRequestEvent e) =>
            _jumpBufferTimer = stats.JumpBufferTime;

        private void DashRequested(UserInputEvents.DashRequestedEvent e) => TryDash();

        public void SetMoveInput(UserInputEvents.MoveInputEvent e) => _moveInput = e.Value;
    }
}