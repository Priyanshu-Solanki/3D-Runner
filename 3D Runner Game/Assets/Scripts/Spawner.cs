using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    // Start is called before the first frame update
    public static Spawner instance;

    public GameObject ground;
    public GameObject bridge;
    public GameObject smallBridge;

    [SerializeField] List<GameObject> pooledGround;
    [SerializeField] List<GameObject> pooledBridge;
    [SerializeField] List<GameObject> pooledSmallBridge;

    int amtGroundPool = 60;
    int amtBridgePool = 50;
    int amtSmallBridgePool = 20;

    void Awake()
    {
        if (instance == null)
            instance = this;
    }

    void Start()
    {
        pooledGround = new List<GameObject>();
        pooledBridge = new List<GameObject>();
        pooledSmallBridge = new List<GameObject>();

        GameObject temp;
        for (int i = 0; i < amtGroundPool; i++)
        {
            temp = Instantiate(ground);
            pooledGround.Add(temp);
            temp.SetActive(false);
        }

        for (int i = 0; i < amtBridgePool; i++)
        {
            temp = Instantiate(bridge);
            pooledBridge.Add(temp);
            temp.SetActive(false);
        }

        for (int i = 0; i < amtSmallBridgePool; i++)
        {
            temp = Instantiate(smallBridge);
            pooledSmallBridge.Add(temp);
            temp.SetActive(false);
        }
    }

    public GameObject GetGround()
    {
        for (int i = 0; i < amtGroundPool; i++)
        {
            if (!pooledGround[i].activeInHierarchy)
            {
                pooledGround[i].SetActive(true);
                return pooledGround[i];
            }
        }

        Debug.Log(".................................");
        return null;
    }

    public GameObject GetBridge()
    {
        for (int i = 0; i < amtBridgePool; i++)
        {
            if (!pooledBridge[i].activeInHierarchy)
            {
                pooledBridge[i].SetActive(true);
                return pooledBridge[i];
            }
        }
        return null;
    }

    public GameObject GetSmallBridge()
    {
        for (int i = 0; i < amtSmallBridgePool; i++)
        {
            if (!pooledSmallBridge[i].activeInHierarchy)
            {
                pooledSmallBridge[i].SetActive(true);
                return pooledSmallBridge[i];
            }
        }
        return null;
    }
}
