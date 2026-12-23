using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using TMPro;

namespace Lab02
{
    // Hiển thị tiến trình trong lúc Unity tải màn chơi ở phía sau.
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] private Image _progressFill;
        [SerializeField] private TMP_Text _percentTxt;
        [SerializeField] private Transform _spinnerImg;
    
        // Start chạy dưới dạng Coroutine để giao diện vẫn cập nhật trong lúc chờ tải.
        private System.Collections.IEnumerator Start()
        {
            // Xoay vòng tải đều một vòng mỗi giây và lặp cho tới khi rời màn hình.
            _spinnerImg.DOLocalRotate(new Vector3(0, 0, -360), 1f, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear).SetLoops(-1);
            var load = SceneManager.LoadSceneAsync("Lab02_Game");
            // Giữ màn hình Loading cho tới khi thanh tiến trình hiển thị đủ 100%.
            load.allowSceneActivation = false;
            float progress = 0f;
            // Unity dừng ở 0,9 khi chờ kích hoạt. Làm mượt thanh tiến trình tới 100%.
            while (progress < 1f)
            {
                // Chia cho 0,9 để quy đổi tiến độ về khoảng 0 đến 1. MoveTowards giúp thanh không nhảy đột ngột.
                progress = Mathf.MoveTowards(progress, Mathf.Clamp01(load.progress / 0.9f), Time.unscaledDeltaTime * 0.65f);
                _progressFill.fillAmount = progress;
                _percentTxt.text = Mathf.FloorToInt(progress * 100f) + "%";
                // Chờ khung hình tiếp theo để Unity kịp vẽ thanh và phần trăm vừa cập nhật.
                yield return null;
            }
            // Giữ mốc 100% trong chốc lát rồi cho phép Unity chuyển sang Lab02_Game.
            yield return new WaitForSecondsRealtime(0.15f);
            load.allowSceneActivation = true;
        }
        // Dừng hiệu ứng xoay vô hạn khi Unity hủy màn hình Loading.
        private void OnDestroy() => _spinnerImg.DOKill();
    }
}
