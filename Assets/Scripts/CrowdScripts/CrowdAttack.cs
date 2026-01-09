using System.Collections;
using UnityEngine;
using DG.Tweening;

public class CrowdAttack : MonoBehaviour
{
    [Header("Bullet Settings")]
    private float bulletPerSeconds = 1.0f;
    private const string BULLET_PREF_KEY = "LaserBullet";
    [SerializeField] private Material bulletMat;
    [SerializeField] private int bulletMask;
    [SerializeField] private float bulletXRotation;

    [Header("Animation Settings")]
    private const string RUNNING_ANIM_KEY = "isRunning";

    [Header("Attack bools")]
    private bool isAttacking = false;
    private bool attackCoroutineActive = false;

    [Header("Transforms")]
    [SerializeField] private Transform soldierParent;
    private Transform enemyTarget;
    private readonly Vector3 ENEMY_OFFSET = new Vector3(0f, 0.76f, 0f);

    [Header("Crowd scripts")]
    [SerializeField] private CrowdManager crowdManager;
    [SerializeField] private CrowdMovement crowdMovement;

    [Header("Other")]
    [SerializeField] private bool isPlayer = false;

    void Update()
    {
        if (isAttacking && !attackCoroutineActive)
        {
            StartCoroutine(Attack());
        }
    }

    private IEnumerator Attack()
    {
        attackCoroutineActive = true;
        float timeToWait = bulletPerSeconds / 1f;
        float timeElapsed = 0f;

        while(timeElapsed < timeToWait)
        {
            if (enemyTarget.childCount == 0)
            {
                isAttacking = false;

                if (crowdMovement)
                {
                    crowdManager.SetAnimatorBool(RUNNING_ANIM_KEY, true);
                    crowdMovement.SetMovement(true);
                    crowdMovement.SetTouching(true);
                }
                attackCoroutineActive = false;

                if (isPlayer)
                {
                    GameController.instance.pooling.ReturnToPool(enemyTarget.parent.gameObject);
                }

                yield break;
            }

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        for(int i = 0; i < soldierParent.childCount; i++)
        {
            GameObject bullet = GameController.instance.pooling.GetObject(BULLET_PREF_KEY);
            bullet.layer = bulletMask;
            bullet.SetActive(true);
            bullet.GetComponentInChildren<MeshRenderer>().material = bulletMat;

            bullet.transform.position = soldierParent.GetChild(i).transform.position + ENEMY_OFFSET;
            bullet.transform.rotation = Quaternion.Euler(bulletXRotation, 0f, 0f);

            bullet.transform.DOMove(enemyTarget.position + ENEMY_OFFSET, 0.5f);
        }

        if(crowdManager.GetActiveSoldiers() > crowdManager.GetMaxActiveSoldiers())
        {
            long soldierToDestroy = crowdManager.GetActiveSoldiers() - crowdManager.GetMaxActiveSoldiers();
            CrowdManager enemyCM = enemyTarget.GetComponent<CrowdManager>();

            for (int i = 0; i < soldierToDestroy; i++)
            {
                if(enemyCM.GetActiveSoldiers() > 0)
                {
                    enemyCM.DestroySoldier(true);
                }
            }
        }

        attackCoroutineActive = false;
    }

    public void SetEnemyTarget(Transform target)
    {
        isAttacking = true;
        
        if (crowdMovement)
        {
            crowdManager.SetAnimatorBool(RUNNING_ANIM_KEY, false);
            crowdMovement.SetMovement(false);
            crowdMovement.SetTouching(false);
        }
        enemyTarget = target;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy") || other.gameObject.CompareTag("Player"))
        {
            SetEnemyTarget(other.transform.parent.GetChild(0).transform);
        }
        else if (other.gameObject.CompareTag("Bullet"))
        {
            GameController.instance.pooling.ReturnToPool(other.gameObject);
            if(crowdManager.GetActiveSoldiers() > 0)
            {
                crowdManager.DestroySoldier(true);
            }
            
            if(crowdManager.GetActiveSoldiers() <= 0 && isPlayer)
            {
                UIManager.instance.ShowGameOver();
            }
        }
    }
}
