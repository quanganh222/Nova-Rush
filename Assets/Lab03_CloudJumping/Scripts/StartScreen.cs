using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Lab02;
using TMPro;
using DG.Tweening;

namespace Lab03
{
    public class StartScreen : MonoBehaviour
    {
        [SerializeField] private Button _playBtn;
        [SerializeField] private TMP_Text _bestTxt;
        [SerializeField] private Transform _astronaut;
        private bool _isStarting;

        private void Start()
        {
            // Trở về từ Pause hoặc Game Over phải khôi phục thời gian trước khi chơi tiếp.
            Time.timeScale = 1f;
            AudioManager.Instance.SwitchTrack(false);
            _bestTxt.text = $"BEST    {GameManager.BestScore:000000}";
            _playBtn.onClick.AddListener(OnPressPlayBtn);
            _astronaut.DOMoveY(_astronaut.position.y + 0.22f, 1.1f)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                OnPressPlayBtn();
        }

        private void OnPressPlayBtn()
        {
            if (_isStarting) return;
            _isStarting = true;
            SceneManager.LoadScene("Lab03_Game");
        }
    }
}
