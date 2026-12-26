using UnityEngine;
using DG.Tweening;

namespace Lab03
{
    public class FlyingMonster : MonoBehaviour, IDamageable
    {
        [SerializeField] private float _speed = 2.3f, _patrolDistance = 4;
        [SerializeField] private int _damage = 1;
        [SerializeField] private AudioClip _deathClip;
        private Vector3 _origin;
        private Rigidbody _body;
        private bool _isDead;

        private void Awake()
        {
            _origin = transform.position;
            _body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if (_isDead) return;
            float offset = Mathf.PingPong(Time.time * _speed, 2 * _patrolDistance) - _patrolDistance;
            _body.MovePosition(_origin + Vector3.right * offset);
        }

        // Chỉ trừ máu khi bắt đầu tiếp xúc. Tách ra rồi chạm lại mới tính lần tiếp theo.
        private void OnTriggerEnter(Collider other)
        {
            if (_isDead || !other.TryGetComponent(out PlayerStats player)) return;
            // Ưu tiên gậy nếu quái vừa lao vào từ trước mặt trong lúc đánh.
            if (other.TryGetComponent(out PlayerCombat combat) && combat.TryStrike(this)) return;
            player.TakeHit(_damage);
        }

        public void TakeHit(int damage)
        {
            if (_isDead || damage <= 0) return;
            _isDead = true;
            GetComponent<Collider>().enabled = false;
            GameManager.Instance.PlaySound(_deathClip);
            transform.DOScale(0, 0.2f).SetEase(Ease.InBack).SetLink(gameObject).OnComplete(() => Destroy(gameObject));
        }
    }
}
