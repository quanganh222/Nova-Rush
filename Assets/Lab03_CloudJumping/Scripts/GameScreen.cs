using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

namespace Lab03
{
    public class GameScreen : MonoBehaviour
    {
        [SerializeField] private Button _pauseBtn;
        [SerializeField] private Image _healthFill, _energyFill;
        [SerializeField] private TMP_Text _healthTxt, _energyTxt, _coinsTxt, _scoreTxt;
        [SerializeField] private PausePopup _pausePopup;
        [SerializeField] private ResultPopup _resultPopup;
        private int _coins;

        private void Awake() => _pauseBtn.onClick.AddListener(OnPressPauseBtn);
        private void OnPressPauseBtn() => GameManager.Instance.Pause();
        public void ShowPause() => _pausePopup.Open();
        public void Resume() => _pausePopup.OnPressResumeBtn();
        public void ShowResult(int score, int best, int coins, bool isRecord) =>
            _resultPopup.Show(score, best, coins, isRecord);

        // HUD chỉ cập nhật khi nhận thay đổi chỉ số hoặc vượt mốc điểm.
        public void Refresh(PlayerStats player, int score)
        {
            _healthFill.fillAmount = player.HealthRatio;
            _energyFill.fillAmount = player.EnergyRatio;
            _healthTxt.text = player.Health.ToString();
            _energyTxt.text = player.Energy.ToString();
            _scoreTxt.text = score.ToString("000000");
            _coinsTxt.text = player.Coins.ToString("00");
            if (_coins == player.Coins) return;
            _coins = player.Coins;
            _coinsTxt.transform.DOKill(true);
            _coinsTxt.transform.DOPunchScale(Vector3.one * 0.25f, 0.28f, 4).SetLink(gameObject);
        }
    }
}
