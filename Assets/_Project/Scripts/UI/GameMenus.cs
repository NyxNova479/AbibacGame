using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace AbibacGame.UI
{
    /// <summary>
    /// Menu principal (écran titre par-dessus la classe) et menu pause (touche Échap).
    /// Les éléments sont dans UI/GameHud.uxml (#title-screen, #pause-menu) ; ce script les montre, les cache
    /// et met le jeu en pause : Time.timeScale = 0 fige les cours, les bulles et les animations.
    ///
    /// Pas de scène séparée pour le menu principal : au chargement de la scène, l'écran titre s'affiche
    /// par-dessus la classe. « Recommencer » recharge la scène SANS l'écran titre (voir Restart).
    /// À placer sur le même GameObject que le GameHud.
    /// </summary>
    [RequireComponent(typeof(GameHud))]
    public sealed class GameMenus : MonoBehaviour
    {
        private enum MenuScreen
        {
            Title,
            Playing,
            Paused,
        }

        // Statique : survit au rechargement de la scène (une seule fois, puis remis à faux).
        private static bool s_skipTitleOnce;

        [Tooltip("Afficher l'écran titre au lancement (décocher pour tester plus vite dans l'éditeur).")]
        [SerializeField] private bool _showTitleOnStart = true;

        private GameHud _hud;
        private VisualElement _titleScreen;
        private VisualElement _pauseMenu;
        private MenuScreen _screen = MenuScreen.Playing;

        /// <summary>Vrai quand le jeu est figé par un menu.</summary>
        public bool IsInMenu => _screen != MenuScreen.Playing;

        /// <summary>Recharge la scène ; sans l'écran titre si showTitle est faux (bouton Recommencer, Rejouer).</summary>
        public static void Restart(bool showTitle)
        {
            s_skipTitleOnce = !showTitle;
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void Awake()
        {
            _hud = GetComponent<GameHud>();
            _hud.Ready += HandleHudReady;
        }

        private void OnDestroy()
        {
            if (_hud != null)
            {
                _hud.Ready -= HandleHudReady;
            }
        }

        private void HandleHudReady()
        {
            VisualElement root = _hud.Root;
            _titleScreen = root.Q<VisualElement>("title-screen");
            _pauseMenu = root.Q<VisualElement>("pause-menu");

            root.Q<Button>("play").clicked += () => Show(MenuScreen.Playing);
            root.Q<Button>("title-quit").clicked += Quit;
            root.Q<Button>("resume").clicked += () => Show(MenuScreen.Playing);
            root.Q<Button>("restart").clicked += () => Restart(showTitle: false);
            root.Q<Button>("to-title").clicked += () => Restart(showTitle: true);
            root.Q<Button>("quit").clicked += Quit;

            bool showTitle = _showTitleOnStart && !s_skipTitleOnce;
            s_skipTitleOnce = false;
            Show(showTitle ? MenuScreen.Title : MenuScreen.Playing);
        }

        // Le temps est réappliqué chaque frame : le bouton de vitesse du HUD peut changer Time.timeScale,
        // le menu garde le dernier mot (0 tant qu'un menu est ouvert).
        private void Update()
        {
            Time.timeScale = IsInMenu ? 0f : _hud.GameSpeed;
        }

        // Échap lu en IMGUI (comme F1 du panneau de debug) : marche quel que soit le système d'input du projet.
        private void OnGUI()
        {
            Event current = Event.current;
            if (current.type != EventType.KeyDown || current.keyCode != KeyCode.Escape)
            {
                return;
            }

            if (_screen == MenuScreen.Playing)
            {
                Show(MenuScreen.Paused);
                current.Use();
            }
            else if (_screen == MenuScreen.Paused)
            {
                Show(MenuScreen.Playing);
                current.Use();
            }
        }

        private void Show(MenuScreen screen)
        {
            _screen = screen;
            if (_titleScreen != null)
            {
                _titleScreen.style.display = screen == MenuScreen.Title ? DisplayStyle.Flex : DisplayStyle.None;
            }

            if (_pauseMenu != null)
            {
                _pauseMenu.style.display = screen == MenuScreen.Paused ? DisplayStyle.Flex : DisplayStyle.None;
            }

            Time.timeScale = IsInMenu ? 0f : _hud.GameSpeed;
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
