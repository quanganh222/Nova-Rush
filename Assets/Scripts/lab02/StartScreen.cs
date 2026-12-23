using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using TMPro;

namespace Lab02
{
    // Điểm bắt đầu của Lab 02. Menu hiển thị kỷ lục và cho phép chơi hoặc chỉnh cài đặt.
    public class StartScreen : MonoBehaviour
    {
        [SerializeField] private Button _playBtn, _settingsBtn;
        [SerializeField] private SettingPopup _settingPopup;
        [SerializeField] private TMP_Text _bestTxt;
        [SerializeField] private RectTransform _shipImg;
    
        // Mỗi lần vào menu, khôi phục tốc độ game và chuyển về nhạc nền menu.
        private void Start()
        {
            Time.timeScale = 1f;
            AudioManager.Instance.SwitchTrack(false);
            // Định dạng sáu chữ số để điểm 120 hiển thị thành 000120.
            _bestTxt.text = AudioManager.BestScore.ToString("000000");
            // Gắn hàm xử lý vào từng nút để chờ người chơi bấm.
            _playBtn.onClick.AddListener(OnPressPlayBtn);
            _settingsBtn.onClick.AddListener(OnPressSettingsBtn);
            // Tàu bay lên 24 đơn vị trong 1,8 giây rồi quay xuống. Yoyo lặp lại chuyển động này.
            _shipImg.DOLocalMoveY(_shipImg.localPosition.y + 24f, 1.8f)
                .SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
        }
    
        // Khi bấm Play, mở scene trung gian để LoadingScreen tải màn chơi.
        private void OnPressPlayBtn() => SceneManager.LoadScene("Lab02_Loading");
        // Mở cửa sổ cài đặt ngay trên menu, giữ nguyên scene hiện tại.
        private void OnPressSettingsBtn() => _settingPopup.Open();
        // Dừng chuyển động lặp của tàu khi rời menu.
        private void OnDestroy() => _shipImg.DOKill();
    }
}
