using UnityEngine;
using System.Collections;

namespace Lab03
{
    public class PlayerStats : MonoBehaviour, IDamageable
    {
        [SerializeField] private int _maxHealth = 3, _maxEnergy = 100;
        [SerializeField] private float _hurtDuration = 1.2f;
        [SerializeField] private AudioClip _hurtClip;
        private Coroutine _blink;
        private Transform _bodyModel;
        public int Health { get; private set; }
        public int Energy { get; private set; }
        public int Coins { get; private set; }
        public float HealthRatio => (float)Health / _maxHealth;
        public float EnergyRatio => (float)Energy / _maxEnergy;
        public event System.Action onStatsChanged;

        private void Awake()
        {
            Health = _maxHealth;
            Energy = _maxEnergy;
            _bodyModel = transform.Find("Visual/Body");
        }

        public void TakeHit(int damage)
        {
            if (GameManager.Instance.IsStopped) return;
            Health = Mathf.Max(0, Health - damage);
            GameManager.Instance.PlaySound(_hurtClip);
            onStatsChanged?.Invoke();
            if (Health == 0) GameManager.Instance.EndGame();
            else
            {
                if (_blink != null) StopCoroutine(_blink);
                _bodyModel.gameObject.SetActive(true);
                _blink = StartCoroutine(Blink());
            }
        }

        // Nhấp nháy chỉ để báo mất máu. Gậy vẫn hiện và lần chạm mới vẫn gây sát thương.
        private IEnumerator Blink()
        {
            for (float elapsed = 0; elapsed < _hurtDuration; elapsed += 0.1f)
            {
                _bodyModel.gameObject.SetActive(!_bodyModel.gameObject.activeSelf);
                yield return new WaitForSeconds(0.1f);
            }
            _bodyModel.gameObject.SetActive(true);
            _blink = null;
        }

        public void AddReward(int health, int energy, int coins)
        {
            Health = Mathf.Min(Health + health, _maxHealth);
            Energy = Mathf.Min(Energy + energy, _maxEnergy);
            Coins += coins;
            onStatsChanged?.Invoke();
        }

        public void SpendEnergy(int cost)
        {
            Energy -= cost;
            onStatsChanged?.Invoke();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (GameManager.Instance.IsStopped) return;
            if (other.TryGetComponent(out ICollectable item)) item.Collect(this);
            if (other.name == "DeadZone") GameManager.Instance.EndGame();
        }
    }
}
