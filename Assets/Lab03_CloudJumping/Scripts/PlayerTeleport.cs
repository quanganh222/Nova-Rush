using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Lab03
{
    public class PlayerTeleport : MonoBehaviour
    {
        [SerializeField] private int _energyCost = 25;
        [SerializeField] private float _range = 16f;
        [SerializeField] private LayerMask _cloudMask = 1 << 9;
        [SerializeField] private AudioClip _beamClip, _failClip;
        private bool _isBeamHeld;
        private LineRenderer _beam;
        private PlayerStats _stats;
        private PlayerMover _mover;

        private void Awake()
        {
            _beam = transform.Find("LightBeam").GetComponent<LineRenderer>();
            _beam.positionCount = 2;
            _beam.useWorldSpace = true;
            _beam.enabled = false;
            _stats = GetComponent<PlayerStats>();
            _mover = GetComponent<PlayerMover>();
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            bool canShoot = mouse.rightButton.isPressed && !_isBeamHeld;
            _isBeamHeld = mouse.rightButton.isPressed;
            if (GameManager.Instance.IsStopped || !canShoot ||
                EventSystem.current.IsPointerOverGameObject()) return;
            if (_stats.Energy < _energyCost)
            {
                GameManager.Instance.PlaySound(_failClip);
                return;
            }
            // Chiếu chuột lên mặt phẳng chơi Z = 0 rồi lấy đám mây đầu tiên chắn tia.
            Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
            if (!new Plane(Vector3.forward, Vector3.zero).Raycast(ray, out float distance)) return;
            CastBeam(ray.GetPoint(distance));
        }

        private void CastBeam(Vector3 target)
        {
            Vector3 origin = transform.position + Vector3.up;
            Vector3 direction = (target - origin).normalized;
            bool hasHit = Physics.Raycast(origin, direction, out RaycastHit hit, _range, _cloudMask, QueryTriggerInteraction.Ignore);
            _beam.enabled = true;
            _beam.SetPosition(0, origin);
            _beam.SetPosition(1, hasHit ? hit.point : origin + direction * _range);
            CancelInvoke(nameof(HideBeam));
            Invoke(nameof(HideBeam), 0.23f);
            if (!hasHit || hit.collider.GetComponent<Cloud>().IsFalling)
            {
                GameManager.Instance.PlaySound(_failClip);
                return;
            }
            // Đặt chân trên mặt mây và chừa đủ chỗ cho Collider ở hai mép.
            Bounds bounds = hit.collider.bounds;
            float landing = Mathf.Clamp(hit.point.x, bounds.min.x + 0.5f, bounds.max.x - 0.5f);
            _mover.Teleport(new Vector3(landing, bounds.max.y + 0.03f, 0));
            _stats.SpendEnergy(_energyCost);
            GameManager.Instance.PlaySound(_beamClip);
        }

        private void HideBeam() => _beam.enabled = false;
    }
}
