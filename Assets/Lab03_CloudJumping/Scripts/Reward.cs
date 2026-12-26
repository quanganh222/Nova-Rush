using UnityEngine;
using DG.Tweening;

namespace Lab03
{
    public class Reward : MonoBehaviour, ICollectable
    {
        [SerializeField] private int _health, _energy, _coins;
        [SerializeField] private AudioClip _pickupClip;
        private bool _isCollected;

        private void Start()
        {
            transform.DOLocalMoveY(transform.localPosition.y + 0.16f, 0.75f)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }

        public void Collect(PlayerStats player)
        {
            if (_isCollected) return;
            _isCollected = true;
            GetComponent<Collider>().enabled = false;
            player.AddReward(_health, _energy, _coins);
            GameManager.Instance.PlaySound(_pickupClip);
            transform.DOKill();
            transform.DOScale(0, 0.2f).SetLink(gameObject).OnComplete(() => Destroy(gameObject));
        }
    }
}
