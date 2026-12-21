using UnityEngine;

namespace Crest2D
{
    // Attach only this script to an empty GameObject in a blank scene.
    public sealed class CrestRace : MonoBehaviour
    {
        TruckInput controls;
        [SerializeField] TruckMotor truck;
        GameObject course;
        
        Rigidbody2D bridge;
        float checkpoint, finish, elapsed, oldScale, tilt, previousX;
        int stage, resets;
        bool running, paused, complete, saved, requested;
        const string Prefix = "Crest2D.";
        string Key => Prefix + stage;

        [System.Serializable]
        public class CourseData
        {
            public GameObject root;
            public Transform start, checkpoint, finish;
            public Rigidbody2D bridge;
        }
        [SerializeField] CourseData[] courses;
        [Range(1,3)] public int initialStage = 1;
        public bool Built => truck && courses != null && courses.Length == 3;
        CourseData active;
        Vector2[][] paths;

        public Camera raceCamera;
        Vector2 viewCenter;
        void LateUpdate()
        {
            if (!raceCamera) return;
            var p = truck.Body.position;
            float aspect = Mathf.Max(.1f, raceCamera.aspect);
            float size = Mathf.Max(8, 14 / aspect);
            float halfWidth = size * aspect;
            // Hold the view still until the truck crosses the right or left boundary.
            viewCenter.x = Mathf.Clamp(viewCenter.x, p.x - halfWidth*.16f, p.x + halfWidth*.65f);
            viewCenter.y = Mathf.Clamp(viewCenter.y, p.y - size*.25f, p.y + size*.42f);
            raceCamera.orthographic = true;
            raceCamera.orthographicSize = size;
            raceCamera.transform.SetPositionAndRotation(
                new Vector3(viewCenter.x, viewCenter.y, -10), Quaternion.identity);
        }
        void Awake()
        {
            controls = new TruckInput();
            if (!raceCamera) raceCamera = Camera.main;
            if (!raceCamera) raceCamera = FindFirstObjectByType<Camera>();
            if (!raceCamera) raceCamera = new GameObject("Race Camera").AddComponent<Camera>();
            if (!Built) BuildScene(transform);
            truck.Bind();
            Load(initialStage - 1);
        }

        void OnEnable()
        {
            if (controls == null)
            {
                // Restore runtime-only input actions and track caches after a script reload.
                controls = new TruckInput();
                truck.Bind();
                active = courses[stage];
                CachePaths();
            }
            controls.Enable();
        }
        void OnDisable()
        {
            controls?.Disable();
            if (paused) Pause();
        }
        void OnDestroy() => controls?.Dispose();

        void Load(int index)
        {
            if (paused) Pause();
            stage = index;
            for (int i=0; i<courses.Length; i++) courses[i].root.SetActive(i == stage);
            active = courses[index];
            bridge = active.bridge;
            checkpoint = active.checkpoint.position.x;
            finish = active.finish.position.x;
            CachePaths();
            tilt = elapsed = 0;
            resets = 0;
            running = saved = complete = requested = false;
            Respawn(false);
        }

        void CachePaths()
        {
            var tracks = active.root.GetComponentsInChildren<EdgeCollider2D>();
            paths = new Vector2[tracks.Length][];
            for (int i=0; i<tracks.Length; i++)
            {
                var edge = tracks[i];
                paths[i] = edge.points;
                for (int j=0; j<paths[i].Length; j++)
                    paths[i][j] = edge.transform.TransformPoint(paths[i][j]+edge.offset);
            }
        }

        public void BuildScene(Transform parent)
        {
            if (Built) return;
            truck = new GameObject("Monster Truck").AddComponent<TruckMotor>();
            truck.transform.SetParent(parent, false);
            truck.transform.position = new Vector3(0,1.25f,0);
            truck.Build();
            courses = new CourseData[3];
            for (int i=0;i<3;i++) courses[i] = CreateCourse(parent,i);
        }

        Transform Marker(string label, float x, float y)
        {
            var t = Child(label).transform;
            t.position = new Vector3(x,y,0);
            return t;
        }

        CourseData CreateCourse(Transform parent, int stage)
        {
            course = new GameObject("Course " + (stage+1));
            course.transform.SetParent(parent,false);
            bridge = null;
            if (stage == 0)
            {
                checkpoint = 170;
                // A lower road catches short jumps.
                Road(-12,0, 38,0, 58,5, 74,5, 96,0, 120,0, 136,3, 152,0,
                    200,0, 213,5, 214,-2, 225,-2, 236,2, 246,2, 268,0,
                    293,0, 315,5, 334,5, 360,0, 406,0);
            }
            else if (stage == 1)
            {
                checkpoint = 120;
                Road(-12,0, 24,0, 25,.35f, 30,.35f, 31,.75f, 37,.75f,
                    38,1.2f, 52,1.2f, 70,9, 80,9, 104,0, 145,0);
                Ground(157,0, 190,0, 210,6, 218,6, 245,0, 290,0);
                bridge = Child("Tilting platform").AddComponent<Rigidbody2D>();
                bridge.bodyType = RigidbodyType2D.Kinematic;
                bridge.transform.position = new Vector3(151,-.2f,0);
                bridge.gameObject.AddComponent<BoxCollider2D>().size = new Vector2(12,.4f);
            }
            else
            {
                checkpoint = 104;
                Road(-12,0, 22,0, 29,2, 37,0, 45,2, 54,0, 64,3, 77,0,
                    134,0, 146,5);
                Ground(154,3, 160,3, 178,0, 205,0, 230,10, 270,10);
            }
            var data = new CourseData {
                root = course, bridge = bridge,
                start = Marker("Start",0,1.25f),
                checkpoint = Marker("Checkpoint",checkpoint,1.25f),
                finish = Marker("Finish",finish,stage == 2 ? 10 : 0)
            };
            course.SetActive(stage == initialStage-1);
            return data;

        }

        GameObject Child(string label)
        {
            var item = new GameObject(label);
            item.transform.SetParent(course.transform, false);
            return item;
        }

        
        void Road(params float[] xy)
        {
            
            Ground(xy);
        }
        Vector2[] Ground(params float[] xy)
        {
            var points = new Vector2[xy.Length / 2];
            for (int i = 0; i < points.Length; i++)
                points[i] = new Vector2(xy[i*2], xy[i*2+1]);
            Child("Track").AddComponent<EdgeCollider2D>().points = points;
            finish = points[points.Length-1].x - 14;

            return points;
        }

        void Respawn(bool count)
        {
            Vector2 spawn = (saved ? active.checkpoint : active.start).position;
            previousX = spawn.x;
            viewCenter = spawn + new Vector2(6, 1.5f);
            truck.Body.simulated = true;
            truck.Place(spawn);
            if (count) resets++;
            requested = false;
            if (bridge) { tilt = 0; bridge.rotation = 0; bridge.angularVelocity = 0; }
        }

        void Pause()
        {
            if (!paused) oldScale = Time.timeScale;
            paused = !paused;
            Time.timeScale = paused ? 0 : oldScale;
        }

        void Update()
        {
            if (complete)
            {
                if (controls.select.WasPressedThisFrame()) Load((stage + 1) % 3);
                else if (controls.reset.WasPressedThisFrame()) Load(stage);
                return;
            }
            if (controls.pause.WasPressedThisFrame()) Pause();
            if (controls.reset.WasPressedThisFrame())
            {
                if (paused) Load(stage);
                else requested = true;
            }
        }

        void FixedUpdate()
        {
            if (paused || complete) return;
            float dt = Time.fixedDeltaTime;
            float gas = controls.gas.ReadValue<float>();
            float brake = controls.brake.ReadValue<float>();
            if (gas > .01f || brake > .01f) running = true;
            if (running) elapsed += dt;
            Vector2 p = truck.Body.position;
            float limit = active.start.position.x - 6;
            if (p.x <= limit && p.y > -2 && !requested)
            {
                truck.Body.position = new Vector2(limit,p.y);
                truck.Body.linearVelocityX = Mathf.Max(0,truck.Body.linearVelocityX);
                brake = 0;
            }
            if (requested || p.y < -7 || p.x < active.start.position.x - 9 ||
                truck.Step(gas, brake, controls.pitch.ReadValue<float>(), dt))
            {
                Respawn(true);
                return;
            }
            if (bridge)
            {
                float target = Mathf.Abs(p.x - bridge.position.x) < 6 && p.y < bridge.position.y + 2.5f && p.y > bridge.position.y
                    ? (bridge.position.x - p.x) * 1.1f : 0;
                tilt = Mathf.MoveTowards(tilt, target, 24 * dt);
                bridge.MoveRotation(tilt);
            }
            // Center crossing avoids double events from the four truck colliders.
            if (previousX < checkpoint && p.x >= checkpoint) saved = true;
            if (previousX < finish && p.x >= finish && p.y > -1)
            {
                complete = true;
                truck.Body.linearVelocity = Vector2.zero;
                truck.Body.angularVelocity = 0;
                truck.Body.simulated = false;
                if (elapsed < PlayerPrefs.GetFloat(Key, float.MaxValue))
                    PlayerPrefs.SetFloat(Key, elapsed);
                PlayerPrefs.SetInt(Prefix+"open", Mathf.Clamp(stage+2, PlayerPrefs.GetInt(Prefix+"open",1), 3));
                PlayerPrefs.Save();
            }
            previousX = p.x;
        }

        // Minimal debug view. No sprites, materials, camera scripts or VFX.
        float scale;
        Vector2 origin;
        Vector2 ScreenPoint(Vector2 p) => origin + new Vector2(p.x, -p.y) * scale;
        void Line(Vector2 a, Vector2 b, float width, Color color)
        {
            Vector2 start = ScreenPoint(a), delta = ScreenPoint(b) - start;
            var matrix = GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y, delta.x)*Mathf.Rad2Deg, start);
            GUI.color = color;
            GUI.DrawTexture(new Rect(start.x,start.y-width/2,delta.magnitude,width), Texture2D.whiteTexture);
            GUI.matrix = matrix;
            GUI.color = Color.white;
        }
        void DrawRoad(Vector2[] path)
        {
            if (path == null) return;
            for (int i=1; i<path.Length; i++)
                Line(path[i-1], path[i], 4, Color.white);
        }
        void DrawTruck()
        {
            // Collider offsets are local. Convert them to world space before projection.
            foreach (var part in parts)
            {
                Vector2 center = truck.Body.GetRelativePoint(part.offset);
                if (part is BoxCollider2D box)
                {
                    Vector2 half = truck.Body.GetRelativeVector(Vector2.right * box.size.x/2);
                    Line(center-half, center+half, box.size.y*scale, Color.yellow);
                }
                else if (part is CircleCollider2D circle)
                {
                    var last = center + Vector2.right * circle.radius;
                    for (int i=1; i<=24; i++)
                    {
                        float angle = i*Mathf.PI/12;
                        var point = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle))*circle.radius;
                        Line(last, point, 3, Color.cyan);
                        last = point;
                    }
                }
            }
        }
        Collider2D[] parts;
        void OnGUI()
        {
            if (parts == null) parts = truck.GetComponents<Collider2D>();
            var p = truck.Body.position;
            if (!raceCamera) return;

            if (raceCamera)
            {
                scale = raceCamera.pixelHeight / (2 * raceCamera.orthographicSize);
                var zero = raceCamera.WorldToScreenPoint(Vector3.zero);
                origin = new Vector2(zero.x, Screen.height-zero.y);
            }
            if (Event.current.type == EventType.Repaint)
            {
                foreach (var path in paths) DrawRoad(path);
                float startX = active.start.position.x;
                int first = Mathf.Max(0, Mathf.FloorToInt((p.x-startX-Screen.width/scale)/5));
                for (int i=first; i<=first+Mathf.CeilToInt(Screen.width/scale*.4f)+2; i++)
                {
                    var mark = new Vector2(startX + 5*i, active.start.position.y - 1.25f);
                    Line(mark, mark-Vector2.up*.6f, 2, Color.white);
                    Vector2 label = ScreenPoint(mark-Vector2.up*.65f);
                    GUI.Label(new Rect(label.x-8,label.y,90,24), i==0 ? "START" : (i*5)+" m");
                }
                if (bridge)
                {
                    Vector2 half = bridge.GetRelativeVector(Vector2.right*bridge.GetComponent<BoxCollider2D>().size.x*.5f);
                    Line(bridge.position-half, bridge.position+half, .4f*scale, Color.white);
                }
                Line((Vector2)active.checkpoint.position - Vector2.up*1.25f, (Vector2)active.checkpoint.position + Vector2.up*3, 5, saved ? Color.green : Color.gray);
                float h = active.finish.position.y;
                Line(new Vector2(finish,h), new Vector2(finish,h+5), 6, Color.red);
                DrawTruck();
                var body = truck.Body;
                Vector2 nose = body.GetRelativePoint(new Vector2(1.72f,0));
                Line(body.GetRelativePoint(new Vector2(1.37f,.21f)),nose,3,Color.black);
                Line(body.GetRelativePoint(new Vector2(1.37f,-.21f)),nose,3,Color.black);
            }
            GUILayout.BeginArea(new Rect(10,10,Mathf.Min(530, Screen.width-20), 260), GUI.skin.box);
            GUILayout.Label($"STAGE {stage+1}/3   X {p.x-active.start.position.x:F1} m   VX {truck.Body.linearVelocity.x:+0.0;-0.0;0}    {Mathf.Clamp01(p.x/finish):P0}    {elapsed:F2} s    Resets {resets}    CP {(saved ? "YES":"NO")}");
            if (complete || paused)
            {
                GUILayout.Label(complete ? $"FINISH    Best {PlayerPrefs.GetFloat(Key):F2} s" : "PAUSED");
                if (complete && stage == 2)
                    for (int i=0;i<3;i++) GUILayout.Label($"Stage {i+1}    {PlayerPrefs.GetFloat(Prefix+i):F2} s");
                if (complete && GUILayout.Button(stage == 2 ? "First stage [Enter]" : "Next [Enter]")) Load((stage+1)%3);
                else if (paused && GUILayout.Button("Resume [Esc]")) Pause();
                if (GUILayout.Button("Restart [R]")) Load(stage);
                int unlocked = Mathf.Min(3, PlayerPrefs.GetInt(Prefix+"open",1));
                GUILayout.BeginHorizontal();
                for (int i=0;i<unlocked;i++)
                    if (GUILayout.Button("Stage " + (i+1))) Load(i);
                GUILayout.EndHorizontal();
            }
            else GUILayout.Label("W Gas    S Brake / Reverse    A/D Tilt    R Reset    Esc Menu");
            GUILayout.EndArea();
        }
    }
}






