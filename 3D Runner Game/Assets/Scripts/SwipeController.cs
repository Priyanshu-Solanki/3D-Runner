using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwipeController : MonoBehaviour
{
    public float maxTime;
    public float minDistance;

    float startTime;
    float endTime;

    Vector3 startPos;
    Vector3 endPos;

    float swipetime;
    float swipedistance;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startPos = Input.mousePosition;
            startTime = Time.time;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            endPos = Input.mousePosition;
            endTime = Time.time;

            swipetime = endTime - startTime;
            swipedistance = (endPos - startPos).magnitude;

            if (swipetime < maxTime && swipedistance > minDistance)
            {
                Swipe();
            }


        }
    }

    void Swipe()
    {
        Vector2 distance = endPos - startPos;
        if (Mathf.Abs(distance.x) > Mathf.Abs(distance.y))
        {
            if (distance.x > 0)
            {
                Debug.Log("Right");
            }
            else
            {
                Debug.Log("Left");
            }
        }
        else
        {
            if (distance.y > 0)
            {
                Debug.Log("Up");
                Player_Controller.instance.Jump();
            }
            else
            {
                Debug.Log("Down");
                Player_Controller.instance.Roll();
            }
        }
    }
}
