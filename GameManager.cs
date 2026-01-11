using UnityEngine;

// 점수와 게임 오버 여부를 관리하는 게임 매니저
public class GameManager : MonoBehaviour
{
    // 싱글톤 접근용 프로퍼티
    public static GameManager instance
    {
        get
        {
            // 만약 싱글톤 변수에 아직 오브젝트가 할당되지 않았다면
            if (m_instance == null)
            {
                // 씬에서 GameManager 오브젝트를 찾아 할당
                m_instance = FindObjectOfType<GameManager>();
            }

            // 싱글톤 오브젝트를 반환
            return m_instance;
        }
    }

    private static GameManager m_instance; // 싱글톤이 할당될 static 변수

    private int score = 0; // 현재 게임 점수
    public bool isGameover { get; private set; } // 게임 오버 상태
    public bool isGameclear { get; private set; } // 게임 클리어 상태

    public float sceneTransitionDelay = 2f; // 씬 전환 지연 시간

    private void Awake()
    {
        // 씬에 싱글톤 오브젝트가 된 다른 GameManager 오브젝트가 있다면
        if (m_instance != null && m_instance != this)
        {
            // 자신을 파괴
            Destroy(gameObject);
            return;
        }

        // 싱글톤 인스턴스 설정
        m_instance = this;
    }

    private void Start()
    {
        // 플레이어 캐릭터의 사망 이벤트 발생시 게임 오버
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.onDeath += EndGame;
        }
    }

    // 현재 점수를 반환하는 메서드
    public int GetScore()
    {
        return score;
    }

    // 점수를 추가하고 UI 갱신
    public void AddScore(int newScore)
    {
        // 게임 오버나 게임 클리어가 아닌 상태에서만 점수 증가 가능
        if (!isGameover && !isGameclear)
        {
            // 점수 추가
            score += newScore;
            // 점수 UI 텍스트 갱신
            if (UIManager.instance != null)
            {
                UIManager.instance.UpdateScoreText(score);
            }
        }
    }

    // 게임 오버 처리
    public void EndGame()
    {
        // 이미 게임 클리어 상태라면 게임 오버 처리하지 않음
        if (isGameclear)
        {
            return;
        }

        // 게임 오버 상태를 참으로 변경
        isGameover = true;

        // 게임 오버 씬으로 이동 (지연 시간 후)
        Invoke("TransitionToGameOverScene", sceneTransitionDelay);
    }

    // 게임 클리어 처리
    public void ClearGame()
    {
        // 이미 게임 오버 상태라면 게임 클리어 처리하지 않음
        if (isGameover)
        {
            return;
        }

        // 게임 클리어 상태를 참으로 변경
        isGameclear = true;

        // 게임 클리어 씬으로 이동 (지연 시간 후)
        Invoke("TransitionToGameClearScene", sceneTransitionDelay);
    }

    // 게임 오버 씬으로 전환
    private void TransitionToGameOverScene()
    {
        if (SceneManagerController.instance != null)
        {
            SceneManagerController.instance.LoadGameOverScene(score);
        }
    }

    // 게임 클리어 씬으로 전환
    private void TransitionToGameClearScene()
    {
        if (SceneManagerController.instance != null)
        {
            SceneManagerController.instance.LoadGameClearScene(score);
        }
    }
}