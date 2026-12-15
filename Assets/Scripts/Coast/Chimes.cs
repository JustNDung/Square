using UnityEngine;

namespace Square.Coast
{
    public static class Chimes
    {
        static AudioSource source;
        static AudioClip[] clips;
        public static bool Enabled => PlayerPrefs.GetInt("coast.sound", 1) == 1;
        public static bool Motion => PlayerPrefs.GetInt("coast.motion", 1) == 1;

        public static void Init(GameObject host)
        {
            source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            float[] tones = { 165, 392, 523, 659, 784, 880, 1046, 1318, 1568 };
            clips = new AudioClip[tones.Length];
            for (int i = 0; i < clips.Length; i++)
            {
                const int rate = 24000;
                var samples = new float[i < 2 ? 2800 : 6300];
                for (int j = 0; j < samples.Length; j++)
                {
                    float t = j / (float)rate;
                    float phase = 2 * Mathf.PI * tones[i] * t;
                    float decay = Mathf.Pow(1f - j / (float)samples.Length, 3);
                    samples[j] = .24f * decay * Mathf.Min(1, 230*t) * (Mathf.Sin(phase) + .18f*Mathf.Sin(2*phase));
                }
                clips[i] = AudioClip.Create("Bell " + i, samples.Length, 1, rate, false);
                clips[i].SetData(samples, 0);
            }
        }

        public static void Play(int note)
        {
            if (Enabled && source) source.PlayOneShot(clips[note]);
        }
    }
}
