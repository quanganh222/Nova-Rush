using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab03
{
    public class PlayerMover : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 5.4f, _jumpHeight = 2.3f;
        [SerializeField] private float _slideBrake = 1.4f;
        [SerializeField] private LayerMask _cloudMask = 1 << 9;
        [SerializeField] private PhysicsMaterial _groundMaterial, _airMaterial;
        [SerializeField] private AudioClip _jumpClip;
        private Rigidbody _body;
        private CapsuleCollider _capsule;
        private Transform _visual;
        private float _axis;
        [SerializeField, Min(0.03f)] private float _jumpBuffer = 0.13f;
        [SerializeField, Min(1)] private float _airAcceleration = 35f;
        private float _jumpUntil = -1f;
        private bool _isJumpHeld;
        public bool IsGrounded { get; private set; }
        public int Facing { get; private set; } = 1;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.interpolation = RigidbodyInterpolation.Interpolate;
            _capsule = GetComponent<CapsuleCollider>();
            _visual = transform.Find("Visual");
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;
            // Giữ Space qua lúc tiếp đất không tự động tạo lần nhảy tiếp theo.
            bool canJump = keyboard.spaceKey.isPressed && !_isJumpHeld;
            _isJumpHeld = keyboard.spaceKey.isPressed;
            if (GameManager.Instance.IsStopped) return;
            _axis = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1 : 0)
                  - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1 : 0);
            // Ghi nhớ lần bấm sát lúc đáp. Chỉ bước vật lý có mây đỡ mới được nhảy.
            if (canJump) _jumpUntil = Time.time + _jumpBuffer;
            if (_axis == 0) return;
            Facing = (int)_axis;
            _visual.localRotation = Quaternion.Euler(0, Facing * 90, 0);
        }

        private void FixedUpdate()
        {
            Vector3 velocity = _body.linearVelocity;
            Cloud cloud = null;
            // Quét ngay dưới chân và kiểm tra pháp tuyến để không nhảy từ cạnh mây.
            IsGrounded = velocity.y <= 0.1f && Physics.SphereCast(_body.position + Vector3.up * 0.4f,
                0.29f, Vector3.down, out RaycastHit hit, 0.19f, _cloudMask, QueryTriggerInteraction.Ignore)
                && hit.normal.y > 0.65f && hit.collider.TryGetComponent(out cloud);
            if (IsGrounded) cloud.Activate();
            bool isSliding = IsGrounded && cloud.IsSlippery && _axis == 0;
            // Không cắt ngang vận tốc khi thả phím hoặc đổi hướng giữa cú nhảy.
            float targetSpeed = _axis * _moveSpeed;
            if (!IsGrounded || isSliding)
            {
                float acceleration = isSliding ? _slideBrake : _airAcceleration;
                velocity.x = Mathf.MoveTowards(velocity.x, targetSpeed, acceleration * Time.fixedDeltaTime);
            }
            else velocity.x = targetSpeed;

            if (IsGrounded && Time.fixedTime <= _jumpUntil)
            {
                // Tính vận tốc ban đầu từ độ cao mong muốn và gia tốc trọng trường.
                velocity.y = Mathf.Sqrt(2 * _jumpHeight * Mathf.Abs(Physics.gravity.y));
                IsGrounded = false;
                _jumpUntil = -1f;
                GameManager.Instance.PlaySound(_jumpClip);
            }
            PhysicsMaterial material = IsGrounded ? _groundMaterial : _airMaterial;
            if (_capsule.sharedMaterial != material) _capsule.sharedMaterial = material;
            _body.linearVelocity = velocity;
        }

        public void Teleport(Vector3 destination)
        {
            _jumpUntil = -1f;
            IsGrounded = false;
            _body.linearVelocity = Vector3.zero;
            _body.position = destination;
        }
    }
}
