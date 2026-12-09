using UnityEngine;

public class MovePlat : MonoBehaviour
{
    public Transform a;
    public Transform b;

    private bool dir = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (transform.position == a.position)
        {
            dir = true;
        }
        else if (transform.position == b.position)
        {
            dir = false;
        }
        if (dir)
        {
            transform.position = Vector3.MoveTowards(transform.position,b.position,2 * Time.deltaTime);

        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position,a.position,2 * Time.deltaTime);
            
        }
    }
}
