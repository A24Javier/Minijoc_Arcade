using UnityEngine;
using TMPro;

public class DebugFunctions : MonoBehaviour
{
    [SerializeField] private TMP_Text framesNum;
    [SerializeField] private CrowdManager playerCrowd;


    void Start()
    {
        framesNum.gameObject.SetActive(true);
    }

    void Update()
    {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        float fps = 1f / Time.unscaledDeltaTime;
        framesNum.text = fps.ToString("0");

        if (Input.GetKeyDown(KeyCode.X))
        {
            playerCrowd.DestroySoldier(true);
        }
        else if (Input.GetKeyDown(KeyCode.Z))
        {
            playerCrowd.CreateSoldiers(1);
        }
#endif
    }

}
