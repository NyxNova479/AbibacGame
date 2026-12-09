using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Écran de fin en IMGUI (provisoire) : s'affiche au centre quand le GameLoop annonce la fin de partie.
    /// Donne le verdict, puis une ligne par élève : note à l'Abitur, réussite, ou départ de la section.
    /// C'est l'ébauche de l'« épilogue » du GDD. « Rejouer » recharge la scène (sans l'écran titre).
    /// À placer sur le même GameObject que le GameLoop.
    /// </summary>
    [RequireComponent(typeof(GameLoop))]
    public sealed class GameOverPanel : MonoBehaviour
    {
        [SerializeField] private Vector2 _size = new Vector2(560f, 420f);

        private GameLoop _gameLoop;
        private GUIStyle _titleStyle;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
        }

        private void OnGUI()
        {
            if (_gameLoop == null || !_gameLoop.IsGameOver)
            {
                return;
            }

            _titleStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, wordWrap = true };

            var area = new Rect((Screen.width - _size.x) / 2f, (Screen.height - _size.y) / 2f, _size.x, _size.y);
            GUI.Box(area, GUIContent.none);
            GUI.Box(area, GUIContent.none); // deux fois : fond plus opaque par-dessus la classe
            GUILayout.BeginArea(new RectOffset(16, 16, 12, 12).Remove(area));

            GUILayout.Label(Title(_gameLoop.Outcome), _titleStyle);
            GUILayout.Label(Message(_gameLoop.Outcome));
            GUILayout.Space(10f);

            for (int i = 0; i < _gameLoop.Students.Count; i++)
            {
                StudentState student = _gameLoop.Students[i];
                string result = _gameLoop.HasLeft(i)
                    ? "a quitté la section"
                    : $"Abitur {_gameLoop.AbiturScore(i):0.0}/20, {(_gameLoop.PassesAbitur(i) ? "réussi" : "pas cette fois")}, motivation {student.Motivation:0}";
                GUILayout.Label($"{student.Name} : {result}");
            }

            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Rejouer"))
            {
                GameMenus.Restart(showTitle: false); // recharge la scène, sans repasser par l'écran titre
            }

            GUILayout.EndArea();
        }

        private static string Title(GameOutcome outcome) => outcome switch
        {
            GameOutcome.Victory => "Victoire : Abibac en poche !",
            GameOutcome.EndedWithoutVictory => "Fin de la Terminale",
            GameOutcome.DefeatBudget => "Défaite : la section ferme",
            GameOutcome.DefeatDropouts => "Défaite : la classe s'est vidée",
            _ => "",
        };

        private static string Message(GameOutcome outcome) => outcome switch
        {
            GameOutcome.Victory => "La majorité de la classe a réussi l'Abitur, et tout le monde en garde un bon souvenir.",
            GameOutcome.EndedWithoutVictory => "Le cycle est terminé, mais il manque la majorité de réussites ou une classe motivée.",
            GameOutcome.DefeatBudget => "Il n'y a plus d'argent pour faire vivre le programme.",
            GameOutcome.DefeatDropouts => "Trop d'élèves ont quitté la section en cours de route.",
            _ => "",
        };
    }
}
