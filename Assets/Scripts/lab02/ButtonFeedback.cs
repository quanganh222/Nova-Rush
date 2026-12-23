using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lab02
{
    // Gắn vào nút UI để phản hồi ngay lúc người chơi nhấn và thả chuột.
    public class ButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        // EventSystem gọi hàm này khi nhấn xuống. Nút phát tiếng bấm rồi thu nhỏ còn 92%.
        public void OnPointerDown(PointerEventData eventData)
        {
            AudioManager.Instance.PlayClick();
            // Dừng hiệu ứng cũ để các lần nhấn nhanh không tranh nhau thay đổi kích thước.
            transform.DOKill();
            transform.DOScale(0.92f, 0.08f).SetUpdate(true);
        }
        // Khi thả chuột, OutBack tạo độ nảy nhẹ. SetUpdate(true) cho phép nút vẫn chạy khi Pause.
        public void OnPointerUp(PointerEventData eventData)
        {
            transform.DOKill();
            transform.DOScale(1f, 0.18f).SetEase(Ease.OutBack).SetUpdate(true);
        }
        // Nếu đóng popup giữa lúc nhấn, trả nút về kích thước ban đầu cho lần mở sau.
        private void OnDisable()
        {
            transform.DOKill();
            transform.localScale = Vector3.one;
        }
    }
}
