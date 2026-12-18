using UnityEngine;

namespace Lab01
{
    // Hazard quản lý di chuyển và máu của tàu địch. Script này chỉ phụ trách khai hỏa.
    public class EnemyShip : MonoBehaviour
    {
        [SerializeField] private Bullet _bullet;
        [SerializeField] private float _fireRate = 0.65f;
        [SerializeField] private AudioClip _laser;
        private Transform _muzzle;

        private void Start()
        {
            // Lấy điểm bắn ở đầu tàu địch, không bắn từ tâm mô hình.
            _muzzle = transform.Find("Muzzle");
            // Chờ 0,9 giây trước phát đầu. Sau đó cứ 1 / _fireRate giây gọi Fire một lần.
            InvokeRepeating(nameof(Fire), 0.9f, 1f / _fireRate);
        }

        private void Fire()
        {
            GameManager game = GameManager.Instance;
            // Bỏ qua phát bắn khi game kết thúc hoặc tâm tàu còn ở trên mép màn hình.
            if (game.IsGameOver || transform.position.z > game.Bounds.z) return;
            // Lấy vị trí đích trừ vị trí nòng để có hướng từ nòng tới người chơi trên mặt XZ.
            Vector3 direction = game.Player.transform.position - _muzzle.position;
            direction.y = 0f;
            // Hai điểm gần trùng nhau thì không đủ hướng để tính góc quay.
            if (direction.sqrMagnitude < 0.001f) return;
            // Xoay trục +Z của viên đạn về phía người chơi. Đạn giữ hướng này dù người chơi di chuyển.
            Instantiate(_bullet, _muzzle.position, Quaternion.LookRotation(direction));
            game.PlaySound(_laser);
        }
    }
}
