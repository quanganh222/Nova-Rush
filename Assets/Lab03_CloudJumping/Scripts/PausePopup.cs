using UnityEngine;
using Lab02;
using UnityEngine.UI;

namespace Lab03
{
    public class PausePopup : Popup
    {
        [SerializeField] private Button _resumeBtn, _replayBtn, _homeBtn;
        private void Awake()
        {
            _resumeBtn.onClick.AddListener(OnPressResumeBtn);
            _replayBtn.onClick.AddListener(OnPressReplayBtn);
            _homeBtn.onClick.AddListener(OnPressHomeBtn);
        }

        public void OnPressResumeBtn()
        {
            if (GetComponent<CanvasGroup>().interactable) Close(GameManager.Instance.Resume);
        }

        private void OnPressReplayBtn() => ChangeScene("Lab03_Game");
        private void OnPressHomeBtn() => ChangeScene("Lab03_Start");
    }
}
