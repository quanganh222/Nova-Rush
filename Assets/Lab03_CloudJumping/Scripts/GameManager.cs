using UnityEngine;
using Lab02;
using UnityEngine.InputSystem;

namespace Lab03
{
    [RequireComponent(typeof(AudioSource))]
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private PlayerStats _player;
        [SerializeField] private GameScreen _screen;
        [SerializeField] private AudioClip _gameOverClip;
        [SerializeField] private int _coinValue = 10, _distanceValue = 1;
        // Giữ kỷ lục khi đổi scene hoặc Replay, chỉ đặt lại khi bắt đầu phiên Play mới.
        public static int BestScore { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSessionScore() => BestScore = 0;

        private AudioSource _effects;
        private int _distance;
        private float _startX;
        public static GameManager Instance { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsStopped => IsPaused || IsGameOver;
        public int Score => _distance * _distanceValue + _player.Coins * _coinValue;

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1;
            _effects = GetComponent<AudioSource>();
            _startX = _player.transform.position.x;
        }

        private void Start()
        {
            AudioManager.Instance.SwitchTrack(true);
            _player.onStatsChanged += OnStatsChangedEvent;
            OnStatsChangedEvent();
        }

        private void Update()
        {
            if (IsGameOver) return;
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (IsPaused) _screen.Resume();
                else Pause();
            }
            if (IsStopped) return;
            // Chỉ cộng điểm khi vượt mốc xa nhất, tránh đi qua lại để lấy điểm.
            int distance = Mathf.FloorToInt(_player.transform.position.x - _startX);
            if (distance <= _distance) return;
            _distance = distance;
            OnStatsChangedEvent();
        }

        private void OnStatsChangedEvent() => _screen.Refresh(_player, Score);

        public void PlaySound(AudioClip clip) => _effects.PlayOneShot(clip);

        public void Pause()
        {
            if (IsStopped) return;
            IsPaused = true;
            Time.timeScale = 0;
            _screen.ShowPause();
        }

        public void Resume()
        {
            IsPaused = false;
            Time.timeScale = 1;
        }

        public void EndGame()
        {
            if (IsGameOver) return;
            IsGameOver = true;
            Time.timeScale = 0;
            bool isRecord = Score > BestScore;
            if (isRecord) BestScore = Score;
            PlaySound(_gameOverClip);
            _screen.ShowResult(Score, BestScore, _player.Coins, isRecord);
        }

        private void OnDestroy()
        {
            if (_player) _player.onStatsChanged -= OnStatsChangedEvent;
            if (Instance == this)
            {
                Instance = null;
                Time.timeScale = 1;
            }
        }
    }
}
