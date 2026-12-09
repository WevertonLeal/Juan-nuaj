
using UnityEngine;

public class EnemyTurret : MonoBehaviour
{
    public Animator ani;
    public Transform playerRef;
    public Transform spawn_pos;
    public GameObject bullet;

    public float reload = 2f;
    float reloadStart = 2f;
    public int numBullets = 3;
    int numBulletsStart = 3;
    public float fireRate = 0.5f;
    float fireRateStart = 0.5f;

    void Start()
    {
        reloadStart = reload;
        numBulletsStart = numBullets;
        fireRateStart = fireRate;
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        var dis = Vector3.Distance(transform.position, playerRef.position);
        print(dis);
        if (dis < 6)
        {
            if (numBullets > 0)
            {
                ani.SetBool("Shot", true);
                fireRate -= Time.deltaTime;
                if (fireRate <= 0)
                {
                    SpawnBulltet();
                    fireRate = fireRateStart;
                    numBullets--;
                }
            }
            else
            {
                ani.SetBool("Shot", false);
                reload -= Time.deltaTime;
                if (reload <= 0)
                {
                    reload = reloadStart;
                    numBullets = numBulletsStart;
                }
            }
        }
        else
        {
            ani.SetBool("Shot", false);
        }
    }

    void SpawnBulltet()
    {
        Instantiate(bullet, spawn_pos.position, transform.rotation);
    }
}
