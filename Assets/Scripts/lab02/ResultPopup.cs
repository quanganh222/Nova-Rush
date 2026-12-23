using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using TMPro;

namespace Lab02
{
    // Nhận điểm cuối ván từ GameScreen và hiển thị kết quả cùng kỷ lục.
    public class ResultPopup : Popup
    {
        [SerializeField] private Button _replayBtn, _homeBtn;
        [SerializeField] private TMP_Text _resultTxt, _bestTxt, _recordTxt;
        // Đăng ký nút chơi lại và về menu khi cửa sổ kết quả được bật lần đầu.
        private void Awake()
        {
            _replayBtn.onClick.AddListener(OnPressReplayBtn);
            _homeBtn.onClick.AddListener(OnPressHomeBtn);
        }
    
        // So sánh với điểm đã lưu trước khi ghi điểm mới. Bằng kỷ lục cũ thì không tính là phá kỷ lục.
        public void ShowResult(int score)
        {
            bool isRecord = score > AudioManager.BestScore;
            if (isRecord)
            {
                // Lưu ngay để lần sau mở game vẫn thấy kỷ lục mới trên màn hình Start.
                PlayerPrefs.SetInt("Nova.Best", score);
                PlayerPrefs.Save();
                AudioManager.Instance.PlayRecord();
            }
            // Hiển thị điểm ván vừa chơi và điểm cao nhất sau khi xét kỷ lục.
            _resultTxt.text = score.ToString("000000");
            _bestTxt.text = "BEST   " + AudioManager.BestScore.ToString("000000");
            _recordTxt.gameObject.SetActive(isRecord);
            Open();
            // Yoyo luân phiên phóng to và thu nhỏ dòng chữ New Record để thu hút chú ý.
            if (isRecord) _recordTxt.transform.DOScale(1.1f, 0.55f).SetLoops(-1, LoopType.Yoyo);
        }
    
        private void OnPressReplayBtn() => ChangeScene("Lab02_Loading");
        private void OnPressHomeBtn() => ChangeScene("Lab02_Start");
        // Dừng hiệu ứng chữ rồi gọi lớp cha để dọn cả hiệu ứng của popup.
        protected override void OnDestroy()
        {
            _recordTxt.transform.DOKill();
            base.OnDestroy();
        }
    }
}
