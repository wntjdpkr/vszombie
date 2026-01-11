using UnityEngine;

// 사용자 입력에 따라 플레이어 캐릭터를 움직이는 스크립트
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;    // 이동 속도
    public float rotateSpeed = 10f; // 회전 속도 (마우스 방향으로 회전하는 속도)

    private PlayerInput playerInput; // 플레이어 입력을 알려주는 컴포넌트
    private Rigidbody playerRigidbody; // 플레이어 캐릭터의 리지드바디
    private Animator playerAnimator; // 플레이어 캐릭터의 애니메이터

    private void Start()
    {
        // 사용할 컴포넌트의 참조 가져오기
        playerInput = GetComponent<PlayerInput>();
        playerRigidbody = GetComponent<Rigidbody>();
        playerAnimator = GetComponent<Animator>();
    }

    // FixedUpdate는 물리 갱신 주기에 맞춰 실행됨
    private void FixedUpdate()
    {
        // 마우스 방향으로 회전 실행
        RotateTowardMouse();
        // WASD 입력에 따른 움직임 실행
        Move();

        // 이동 속도에 따라 애니메이터의 Move 파라미터값 변경
        float moveAmount = playerInput.moveInput.magnitude;
        playerAnimator.SetFloat("Move", moveAmount);
    }

    // WASD 입력에 따라 캐릭터를 이동
    private void Move()
    {
        // WASD 입력이 없으면 이동하지 않음
        if (playerInput.moveInput.magnitude < 0.01f)
            return;

        // 플레이어가 바라보는 방향(마우스 방향) 기준으로 이동
        // W: 마우스 방향으로 전진
        // S: 마우스 반대 방향으로 후진
        // A: 마우스 방향 기준 왼쪽으로 이동
        // D: 마우스 방향 기준 오른쪽으로 이동

        Vector3 forward = transform.forward;  // 플레이어가 바라보는 방향 (= 마우스 방향)
        Vector3 right = transform.right;      // 플레이어 기준 오른쪽

        // 입력에 따른 이동 방향 계산
        Vector3 moveDirection = forward * playerInput.moveInput.y + right * playerInput.moveInput.x;

        // 이동 거리 계산
        Vector3 moveDistance = moveDirection * moveSpeed * Time.deltaTime;

        // 리지드바디를 이용해 게임 오브젝트 위치 변경
        playerRigidbody.MovePosition(playerRigidbody.position + moveDistance);
    }

    // 마우스 포인터 방향으로 캐릭터 회전
    private void RotateTowardMouse()
    {
        // 플레이어에서 마우스 위치로의 방향 벡터 계산
        Vector3 direction = playerInput.mousePosition - transform.position;
        direction.y = 0f; // y축 회전만 사용

        // 방향이 너무 짧으면 회전하지 않음 (0.1f에서 0.3f로 증가)
        if (direction.magnitude < 0.3f)
            return;

        // 목표 회전 계산
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // 부드럽게 회전 (Slerp 사용)
        Quaternion newRotation = Quaternion.Slerp(
            playerRigidbody.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );

        // 리지드바디를 이용해 게임 오브젝트 회전 변경
        playerRigidbody.rotation = newRotation;
    }
}