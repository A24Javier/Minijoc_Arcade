using UnityEngine;
using System;

public class TriggerDetector : MonoBehaviour
{
    [SerializeField] private CrowdManager crowdManager;

    private void OnTriggerEnter(Collider other)
    {
        long activeSoldiers = crowdManager.GetActiveSoldiers();

        if (other.gameObject.CompareTag("Barrier"))
        {
            DoorController doorController = other.gameObject.GetComponent<DoorController>();

            if (!doorController.enabled) { return; }

            long soldierOperation = 0;

            switch (doorController.operationType)
            {
                case OperationType.Add:
                    soldierOperation = doorController.count;
                    crowdManager.CreateSoldiers(soldierOperation);
                    break;
                case OperationType.Multiply:
                    soldierOperation = (activeSoldiers * doorController.count) - activeSoldiers;
                    crowdManager.CreateSoldiers(soldierOperation);
                    break;
                case OperationType.Substract:
                    soldierOperation = doorController.count;
                    crowdManager.AbstractSoldiers(soldierOperation);
                    break;
                case OperationType.Split:
                    soldierOperation = (activeSoldiers / doorController.count);
                    crowdManager.AbstractSoldiers(soldierOperation);
                    break;
            }

            if(doorController.operationType == OperationType.Add || doorController.operationType == OperationType.Multiply)
            {
                GameplayData.instance.AddPoints(soldierOperation);
            }
            

            doorController.enabled = false;
        }
        else if (other.gameObject.CompareTag("FloorBarrier"))
        {
            ChunkManager.instance.CreateFloor(false);
        }
    }
}
