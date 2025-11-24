using UnityEngine;

// Simple isometric/top-down movement using Rigidbody2D.
// Attach to Player GameObject (with Rigidbody2D, Collider2D).
// Set Rigidbody2D bodyType = Dynamic, Freeze Z rotation.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4.0f;         // units per second
    public bool useNormalizedInput = true; // normalize diagonal movement

    Rigidbody2D rb;
    Vector2 input;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Read input (WASD / Arrow keys)
        float h = Input.GetAxisRaw("Horizontal"); // -1..1
        float v = Input.GetAxisRaw("Vertical");   // -1..1

        // Convert to isometric axes if you want a visual isometric mapping:
        // For many isometric projects you still move in world X/Y, but sprites are drawn isometrically.
        // If you need axis skew (45° iso), rotate input vector by 45°:
        // Vector2 iso = new Vector2(h - v, (h + v) * 0.5f); // example mapping (optional)
        // input = iso;

        input = new Vector2(h, v);
        if (useNormalizedInput && input.sqrMagnitude > 1f) input = input.normalized;
    }

    void FixedUpdate()
    {
        Vector2 delta = input * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + delta);
    }
}
