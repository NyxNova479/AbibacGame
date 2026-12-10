using System;
using System.Collections.Generic;

namespace AbibacGame.UI
{
    /// <summary>
    /// Synthétiseur « chiptune » minuscule : fabrique les échantillons des bruitages par le calcul, sans fichier
    /// audio (Git LFS est bloqué pour Claude, et c'est assez pour un proto). Chaque son est une suite de notes :
    /// une forme d'onde (carré, triangle, sinus), une fréquence qui peut glisser, une enveloppe attaque/déclin.
    /// Classe C# pure : SoundDirector transforme ces tableaux en AudioClip.
    /// </summary>
    public static class SoundSynth
    {
        public const int SampleRate = 44100;

        public enum Wave
        {
            Square,
            Triangle,
            Sine,
        }

        /// <summary>Une note : fréquence de départ et d'arrivée (glissando), durée en secondes, volume 0–1.</summary>
        public readonly struct Note
        {
            public Note(float frequency, float duration, float volume = 0.5f, Wave wave = Wave.Square, float endFrequency = -1f)
            {
                Frequency = frequency;
                EndFrequency = endFrequency > 0f ? endFrequency : frequency;
                Duration = duration;
                Volume = volume;
                Wave = wave;
            }

            public float Frequency { get; }
            public float EndFrequency { get; }
            public float Duration { get; }
            public float Volume { get; }
            public Wave Wave { get; }
        }

        /// <summary>Joue les notes l'une après l'autre. Les échantillons restent dans [-1, 1].</summary>
        public static float[] Sequence(params Note[] notes)
        {
            var samples = new List<float>();
            foreach (Note note in notes)
            {
                AppendNote(samples, note);
            }

            return samples.ToArray();
        }

        /// <summary>Superpose plusieurs sons (accord, cloche…) ; le résultat a la longueur du plus long.</summary>
        public static float[] Mix(params float[][] layers)
        {
            int length = 0;
            foreach (float[] layer in layers)
            {
                length = Math.Max(length, layer.Length);
            }

            var result = new float[length];
            foreach (float[] layer in layers)
            {
                for (int i = 0; i < layer.Length; i++)
                {
                    result[i] += layer[i];
                }
            }

            for (int i = 0; i < length; i++)
            {
                result[i] = Math.Clamp(result[i], -1f, 1f);
            }

            return result;
        }

        private static void AppendNote(List<float> samples, Note note)
        {
            int count = Math.Max(1, (int)(note.Duration * SampleRate));
            int attack = Math.Min(count / 4, (int)(0.004f * SampleRate)); // 4 ms : évite le « clic » au début
            double phase = 0d;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float frequency = note.Frequency + (note.EndFrequency - note.Frequency) * t;
                phase += frequency / SampleRate;
                phase -= Math.Floor(phase);

                float value = note.Wave switch
                {
                    Wave.Square => phase < 0.5d ? 1f : -1f,
                    Wave.Triangle => (float)(4d * Math.Abs(phase - 0.5d) - 1d),
                    _ => (float)Math.Sin(phase * 2d * Math.PI),
                };

                float envelope = i < attack ? (float)i / attack : (1f - t) * (1f - t); // déclin rapide
                samples.Add(Math.Clamp(value * envelope * note.Volume, -1f, 1f));
            }
        }
    }
}
