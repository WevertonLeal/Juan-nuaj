using UnityEngine;
using UnityEngine.InputSystem;
public class Player : MonoBehaviour
{
    public bool has_tp;
    public bool has_fall;
    public static bool cam_fall;
    public Animator ani;
    public Animator aniTp;
    public SpriteRenderer sprite;
    public SpriteRenderer sprite_telep;
    public Transform teleport_pos;

    public GameObject telep_obj;

    public LayerMask floor;
    public LayerMask platform;
    float xAxis = 0.0f;
    float speed = 5.0f;

    float immuneTimer = 0f;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam_fall = has_fall;
    }

    // Update is called once per frame
    void Update()
    {
        if (Camera2D.isMoving)
        {
            rb.gravityScale = 0;
            xAxis = 0f;
            return;
        }
        else
        {
            rb.gravityScale = 10;
            Vector2 move = InputSystem.actions.FindAction("Move").ReadValue<Vector2>();

            if (has_tp)
            {
                if (InputSystem.actions.FindAction("Jump").IsPressed() && TpCheck.canTP)
                {
                    if (TpCheck.range < 3.1f)
                    {
                        TpCheck.range += 4 * Time.deltaTime;
                        sprite_telep.enabled = true;
                    }
                }

                if (InputSystem.actions.FindAction("Jump").WasReleasedThisFrame())
                {
                    Telep();
                }
            }
            xAxis = move.x;
            if (xAxis != 0)
            {
                ani.SetBool("Walk", true);
                if (xAxis < 0)
                {
                    sprite.flipX = true;
                }
                else { sprite.flipX = false; }
            }
            else { ani.SetBool("Walk", false); }
        }
    }

    void Telep()
    {
        if (!TpFinalCheck.isOnCelling)
        {
            aniTp.SetTrigger("Change");
            //await Awaitable.WaitForSecondsAsync(0.5f);
            sprite_telep.enabled = false;
            telep_obj.transform.position = teleport_pos.position;
            transform.position = teleport_pos.position;
            Instantiate(telep_obj);
            TpCheck.range = 1.0f;
        }
        else
        {
            //await Awaitable.WaitForSecondsAsync(0.5f);
            TpCheck.range = 1.0f;

        }
    }

    void FixedUpdate()
    {
        CastRay();
        if (immuneTimer > 0)
        {
            immuneTimer -= Time.deltaTime;
        }
        else
        {
            sprite.flipY = false;
        }
        rb.linearVelocity = new Vector2(xAxis, 0f) * speed;

        if (has_fall)
        {

            if (rb.position.y > 5)
            {
                rb.position = new Vector2(rb.position.x, -4.5f);
            }

            if (rb.position.y < -5)
            {
                rb.position = new Vector2(rb.position.x, 4.5f);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!Camera2D.isMoving)
        {
            if (collision.gameObject.tag == "Respawn" && immuneTimer <= 0)
            {
                DeadScreen.DeadBro();
            }
            if (collision.gameObject.tag == "Power")
            {
                sprite.flipY = true;
                immuneTimer = 10f;
                Destroy(collision.gameObject);
            }
        }
    }

    void CastRay()
    {
        RaycastHit2D teleCast = Physics2D.Raycast(transform.position, Vector2.down, 0.7f, floor);
        ani.SetBool("Fall", teleCast.collider == null);

        RaycastHit2D groundCheck = Physics2D.Raycast(transform.position, Vector2.down, 0.7f, platform);
        bool on_plat = groundCheck.collider != null;
        if (on_plat)
        {
            transform.parent = groundCheck.collider.gameObject.transform;
        }
        else
        {
            transform.parent = null;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = ani.GetBool("Fall") ? Color.green : Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * 0.7f);
    }
}
