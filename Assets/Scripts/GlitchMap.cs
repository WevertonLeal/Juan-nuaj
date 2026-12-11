using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class GlitchMap : MonoBehaviour
{
    public bool has_wall;
    TilemapCollider2D tmc;
    Tilemap tm;
    float timer = 1.5f;
    bool disabled = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tmc = GetComponent<TilemapCollider2D>();
        tm = GetComponent<Tilemap>();
    }

    // Update is called once per frame
    void Update()
    {
        if (has_wall)
        {

            if (InputSystem.actions.FindAction("Interact").WasPressedThisFrame())
            {
                if (!disabled)
                {
                    disabled = true;
                    tmc.enabled = false;
                    tm.color = new Color(1, 0, 0, 0.5f);
                }
            }
        }

        if (disabled)
        {
            timer -= Time.deltaTime;
        }
        if (timer <= 0)
        {
            disabled = false;
            tmc.enabled = true;
            timer = 1.5f;
            tm.color = new Color(1, 0, 0, 1f);
        }
    }
}
