using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DictionaryPooling<T>
{
    private Transform fatherPooling;
    private int size = 10;
    private Array t_values;
    private List<GameObject> prefabs = new List<GameObject>();

    private Dictionary<T, Queue<GameObject>> objectPool;

    public void InitializePool(int poolSize, GameObject[] newPrefabs)
    {
        fatherPooling = GameObject.FindGameObjectWithTag("Pool").GetComponent<Transform>();
        objectPool = new Dictionary<T, Queue<GameObject>>();
        size = poolSize;

        foreach(GameObject go in newPrefabs)
        {
            prefabs.Add(go);
        }

        if (typeof(T).IsEnum)
        {
            CreatePoolEnum();
        }
        else if(typeof(T) == typeof(string))
        {
            CreatePoolString();
        }
    }

    private void CreatePoolEnum()
    {
        t_values = Enum.GetValues(typeof(T));
        string[] enumNames = Enum.GetNames(typeof(T));

        for (int i = 0; i < t_values.Length; i++)
        {
            T enumValue = (T) t_values.GetValue(i);
            string enumName = enumNames[i];

            GameObject fatherOfFutureChilds = new GameObject(enumName + "_pool");
            fatherOfFutureChilds.transform.parent = fatherPooling;

            Queue<GameObject> queue = new Queue<GameObject>();
            objectPool[enumValue] = queue;

            // Instanciamos los objetos
            for(int j = 0; j < size; j++)
            {
                GameObject go = MonoBehaviour.Instantiate(prefabs[i], fatherOfFutureChilds.transform);
                queue.Enqueue(go);
                go.SetActive(false);
            }
        }
    }

    private void CreatePoolString()
    {
        t_values = prefabs.Select(p => p.name).ToArray();

        for (int i = 0; i < t_values.Length; i++)
        {
            T enumValue = (T)t_values.GetValue(i);

            GameObject fatherOfFutureChilds = new GameObject(enumValue + "_pool");
            fatherOfFutureChilds.transform.parent = fatherPooling;

            Queue<GameObject> queue = new Queue<GameObject>();
            objectPool[enumValue] = queue;

            // Instanciamos los objetos
            for (int j = 0; j < size; j++)
            {
                GameObject go = MonoBehaviour.Instantiate(prefabs[i], fatherOfFutureChilds.transform);
                queue.Enqueue(go);
                go.SetActive(false);
            }
        }
    }

    private void AddObjPool(GameObject go)
    {
        T valueName = (T)(object)go;
        GameObject fatherOfFutureChilds = new GameObject(go.name + "_pool");
        fatherOfFutureChilds.transform.parent = fatherPooling;

        prefabs.Add(go);

        Queue<GameObject> queue = new Queue<GameObject>();
        objectPool.Add(valueName, queue);

        // Instanciamos los objetos
        for (int j = 0; j < size; j++)
        {
            GameObject newGO = MonoBehaviour.Instantiate(go, fatherOfFutureChilds.transform);
            queue.Enqueue(newGO);
            go.SetActive(false);
        }
    }

    public GameObject GetObject(string objName)
    {
        int indexPrefab = -1;
        T value_type = default(T);

        for(int i = 0; i < prefabs.Count; i++)
        {

            if(prefabs[i].name.Equals(objName))
            {
                indexPrefab = i;
                value_type = (T)t_values.GetValue(i);
                break;
            }
        }

        GameObject go = null;
        objectPool[value_type].TryDequeue(out go);

        if(go == null && indexPrefab >= 0)
        {
            GameObject fatherOfFutureChilds = GameObject.Find(value_type.ToString()+"_pool");
            go = MonoBehaviour.Instantiate(prefabs[indexPrefab], fatherOfFutureChilds.transform);
            objectPool[value_type].Enqueue(go);
            go.SetActive(false);

            objectPool[value_type].TryDequeue(out go);
        }

        return go;
    }

    public void ReturnToPool(GameObject go)
    {
        T value_type = default(T);

        for (int i = 0; i < prefabs.Count; i++)
        {
            string prefName = prefabs[i].name+"(Clone)";

            if (prefName.Equals(go.name))
            {
                value_type = (T)t_values.GetValue(i);
                GameObject fatherType = GameObject.Find(value_type.ToString() + "_pool");
                go.transform.parent = fatherType.transform;
                break;
            }
        }

        go.SetActive(false);

        objectPool[value_type].Enqueue(go);
    }
}
