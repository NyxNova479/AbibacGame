using System.Collections.Generic;
using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbibacGame.UI
{
    /// <summary>
    /// Feedback sur les élèves : après chaque semaine, un nombre flottant monte au-dessus de chaque élève
    /// dont la motivation a bougé (« +3 motiv. » en vert, « -2 motiv. » en rouge), puis s'efface.
    /// Le format vient de WeekSummary.FormatSigned (exercice 11) ; le style (.float-text) de UI/GameHud.uss.
    ///
    /// Si l'élève est sorti de la salle entre deux cours, le nombre monte au-dessus de sa table.
    /// À placer sur le même GameObject que le GameLoop, la ClassroomView et le GameHud.
    /// </summary>
    [RequireComponent(typeof(GameLoop), typeof(ClassroomView), typeof(GameHud))]
    public sealed class FeedbackDirector : MonoBehaviour
    {
        private sealed class Floater
        {
            public Label Label;
            public Vector3 WorldPosition;
            public float Age;
        }

        [Tooltip("Écart de motivation minimal pour afficher un nombre (en dessous : bruit, rien ne s'affiche).")]
        [Min(0f)] [SerializeField] private float _minDelta = 0.5f;
        [Tooltip("Durée de vie d'un nombre flottant (secondes).")]
        [Min(0.2f)] [SerializeField] private float _duration = 1.8f;
        [Tooltip("Distance parcourue vers le haut pendant sa vie (pixels du panneau).")]
        [SerializeField] private float _risePixels = 50f;
        [Tooltip("Hauteur de départ au-dessus du centre de l'élève (unités monde).")]
        [SerializeField] private float _headOffset = 0.6f;

        private readonly List<Floater> _floaters = new List<Floater>();

        private GameLoop _gameLoop;
        private ClassroomView _view;
        private GameHud _hud;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
            _view = GetComponent<ClassroomView>();
            _hud = GetComponent<GameHud>();
        }

        private void OnEnable() => _gameLoop.WeekSimulated += HandleWeekSimulated;

        private void OnDisable()
        {
            _gameLoop.WeekSimulated -= HandleWeekSimulated;
            ClearFloaters();
        }

        private void HandleWeekSimulated(IReadOnlyList<StudentWeekReport> reports)
        {
            // « Trimestre » joue 12 semaines d'un coup : on ne garde que les nombres de la dernière.
            ClearFloaters();
            if (_hud.WorldLayer == null)
            {
                return;
            }

            int count = Mathf.Min(reports.Count, _view.StudentCount);
            for (int i = 0; i < count; i++)
            {
                float delta = reports[i].MotivationDelta;
                if (_gameLoop.HasLeft(i) || Mathf.Abs(delta) < _minDelta || !TryGetHeadPosition(i, out Vector3 head))
                {
                    continue;
                }

                var label = new Label($"{WeekSummary.FormatSigned(delta)} motiv.");
                label.AddToClassList("float-text");
                label.AddToClassList(delta > 0f ? "positive" : "negative");
                label.pickingMode = PickingMode.Ignore;
                _hud.WorldLayer.Add(label);
                _floaters.Add(new Floater { Label = label, WorldPosition = head });
            }
        }

        // Au-dessus de l'élève s'il est dans la salle, sinon au-dessus de sa table.
        private bool TryGetHeadPosition(int studentIndex, out Vector3 head)
        {
            Transform root = _view.StudentRoot(studentIndex);
            if (root != null && root.gameObject.activeInHierarchy)
            {
                head = root.position + Vector3.up * _headOffset;
                return true;
            }

            if (_view.TryGetSeatPosition(studentIndex, out Vector2 seat))
            {
                head = _view.Root.TransformPoint(seat) + Vector3.up * _headOffset;
                return true;
            }

            head = default;
            return false;
        }

        // Après les déplacements de la frame, comme les bulles : position, montée et fondu.
        private void LateUpdate()
        {
            Camera camera = Camera.main;
            for (int i = _floaters.Count - 1; i >= 0; i--)
            {
                Floater floater = _floaters[i];
                floater.Age += Time.deltaTime;
                if (floater.Age >= _duration || camera == null || floater.Label.panel == null)
                {
                    floater.Label.RemoveFromHierarchy();
                    _floaters.RemoveAt(i);
                    continue;
                }

                float t = floater.Age / _duration;
                Vector2 position = RuntimePanelUtils.CameraTransformWorldToPanel(floater.Label.panel, floater.WorldPosition, camera);
                floater.Label.style.left = position.x;
                floater.Label.style.top = position.y - t * _risePixels;
                floater.Label.style.opacity = 1f - t * t; // reste net au début, s'efface vite à la fin
            }
        }

        private void ClearFloaters()
        {
            foreach (Floater floater in _floaters)
            {
                floater.Label.RemoveFromHierarchy();
            }

            _floaters.Clear();
        }
    }
}
