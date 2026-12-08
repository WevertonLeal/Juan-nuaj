using UnityEngine;

public class TpCheck : MonoBehaviour
{

    public Transform refeImg;
    static public bool canTP;
    public LayerMask tpLayer;
    static public float range = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        CastRay();
        refeImg.position = transform.position + Vector3.up * range;
    }

    void CastRay()
    {
        RaycastHit2D teleCast = Physics2D.Raycast(transform.position, Vector2.up, range, tpLayer);
        canTP = teleCast.collider != null;
        canTP = !canTP;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = canTP ? Color.green : Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * range);
    }
}
