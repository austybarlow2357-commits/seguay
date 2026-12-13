using System.Collections;
using UnityEngine;

namespace Seguay
{
    /// <summary>
    /// Builds the whole game procedurally: mall architecture, the cop on his
    /// Segway, the Lamborghini fleet, camera, and HUD. Drop on a GameObject in
    /// an empty scene and press Play.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Rules")]
        public int lamborghiniCount = 6;
        public float roundSeconds = 90f;
        public int hitsToWin = 15;

        [Header("Mall")]
        public Vector2 mallSize = new Vector2(130f, 90f); // x, z
        public float wallHeight = 10f;

        public Transform Player => _player;

        Rigidbody _playerRb;
        Transform _player;
        Transform _cam;
        int _score;
        float _timeLeft;
        bool _roundOver;
        float _speedRamp;

        void Start()
        {
            _timeLeft = roundSeconds;
            BuildMall();
            SpawnPlayer();
            SpawnLamborghinis();
            _cam = Camera.main.transform;
        }

        void Update()
        {
            if (_roundOver)
            {
                if (Input.GetKeyDown(KeyCode.R)) Restart();
                return;
            }

            _timeLeft -= Time.deltaTime;
            _speedRamp += Time.deltaTime * 0.01f; // the fleet slowly gets faster all round
            if (_timeLeft <= 0f)
            {
                _timeLeft = 0f;
                _roundOver = true;
            }

            // Third-person chase camera.
            if (_player != null && _cam != null)
            {
                Vector3 desired = _player.position - _player.forward * 9f + Vector3.up * 5f;
                _cam.position = Vector3.Lerp(_cam.position, desired, 6f * Time.deltaTime);
                _cam.rotation = Quaternion.Slerp(_cam.rotation,
                    Quaternion.LookRotation(_player.position + Vector3.up * 1.5f - _cam.position), 8f * Time.deltaTime);
            }
        }

        void OnGUI()
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 26,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = Color.white;

            GUI.Label(new Rect(0, 12, Screen.width, 40),
                $"BONKS: {_score} / {hitsToWin}     TIME: {Mathf.CeilToInt(_timeLeft)}s", style);

            if (_roundOver)
            {
                var big = new GUIStyle(style) { fontSize = 64 };
                string msg = _score >= hitsToWin
                    ? "SHIFT COMPLETE.\nTHE MALL IS SAFE(ISH)."
                    : "TIME'S UP.\nTHE LAMBOGHINIS WIN.";
                GUI.Label(new Rect(0, Screen.height * 0.3f, Screen.width, 160), msg, big);
                GUI.Label(new Rect(0, Screen.height * 0.55f, Screen.width, 40), "Press R to re-patrol", style);
            }
        }

        // ---- world building -------------------------------------------------

        void BuildMall()
        {
            float hx = mallSize.x * 0.5f, hz = mallSize.y * 0.5f;

            // Floor: polished tile.
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.position = Vector3.zero;
            floor.transform.localScale = new Vector3(mallSize.x, 0.2f, mallSize.y);
            floor.GetComponent<MeshRenderer>().sharedMaterial =
                Mats.Get("floor", new Color(0.82f, 0.78f, 0.72f), 0.9f);
            Destroy(floor.GetComponent<BoxCollider>()); // physics layer handled by a big plane below
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.down * 0.01f;
            ground.transform.localScale = new Vector3(mallSize.x / 10f, 1, mallSize.y / 10f);
            Destroy(ground.GetComponent<MeshRenderer>());

            // Walls.
            Color wallColor = new Color(0.9f, 0.88f, 0.85f);
            BuildWall("Wall_N", new Vector3(0, wallHeight / 2, hz), new Vector3(mallSize.x, wallHeight, 1f), wallColor);
            BuildWall("Wall_S", new Vector3(0, wallHeight / 2, -hz), new Vector3(mallSize.x, wallHeight, 1f), wallColor);
            BuildWall("Wall_E", new Vector3(hx, wallHeight / 2, 0), new Vector3(1f, wallHeight, mallSize.y), wallColor);
            BuildWall("Wall_W", new Vector3(-hx, wallHeight / 2, 0), new Vector3(1f, wallHeight, mallSize.y), wallColor);

            // Storefronts: colorful facades + awnings along the north and south walls.
            var storefrontColors = new[]
            {
                new Color(0.85f, 0.3f, 0.3f), new Color(0.3f, 0.55f, 0.85f),
                new Color(0.9f, 0.7f, 0.2f),  new Color(0.45f, 0.75f, 0.45f),
                new Color(0.7f, 0.4f, 0.8f)
            };
            for (int i = 0; i < 8; i++)
            {
                float x = Mathf.Lerp(-hx + 9f, hx - 9f, i / 7f);
                foreach (float zSign in new[] { 1f, -1f })
                {
                    var shop = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    shop.name = "Shopfront";
                    shop.transform.position = new Vector3(x, 3.5f, zSign * (hz - 1f));
                    shop.transform.localScale = new Vector3(12f, 7f, 1.6f);
                    shop.GetComponent<MeshRenderer>().sharedMaterial = Mats.Get(
                        "shop_" + (i % storefrontColors.Length), storefrontColors[i % storefrontColors.Length], 0.2f);
                    Destroy(shop.GetComponent<BoxCollider>());

                    var awning = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    awning.name = "Awning";
                    awning.transform.position = new Vector3(x, 6.6f, zSign * (hz - 2.8f));
                    awning.transform.localScale = new Vector3(12.5f, 0.3f, 3f);
                    awning.GetComponent<MeshRenderer>().sharedMaterial = Mats.Get(
                        "awning", Color.white, 0.5f);
                    Destroy(awning.GetComponent<BoxCollider>());
                }
            }

            // Central fountain.
            var basin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            basin.name = "Fountain";
            basin.transform.position = new Vector3(0, 0.5f, 0);
            basin.transform.localScale = new Vector3(10f, 0.5f, 10f);
            basin.GetComponent<MeshRenderer>().sharedMaterial = Mats.Get("stone", new Color(0.6f, 0.6f, 0.62f), 0.4f);
            var water = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            water.name = "Water";
            water.transform.position = new Vector3(0, 0.95f, 0);
            water.transform.localScale = new Vector3(9f, 0.05f, 9f);
            water.GetComponent<MeshRenderer>().sharedMaterial = Mats.Get("water", new Color(0.2f, 0.55f, 0.9f), 1f);
            var spout = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spout.name = "Spout";
            spout.transform.position = new Vector3(0, 2f, 0);
            spout.transform.localScale = new Vector3(1f, 2f, 1f);
            spout.GetComponent<MeshRenderer>().sharedMaterial = Mats.Get("stone2", new Color(0.65f, 0.65f, 0.68f), 0.4f);
            foreach (var f in new[] { water, spout }) Destroy(f.GetComponent<MeshCollider>());
            // Basin keeps its MeshCollider as a solid obstacle.

            // Planters with fake trees, in a grid away from the middle.
            for (int px = -1; px <= 1; px++)
                for (int pz = -1; pz <= 1; pz++)
                {
                    if (px == 0 && pz == 0) continue;
                    var pos = new Vector3(px * mallSize.x * 0.28f, 0, pz * mallSize.y * 0.3f);
                    BuildPlanter(pos);
                }

            // Benches near planters.
            BuildBench(new Vector3(mallSize.x * 0.28f, 0, mallSize.y * 0.3f - 5f));
            BuildBench(new Vector3(-mallSize.x * 0.28f, 0, mallSize.y * 0.3f - 5f));

            // Ceiling + skylight glow panels.
            var ceiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ceiling.name = "Ceiling";
            ceiling.transform.position = new Vector3(0, wallHeight + 0.5f, 0);
            ceiling.transform.localScale = new Vector3(mallSize.x, 1f, mallSize.y);
            ceiling.GetComponent<MeshRenderer>().sharedMaterial = Mats.Get("ceiling", new Color(0.95f, 0.95f, 0.97f));
            Destroy(ceiling.GetComponent<BoxCollider>());

            var skyMat = Mats.Emissive("skylight", new Color(1f, 0.98f, 0.9f), 2.5f);
            for (int sx = -1; sx <= 1; sx++)
                for (int sz = -1; sz <= 1; sz++)
                {
                    var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    panel.name = "Skylight";
                    panel.transform.position = new Vector3(sx * mallSize.x * 0.3f, wallHeight - 0.05f, sz * mallSize.y * 0.3f);
                    panel.transform.localScale = new Vector3(mallSize.x * 0.2f, 0.1f, mallSize.y * 0.2f);
                    panel.GetComponent<MeshRenderer>().sharedMaterial = skyMat;
                    Destroy(panel.GetComponent<BoxCollider>());
                }
        }

        void BuildWall(string name, Vector3 pos, Vector3 scale, Color color)
        {
            var w = GameObject.CreatePrimitive(PrimitiveType.Cube);
            w.name = name;
            w.transform.position = pos;
            w.transform.localScale = scale;
            w.GetComponent<MeshRenderer>().sharedMaterial = Mats.Get("wall", color, 0.1f);
        }

        void BuildPlanter(Vector3 pos)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            box.name = "Planter";
            box.transform.position = pos + Vector3.up * 0.6f;
            box.transform.localScale = new Vector3(4f, 0.6f, 4f);
            box.GetComponent<MeshRenderer>().sharedMaterial = Mats.Get("planter", new Color(0.55f, 0.42f, 0.3f), 0.2f);

            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.position = pos + Vector3.up * 2f;
            trunk.transform.localScale = new Vector3(0.6f, 1.5f, 0.6f);
            trunk.GetComponent<MeshRenderer>().sharedMaterial = Mats.Get("trunk", new Color(0.4f, 0.3f, 0.2f));

            var leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaves.name = "Leaves";
            leaves.transform.position = pos + Vector3.up * 4.5f;
            leaves.transform.localScale = Vector3.one * 4f;
            leaves.GetComponent<MeshRenderer>().sharedMaterial =
                Mats.Get("leaves", new Color(0.25f, 0.6f, 0.25f), 0.1f);
        }

        void BuildBench(Vector3 pos)
        {
            var seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            seat.name = "Bench";
            seat.transform.position = pos + Vector3.up * 0.6f;
            seat.transform.localScale = new Vector3(4f, 0.25f, 1.2f);
            seat.GetComponent<MeshRenderer>().sharedMaterial = Mats.Get("bench", new Color(0.5f, 0.35f, 0.22f), 0.2f);
        }

        // ---- actors ----------------------------------------------------------

        void SpawnPlayer()
        {
            _player = SegwayFactory.Build("SegwayCop");
            _player.position = new Vector3(0, 0.05f, -mallSize.y * 0.3f);
            _playerRb = _player.GetComponent<Rigidbody>();
        }

        void SpawnLamborghinis()
        {
            for (int i = 0; i < lamborghiniCount; i++)
            {
                var lambo = LamborghiniFactory.Build("Lambo_" + i, i);
                lambo.GetComponent<LamborghiniAI>().Repaint(i);
                Vector2 p;
                do
                {
                    p = new Vector2(Random.Range(-55f, 55f), Random.Range(-35f, 35f));
                } while (p.magnitude < 16f);
                lambo.position = new Vector3(p.x, 0.05f, p.y);
                lambo.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
            }
        }

        public void RegisterHit(Vector3 where, float impactSpeed)
        {
            if (_roundOver) return;
            _score++;
            if (_score >= hitsToWin) _roundOver = true;
            // Pop a little star burst.
            var fx = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            fx.name = "BonkFX";
            fx.transform.position = where + Vector3.up * 2f;
            fx.transform.localScale = Vector3.one * 0.5f;
            fx.GetComponent<MeshRenderer>().sharedMaterial = Mats.Emissive("fx", new Color(1f, 0.9f, 0.2f), 4f);
            Destroy(fx.GetComponent<SphereCollider>());
            Destroy(fx, 0.35f);
        }

        void Restart()
        {
            _score = 0;
            _timeLeft = roundSeconds;
            _roundOver = false;
            foreach (var l in FindObjectsByType<LamborghiniAI>(FindObjectsSortMode.None))
            {
                l.enabled = true;
                var rb = l.GetComponent<Rigidbody>();
                rb.linearVelocity = Vector3.zero;
            }
            if (_playerRb != null) _playerRb.linearVelocity = Vector3.zero;
            _player.position = new Vector3(0, 0.05f, -mallSize.y * 0.3f);
            _player.rotation = Quaternion.identity;
        }
    }
}