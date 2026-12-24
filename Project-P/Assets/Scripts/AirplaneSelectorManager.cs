using UnityEngine;

public class AirplaneSelectorManager : MonoBehaviour
{
    [Header("5종의 비행기 Prefab Variant 등록")]
    [SerializeField] private GameObject[] airplanePrefabs;
    [SerializeField] private AirplaneDataSO[] airplaneDataList; // UI 표시용 매칭 데이터

    [Header("스폰 및 카메라 설정")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private CameraFollow2D mainCameraFollow;

    private GameObject currentSpawnedPlane;
    private int selectedIndex = 0;
    private bool hasStarted = false;

    private void Start()
    {
        // 씬에 미리 배치된 비행기가 있다면 제거하고 선택 대기 상태로 시작
        GameObject existing = GameObject.Find("Airplane");
        if (existing != null) Destroy(existing);

        // 첫 번째 비행기 미리보기 스폰 (조작은 출발 버튼 누르기 전까지 비활성화)
        SpawnPreviewPlane(0);
    }

    private void SpawnPreviewPlane(int index)
    {
        if (airplanePrefabs == null || airplanePrefabs.Length == 0) return;

        if (currentSpawnedPlane != null)
        {
            Destroy(currentSpawnedPlane);
        }

        selectedIndex = index;
        Vector3 pos = spawnPoint != null ? spawnPoint.position : new Vector3(0f, -0.5f, 0f);
        currentSpawnedPlane = Instantiate(airplanePrefabs[index], pos, Quaternion.identity);

        // 출발 전에는 물리/조작 정지
        var controller = currentSpawnedPlane.GetComponent<AirplaneController2D>();
        var rb = currentSpawnedPlane.GetComponent<Rigidbody2D>();
        if (controller != null) controller.enabled = false;
        if (rb != null) rb.simulated = false;

        // 카메라 타겟 연결
        if (mainCameraFollow != null)
        {
            SetCameraTarget(currentSpawnedPlane.transform);
        }
    }

    private void StartFlight()
    {
        if (currentSpawnedPlane == null) return;

        hasStarted = true;
        var controller = currentSpawnedPlane.GetComponent<AirplaneController2D>();
        var rb = currentSpawnedPlane.GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = true;
        if (controller != null) controller.enabled = true;
    }

    // CameraFollow2D의 private target 필드에 접근하기 위한 헬퍼
    private void SetCameraTarget(Transform newTarget)
    {
        var field = typeof(CameraFollow2D).GetField("target", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null) field.SetValue(mainCameraFollow, newTarget);
    }

    private void OnGUI()
    {
        if (airplanePrefabs == null || airplanePrefabs.Length == 0) return;

        GUIStyle boxStyle = new GUIStyle(GUI.skin.box) { fontSize = 14 };
        GUIStyle btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 14 };
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };

        if (!hasStarted)
        {
            // 출발 전 기종 선택 패널
            GUILayout.BeginArea(new Rect(20, 20, 340, 380), "출발 전 비행기 기종 선택", boxStyle);
            GUILayout.Space(25);

            for (int i = 0; i < airplanePrefabs.Length; i++)
            {
                string label = (airplaneDataList != null && i < airplaneDataList.Length && airplaneDataList[i] != null)
                    ? $"{i + 1}. {airplaneDataList[i].planeName}"
                    : $"{i + 1}. {airplanePrefabs[i].name}";

                if (i == selectedIndex) label = "▶ " + label;

                if (GUILayout.Button(label, btnStyle, GUILayout.Height(32)))
                {
                    SpawnPreviewPlane(i);
                }
            }

            GUILayout.Space(10);

            // 선택된 기종 스펙 표시
            if (airplaneDataList != null && selectedIndex < airplaneDataList.Length && airplaneDataList[selectedIndex] != null)
            {
                AirplaneDataSO data = airplaneDataList[selectedIndex];
                GUILayout.Label($"[{data.planeName}]", titleStyle);
                GUILayout.Label(data.description);
                GUILayout.Label($"가속도: {data.acceleration} | 최고속도: {data.maxSpeed}");
                GUILayout.Label($"이륙속도: {data.takeoffSpeed} | 선회력: {data.pitchSpeed}");
            }

            GUILayout.Space(15);
            GUI.backgroundColor = Color.green;
            if (GUILayout.Button("이 기종으로 출발하기 (Start)", btnStyle, GUILayout.Height(40)))
            {
                StartFlight();
            }
            GUI.backgroundColor = Color.white;

            GUILayout.EndArea();
        }
        else
        {
            // 비행 중 기종 재선택(리셋) 버튼
            if (GUI.Button(new Rect(20, 20, 160, 35), "기종 다시 선택하기", btnStyle))
            {
                hasStarted = false;
                SpawnPreviewPlane(selectedIndex);
            }
        }
    }
}
