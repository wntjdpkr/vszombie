using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

// 게임의 모든 씬 전환을 관리하는 씬 매니저
public class SceneManagerController : MonoBehaviour
{
    // 싱글톤 접근용 프로퍼티
    public static SceneManagerController instance
    {
        get
        {
            if (m_instance == null)
            {
                m_instance = FindObjectOfType<SceneManagerController>();
            }
            return m_instance;
        }
    }

    private static SceneManagerController m_instance;

    // 씬 이름 상수
    public const string TITLE_SCENE = "TitleScene";
    public const string GAME_SCENE = "GameScene";
    public const string GAMEOVER_SCENE = "GameOverScene";
    public const string GAMECLEAR_SCENE = "GameClearScene";

    // 씬 전환 시 페이드 효과 사용 여부
    public bool useFadeEffect = false;
    public float fadeTime = 1f;

    private void Awake()
    {
        // 싱글톤 설정 및 씬 전환 시에도 파괴되지 않도록 설정
        if (m_instance != null && m_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        m_instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // 타이틀 씬으로 이동
    public void LoadTitleScene()
    {
        if (useFadeEffect)
        {
            StartCoroutine(LoadSceneWithFade(TITLE_SCENE));
        }
        else
        {
            SceneManager.LoadScene(TITLE_SCENE);
        }
    }

    // 게임 씬으로 이동
    public void LoadGameScene()
    {
        if (useFadeEffect)
        {
            StartCoroutine(LoadSceneWithFade(GAME_SCENE));
        }
        else
        {
            SceneManager.LoadScene(GAME_SCENE);
        }
    }

    // 게임 오버 씬으로 이동
    public void LoadGameOverScene(int finalScore)
    {
        // 최종 점수 저장
        SaveFinalScore(finalScore);

        if (useFadeEffect)
        {
            StartCoroutine(LoadSceneWithFade(GAMEOVER_SCENE));
        }
        else
        {
            SceneManager.LoadScene(GAMEOVER_SCENE);
        }
    }

    // 게임 클리어 씬으로 이동
    public void LoadGameClearScene(int finalScore)
    {
        // 최종 점수 저장
        SaveFinalScore(finalScore);

        if (useFadeEffect)
        {
            StartCoroutine(LoadSceneWithFade(GAMECLEAR_SCENE));
        }
        else
        {
            SceneManager.LoadScene(GAMECLEAR_SCENE);
        }
    }

    // 현재 씬 재시작
    public void RestartCurrentScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (useFadeEffect)
        {
            StartCoroutine(LoadSceneWithFade(currentScene));
        }
        else
        {
            SceneManager.LoadScene(currentScene);
        }
    }

    // 최종 점수 저장
    private void SaveFinalScore(int score)
    {
        PlayerPrefs.SetInt("FinalScore", score);
        PlayerPrefs.Save();
    }

    // 최종 점수 불러오기
    public int LoadFinalScore()
    {
        return PlayerPrefs.GetInt("FinalScore", 0);
    }

    // 페이드 효과와 함께 씬 로드 (선택적 기능)
    private IEnumerator LoadSceneWithFade(string sceneName)
    {
        // 페이드 아웃 (화면을 어둡게)
        // 여기서는 기본 구현만 제공, 실제로는 CanvasGroup이나 Image를 사용
        yield return new WaitForSeconds(fadeTime);

        // 씬 로드
        SceneManager.LoadScene(sceneName);
    }

    // 게임 종료
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // 현재 씬 이름 가져오기
    public string GetCurrentSceneName()
    {
        return SceneManager.GetActiveScene().name;
    }

    // 특정 씬인지 확인
    public bool IsCurrentScene(string sceneName)
    {
        return GetCurrentSceneName() == sceneName;
    }

    // 타이틀 씬인지 확인
    public bool IsTitleScene()
    {
        return IsCurrentScene(TITLE_SCENE);
    }

    // 게임 씬인지 확인
    public bool IsGameScene()
    {
        return IsCurrentScene(GAME_SCENE);
    }
}