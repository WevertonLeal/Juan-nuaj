using UnityEngine;

public class Bullet : MonoBehaviour
{
    float speed = 2.5f;
    float lifeTime = 8f;

    void Update()
    {
        transform.localPosition += transform.right * speed * Time.deltaTime;
        lifeTime -= Time.deltaTime;
        if(lifeTime <= 0)
        {
            Destroy(gameObject);
        }
    }
}
