using UnityEngine;

namespace Seguay
{
    /// <summary>
    /// A Lamborghini driven recklessly through a mall. Picks wander targets,
    /// drives at them, honks (visually) when you're in the way, and gets
    /// angrier/faster every time you bonk it.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class LamborghiniAI : MonoBehaviour
    {
        public float baseSpeed = 10f;
        public float accel = 400f;
        public float turnRate = 100f;
        public float honkRadius = 6f;

        [Header("Bounds")]
        public Vector2 mallHalfExtents = new Vector2(60f, 40f);

        Rigidbody _rb;
        Transform _visual;
        Transform[] _wheels;
        Vector3 _target;
        float _speedBoost = 1f;
        float _bonkCooldown;
        float _honkCooldown;
        GameManager _game;

        static readonly Color[] LamboColors =
        {
            new Color(1f, 0.85f, 0f),    // giallo
            new Color(1f, 0.35f, 0f),    // arancio
            new Color(0.1f, 0.9f, 0.4f), // verde
            new Color(0f, 0.7f, 1f),     // azzurro
            new Color(1f, 0.2f, 0.6f),   // rosa
            new Color(0.9f, 0.9f, 0.95f) // argento
        };

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.mass = 3f;
            _rb.centerOfMass = Vector3.down * 0.4f;
            _visual = transform.Find("Visual");
            if (_visual != null) _wheels = _visual.GetComponentsInChildren<Transform>();
            _game = FindFirstObjectByType<GameManager>();
            PickNewTarget();
        }

        void FixedUpdate()
        {
            Vector3 toTarget = _target - transform.position;
            toTarget.y = 0;

            if (toTarget.magnitude < 4f || _bonkCooldown > 0.5f && Vector3.Distance(toTarget, Vector3.zero) < 4f)
                PickNewTarget();

            float desired = baseSpeed * _speedBoost;
            Vector3 flat = _rb.linearVelocity;
            flat.y = 0;

            // Steer toward target.
            if (flat.magnitude > 0.5f || toTarget.magnitude > 4f)
            {
                Vector3 dir = toTarget.normalized;
                Quaternion look = Quaternion.LookRotation(dir, Vector3.up);
                float step = turnRate * _speedBoost * Time.fixedDeltaTime;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, look, step);
            }

            // Drive (with a small reverse-out when pinned against geometry).
            float forwardSpeed = Vector3.Dot(flat, transform.forward);
            if (forwardSpeed < desired)
                _rb.AddForce(transform.forward * accel * _speedBoost);
            else if (forwardSpeed > desired)
                _rb.AddForce(-transform.forward * accel * 0.5f);

            // Spin the visual wheels.
            if (_wheels != null)
                foreach (var w in _wheels)
                    if (w.name.StartsWith("Wheel"))
                        w.Rotate(Vector3.right, -forwardSpeed * 60f * Time.fixedDeltaTime);

            // Honk when the cop is near.
            _honkCooldown -= Time.fixedDeltaTime;
            var player = _game != null ? _game.Player : null;
            if (player != null && _honkCooldown <= 0f &&
                Vector3.Distance(player.transform.position, transform.position) < honkRadius)
            {
                _honkCooldown = Random.Range(1.5f, 3f);
                Honk();
            }

            _bonkCooldown -= Time.fixedDeltaTime;
        }

        void Honk()
        {
            // Cosmetic: squash-stretch the car briefly like a horn bounce.
            if (_visual != null) StopAllCoroutines();
            StartCoroutine(HonkBounce());
        }

        System.Collections.IEnumerator HonkBounce()
        {
            var v = _visual;
            float t = 0f;
            Quaternion baseRot = v.localRotation;
            while (t < 0.25f)
            {
                t += Time.deltaTime;
                v.localScale = Vector3.one * (1f + Mathf.Sin(t * Mathf.PI * 8f) * 0.04f);
                yield return null;
            }
            v.localScale = Vector3.one;
        }

        /// <summary>Called by the Segway on contact.</summary>
        public void OnBonked(float impactSpeed)
        {
            if (_bonkCooldown > 0f) return;
            _bonkCooldown = 2f;
            _speedBoost = Mathf.Min(_speedBoost + 0.35f, 2.6f); // angrier each time
            _game?.RegisterHit(transform.position, impactSpeed);
            PickNewTarget();

            // Get launched slightly, because it's a mall and physics is optional.
            _rb.AddForceAtPosition(Vector3.up * 2f + transform.right * Random.Range(-3f, 3f), transform.position);
        }

        void PickNewTarget()
        {
            // Wander target: anywhere in the mall, biased away from the center fountain.
            for (int i = 0; i < 10; i++)
            {
                Vector2 p = new Vector2(
                    Random.Range(-mallHalfExtents.x + 8f, mallHalfExtents.x - 8f),
                    Random.Range(-mallHalfExtents.y + 8f, mallHalfExtents.y - 8f));
                if (p.magnitude > 14f)
                {
                    _target = new Vector3(p.x, 0.05f, p.y);
                    return;
                }
            }
            _target = new Vector3(20f, 0.05f, 20f);
        }

        public void Repaint(int colorIndex)
        {
            Color c = LamboColors[colorIndex % LamboColors.Length];
            var r = GetComponentInChildren<MeshRenderer>();
            if (r != null) r.material = Mats.Get("lambo_body_" + colorIndex, c, 0.8f, 0.4f);
        }

        public Color ColorFor(int i) => LamboColors[i % LamboColors.Length];
    }
}