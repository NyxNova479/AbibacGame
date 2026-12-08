using System.Collections.Generic;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Bulles de dialogue : de temps en temps, un élève présent ou le prof en cours dit une petite réplique
    /// en allemand (« Mist, mein Stift! »). Survoler la bulle avec la souris montre la traduction.
    /// Les répliques viennent d'un BarkLibrary ; BarkPicker (exercice 9) évite les répétitions.
    ///
    /// Affichage en IMGUI pour l'instant (comme les autres panneaux) : il passera en UI Toolkit avec le reste.
    /// À placer sur le même GameObject que le GameLoop, la ClassroomView et le LessonDirector.
    /// </summary>
    [RequireComponent(typeof(ClassroomView), typeof(LessonDirector))]
    public sealed class BarkDirector : MonoBehaviour
    {
        private sealed class Bubble
        {
            public Transform Speaker;
            public BarkLine Line;
            public float TimeLeft;
        }

        [SerializeField] private BarkLibrary _library;
        [Tooltip("Délai aléatoire entre deux bulles (secondes).")]
        [SerializeField] private Vector2 _delayRange = new Vector2(2.5f, 6f);
        [Tooltip("Durée d'affichage d'une bulle (secondes).")]
        [Min(0.5f)] [SerializeField] private float _bubbleDuration = 3.5f;
        [Tooltip("Probabilité que ce soit le prof qui parle, s'il est dans la salle.")]
        [Range(0f, 1f)] [SerializeField] private float _teacherChance = 0.35f;
        [Tooltip("Nombre de dernières répliques à ne pas répéter.")]
        [Min(0)] [SerializeField] private int _noRepeatWindow = 3;
        [SerializeField] private float _bubbleMaxWidth = 220f;

        private readonly List<Bubble> _bubbles = new List<Bubble>();
        private readonly System.Random _random = new System.Random();

        private ClassroomView _view;
        private LessonDirector _lessons;
        private List<BarkLine> _studentLines;
        private List<BarkLine> _teacherLines;
        private BarkPicker _studentPicker;
        private BarkPicker _teacherPicker;
        private float _nextBarkIn;
        private GUIStyle _bubbleStyle;
        private GUIStyle _translationStyle;

        private void Awake()
        {
            _view = GetComponent<ClassroomView>();
            _lessons = GetComponent<LessonDirector>();

            if (_library == null)
            {
                Debug.LogWarning("BarkDirector : aucune bibliothèque de répliques (Data/Barks).", this);
                enabled = false;
                return;
            }

            _studentLines = _library.LinesFor(BarkSpeaker.Student);
            _teacherLines = _library.LinesFor(BarkSpeaker.Teacher);
            _studentPicker = _studentLines.Count > 0 ? new BarkPicker(_studentLines.Count, _noRepeatWindow, _random) : null;
            _teacherPicker = _teacherLines.Count > 0 ? new BarkPicker(_teacherLines.Count, _noRepeatWindow, _random) : null;
            _nextBarkIn = RandomDelay();
        }

        private void Update()
        {
            for (int i = _bubbles.Count - 1; i >= 0; i--)
            {
                _bubbles[i].TimeLeft -= Time.deltaTime;
                if (_bubbles[i].TimeLeft <= 0f || _bubbles[i].Speaker == null || !_bubbles[i].Speaker.gameObject.activeInHierarchy)
                {
                    _bubbles.RemoveAt(i);
                }
            }

            _nextBarkIn -= Time.deltaTime;
            if (_nextBarkIn <= 0f)
            {
                TryBark();
                _nextBarkIn = RandomDelay();
            }
        }

        private void TryBark()
        {
            Transform teacher = _lessons.TeacherInRoom;
            bool teacherSpeaks = teacher != null && _teacherPicker != null && _random.NextDouble() < _teacherChance;

            if (teacherSpeaks)
            {
                Say(teacher, _teacherLines[_teacherPicker.PickIndex()]);
                return;
            }

            Transform student = RandomPresentStudent();
            if (student != null && _studentPicker != null)
            {
                Say(student, _studentLines[_studentPicker.PickIndex()]);
            }
        }

        private Transform RandomPresentStudent()
        {
            var present = new List<Transform>();
            for (int i = 0; i < _view.StudentCount; i++)
            {
                Transform root = _view.StudentRoot(i); // null si l'élève n'a pas de place ; inactif s'il est sorti
                if (root != null && root.gameObject.activeInHierarchy && !IsSpeaking(root))
                {
                    present.Add(root);
                }
            }

            return present.Count > 0 ? present[_random.Next(present.Count)] : null;
        }

        private bool IsSpeaking(Transform speaker)
        {
            foreach (Bubble bubble in _bubbles)
            {
                if (bubble.Speaker == speaker)
                {
                    return true;
                }
            }

            return false;
        }

        private void Say(Transform speaker, BarkLine line)
        {
            _bubbles.Add(new Bubble { Speaker = speaker, Line = line, TimeLeft = _bubbleDuration });
        }

        private float RandomDelay() => Mathf.Lerp(_delayRange.x, _delayRange.y, (float)_random.NextDouble());

        private void OnGUI()
        {
            Camera camera = Camera.main;
            if (camera == null || _bubbles.Count == 0)
            {
                return;
            }

            _bubbleStyle ??= new GUIStyle(GUI.skin.box) { wordWrap = true, fontSize = 13, alignment = TextAnchor.MiddleCenter };
            _translationStyle ??= new GUIStyle(GUI.skin.box) { wordWrap = true, fontSize = 12, fontStyle = FontStyle.Italic };

            foreach (Bubble bubble in _bubbles)
            {
                // Monde → écran : au-dessus de la tête. En IMGUI, y = 0 est EN HAUT de l'écran, d'où Screen.height − y.
                Vector3 screen = camera.WorldToScreenPoint(bubble.Speaker.position + Vector3.up * 0.7f);
                var content = new GUIContent(bubble.Line.German);
                float width = Mathf.Min(_bubbleMaxWidth, _bubbleStyle.CalcSize(content).x + 12f);
                float height = _bubbleStyle.CalcHeight(content, width);
                var rect = new Rect(screen.x - width / 2f, Screen.height - screen.y - height, width, height);
                GUI.Box(rect, content, _bubbleStyle);

                // Survol : la traduction apparaît juste en dessous.
                if (rect.Contains(Event.current.mousePosition))
                {
                    var translation = new GUIContent(bubble.Line.French);
                    float translationHeight = _translationStyle.CalcHeight(translation, width);
                    GUI.Box(new Rect(rect.x, rect.yMax + 2f, width, translationHeight), translation, _translationStyle);
                }
            }
        }
    }
}
