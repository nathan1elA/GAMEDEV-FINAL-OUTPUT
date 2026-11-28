using System;
using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    public enum Sfx { Shift, Charge, Jump, Button, Door, Checkpoint, Damage, Death, Collect, Alarm, Complete, Denied, Click }

    // Music / SFX / UI / Environment. Drop clips into Resources/Audio (SFX/<Sfx name>, SFX/AmbientLoop,
    // Music/MusicLoop, Music/<scene name>) and they replace the synthesised sounds.
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        AudioSource music, sfx, alarm, ambient;
        AudioClip defaultMusic;
        string currentMusicName = "";
        readonly Dictionary<Sfx, AudioClip> clips = new Dictionary<Sfx, AudioClip>();

        public static AudioManager Ensure()
        {
            if (Instance == null) new GameObject("AudioManager").AddComponent<AudioManager>();
            return Instance;
        }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            music = gameObject.AddComponent<AudioSource>();
            sfx = gameObject.AddComponent<AudioSource>();
            alarm = gameObject.AddComponent<AudioSource>();
            ambient = gameObject.AddComponent<AudioSource>();
            music.loop = true; alarm.loop = true; ambient.loop = true;
            music.playOnAwake = false; sfx.playOnAwake = false; alarm.playOnAwake = false; ambient.playOnAwake = false;

            BuildClips();
            defaultMusic = Resources.Load<AudioClip>("Audio/Music/MusicLoop");
            if (defaultMusic == null) defaultMusic = BuildMusic();
            music.clip = defaultMusic;
            alarm.clip = clips[Sfx.Alarm];
            var ambientClip = Resources.Load<AudioClip>("Audio/SFX/AmbientLoop");
            ambient.clip = ambientClip != null ? ambientClip : BuildAmbient();
            Refresh();
            music.Play();
            ambient.Play();
        }

        // plays Resources/Audio/Music/{trackName}, default loop if missing
        public void PlayMusic(string trackName)
        {
            if (music == null || trackName == currentMusicName) return;
            currentMusicName = trackName;
            var clip = Resources.Load<AudioClip>("Audio/Music/" + trackName);
            if (clip == null) clip = defaultMusic;
            if (music.clip == clip && music.isPlaying) return;
            music.clip = clip;
            music.Play();
        }

        public void Refresh()
        {
            if (music == null) return;
            music.volume = SettingsManager.Music * 0.4f;
            alarm.volume = SettingsManager.Sfx * 0.5f;
            ambient.volume = SettingsManager.Sfx * 0.25f;      // environment category follows the SFX slider
        }

        public static void Play(Sfx s)
        {
            if (Instance == null) return;
            AudioClip c;
            if (Instance.clips.TryGetValue(s, out c)) Instance.sfx.PlayOneShot(c, SettingsManager.Sfx);
        }

        public static void SetAlarm(bool on)
        {
            if (Instance == null) return;
            if (on && !Instance.alarm.isPlaying) Instance.alarm.Play();
            if (!on) Instance.alarm.Stop();
        }

        static float Sweep(float t, float f0, float f1, float T)
        {
            return Mathf.Sin(2f * Mathf.PI * (f0 * t + (f1 - f0) * t * t / (2f * T)));
        }

        static float Noise() { return UnityEngine.Random.Range(-1f, 1f); }

        static AudioClip Make(string name, float seconds, Func<float, float, float> f)
        {
            const int rate = 44100;
            int n = (int)(seconds * rate);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)rate;
                data[i] = Mathf.Clamp(f(t, t / seconds), -1f, 1f);
            }
            var c = AudioClip.Create(name, n, 1, rate, false);
            c.SetData(data, 0);
            return c;
        }

        void BuildClips()
        {
            clips[Sfx.Shift] = Make("shift", 0.6f, (t, p) => (Sweep(t, 180f, 900f, 0.6f) * 0.5f + Noise() * 0.1f) * Mathf.Pow(1f - p, 1.5f));
            clips[Sfx.Charge] = Make("charge", 0.5f, (t, p) => Sweep(t, 100f, 500f, 0.5f) * 0.4f * p);
            clips[Sfx.Jump] = Make("jump", 0.15f, (t, p) => Sweep(t, 300f, 600f, 0.15f) * 0.3f * (1f - p));
            clips[Sfx.Button] = Make("button", 0.15f, (t, p) => Mathf.Sin(2f * Mathf.PI * 880f * t) * 0.4f * (1f - p));
            clips[Sfx.Door] = Make("door", 0.9f, (t, p) => (Sweep(t, 140f, 50f, 0.9f) * 0.5f + Noise() * 0.2f) * (1f - p));
            clips[Sfx.Checkpoint] = Make("checkpoint", 0.6f, (t, p) =>
            {
                float f = p < 0.33f ? 523f : (p < 0.66f ? 659f : 784f);
                return Mathf.Sin(2f * Mathf.PI * f * t) * 0.4f * (1f - p);
            });
            clips[Sfx.Damage] = Make("damage", 0.25f, (t, p) => (Noise() * 0.5f + Mathf.Sin(2f * Mathf.PI * 120f * t) * 0.4f) * (1f - p));
            clips[Sfx.Death] = Make("death", 0.8f, (t, p) => Sweep(t, 400f, 40f, 0.8f) * 0.5f * (1f - p));
            clips[Sfx.Collect] = Make("collect", 0.3f, (t, p) => (Mathf.Sin(2f * Mathf.PI * 1000f * t) + Mathf.Sin(2f * Mathf.PI * 1500f * t)) * 0.25f * (1f - p));
            clips[Sfx.Alarm] = Make("alarm", 1.2f, (t, p) =>
            {
                float f = ((int)(t / 0.3f)) % 2 == 0 ? 600f : 800f;
                return Mathf.Sign(Mathf.Sin(2f * Mathf.PI * f * t)) * 0.18f;
            });
            clips[Sfx.Complete] = Make("complete", 1.2f, (t, p) =>
            {
                float f = p < 0.25f ? 523f : (p < 0.5f ? 659f : (p < 0.75f ? 784f : 1046f));
                return Mathf.Sin(2f * Mathf.PI * f * t) * 0.4f * (1f - p * 0.6f);
            });
            clips[Sfx.Click] = Make("click", 0.07f, (t, p) => Mathf.Sin(2f * Mathf.PI * 1200f * t) * 0.3f * (1f - p));
            clips[Sfx.Denied] = Make("denied", 0.2f, (t, p) => Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 150f * t)) * 0.2f * (1f - p));

            // real recordings win over the synthesised stand-ins
            foreach (Sfx s in Enum.GetValues(typeof(Sfx)))
            {
                var real = Resources.Load<AudioClip>("Audio/SFX/" + s);
                if (real != null) clips[s] = real;
            }
        }

        // Environment: a low facility hum (8 s loop, whole number of cycles so it loops without a click)
        AudioClip BuildAmbient()
        {
            return Make("ambient", 8f, (t, p) =>
                Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.12f
                + Mathf.Sin(2f * Mathf.PI * 90f * t) * 0.06f * (0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * t / 4f)));
        }

        // 8-second seamless ambient loop (all frequencies fit a whole number of cycles in 8 s)
        AudioClip BuildMusic()
        {
            return Make("music", 8f, (t, p) =>
            {
                float pad = Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.25f
                          + Mathf.Sin(2f * Mathf.PI * 165f * t) * 0.12f * (0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * t / 4f));
                float beat = (t * 2f) % 1f;
                float bass = Mathf.Sin(2f * Mathf.PI * 55f * t) * Mathf.Exp(-6f * beat) * 0.3f;
                return pad + bass;
            });
        }
    }
}
