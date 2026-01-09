using UnityEngine;

public class SensorsManager : MonoBehaviour
{
    [Header("Acelerometro")]
    private Vector3 accel;

    [Header("Brújula")]
    private float heading;

    [Header("Otros")]
    public static SensorsManager instance;

    void Start()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        Input.compass.enabled = true;
    }

    void Update()
    {
        accel = Input.acceleration;
        heading = Input.compass.trueHeading;
    }

    public Vector3 GetAccel()
    {
        return accel;
    }

    public float GetHeading()
    {
        return heading;
    }
}
