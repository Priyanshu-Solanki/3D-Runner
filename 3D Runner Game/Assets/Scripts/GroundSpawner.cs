using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundSpawner : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject[] paths;
    public GameObject[] obstacles; 

    Vector3 lastPos;
    float nextPos = 7.6f;
    void Start()
    {
        lastPos = paths[0].transform.position;

        for(int i=0;i<15;i++)
        {
            InitialGround(0);
        }

        InvokeRepeating("SpawnGround", 1f, 0.8f);
    }

    private void Update()
    {
        if(GameManager.instance.gameOver == true)
        {
            StopSpawning();
        }
    }

    void StopSpawning()
    {
        CancelInvoke("SpawnGround");
        CancelInvoke("SpawnGroundRight");
        CancelInvoke("SpawnGroundLeft");
    }
    void InitialGround(int var)
    {
        Vector3 pos = lastPos;
        Quaternion rot = Quaternion.identity;
        if (var == 0)
        {
            pos.z += nextPos;
            rot = Quaternion.identity;
        }
        else if (var == 1)
        {
            pos.x += nextPos;
            rot = Quaternion.Euler(0f, 90f, 0f);
        }
        else
        {
            pos.x -= nextPos;
            rot = Quaternion.Euler(0f, -90f, 0f);
        }

        GameObject p;
        int rnd = Random.Range(0, 5);
        if (rnd > 3)
        {
            p = paths[1];
        }
        else
        {
            p = paths[0];
        }
            

        Instantiate(p, pos, rot);
        //p.transform.position = pos;
        //p.transform.rotation = rot;

        lastPos = pos;
    }

    void SpawnGround()
    {
        Vector3 pos = lastPos;
        Quaternion rot = Quaternion.identity;
        pos.z += nextPos;
 

        GameObject p;
        int rnd = Random.Range(0, 5);
        if(rnd > 3)
        {
            p = p = paths[1];
        }
        else
        {
            int num = Random.Range(0, 20);
            if(num > 17)
            {
                if(num%2 == 0)
                {
                    Instantiate(obstacles[0], new Vector3(pos.x, pos.y, Random.Range(lastPos.z + 1f, pos.z - 1f)), rot);
                }
                else
                {
                    Instantiate(obstacles[1], new Vector3(pos.x, pos.y, Random.Range(lastPos.z + 1f, pos.z - 1f)), rot);
                }
            }
            p = paths[0];
        }

        Instantiate(p, pos, rot);
        //p.transform.position = pos;
        //p.transform.rotation = rot;

        lastPos = pos;

        if (rnd == 4 && Player_Controller.instance.movingDirection == 0)
        {
            SpawnSmallBridgeZ();
        }

        rnd = Random.Range(0, 20);
        if(rnd > 17)
        {
            if(rnd == 18)
            {
                CancelInvoke("SpawnGround");
                Instantiate(paths[4], lastPos + new Vector3(0f, 0f, 1.8f), Quaternion.identity);
                lastPos = lastPos + new Vector3(-1.8f, 0, 1.8f);
                InitialGround(2);
                InvokeRepeating("SpawnGroundLeft", 1f, 0.8f);
            }
            else if(rnd == 19)
            {
                CancelInvoke("SpawnGround");
                Instantiate(paths[3], lastPos + new Vector3(0f, 0f, 1.8f), Quaternion.identity);
                lastPos = lastPos + new Vector3(1.8f, 0, 1.8f);
                InitialGround(1);
                InvokeRepeating("SpawnGroundRight", 1f, 0.8f);
            }
        }
    }

    void SpawnGroundRight()
    {
        Vector3 pos = lastPos;
        Quaternion rot = Quaternion.Euler(0f, 90f, 0f);
        pos.x += nextPos;


        GameObject p;
        int rnd = Random.Range(0, 5);
        if (rnd > 3)
        {
            p = paths[1];
        }
        else
        {
            p = paths[0];

            int num = Random.Range(0, 20);
            if (num > 17)
            {
                if (num % 2 == 0)
                {
                    Instantiate(obstacles[0], new Vector3(Random.Range(lastPos.x + 1f, pos.x - 1f), pos.y,pos.z) , Quaternion.Euler(0f, 90f, 0f));
                }
                else
                {
                    Instantiate(obstacles[1], new Vector3(Random.Range(lastPos.x + 1f, pos.x - 1f), pos.y, pos.z), Quaternion.Euler(0f, 90f, 0f));
                }
            }
        }


        Instantiate(p, pos, rot);
        //p.transform.position = pos;
        //p.transform.rotation = rot;


        lastPos = pos;

        if (rnd == 4 && Player_Controller.instance.movingDirection == 0)
        {
            SpawnSmallBridgeRight();
        }

        rnd = Random.Range(0, 10);
        if(rnd == 9)
        {
            CancelInvoke("SpawnGroundRight");
            Instantiate(paths[4], lastPos + new Vector3(1.8f, 0f, 0f), Quaternion.Euler(0f,90f,0f));
            lastPos = lastPos + new Vector3(1.8f, 0, 1.8f);
            InitialGround(0);
            InvokeRepeating("SpawnGround", 1f, 0.8f);
        }
    }

    void SpawnGroundLeft()
    {
        Vector3 pos = lastPos;
        Quaternion rot = Quaternion.Euler(0f, -90f, 0f);
        pos.x -= nextPos;


        GameObject p;
        int rnd = Random.Range(0, 5);
        if (rnd > 3)
        {
            p = paths[1];
        }
        else
        {
            p = paths[0];

            int num = Random.Range(0, 20);
            if (num > 17)
            {
                if (num % 2 == 0)
                {
                    Instantiate(obstacles[0], new Vector3(Random.Range(lastPos.x - 1f, pos.x + 1f), pos.y, pos.z), Quaternion.Euler(0f, -90f, 0f));
                }
                else
                {
                    Instantiate(obstacles[1], new Vector3(Random.Range(lastPos.x - 1f, pos.x + 1f), pos.y, pos.z), Quaternion.Euler(0f, -90f, 0f));
                }
            }
        }
            

        Instantiate(p, pos, rot);
        //p.transform.position = pos;
        //p.transform.rotation = rot;


        lastPos = pos;

        if (rnd == 4 && Player_Controller.instance.movingDirection == 0)
        {
            SpawnSmallBridgeLeft();
        }

        rnd = Random.Range(0, 10);
        if (rnd == 9)
        {
            CancelInvoke("SpawnGroundLeft");
            Instantiate(paths[3], lastPos + new Vector3(-1.8f, 0f, 0f), Quaternion.Euler(0,-90f,0f));
            lastPos = lastPos + new Vector3(-1.8f, 0, 1.8f);
            InitialGround(0);
            InvokeRepeating("SpawnGround", 1f, 0.8f);
        }
    }

    void SpawnSmallBridgeZ()
    {
        Vector3 pos = lastPos;
        pos.z += nextPos;

        //GameObject p = Spawner.instance.GetSmallBridge();
        //p.transform.position = pos + new Vector3(Random.Range(-1, 2), 0f, 0f);
        //p.transform.rotation = Quaternion.identity;

        Instantiate(paths[2], pos + new Vector3(Random.Range(-1,2),0f,0f), Quaternion.identity);

        lastPos = pos;
    }

    void SpawnSmallBridgeRight()
    {
            Vector3 pos = lastPos;
            pos.x += nextPos;

       // GameObject p = Spawner.instance.GetSmallBridge();
       // p.transform.position = pos + new Vector3(0f, 0f, Random.Range(-1, 2));
        //p.transform.rotation = Quaternion.Euler(0, 90f, 0);
        Instantiate(paths[2], pos + new Vector3(0f, 0f, Random.Range(-1, 2)), Quaternion.Euler(0, 90f, 0));

            lastPos = pos;
        }
     void SpawnSmallBridgeLeft()
     {
            Vector3 pos = lastPos;
            pos.x -= nextPos;

        //GameObject p = Spawner.instance.GetSmallBridge();
        //p.transform.position = pos + new Vector3(0f, 0f, Random.Range(-1, 2));
        //p.transform.rotation = Quaternion.Euler(0, -90f, 0);

          Instantiate(paths[2], pos + new Vector3(0f, 0f, Random.Range(-1, 2)), Quaternion.Euler(0, -90f, 0));

            lastPos = pos;
        }
    }
