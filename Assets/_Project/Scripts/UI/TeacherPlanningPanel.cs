using System.Collections.Generic;
using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Panneau de planning en IMGUI (provisoire, comme SimulationDebugPanel) : le joueur, coordinateur
    /// de la section, place les actions des profs pour la semaine en cours. Chaque clic appelle
    /// GameLoop.TryPlanAction : énergie du prof et euros de la section sont payés, ou rien du tout.
    /// Les actions s'appliquent quand on clique « Semaine suivante ».
    /// À placer sur le même GameObject que le GameLoop. S'affiche à droite de l'écran.
    /// </summary>
    [RequireComponent(typeof(GameLoop))]
    public sealed class TeacherPlanningPanel : MonoBehaviour
    {
        [SerializeField] private float _panelWidth = 360f;

        private GameLoop _gameLoop;
        private Vector2 _scroll;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
        }

        private void OnGUI()
        {
            if (_gameLoop == null || _gameLoop.Budget == null)
            {
                return;
            }

            var area = new Rect(Screen.width - _panelWidth - 10f, 10f, _panelWidth, Screen.height - 20f);
            GUILayout.BeginArea(area, GUI.skin.box);
            GUILayout.Label($"Budget de la section : {_gameLoop.Budget.Euros} €");

            if (_gameLoop.Teachers.Count == 0)
            {
                GUILayout.Label("Aucun prof : menu Abibac > Créer la classe d'exemple, GameLoop sélectionné.");
            }

            _scroll = GUILayout.BeginScrollView(_scroll);
            for (int t = 0; t < _gameLoop.Teachers.Count; t++)
            {
                DrawTeacher(t);
                GUILayout.Space(8f);
            }
            GUILayout.EndScrollView();

            // Description de l'action survolée (GUIContent.tooltip), en bas du panneau.
            GUILayout.Label(string.IsNullOrEmpty(GUI.tooltip) ? " " : GUI.tooltip, WrapLabel);

            GUILayout.EndArea();
        }

        private void DrawTeacher(int teacherIndex)
        {
            TeacherDefinition teacher = _gameLoop.Teachers[teacherIndex];
            TeacherWeek week = _gameLoop.TeacherWeeks[teacherIndex];

            GUILayout.Label($"<b>{teacher.DisplayName}</b> ({teacher.Subject})", RichLabel);
            GUILayout.Label($"Énergie : {week.RemainingEnergy} / {week.EnergyPerWeek}");

            foreach (TeacherActionDefinition action in teacher.Actions)
            {
                if (action == null)
                {
                    continue;
                }

                bool affordable = week.RemainingEnergy >= action.EnergyCost && _gameLoop.Budget.CanAfford(action.EuroCost);
                GUI.enabled = affordable && !_gameLoop.Clock.IsCycleOver && !_gameLoop.IsGameOver;
                var content = new GUIContent(
                    $"{action.DisplayName}  ({action.EnergyCost} énergie, {action.EuroCost} €)", action.Description);
                if (GUILayout.Button(content))
                {
                    _gameLoop.TryPlanAction(teacherIndex, action);
                }
                GUI.enabled = true;
            }

            IReadOnlyList<TeacherActionDefinition> planned = _gameLoop.PlannedActions(teacherIndex);
            GUILayout.Label(planned.Count == 0 ? "Cette semaine : rien de prévu" : "Cette semaine :");
            foreach (TeacherActionDefinition action in planned)
            {
                GUILayout.Label($"  • {action.DisplayName}");
            }
        }

        private static GUIStyle _richLabel;
        private static GUIStyle _wrapLabel;
        private static GUIStyle RichLabel => _richLabel ??= new GUIStyle(GUI.skin.label) { richText = true };
        private static GUIStyle WrapLabel => _wrapLabel ??= new GUIStyle(GUI.skin.label) { wordWrap = true, fontStyle = FontStyle.Italic };
    }
}
