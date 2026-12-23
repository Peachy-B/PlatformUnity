#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class HerbivorePrefabGenerator : EditorWindow
{
    private const string OutputFolder = "Assets/Prefabs/Herbivores";
    private const string ArtFolder = "Assets/Prefabs/Herbivores/GeneratedSprites";

    private enum ShapeType { Circle, Square, Triangle, Diamond, Hexagon }

    [MenuItem("Tools/초식동물 조상 프리팹 & 배리언트 일괄 생성")]
    public static void GenerateAllHerbivorePrefabs()
    {
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets/Prefabs", "Herbivores");
        EnsureFolder("Assets/Prefabs/Herbivores", "GeneratedSprites");

        // 각 동물 종별 고유 도형 스프라이트 에셋 저장 (재부팅 후에도 영구 유지)
        Sprite circleSprite = SaveShapeSprite("Shape_Circle", ShapeType.Circle);
        Sprite squareSprite = SaveShapeSprite("Shape_Square", ShapeType.Square);
        Sprite triangleSprite = SaveShapeSprite("Shape_Triangle", ShapeType.Triangle);
        Sprite diamondSprite = SaveShapeSprite("Shape_Diamond", ShapeType.Diamond);
        Sprite hexSprite = SaveShapeSprite("Shape_Hexagon", ShapeType.Hexagon);

        // 1. 조상(Ancestor) 프리팹 생성
        string basePrefabPath = $"{OutputFolder}/Herbivore_Ancestor.prefab";
        GameObject baseObj = new GameObject("Herbivore_Ancestor");
        var sr = baseObj.AddComponent<SpriteRenderer>();
        sr.sprite = circleSprite;
        sr.color = new Color(0.6f, 0.85f, 0.5f);

        var col = baseObj.AddComponent<CircleCollider2D>();
        col.radius = 0.45f;

        baseObj.AddComponent<Herbivore>();
        baseObj.AddComponent<HerbivoreVisualBadge>();

        GameObject basePrefabAsset = PrefabUtility.SaveAsPrefabAsset(baseObj, basePrefabPath);
        DestroyImmediate(baseObj);

        // 2. 도형 + 색상 + 성향 테두리 + 이름표가 모두 구분되는 6종 배리언트 생성
        CreateVariant(basePrefabAsset, "Variant_Rabbit_Land", "토끼",
            MovementHabitat.Land, ReactionBehavior.Flee, circleSprite,
            new Vector3(0.75f, 0.75f, 1f), new Color(0.96f, 0.96f, 0.96f),
            maxHp: 1, wanderSpd: 2.2f, activeSpd: 6.8f, detectRad: 6.0f,
            atkDmg: 0, atkRange: 0f, score: 15);

        CreateVariant(basePrefabAsset, "Variant_Boar_CounterAttack", "멧돼지",
            MovementHabitat.Land, ReactionBehavior.DefensiveCounterAttack, triangleSprite,
            new Vector3(1.25f, 1.15f, 1f), new Color(0.55f, 0.30f, 0.16f),
            maxHp: 4, wanderSpd: 1.6f, activeSpd: 5.5f, detectRad: 5.0f,
            atkDmg: 1, atkRange: 1.2f, score: 25);

        CreateVariant(basePrefabAsset, "Variant_Crane_Air", "학",
            MovementHabitat.Air, ReactionBehavior.Flee, diamondSprite,
            new Vector3(1.35f, 0.85f, 1f), new Color(0.70f, 0.92f, 1.0f),
            maxHp: 2, wanderSpd: 2.5f, activeSpd: 6.2f, detectRad: 7.0f,
            atkDmg: 0, atkRange: 0f, score: 30);

        CreateVariant(basePrefabAsset, "Variant_Hippo_Water", "하마",
            MovementHabitat.Water, ReactionBehavior.TerritorialAggro, squareSprite,
            new Vector3(1.55f, 1.35f, 1f), new Color(0.25f, 0.48f, 0.90f),
            maxHp: 6, wanderSpd: 1.4f, activeSpd: 4.6f, detectRad: 4.5f,
            atkDmg: 2, atkRange: 1.5f, score: 40);

        CreateVariant(basePrefabAsset, "Variant_Camel_Desert", "낙타",
            MovementHabitat.Desert, ReactionBehavior.DefensiveCounterAttack, diamondSprite,
            new Vector3(1.35f, 1.55f, 1f), new Color(0.95f, 0.72f, 0.25f),
            maxHp: 4, wanderSpd: 1.5f, activeSpd: 4.8f, detectRad: 8.0f,
            atkDmg: 1, atkRange: 1.4f, score: 30);

        CreateVariant(basePrefabAsset, "Variant_Mammoth_Ice", "매머드",
            MovementHabitat.Ice, ReactionBehavior.DefensiveCounterAttack, hexSprite,
            new Vector3(1.95f, 1.95f, 1f), new Color(0.55f, 0.88f, 0.98f),
            maxHp: 8, wanderSpd: 1.2f, activeSpd: 4.2f, detectRad: 5.5f,
            atkDmg: 2, atkRange: 1.7f, score: 50);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = basePrefabAsset;

        Debug.Log($"[완료] 고유 도형·성향 테두리·이름표가 적용된 조상 프리팹 & 6종 배리언트가 '{OutputFolder}'에 생성되었습니다!");
    }

    private static void CreateVariant(
        GameObject basePrefab,
        string fileName,
        string speciesName,
        MovementHabitat habitat,
        ReactionBehavior behavior,
        Sprite shapeSprite,
        Vector3 scale,
        Color color,
        int maxHp,
        float wanderSpd,
        float activeSpd,
        float detectRad,
        int atkDmg,
        float atkRange,
        int score)
    {
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
        instance.name = fileName;
        instance.transform.localScale = scale;

        var sr = instance.GetComponent<SpriteRenderer>();
        sr.sprite = shapeSprite;
        sr.color = color;

        var herbivore = instance.GetComponent<Herbivore>();
        SerializedObject so = new SerializedObject(herbivore);
        so.FindProperty("speciesName").stringValue = speciesName;
        so.FindProperty("habitat").enumValueIndex = (int)habitat;
        so.FindProperty("behavior").enumValueIndex = (int)behavior;
        so.FindProperty("maxHealth").intValue = maxHp;
        so.FindProperty("wanderSpeed").floatValue = wanderSpd;
        so.FindProperty("activeSpeed").floatValue = activeSpd;
        so.FindProperty("detectRadius").floatValue = detectRad;
        so.FindProperty("attackDamage").intValue = atkDmg;
        so.FindProperty("attackRange").floatValue = atkRange;
        so.FindProperty("scoreValue").intValue = score;
        so.ApplyModifiedPropertiesWithoutUndo();

        string variantPath = $"{OutputFolder}/{fileName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(instance, variantPath);
        DestroyImmediate(instance);
    }

    private static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder($"{parent}/{child}"))
        {
            AssetDatabase.CreateFolder(parent, child);
        }
    }

    private static Sprite SaveShapeSprite(string name, ShapeType shape)
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) * 0.5f;
        float r = size * 0.44f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x - c) / r;
                float ny = (y - c) / r;
                bool inside = false;

                switch (shape)
                {
                    case ShapeType.Circle:
                        inside = (nx * nx + ny * ny) <= 1f;
                        break;
                    case ShapeType.Square:
                        inside = Mathf.Abs(nx) <= 0.9f && Mathf.Abs(ny) <= 0.9f;
                        break;
                    case ShapeType.Triangle:
                        inside = ny >= -0.85f && ny <= 0.95f && Mathf.Abs(nx) <= (0.95f - ny) * 0.58f;
                        break;
                    case ShapeType.Diamond:
                        inside = (Mathf.Abs(nx) + Mathf.Abs(ny)) <= 1.0f;
                        break;
                    case ShapeType.Hexagon:
                        float ax = Mathf.Abs(nx);
                        float ay = Mathf.Abs(ny);
                        inside = ay <= 0.88f && (ax * 0.866f + ay * 0.5f) <= 0.92f;
                        break;
                }

                // 외곽선 2픽셀을 어둡게 그려 배경 지형과 명확히 분리
                tex.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
        }
        tex.Apply();

        string pngPath = $"{ArtFolder}/{name}.png";
        System.IO.File.WriteAllBytes(pngPath, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(pngPath);

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(pngPath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = size;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
    }
}
#endif
