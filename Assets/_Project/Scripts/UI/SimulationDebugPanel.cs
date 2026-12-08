using System.Collections.Generic;
using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Panneau de debug en IMGUI (OnGUI) : affiche la date, les valeurs de chaque élève et
    /// permet d'avancer la simulation. Outil d'équilibrage, pas l'UI du jeu final.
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
        [Tooltip("Largeur du panneau replié (date et boutons seulement), pour laisser la salle visible.")]
        [SerializeField] private float _compactWidth = 260f;
        [Tooltip("Afficher le tableau des élèves et le journal (touche F1 en jeu).")]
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

            GameClock clock = _gameLoop.Clock;
            float width = _showDetails ? _panelWidth : _compactWidth;
            GUILayout.BeginArea(new Rect(10f, 10f, width, Screen.height - 20f));
            GUILayout.BeginVertical(GUI.skin.box); // fond seulement autour du contenu, pas sur toute la hauteur

            string date = clock.IsCycleOver
                ? "Cycle terminé"
                : $"{clock.Year}, trimestre {clock.Term}, semaine {clock.Week}";
            GUILayout.Label(date);

            GUI.enabled = !clock.IsCycleOver && !_gameLoop.IsGameOver;
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Semaine suivante"))
            {
                _gameLoop.NextWeek();
            }
            if (GUILayout.Button($"+{_gameLoop.WeeksPerTerm} semaines"))
            {
                _gameLoop.NextWeeks(_gameLoop.WeeksPerTerm);
            }
            GUILayout.EndHorizontal();
            GUI.enabled = true;

            _showDetails = GUILayout.Toggle(_showDetails, "Détails des élèves (F1)");
            if (_showDetails)
            {
                GUILayout.Space(8f);
                DrawStudentTable();

                GUILayout.Space(8f);
                foreach (string line in _log)
                {
                    GUILayout.Label(line);
                }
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
