using UnityEngine;
using DG.Tweening;

namespace Lab02
{
    // Quản lý nhạc và tiếng hiệu ứng chung cho cả ba màn hình.
    [DefaultExecutionOrder(-200)]
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioClip _menuClip, _gameClip, _clickClip, _recordClip;
        private AudioSource _menu, _game, _effects;
        public static AudioManager Instance { get; private set; }
        public bool IsMusicOn { get; private set; }
        // Đọc kỷ lục đã lưu trên máy. Lần chơi đầu tiên mặc định là 0 điểm.
        public static int BestScore => PlayerPrefs.GetInt("Nova.Best", 0);

        // Unity gọi Awake trước Start của các màn hình để các nút có thể dùng Instance.
        private void Awake()
        {
            // Nếu scene mới có thêm AudioManager, hủy bản mới để bản cũ tiếp tục phát nhạc.
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            // Giữ đối tượng này khi Unity dỡ scene hiện tại.
            DontDestroyOnLoad(gameObject);
            IsMusicOn = PlayerPrefs.GetInt("Nova.Music", 1) == 1;
            _menu = CreateTrack(_menuClip, 0.35f);
            _game = CreateTrack(_gameClip, 0f);
            _effects = gameObject.AddComponent<AudioSource>();
        }

        // Tạo một nguồn nhạc lặp liên tục. Mute chỉ tắt tiếng nên bản nhạc vẫn chạy.
        private AudioSource CreateTrack(AudioClip clip, float volume)
        {
            AudioSource track = gameObject.AddComponent<AudioSource>();
            track.clip = clip;
            track.loop = true;
            track.volume = volume;
            track.mute = !IsMusicOn;
            track.Play();
            return track;
        }

        // Hai nguồn nhạc chạy xuyên scene. Đổi âm lượng dần để không bị ngắt.
        public void SwitchTrack(bool isGame)
        {
            // Dừng lần chuyển nhạc trước để hai tween không cùng điều chỉnh một nguồn âm.
            DOTween.Kill(this);
            // Trong 0,6 giây, tăng âm lượng bản cần nghe và giảm bản còn lại về 0.
            DOTween.To(() => _game.volume, value => _game.volume = value, isGame ? 0.35f : 0f, 0.6f)
                .SetUpdate(true).SetTarget(this);
            DOTween.To(() => _menu.volume, value => _menu.volume = value, isGame ? 0f : 0.35f, 0.6f)
                .SetUpdate(true).SetTarget(this);
        }

        // Bật hoặc tắt cả hai bản nhạc. Tiếng bấm nút và báo kỷ lục dùng nguồn riêng.
        public void ToggleMusic()
        {
            IsMusicOn = !IsMusicOn;
            _menu.mute = _game.mute = !IsMusicOn;
            // PlayerPrefs lưu 1 khi bật nhạc và 0 khi tắt để lần mở sau giữ lựa chọn.
            PlayerPrefs.SetInt("Nova.Music", IsMusicOn ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void PlayClick() => _effects.PlayOneShot(_clickClip);
        public void PlayRecord() => _effects.PlayOneShot(_recordClip);
        // Khi hủy bản sao, chỉ xóa Instance nếu nó đang trỏ đến chính đối tượng này.
        private void OnDestroy()
        {
            DOTween.Kill(this);
            if (Instance == this) Instance = null;
        }
    }
}
