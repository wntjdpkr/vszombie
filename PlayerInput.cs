using UnityEngine;

// 플레이어 캐릭터를 조작하기 위한 사용자 입력을 감지
// 감지된 입력값을 다른 컴포넌트들이 사용할 수 있도록 제공
public class PlayerInput : MonoBehaviour
{
    public string fireButtonName = "Fire1"; // 발사를 위한 입력 버튼 이름
    public string reloadButtonName = "Reload"; // 재장전을 위한 입력 버튼 이름
    public LayerMask groundLayerMask = -1; // 마우스 레이캐스트에 사용할 레이어 마스크 (플레이어 제외)

    // 값 할당은 내부에서만 가능
    public Vector2 moveInput { get; private set; } // 감지된 WASD 입력값 (x: 좌우, y: 앞뒤)
    public Vector3 mousePosition { get; private set; } // 마우스 월드 좌표
    public bool fire { get; private set; } // 감지된 발사 입력값
    public bool reload { get; private set; } // 감지된 재장전 입력값

    // 매프레임 사용자 입력을 감지
    private void Update()
    {
        // 게임오버 상태에서는 사용자 입력을 감지하지 않는다
        if (GameManager.instance != null && GameManager.instance.isGameover)
        {
            moveInput = Vector2.zero;
            fire = false;
            reload = false;
            return;
        }

        // WASD 입력 감지
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.W)) vertical += 1f;
        if (Input.GetKey(KeyCode.S)) vertical -= 1f;
        if (Input.GetKey(KeyCode.A)) horizontal -= 1f;
        if (Input.GetKey(KeyCode.D)) horizontal += 1f;

        moveInput = new Vector2(horizontal, vertical).normalized;

        // 마우스 위치를 월드 좌표로 변환
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // 바닥 레이어와의 충돌 체크 (플레이어 레이어는 제외)
        if (Physics.Raycast(ray, out hit, 100f, groundLayerMask))
        {
            mousePosition = hit.point;
        }
        else
        {
            // 레이캐스트 실패 시 y=0 평면과의 교차점 계산
            Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
            float distance;
            if (groundPlane.Raycast(ray, out distance))
            {
                mousePosition = ray.GetPoint(distance);
            }
        }

        // fire에 관한 입력 감지
        fire = Input.GetButton(fireButtonName);
        // reload에 관한 입력 감지
        reload = Input.GetButtonDown(reloadButtonName);
    }
}