using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public enum BiomeType
{
    사막,
    늪지,
    초원,
    얼음
}

[System.Serializable]
public class BiomeZoneConfig
{
    public BiomeType biome;
    public Vector2 center;
    public Vector2 size = new Vector2(24f, 16f);
    public Color groundColor = Color.white;
    public float playerSpeedMultiplier = 1.0f;
}

public class EcosystemSpawnerAndEditor : MonoBehaviour
{
    [Header("1. 초식동물 프리팹 자동 로드 경로")]
    [SerializeField] private string herbivorePrefabFolder = "Assets/Prefabs/Herbivores";
    [SerializeField] private List<GameObject> loadedPrefabs = new List<GameObject>();

    [Header("2. 주기적 소환 설정")]
    [SerializeField] private float spawnInterval = 3.0f;
    [SerializeField] private int initialSpawnCount = 8;
    [SerializeField] private int maxAliveCount = 25;

    [Header("3. 4대 바이옴 구역 설정 (사막, 늪지, 초원, 얼음)")]
    [SerializeField] private List<BiomeZoneConfig> biomeZones = new List<BiomeZoneConfig>()
    {
        new BiomeZoneConfig { biome = BiomeType.초원, center = new Vector2(-12f,  8f), size = new Vector2(24f, 16f), groundColor = new Color(0.24f, 0.55f, 0.26f, 1f), playerSpeedMultiplier = 1.0f },
        new BiomeZoneConfig { biome = BiomeType.늪지, center = new Vector2( 12f,  8f), size = new Vector2(24f, 16f), groundColor = new Color(0.22f, 0.36f, 0.28f, 1f), playerSpeedMultiplier = 0.65f },
        new BiomeZoneConfig { biome = BiomeType.사막, center = new Vector2(-12f, -8f), size = new Vector2(24f, 16f), groundColor = new Color(0.84f, 0.68f, 0.34f, 1f), playerSpeedMultiplier = 0.8f },
        new BiomeZoneConfig { biome = BiomeType.얼음, center = new Vector2( 12f, -8f), size = new Vector2(24f, 16f), groundColor = new Color(0.65f, 0.88f, 0.96f, 1f), playerSpeedMultiplier = 1.25f }
    };

    [Header("4. 시작 시 환경 오브젝트 배치 설정 (2D 기본 오브젝트 + 충돌)")]
    [SerializeField] private bool spawnEnvironmentOnStart = true;
    [SerializeField] private int obstaclesPerBiome = 5;
    [SerializeField] private LayerMask obstacleCollisionMask = ~0;

    private float spawnTimer;
    private readonly List<GameObject> aliveAnimals = new List<GameObject>();
    private Transform envRoot;
    private Transform animalRoot;

    private void Start()
    {
        envRoot = new GameObject("Runtime_Environment").transform;
        animalRoot = new GameObject("Runtime_Herbivores").transform;

        if (spawnEnvironmentOnStart)
        {
            BuildBiomeAreasAndObstacles();
        }

        for (int i = 0; i < initialSpawnCount; i++)
        {
            SpawnHerbivoreInMatchedBiome();
        }
    }

    private void Update()
    {
        aliveAnimals.RemoveAll(item => item == null);

        if (aliveAnimals.Count >= maxAliveCount) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnHerbivoreInMatchedBiome();
        }
    }

    public void BuildBiomeAreasAndObstacles()
    {
        if (envRoot == null) envRoot = new GameObject("Runtime_Environment").transform;

        for (int i = envRoot.childCount - 1; i >= 0; i--)
        {
            if (Application.isPlaying) Destroy(envRoot.GetChild(i).gameObject);
            else DestroyImmediate(envRoot.GetChild(i).gameObject);
        }

        Sprite squareSprite = CreatePrimitive2DSprite(false);
        Sprite circleSprite = CreatePrimitive2DSprite(true);

        foreach (var zone in biomeZones)
        {
            // 바이옴 바닥 구역 생성
            GameObject zoneObj = new GameObject($"Biome_{zone.biome}");
            zoneObj.transform.SetParent(envRoot);
            zoneObj.transform.position = new Vector3(zone.center.x, zone.center.y, 0f);
            zoneObj.transform.localScale = new Vector3(zone.size.x, zone.size.y, 1f);

            var zoneSr = zoneObj.AddComponent<SpriteRenderer>();
            zoneSr.sprite = squareSprite;
            zoneSr.color = zone.groundColor;
            zoneSr.sortingOrder = -10;

            var zoneCol = zoneObj.AddComponent<BoxCollider2D>();
            zoneCol.isTrigger = true;

            var biomeComp = zoneObj.AddComponent<BiomeZone>();
            SetBiomeZoneHabitat(biomeComp, MapBiomeToHabitat(zone.biome), zone.playerSpeedMultiplier);

            // 해당 바이옴 내부에 충돌 가능한 2D 기본 환경 오브젝트(바위/나무/빙산 등) 배치
            for (int i = 0; i < obstaclesPerBiome; i++)
            {
                Vector2 pos = GetRandomPointInZone(zone, 1.8f);
                bool isCircle = (i % 2 == 0);

                GameObject obs = new GameObject($"{zone.biome}_EnvObject_{i + 1}");
                obs.transform.SetParent(zoneObj.transform.parent);
                obs.transform.position = new Vector3(pos.x, pos.y, 0f);

                float scaleX = Random.Range(1.0f, 2.0f);
                float scaleY = isCircle ? scaleX : Random.Range(1.0f, 2.0f);
                obs.transform.localScale = new Vector3(scaleX, scaleY, 1f);

                var sr = obs.AddComponent<SpriteRenderer>();
                sr.sprite = isCircle ? circleSprite : squareSprite;
                sr.color = GetObstacleColor(zone.biome);
                sr.sortingOrder = 1;

                // 충돌 가능하도록 Trigger가 꺼진 Collider2D 부착
                if (isCircle)
                {
                    var cc = obs.AddComponent<CircleCollider2D>();
                    cc.isTrigger = false;
                }
                else
                {
                    var bc = obs.AddComponent<BoxCollider2D>();
                    bc.isTrigger = false;
                }
            }
        }
    }

    public void SpawnHerbivoreInMatchedBiome()
    {
        if (loadedPrefabs == null || loadedPrefabs.Count == 0) return;

        GameObject prefab = loadedPrefabs[Random.Range(0, loadedPrefabs.Count)];
        if (prefab == null) return;

        BiomeType targetBiome = ResolvePrefabBiome(prefab);
        BiomeZoneConfig targetZone = biomeZones.Find(z => z.biome == targetBiome);
        if (targetZone == null && biomeZones.Count > 0)
        {
            targetZone = biomeZones[0];
        }
        if (targetZone == null) return;

        Vector2 spawnPos = GetValidSpawnPosition(targetZone, 1.0f);
        GameObject spawned = Instantiate(prefab, spawnPos, Quaternion.identity, animalRoot);

        // 스폰 즉시 해당 바이옴 환경 효과 적용
        if (spawned.TryGetComponent<Herbivore>(out var herbivore))
        {
            herbivore.OnEnterBiome(MapBiomeToHabitat(targetZone.biome));
        }

        aliveAnimals.Add(spawned);
    }

    private BiomeType ResolvePrefabBiome(GameObject prefab)
    {
        // 1. 프리팹에 BiomeSpawnData 컴포넌트가 있으면 최우선으로 해당 바이옴 사용
        if (prefab.TryGetComponent<BiomeSpawnData>(out var spawnData))
        {
            return spawnData.spawnBiome;
        }

        // 2. 기존 Herbivore 스크립트의 habitat 데이터 매핑
        if (prefab.TryGetComponent<Herbivore>(out var herbivore))
        {
            switch (herbivore.GetHabitat())
            {
                case MovementHabitat.Desert:
                    return BiomeType.사막;
                case MovementHabitat.Water:
                    return BiomeType.늪지;
                case MovementHabitat.Ice:
                    return BiomeType.얼음;
                case MovementHabitat.Land:
                case MovementHabitat.Air:
                default:
                    return BiomeType.초원;
            }
        }

        return BiomeType.초원;
    }

    private MovementHabitat MapBiomeToHabitat(BiomeType biome)
    {
        return biome switch
        {
            BiomeType.사막 => MovementHabitat.Desert,
            BiomeType.늪지 => MovementHabitat.Water,
            BiomeType.얼음 => MovementHabitat.Ice,
            _ => MovementHabitat.Land
        };
    }

    private Color GetObstacleColor(BiomeType biome)
    {
        return biome switch
        {
            BiomeType.사막 => new Color(0.62f, 0.45f, 0.20f, 1f), // 사막 바위/선인장 톤
            BiomeType.늪지 => new Color(0.14f, 0.24f, 0.16f, 1f), // 늪지 고목/진흙더미 톤
            BiomeType.얼음 => new Color(0.85f, 0.96f, 1.00f, 1f), // 빙산/얼음 기둥 톤
            _ => new Color(0.38f, 0.40f, 0.36f, 1f)               // 초원 바위 톤
        };
    }

    private Vector2 GetValidSpawnPosition(BiomeZoneConfig zone, float checkRadius)
    {
        for (int attempt = 0; attempt < 15; attempt++)
        {
            Vector2 candidate = GetRandomPointInZone(zone, 1.2f);
            Collider2D hit = Physics2D.OverlapCircle(candidate, checkRadius, obstacleCollisionMask);
            if (hit == null || hit.isTrigger)
            {
                return candidate;
            }
        }
        return zone.center;
    }

    private Vector2 GetRandomPointInZone(BiomeZoneConfig zone, float padding)
    {
        float halfW = Mathf.Max(0.5f, zone.size.x * 0.5f - padding);
        float halfH = Mathf.Max(0.5f, zone.size.y * 0.5f - padding);
        return new Vector2(
            zone.center.x + Random.Range(-halfW, halfW),
            zone.center.y + Random.Range(-halfH, halfH)
        );
    }

    private void SetBiomeZoneHabitat(BiomeZone zone, MovementHabitat habitat, float speedMult)
    {
#if UNITY_EDITOR
        SerializedObject so = new SerializedObject(zone);
        so.FindProperty("zoneHabitat").enumValueIndex = (int)habitat;
        so.FindProperty("playerSpeedMultiplier").floatValue = speedMult;
        so.ApplyModifiedPropertiesWithoutUndo();
#else
        var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        typeof(BiomeZone).GetField("zoneHabitat", flags)?.SetValue(zone, habitat);
        typeof(BiomeZone).GetField("playerSpeedMultiplier", flags)?.SetValue(zone, speedMult);
#endif
    }

    private static Sprite CreatePrimitive2DSprite(bool isCircle)
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = (size - 1) * 0.5f;
        float radius = size * 0.48f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                if (isCircle)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    tex.SetPixel(x, y, dist <= radius ? Color.white : Color.clear);
                }
                else
                {
                    tex.SetPixel(x, y, Color.white);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

#if UNITY_EDITOR
    public void LoadPrefabsFromFolder()
    {
        loadedPrefabs.Clear();
        if (!AssetDatabase.IsValidFolder(herbivorePrefabFolder))
        {
            Debug.LogWarning($"경로를 찾을 수 없습니다: {herbivorePrefabFolder}");
            return;
        }

        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { herbivorePrefabFolder });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null && prefab.GetComponent<Herbivore>() != null)
            {
                // 조상 기본 프리팹 제외하고 실제 개체 배리언트 위주 등록 (필요시 포함 가능)
                if (!prefab.name.Contains("Ancestor"))
                {
                    loadedPrefabs.Add(prefab);
                }
            }
        }
        EditorUtility.SetDirty(this);
        Debug.Log($"[완료] '{herbivorePrefabFolder}'에서 총 {loadedPrefabs.Count}개의 초식동물 프리팹을 불러왔습니다.");
    }
#endif
}

/// <summary>
/// 몬스터/초식동물 프리팹에 부착하여 특정 바이옴(사막, 늪지, 초원, 얼음)에서만 소환되도록 지정하는 데이터 컴포넌트
/// </summary>
public class BiomeSpawnData : MonoBehaviour
{
    public BiomeType spawnBiome = BiomeType.초원;
}

#if UNITY_EDITOR
[CustomEditor(typeof(EcosystemSpawnerAndEditor))]
public class EcosystemSpawnerCustomEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EcosystemSpawnerAndEditor manager = (EcosystemSpawnerAndEditor)target;

        EditorGUILayout.Space(12);
        EditorGUILayout.LabelField("에디터 원클릭 관리 도구", EditorStyles.boldLabel);

        GUI.backgroundColor = new Color(0.4f, 0.85f, 0.55f);
        if (GUILayout.Button("1. Assets/Prefabs/Herbivores 프리팹 자동 불러오기", GUILayout.Height(32)))
        {
            manager.LoadPrefabsFromFolder();
        }

        GUI.backgroundColor = new Color(0.45f, 0.75f, 1.0f);
        if (GUILayout.Button("2. 4대 바이옴 & 충돌 환경 오브젝트 에디터 미리 생성", GUILayout.Height(32)))
        {
            manager.BuildBiomeAreasAndObstacles();
        }

        GUI.backgroundColor = new Color(1.0f, 0.75f, 0.35f);
        if (GUILayout.Button("3. 현재 설정으로 초식동물 1마리 즉시 테스트 소환", GUILayout.Height(32)))
        {
            manager.SpawnHerbivoreInMatchedBiome();
        }
        GUI.backgroundColor = Color.white;
    }

    [MenuItem("Tools/생태계 스포너 & 환경 배치 매니저 생성")]
    public static void CreateManagerInScene()
    {
        var existing = Object.FindFirstObjectByType<EcosystemSpawnerAndEditor>();
        if (existing != null)
        {
            Selection.activeGameObject = existing.gameObject;
            return;
        }

        GameObject go = new GameObject("Ecosystem_Spawner_Manager");
        var manager = go.AddComponent<EcosystemSpawnerAndEditor>();
        manager.LoadPrefabsFromFolder();
        Selection.activeGameObject = go;
        Debug.Log("[완료] Scene에 'Ecosystem_Spawner_Manager'가 생성되고 프리팹이 자동 연결되었습니다.");
    }
}
#endif
