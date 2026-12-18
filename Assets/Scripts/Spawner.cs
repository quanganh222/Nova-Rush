using System.Collections;
using UnityEngine;

namespace Lab01
{
    // Sinh thiên thạch và tàu địch từ danh sách Prefab đã gán trong Inspector.
    public class Spawner : MonoBehaviour
    {
        [SerializeField] private Hazard[] _hazards;
        // Hai khoảng chờ tính bằng giây. Giá trị càng nhỏ thì vật cản xuất hiện càng thường xuyên.
        [SerializeField] private float _interval = 1.25f;
        [SerializeField] private float _minimumInterval = 0.45f;

        // Start trả về IEnumerator nên Unity chạy nó như một Coroutine có thể tạm dừng rồi tiếp tục.
        private IEnumerator Start()
        {
            GameManager game = GameManager.Instance;
            // Sau mỗi lần chờ, kiểm tra lại trạng thái ván chơi trước khi sinh mục tiêu tiếp theo.
            while (!game.IsGameOver)
            {
                Vector3 bounds = game.Bounds;
                // Random.Range với số nguyên không lấy cận trên nên chỉ số luôn nhỏ hơn độ dài mảng.
                Hazard prefab = _hazards[Random.Range(0, _hazards.Length)];
                // Chừa bán kính ở hai bên để mục tiêu không bị cắt ở mép trái hoặc phải.
                float limit = Mathf.Max(0f, bounds.x - prefab.Radius);
                // Chọn X ngẫu nhiên và đặt tâm ngay phía trên màn hình để mục tiêu bay dần vào vùng nhìn.
                Vector3 point = new Vector3(Random.Range(-limit, limit), 0f, bounds.z + prefab.Radius);
                // Tạo một bản sao giữ nguyên hướng ban đầu của Prefab.
                Instantiate(prefab, point, prefab.transform.rotation);
                // Mỗi 10 giây chơi giảm khoảng chờ 0,1 giây. Max giữ khoảng chờ không thấp hơn mức tối thiểu.
                float delay = Mathf.Max(_minimumInterval, _interval - Time.timeSinceLevelLoad * 0.01f);
                // Chỉ tạm dừng Coroutine sinh vật cản. Tàu, đạn và các mục tiêu hiện có vẫn hoạt động.
                yield return new WaitForSeconds(delay);
            }
        }
    }
}
