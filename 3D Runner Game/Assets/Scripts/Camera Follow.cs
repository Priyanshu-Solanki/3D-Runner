using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow instance;
    [SerializeField] Transform playerTransform;

    Vector3 offset;
    Vector3 orgOffset;

    [SerializeField]
    float smoothRate;

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        offset = playerTransform.position - transform.position;
        orgOffset = offset;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        Vector3 currentPos = transform.position;
        Vector3 newPos = playerTransform.position - offset;

        transform.position = Vector3.Lerp(currentPos, newPos, smoothRate);
    }

    public void Right()
    {
        Vector3 offsetRight = new Vector3(offset.z, offset.y, offset.x);
        transform.position = transform.position + offset;
        offset = offsetRight;
    }

    public void Left()
    {
        Vector3 offsetLeft = new Vector3(-offset.z, offset.y, offset.x);
        transform.position = transform.position + offset;
        offset = offsetLeft;
    }

    public void Straight()
    {
        transform.position = transform.position + offset;
        offset = orgOffset;
    }
}
