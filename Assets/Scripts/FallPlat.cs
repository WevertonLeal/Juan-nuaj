using UnityEngine;

public class FallPlat : MonoBehaviour
{
    private float timer = 1f;
    private Vector3 init_pos;
    private Vector3 final_pos;
    private bool can_fall;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        can_fall = false;
        init_pos = transform.position;
        final_pos = init_pos + (Vector3.down * 5);
    }

    // Update is called once per frame
    void Update()
    {
        if (can_fall)
        {
            timer += -1f * Time.deltaTime;
        }
        if (timer <= 0)
        {
            transform.position = Vector2.MoveTowards(transform.position, final_pos, 4f * Time.deltaTime);
        }
        if(transform.position == final_pos)
        {
            transform.position = init_pos;
            timer = 1f;
            can_fall = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            can_fall = true;
        }
    }
}