using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbibacGame.UI
{
    /// <summary>
    /// Bulles de dialogue : de temps en temps, un élève présent ou le prof en cours dit une petite réplique
    /// en allemand (« Mist, mein Stift! »). Survoler la bulle avec la souris montre la traduction.
    /// Les répliques viennent d'un BarkLibrary ; BarkPicker (exercice 9) évite les répétitions.
    ///
    /// Affichage en UI Toolkit, dans le calque « world » du GameHud (style .bubble dans UI/GameHud.uss) :
    /// chaque frame, on convertit la position de la tête (monde) en position dans le panneau.
    /// La traduction apparaît au survol grâce au sélecteur USS « .bubble:hover .bubble-translation ».
    /// À placer sur le même GameObject que le GameLoop, la ClassroomView, le LessonDirector et le GameHud.
    /// </summary>
    [RequireComponent(typeof(ClassroomView), typeof(LessonDirector))]
    public sealed class BarkDirector : MonoBehaviour
    {
        private sealed class Bubble
        {
            public Transform Speaker;
            public VisualElement Element; // null si le HUD n'est pas là : la bulle existe sans être affichée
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
        [Tooltip("Hauteur de la pointe de la bulle au-dessus du centre de la personne (unités monde).")]
        [SerializeField] private float _headOffset = 0.6f;

        private readonly List<Bubble> _bubbles = new List<Bubble>();
        private readonly System.Random _random = new System.Random();

        private ClassroomView _view;
        private LessonDirector _lessons;
        private List<BarkLine> _studentLines;
        private List<BarkLine> _teacherLines;
        private BarkPicker _studentPicker;
        private BarkPicker _teacherPicker;
        private GameHud _hud;
        private float _nextBarkIn;

        private void Awake()
        {
            _view = GetComponent<ClassroomView>();
            _lessons = GetComponent<LessonDirector>();
            _hud = GetComponent<GameHud>();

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
                    _bubbles[i].Element?.RemoveFromHierarchy();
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
                Say(teacher, _teacherLines[_teacherPicker.PickIndex()], isTeacher: true);
                return;
            }

            Transform student = RandomPresentStudent();
            if (student != null && _studentPicker != null)
            {
                Say(student, _studentLines[_studentPicker.PickIndex()], isTeacher: false);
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

        private void Say(Transform speaker, BarkLine line, bool isTeacher)
        {
            _bubbles.Add(new Bubble { Speaker = speaker, Element = CreateElement(line, isTeacher), TimeLeft = _bubbleDuration });
        }

        // Une bulle = un cadre (.bubble) avec la réplique en allemand et sa traduction (cachée hors survol).
        private VisualElement CreateElement(BarkLine line, bool isTeacher)
        {
            VisualElement layer = _hud != null ? _hud.WorldLayer : null;
            if (layer == null)
            {
                return null;
            }

            var bubble = new VisualElement();
            bubble.AddToClassList("bubble");
            bubble.EnableInClassList("teacher", isTeacher);

            var german = new Label(line.German);
            german.AddToClassList("bubble-text");
            bubble.Add(german);

            var french = new Label(line.French);
            french.AddToClassList("bubble-translation");
            bubble.Add(french);

            layer.Add(bubble);
            return bubble;
        }

        private float RandomDelay() => Mathf.Lerp(_delayRange.x, _delayRange.y, (float)_random.NextDouble());

        // Après les déplacements de la frame (LessonDirector, caméra) : la bulle suit la tête sans retard.
        private void LateUpdate()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            foreach (Bubble bubble in _bubbles)
            {
                if (bubble.Element?.panel == null)
                {
                    continue;
                }

                // Monde → panneau UI Toolkit (origine en haut à gauche, unités du panneau mis à l'échelle).
                // Le translate -50% -100% du USS ancre la bulle par le milieu de son bord bas.
                Vector3 head = bubble.Speaker.position + Vector3.up * _headOffset;
                Vector2 position = RuntimePanelUtils.CameraTransformWorldToPanel(bubble.Element.panel, head, camera);
                bubble.Element.style.left = position.x;
                bubble.Element.style.top = position.y;
            }
        }
    }
}
