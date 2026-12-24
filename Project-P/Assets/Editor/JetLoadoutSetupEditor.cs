using UnityEngine;
using UnityEditor;
using System.IO;

public class JetLoadoutSetupEditor : EditorWindow
{
    [MenuItem("Tools/Airplane 2D/Setup Jet & Weapon Loadout (3 Guns + 3 Missiles)")]
    public static void SetupJetAndWeapons()
    {
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Prefabs/Weapons");
        EnsureFolder("Assets/Prefabs/Combat");
        EnsureFolder("Assets/ScriptableObjects");
        EnsureFolder("Assets/Sprites");

        Sprite square = LoadOrCreateSprite("Square", 0);
        Sprite triangle = LoadOrCreateSprite("Triangle", 1);
        Sprite circle = LoadOrCreateSprite("Circle", 2);
        Sprite capsule = LoadOrCreateSprite("Capsule", 3);

        AddTagIfNotExists("Enemy");

        // 1. 제트기 SO 속도 밸런스 튜닝
        string jetSoPath = "Assets/ScriptableObjects/SO_2_Jet.asset";
        AirplaneDataSO jetSo = AssetDatabase.LoadAssetAtPath<AirplaneDataSO>(jetSoPath);
        if (jetSo == null)
        {
            jetSo = ScriptableObject.CreateInstance<AirplaneDataSO>();
            AssetDatabase.CreateAsset(jetSo, jetSoPath);
        }
        jetSo.planeName = "초음속 전투기 (Jet)";
        jetSo.description = "기동성과 화력이 균형 잡힌 주력 전투기입니다.";
        jetSo.acceleration = 24f;
        jetSo.dragOnGround = 2.5f;
        jetSo.maxSpeed = 42f;
        jetSo.takeoffSpeed = 16f;
        jetSo.pitchSpeed = 135f;
        jetSo.liftPower = 1.10f;
        EditorUtility.SetDirty(jetSo);

        // 2. 기관총 프리팹 3종 생성
        GameObject gun1 = CreateGunPrefab("Assets/Prefabs/Weapons/Gun_1_Vulcan.prefab", square,
            "1. 표준 발칸포", "균형 잡힌 연사력과 데미지를 가진 기본 기관총",
            new Vector3(0.65f, 0.12f, 1f), new Color(1f, 0.9f, 0.1f), 95f, 15f, 0.08f);

        GameObject gun2 = CreateGunPrefab("Assets/Prefabs/Weapons/Gun_2_Gatling.prefab", circle,
            "2. 고속 개틀링", "초고속 연사로 탄막을 형성하는 속사 기관총",
            new Vector3(0.32f, 0.22f, 1f), new Color(1f, 0.5f, 0.05f), 115f, 8f, 0.035f);

        GameObject gun3 = CreateGunPrefab("Assets/Prefabs/Weapons/Gun_3_Cannon.prefab", capsule,
            "3. 대구경 기관포", "연사는 느리지만 한 발당 파괴력이 매우 강한 중화기",
            new Vector3(0.85f, 0.26f, 1f), new Color(1f, 0.2f, 0.2f), 85f, 45f, 0.24f);

        // 3. 미사일 프리팹 3종 생성
        GameObject mis1 = CreateMissilePrefab("Assets/Prefabs/Weapons/Missile_1_Standard.prefab", triangle, square,
            "1. 표준 단거리 미사일", "빠른 쿨타임과 안정적인 유도력을 가진 기본 미사일",
            new Vector3(0.85f, 0.24f, 1f), new Color(1f, 0.45f, 0.1f), 65f, 165f, 60f, 2.2f);

        GameObject mis2 = CreateMissilePrefab("Assets/Prefabs/Weapons/Missile_2_Agile.prefab", triangle, triangle,
            "2. 고기동 추격 미사일", "선회력이 극대화되어 급선회하는 적도 끝까지 추적",
            new Vector3(0.75f, 0.20f, 1f), new Color(0.2f, 0.85f, 1f), 60f, 290f, 45f, 1.8f);

        GameObject mis3 = CreateMissilePrefab("Assets/Prefabs/Weapons/Missile_3_Heavy.prefab", capsule, triangle,
            "3. 초음속 중거리 미사일", "선회는 둔하지만 압도적 속도와 한 방 데미지를 자랑함",
            new Vector3(1.15f, 0.32f, 1f), new Color(0.75f, 0.25f, 1f), 95f, 110f, 120f, 3.8f);

        // 4. 플레어 및 적기 프리팹 확보
        GameObject flarePrefab = CreateFlarePrefab("Assets/Prefabs/Combat/Flare2D.prefab", circle);
        GameObject enemyPrefab = CreateEnemyPrefab("Assets/Prefabs/Combat/EnemyAircraft2D.prefab", triangle, square);

        // 5. 기본 제트기 프리팹 확보 및 무장 컴포넌트 세팅
        string jetPrefabPath = "Assets/Prefabs/Variants/Variant_2_Jet.prefab";
        GameObject jetPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(jetPrefabPath);
        if (jetPrefab == null)
        {
            jetPrefab = CreateJetPrefab(jetPrefabPath, triangle, capsule, circle, jetSo);
        }

        GameObject jetInstance = (GameObject)PrefabUtility.InstantiatePrefab(jetPrefab);
        var ctrl = jetInstance.GetComponent<AirplaneController2D>();
        if (ctrl != null)
        {
            SerializedObject ctrlSO = new SerializedObject(ctrl);
            ctrlSO.FindProperty("planeData").objectReferenceValue = jetSo;
            ctrlSO.ApplyModifiedProperties();
        }

        var combat = jetInstance.GetComponent<PlayerCombat2D>();
        if (combat == null) combat = jetInstance.AddComponent<PlayerCombat2D>();
        SerializedObject combatSO = new SerializedObject(combat);
        combatSO.FindProperty("bulletPrefab").objectReferenceValue = gun1;
        combatSO.FindProperty("missilePrefab").objectReferenceValue = mis1;
        combatSO.FindProperty("flarePrefab").objectReferenceValue = flarePrefab;
        combatSO.ApplyModifiedProperties();

        GameObject savedJet = PrefabUtility.SaveAsPrefabAsset(jetInstance, jetPrefabPath);
        DestroyImmediate(jetInstance);

        // 6. 씬의 GameManager 세팅
        GameObject gm = GameObject.Find("GameManager");
        if (gm == null) gm = new GameObject("GameManager");

        var oldSelector = gm.GetComponent<AirplaneSelectorManager>();
        if (oldSelector != null) DestroyImmediate(oldSelector);

        var loadoutMgr = gm.GetComponent<LoadoutSelectorManager>();
        if (loadoutMgr == null) loadoutMgr = gm.AddComponent<LoadoutSelectorManager>();

        CameraFollow2D camFollow = Object.FindFirstObjectByType<CameraFollow2D>();

        SerializedObject lmSO = new SerializedObject(loadoutMgr);
        lmSO.FindProperty("defaultJetPrefab").objectReferenceValue = savedJet;

        SerializedProperty gunsProp = lmSO.FindProperty("gunPrefabs");
        gunsProp.arraySize = 3;
        gunsProp.GetArrayElementAtIndex(0).objectReferenceValue = gun1;
        gunsProp.GetArrayElementAtIndex(1).objectReferenceValue = gun2;
        gunsProp.GetArrayElementAtIndex(2).objectReferenceValue = gun3;

        SerializedProperty misProp = lmSO.FindProperty("missilePrefabs");
        misProp.arraySize = 3;
        misProp.GetArrayElementAtIndex(0).objectReferenceValue = mis1;
        misProp.GetArrayElementAtIndex(1).objectReferenceValue = mis2;
        misProp.GetArrayElementAtIndex(2).objectReferenceValue = mis3;

        if (camFollow != null)
            lmSO.FindProperty("mainCameraFollow").objectReferenceValue = camFollow;

        lmSO.ApplyModifiedProperties();
        EditorUtility.SetDirty(loadoutMgr);

        var spawner = gm.GetComponent<EnemySpawner>();
        if (spawner == null) spawner = gm.AddComponent<EnemySpawner>();
        SerializedObject spSO = new SerializedObject(spawner);
        spSO.FindProperty("enemyPrefab").objectReferenceValue = enemyPrefab;
        spSO.FindProperty("missilePrefab").objectReferenceValue = mis1;
        spSO.FindProperty("spawnInterval").floatValue = 3.5f;
        spSO.FindProperty("spawnDistance").floatValue = 22f;
        spSO.ApplyModifiedProperties();
        EditorUtility.SetDirty(spawner);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[Jet Loadout Setup] 개별 스크립트(Bullet2D, HomingMissile2D, Flare2D)가 6종 무기 프리팹에 모두 정상 장착되었습니다!");
    }

    private static GameObject CreateGunPrefab(string path, Sprite sprite, string wName, string wDesc, Vector3 scale, Color color, float muzzleSpeed, float dmg, float cooldown)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            AssetDatabase.DeleteAsset(path);

        GameObject obj = new GameObject(wName);
        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        obj.transform.localScale = scale;

        var rb = obj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var col = obj.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        var b = obj.AddComponent<Bullet2D>();
        SerializedObject bSO = new SerializedObject(b);
        bSO.FindProperty("weaponName").stringValue = wName;
        bSO.FindProperty("weaponDesc").stringValue = wDesc;
        bSO.FindProperty("muzzleSpeed").floatValue = muzzleSpeed;
        bSO.FindProperty("damage").floatValue = dmg;
        bSO.FindProperty("fireCooldown").floatValue = cooldown;
        bSO.ApplyModifiedProperties();

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(obj, path);
        DestroyImmediate(obj);
        return saved;
    }

    private static GameObject CreateMissilePrefab(string path, Sprite bodySprite, Sprite finSprite, string wName, string wDesc, Vector3 scale, Color color, float spd, float turnSpd, float dmg, float cooldown)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            AssetDatabase.DeleteAsset(path);

        GameObject obj = new GameObject(wName);
        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = bodySprite;
        sr.color = color;
        obj.transform.localScale = scale;

        GameObject fin = new GameObject("Fin");
        fin.transform.SetParent(obj.transform);
        fin.transform.localPosition = new Vector3(-0.35f, 0f, 0f);
        fin.transform.localScale = new Vector3(0.35f, 1.8f, 1f);
        var fSr = fin.AddComponent<SpriteRenderer>();
        fSr.sprite = finSprite;
        fSr.color = Color.white;
        fSr.sortingOrder = -1;

        var rb = obj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var col = obj.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        var m = obj.AddComponent<HomingMissile2D>();
        SerializedObject mSO = new SerializedObject(m);
        mSO.FindProperty("weaponName").stringValue = wName;
        mSO.FindProperty("weaponDesc").stringValue = wDesc;
        mSO.FindProperty("speed").floatValue = spd;
        mSO.FindProperty("turnSpeed").floatValue = turnSpd;
        mSO.FindProperty("damage").floatValue = dmg;
        mSO.FindProperty("fireCooldown").floatValue = cooldown;
        mSO.ApplyModifiedProperties();

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(obj, path);
        DestroyImmediate(obj);
        return saved;
    }

    private static GameObject CreateFlarePrefab(string path, Sprite sprite)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            AssetDatabase.DeleteAsset(path);

        GameObject obj = new GameObject("Flare2D");
        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = new Color(1f, 0.95f, 0.6f);
        obj.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
        var rb = obj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0.2f;
        obj.AddComponent<Flare2D>();
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(obj, path);
        DestroyImmediate(obj);
        return saved;
    }

    private static GameObject CreateEnemyPrefab(string path, Sprite triangle, Sprite square)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            AssetDatabase.DeleteAsset(path);

        GameObject obj = new GameObject("EnemyAircraft2D");
        obj.tag = "Enemy";
        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = triangle;
        sr.color = new Color(0.85f, 0.15f, 0.25f);
        obj.transform.localScale = new Vector3(1.6f, 0.75f, 1f);

        GameObject wing = new GameObject("EnemyWing");
        wing.transform.SetParent(obj.transform);
        wing.transform.localPosition = new Vector3(-0.1f, 0f, 0f);
        wing.transform.localScale = new Vector3(0.45f, 1.8f, 1f);
        var wSr = wing.AddComponent<SpriteRenderer>();
        wSr.sprite = square;
        wSr.color = new Color(0.4f, 0.1f, 0.15f);
        wSr.sortingOrder = -1;

        var rb = obj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        var col = obj.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.1f, 0.8f);

        obj.AddComponent<EnemyAircraft2D>();
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(obj, path);
        DestroyImmediate(obj);
        return saved;
    }

    private static GameObject CreateJetPrefab(string path, Sprite triangle, Sprite capsule, Sprite circle, AirplaneDataSO jetSo)
    {
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer == -1) groundLayer = 0;

        GameObject root = new GameObject("Variant_2_Jet");
        var sr = root.AddComponent<SpriteRenderer>();
        sr.sprite = triangle;
        sr.color = new Color(0.35f, 0.4f, 0.45f);
        root.transform.localScale = new Vector3(1.9f, 0.65f, 1f);

        GameObject wing = new GameObject("DeltaWing");
        wing.transform.SetParent(root.transform);
        wing.transform.localPosition = new Vector3(-0.15f, 0f, 0f);
        wing.transform.localScale = new Vector3(0.7f, 1.9f, 1f);
        var wSr = wing.AddComponent<SpriteRenderer>();
        wSr.sprite = triangle;
        wSr.color = new Color(0.25f, 0.3f, 0.35f);
        wSr.sortingOrder = -1;

        GameObject cockpit = new GameObject("Cockpit");
        cockpit.transform.SetParent(root.transform);
        cockpit.transform.localPosition = new Vector3(0.15f, 0.18f, 0f);
        cockpit.transform.localScale = new Vector3(0.45f, 0.25f, 1f);
        var cSr = cockpit.AddComponent<SpriteRenderer>();
        cSr.sprite = capsule;
        cSr.color = new Color(0.3f, 0.85f, 1f);
        cSr.sortingOrder = 1;

        var rb = root.AddComponent<Rigidbody2D>();
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var col = root.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 0.6f);

        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(root.transform);
        groundCheck.transform.localPosition = new Vector3(0f, -0.35f, 0f);

        var ctrl = root.AddComponent<AirplaneController2D>();
        SerializedObject so = new SerializedObject(ctrl);
        so.FindProperty("planeData").objectReferenceValue = jetSo;
        so.FindProperty("groundLayer").intValue = 1 << groundLayer;
        so.FindProperty("groundCheckPoint").objectReferenceValue = groundCheck.transform;
        so.FindProperty("groundCheckRadius").floatValue = 0.2f;
        so.ApplyModifiedProperties();

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
        DestroyImmediate(root);
        return saved;
    }

    private static Sprite LoadOrCreateSprite(string name, int shapeType)
    {
        string texPath = $"Assets/Sprites/Prim_{name}.png";
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
        if (existing != null) return existing;

        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x / (float)(size - 1)) * 2f - 1f;
                float ny = (y / (float)(size - 1)) * 2f - 1f;
                bool inside = false;
                if (shapeType == 0) inside = true;
                else if (shapeType == 1) inside = Mathf.Abs(ny) <= (1f - nx) * 0.5f;
                else if (shapeType == 2) inside = (nx * nx + ny * ny) <= 1f;
                else if (shapeType == 3)
                {
                    float cx = Mathf.Clamp(nx, -0.5f, 0.5f);
                    float dx = (nx - cx) * 2f;
                    inside = (dx * dx + ny * ny) <= 1f;
                }
                pixels[y * size + x] = inside ? Color.white : Color.clear;
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(texPath, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(texPath);

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(texPath);
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 64f;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
    }

    private static void AddTagIfNotExists(string tagName)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tagName) return;
        }
        tagsProp.InsertArrayElementAtIndex(0);
        tagsProp.GetArrayElementAtIndex(0).stringValue = tagName;
        tagManager.ApplyModifiedProperties();
    }

    private static void EnsureFolder(string folderPath)
    {
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            string parent = Path.GetDirectoryName(folderPath).Replace("\\", "/");
            string folderName = Path.GetFileName(folderPath);
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
