#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class WorldMapGenerator : EditorWindow
{
    [MenuItem("Tools/4대 서식지(초원·물·사막·얼음) 월드 맵 일괄 생성")]
    public static void GenerateBiomeMap()
    {
        GameObject mapRoot = GameObject.Find("World_Biomes");
        if (mapRoot != null)
        {
            DestroyImmediate(mapRoot);
        }

        mapRoot = new GameObject("World_Biomes");
        Sprite squareSprite = CreateGridTileSprite();

        // 1. 초원 (좌상단)
        CreateBiomeZone(mapRoot.transform, "Zone_Land_Grassland", "[초원 지대 - 기본 속도]", squareSprite,
            MovementHabitat.Land, new Vector2(-12f, 8f), new Vector2(24f, 16f),
            new Color(0.24f, 0.55f, 0.26f, 1f), playerSpeedMult: 1.0f);

        // 2. 호수/물 (우상단)
        CreateBiomeZone(mapRoot.transform, "Zone_Water_Lake", "[호수 지대 - 이동 감속 0.65x]", squareSprite,
            MovementHabitat.Water, new Vector2(12f, 8f), new Vector2(24f, 16f),
            new Color(0.16f, 0.42f, 0.78f, 1f), playerSpeedMult: 0.65f);

        // 3. 사막 (좌하단)
        CreateBiomeZone(mapRoot.transform, "Zone_Desert_Dunes", "[사막 지대 - 모래 저항 0.8x]", squareSprite,
            MovementHabitat.Desert, new Vector2(-12f, -8f), new Vector2(24f, 16f),
            new Color(0.84f, 0.68f, 0.34f, 1f), playerSpeedMult: 0.8f);

        // 4. 얼음/설원 (우하단)
        CreateBiomeZone(mapRoot.transform, "Zone_Ice_Tundra", "[얼음 지대 - 가속 1.25x & 미끄러짐]", squareSprite,
            MovementHabitat.Ice, new Vector2(12f, -8f), new Vector2(24f, 16f),
            new Color(0.65f, 0.88f, 0.96f, 1f), playerSpeedMult: 1.25f);

        Selection.activeGameObject = mapRoot;
        if (SceneView.lastActiveSceneView != null)
        {
            SceneView.lastActiveSceneView.FrameSelected();
        }
        Debug.Log("[완료] 경계선·격자 무늬·구역 안내 라벨이 포함된 4대 서식지 맵이 생성되었습니다!");
    }

    private static Sprite CreateGridTileSprite()
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // 테두리 경계선을 뚜렷하게 표시해 4개 구역 경계가 한눈에 보이게 함
                bool isBorder = (x < 2 || x >= size - 2 || y < 2 || y >= size - 2);
                tex.SetPixel(x, y, isBorder ? new Color(0.85f, 0.85f, 0.85f, 1f) : Color.white);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private static void CreateBiomeZone(
        Transform parent,
        string zoneName,
        string displayTitle,
        Sprite sprite,
        MovementHabitat habitat,
        Vector2 position,
        Vector2 size,
        Color color,
        float playerSpeedMult)
    {
        GameObject zoneObj = new GameObject(zoneName);
        zoneObj.transform.SetParent(parent);
        zoneObj.transform.position = new Vector3(position.x, position.y, 0f);
        zoneObj.transform.localScale = new Vector3(size.x, size.y, 1f);

        var sr = zoneObj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = -10;

        var col = zoneObj.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = Vector2.one;

        var biome = zoneObj.AddComponent<BiomeZone>();
        SerializedObject so = new SerializedObject(biome);
        so.FindProperty("zoneHabitat").enumValueIndex = (int)habitat;
        so.FindProperty("playerSpeedMultiplier").floatValue = playerSpeedMult;
        so.ApplyModifiedPropertiesWithoutUndo();

        // 구역 중앙에 큰 안내 간판 텍스트 배치
        GameObject titleObj = new GameObject("Zone_Title");
        titleObj.transform.SetParent(zoneObj.transform);
        titleObj.transform.localPosition = Vector3.zero;
        titleObj.transform.localScale = new Vector3(0.15f / size.x, 0.15f / size.y, 1f);

        var tm = titleObj.AddComponent<TextMesh>();
        tm.text = displayTitle;
        tm.alignment = TextAlignment.Center;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.fontSize = 48;
        tm.fontStyle = FontStyle.Bold;
        tm.color = new Color(1f, 1f, 1f, 0.45f);
        tm.GetComponent<MeshRenderer>().sortingOrder = -5;
    }
}
#endif
