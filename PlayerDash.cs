using UnityEngine;

// 플레이어의 점멸(대시) 기능을 관리
public class PlayerDash : MonoBehaviour
{
    public float dashDistance =2.5f; // 대시 거리
    public int maxDashCharges = 0; // 최대 대시 충전 수 (초기값 0)
    private int currentDashCharges = 0; // 현재 대시 충전 수

    private PlayerInput playerInput;
    private Rigidbody playerRigidbody;

    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        playerRigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // F키 입력 감지
        if (Input.GetKeyDown(KeyCode.F) && CanDash())
        {
            PerformDash();
        }
    }

    // 대시 가능 여부 확인
    private bool CanDash()
    {
        // 게임 오버나 게임 클리어 상태가 아니고, 충전된 대시가 있을 때
        if (GameManager.instance != null &&
            (GameManager.instance.isGameover || GameManager.instance.isGameclear))
        {
            return false;
        }

        return currentDashCharges > 0;
    }

    // 대시 실행
    private void PerformDash()
    {
        // 마우스 방향으로의 벡터 계산
        Vector3 dashDirection = playerInput.mousePosition - transform.position;
        dashDirection.y = 0f; // y축은 무시
        dashDirection.Normalize();

        // 대시 거리만큼 이동
        Vector3 dashTarget = transform.position + dashDirection * dashDistance;
        playerRigidbody.MovePosition(dashTarget);

        // 대시 충전 감소
        currentDashCharges--;

        // UI 업데이트
        UpdateUI();

        Debug.Log($"Dash performed! Remaining charges: {currentDashCharges}");
    }

    // 대시 충전 추가 (아이템 사용 시 호출)
    public void AddDashCharge()
    {
        currentDashCharges++;
        UpdateUI();
        Debug.Log($"Dash charged! Current charges: {currentDashCharges}");
    }

    // UI 업데이트
    private void UpdateUI()
    {
        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateDashText(currentDashCharges);
        }
    }

    // 현재 충전 횟수 반환 (UI에서 사용)
    public int GetDashCharges()
    {
        return currentDashCharges;
    }
}