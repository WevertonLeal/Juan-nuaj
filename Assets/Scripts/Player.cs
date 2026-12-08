using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Transform teleport_pos;
    float xAxis = 0.0f;
    float speed = 10.0f;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Camera2D.isMoving){
            rb.gravityScale = 0;
            xAxis = 0f;
            return;
            }
        else
        {
        rb.gravityScale = 10;
        Vector2 move = InputSystem.actions.FindAction("Move").ReadValue<Vector2>();
        if (InputSystem.actions.FindAction("Jump").IsPressed() && TpCheck.canTP)
            {
                if(TpCheck.range < 3.1f)
                {
                    TpCheck.range += 4 * Time.deltaTime;
                }
            }
         if (InputSystem.actions.FindAction("Jump").WasReleasedThisFrame())
            {
                if (!TpFinalCheck.isOnCelling)
                {
                    transform.position = teleport_pos.position;
                }
                TpCheck.range = 1.0f;
            }
        xAxis = move.x;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(xAxis,0f) * speed;

        if(rb.position.y > 5)
        {
            rb.position = new Vector2(rb.position.x,-4.5f);
        }

        if(rb.position.y < -5)
        {
            rb.position = new Vector2(rb.position.x,4.5f);
        }
    }


}
