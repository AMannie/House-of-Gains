using UnityEngine;
using HouseOfGains.Audio;

namespace HouseOfGains.World
{
    public class BossMusic : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private AudioClip bossTrack;

        private void Start()
        {
            
            if (AudioManager.Instance != null && bossTrack != null)
            {
                AudioManager.Instance.PlayMusic(bossTrack);
            }
        }
    }
}