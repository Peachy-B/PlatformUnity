using UnityEngine;

// 제트기 기본 출격 + 기관총/미사일 프리팹 선택 매니저
public class LoadoutSelectorManager : MonoBehaviour
{
    [Header("기본 출격 기체 (초음속 전투기 Jet)")]
    [SerializeField] private GameObject defaultJetPrefab;

    [Header("선택 가능한 기관총 프리팹 목록")]
    [SerializeField] private GameObject[] gunPrefabs;

    [Header("선택 가능한 유도미사일 프리팹 목록")]
    [SerializeField] private GameObject[] missilePrefabs;

    [Header("스폰 및 카메라 설정")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private CameraFollow2D mainCameraFollow;

    private GameObject currentSpawnedJet;
    private int selectedGunIndex = 0;
    private int selectedMissileIndex = 0;
    private bool hasStarted = false;

    private void Start()
    {
        GameObject existing = GameObject.Find("Airplane");
        if (existing != null) Destroy(existing);

        SpawnPreviewJet();
    }

    private void SpawnPreviewJet()
    {
        if (defaultJetPrefab == null) return;

        if (currentSpawnedJet != null)
        {
            Destroy(currentSpawnedJet);
        }

        Vector3 pos = spawnPoint != null ? spawnPoint.position : new Vector3(0f, -0.5f, 0f);
        currentSpawnedJet = Instantiate(defaultJetPrefab, pos, Quaternion.identity);

        // 출발 전에는 물리/조작 정지
        var controller = currentSpawnedJet.GetComponent<AirplaneController2D>();
        var rb = currentSpawnedJet.GetComponent<Rigidbody2D>();
        if (controller != null) controller.enabled = false;
        if (rb != null) rb.simulated = false;

        if (mainCameraFollow != null)
        {
            var field = typeof(CameraFollow2D).GetField("target", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null) field.SetValue(mainCameraFollow, currentSpawnedJet.transform);
        }
    }

    private void StartSortie()
    {
        if (currentSpawnedJet == null) return;

        hasStarted = true;

        // 선택한 기관총과 미사일 프리팹을 제트기에 장착
        var combat = currentSpawnedJet.GetComponent<PlayerCombat2D>();
        if (combat != null)
        {
            GameObject chosenGun = (gunPrefabs != null && gunPrefabs.Length > 0) ? gunPrefabs[selectedGunIndex] : null;
            GameObject chosenMissile = (missilePrefabs != null && missilePrefabs.Length > 0) ? missilePrefabs[selectedMissileIndex] : null;
            combat.EquipWeapons(chosenGun, chosenMissile);
        }

        var controller = currentSpawnedJet.GetComponent<AirplaneController2D>();
        var rb = currentSpawnedJet.GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = true;
        if (controller != null) controller.enabled = true;
    }

    private void OnGUI()
    {
        GUIStyle boxStyle = new GUIStyle(GUI.skin.box) { fontSize = 14 };
        GUIStyle btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 13 };
        GUIStyle headerStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold };
        GUIStyle descStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true };

        if (!hasStarted)
        {
            GUILayout.BeginArea(new Rect(20, 20, 380, 490), "제트기 무장 로드아웃 선택", boxStyle);
            GUILayout.Space(25);

            // 1. 기관총 선택 영역
            GUILayout.Label("■ 1. 기관총 선택 [Z Hold]", headerStyle);
            if (gunPrefabs != null)
            {
                for (int i = 0; i < gunPrefabs.Length; i++)
                {
                    if (gunPrefabs[i] == null) continue;
                    var b = gunPrefabs[i].GetComponent<Bullet2D>();
                    string gName = b != null ? b.weaponName : gunPrefabs[i].name;
                    if (i == selectedGunIndex) gName = "▶ " + gName;

                    if (GUILayout.Button(gName, btnStyle, GUILayout.Height(28)))
                    {
                        selectedGunIndex = i;
                    }
                }

                if (selectedGunIndex < gunPrefabs.Length && gunPrefabs[selectedGunIndex] != null)
                {
                    var b = gunPrefabs[selectedGunIndex].GetComponent<Bullet2D>();
                    if (b != null)
                    {
                        GUILayout.Label($"{b.weaponDesc}\n(추가 탄속: +{b.muzzleSpeed} | 데미지: {b.damage} | 연사: {b.fireCooldown}s)", descStyle);
                    }
                }
            }

            GUILayout.Space(12);

            // 2. 미사일 선택 영역
            GUILayout.Label("■ 2. 유도 미사일 선택 [X]", headerStyle);
            if (missilePrefabs != null)
            {
                for (int i = 0; i < missilePrefabs.Length; i++)
                {
                    if (missilePrefabs[i] == null) continue;
                    var m = missilePrefabs[i].GetComponent<HomingMissile2D>();
                    string mName = m != null ? m.weaponName : missilePrefabs[i].name;
                    if (i == selectedMissileIndex) mName = "▶ " + mName;

                    if (GUILayout.Button(mName, btnStyle, GUILayout.Height(28)))
                    {
                        selectedMissileIndex = i;
                    }
                }

                if (selectedMissileIndex < missilePrefabs.Length && missilePrefabs[selectedMissileIndex] != null)
                {
                    var m = missilePrefabs[selectedMissileIndex].GetComponent<HomingMissile2D>();
                    if (m != null)
                    {
                        GUILayout.Label($"{m.weaponDesc}\n(속도: {m.speed} | 선회력: {m.turnSpeed} | 데미지: {m.damage} | 쿨타임: {m.fireCooldown}s)", descStyle);
                    }
                }
            }

            GUILayout.Space(15);
            GUI.backgroundColor = Color.green;
            if (GUILayout.Button("제트기 출격하기 (Start)", btnStyle, GUILayout.Height(40)))
            {
                StartSortie();
            }
            GUI.backgroundColor = Color.white;

            GUILayout.EndArea();
        }
        else
        {
            if (GUI.Button(new Rect(20, 20, 170, 35), "무장 다시 선택하기", btnStyle))
            {
                hasStarted = false;
                // 기존 적기 정리
                foreach (var e in FindObjectsByType<EnemyAircraft2D>(FindObjectsSortMode.None))
                {
                    Destroy(e.gameObject);
                }
                SpawnPreviewJet();
            }
        }
    }
}
