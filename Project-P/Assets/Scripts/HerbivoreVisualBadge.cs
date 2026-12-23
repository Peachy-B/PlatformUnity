using UnityEngine;

[RequireComponent(typeof(Herbivore))]
public class HerbivoreVisualBadge : MonoBehaviour
{
    private Herbivore herbivore;
    private TextMesh labelMesh;
    private SpriteRenderer ringRenderer;

    private void Awake()
    {
        herbivore = GetComponent<Herbivore>();
        BuildVisuals();
    }

    public void BuildVisuals()
    {
        // 기존 자식 배지 정리 (에디터 재생성 대비)
        Transform oldLabel = transform.Find("Visual_Label");
        if (oldLabel != null) DestroyImmediate(oldLabel.gameObject);

        Transform oldRing = transform.Find("Visual_BehaviorRing");
        if (oldRing != null) DestroyImmediate(oldRing.gameObject);

        // 1. 성향 테두리 링 (도주=초록, 반격=주황, 선제공격=빨강)
        GameObject ringObj = new GameObject("Visual_BehaviorRing");
        ringObj.transform.SetParent(transform);
        ringObj.transform.localPosition = Vector3.zero;
        ringObj.transform.localScale = new Vector3(1.22f, 1.22f, 1f);

        ringRenderer = ringObj.AddComponent<SpriteRenderer>();
        ringRenderer.sprite = CreateRingSprite(64);
        ringRenderer.sortingOrder = GetComponent<SpriteRenderer>().sortingOrder - 1;

        // 2. 머리 위 이름 + 서식지 + 성향 텍스트 라벨
        GameObject labelObj = new GameObject("Visual_Label");
        labelObj.transform.SetParent(transform);
        labelObj.transform.localPosition = new Vector3(0f, 0.85f, 0f);
        // 부모 스케일이 커도 글자 크기가 일그러지지 않도록 역보정
        Vector3 pScale = transform.localScale;
        labelObj.transform.localScale = new Vector3(0.08f / Mathf.Max(0.1f, pScale.x), 0.08f / Mathf.Max(0.1f, pScale.y), 1f);

        labelMesh = labelObj.AddComponent<TextMesh>();
        labelMesh.alignment = TextAlignment.Center;
        labelMesh.anchor = TextAnchor.LowerCenter;
        labelMesh.fontSize = 36;
        labelMesh.fontStyle = FontStyle.Bold;
        labelMesh.GetComponent<MeshRenderer>().sortingOrder = 50;

        RefreshVisuals();
    }

    public void RefreshVisuals()
    {
        if (herbivore == null) herbivore = GetComponent<Herbivore>();
        if (herbivore == null) return;

        string species = herbivore.GetSpeciesName();
        MovementHabitat hab = herbivore.GetHabitat();
        ReactionBehavior beh = herbivore.GetBehavior();

        string habTag = hab switch
        {
            MovementHabitat.Air => "[공중]",
            MovementHabitat.Water => "[물]",
            MovementHabitat.Desert => "[사막]",
            MovementHabitat.Ice => "[얼음]",
            _ => "[초원]"
        };

        string behTag = beh switch
        {
            ReactionBehavior.TerritorialAggro => "선제공격!",
            ReactionBehavior.DefensiveCounterAttack => "피격시 반격",
            _ => "온순(도주)"
        };

        Color ringColor = beh switch
        {
            ReactionBehavior.TerritorialAggro => new Color(1f, 0.15f, 0.15f, 0.95f),
            ReactionBehavior.DefensiveCounterAttack => new Color(1f, 0.65f, 0.0f, 0.95f),
            _ => new Color(0.2f, 1f, 0.35f, 0.85f)
        };

        if (ringRenderer != null) ringRenderer.color = ringColor;
        if (labelMesh != null)
        {
            labelMesh.text = $"{habTag} {species}\n({behTag})";
            labelMesh.color = Color.white;
        }
    }

    private static Sprite CreateRingSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size);
        float center = (size - 1) * 0.5f;
        float outerR = size * 0.48f;
        float innerR = size * 0.38f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                tex.SetPixel(x, y, (dist <= outerR && dist >= innerR) ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
