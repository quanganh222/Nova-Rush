using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using TMPro;

namespace Lab02
{
    // Lớp cha dùng chung hiệu ứng mở và đóng cho Settings, Pause và Result.
    public abstract class Popup : MonoBehaviour
    {
        private Sequence _animation;
        // Bật popup trước để Unity khởi tạo các nút và nội dung bên trong.
        public void Open()
        {
            gameObject.SetActive(true);
            // CanvasGroup điều khiển độ mờ và tương tác của cả popup. Phần tử con đầu tiên là khung nội dung.
            var group = GetComponent<CanvasGroup>();
            var panel = transform.GetChild(0);
            // Khóa các nút trong lúc khung đang hiện dần từ kích thước 80%.
            group.interactable = false;
            group.alpha = 0f;
            panel.localScale = Vector3.one * 0.8f;
            // Dùng thời gian thực để hiệu ứng vẫn chạy khi Time.timeScale bằng 0.
            _animation = DOTween.Sequence().SetUpdate(true);
            // Append bắt đầu hiệu ứng hiện dần. Join cho khung phóng to cùng lúc.
            _animation.Append(DOTween.To(() => group.alpha, value => group.alpha = value, 1f, 0.18f))
                .Join(panel.DOScale(1f, 0.3f).SetEase(Ease.OutBack))
                .OnComplete(() => group.interactable = true);
        }
    
        // Có thể truyền vào một hàm để chạy sau khi đóng, ví dụ tiếp tục ván chơi.
        protected void Close(System.Action afterClose = null)
        {
            var group = GetComponent<CanvasGroup>();
            group.interactable = false;
            // Dừng chuỗi hiệu ứng cũ trước khi thu nhỏ và làm mờ popup.
            _animation.Kill();
            _animation = DOTween.Sequence().SetUpdate(true);
            _animation.Append(DOTween.To(() => group.alpha, value => group.alpha = value, 0f, 0.18f))
                .Join(transform.GetChild(0).DOScale(0.9f, 0.18f))
                .OnComplete(() =>
                {
                    // Ẩn hẳn popup rồi mới chạy hành động tiếp theo nếu có.
                    gameObject.SetActive(false);
                    afterClose?.Invoke();
                });
        }
    
        // Chờ popup đóng xong rồi khôi phục thời gian để scene tiếp theo không bị tạm dừng.
        protected void ChangeScene(string scene)
        {
            Close(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(scene);
            });
        }
    
        // Dừng chuỗi hiệu ứng còn chạy nếu popup bị hủy khi đổi scene.
        protected virtual void OnDestroy() => _animation?.Kill();
    }
}
