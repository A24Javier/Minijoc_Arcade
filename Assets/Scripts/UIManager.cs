using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup pauseGroup;
    [SerializeField] private CanvasGroup gameOverGroup;
    [SerializeField] private TMP_Text pointsText;

    public static UIManager instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        PauseGRPControl(false);
        GameOverGRPControl(false);
    }

    private void PauseGRPControl(bool show)
    {
        pauseGroup.alpha = show ? 1 : 0;
        pauseGroup.interactable = show;
        pauseGroup.blocksRaycasts = show;
    }

    private void GameOverGRPControl(bool show)
    {
        gameOverGroup.alpha = show ? 1 : 0;
        gameOverGroup.interactable = show;
        gameOverGroup.blocksRaycasts = show;

        if (show)
        {
            pointsText.text = "Puntos: " + GameplayData.instance.GetPointsText();
        }
    }

    public void Pause()
    {
        PauseGRPControl(true);
        Time.timeScale = 0;
    }

    public void Continue()
    {
        PauseGRPControl(false);
        Time.timeScale = 1;
    }

    public void Restart()
    {
        Time.timeScale = 1;
        ClearDOTween();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Exit()
    {
        ClearDOTween();
        SceneManager.LoadScene(0);
    }

    public void ShowGameOver()
    {
        GameOverGRPControl(true);
        Time.timeScale = 0;
    }

    private void ClearDOTween()
    {
        DG.Tweening.DOTween.KillAll();
        DG.Tweening.DOTween.Clear(true);
    }
}
