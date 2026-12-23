using System.Collections.Generic;
using UnityEngine;

namespace Lab01
{
    // Dùng chung cho thiên thạch và tàu địch. Mỗi Prefab có tốc độ, máu và điểm thưởng riêng.
    public class Hazard : MonoBehaviour
    {
        [SerializeField] private float _speed = 4f;
        [SerializeField] private float _radius = 1f;
        [SerializeField] private int _health = 1;
        [SerializeField] private int _points = 10;
        [SerializeField] private float _spinSpeed = 60f;
        [SerializeField] private AudioClip _sound;
        // Danh sách dùng chung giúp đạn tìm các mục tiêu còn hoạt động mà không phải quét cả scene.
        public static readonly List<Hazard> ACTIVE = new List<Hazard>();
        public float Radius => _radius;

        // Khi Prefab được kích hoạt, thêm chính đối tượng này vào danh sách mục tiêu.
        private void OnEnable()
        {
            ACTIVE.Add(this);
        }

        // Khi đối tượng bị tắt hoặc hủy, loại nó khỏi danh sách để đạn không đánh trúng lần nữa.
        private void OnDisable()
        {
            ACTIVE.Remove(this);
        }

        private void Update()
        {
            GameManager game = GameManager.Instance;
            if (game.IsGameOver || _health <= 0) return;
            // Di chuyển theo trục -Z của thế giới để thiên thạch luôn bay xuống dù đang tự xoay.
            transform.Translate(Vector3.back * (_speed * Time.deltaTime), Space.World);
            transform.Rotate(0f, _spinSpeed * Time.deltaTime, 0f);
            PlayerShip player = game.Player;
            // So sánh khoảng cách hai tâm với tổng bán kính để phát hiện hai vật vừa chạm nhau.
            if (Vector3.Distance(transform.position, player.transform.position) <= _radius + player.Radius)
            {
                // Đây là va chạm trực tiếp nên bỏ qua miễn đạn. Vật cản biến mất và người chơi không được điểm.
                player.TakeHit(isCollision: true);
                Remove(0);
            }
            // Chờ cả bán kính vượt qua mép dưới rồi hủy mà không phát hiệu ứng nổ.
            else if (transform.position.z < -game.Bounds.z - _radius)
                Destroy(gameObject);
        }

        // Mỗi viên đạn làm mất một máu. Chỉ phát thưởng khi viên cuối cùng phá hủy mục tiêu.
        public void TakeHit()
        {
            _health--;
            if (_health == 0) Remove(_points);
        }

        private void Remove(int points)
        {
            _health = 0;
            // Tắt ngay để OnDisable loại mục tiêu khỏi ACTIVE trước khi Unity hoàn tất Destroy.
            gameObject.SetActive(false);
            GameManager.Instance.Explode(transform.position, _sound, points);
            Destroy(gameObject);
        }
    }
}
