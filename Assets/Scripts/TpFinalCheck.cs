using UnityEngine;

public class TpFinalCheck : MonoBehaviour
{
    static public bool isOnCelling;
        public LayerMask tpLayer;

        void Update()
    {
        RaycastHit2D teleCast = Physics2D.CircleCast(transform.position, 0.1f, Vector2.up,0.1f,tpLayer);
        isOnCelling = teleCast.collider != null;
        print(isOnCelling);
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position,0.1f);
    }
}
