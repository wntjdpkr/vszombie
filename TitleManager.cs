using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro 사용

// 타이틀 씬 UI 관리
public class TitleManager : MonoBehaviour
{
    public Button startButton;
    public Button quitButton;

    // Legacy Text와 TextMeshPro 모두 지원
    public Text titleText; // Legacy Text 사용 시
    public TextMeshProUGUI titleTextTMP; // TextMeshPro 사용 시

    private void Start()
    {
        // 버튼 이벤트 등록
        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartButtonClick);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(OnQuitButtonClick);
        }
    }

    // 게임 시작 버튼 클릭 (public으로 변경하여 Inspector OnClick에서 접근 가능)
    public void OnStartButtonClick()
    {
        // SceneManagerController를 통해 게임 씬으로 이동
        SceneManagerController.instance.LoadGameScene();
    }

    // 게임 종료 버튼 클릭 (public으로 변경하여 Inspector OnClick에서 접근 가능)
    public void OnQuitButtonClick()
    {
        // SceneManagerController를 통해 게임 종료
        SceneManagerController.instance.QuitGame();
    }
}