using UnityEngine;
using System;

namespace HouseOfGains.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioSource musicSRC;
        [SerializeField] private AudioSource sfxSRC;

        [Header("Background Music")]
        [SerializeField] private AudioClip defaultCasinoBGM;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (defaultCasinoBGM != null)
            {
                PlayMusic(defaultCasinoBGM);
            }
        }

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (musicSRC.clip == clip) return;
            musicSRC.clip = clip;
            musicSRC.loop = loop;
            musicSRC.Play();
        }

        public void PlaySFX(AudioClip clip)
        {
            sfxSRC.PlayOneShot(clip);
        }

        public void StopMusic()
        {
            musicSRC.Stop();
        }

        public void SetMusicVol(float volume)
        {
            musicSRC.volume = Mathf.Clamp01(volume);
        }

        public void SetSFXVol(float volume)
        {
            sfxSRC.volume = Mathf.Clamp01(volume);
        }

        public void PlayDefaultBGM()
        {
            if (defaultCasinoBGM != null)
            {
                PlayMusic(defaultCasinoBGM);
            }
        }
    }
}