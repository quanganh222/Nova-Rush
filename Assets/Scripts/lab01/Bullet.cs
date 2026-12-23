using UnityEngine;

namespace Lab01
{
    // Dùng chung cho đạn hai phe. Inspector của từng Prefab xác định tốc độ, kích thước và phe bắn.
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float _speed = 26f;
        [SerializeField] private float _radius = 0.16f;
        [SerializeField] private bool _isEnemy;

        [SerializeField] private float _halfLength = 0.45f;

        private void Update()
        {
            GameManager game = GameManager.Instance;
            // Sau Game Over, dừng cả di chuyển lẫn kiểm tra trúng đạn.
            if (game.IsGameOver) return;

            // Trục +Z cục bộ là hướng đã nhận lúc sinh đạn. Tính vị trí dự kiến trước khi di chuyển.
            Vector3 direction = transform.forward;
            Vector3 next = transform.position + direction * (_speed * Time.deltaTime);
            // Quét từ đuôi cũ tới đầu mới, kể cả lúc vừa rời nòng.
            // Bán kính đã bao phủ hai đầu tròn nên chỉ cộng phần chiều dài còn thiếu. Đạn địch hình cầu.
            float extension = _isEnemy ? 0f : Mathf.Max(0f, _halfLength - _radius);
            Vector3 start = transform.position - direction * extension;
            Vector3 end = next + direction * extension;
            // Đưa đoạn bay về mặt XZ vì nòng súng nằm cao hơn tâm của các mục tiêu.
            start.y = end.y = 0f;
            // Nếu đã trúng, hủy viên đạn và thoát ngay để không tiếp tục xử lý nó trong khung hình này.
            if (CheckHit(start, end, game.Player))
            {
                Destroy(gameObject);
                return;
            }

            transform.position = next;
            Vector3 bounds = game.Bounds;
            // Trị tuyệt đối giúp kiểm tra hai mép đối diện bằng một phép so sánh trên mỗi trục.
            if (Mathf.Abs(next.x) > bounds.x || Mathf.Abs(next.z) > bounds.z)
                Destroy(gameObject);
        }

        private bool CheckHit(Vector3 start, Vector3 end, PlayerShip player)
        {
            // Đạn địch chỉ xét tàu người chơi. Dấu gạch dưới bỏ qua khoảng cách đến điểm chạm.
            if (_isEnemy)
            {
                if (!Intersects(start, end, player.transform.position, player.Radius, out _))
                    return false;
                player.TakeHit();
                return true;
            }

            // Chọn mục tiêu chạm trước theo đường bay, bất kể thứ tự trong danh sách.
            Hazard first = null;
            // Bắt đầu bằng vô cực để lần chạm đầu tiên luôn được chọn làm mốc so sánh.
            float nearest = float.PositiveInfinity;
            foreach (Hazard target in Hazard.ACTIVE)
            {
                if (Intersects(start, end, target.transform.position, target.Radius, out float entry)
                    && entry < nearest)
                {
                    first = target;
                    nearest = entry;
                }
            }

            if (first == null) return false;
            // Chỉ gây sát thương sau khi duyệt xong vì mục tiêu bị phá hủy sẽ rời danh sách ACTIVE.
            first.TakeHit();
            return true;
        }

        // Trả về true khi trúng. Tham số out entry cho biết phải đi bao xa từ start để bắt đầu chạm.
        private bool Intersects(Vector3 start, Vector3 end, Vector3 center, float radius, out float entry)
        {
            Vector3 direction = (end - start).normalized;
            // Chiếu tâm mục tiêu lên hướng bay rồi giới hạn điểm gần nhất trong đoạn đang xét.
            float along = Vector3.Dot(center - start, direction);
            float length = Vector3.Distance(start, end);
            Vector3 closest = start + direction * Mathf.Clamp(along, 0f, length);
            // Hai vùng tròn chạm nhau khi khoảng cách giữa hai tâm không vượt quá tổng bán kính.
            float reach = radius + _radius;
            entry = 0f;
            if (Vector3.Distance(closest, center) > reach) return false;

            // Dùng định lý Pythagore để tính khoảng cách từ đầu đoạn đến điểm chạm đầu tiên.
            // Nếu đạn đã nằm trong vùng va chạm khi bắt đầu, khoảng cách này bằng 0.
            float offset = Vector3.Distance(start + direction * along, center);
            entry = Mathf.Max(0f, along - Mathf.Sqrt(Mathf.Max(0f, reach * reach - offset * offset)));
            return true;
        }
    }
}