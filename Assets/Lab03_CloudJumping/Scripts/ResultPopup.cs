using UnityEngine;
using Lab02;
using UnityEngine.UI;
using TMPro;

namespace Lab03
{
    public class ResultPopup : Popup
    {
        [SerializeField] private Button _replayBtn, _homeBtn;
        [SerializeField] private TMP_Text _scoreTxt, _summaryTxt, _recordTxt;
        private void Awake()
        {
            _replayBtn.onClick.AddListener(OnPressReplayBtn);
            _homeBtn.onClick.AddListener(OnPressHomeBtn);
        }

        public void Show(int score, int best, int coins, bool isRecord)
        {
            _scoreTxt.text = score.ToString("000000");
            _summaryTxt.text = $"BEST   {best:000000}       COINS   {coins:00}";
            _recordTxt.text = isRecord ? "NEW RECORD" : "FINAL SCORE";
            Open();
        }

        private void OnPressReplayBtn() => ChangeScene("Lab03_Game");
        private void OnPressHomeBtn() => ChangeScene("Lab03_Start");
    }
}
