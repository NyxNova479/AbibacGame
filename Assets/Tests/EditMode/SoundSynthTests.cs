using AbibacGame.UI;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests du synthétiseur de bruitages (écrit par Claude).</summary>
    [Category("Juice")]
    public class SoundSynthTests
    {
        [Test]
        public void Sequence_LengthIsSumOfDurations()
        {
            float[] samples = SoundSynth.Sequence(
                new SoundSynth.Note(440f, 0.1f),
                new SoundSynth.Note(880f, 0.2f));

            Assert.That(samples.Length, Is.EqualTo((int)(0.1f * SoundSynth.SampleRate) + (int)(0.2f * SoundSynth.SampleRate)));
        }

        [Test]
        public void Mix_StaysInRange()
        {
            float[] loud = SoundSynth.Sequence(new SoundSynth.Note(440f, 0.1f, 1f));
            float[] mixed = SoundSynth.Mix(loud, loud, loud);

            foreach (float sample in mixed)
            {
                Assert.That(sample, Is.InRange(-1f, 1f));
            }
        }

        [Test]
        public void Note_StartsSilent_NoClick()
        {
            float[] samples = SoundSynth.Sequence(new SoundSynth.Note(440f, 0.1f, 1f));
            Assert.That(samples[0], Is.EqualTo(0f).Within(0.001f));
        }
    }
}
