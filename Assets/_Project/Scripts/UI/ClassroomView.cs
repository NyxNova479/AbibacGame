using System.Collections.Generic;
using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Vue top-down de la salle de classe : sol, tableau, affiche, porte, bureau du prof, une table par place,
    /// et un élève par place (variante de sprite), avec une pastille de motivation (MotivationPalette) et un marqueur rouge s'il décroche.
    /// Le tableau est en haut, la rangée 0 juste en dessous, la porte à gauche.
    ///
    /// Séparation vue / simulation : cette classe ne fait que LIRE le GameLoop et se redessine à chaque semaine.
    /// Elle ne fait bouger personne : c'est LessonDirector qui fait entrer et sortir élèves et profs, avec
    /// les positions publiques d'ici (TryGetSeatPosition, DoorPosition, BoardSpot, PatrolWaypoints).
    ///
    /// Sprites : ceux d'Art/Sprites (le menu Abibac > Créer la classe d'exemple les branche). Sans sprite,
    /// un carré de couleur généré par code le remplace, donc la vue marche toujours.
    /// Toutes les positions sont LOCALES à <see cref="Root"/>.
    ///
    /// Cadrage : la caméra place la salle dans la zone d'écran laissée libre par le GameHud (s'il est là),
    /// le plus grand possible. Autour, des murs puis le couloir (couleur de fond de la caméra).
    /// </summary>
    [RequireComponent(typeof(GameLoop))]
    public sealed class ClassroomView : MonoBehaviour
    {
        // Ordre d'affichage : le sol tout au fond, les personnes et marqueurs devant.
        public const int CorridorOrder = -3;
        public const int CorridorFurnitureOrder = -2;
        public const int WallOrder = -1;
        public const int FloorOrder = 0;
        public const int FurnitureOrder = 1;
        public const int PersonOrder = 2;
        public const int MarkerOrder = 3;
        public const int FadeOrder = 100;

        // Profondeur de l'avant de la salle (bureau du prof + tableau), en nombre de rangées.
        private const float FrontRows = 1.5f;

        // Espace libre derrière la dernière rangée (unités monde) : les élèves assis et la ronde du prof y passent.
        private const float BackMargin = 0.9f;

        [Header("Disposition (unités monde, 16 px = 1 unité)")]
        [Tooltip("Distance entre deux tables.")]
        [Min(0.5f)] [SerializeField] private float _seatSpacing = 1.75f;
        [SerializeField] private Vector2 _deskSize = new Vector2(1f, 1f);
        [SerializeField] private Vector2 _personSize = new Vector2(0.9f, 0.9f);
        [Tooltip("Marge autour de la salle quand la caméra la cadre.")]
        [Min(0f)] [SerializeField] private float _cameraMargin = 0.4f;
        [Tooltip("Épaisseur des murs autour de la salle.")]
        [Min(0f)] [SerializeField] private float _wallThickness = 0.5f;
        [Tooltip("Taille du couloir dessiné autour de la salle (au-delà, la couleur de fond de la caméra).")]
        [Min(0f)] [SerializeField] private float _corridorExtent = 12f;
        [Tooltip("Caméra à cadrer. Vide : Camera.main.")]
        [SerializeField] private Camera _camera;

        [Header("Sprites (vides = carrés de couleur)")]
        [Tooltip("Sprite d'élève de secours (blanc), si la liste de variantes est vide.")]
        [SerializeField] private Sprite _studentSprite;
        [Tooltip("Variantes d'élèves (cheveux, pull) : l'élève n° i prend la variante i modulo le nombre de variantes.")]
        [SerializeField] private Sprite[] _studentSprites;
        [SerializeField] private Sprite _deskSprite;
        [SerializeField] private Sprite _teacherDeskSprite;
        [SerializeField] private Sprite _boardSprite;
        [SerializeField] private Sprite _doorSprite;
        [Header("Décor d'école (vides = pas dessinés, sauf les murs)")]
        [SerializeField] private Sprite _wallSprite;
        [SerializeField] private Sprite _corridorSprite;
        [SerializeField] private Sprite _windowSprite;
        [SerializeField] private Sprite _clockSprite;
        [SerializeField] private Sprite _plantSprite;
        [SerializeField] private Sprite _lockerSprite;
        [SerializeField] private RoomTheme _historyRoom = new RoomTheme(new Color(0.86f, 0.80f, 0.68f));
        [SerializeField] private RoomTheme _literatureRoom = new RoomTheme(new Color(0.77f, 0.82f, 0.87f));

        [Header("Couleurs")]
        [Tooltip("Fond de la caméra : le couloir autour de la salle (remplace le bleu par défaut d'Unity).")]
        [SerializeField] private Color _corridorColor = new Color(0.36f, 0.33f, 0.42f);
        [SerializeField] private Color _wallColor = new Color(0.13f, 0.13f, 0.20f);
        [SerializeField] private Color _deskColor = new Color(0.55f, 0.38f, 0.24f);
        [SerializeField] private Color _boardColor = new Color(0.18f, 0.32f, 0.24f);
        [SerializeField] private Color _teacherDeskColor = new Color(0.42f, 0.27f, 0.16f);
        [SerializeField] private Color _lowMotivation = new Color(0.90f, 0.25f, 0.25f);
        [SerializeField] private Color _midMotivation = new Color(0.95f, 0.80f, 0.25f);
        [SerializeField] private Color _highMotivation = new Color(0.30f, 0.80f, 0.40f);
        [SerializeField] private Color _atRiskMarkerColor = Color.red;

        private readonly List<Transform> _studentRoots = new List<Transform>();
        private readonly List<SpriteRenderer> _motivationDots = new List<SpriteRenderer>();
        private readonly List<GameObject> _atRiskMarkers = new List<GameObject>();
        private readonly List<bool> _present = new List<bool>();
        private readonly List<Vector2> _patrolWaypoints = new List<Vector2>();

        private GameLoop _gameLoop;
        private GameHud _hud;
        private Rect _viewport = new Rect(0f, 0f, 1f, 1f);
        private Texture2D _pixelTexture;
        private Sprite _pixelSprite;
        private SpriteRenderer _floor;
        private SpriteRenderer _poster;
        private SpriteRenderer _fade;

        /// <summary>Parent de tous les objets de la salle ; les positions publiques sont locales à lui.</summary>
        public Transform Root { get; private set; }

        /// <summary>Juste à l'intérieur de la porte, à gauche de la salle.</summary>
        public Vector2 DoorPosition { get; private set; }

        /// <summary>Où le prof se tient pour faire cours, devant le tableau.</summary>
        public Vector2 BoardSpot { get; private set; }

        /// <summary>Ronde du prof : part du tableau, longe les tables et revient au tableau.</summary>
        public IReadOnlyList<Vector2> PatrolWaypoints => _patrolWaypoints;

        public ClassroomKind CurrentRoom { get; private set; } = ClassroomKind.History;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
            CreatePixelSprite();
            // Construite dans Awake (et non Start) pour que LessonDirector trouve la salle prête dans son Start.
            // Possible car GameLoop passe avant : voir [DefaultExecutionOrder] sur GameLoop.
            BuildRoom();
        }

        private void Start()
        {
            ShowRoom(ClassroomKind.History);
            Refresh();
            _hud = GetComponent<GameHud>();
            if (_hud != null)
            {
                _viewport = _hud.RoomViewport;
                _hud.RoomViewportChanged += HandleRoomViewportChanged;
            }

            FrameCamera();
            _gameLoop.WeekSimulated += HandleWeekSimulated;
        }

        private void OnDestroy()
        {
            if (_gameLoop != null)
            {
                _gameLoop.WeekSimulated -= HandleWeekSimulated;
            }

            if (_hud != null)
            {
                _hud.RoomViewportChanged -= HandleRoomViewportChanged;
            }

            // Créés par code, donc pas détruits automatiquement avec la scène.
            Destroy(_pixelSprite);
            Destroy(_pixelTexture);
        }

        /// <summary>Change le décor (sol et affiche) selon la matière du cours.</summary>
        public void ShowRoom(ClassroomKind room)
        {
            CurrentRoom = room;
            RoomTheme theme = room == ClassroomKind.History ? _historyRoom : _literatureRoom;

            _floor.sprite = theme.Floor != null ? theme.Floor : _pixelSprite;
            _floor.color = theme.Floor != null ? Color.white : theme.FallbackFloorColor;
            _floor.size = RoomSize(_gameLoop.Seating); // le mode Tiled garde la taille, on la réapplique par sécurité

            _poster.sprite = theme.Poster;
            _poster.enabled = theme.Poster != null;
        }

        /// <summary>
        /// Montre ou cache un élève qui est sorti de la salle (entre deux cours). Ne concerne pas les élèves
        /// partis de la section : eux restent cachés quoi qu'il arrive.
        /// </summary>
        public void SetStudentPresent(int studentIndex, bool present)
        {
            _present[studentIndex] = present;
            Refresh();
        }

        /// <summary>Voile noir sur la salle : 0 = invisible, 1 = salle entièrement noire (fondu au changement de salle).</summary>
        public void SetFade(float alpha)
        {
            _fade.color = new Color(0f, 0f, 0f, Mathf.Clamp01(alpha));
        }

        /// <summary>Nombre d'élèves (avec ou sans place), dans l'ordre de GameLoop.Students.</summary>
        public int StudentCount => _studentRoots.Count;

        /// <summary>Objet racine de l'élève (à déplacer), ou null s'il n'a pas de place.</summary>
        public Transform StudentRoot(int studentIndex) => _studentRoots[studentIndex];

        /// <summary>Position de l'élève assis à sa place, ou false s'il n'a pas de place.</summary>
        public bool TryGetSeatPosition(int studentIndex, out Vector2 position)
        {
            if (!_gameLoop.Seating.TryGetSeat(studentIndex, out Seat seat))
            {
                position = default;
                return false;
            }

            // L'élève est assis juste derrière sa table (plus bas à l'écran).
            position = DeskPosition(seat) + new Vector2(0f, -_deskSize.y * 0.45f);
            return true;
        }

        /// <summary>
        /// Crée une « personne » (prof, élève) : un objet racine non mis à l'échelle, avec un corps en sprite.
        /// On déplace la racine ; le corps garde sa taille.
        /// </summary>
        public SpriteRenderer CreatePerson(string objectName, Sprite sprite, Color fallbackColor, out Transform root)
        {
            root = new GameObject(objectName).transform;
            root.SetParent(Root, false);

            SpriteRenderer body = CreateSprite("Body", Vector2.zero, _personSize, sprite, fallbackColor, PersonOrder);
            body.transform.SetParent(root, false);
            body.gameObject.AddComponent<CharacterAnimator>(); // respiration à l'arrêt, dandinement en marche
            return body;
        }

        private void HandleWeekSimulated(IReadOnlyList<StudentWeekReport> reports) => Refresh();

        private void HandleRoomViewportChanged(Rect viewport)
        {
            _viewport = viewport;
            FrameCamera();
        }

        /// <summary>Recolore chaque élève et affiche/masque les marqueurs de décrochage.</summary>
        private void Refresh()
        {
            IReadOnlyList<StudentState> students = _gameLoop.Students;
            for (int i = 0; i < _studentRoots.Count; i++)
            {
                if (_studentRoots[i] == null)
                {
                    continue; // élève sans place : rien à dessiner
                }

                // Élève parti de la section (sa table reste vide) ou sorti entre deux cours : caché.
                bool visible = _present[i] && !_gameLoop.HasLeft(i);
                _studentRoots[i].gameObject.SetActive(visible);
                if (!visible)
                {
                    continue;
                }

                // La motivation n'est plus la couleur de tout l'élève (on ne voyait plus son sprite) :
                // une petite pastille à ses pieds. Le détail est dans la fiche au survol.
                _motivationDots[i].color = MotivationPalette.Evaluate(
                    students[i].Motivation, _lowMotivation, _midMotivation, _highMotivation);
                _atRiskMarkers[i].SetActive(_gameLoop.IsAtRisk(i));
            }
        }

        private void BuildRoom()
        {
            Root = new GameObject("Classroom").transform;
            Root.SetParent(transform, false);

            SeatingPlan seating = _gameLoop.Seating;
            Vector2 roomSize = RoomSize(seating);
            Vector2 roomCenter = RoomCenter(seating);
            float top = roomCenter.y + roomSize.y / 2f;
            float left = roomCenter.x - roomSize.x / 2f;
            float right = roomCenter.x + roomSize.x / 2f;
            float frontY = DeskPosition(new Seat(0, 0)).y + _seatSpacing; // ligne du bureau du prof

            BuildSchoolDecor(roomCenter, roomSize);

            // Sol en mode Tiled : la tuile 16 px se répète sur toute la salle (sprite importé en FullRect).
            _floor = CreateSprite("Floor", roomCenter, Vector2.one, null, Color.white, FloorOrder);
            _floor.drawMode = SpriteDrawMode.Tiled;
            _floor.size = roomSize;

            float boardWidth = Mathf.Min(roomSize.x * 0.6f, 3f);
            CreateSprite("Board", new Vector2(roomCenter.x, top - 0.35f), new Vector2(boardWidth, boardWidth / 3f),
                _boardSprite, _boardColor, FurnitureOrder);
            _poster = CreateSprite("Poster", new Vector2(right - 0.7f, top - 0.5f), new Vector2(0.8f, 0.8f),
                null, Color.white, FurnitureOrder);

            CreateSprite("TeacherDesk", new Vector2(roomCenter.x + 0.6f, frontY), new Vector2(_deskSize.x * 2f, _deskSize.y),
                _teacherDeskSprite, _teacherDeskColor, FurnitureOrder);
            CreateSprite("Door", new Vector2(left + 0.5f, frontY + 0.1f), new Vector2(1f, 2f),
                _doorSprite, _deskColor, FurnitureOrder);

            DoorPosition = new Vector2(left + 0.5f, frontY - 0.4f);
            BoardSpot = new Vector2(roomCenter.x - 0.9f, frontY);

            // Ronde : du tableau vers une allée à gauche, derrière la dernière rangée, une allée à droite,
            // puis retour au tableau. Les allées passent ENTRE les colonnes de tables, et le fond de la ronde
            // reste dans la marge arrière de la salle (le prof ne sort plus de l'écran).
            float bottom = roomCenter.y - roomSize.y / 2f;
            float backY = bottom + _personSize.y * 0.5f + 0.05f;
            float aisleFrontY = frontY - _seatSpacing * 0.5f;
            float leftAisle = seating.Columns >= 2
                ? (DeskPosition(new Seat(0, 0)).x + DeskPosition(new Seat(0, 1)).x) / 2f
                : left + 0.3f;
            float rightAisle = seating.Columns >= 2
                ? (DeskPosition(new Seat(0, seating.Columns - 2)).x + DeskPosition(new Seat(0, seating.Columns - 1)).x) / 2f
                : right - 0.3f;
            _patrolWaypoints.Clear();
            _patrolWaypoints.Add(BoardSpot);
            _patrolWaypoints.Add(new Vector2(leftAisle, aisleFrontY));
            _patrolWaypoints.Add(new Vector2(leftAisle, backY));
            _patrolWaypoints.Add(new Vector2(rightAisle, backY));
            _patrolWaypoints.Add(new Vector2(rightAisle, aisleFrontY));

            // Voile du fondu : couvre toute la salle, au-dessus de tout, invisible au départ.
            _fade = CreateSprite("Fade", roomCenter, roomSize + Vector2.one * 0.2f, null, Color.clear, FadeOrder);

            for (int row = 0; row < seating.Rows; row++)
            {
                for (int column = 0; column < seating.Columns; column++)
                {
                    var seat = new Seat(row, column);
                    CreateSprite($"Desk {seat}", DeskPosition(seat), _deskSize, _deskSprite, _deskColor, FurnitureOrder);
                }
            }

            IReadOnlyList<StudentState> students = _gameLoop.Students;
            for (int i = 0; i < students.Count; i++)
            {
                if (!TryGetSeatPosition(i, out Vector2 position))
                {
                    _studentRoots.Add(null);
                    _motivationDots.Add(null);
                    _atRiskMarkers.Add(null);
                    _present.Add(false);
                    continue;
                }

                CreatePerson(students[i].Name, StudentSprite(i), Color.white, out Transform root);
                root.localPosition = position;

                SpriteRenderer marker = CreateSprite("AtRisk", new Vector2(0f, _personSize.y * 0.65f),
                    new Vector2(0.15f, 0.15f), null, _atRiskMarkerColor, MarkerOrder);
                marker.transform.SetParent(root, false);

                SpriteRenderer dot = CreateSprite("Motivation", new Vector2(_personSize.x * 0.38f, -_personSize.y * 0.38f),
                    new Vector2(0.2f, 0.2f), null, Color.white, MarkerOrder);
                dot.transform.SetParent(root, false);

                _studentRoots.Add(root);
                _motivationDots.Add(dot);
                _atRiskMarkers.Add(marker.gameObject);
                _present.Add(true);
            }
        }

        // Le décor d'école : couloir en lino avec des casiers, murs de briques, fenêtres sur le mur de droite,
        // horloge au-dessus du tableau, plante dans un coin. Tout est derrière ou à côté des tables :
        // rien ne gêne les élèves ni la ronde du prof.
        private void BuildSchoolDecor(Vector2 roomCenter, Vector2 roomSize)
        {
            float top = roomCenter.y + roomSize.y / 2f;
            float bottom = roomCenter.y - roomSize.y / 2f;
            float left = roomCenter.x - roomSize.x / 2f;
            float right = roomCenter.x + roomSize.x / 2f;

            if (_corridorSprite != null)
            {
                SpriteRenderer corridor = CreateSprite("Corridor", roomCenter, Vector2.one, _corridorSprite, Color.white, CorridorOrder);
                corridor.transform.localScale = Vector3.one; // en mode Tiled, c'est size qui compte, pas l'échelle
                corridor.drawMode = SpriteDrawMode.Tiled;
                corridor.size = roomSize + Vector2.one * (2f * _corridorExtent);
            }

            // Casiers alignés dans le couloir, contre le mur du haut.
            if (_lockerSprite != null)
            {
                float lockerY = top + _wallThickness + 0.6f;
                for (float x = left + 0.5f; x <= right - 0.4f; x += 1.05f)
                {
                    CreateSprite("Locker", new Vector2(x, lockerY), new Vector2(1f, 1f), _lockerSprite, Color.white, CorridorFurnitureOrder);
                }
            }

            // Murs : un rectangle un peu plus grand que la salle, derrière le sol (briques en mode Tiled).
            Vector2 wallSize = roomSize + Vector2.one * (2f * _wallThickness);
            SpriteRenderer walls = CreateSprite("Walls", roomCenter, wallSize, _wallSprite, _wallColor, WallOrder);
            if (_wallSprite != null)
            {
                walls.transform.localScale = Vector3.one;
                walls.drawMode = SpriteDrawMode.Tiled;
                walls.size = wallSize;
            }

            // Fenêtres dans l'épaisseur du mur de droite, régulièrement espacées.
            if (_windowSprite != null && _wallThickness > 0f)
            {
                float windowX = right + _wallThickness / 2f;
                for (float y = top - 1.2f; y >= bottom + 0.8f; y -= 2.2f)
                {
                    CreateSprite("Window", new Vector2(windowX, y), new Vector2(_wallThickness, 1.4f), _windowSprite, Color.white, FurnitureOrder);
                }
            }

            if (_clockSprite != null)
            {
                CreateSprite("Clock", new Vector2(roomCenter.x, top + _wallThickness / 2f), new Vector2(0.7f, 0.7f),
                    _clockSprite, Color.white, FurnitureOrder);
            }

            if (_plantSprite != null)
            {
                CreateSprite("Plant", new Vector2(left + 0.45f, bottom + 0.5f), new Vector2(0.8f, 0.8f),
                    _plantSprite, Color.white, FurnitureOrder);
            }
        }

        private Sprite StudentSprite(int studentIndex)
        {
            if (_studentSprites == null || _studentSprites.Length == 0)
            {
                return _studentSprite;
            }

            Sprite variant = _studentSprites[studentIndex % _studentSprites.Length];
            return variant != null ? variant : _studentSprite;
        }

        /// <summary>Centre de la table : colonnes de gauche à droite, rangées du haut (tableau) vers le bas.</summary>
        private Vector2 DeskPosition(Seat seat)
        {
            SeatingPlan seating = _gameLoop.Seating;
            float x = (seat.Column - (seating.Columns - 1) / 2f) * _seatSpacing;
            float y = -seat.Row * _seatSpacing;
            return new Vector2(x, y);
        }

        // La salle couvre toutes les tables (une case de _seatSpacing chacune), plus une bande en haut
        // de FrontRows « rangées » pour le bureau du prof et le tableau, et une marge arrière.
        private Vector2 RoomSize(SeatingPlan seating) =>
            new Vector2(seating.Columns * _seatSpacing, (seating.Rows + FrontRows) * _seatSpacing + BackMargin);

        private Vector2 RoomCenter(SeatingPlan seating)
        {
            float bottom = -(seating.Rows - 0.5f) * _seatSpacing - BackMargin; // marge derrière la dernière rangée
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

            target.clearFlags = CameraClearFlags.SolidColor;
            target.backgroundColor = _corridorColor;

            SeatingPlan seating = _gameLoop.Seating;
            Vector2 size = RoomSize(seating) + Vector2.one * (2f * (_cameraMargin + _wallThickness));
            Vector2 center = RoomCenter(seating);

            // La salle doit tenir dans la zone libre, qui ne fait qu'une fraction (_viewport.width × height)
            // de l'écran. orthographicSize = demi-hauteur de TOUT l'écran visible, en unités monde :
            //   hauteur : size.y ≤ 2·ortho·viewport.height
            //   largeur : size.x ≤ 2·ortho·aspect·viewport.width
            // On prend la plus contraignante des deux.
            float viewportWidth = Mathf.Max(_viewport.width, 0.05f);
            float viewportHeight = Mathf.Max(_viewport.height, 0.05f);
            target.orthographic = true;
            target.orthographicSize = Mathf.Max(size.y / (2f * viewportHeight), size.x / (2f * target.aspect * viewportWidth));

            // Puis on décale la caméra pour que le centre de la salle tombe au centre de la zone libre
            // (et non au centre de l'écran) : écart entre les deux centres, converti en unités monde.
            float screenHeight = 2f * target.orthographicSize;
            float screenWidth = screenHeight * target.aspect;
            Vector2 offset = new Vector2((_viewport.center.x - 0.5f) * screenWidth, (_viewport.center.y - 0.5f) * screenHeight);
            target.transform.position = new Vector3(center.x - offset.x, center.y - offset.y, target.transform.position.z);
        }

        /// <summary>
        /// Crée un SpriteRenderer de la taille voulue (en unités monde). Avec un sprite : couleurs d'origine,
        /// étiré à la taille. Sans sprite : un carré de la couleur de secours.
        /// </summary>
        private SpriteRenderer CreateSprite(string objectName, Vector2 position, Vector2 size, Sprite sprite,
            Color fallbackColor, int sortingOrder)
        {
            var item = new GameObject(objectName);
            item.transform.SetParent(Root, false);
            item.transform.localPosition = position;

            Sprite shown = sprite != null ? sprite : _pixelSprite;
            Vector2 spriteSize = shown.bounds.size;
            item.transform.localScale = new Vector3(size.x / spriteSize.x, size.y / spriteSize.y, 1f);

            var spriteRenderer = item.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = shown;
            spriteRenderer.color = sprite != null ? Color.white : fallbackColor;
            spriteRenderer.sortingOrder = sortingOrder;
            return spriteRenderer;
        }

        // Un pixel blanc de 1 unité monde : on le teinte (color) et on l'étire (localScale) à volonté.
        // FilterMode.Point garde des bords nets ; FullRect permet de l'utiliser en mode Tiled (sol).
        private void CreatePixelSprite()
        {
            _pixelTexture = new Texture2D(1, 1) { filterMode = FilterMode.Point, name = "ClassroomPixel" };
            _pixelTexture.SetPixel(0, 0, Color.white);
            _pixelTexture.Apply();
            _pixelSprite = Sprite.Create(_pixelTexture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f,
                0, SpriteMeshType.FullRect);
            _pixelSprite.name = "ClassroomPixel";
        }
    }
}
