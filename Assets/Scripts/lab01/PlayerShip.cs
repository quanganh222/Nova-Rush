using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab01
{
    // Điều khiển phi thuyền. Bàn phím quyết định hướng di chuyển, chuột quyết định hướng bắn.
    public class PlayerShip : MonoBehaviour
    {
        // [SerializeField] cho phép chỉnh giá trị private trong Inspector của Prefab.
        [SerializeField] private float _moveSpeed = 12f;
        [SerializeField] private float _fireRate = 8f;
        // _radius dùng để xét va chạm. _padding chừa khoảng trống cho cả cánh tàu khi xoay sát mép.
        [SerializeField] private float _radius = 1f;
        [SerializeField] private float _padding = 1.65f;
        [SerializeField] private Bullet _bullet;
        [SerializeField] private AudioClip _laser;
        [SerializeField] private AudioClip _hit;
        private InputAction _move;
        private InputAction _attack;
        private Transform _muzzle;
        private GameObject _model;
        // Mốc thời gian sớm nhất được phép bắn viên tiếp theo, tính bằng giây.
        private float _nextShot;
        // Giữ tham chiếu đến Coroutine đang chạy để biết khi nào tàu được miễn đạn.
        private Coroutine _blinkRoutine;
        public float Radius => _radius;

        // Unity gọi Start trước lần Update đầu tiên. Chỉ cần tìm các thành phần này một lần.
        private void Start()
        {
            // Đọc hai hành động đã cấu hình trong InputSystem_Actions và bật chúng.
            _move = InputSystem.actions.FindAction("Player/Move", true);
            _attack = InputSystem.actions.FindAction("Player/Attack", true);
            _move.Enable();
            _attack.Enable();
            // Muzzle là điểm sinh đạn. Model là phần hình ảnh có thể ẩn mà tàu vẫn điều khiển được.
            _muzzle = transform.Find("Muzzle");
            _model = transform.Find("Model").gameObject;
        }

        // Mỗi khung hình, di chuyển trước rồi tính hướng ngắm từ vị trí mới của tàu.
        private void Update()
        {
            GameManager game = GameManager.Instance;
            if (game.IsGameOver || Time.timeScale == 0f) return;
            Move(game.Bounds);
            // Không có chuột thì vẫn di chuyển được, chỉ bỏ qua phần ngắm và bắn.
            if (Mouse.current == null) return;
            Vector3 target = game.GetScreenPoint(Mouse.current.position.ReadValue());
            // Nếu con trỏ trùng tâm tàu thì giữ hướng cũ vì không có hướng để LookAt.
            if (Vector3.Distance(target, transform.position) > 0.01f)
                transform.LookAt(target);

            // Giữ nút bắn và chờ đủ thời gian giữa hai phát để tránh bắn một viên mỗi khung hình.
            if (_attack.IsPressed() && Time.time >= _nextShot && !IsPointerOnUI())
            {
                // Tạo bản sao Prefab tại nòng, cùng hướng với mũi tàu ở thời điểm bắn.
                Instantiate(_bullet, _muzzle.position, transform.rotation);
                GetComponent<AudioSource>().PlayOneShot(_laser, 0.35f);
                // Ví dụ 8 viên/giây tương ứng khoảng chờ tối thiểu 1/8 = 0,125 giây.
                _nextShot = Time.time + 1f / _fireRate;
            }
        }

        private bool IsPointerOnUI()
        {
            var events = UnityEngine.EventSystems.EventSystem.current;
            if (events == null) return false;
            var pointer = new UnityEngine.EventSystems.PointerEventData(events);
            pointer.position = Mouse.current.position.ReadValue();
            var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
            events.RaycastAll(pointer, hits);
            return hits.Count > 0;
        }

        private void Move(Vector3 bounds)
        {
            // Giới hạn độ dài vector ở 1 để nhấn hai phím chéo không làm tàu chạy nhanh hơn.
            Vector2 input = Vector2.ClampMagnitude(_move.ReadValue<Vector2>(), 1f);
            // Đưa trục dọc của bàn phím lên Z. Tốc độ nhân số giây của khung hình cho ra quãng đường.
            Vector3 position = transform.position + new Vector3(input.x, 0f, input.y)
                * (_moveSpeed * Time.deltaTime);
            // Trừ khoảng đệm khỏi mỗi nửa khung hình. Max giữ giới hạn không âm khi khung hình quá hẹp.
            float width = Mathf.Max(0f, bounds.x - _padding);
            float height = Mathf.Max(0f, bounds.z - _padding);
            // Kẹp tọa độ mới vào biên trước khi cập nhật Transform.
            position.x = Mathf.Clamp(position.x, -width, width);
            position.z = Mathf.Clamp(position.z, -height, height);
            transform.position = position;
        }

        // Đạn gọi TakeHit() với giá trị mặc định false. Đâm vào vật cản truyền true.
        public void TakeHit(bool isCollision = false)
        {
            GameManager game = GameManager.Instance;
            // Trong lúc nhấp nháy chỉ bỏ qua đạn địch. Va chạm trực tiếp vẫn trừ mạng.
            if (game.IsGameOver || (!isCollision && _blinkRoutine != null)) return;
            game.LoseLife(transform.position, _hit);
            if (game.IsGameOver) gameObject.SetActive(false);
            else
            {
                // Dừng lần nhấp nháy cũ để hai Coroutine không cùng bật tắt Model.
                if (_blinkRoutine != null) StopCoroutine(_blinkRoutine);
                _blinkRoutine = StartCoroutine(Blink());
            }
        }

        // Coroutine cho phép chờ giữa các lần đổi trạng thái mà game vẫn chạy.
        private IEnumerator Blink()
        {
            _model.SetActive(true);
            float endTime = Time.time + 2f;
            while (Time.time < endTime)
            {
                // Đảo trạng thái hiển thị mỗi 0,1 giây, giữ GameObject cha hoạt động.
                _model.SetActive(!_model.activeSelf);
                yield return new WaitForSeconds(0.1f);
            }
            // Kết thúc hiệu ứng, hiện lại tàu và cho phép đạn địch gây sát thương.
            _model.SetActive(true);
            _blinkRoutine = null;
        }
    }
}


