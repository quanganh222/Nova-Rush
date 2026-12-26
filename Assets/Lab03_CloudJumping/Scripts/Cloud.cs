using UnityEngine;

namespace Lab03
{
    public class Cloud : MonoBehaviour
    {
        [SerializeField] private bool _isSlippery, _canFall = true;
        [SerializeField] private float _fallDelay = 1.5f, _fallSpeed = 2.5f;
        private bool _isActivated, _isFalling;
        private Rigidbody _body;
        public bool IsSlippery => _isSlippery;
        public bool IsFalling => _isFalling;

        private void Awake() => _body = GetComponent<Rigidbody>();

        // Chỉ kích hoạt khi chân người chơi chạm mặt trên, mỗi mây đúng một lần.
        public void Activate()
        {
            if (!_canFall || _isActivated) return;
            _isActivated = true;
            Invoke(nameof(StartFalling), _fallDelay);
        }

        private void StartFalling() => _isFalling = true;

        private void FixedUpdate()
        {
            if (!_isFalling) return;
            _body.MovePosition(_body.position + Vector3.down * (_fallSpeed * Time.fixedDeltaTime));
            if (_body.position.y < -18f) Destroy(gameObject);
        }
    }
}
