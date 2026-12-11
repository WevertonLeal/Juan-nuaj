using UnityEngine;

public class StalkerArea : MonoBehaviour
{

void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            print("Gat");
            Stalker.can_move = true;
        }
    }
}
