using UnityEngine;

// 1초 동안 모든 좀비를 정지시키는 아이템
public class IcePack : MonoBehaviour, IItem
{
    public float freezeDuration = 2f; // 정지 지속 시간

    public void Use(GameObject target)
    {
        // 씬에 있는 모든 좀비 찾기
        Zombie[] zombies = FindObjectsOfType<Zombie>();

        // 각 좀비에게 정지 효과 적용
        foreach (Zombie zombie in zombies)
        {
            if (zombie != null && !zombie.dead)
            {
                zombie.Freeze(freezeDuration);
            }
        }

        // 사용되었으므로, 자신을 파괴
        Destroy(gameObject);
    }
}