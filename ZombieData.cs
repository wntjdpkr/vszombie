using UnityEngine;

// 좀비 생성시 사용할 셋업 데이터
[CreateAssetMenu(menuName = "Scriptable/ZombieData", fileName = "Zombie Data")]
public class ZombieData : ScriptableObject
{
    [Header("Basic Stats")]
    public float health = 100f; // 체력
    public float damage = 20f; // 공격력
    public float speed = 2f; // 이동 속도
    public Color skinColor = Color.white; // 피부색

    [Header("Stealth Ability")]
    public bool hasStealth = false; // 투명화 능력
    public float stealthInterval = 5f; // 투명화 주기
    public float stealthDuration = 3f; // 투명 지속 시간
    public float stealthAlpha = 0.3f; // 투명도 (0=완전투명, 1=불투명)
    public float stealthFadeSpeed = 1f; // 페이드 속도
}