using System;
using System.Collections.Generic;
using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;
using UnityEngine.UIElements;
using static AbibacGame.UI.SoundSynth;

namespace AbibacGame.UI
{
    /// <summary>
    /// Bruitages du jeu, fabriqués au lancement par SoundSynth (pas de fichiers audio). Écoute les événements
    /// des autres systèmes et joue le son qui va avec : clic de bouton, choix d'action, pièces, sonnerie de cours,
    /// objectif atteint, bonne ou mauvaise réponse au quiz…
    /// Le bouton « Son » du menu pause coupe ou remet le son (mémorisé dans PlayerPrefs).
    /// À placer sur le même GameObject que le GameHud (le menu Abibac > Créer la classe d'exemple l'ajoute).
    /// </summary>
    [RequireComponent(typeof(GameHud))]
    public sealed class SoundDirector : MonoBehaviour
    {
        public enum Sound
        {
            Click,
            Select,
            Deselect,
            Refused,
            Coin,
            Gain,
            Bell,
            Fanfare,
            Pop,
            Correct,
            Wrong,
        }

        private const string MutedKey = "Abibac.SoundMuted";

        [Range(0f, 1f)] [SerializeField] private float _volume = 0.5f;
        [Tooltip("Variation de hauteur au hasard (±), pour que les sons répétés ne soient pas mécaniques.")]
        [Range(0f, 0.2f)] [SerializeField] private float _pitchVariation = 0.05f;

        private readonly Dictionary<Sound, AudioClip> _clips = new Dictionary<Sound, AudioClip>();
        private readonly List<AudioSource> _sources = new List<AudioSource>();
        private int _nextSource;

        private GameLoop _gameLoop;
        private GameHud _hud;
        private LessonDirector _lessons;
        private LifeEventPanel _events;
        private GermanQuizPanel _quiz;
        private Button _muteButton;
        private int _lastSlot = -1;
        private bool _muted;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
            _hud = GetComponent<GameHud>();
            _lessons = GetComponent<LessonDirector>();
            _events = GetComponent<LifeEventPanel>();
            _quiz = GetComponent<GermanQuizPanel>();

            for (int i = 0; i < 4; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f; // son « d'interface » : pas de position dans l'espace
                _sources.Add(source);
            }

            BuildClips();
            _muted = PlayerPrefs.GetInt(MutedKey, 0) == 1;

            _hud.Ready += HandleHudReady;
            _hud.ActionToggled += HandleActionToggled;
            _hud.ActionRefused += _ => Play(Sound.Refused);
            _hud.BudgetChanged += HandleBudgetChanged;
            _gameLoop.GoalReached += _ => Play(Sound.Fanfare);
            _gameLoop.GameEnded += outcome => Play(outcome == GameOutcome.Victory ? Sound.Fanfare : Sound.Wrong);
            if (_lessons != null)
            {
                _lessons.PlaybackChanged += HandlePlaybackChanged;
            }

            if (_events != null)
            {
                _events.Opened += () => Play(Sound.Pop);
            }

            if (_quiz != null)
            {
                _quiz.Opened += () => Play(Sound.Pop);
                _quiz.Answered += correct => Play(correct ? Sound.Correct : Sound.Wrong);
            }
        }

        public void Play(Sound sound)
        {
            if (_muted || !_clips.TryGetValue(sound, out AudioClip clip))
            {
                return;
            }

            AudioSource source = _sources[_nextSource];
            _nextSource = (_nextSource + 1) % _sources.Count;
            source.pitch = 1f + UnityEngine.Random.Range(-_pitchVariation, _pitchVariation);
            source.PlayOneShot(clip, _volume);
        }

        private void HandleHudReady()
        {
            // Clic générique sur tous les boutons, sauf ceux qui ont déjà leur propre son.
            _hud.Root.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.target is Button button && !button.ClassListContains("action-button")
                    && !button.ClassListContains("quiz-choice"))
                {
                    Play(Sound.Click);
                }
            }, TrickleDown.TrickleDown);

            _muteButton = _hud.Root.Q<Button>("sound");
            if (_muteButton != null)
            {
                _muteButton.clicked += ToggleMute;
                RefreshMuteButton();
            }
        }

        private void ToggleMute()
        {
            _muted = !_muted;
            PlayerPrefs.SetInt(MutedKey, _muted ? 1 : 0);
            RefreshMuteButton();
        }

        private void RefreshMuteButton() => _muteButton.text = _muted ? "Son : coupé" : "Son : activé";

        private void HandleActionToggled(int slot, bool selected) => Play(selected ? Sound.Select : Sound.Deselect);

        private void HandleBudgetChanged(int difference) => Play(difference > 0 ? Sound.Gain : Sound.Coin);

        // Un nouveau cours commence pendant la lecture de la semaine : sonnerie.
        private void HandlePlaybackChanged()
        {
            int slot = _lessons.CurrentSlot;
            if (slot >= 0 && slot != _lastSlot)
            {
                Play(Sound.Bell);
            }

            _lastSlot = slot;
        }

        private void BuildClips()
        {
            Add(Sound.Click, Sequence(new Note(1400f, 0.035f, 0.25f)));
            Add(Sound.Select, Sequence(new Note(660f, 0.05f, 0.35f, Wave.Triangle), new Note(990f, 0.09f, 0.35f, Wave.Triangle)));
            Add(Sound.Deselect, Sequence(new Note(660f, 0.05f, 0.3f, Wave.Triangle), new Note(440f, 0.08f, 0.3f, Wave.Triangle)));
            Add(Sound.Refused, Sequence(new Note(180f, 0.18f, 0.3f, Wave.Square, 120f)));
            Add(Sound.Coin, Sequence(new Note(988f, 0.05f, 0.25f), new Note(1319f, 0.22f, 0.25f)));
            Add(Sound.Gain, Sequence(
                new Note(523f, 0.06f, 0.3f, Wave.Triangle), new Note(659f, 0.06f, 0.3f, Wave.Triangle),
                new Note(784f, 0.06f, 0.3f, Wave.Triangle), new Note(1047f, 0.2f, 0.3f, Wave.Triangle)));
            // Sonnerie : deux sinus (fondamentale + harmonique) qui résonnent.
            Add(Sound.Bell, Mix(
                Sequence(new Note(880f, 0.7f, 0.35f, Wave.Sine)),
                Sequence(new Note(2217f, 0.5f, 0.12f, Wave.Sine))));
            Add(Sound.Fanfare, Sequence(
                new Note(523f, 0.1f, 0.22f), new Note(659f, 0.1f, 0.22f), new Note(784f, 0.1f, 0.22f),
                new Note(1047f, 0.4f, 0.22f)));
            Add(Sound.Pop, Sequence(new Note(400f, 0.09f, 0.4f, Wave.Sine, 900f)));
            Add(Sound.Correct, Sequence(new Note(784f, 0.08f, 0.3f, Wave.Triangle), new Note(1047f, 0.25f, 0.3f, Wave.Triangle)));
            Add(Sound.Wrong, Sequence(new Note(330f, 0.12f, 0.3f, Wave.Triangle), new Note(220f, 0.25f, 0.3f, Wave.Triangle)));
        }

        private void Add(Sound sound, float[] samples)
        {
            AudioClip clip = AudioClip.Create(sound.ToString(), samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            _clips[sound] = clip;
        }
    }
}
