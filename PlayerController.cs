using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Ground Check (اختياري)")]
    [SerializeField] private Transform groundDetector;   // ضع Empty تحت اللاعب
    [SerializeField] private float groundCheckRadius = 0.3f;
    [SerializeField] private LayerMask groundLayer;      // اجعلها Ground Layer

    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        // حركة مستمرة للأمام
        rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
    }

    private void Update()
    {
        // ✅ فحص الأرض (اختياري فقط للـ Debug)
        if (groundDetector != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundDetector.position, groundCheckRadius, groundLayer);
            Color gizmoColor = isGrounded ? Color.green : Color.red;
            Debug.DrawLine(groundDetector.position, groundDetector.position + Vector3.down * 0.1f, gizmoColor);
        }

        // ✅ قفز غير محدود (عدد غير محدود من المرات)
        if (Input.GetMouseButtonDown(0))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}
