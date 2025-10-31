using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    public GameManager gamemanager;
    private bool lemon = false;
    public float deltaspeed = 0.05f;
    public float speed = 7f;
    public float gravity = 20f;
    public float jumphigh = 2f;
    public int linetomove = 1;
    public float distanceline = 3f;
    public float verticalspeed = 0f;
    public float smoothspeed = 10f;
    void Start()
    {
        InvokeRepeating("IncreaseSpeed", 1f, 1f);
        controller = GetComponent<CharacterController>();
    }


    void Update()
    {
        HandleInput();
        MovingPlayer();
    }

    //private void FixedUpdate()
    //{
    //    controller.Move(Vector3.forward * speed * Time.deltaTime);
    //}

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            linetomove = Mathf.Clamp(linetomove + 1, 0, 2);
        }
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            linetomove = Mathf.Clamp(linetomove - 1, 0, 2);
        }
        if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
        {
            verticalspeed = Mathf.Sqrt(3f * gravity * jumphigh);
        }
    }

    void MovingPlayer()
    {
        float targetx = (linetomove - 1) * distanceline;
        Vector3 currentposition = transform.position;
        float newx = Mathf.Lerp(currentposition.x, targetx, Time.deltaTime * smoothspeed);
        if (controller.isGrounded && verticalspeed < 0)
        {
            verticalspeed = -0.1f;
        }
        else
        {
            verticalspeed -= gravity * Time.deltaTime;
        }
        Vector3 movevector = new Vector3(newx - currentposition.x, verticalspeed * Time.deltaTime, speed * Time.deltaTime);
        controller.Move(movevector);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Obstacles") && !lemon)
        {
            lemon = true;
            gamemanager.RecountHP(-1);
            StartCoroutine(MakePausa());
        }
    }

    IEnumerator MakePausa()
    {
        yield return new WaitForSeconds(1.5f);
        lemon = false;
    }

    void IncreaseSpeed()
    {
        speed += deltaspeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Collect"))
        {
            gamemanager.AddCandys(1);
            Destroy(other.gameObject);
        }
        if (other.gameObject.CompareTag("MoreCollect"))
        {
            gamemanager.AddCandys(10);
            Destroy(other.gameObject);
        }
        if (other.gameObject.CompareTag("CollectHP"))
        {
            gamemanager.RecountHP(1);
            Destroy(other.gameObject);
        }
    }
}
