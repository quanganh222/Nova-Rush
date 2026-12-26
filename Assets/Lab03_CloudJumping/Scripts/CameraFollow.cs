using UnityEngine;

namespace Lab03
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _player;
        [SerializeField] private float _smoothTime = 0.23f;
        private Vector3 _velocity;

        private void LateUpdate()
        {
            if (GameManager.Instance.IsStopped) return;
            // Giới hạn độ cao camera để không đuổi theo nhân vật xuống vực.
            Vector3 target = new Vector3(_player.position.x + 4, 3 + Mathf.Clamp(_player.position.y, 0, 4) * 0.55f, -17);
            transform.position = Vector3.SmoothDamp(transform.position, target, ref _velocity, _smoothTime);
            if (Camera.main.WorldToViewportPoint(_player.position + Vector3.up * 1.7f).y < 0)
                GameManager.Instance.EndGame();
        }
    }
}
