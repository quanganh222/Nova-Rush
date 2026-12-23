using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    // Mỗi Graphic đăng ký nhận màu khi được bật, kể cả popup đang ẩn lúc đổi theme.
    public class ThemeManager : MonoBehaviour
    {
        // Mỗi hàng là một theme. Các cột lần lượt là màu nền, khung, nút chính, nút phụ, điểm nhấn và nền tối.
        private static readonly string[,] COLORS = {
            { "4A3CA8","2A2466","FF6B4A","7B61FF","FFB627","110B32" },
            { "12708A","0B3B4A","1E9E8F","2F8FD8","FFD166","041B2A" },
            { "8A2F4E","3F1426","E5652B","C93F78","FFD07A","290C26" }
        };
        public static event Action onThemeChanged;
        // Đọc lựa chọn đã lưu và giới hạn chỉ số trong ba hàng hợp lệ của bảng màu.
        public static int Current => Mathf.Clamp(PlayerPrefs.GetInt("Nova.Theme", 0), 0, 2);
        [SerializeField] private int _colorIndex;
        [SerializeField] private float _opacity = 1f;

        // Chuyển mã màu trong bảng thành Color để Unity dùng cho ảnh hoặc chữ.
        public static Color GetColor(int theme, int index)
        {
            ColorUtility.TryParseHtmlString("#" + COLORS[theme,index], out Color color);
            return color;
        }

        // Lưu theme mới rồi báo cho các thành phần đang hiển thị cập nhật màu ngay.
        public static void SelectTheme(int theme)
        {
            PlayerPrefs.SetInt("Nova.Theme", theme);
            PlayerPrefs.Save();
            onThemeChanged?.Invoke();
        }

        // Khi mở lại popup, đăng ký nhận sự kiện và áp dụng luôn màu hiện tại.
        private void OnEnable()
        {
            onThemeChanged += OnThemeChangedEvent;
            OnThemeChangedEvent();
        }

        // Ngừng nhận sự kiện lúc ẩn để tránh đăng ký trùng khi bật lại.
        private void OnDisable() => onThemeChanged -= OnThemeChangedEvent;

        // Lấy màu theo vai trò của phần tử và giữ độ trong suốt đã đặt trong Inspector.
        private void OnThemeChangedEvent()
        {
            Color color = GetColor(Current, _colorIndex);
            color.a = _opacity;
            GetComponent<Graphic>().color = color;
        }
    }
}
