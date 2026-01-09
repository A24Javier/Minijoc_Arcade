using UnityEngine;
using TMPro;

public class GameController : MonoBehaviour
{
    private int minEnemy = 3;
    private int maxEnemy = 5;

    private const int INITIAL_MIN_ENEMY = 3;
    private const int INITIAL_MAX_ENEMY = 5;

    private const float UPG_ENEMY_PER_ROUND = 1.85f; // +85%
    private const int FLOORS_PER_ROUND = 3;

    public static GameController instance;

    public DictionaryPooling<string> pooling;
    [SerializeField] private GameObject[] prefabs;

    private readonly string[] suffixes = { "", "K", "M", "B", "T", "Qa", "Qi" };

    [SerializeField] private ChunkManager chunkManager;

    void Awake()
    {
        instance = this;

        pooling = new DictionaryPooling<string>();
        pooling.InitializePool(55, prefabs);
    }
    public void GetMinMaxEnemy(out int minValue, out int maxValue)
    {
        CalculateMinMaxEnemy();

        minValue = minEnemy;
        maxValue = maxEnemy;
    }

    public void SetBubbleNum(TMP_Text textToSet, long initialNumber)
    {
        int index = 0;
        double number = initialNumber;

        while (number >= 1000 && index < suffixes.Length - 1)
        {
            number /= 1000;
            index++;
        }

        textToSet.SetText(number.ToString("0.##") + suffixes[index]);
    }

    public void CalculateMinMaxEnemy()
    {
        int upgrades = Mathf.RoundToInt((chunkManager.GetCreatedFloors() / FLOORS_PER_ROUND));
        upgrades = Mathf.Max(1, upgrades);

        minEnemy = Mathf.RoundToInt(INITIAL_MIN_ENEMY * (UPG_ENEMY_PER_ROUND * upgrades));
        maxEnemy = Mathf.RoundToInt(INITIAL_MAX_ENEMY * (UPG_ENEMY_PER_ROUND * upgrades));
    }
}
