using System.Collections.Generic;
using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Vue top-down de la salle de classe, en placeholders « pixel art » : un carré par table,
    /// un carré par élève coloré selon sa motivation (MotivationPalette), un petit marqueur rouge
    /// au-dessus des élèves qui décrochent. Le tableau est en haut, la rangée 0 juste en dessous.
    ///
    /// Séparation vue / simulation : cette classe ne fait que LIRE le GameLoop (élèves, plan de classe)
    /// et se redessine quand une semaine est simulée. Elle ne modifie jamais l'état des élèves.
    ///
    /// Les sprites sont générés au lancement (texture blanche 1×1 teintée) : pas d'asset à créer.
    /// On les remplacera par de vrais sprites pixel art plus tard sans toucher au reste.
    /// À placer sur le même GameObject que le GameLoop.
    /// </summary>
    [RequireComponent(typeof(GameLoop))]
    public sealed class ClassroomView : MonoBehaviour
    {
        [Header("Disposition (unités monde)")]
        [Tooltip("Distance entre deux tables, en unités monde.")]
        [Min(0.5f)] [SerializeField] private float _seatSpacing = 1.5f;
        [SerializeField] private Vector2 _deskSize = new Vector2(1.1f, 0.7f);
        [SerializeField] private Vector2 _studentSize = new Vector2(0.5f, 0.5f);
        [Tooltip("Marge autour de la salle quand la caméra la cadre.")]
        [Min(0f)] [SerializeField] private float _cameraMargin = 1f;
        [Tooltip("Caméra à cadrer. Vide : Camera.main.")]
        [SerializeField] private Camera _camera;

        [Header("Couleurs")]
        [SerializeField] private Color _floorColor = new Color(0.86f, 0.80f, 0.68f);
        [SerializeField] private Color _deskColor = new Color(0.55f, 0.38f, 0.24f);
        [SerializeField] private Color _boardColor = new Color(0.18f, 0.32f, 0.24f);
        [SerializeField] private Color _teacherDeskColor = new Color(0.42f, 0.27f, 0.16f);
        [SerializeField] private Color _lowMotivation = new Color(0.90f, 0.25f, 0.25f);
        [SerializeField] private Color _midMotivation = new Color(0.95f, 0.80f, 0.25f);
        [SerializeField] private Color _highMotivation = new Color(0.30f, 0.80f, 0.40f);
        [SerializeField] private Color _atRiskMarkerColor = Color.red;

        // Ordre d'affichage : le sol tout au fond, les élèves et marqueurs devant.
        private const int FloorOrder = 0;
        private const int FurnitureOrder = 1;
        private const int StudentOrder = 2;
        private const int MarkerOrder = 3;

        // Profondeur de l'avant de la salle (bureau du prof + tableau), en nombre de rangées.
        private const float FrontRows = 1.5f;

        private readonly List<SpriteRenderer> _studentRenderers = new List<SpriteRenderer>();
        private readonly List<GameObject> _atRiskMarkers = new List<GameObject>();

        private GameLoop _gameLoop;
        private Texture2D _texture;
        private Sprite _sprite;
        private Transform _root;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
            CreatePixelSprite();
        }

        // Start : le GameLoop a créé élèves et plan de classe dans son Awake (voir SimulationDebugPanel).
        private void Start()
        {
            BuildRoom();
            Refresh();
            FrameCamera();
            _gameLoop.WeekSimulated += HandleWeekSimulated;
        }

        private void OnDestroy()
        {
            if (_gameLoop != null)
            {
                _gameLoop.WeekSimulated -= HandleWeekSimulated;
            }

            // Créés par code, donc pas détruits automatiquement avec la scène.
            Destroy(_sprite);
            Destroy(_texture);
        }

        private void HandleWeekSimulated(IReadOnlyList<StudentWeekReport> reports) => Refresh();

        /// <summary>Recolore chaque élève et affiche/masque les marqueurs de décrochage.</summary>
        private void Refresh()
        {
            IReadOnlyList<StudentState> students = _gameLoop.Students;
            for (int i = 0; i < _studentRenderers.Count; i++)
            {
                if (_studentRenderers[i] == null)
                {
                    continue; // élève sans place : rien à dessiner
                }

                // Élève parti : sa table reste vide.
                bool hasLeft = _gameLoop.HasLeft(i);
                _studentRenderers[i].gameObject.SetActive(!hasLeft);
                if (hasLeft)
                {
                    continue;
                }

                _studentRenderers[i].color = MotivationPalette.Evaluate(
                    students[i].Motivation, _lowMotivation, _midMotivation, _highMotivation);
                _atRiskMarkers[i].SetActive(_gameLoop.IsAtRisk(i));
            }
        }

        private void BuildRoom()
        {
            _root = new GameObject("Classroom").transform;
            _root.SetParent(transform, false);

            SeatingPlan seating = _gameLoop.Seating;
            Vector2 roomSize = RoomSize(seating);
            Vector2 roomCenter = RoomCenter(seating);

            CreateQuad("Floor", roomCenter, roomSize, _floorColor, FloorOrder);

            // Tableau tout en haut, bureau du prof entre le tableau et la rangée 0.
            float topY = roomCenter.y + roomSize.y / 2f;
            CreateQuad("Board", new Vector2(roomCenter.x, topY - 0.25f),
                new Vector2(roomSize.x * 0.6f, 0.3f), _boardColor, FurnitureOrder);
            CreateQuad("TeacherDesk", new Vector2(roomCenter.x, SeatPosition(new Seat(0, 0), seating).y + _seatSpacing),
                new Vector2(_deskSize.x * 1.5f, _deskSize.y), _teacherDeskColor, FurnitureOrder);

            for (int row = 0; row < seating.Rows; row++)
            {
                for (int column = 0; column < seating.Columns; column++)
                {
                    var seat = new Seat(row, column);
                    CreateQuad($"Desk {seat}", SeatPosition(seat, seating), _deskSize, _deskColor, FurnitureOrder);
                }
            }

            IReadOnlyList<StudentState> students = _gameLoop.Students;
            for (int i = 0; i < students.Count; i++)
            {
                if (!seating.TryGetSeat(i, out Seat seat))
                {
                    _studentRenderers.Add(null);
                    _atRiskMarkers.Add(null);
                    continue;
                }

                // L'élève est un peu « derrière » sa table (plus bas à l'écran), comme assis sur sa chaise.
                Vector2 position = SeatPosition(seat, seating) + new Vector2(0f, -_deskSize.y * 0.5f);
                SpriteRenderer student = CreateQuad(students[i].Name, position, _studentSize, Color.white, StudentOrder);
                _studentRenderers.Add(student);

                SpriteRenderer marker = CreateQuad("AtRisk", Vector2.zero, new Vector2(0.15f, 0.15f),
                    _atRiskMarkerColor, MarkerOrder);
                marker.transform.SetParent(student.transform, false);
                // En coordonnées locales de l'élève (dont l'échelle vaut _studentSize) : juste au-dessus de sa tête.
                marker.transform.localPosition = new Vector3(0f, 0.8f, 0f);
                marker.transform.localScale = new Vector3(0.15f / _studentSize.x, 0.15f / _studentSize.y, 1f);
                _atRiskMarkers.Add(marker.gameObject);
            }
        }

        /// <summary>Centre de la table : colonnes de gauche à droite, rangées du haut (tableau) vers le bas.</summary>
        private Vector2 SeatPosition(Seat seat, SeatingPlan seating)
        {
            float x = (seat.Column - (seating.Columns - 1) / 2f) * _seatSpacing;
            float y = -seat.Row * _seatSpacing;
            return new Vector2(x, y);
        }

        // La salle couvre toutes les tables (une case de _seatSpacing chacune), plus une bande en haut
        // de FrontRows « rangées » pour le bureau du prof et le tableau.
        private Vector2 RoomSize(SeatingPlan seating) =>
            new Vector2(seating.Columns * _seatSpacing, (seating.Rows + FrontRows) * _seatSpacing);

        private Vector2 RoomCenter(SeatingPlan seating)
        {
            float bottom = -(seating.Rows - 0.5f) * _seatSpacing;   // bas de la dernière rangée
            float top = (FrontRows + 0.5f) * _seatSpacing;          // haut de la rangée 0 + bande avant
            return new Vector2(0f, (top + bottom) / 2f);
        }

        private void FrameCamera()
        {
            Camera target = _camera != null ? _camera : Camera.main;
            if (target == null)
            {
                Debug.LogWarning("ClassroomView : aucune caméra à cadrer.", this);
                return;
            }

            SeatingPlan seating = _gameLoop.Seating;
            Vector2 size = RoomSize(seating) + Vector2.one * (2f * _cameraMargin);
            Vector2 center = RoomCenter(seating);

            target.orthographic = true;
            target.transform.position = new Vector3(center.x, center.y, target.transform.position.z);
            // orthographicSize = demi-hauteur visible. On prend la plus contraignante des deux dimensions.
            target.orthographicSize = Mathf.Max(size.y / 2f, size.x / 2f / target.aspect);
        }

        private SpriteRenderer CreateQuad(string objectName, Vector2 position, Vector2 size, Color color, int sortingOrder)
        {
            var quad = new GameObject(objectName);
            quad.transform.SetParent(_root, false);
            quad.transform.localPosition = position;
            quad.transform.localScale = new Vector3(size.x, size.y, 1f);

            var spriteRenderer = quad.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = _sprite;
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = sortingOrder;
            return spriteRenderer;
        }

        // Un pixel blanc de 1 unité monde : on le teinte (color) et on l'étire (localScale) à volonté.
        // FilterMode.Point garde des bords nets, comme du pixel art.
        private void CreatePixelSprite()
        {
            _texture = new Texture2D(1, 1) { filterMode = FilterMode.Point, name = "ClassroomPixel" };
            _texture.SetPixel(0, 0, Color.white);
            _texture.Apply();
            _sprite = Sprite.Create(_texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            _sprite.name = "ClassroomPixel";
        }
    }
}
