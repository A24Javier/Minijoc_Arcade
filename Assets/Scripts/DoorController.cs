using UnityEngine;
using TMPro;

public enum OperationType
{
    Add, Multiply, Substract, Split
}

public class DoorController : MonoBehaviour
{
    public int count;
    [SerializeField] private TMP_Text countText;

    [SerializeField] private SpriteRenderer barrierSprRen;
    [SerializeField] private Color blue, red;

    public OperationType operationType;
    private readonly char[] operationSymbols = { '+', 'x', '-', '/'};

    private void OnEnable()
    {
        RandomizeDoor();
    }

    private void RandomizeDoor()
    {
        int possOperType = Random.Range(0, 100);

        if (possOperType <= 25) // Suma
        {
            operationType = OperationType.Add;
            count = Random.Range(3, 25);
        }
        else if (possOperType >= 26 && possOperType <= 50) // Multiplicar
        {
            operationType = OperationType.Multiply;
            count = Random.Range(2, 5);
        }
        else if (possOperType >= 51 && possOperType <= 75) // Restar
        {
            operationType = OperationType.Substract;
            count = Random.Range(10, 40);
        }
        else if (possOperType >= 76) // Dividir
        {
            operationType = OperationType.Split;
            count = 2;
        }

        SetupBarrier();
    }

    public void SetupBarrier()
    {
        int operTypeInt = System.Convert.ToInt32(operationType);
        char operationSymbol = operationSymbols[operTypeInt];

        barrierSprRen.color = (operTypeInt >= 2) ? red : blue;

        countText.text = operationSymbol + count.ToString();
    }
}
