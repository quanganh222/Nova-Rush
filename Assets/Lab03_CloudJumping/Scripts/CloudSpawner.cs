using UnityEngine;

namespace Lab03
{
    public class CloudSpawner : MonoBehaviour
    {
        [SerializeField] private Transform _player;
        [SerializeField] private Cloud _normal, _slippery, _special;
        [SerializeField] private Reward[] _rewards;
        [SerializeField] private FlyingMonster _monster;
        [SerializeField] private Transform _lastCloud;
        [SerializeField] private float _minGap = 6.2f, _maxGap = 7.1f;
        private Vector3 _lastPosition;
        private int _count;

        private void Start() => _lastPosition = _lastCloud.position;

        private void Update()
        {
            if (GameManager.Instance.IsStopped) return;
            if (_lastPosition.x < _player.position.x + 30)
            {
                SpawnCloud();
                // Dọn các cụm đã đi xa để số lượng vật thể không tăng mãi.
                for (int i = transform.childCount - 1; i >= 0; i--)
                {
                    Transform child = transform.GetChild(i);
                    if (child.position.x < _player.position.x - 65) Destroy(child.gameObject);
                }
            }
        }

        private void SpawnCloud()
        {
            // Giới hạn khoảng cách và chênh lệch độ cao để vẫn nhảy được khi hết năng lượng.
            _count++;
            float difficulty = Mathf.Clamp01(_count / 35f);
            _lastPosition.x += Random.Range(_minGap, Mathf.Lerp(_minGap + 0.3f, _maxGap, difficulty));
            _lastPosition.y = Mathf.Clamp(_lastPosition.y + Random.Range(-1f, 1f), 0, 4);
            bool isSpecial = _count % 5 == 0;
            Cloud source = isSpecial ? _special : Random.value < 0.2f + difficulty * 0.25f ? _slippery : _normal;
            Cloud cloud = Instantiate(source, _lastPosition, Quaternion.identity, transform);
            if (isSpecial || _count % 2 == 0)
                Instantiate(_rewards[Random.Range(0, _rewards.Length)], _lastPosition + Vector3.up * 1.2f,
                    Quaternion.identity, cloud.transform);
            if (!isSpecial && _count % (difficulty > 0.6f ? 3 : 4) == 0)
                Instantiate(_monster, _lastPosition + Vector3.up, Quaternion.identity, transform);
        }
    }
}

