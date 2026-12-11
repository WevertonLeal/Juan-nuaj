using System.Collections.Generic;
using UnityEngine;

public class Stalker : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private int delayFrames = 120;
    [SerializeField] private bool enableFloat = true;
    [SerializeField] private float floatAmplitude = 0.15f;
    [SerializeField] private float floatFrequency = 4f;

    public static bool can_move;

    private Queue<Vector3> positionHistory = new Queue<Vector3>();
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D circleCollider;
    private Vector3 lastPosition;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();
        spriteRenderer.enabled = false;
        circleCollider.enabled = false;
        lastPosition = transform.position;
    }

    private void FixedUpdate()
    {
        if (can_move)
        {
        circleCollider.enabled = true;
        spriteRenderer.enabled = true;
        if (target == null) return;
        positionHistory.Enqueue(target.position);
        if (positionHistory.Count > delayFrames)
        {
            Vector3 nextPos = positionHistory.Dequeue();
            float yOffset = 0f;
            if (enableFloat)
            {
                yOffset = Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
            }

            Vector3 finalPosition = new Vector3(nextPos.x, nextPos.y + yOffset, transform.position.z);
            if (spriteRenderer != null && Mathf.Abs(finalPosition.x - lastPosition.x) > 0.001f)
            {
                spriteRenderer.flipX = finalPosition.x < lastPosition.x;
            }

            transform.position = finalPosition;
            lastPosition = finalPosition;
        }
        }
    }
}
