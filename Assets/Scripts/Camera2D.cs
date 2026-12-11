using UnityEngine;

public class Camera2D : MonoBehaviour
{
   public Transform target;
   public static bool isMoving = false;

   
   float xDistance = 0f;
   public static float yDistance = 0f;
   int dir = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        xDistance = target.position.x - transform.position.x;
        yDistance = target.position.y - transform.position.y;

        if(xDistance > 9f && !isMoving)
        {
            isMoving = true;
            dir = 1;
        }
        else if(xDistance <= -9f && !isMoving)
        {
            isMoving = true;
            dir = -1;
        }

        if (isMoving)
        {
            var offset = xDistance + (dir * 8);
            transform.position += Vector3.right * dir * 20 * Time.deltaTime;
            if(dir == 1 && offset <= 0)
            {
                isMoving = false;
            }
            else if(dir == -1 && offset >= 0)
            {
                isMoving = false;
            }

           
        }
        if (!Player.cam_fall)
        {
            transform.position = new Vector3(transform.position.x,target.position.y,transform.position.z);
        }
    }
}
