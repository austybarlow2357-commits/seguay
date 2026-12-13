using UnityEngine;

namespace Seguay
{
    /// <summary>
    /// Arcade Segway: momentum, drift-free turning, and a wobble that gets worse at speed.
    /// W/S drive, A/D steer, Shift = "scooter kick" boost.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class SegwayPlayer : MonoBehaviour
    {
        [Header("Drive")]
        public float driveForce = 900f;
        public float maxSpeed = 16f;
        public float turnRate = 140f;      // deg/sec at full steer authority
        public float boostMultiplier = 1.5f;

        [Header("Feel")]
        public float wobbleAmount = 6f;    // visual lean, purely cosmetic
        public float drag = 0.9f;          // linear damping while coasting

        Rigidbody _rb;
        Transform _visual;
        float _speed;

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.mass = 1.2f;               // Segway + cop, roughly
            _rb.angularDamping = 5f;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _visual = transform.Find("Visual");
        }

        void FixedUpdate()
        {
            float v = Input.GetAxisRaw("Vertical");
            float h = Input.GetAxisRaw("Horizontal");
            bool boost = Input.GetKey(KeyCode.LeftShift) && v > 0f;

            _speed = _rb.linearVelocity.magnitude;

            // Steering authority grows a bit with speed so standing still isn't a spin cycle.
            float authority = Mathf.Clamp01(0.35f + _speed / maxSpeed);
            if (Mathf.Abs(h) > 0.01f)
            {
                float dir = v < -0.1f ? -1f : 1f; // reverse inverts steering, like a real Segway
                transform.Rotate(Vector3.up, h * turnRate * authority * dir * Time.fixedDeltaTime);
            }

            if (Mathf.Abs(v) > 0.01f)
            {
                float force = (v > 0 ? driveForce : driveForce * 0.6f) * (boost ? boostMultiplier : 1f);
                _rb.AddForce(transform.forward * v * force);
                if (_speed > maxSpeed * (boost ? boostMultiplier : 1f))
                    _rb.linearVelocity = _rb.linearVelocity.normalized * maxSpeed * (boost ? boostMultiplier : 1f);
            }
            else
            {
                _rb.linearDamping = drag;
            }

            // Cosmetic wobble: lean into turns and shiver at top speed.
            if (_visual != null)
            {
                float lean = -h * authority * wobbleAmount * 0.4f;
                float shiver = _speed > maxSpeed * 0.7f ? Mathf.Sin(Time.time * 25f) * 1.5f : 0f;
                Quaternion target = Quaternion.Euler(0, 0, lean + shiver);
                _visual.localRotation = Quaternion.Slerp(_visual.localRotation, target, 10f * Time.fixedDeltaTime);
            }
        }

        void OnCollisionEnter(Collision col)
        {
            var lambo = col.gameObject.GetComponentInParent<LamborghiniAI>();
            if (lambo != null)
                lambo.OnBonked(_rb.linearVelocity.magnitude);
        }
    }
}