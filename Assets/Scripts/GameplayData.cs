using UnityEngine;
using TMPro;

public class GameplayData : MonoBehaviour
{
    [Header("Points")]
    private long points = 0;
    [SerializeField] private TMP_Text pointsText;

    public static GameplayData instance;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    public void AddPoints(long value)
    {
        points += value;
        GameController.instance.SetBubbleNum(pointsText, points);
    }

    public string GetPointsText()
    {
        return pointsText.text;
    }
}
