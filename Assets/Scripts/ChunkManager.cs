using System.Collections;
using UnityEngine;

[System.Serializable]
public class FloorObjects
{
    public string objectKey;
    public bool isDangerous;
}

public class ChunkManager : MonoBehaviour
{
    [Header("Floor Settings")]
    private const string FLOOR_PREFAB_KEY = "Hypercasual_floor";
    private const string OBJ_PARENT_NAME = "Objects";
    private const int Z_DISTANCE_BETWEEN_FLOORS = 16;
    private int createdFloors = 0;
    [SerializeField] private Transform floorParent;

    [Header("Object keys")]
    [SerializeField] private FloorObjects[] objects;

    [Header("Max things")]
    private const float MAX_X_SPAWN = 6f;
    private const float MAX_Z_SPAWN = 7f;

    private const int MIN_THINGS_FLOOR = 1;
    private const int MAX_THINGS_FLOOR = 3;

    private const int SECURE_FLOORS = 2;
    private const int MAX_ATTEMPS_FIRST_FLOOR = 100;

    private const int MAX_FLOORS = 5;

    [Header("Other")]
    private const float WAIT_DELETE_FLOOR = 2f;

    public static ChunkManager instance;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        createdFloors = floorParent.childCount;

        for(int i = createdFloors; i < MAX_FLOORS; i++)
        {
            if((i+1) < SECURE_FLOORS)
            {
                CreateFloor(true);
            }
            else
            {
                CreateFloor(false);
            }
        }
    }

    public void CreateFloor(bool secureFloor)
    {
        GameObject floor = GameController.instance.pooling.GetObject(FLOOR_PREFAB_KEY);
        floor.transform.position = new Vector3(0f, 0f, Z_DISTANCE_BETWEEN_FLOORS * createdFloors);
        floor.transform.parent = floorParent;
        floor.SetActive(true);

        if(floorParent.childCount > MAX_FLOORS)
        {
            StartCoroutine(ReturnFloorToPool());
        }

        int thingsInFloor = Random.Range(MIN_THINGS_FLOOR, (MAX_THINGS_FLOOR + 1));

        for (int i = 0; i < thingsInFloor; i++)
        {
            int objectSelected = Random.Range(0, objects.Length);

            if (secureFloor)
            {
                int attemps = 0;

                while (objects[objectSelected].isDangerous && attemps < MAX_ATTEMPS_FIRST_FLOOR)
                {
                    objectSelected = Random.Range(0, objects.Length);
                    attemps++;
                }
            }

            GameObject obj = GameController.instance.pooling.GetObject(objects[objectSelected].objectKey);
            obj.transform.parent = floor.transform.Find(OBJ_PARENT_NAME).transform;

            float x = Random.Range(-MAX_X_SPAWN, MAX_X_SPAWN);
            float z = Random.Range(-MAX_Z_SPAWN, MAX_Z_SPAWN);

            obj.transform.localPosition = new Vector3(x, 0f, z);
            obj.SetActive(true);

            for (int j = 0; j < obj.transform.childCount; j++)
            {
                obj.transform.GetChild(j).gameObject.SetActive(true);
            }
        }

        createdFloors++;
    }

    private IEnumerator ReturnFloorToPool()
    {
        GameObject objParent = floorParent.GetChild(0).Find(OBJ_PARENT_NAME).gameObject;

        yield return new WaitForSeconds(WAIT_DELETE_FLOOR);

        if (objParent.transform.childCount > 0)
        {
            for (int i = (objParent.transform.childCount - 1); i > 0; i--)
            {
                GameObject obj = objParent.transform.GetChild(i).gameObject;

                GameController.instance.pooling.ReturnToPool(obj);
            }
        }

        GameController.instance.pooling.ReturnToPool(floorParent.GetChild(0).gameObject);
    }

    public int GetCreatedFloors()
    {
        return createdFloors;
    }
}
