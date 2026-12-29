using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Controller : MonoBehaviour
{
    public float maxTime;
    public float minDistance;

    float startTime;
    float endTime;

    Vector3 startPos;
    Vector3 endPos;

    float swipetime;
    float swipedistance;

    [SerializeField] float tiltSpeed;
    [SerializeField] float horizontalSpeed;

    public static Player_Controller instance;
    public Rigidbody rb;
    Animator animator;
    CapsuleCollider capsuleCollider;

    [SerializeField] float speed;
    [SerializeField] float jumpForce;

    float t1;
    float curr;

    public int movingDirection;

    private void Awake()
    {
        if (instance == null)
            instance = this;

        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        capsuleCollider = GetComponent<CapsuleCollider>();
    }
    void Start()
    {
        rb.velocity = transform.forward * speed;
        movingDirection = 0;
        curr = capsuleCollider.height;
    }

    // Update is called once per frame
    void Update()
    {

        if(GameManager.instance.gameOver == true)
        {
            GameOver();
        }


        if(GameManager.instance.gameOver == false)
        {
            if (rb.velocity.magnitude < speed)
            {
                rb.velocity = transform.forward * speed;
            }
            Debug.DrawRay(transform.position, Vector3.down, Color.red);

            if (!Physics.Raycast(transform.position, Vector3.down, 1f))
            {
                //gameOver;
            }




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
                    rb.velocity = transform.forward * speed;
                }


            }
            if (Time.time - t1 > 0.8f && t1 != 0)
            {
                capsuleCollider.height = curr;
                rb.useGravity = true;
                t1 = 0;
            }
        }
        
    }

    private void FixedUpdate()
    {
        if(Input.acceleration.x > 0.25f || Input.acceleration.x < -0.25f)
        {
            if(Input.acceleration.x < 0.1f)
            {
                transform.Translate(Time.deltaTime * -tiltSpeed, 0f, 0f);
            }
            else
            {
                transform.Translate(Time.deltaTime * tiltSpeed, 0f, 0f);
            }
        }
        
        transform.Translate(Time.deltaTime * horizontalSpeed * Input.GetAxis("Horizontal"), 0f, 0f);
    }
    public void Roll()
    {
        animator.SetTrigger("Roll");
        rb.useGravity = false;
        capsuleCollider.height = 0.2f;

        t1 = Time.time;
    }

    public void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        capsuleCollider.height = 0.2f;
        animator.SetTrigger("Jump");
        rb.useGravity = true;
        t1 = Time.time;    
    }

    void Swipe()
    {
        Vector2 distance = endPos - startPos;
        if (Mathf.Abs(distance.x) > Mathf.Abs(distance.y))
        {
            if (distance.x > 0)
            {
                Debug.Log("Right");
                
                if(movingDirection == 0)
                {
                    //rb.velocity = Vector3.right * speed;
                    transform.Rotate(0f, 90f, 0f);
                    Camera.main.transform.Rotate(10f,90f,-10f);
                    CameraFollow.instance.Right();
                    movingDirection = 1;
                }
                else if(movingDirection == 2)
                {
                    //rb.velocity = Vector3.forward * speed;
                    transform.Rotate(0f, 90f, 0f);
                    Camera.main.transform.Rotate(10f, 90f, -10f);
                    CameraFollow.instance.Straight();
                    movingDirection = 0;
                }
            }
            else
            {
                Debug.Log("Left");
                if (movingDirection == 0)
                {
                    //rb.velocity = Vector3.left * speed;
                    transform.Rotate(0f, -90f, 0f);
                    Camera.main.transform.Rotate(10f, -90f, 10f);
                    CameraFollow.instance.Left();
                    movingDirection = 2;
                }
                else if (movingDirection == 1)
                {
                    //rb.velocity = Vector3.forward * speed;
                    Camera.main.transform.Rotate(10f, -90f, 10f);
                    CameraFollow.instance.Straight();
                    transform.Rotate(0f, -90f, 0f);
                    movingDirection = 0;
                }
            }
        }
        else
        {
            if (distance.y > 0)
            {
                Debug.Log("Up");
                Jump();
            }
            else
            {
                Debug.Log("Down");
                Roll();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log(collision.gameObject.name);

        if (collision.gameObject.tag == "Obstacle")
        {
            GameManager.instance.gameOver = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name);

        if (other.gameObject.tag == "Ground")
        {
            //other.gameObject.SetActive(false);
            Destroy(other.gameObject);
        }

        if (other.gameObject.tag == "Obstacle")
        {
            GameManager.instance.gameOver = true;
        }
    }
    public void GameOver()
    {
        animator.SetBool("Death", true);
        Camera.main.GetComponent<CameraFollow>().enabled = false;
        rb.velocity = Vector3.zero;
    }
    private void Disable(GameObject obj)
    {
        obj.SetActive(false);
    }
}
