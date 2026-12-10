using System;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UIElements.Experimental;

namespace AbibacGame.UI
{
    /// <summary>
    /// Petits effets « juicy » pour UI Toolkit : rebond (Punch), tremblement (Shake), apparition (PopIn)
    /// et pièces qui volent (FlyCoins). Tout passe par l'API d'animation d'UI Toolkit
    /// (element.experimental.animation) : pas de coroutine, et ça continue même jeu en pause.
    ///
    /// Attention : ces effets écrivent style.scale / style.translate en ligne. Ne pas les utiliser sur un
    /// élément qui a déjà une « transition » USS sur ces propriétés (les boutons, par exemple).
    /// </summary>
    public static class UiJuice
    {
        /// <summary>Grossit d'un coup puis revient à sa taille avec un léger rebond.</summary>
        public static void Punch(VisualElement element, float amount = 0.15f, int durationMs = 280)
        {
            if (element == null)
            {
                return;
            }

            element.experimental.animation
                .Start(0f, 1f, durationMs, (e, t) =>
                {
                    // Monte vite à 1 + amount, puis redescend en oscillant un peu.
                    float s = 1f + amount * Mathf.Sin(t * Mathf.PI) * (1f - t * 0.5f);
                    e.style.scale = new Scale(new Vector3(s, s, 1f));
                })
                .OnCompleted(() => element.style.scale = StyleKeyword.Null);
        }

        /// <summary>Tremble horizontalement, de plus en plus doucement.</summary>
        public static void Shake(VisualElement element, float pixels = 6f, int durationMs = 320)
        {
            if (element == null)
            {
                return;
            }

            element.experimental.animation
                .Start(0f, 1f, durationMs, (e, t) =>
                {
                    float x = pixels * Mathf.Sin(t * Mathf.PI * 8f) * (1f - t);
                    e.style.translate = new Translate(new Length(x), new Length(0f));
                })
                .OnCompleted(() => element.style.translate = StyleKeyword.Null);
        }

        /// <summary>Apparaît en grossissant depuis 70 % avec un rebond (cartes d'événement, quiz).</summary>
        public static void PopIn(VisualElement element, int durationMs = 260)
        {
            if (element == null)
            {
                return;
            }

            element.style.scale = new Scale(new Vector3(0.7f, 0.7f, 1f));
            element.experimental.animation
                .Start(0.7f, 1f, durationMs, (e, s) => e.style.scale = new Scale(new Vector3(s, s, 1f)))
                .Ease(Easing.OutBack)
                .OnCompleted(() => element.style.scale = StyleKeyword.Null);
        }

        /// <summary>
        /// Des pièces « € » partent de <paramref name="from"/> et volent en arc jusqu'à <paramref name="to"/>
        /// (coordonnées du panneau), l'une après l'autre. onFirstArrival est appelé quand la première arrive.
        /// </summary>
        public static void FlyCoins(VisualElement layer, Vector2 from, Vector2 to, int count, Action onFirstArrival = null)
        {
            if (layer == null || count <= 0)
            {
                return;
            }

            bool arrived = false;
            for (int i = 0; i < count; i++)
            {
                Label coin = CreateCoin(layer, from);
                float arc = UnityEngine.Random.Range(60f, 140f);
                Vector2 jitter = UnityEngine.Random.insideUnitCircle * 14f;
                int delay = i * 60;
                coin.style.opacity = 0f;
                coin.schedule.Execute(() =>
                {
                    coin.style.opacity = 1f;
                    coin.experimental.animation
                        .Start(0f, 1f, 520, (e, t) =>
                        {
                            Vector2 p = Vector2.Lerp(from + jitter, to, t);
                            p.y -= arc * 4f * t * (1f - t); // arc de parabole
                            e.style.left = p.x;
                            e.style.top = p.y;
                        })
                        .Ease(Easing.InOutQuad)
                        .OnCompleted(() =>
                        {
                            coin.RemoveFromHierarchy();
                            if (!arrived)
                            {
                                arrived = true;
                                onFirstArrival?.Invoke();
                            }
                        });
                }).StartingIn(delay);
            }
        }

        /// <summary>Des pièces jaillissent de <paramref name="from"/> et retombent en s'effaçant (argent dépensé).</summary>
        public static void BurstCoins(VisualElement layer, Vector2 from, int count)
        {
            if (layer == null)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Label coin = CreateCoin(layer, from);
                Vector2 velocity = new Vector2(UnityEngine.Random.Range(-160f, 160f), UnityEngine.Random.Range(-260f, -140f));
                coin.experimental.animation
                    .Start(0f, 0.8f, 800, (e, t) =>
                    {
                        // Lancer avec gravité (900 px/s²), en secondes.
                        Vector2 p = from + velocity * t + new Vector2(0f, 450f * t * t);
                        e.style.left = p.x;
                        e.style.top = p.y;
                        e.style.opacity = 1f - t / 0.8f;
                    })
                    .OnCompleted(coin.RemoveFromHierarchy);
            }
        }

        /// <summary>Texte qui monte de <paramref name="position"/> en s'effaçant (« −20 € · −3 énergie »).</summary>
        public static void FloatText(VisualElement layer, string text, Vector2 position, string extraClass, float rise = 40f, int durationMs = 1100)
        {
            if (layer == null)
            {
                return;
            }

            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList("float-text");
            if (!string.IsNullOrEmpty(extraClass))
            {
                label.AddToClassList(extraClass);
            }

            label.style.left = position.x;
            label.style.top = position.y;
            layer.Add(label);
            label.experimental.animation
                .Start(0f, 1f, durationMs, (e, t) =>
                {
                    e.style.top = position.y - rise * t;
                    e.style.opacity = t < 0.6f ? 1f : 1f - (t - 0.6f) / 0.4f;
                })
                .Ease(Easing.OutCubic)
                .OnCompleted(label.RemoveFromHierarchy);
        }

        private static Label CreateCoin(VisualElement layer, Vector2 position)
        {
            var coin = new Label("€") { pickingMode = PickingMode.Ignore };
            coin.AddToClassList("coin");
            coin.style.left = position.x;
            coin.style.top = position.y;
            layer.Add(coin);
            return coin;
        }
    }
}
