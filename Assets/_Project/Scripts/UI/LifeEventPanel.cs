using System.Collections.Generic;
using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbibacGame.UI
{
    /// <summary>
    /// Événements de vie (étape 7) : après certaines semaines, une carte s'ouvre au milieu de l'écran
    /// (« Tom a raté son bus… ») avec deux ou trois réactions possibles. Le choix coûte ou rapporte des euros
    /// et change les jauges de l'élève concerné ou de toute la classe (GameLoop.ApplyEventChoice).
    ///
    /// Tirage : à chaque fin de semaine, une chance sur _chancePerWeek ; puis un événement au hasard, pondéré
    /// par son Weight (WeightedRandom), parmi ceux dont l'objectif requis est atteint. Le même événement
    /// ne tombe pas deux fois de suite.
    ///
    /// La carte attend que les cours à l'écran soient finis et qu'aucun menu ne soit ouvert.
    /// À placer sur le même GameObject que le GameHud (le menu Abibac > Créer la classe d'exemple l'ajoute).
    /// </summary>
    [RequireComponent(typeof(GameHud))]
    public sealed class LifeEventPanel : MonoBehaviour
    {
        [Tooltip("Événements possibles (Data/Events). Le menu Abibac > Créer la classe d'exemple les remplit.")]
        [SerializeField] private List<LifeEventDefinition> _events = new List<LifeEventDefinition>();
        [Tooltip("Probabilité qu'un événement arrive à la fin d'une semaine.")]
        [Range(0f, 1f)] [SerializeField] private float _chancePerWeek = 0.4f;
        [Tooltip("Délai (secondes) entre la fin de la semaine et l'ouverture de la carte, le temps de lire le bilan.")]
        [Min(0f)] [SerializeField] private float _delay = 1.2f;
        [Tooltip("Graine du tirage (0 = différente à chaque partie).")]
        [SerializeField] private int _seed;

        private GameLoop _gameLoop;
        private GameHud _hud;
        private GameMenus _menus;
        private LessonDirector _lessons;
        private System.Random _random;

        private bool _pending;
        private float _waitLeft;
        private LifeEventDefinition _last;
        private VisualElement _overlay;

        /// <summary>Une carte d'événement vient de s'ouvrir (son, effets).</summary>
        public event System.Action Opened;

        /// <summary>Vrai tant qu'une carte d'événement est ouverte.</summary>
        public bool IsOpen => _overlay != null;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
            _hud = GetComponent<GameHud>();
            _menus = GetComponent<GameMenus>();
            _lessons = GetComponent<LessonDirector>();
            _random = _seed != 0 ? new System.Random(_seed) : new System.Random();
        }

        private void OnEnable()
        {
            if (_gameLoop != null)
            {
                _gameLoop.WeekSimulated += HandleWeekSimulated;
            }
        }

        private void OnDisable()
        {
            if (_gameLoop != null)
            {
                _gameLoop.WeekSimulated -= HandleWeekSimulated;
            }
        }

        // On ne tire pas ici : « Trimestre ▶▶ » enchaîne 12 semaines d'un coup, une seule carte suffit.
        private void HandleWeekSimulated(IReadOnlyList<StudentWeekReport> reports)
        {
            _pending = true;
            _waitLeft = _delay;
        }

        private void Update()
        {
            if (!_pending || IsOpen || _hud.Root == null)
            {
                return;
            }

            bool busy = _gameLoop.IsGameOver
                        || (_menus != null && _menus.IsInMenu)
                        || (_lessons != null && _lessons.IsPlayingWeek);
            if (busy)
            {
                return;
            }

            _waitLeft -= Time.deltaTime;
            if (_waitLeft > 0f)
            {
                return;
            }

            _pending = false;
            if (_random.NextDouble() < _chancePerWeek)
            {
                TryOpenRandomEvent();
            }
        }

        // Ouvre un événement précis (utile pour tester depuis un autre script). Faux s'il ne peut pas arriver.
        public bool Open(LifeEventDefinition definition)
        {
            if (definition == null || IsOpen || definition.Choices.Count == 0)
            {
                return false;
            }

            int student = -1;
            if (definition.Target == EventTarget.OneStudent)
            {
                student = PickPresentStudent();
                if (student < 0)
                {
                    return false;
                }
            }

            _last = definition;
            ShowCard(definition, student);
            return true;
        }

        private void TryOpenRandomEvent()
        {
            var candidates = new List<LifeEventDefinition>();
            var weights = new List<float>();
            foreach (LifeEventDefinition definition in _events)
            {
                if (definition == null || definition == _last || definition.Choices.Count == 0
                    || !_gameLoop.IsGoalReached(definition.RequiredGoal))
                {
                    continue;
                }

                candidates.Add(definition);
                weights.Add(definition.Weight);
            }

            int index = WeightedRandom.PickIndex(weights, _random);
            if (index >= 0)
            {
                Open(candidates[index]);
            }
        }

        private int PickPresentStudent()
        {
            var present = new List<int>();
            for (int i = 0; i < _gameLoop.Students.Count; i++)
            {
                if (!_gameLoop.HasLeft(i))
                {
                    present.Add(i);
                }
            }

            return present.Count > 0 ? present[_random.Next(present.Count)] : -1;
        }

        // ----- Carte -----

        private void ShowCard(LifeEventDefinition definition, int student)
        {
            string studentName = student >= 0 ? _gameLoop.Students[student].Name : "";

            _overlay = new VisualElement();
            _overlay.AddToClassList("overlay");
            _overlay.AddToClassList("event-overlay");
            var card = new VisualElement();
            card.AddToClassList("menu-card");
            card.AddToClassList("event-card");
            _overlay.Add(card);

            var kicker = new Label(student >= 0 ? $"Événement · {studentName}" : "Événement · toute la classe");
            kicker.AddToClassList("event-kicker");
            var title = new Label(definition.Title);
            title.AddToClassList("menu-title");
            var text = new Label(Fill(definition.Text, studentName));
            text.AddToClassList("event-text");
            card.Add(kicker);
            card.Add(title);
            card.Add(text);

            foreach (LifeEventChoice choice in definition.Choices)
            {
                LifeEventChoice captured = choice; // copie locale pour la lambda
                var button = new Button(() => Choose(card, captured, student, studentName))
                {
                    text = choice.Label + CostSuffix(choice.EuroCost),
                    tooltip = EffectSummary(choice, student >= 0),
                };
                button.AddToClassList("event-choice");
                button.SetEnabled(choice.EuroCost <= 0 || _gameLoop.Budget.Euros >= choice.EuroCost);
                card.Add(button);
            }

            // Inséré juste avant les menus : la pause (Échap) reste dessinée par-dessus la carte.
            VisualElement root = _hud.Root;
            VisualElement pauseMenu = root.Q<VisualElement>("pause-menu");
            int insertAt = pauseMenu != null && pauseMenu.parent == root ? root.IndexOf(pauseMenu) : root.childCount;
            root.Insert(insertAt, _overlay);
            UiJuice.PopIn(card);
            Opened?.Invoke();
        }

        private void Choose(VisualElement card, LifeEventChoice choice, int student, string studentName)
        {
            if (!_gameLoop.ApplyEventChoice(choice, student))
            {
                return; // pas assez d'argent : le bouton aurait dû être grisé, on ne ferme pas
            }

            // Deuxième écran : ce qui s'est passé, ce que ça a changé, et « Continuer ».
            card.Clear();
            var title = new Label(choice.Label);
            title.AddToClassList("menu-title");
            card.Add(title);
            if (!string.IsNullOrWhiteSpace(choice.Outcome))
            {
                var outcome = new Label(Fill(choice.Outcome, studentName));
                outcome.AddToClassList("event-text");
                card.Add(outcome);
            }

            string effects = EffectSummary(choice, student >= 0);
            if (effects.Length > 0)
            {
                var summary = new Label(effects);
                summary.AddToClassList("event-effects");
                card.Add(summary);
            }

            var close = new Button(Close) { text = "Continuer" };
            close.AddToClassList("primary");
            close.AddToClassList("menu-button");
            card.Add(close);
        }

        private void Close()
        {
            _overlay?.RemoveFromHierarchy();
            _overlay = null;
        }

        private static string Fill(string text, string studentName) =>
            string.IsNullOrEmpty(text) ? "" : text.Replace("{eleve}", studentName);

        private static string CostSuffix(int euroCost) => euroCost switch
        {
            > 0 => $"  (−{euroCost} €)",
            < 0 => $"  (+{-euroCost} €)",
            _ => "",
        };

        // « Toute la classe : compétence +5, stress −5 · −50 € »
        private static string EffectSummary(LifeEventChoice choice, bool oneStudent)
        {
            var parts = new List<string>();
            AddPart(parts, "compétence", choice.CompetenceDelta);
            AddPart(parts, "autonomie", choice.AutonomyDelta);
            AddPart(parts, "appartenance", choice.BelongingDelta);
            AddPart(parts, "énergie", choice.EnergyDelta);
            AddPart(parts, "stress", choice.StressDelta);

            string text = parts.Count > 0 ? $"{(oneStudent ? "Élève" : "Toute la classe")} : {string.Join(", ", parts)}" : "";
            if (choice.EuroCost != 0)
            {
                string money = choice.EuroCost > 0 ? $"−{choice.EuroCost} €" : $"+{-choice.EuroCost} €";
                text = text.Length > 0 ? $"{text} · {money}" : money;
            }

            return text;
        }

        private static void AddPart(List<string> parts, string label, float delta)
        {
            if (Mathf.Approximately(delta, 0f))
            {
                return;
            }

            parts.Add(delta > 0f ? $"{label} +{delta:0.#}" : $"{label} −{-delta:0.#}");
        }
    }
}
