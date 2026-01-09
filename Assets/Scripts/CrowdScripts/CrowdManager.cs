using UnityEngine;
using TMPro;
using DG.Tweening;

public class CrowdManager : MonoBehaviour
{
    private long activeSoldiers = 0;
    private const int MAX_ACTIVE_SOLDIERS = 50;
    private const long MAX_TOTAL_SOLDIERS = 9223372036854775607;

    [SerializeField] private float angle = 1f;
    [SerializeField] private float radius = 10f;
    [SerializeField] private int initialSoldiers = 1;
    [SerializeField] private bool isPlayer;

    [SerializeField] private TMP_Text soldierBubbleNum;

    [SerializeField] private string SOLDIER_PREF_KEY = "Soldier";
    private const string RUNNING_ANIM_KEY = "isRunning";

    void OnEnable()
    {
        Initialize(); 
    }

    private void Initialize()
    {
        if (!isPlayer)
        {
            int minSoldiers = 0;
            int maxSoldiers = 0;

            GameController.instance.GetMinMaxEnemy(out minSoldiers, out maxSoldiers);

            initialSoldiers = Random.Range(minSoldiers, (maxSoldiers+1));
        }

        CreateSoldiers(initialSoldiers);
    }

    public void CreateSoldiers(long soldiersToCreate)
    {
        int totalSoldiers = 0;

        if(activeSoldiers < MAX_ACTIVE_SOLDIERS)
        {
            totalSoldiers = Mathf.Abs(unchecked((int)soldiersToCreate)) + Mathf.Abs(unchecked((int)activeSoldiers));
        }
        else
        {
            totalSoldiers = MAX_ACTIVE_SOLDIERS;
        }
        
        for(int i = 0; i < transform.childCount; i++)
        {
            GameObject lastSoldier = transform.GetChild(i).gameObject;
            lastSoldier.SetActive(false);
        }

        for(int i = 0; i < Mathf.Clamp(totalSoldiers, 0, MAX_ACTIVE_SOLDIERS+1); i++)
        {
            GameObject newSoldier = null;

            if(i < transform.childCount)
            {
                newSoldier = transform.GetChild(i).gameObject;
            }
            else
            {
                newSoldier = GameController.instance.pooling.GetObject(SOLDIER_PREF_KEY);
            }
            
            newSoldier.transform.parent = gameObject.transform;
            newSoldier.transform.localPosition = Vector3.zero;

            newSoldier.SetActive(true);

            Vector3 newSoldierPosition = GetSoldierPosition(i);
            newSoldier.transform.DOLocalMove(newSoldierPosition, 0.33f);
            newSoldier.GetComponent<SoldierPosController>().SetSoldierPosition(newSoldierPosition);
        }

        activeSoldiers = System.Math.Clamp(activeSoldiers, 0, MAX_TOTAL_SOLDIERS);

        activeSoldiers += soldiersToCreate;
        GameController.instance.SetBubbleNum(soldierBubbleNum, activeSoldiers);

        if (isPlayer)
        {
            SetAnimatorBool(RUNNING_ANIM_KEY, true);
        }
    }

    private Vector3 GetSoldierPosition(int index)
    {
        float x = radius * Mathf.Sqrt(index) * Mathf.Cos(Mathf.Deg2Rad * index * angle);
        float z = radius * Mathf.Sqrt(index) * Mathf.Sin(Mathf.Deg2Rad * index * angle);

        return new Vector3(x, 0.0f, z);
    }

    public void AbstractSoldiers(long soldiersToDelete)
    {
        long newActiveSoldiers = activeSoldiers - soldiersToDelete;
        newActiveSoldiers = (int)Mathf.Max(newActiveSoldiers, 1);

        if (newActiveSoldiers < MAX_ACTIVE_SOLDIERS)
        {
            long soldiersToDestroy = activeSoldiers - newActiveSoldiers;
            activeSoldiers = newActiveSoldiers;

            for (int i = 0; i < soldiersToDestroy; i++)
            {
                DestroySoldier(false);
            }
        }

        activeSoldiers = newActiveSoldiers;

        // Llamamos a esta función para que haga un efecto de rebote incluso al restar o dividir
        CreateSoldiers(0);
    }

    public void DestroySoldier(bool deathParticles)
    {
        if(activeSoldiers <= MAX_ACTIVE_SOLDIERS)
        {
            GameObject lastSoldier = transform.GetChild(transform.childCount - 1).gameObject;
            GameController.instance.pooling.ReturnToPool(lastSoldier);
        }
        
        if (deathParticles)
        {
            // Soltar particulas
        }

        activeSoldiers--;
        GameController.instance.SetBubbleNum(soldierBubbleNum, activeSoldiers);
    }

    public long GetActiveSoldiers()
    {
        return activeSoldiers;
    }

    public int GetMaxActiveSoldiers()
    {
        return MAX_ACTIVE_SOLDIERS;
    }

    public void SetAnimatorBool(string animationKey, bool animValue)
    {
        Animator[] soldierAnimators = transform.GetComponentsInChildren<Animator>();

        foreach(Animator animator in soldierAnimators)
        {
            animator.SetBool(animationKey, animValue);
        }
    }
}
