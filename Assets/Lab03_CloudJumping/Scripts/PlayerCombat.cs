using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace Lab03
{
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private float _range = 1.05f, _cooldown = 0.36f;
        [SerializeField] private AudioClip _swingClip;
        private const float SWING_TIME = 0.12f;
        private Transform _stick, _hitPoint;
        private PlayerMover _mover;
        private Rigidbody _body;
        private float _nextSwing;
        private bool _isAttacking, _isSwingHeld;

        private void Awake()
        {
            _stick = transform.Find("Visual/Stick");
            _hitPoint = transform.Find("Visual/HitPoint");
            _mover = GetComponent<PlayerMover>();
            _body = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            bool canSwing = mouse.leftButton.isPressed && !_isSwingHeld;
            _isSwingHeld = mouse.leftButton.isPressed;
            if (GameManager.Instance.IsStopped || !canSwing || _isAttacking || Time.time < _nextSwing) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            _nextSwing = Time.time + _cooldown;
            _isAttacking = true;
            GameManager.Instance.PlaySound(_swingClip);
            // Gậy giữ nguyên kích thước, vung ra rồi thu về như ban đầu.
            _stick.DOLocalRotate(new Vector3(100, 0, 0), SWING_TIME)
                .SetLoops(2, LoopType.Yoyo).SetLink(gameObject).OnComplete(FinishSwing);
        }

        private void FinishSwing()
        {
            CheckHits();
            _isAttacking = false;
        }

        // Kiểm tra cả khi vừa đổi hướng và khi vật lý cập nhật giữa hai khung hình.
        private void LateUpdate() => CheckHits();
        private void FixedUpdate() => CheckHits();

        private void CheckHits()
        {
            if (!_isAttacking || GameManager.Instance.IsStopped) return;
            // Tính tâm theo Rigidbody để tránh lệch với hình ảnh nội suy lúc chạy, nhảy.
            Vector3 center = _body.position + _hitPoint.localPosition.y * Vector3.up
                + _hitPoint.localPosition.z * _mover.Facing * Vector3.right;
            foreach (Collider target in Physics.OverlapSphere(center, _range, ~0, QueryTriggerInteraction.Collide))
            {
                if (target.TryGetComponent(out FlyingMonster monster)) TryStrike(monster);
            }

            // Bắt cả quái ở sát đầu gậy phía trên vùng đánh ngang.
            Vector3 tip = _stick.TransformPoint(Vector3.up * 1.1f);
            tip.z = transform.position.z;
            foreach (Collider target in Physics.OverlapSphere(tip, 0.16f, ~0, QueryTriggerInteraction.Collide))
            {
                if (target.TryGetComponent(out FlyingMonster monster)) TryStrike(monster);
            }
        }

        public bool TryStrike(FlyingMonster monster)
        {
            if (!_isAttacking || GameManager.Instance.IsStopped) return false;
            if ((monster.GetComponent<Rigidbody>().position.x - _body.position.x) * _mover.Facing < 0) return false;
            monster.TakeHit(1);
            return true;
        }
    }
}
