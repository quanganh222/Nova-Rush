using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Lab01
{
    // Quản lý một ván chơi, gồm điểm, mạng, camera, âm thanh và trạng thái kết thúc.
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GameObject _explosion;
        [SerializeField] private AudioClip _gameOverSound;
        [SerializeField] private int _startingLives = 3;
        private AudioSource _audio;
        private Camera _camera;

        // Các script dùng GameManager.Instance để truy cập cùng một bộ quản lý trong scene.
        public static GameManager Instance { get; private set; }
        public PlayerShip Player { get; private set; }
        // Script khác đọc được điểm và mạng. Chỉ GameManager được gán giá trị mới.
        public int Score { get; private set; }
        public int Lives { get; private set; }
        // Tính trực tiếp từ số mạng để tránh phải cập nhật thêm một biến trạng thái riêng.
        public event System.Action<int> onScoreChanged;
        public event System.Action<int> onLivesChanged;
        public event System.Action onGameOver;
        public bool HasCanvasHud { get; set; }
        public int StartingLives => _startingLives;
        public bool IsGameOver => Lives <= 0;
        // Camera nhìn thẳng xuống gốc tọa độ nên góc trên phải cho biết nửa chiều rộng và chiều cao vùng chơi.
        public Vector3 Bounds => GetScreenPoint(new Vector2(Screen.width, Screen.height));

        // Unity gọi Awake khi khởi tạo đối tượng. Chuẩn bị dữ liệu trước khi các script khác chạy Start.
        private void Awake()
        {
            Instance = this;
            // Tìm tàu một lần để đạn và vật cản không phải tìm lại trong mỗi khung hình.
            Player = FindFirstObjectByType<PlayerShip>();
            _camera = Camera.main;
            // Giữ khung nhìn tại y = 0 và loại bỏ độ lệch giữa nòng, đạn và con trỏ.
            if (!_camera.orthographic)
            {
                // Nửa chiều cao vùng nhìn bằng độ cao camera nhân tan của nửa góc nhìn. Tan nhận góc theo radian.
                _camera.orthographicSize = _camera.transform.position.y
                    * Mathf.Tan(_camera.fieldOfView * Mathf.Deg2Rad * 0.5f);
                _camera.orthographic = true;
            }
            _audio = GetComponent<AudioSource>();
            Lives = _startingLives;
        }

        // Đổi tọa độ pixel của chuột hoặc góc màn hình thành vị trí trong thế giới game.
        public Vector3 GetScreenPoint(Vector2 pixel)
        {
            // Thành phần thứ ba là khoảng cách từ camera tới mặt phẳng chơi, không phải tọa độ Z của tàu.
            Vector3 screen = new Vector3(pixel.x, pixel.y, _camera.transform.position.y);
            Vector3 point = _camera.ScreenToWorldPoint(screen);
            point.y = 0f;
            return point;
        }

        // Phát âm thanh trên GameManager để tiếng nổ vẫn phát hết khi mục tiêu đã bị hủy.
        public void PlaySound(AudioClip clip)
        {
            _audio.PlayOneShot(clip, 0.55f);
        }

        // Tạo hiệu ứng từ Prefab, phát âm thanh và cộng điểm. Khi va chạm trực tiếp, points bằng 0.
        public void Explode(Vector3 position, AudioClip sound, int points)
        {
            Instantiate(_explosion, position, Quaternion.identity);
            PlaySound(sound);
            Score += points;
            if (points != 0) onScoreChanged?.Invoke(Score);
        }

        public void LoseLife(Vector3 position, AudioClip hitSound)
        {
            // Trừ một mạng trước khi kiểm tra để lần trúng cuối cùng kích hoạt Game Over ngay.
            Lives--;
            onLivesChanged?.Invoke(Lives);
            if (IsGameOver)
            {
                Explode(position, hitSound, 0);
                PlaySound(_gameOverSound);
                onGameOver?.Invoke();
            }
            else PlaySound(hitSound);
        }

        private void Update()
        {
            // Chỉ nhận lần nhấn R sau khi hết mạng. Tải lại scene để khởi tạo điểm, mạng và các đối tượng từ đầu.
            if (!HasCanvasHud && IsGameOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(gameObject.scene.path);
        }

        // Unity gọi OnGUI để vẽ điểm, mạng và thông báo kết thúc trên màn hình.
        private void OnGUI()
        {
            if (HasCanvasHud) return;
            GUIStyle label = new GUIStyle(GUI.skin.label);
            label.fontSize = Mathf.Max(16, Screen.height / 36);
            label.fontStyle = FontStyle.Bold;
            label.normal.textColor = Color.white;
            // Định dạng 000000 thêm số 0 phía trước, ví dụ 10 điểm hiển thị thành 000010.
            GUI.Label(new Rect(20, 12, 320, 60), $"SCORE  {Score:000000}", label);
            label.alignment = TextAnchor.UpperRight;
            GUI.Label(new Rect(Screen.width - 220, 12, 200, 60), $"LIVES  {Lives}", label);
            if (!IsGameOver) return;

            Rect panel = new Rect(0, Screen.height * 0.35f, Screen.width, Screen.height * 0.3f);
            GUI.Box(panel, "");
            label.alignment = TextAnchor.MiddleCenter;
            label.fontSize *= 2;
            GUI.Label(panel, "GAME OVER\nR  ·  RESTART", label);
        }
    }
}


