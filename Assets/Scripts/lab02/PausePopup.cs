using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using TMPro;

namespace Lab02
{
    // GameScreen mở cửa sổ này sau khi đã dừng thời gian của ván chơi.
    public class PausePopup : Popup
    {
        [SerializeField] private Button _resumeBtn, _replayBtn, _homeBtn;
        // Gắn ba hành động vào nút ngay lần đầu popup được kích hoạt.
        private void Awake()
        {
            _resumeBtn.onClick.AddListener(OnPressResumeBtn);
            _replayBtn.onClick.AddListener(OnPressReplayBtn);
            _homeBtn.onClick.AddListener(OnPressHomeBtn);
        }
        // Chỉ chạy tiếp ván cũ sau khi hiệu ứng đóng cửa sổ kết thúc.
        private void OnPressResumeBtn() => Close(() => Time.timeScale = 1f);
        // Replay đi qua Loading để tạo ván mới. Home đưa người chơi về menu.
        private void OnPressReplayBtn() => ChangeScene("Lab02_Loading");
        private void OnPressHomeBtn() => ChangeScene("Lab02_Start");
    }
}
