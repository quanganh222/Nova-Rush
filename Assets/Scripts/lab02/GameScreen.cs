using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using TMPro;

using Lab01;
namespace Lab02
{
    // Nối gameplay Lab 01 với thanh máu, điểm, đồng hồ và các popup của Lab 02.
    public class GameScreen : MonoBehaviour
    {
        [SerializeField] private Image _healthFill;
        [SerializeField] private TMP_Text _scoreTxt, _timeTxt;
        [SerializeField] private Button _pauseBtn;
        [SerializeField] private PausePopup _pausePopup;
        [SerializeField] private ResultPopup _resultPopup;
        private GameManager _game;
        private float _elapsed;
        private int _seconds = -1;
    
        // Khi vào ván, chạy lại thời gian và chuyển từ nhạc menu sang nhạc chiến đấu.
        private void Start()
        {
            Time.timeScale = 1f;
            AudioManager.Instance.SwitchTrack(true);
            _game = GameManager.Instance;
            // Báo cho GameManager ẩn giao diện cũ, tránh hiển thị hai bộ điểm và mạng.
            _game.HasCanvasHud = true;
            // Đăng ký một lần để GameManager báo khi điểm, mạng hoặc trạng thái ván chơi thay đổi.
            _game.onScoreChanged += OnScoreChangedEvent;
            _game.onLivesChanged += OnLivesChangedEvent;
            _game.onGameOver += OnGameOverEvent;
            _pauseBtn.onClick.AddListener(OnPressPauseBtn);
            // Hiển thị dữ liệu ban đầu ngay cả khi người chơi chưa bắn trúng hay mất mạng.
            _scoreTxt.text = _game.Score.ToString("000000");
            OnLivesChangedEvent(_game.Lives);
        }
    
        // Mỗi khung hình chỉ cập nhật đồng hồ. Thời gian tạm dừng không tính vào ván chơi.
        private void Update()
        {
            if (_game.IsGameOver || Time.timeScale == 0f) return;
            _elapsed += Time.deltaTime;
            // Chỉ đổi chữ khi sang giây mới. Chia 60 lấy phút, chia dư 60 lấy giây.
            if ((int)_elapsed == _seconds) return;
            _seconds = (int)_elapsed;
            _timeTxt.text = $"{_seconds / 60:00}:{_seconds % 60:00}";
        }
    
        // Khi nhận điểm mới, phóng to chữ rồi đưa về kích thước ban đầu trong 0,3 giây.
        private void OnScoreChangedEvent(int score)
        {
            _scoreTxt.text = score.ToString("000000");
            _scoreTxt.transform.DOKill();
            _scoreTxt.transform.localScale = Vector3.one * 1.2f;
            _scoreTxt.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
        }
        // Chia số mạng còn lại cho số mạng ban đầu. Ví dụ còn 2 trên 3 mạng thì thanh đầy khoảng 67%.
        private void OnLivesChangedEvent(int lives) => _healthFill.fillAmount = (float)lives / _game.StartingLives;
    
        // Dừng thời gian trong game trước khi mở PausePopup để vật cản không tiếp tục di chuyển.
        private void OnPressPauseBtn()
        {
            if (_game.IsGameOver || Time.timeScale == 0f) return;
            Time.timeScale = 0f;
            _pausePopup.Open();
        }
    
        // Khi hết mạng, khóa nút Pause và gửi điểm cuối ván cho ResultPopup xét kỷ lục.
        private void OnGameOverEvent()
        {
            _pauseBtn.interactable = false;
            _resultPopup.ShowResult(_game.Score);
        }
    
        // Khi rời scene, khôi phục thời gian và hủy đăng ký để HUD cũ không nhận sự kiện nữa.
        private void OnDestroy()
        {
            Time.timeScale = 1f;
            _scoreTxt.transform.DOKill();
            if (!_game) return;
            _game.onScoreChanged -= OnScoreChangedEvent;
            _game.onLivesChanged -= OnLivesChangedEvent;
            _game.onGameOver -= OnGameOverEvent;
        }
    }
}
