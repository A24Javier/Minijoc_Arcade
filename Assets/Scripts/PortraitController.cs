using UnityEngine;

public class PortraitController : MonoBehaviour
{
    private Camera cam;

    [Header("Landscape values")]
    private const float LANDSCAPE_ORTH_SIZE = 75f;
    private readonly Vector3 LANDSCAPE_CAM_POS = new Vector3(0f, 4.5f, -3.82f);

    [Header("Portrait values")]
    private const float PORTRAIT_ORTH_SIZE = 110f;
    private readonly Vector3 PORTRAIT_CAM_POS = new Vector3(0f, 4.5f, -2.38f);

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if(Screen.orientation == ScreenOrientation.Portrait)
        {
            cam.orthographicSize = PORTRAIT_ORTH_SIZE;
            cam.transform.localPosition = PORTRAIT_CAM_POS;
        }
        else if(Screen.orientation == ScreenOrientation.LandscapeLeft || Screen.orientation == ScreenOrientation.LandscapeRight)
        {
            cam.orthographicSize = LANDSCAPE_ORTH_SIZE;
            cam.transform.localPosition = LANDSCAPE_CAM_POS;
        }
    }
}
