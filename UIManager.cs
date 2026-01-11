using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro 사용

// 필요한 UI에 즉시 접근하고 변경할 수 있도록 허용하는 UI 매니저
public class UIManager : MonoBehaviour
{
    // 싱글톤 접근용 프로퍼티
    public static UIManager instance
    {
        get
        {
            if (m_instance == null)
            {
                m_instance = FindObjectOfType<UIManager>();
            }

            return m_instance;
        }
    }

    private static UIManager m_instance; // 싱글톤이 할당될 변수

    // Legacy Text와 TextMeshPro 모두 지원
    public Text ammoText; // Legacy Text 사용 시
    public TextMeshProUGUI ammoTextTMP; // TextMeshPro 사용 시

    public Text scoreText; // Legacy Text 사용 시
    public TextMeshProUGUI scoreTextTMP; // TextMeshPro 사용 시

    public Text waveText; // Legacy Text 사용 시
    public TextMeshProUGUI waveTextTMP; // TextMeshPro 사용 시

    // 대시 충전 횟수 UI
    public Text dashText; // Legacy Text 사용 시
    public TextMeshProUGUI dashTextTMP; // TextMeshPro 사용 시

    public GameObject gameoverUI; // 게임 오버시 활성화할 UI 
    public GameObject gameclearUI; // 게임 클리어시 활성화할 UI

    // 탄약 텍스트 갱신
    public void UpdateAmmoText(int magAmmo, int remainAmmo)
    {
        string text = magAmmo + "/" + remainAmmo;

        if (ammoText != null)
        {
            ammoText.text = text;
        }

        if (ammoTextTMP != null)
        {
            ammoTextTMP.text = text;
        }
    }

    // 점수 텍스트 갱신
    public void UpdateScoreText(int newScore)
    {
        string text = "Score : " + newScore;

        if (scoreText != null)
        {
            scoreText.text = text;
        }

        if (scoreTextTMP != null)
        {
            scoreTextTMP.text = text;
        }
    }

    // 대시 충전 횟수 텍스트 갱신
    public void UpdateDashText(int dashCharges)
    {
        string text = "Dash : " + dashCharges;

        if (dashText != null)
        {
            dashText.text = text;
        }

        if (dashTextTMP != null)
        {
            dashTextTMP.text = text;
        }
    }

    private void Awake()
    {
        // 씬에 싱글톤 오브젝트가 된 다른 UIManager 오브젝트가 있다면
        if (m_instance != null && m_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 싱글톤 인스턴스 설정
        m_instance = this;
    }

    // 적 웨이브 텍스트 갱신
    public void UpdateWaveText(int waves, int count)
    {
        string text = "Wave : " + waves + "\nEnemy Left : " + count;

        if (waveText != null)
        {
            waveText.text = text;
        }

        if (waveTextTMP != null)
        {
            waveTextTMP.text = text;
        }
    }

    // 게임 오버 UI 활성화
    public void SetActiveGameoverUI(bool active)
    {
        if (gameoverUI != null)
        {
            gameoverUI.SetActive(active);
        }
    }

    // 게임 클리어 UI 활성화
    public void SetActiveGameclearUI(bool active)
    {
        if (gameclearUI != null)
        {
            gameclearUI.SetActive(active);
        }
    }

    // 게임 재시작 (버튼에서 직접 호출용)
    public void GameRestart()
    {
        SceneManagerController.instance.LoadGameScene();
    }

    // 타이틀로 돌아가기 (버튼에서 직접 호출용)
    public void GoToTitle()
    {
        SceneManagerController.instance.LoadTitleScene();
    }

    // 게임 오버 씬으로 이동 (GameManager에서 호출)
    public void GoToGameOver(int finalScore)
    {
        SceneManagerController.instance.LoadGameOverScene(finalScore);
    }

    // 게임 클리어 씬으로 이동 (GameManager에서 호출)
    public void GoToGameClear(int finalScore)
    {
        SceneManagerController.instance.LoadGameClearScene(finalScore);
    }
}