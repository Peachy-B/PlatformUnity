using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Crest2D.Editor
{
    public static class CrestSceneBuilder
    {
        const string Menu = "Tools/Crest 2D/Build Race Scene";

        [MenuItem(Menu, true)]
        static bool Available() => !EditorApplication.isPlayingOrWillChangePlaymode &&
            PrefabStageUtility.GetCurrentPrefabStage() == null;

        [MenuItem(Menu)]
        static void Build()
        {
            var scene = SceneManager.GetActiveScene();
            CrestRace race = null;
            Camera camera = null;
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var candidate in root.GetComponentsInChildren<CrestRace>(true))
                {
                    if (race)
                    {
                        Debug.LogError("Multiple CrestRace components in this scene. Keep one manager.");
                        return;
                    }
                    race = candidate;
                }
                foreach (var cam in root.GetComponentsInChildren<Camera>())
                    if (cam.enabled && cam.CompareTag("MainCamera")) camera = cam;
            }
            if (race && race.Built)
            {
                Selection.activeGameObject = race.gameObject;
                Debug.Log("Crest 2D scene already built.", race);
                return;
            }
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Build Crest 2D");
            if (!race)
            {
                var manager = new GameObject("GameManager");
                Undo.RegisterCreatedObjectUndo(manager, "Create manager");
                race = Undo.AddComponent<CrestRace>(manager);
            }
            if (!camera)
            {
                var cam = new GameObject("Main Camera");
                cam.tag = "MainCamera";
                camera = cam.AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = 10;
                cam.transform.position = new Vector3(0,3,-10);
                Undo.RegisterCreatedObjectUndo(cam,"Create camera");
            }
            var world = new GameObject("Crest 2D World");
            Undo.RegisterCompleteObjectUndo(race, "Assign scene references");
            race.raceCamera = camera;
            race.BuildScene(world.transform);
            Undo.RegisterCreatedObjectUndo(world, "Create courses and truck");
            PrefabUtility.RecordPrefabInstancePropertyModifications(race);
            EditorUtility.SetDirty(race);
            EditorSceneManager.MarkSceneDirty(scene);
            Undo.CollapseUndoOperations(group);
            Selection.activeGameObject = world.transform.GetChild(0).gameObject;
            var view = SceneView.lastActiveSceneView;
            if (view) view.LookAt(new Vector3(4,1,0),Quaternion.identity,12,true);
        }

        [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected)]
        static void Preview(CrestRace race, GizmoType type)
        {
            if (!race.Built) return;
            var truck = race.GetComponentInChildren<TruckMotor>();
            var data = new SerializedObject(race);
            if (!truck) truck = data.FindProperty("truck").objectReferenceValue as TruckMotor;
            if (!truck) return;
            var old = Gizmos.matrix;
            Gizmos.matrix = truck.transform.localToWorldMatrix;
            Gizmos.color = Color.yellow;
            foreach (var box in truck.GetComponents<BoxCollider2D>())
                Gizmos.DrawWireCube(box.offset,box.size);
            Gizmos.color = Color.cyan;
            foreach (var wheel in truck.GetComponents<CircleCollider2D>())
                Gizmos.DrawWireSphere(wheel.offset,wheel.radius);
            Gizmos.matrix = old;
            var courses = data.FindProperty("courses");
            for (int i=0;i<courses.arraySize;i++)
            {
                var entry = courses.GetArrayElementAtIndex(i);
                var root = entry.FindPropertyRelative("root").objectReferenceValue as GameObject;
                if (!root || !root.activeInHierarchy) continue;
                Gizmos.color = Color.white;
                foreach (var edge in root.GetComponentsInChildren<EdgeCollider2D>())
                {
                    var points = edge.points;
                    for(int j=1;j<points.Length;j++)
                        Gizmos.DrawLine(edge.transform.TransformPoint(points[j-1]+edge.offset),
                            edge.transform.TransformPoint(points[j]+edge.offset));
                }
                foreach (Transform child in root.transform)
                    if (!child.GetComponent<Collider2D>()) Handles.Label(child.position, child.name);
            }
        }
    }
}
