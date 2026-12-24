using UnityEngine;

[CreateAssetMenu(fileName = "NewAirplaneData", menuName = "Airplane 2D/Airplane Data", order = 1)]
public class AirplaneDataSO : ScriptableObject
{
    [Header("기종 정보")]
    public string planeName = "기본 비행기";
    [TextArea] public string description = "균형 잡힌 기본 기체입니다.";

    [Header("속도 및 가속 설정")]
    public float acceleration = 18f;      // 가속도
    public float dragOnGround = 3f;       // 지상 마찰(감속)
    public float maxSpeed = 40f;          // 최고 속도
    public float takeoffSpeed = 15f;      // 이륙 가능 최소 속도

    [Header("비행 제어 설정")]
    public float pitchSpeed = 100f;       // 기수 회전 속도 (공중 제어)
    public float liftPower = 1.05f;       // 양력 계수 (1.0 이상이어야 중력을 이김)
}
