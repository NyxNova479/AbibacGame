using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Petites animations procédurales d'un personnage (élève ou prof), sans images supplémentaires :
    ///   - à l'arrêt (idle) : une respiration lente (le corps s'étire et se tasse un peu), décalée d'un perso à l'autre ;
    ///   - en marche : un dandinement (le corps penche à gauche puis à droite) et un petit rebond à chaque pas,
    ///     et le sprite se retourne selon la direction.
    /// Ce composant se met sur le CORPS ; il observe la RACINE (son parent), que LessonDirector déplace.
    /// Il ne fait que décorer : la position de la racine n'est jamais modifiée ici.
    /// ClassroomView l'ajoute à chaque personne créée (CreatePerson).
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CharacterAnimator : MonoBehaviour
    {
        [Tooltip("Vitesse (unités/s) au-dessus de laquelle on considère que le personnage marche.")]
        [SerializeField] private float _walkThreshold = 0.2f;
        [Tooltip("Pas par seconde en marchant.")]
        [SerializeField] private float _stepsPerSecond = 4f;
        [Tooltip("Inclinaison maximale du dandinement (degrés).")]
        [SerializeField] private float _waddleAngle = 7f;
        [Tooltip("Hauteur du rebond à chaque pas (unités monde).")]
        [SerializeField] private float _stepBounce = 0.06f;
        [Tooltip("Respirations par seconde à l'arrêt.")]
        [SerializeField] private float _breathsPerSecond = 0.6f;
        [Tooltip("Amplitude de la respiration (fraction de la hauteur).")]
        [SerializeField] private float _breathAmount = 0.04f;

        private SpriteRenderer _renderer;
        private Transform _root;
        private Vector3 _baseScale;
        private Vector3 _basePosition;
        private Vector3 _lastRootPosition;
        private float _phase;
        private float _walkBlend; // 0 = immobile, 1 = en marche : lissé pour éviter les saccades

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _root = transform.parent;
            _baseScale = transform.localScale;
            _basePosition = transform.localPosition;
            _phase = Random.value * 10f; // chacun respire à son rythme
        }

        private void OnEnable()
        {
            if (_root != null)
            {
                _lastRootPosition = _root.position;
            }
        }

        private void LateUpdate()
        {
            float deltaTime = Time.deltaTime;
            if (_root == null || deltaTime <= 0f)
            {
                return; // en pause (timeScale = 0) : on fige la pose
            }

            Vector3 movement = _root.position - _lastRootPosition;
            _lastRootPosition = _root.position;
            float speed = movement.magnitude / deltaTime;

            bool walking = speed > _walkThreshold;
            _walkBlend = Mathf.MoveTowards(_walkBlend, walking ? 1f : 0f, deltaTime * 6f);
            if (Mathf.Abs(movement.x) > 0.001f)
            {
                _renderer.flipX = movement.x < 0f; // regarde dans le sens de la marche
            }

            _phase += deltaTime;

            // Marche : un pas = une demi-oscillation du dandinement, et un rebond par pas (|sin|).
            float step = _phase * _stepsPerSecond * Mathf.PI;
            float waddle = Mathf.Sin(step) * _waddleAngle * _walkBlend;
            float bounce = Mathf.Abs(Mathf.Sin(step)) * _stepBounce * _walkBlend;

            // Idle : respiration, le corps s'étire en hauteur et s'affine un peu (volume à peu près constant).
            float breath = Mathf.Sin(_phase * _breathsPerSecond * 2f * Mathf.PI) * _breathAmount * (1f - _walkBlend);

            transform.localRotation = Quaternion.Euler(0f, 0f, waddle);
            transform.localScale = new Vector3(_baseScale.x * (1f - breath * 0.5f), _baseScale.y * (1f + breath), _baseScale.z);
            // Le sprite est centré : on le remonte de la moitié de l'étirement pour que les pieds restent au sol.
            float height = _renderer.sprite != null ? _renderer.sprite.bounds.size.y * _baseScale.y : 0f;
            transform.localPosition = _basePosition + new Vector3(0f, bounce + height * breath * 0.5f, 0f);
        }
    }
}
