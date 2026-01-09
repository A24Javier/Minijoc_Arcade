using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    private Camera cam;
    private readonly Color WHITE_COLOR = Color.white, BLACK_COLOR = Color.black;
    private float colorLerpTime = 0f;
    [SerializeField] private float bkdClrChgSpeed;
    private const float MAX_TIME_LERP = 1f;
    private bool isGoingWhite = false;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        BackgroundColorChange();
    }

    private void BackgroundColorChange()
    {
        if (!isGoingWhite)
        {
            colorLerpTime += Time.deltaTime * bkdClrChgSpeed;

            if (colorLerpTime >= MAX_TIME_LERP)
            {
                isGoingWhite = true;
            }
        }
        else
        {
            colorLerpTime -= Time.deltaTime * bkdClrChgSpeed;

            if (colorLerpTime <= 0)
            {
                isGoingWhite = false;
            }
        }

        cam.backgroundColor = Color.Lerp(WHITE_COLOR, BLACK_COLOR, colorLerpTime);
    }

    public void Play()
    {
        SceneManager.LoadScene(1);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
