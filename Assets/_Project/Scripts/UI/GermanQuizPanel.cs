using System.Collections.Generic;
using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbibacGame.UI
{
    /// <summary>
    /// Mini-exercice d'allemand (étape 7) : le bouton « Quiz d'allemand » de la barre du haut ouvre une question
    /// à trous, trois propositions. Une question par semaine, facultative. Bonne réponse : les cours de la
    /// semaine sont plus efficaces (GameLoop.GrantQuizBonus). Mauvaise réponse : pas de pénalité, juste
    /// l'explication. Les questions sont tirées sans répétition (ShuffleBag).
    /// À placer sur le même GameObject que le GameHud (le menu Abibac > Créer la classe d'exemple l'ajoute).
    /// </summary>
    [RequireComponent(typeof(GameHud))]
    public sealed class GermanQuizPanel : MonoBehaviour
    {
        [Tooltip("Banque de questions (Data/Quiz). Le menu Abibac > Créer la classe d'exemple la branche.")]
        [SerializeField] private GermanQuizDefinition _quiz;
        [Tooltip("Graine du tirage (0 = différente à chaque partie).")]
        [SerializeField] private int _seed;

        private GameLoop _gameLoop;
        private GameHud _hud;
        private LessonDirector _lessons;
        private readonly List<GermanQuestion> _questions = new List<GermanQuestion>();
        private ShuffleBag _bag;

        private Button _button;
        private VisualElement _overlay;
        private bool _doneThisWeek;
        private bool _answered;

        /// <summary>La carte du quiz vient de s'ouvrir.</summary>
        public event System.Action Opened;

        /// <summary>Le joueur a répondu : vrai si c'est juste.</summary>
        public event System.Action<bool> Answered;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
            _hud = GetComponent<GameHud>();
            _lessons = GetComponent<LessonDirector>();

            if (_quiz != null)
            {
                foreach (GermanQuestion question in _quiz.Questions)
                {
                    if (question != null && question.IsValid)
                    {
                        _questions.Add(question);
                    }
                }
            }

            if (_questions.Count > 0)
            {
                _bag = new ShuffleBag(_questions.Count, _seed != 0 ? new System.Random(_seed) : new System.Random());
            }

            _hud.Ready += HandleHudReady;
            _gameLoop.WeekSimulated += HandleWeekSimulated;
        }

        private void OnDestroy()
        {
            if (_hud != null)
            {
                _hud.Ready -= HandleHudReady;
            }

            if (_gameLoop != null)
            {
                _gameLoop.WeekSimulated -= HandleWeekSimulated;
            }
        }

        private void HandleHudReady()
        {
            _button = _hud.Root.Q<Button>("quiz");
            if (_button == null)
            {
                return;
            }

            if (_bag == null)
            {
                _button.style.display = DisplayStyle.None; // pas de questions : pas de bouton
                return;
            }

            _button.clicked += Open;
        }

        // Nouvelle semaine : nouvelle question disponible.
        private void HandleWeekSimulated(IReadOnlyList<StudentWeekReport> reports)
        {
            _doneThisWeek = false;
        }

        private void Update()
        {
            if (_button == null || _bag == null)
            {
                return;
            }

            bool playing = _lessons != null && _lessons.IsPlayingWeek;
            _button.SetEnabled(!_doneThisWeek && !playing && !_gameLoop.IsGameOver && _overlay == null);
            _button.text = _doneThisWeek ? "Quiz ✓" : "Quiz d'allemand";
            _button.EnableInClassList("quiz-done", _doneThisWeek && _gameLoop.QuizBonusActive);
        }

        private void Open()
        {
            if (_overlay != null || _doneThisWeek || _bag == null)
            {
                return;
            }

            GermanQuestion question = _questions[_bag.Next()];
            _answered = false;

            _overlay = new VisualElement();
            _overlay.AddToClassList("overlay");
            _overlay.AddToClassList("event-overlay");
            var card = new VisualElement();
            card.AddToClassList("menu-card");
            card.AddToClassList("event-card");
            _overlay.Add(card);

            var kicker = new Label($"Mini-exercice d'allemand · bonne réponse = cours +{_gameLoop.QuizBonus * 100f:0} % cette semaine");
            kicker.AddToClassList("event-kicker");
            var prompt = new Label(question.Prompt);
            prompt.AddToClassList("quiz-prompt");
            card.Add(kicker);
            card.Add(prompt);

            if (!string.IsNullOrWhiteSpace(question.Hint))
            {
                var hintZone = new VisualElement();
                hintZone.AddToClassList("quiz-hint-label");
                hintZone.Add(new Label("Indice (survole-moi)"));
                var hint = new Label(question.Hint);
                hint.AddToClassList("quiz-hint");
                hintZone.Add(hint);
                card.Add(hintZone);
            }

            var buttons = new List<Button>();
            var explanation = new Label();
            explanation.AddToClassList("event-text");
            explanation.style.display = DisplayStyle.None;

            for (int i = 0; i < question.Choices.Length; i++)
            {
                int choice = i; // copie locale pour la lambda
                var button = new Button(() => Answer(question, choice, buttons, explanation, card))
                {
                    text = question.Choices[i],
                };
                button.AddToClassList("event-choice");
                button.AddToClassList("quiz-choice");
                buttons.Add(button);
                card.Add(button);
            }

            card.Add(explanation);
            var later = new Button(Close) { text = "Plus tard" };
            later.AddToClassList("menu-button");
            later.name = "quiz-close";
            card.Add(later);

            // Inséré juste avant les menus : la pause (Échap) reste dessinée par-dessus.
            VisualElement root = _hud.Root;
            VisualElement pauseMenu = root.Q<VisualElement>("pause-menu");
            int insertAt = pauseMenu != null && pauseMenu.parent == root ? root.IndexOf(pauseMenu) : root.childCount;
            root.Insert(insertAt, _overlay);
            UiJuice.PopIn(card);
            Opened?.Invoke();
        }

        private void Answer(GermanQuestion question, int choice, List<Button> buttons, Label explanation, VisualElement card)
        {
            if (_answered)
            {
                return;
            }

            _answered = true;
            _doneThisWeek = true;
            bool correct = choice == question.CorrectIndex;
            buttons[question.CorrectIndex].AddToClassList("correct");
            if (!correct)
            {
                buttons[choice].AddToClassList("wrong");
            }

            explanation.text = (correct ? "Richtig! " : "Leider falsch… ") + question.Explanation;
            explanation.style.display = DisplayStyle.Flex;
            Answered?.Invoke(correct);
            if (!correct)
            {
                UiJuice.Shake(buttons[choice]);
            }

            var close = card.Q<Button>("quiz-close");
            close.text = "Continuer";
            close.AddToClassList("primary");

            if (correct)
            {
                _gameLoop.GrantQuizBonus();
                _hud.ShowToast($"Richtig! Cours +{_gameLoop.QuizBonus * 100f:0} % cette semaine.", 4f);
            }
        }

        private void Close()
        {
            _overlay?.RemoveFromHierarchy();
            _overlay = null;
        }
    }
}
