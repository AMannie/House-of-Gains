using UnityEngine;
using Unity.Cinemachine;

namespace HouseOfGains
{
    public class CameraTargetAssigner : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private float pollInterval = 0.2f;

        [SerializeField] private CinemachineCamera _vcam;
        private float _timer;

        private void Awake()
        {
            _vcam = GetComponent<CinemachineCamera>();

            if (_vcam == null)
                Debug.LogError("[CameraTargetAssigner] No CinemachineCamera found on this GameObject!");
        }

        private void Update()
        {
            // Already assigned - do nothing
            if (_vcam.Follow != null) return;

            // Poll on an interval rather than every frame
            _timer += Time.deltaTime;
            if (_timer < pollInterval) return;
            _timer = 0f;

            GameObject player = GameObject.FindGameObjectWithTag(playerTag);
            if (player != null)
            {
                _vcam.Follow = player.transform;
                Debug.Log("[CameraTargetAssigner] Player found - camera target assigned.");
            }
        }
    }
}