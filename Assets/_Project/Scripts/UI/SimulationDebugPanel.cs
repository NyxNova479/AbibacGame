using System.Collections.Generic;
using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Panneau de debug en IMGUI (OnGUI) : affiche les valeurs de chaque élève et un journal.
    /// Outil d'équilibrage, caché par défaut : touche F1 en jeu pour l'afficher.
    /// Les boutons pour avancer le temps sont dans le GameHud (UI Toolkit).
    /// À placer sur le même GameObject que le GameLoop.
    /// </summary>
    [RequireComponent(typeof(GameLoop))]
    public sealed class SimulationDebugPanel : MonoBehaviour
    {
        private const int MaxLogLines = 6;
        private const float NameWidth = 70f;
        private const float ValueWidth = 62f;
        private const float WideWidth = 90f;

        [SerializeField] private float _panelWidth = 820f;
        [Tooltip("Afficher le panneau de debug (touche F1 en jeu).")]
        [SerializeField] private bool _showDetails;

        [Tooltip("Nombre de semaines sur lesquelles on calcule la tendance de motivation.")]
        [Min(1)] [SerializeField] private int _trendWeeks = 4;

        private readonly List<string> _log = new List<string>();
        private GameLoop _gameLoop;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
        }

        // Start plutôt qu'Awake : le GameClock est créé dans GameLoop.Awake, et l'ordre des Awake
        // entre deux composants n'est pas garanti. Start, lui, passe après tous les Awake.
        private void Start()
        {
            _gameLoop.Clock.TermEnded += HandleTermEnded;
            _gameLoop.Clock.YearEnded += HandleYearEnded;
            _gameLoop.Clock.CycleEnded += HandleCycleEnded;
        }

        private void OnDestroy()
        {
            if (_gameLoop == null || _gameLoop.Clock == null)
            {
                return;
            }

            _gameLoop.Clock.TermEnded -= HandleTermEnded;
            _gameLoop.Clock.YearEnded -= HandleYearEnded;
            _gameLoop.Clock.CycleEnded -= HandleCycleEnded;
        }

        private void HandleTermEnded(int term) => AddLog($"Fin du trimestre {term}");
        private void HandleYearEnded(SchoolYear year) => AddLog($"Fin de l'année : {year}");
        private void HandleCycleEnded() => AddLog("Cycle terminé : place à l'Abitur !");

        private void AddLog(string line)
        {
            _log.Insert(0, line);
            if (_log.Count > MaxLogLines)
            {
                _log.RemoveAt(_log.Count - 1);
            }
        }

        private void OnGUI()
        {
            if (_gameLoop == null || _gameLoop.Clock == null)
            {
                return;
            }

            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.F1)
            {
                _showDetails = !_showDetails;
                Event.current.Use();
            }

            if (!_showDetails)
            {
                return;
            }

            GameClock clock = _gameLoop.Clock;
            // Sous la barre du haut du GameHud, pour ne pas la recouvrir.
            GUILayout.BeginArea(new Rect(10f, 70f, _panelWidth, Screen.height - 80f));
            GUILayout.BeginVertical(GUI.skin.box); // fond seulement autour du contenu, pas sur toute la hauteur

            string date = clock.IsCycleOver
                ? "Cycle terminé"
                : $"{clock.Year}, trimestre {clock.Term}, semaine {clock.Week}";
            GUILayout.Label($"Debug (F1 pour fermer) : {date}");

            GUILayout.Space(8f);
            DrawStudentTable();

            GUILayout.Space(8f);
            foreach (string line in _log)
            {
                GUILayout.Label(line);
            }

            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private void DrawStudentTable()
        {
            GUILayout.BeginHorizontal();
            Cell("Élève", NameWidth);
            Cell("Motiv.", ValueWidth);
            Cell("Δ motiv.", ValueWidth);
            Cell("Compét.", ValueWidth);
            Cell("Énergie", ValueWidth);
            Cell("Stress", ValueWidth);
            Cell("Allem.", ValueWidth);
            Cell("Hist.", ValueWidth);
            Cell("Gain", ValueWidth);
            Cell($"Tend. {_trendWeeks} sem.", WideWidth);
            Cell("Alerte", WideWidth);
            GUILayout.EndHorizontal();

            IReadOnlyList<StudentState> students = _gameLoop.Students;
            IReadOnlyList<StudentWeekReport> reports = _gameLoop.LastReports;
            bool hasReports = reports.Count == students.Count;

            for (int i = 0; i < students.Count; i++)
            {
                StudentState student = students[i];
                GUILayout.BeginHorizontal();
                Cell(student.Name, NameWidth);
                Cell(student.Motivation.ToString("0"), ValueWidth);
                Cell(hasReports ? reports[i].MotivationDelta.ToString("+0.0;-0.0;0") : "–", ValueWidth);
                Cell(student.Competence.ToString("0"), ValueWidth);
                Cell(student.Energy.ToString("0"), ValueWidth);
                Cell(student.Stress.ToString("0"), ValueWidth);
                Cell(student.GermanLevel.ToString("0.0"), ValueWidth);
                Cell(student.HistoryLevel.ToString("0.0"), ValueWidth);
                Cell(hasReports ? reports[i].LevelGain.ToString("0.00") : "–", ValueWidth);
                Cell(_gameLoop.Histories[i].MotivationTrend(_trendWeeks).ToString("+0.0;-0.0;0"), WideWidth);
                Cell(_gameLoop.HasLeft(i) ? "PARTI" : _gameLoop.IsAtRisk(i) ? "DÉCROCHE" : "", WideWidth);
                GUILayout.EndHorizontal();
            }
        }

        private static void Cell(string text, float width) => GUILayout.Label(text, GUILayout.Width(width));
    }
}
