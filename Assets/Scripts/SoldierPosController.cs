using UnityEngine;
using DG.Tweening;

public class SoldierPosController : MonoBehaviour
{
    private Vector3 soldierPosition;
    private const float MOVE_DURATION = 0.1f;
    private const int UPDATE_FRAMES = 10;

    private bool isBlocked = false;

    void Update()
    {
        if(Time.frameCount % UPDATE_FRAMES != 0) { return; }
        if (isBlocked) { return; }
        if(Vector3.Distance(soldierPosition, transform.position) <= 1f) { return; }

        transform.DOLocalMove(soldierPosition, MOVE_DURATION);
    }

    public void SetSoldierPosition(Vector3 newSoldPos)
    {
        soldierPosition = newSoldPos;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall")) { isBlocked = true; }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall")) { isBlocked = false; }
    }
}
