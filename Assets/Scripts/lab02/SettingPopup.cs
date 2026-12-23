using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using TMPro;

namespace Lab02
{
    // Cho người chơi đổi bảng màu và bật tắt nhạc ngay trong menu.
    public class SettingPopup : Popup
    {
        [SerializeField] private Button _nebulaBtn, _oceanBtn, _solarBtn, _musicBtn, _closeBtn;
        [SerializeField] private Image _musicImg;
        [SerializeField] private Sprite _musicOnIcon, _musicOffIcon;
        [SerializeField] private TMP_Text _musicTxt;
    
        // Lần đầu mở cài đặt, gắn sự kiện bấm nút rồi hiển thị các lựa chọn đã lưu.
        private void Awake()
        {
            _nebulaBtn.onClick.AddListener(OnPressNebulaBtn);
            _oceanBtn.onClick.AddListener(OnPressOceanBtn);
            _solarBtn.onClick.AddListener(OnPressSolarBtn);
            _musicBtn.onClick.AddListener(OnPressMusicBtn);
            _closeBtn.onClick.AddListener(OnPressCloseBtn);
            RefreshOptions();
        }
    
        // Chỉ hiện dấu tích trên bảng màu đang dùng và cập nhật biểu tượng nhạc cùng chữ ON hoặc OFF.
        private void RefreshOptions()
        {
            _nebulaBtn.transform.Find("CheckImg").gameObject.SetActive(ThemeManager.Current == 0);
            _oceanBtn.transform.Find("CheckImg").gameObject.SetActive(ThemeManager.Current == 1);
            _solarBtn.transform.Find("CheckImg").gameObject.SetActive(ThemeManager.Current == 2);
            bool isOn = AudioManager.Instance.IsMusicOn;
            _musicImg.sprite = isOn ? _musicOnIcon : _musicOffIcon;
            _musicTxt.text = isOn ? "ON" : "OFF";
        }
    
        // ThemeManager đổi màu toàn giao diện. Sau đó cập nhật dấu tích trên các nút.
        private void ApplyTheme(int index)
        {
            ThemeManager.SelectTheme(index);
            RefreshOptions();
        }
    
        // Các chỉ số 0, 1, 2 tương ứng với thứ tự ba bảng màu trong ThemeManager.
        private void OnPressNebulaBtn() => ApplyTheme(0);
        private void OnPressOceanBtn() => ApplyTheme(1);
        private void OnPressSolarBtn() => ApplyTheme(2);
        private void OnPressCloseBtn() => Close();
        // Nhờ AudioManager đổi và lưu trạng thái nhạc trước khi cập nhật nút.
        private void OnPressMusicBtn()
        {
            AudioManager.Instance.ToggleMusic();
            RefreshOptions();
        }
    }
}
