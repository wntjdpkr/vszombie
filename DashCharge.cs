using UnityEngine;

// 점멸 기술 사용 횟수를 1회 충전하는 아이템
public class DashCharge : MonoBehaviour, IItem
{
    public void Use(GameObject target)
    {
        // 전달 받은 게임 오브젝트로부터 PlayerDash 컴포넌트를 가져오기 시도
        PlayerDash playerDash = target.GetComponent<PlayerDash>();

        // PlayerDash 컴포넌트가 있으면 충전
        if (playerDash != null)
        {
            playerDash.AddDashCharge();
        }

        // 사용되었으므로, 자신을 파괴
        Destroy(gameObject);
    }
}