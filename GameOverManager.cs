using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro 사용

// 게임 오버 씬 UI 관리
public class GameOverManager : MonoBehaviour
{
    // Legacy Text와 TextMeshPro 모두 지원
    public Text gameOverText; // Legacy Text 사용 시
    public TextMeshProUGUI gameOverTextTMP; // TextMeshPro 사용 시

    public Text finalScoreText; // Legacy Text 사용 시
    public TextMeshProUGUI finalScoreTextTMP; // TextMeshPro 사용 시

    public Button restartButton;
    public Button titleButton;

    private void Start()
    {
        // 최종 점수 표시
        int finalScore = SceneManagerController.instance.LoadFinalScore();

        // Legacy Text 사용 시
        if (finalScoreText != null)
        {
            finalScoreText.text = "Final Score: " + finalScore;
        }

        // TextMeshPro 사용 시
        if (finalScoreTextTMP != null)
        {
            finalScoreTextTMP.text = "Final Score: " + finalScore;
        }

        // 버튼 이벤트 등록
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartButtonClick);
        }

        if (titleButton != null)
        {
            titleButton.onClick.AddListener(OnTitleButtonClick);
        }
    }

    // 재시작 버튼 클릭 (public으로 변경하여 Inspector OnClick에서 접근 가능)
    public void OnRestartButtonClick()
    {
        // SceneManagerController를 통해 게임 씬으로 이동
        SceneManagerController.instance.LoadGameScene();
    }

    // 타이틀로 돌아가기 버튼 클릭 (public으로 변경하여 Inspector OnClick에서 접근 가능)
    public void OnTitleButtonClick()
    {
        // SceneManagerController를 통해 타이틀 씬으로 이동
        SceneManagerController.instance.LoadTitleScene();
    }
}