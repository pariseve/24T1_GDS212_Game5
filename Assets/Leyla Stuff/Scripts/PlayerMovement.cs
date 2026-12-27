using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float initialMoveSpeed = 5f;
    private float moveSpeed;

    [Header("Collision Detection")]
    [SerializeField] private LayerMask borderLayer;
    [SerializeField] private float collisionRadius = 0.3f;
    [SerializeField] private float collisionOffset = 0.05f;

    private Rigidbody rb;
    private Vector3 movementDirection;
    private Vector3 lastMovementDirection = Vector3.right;

    private Animator[] childAnimators;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        childAnimators = GetComponentsInChildren<Animator>();

        moveSpeed = initialMoveSpeed;

        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotation |
                         RigidbodyConstraints.FreezePositionY;
    }

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        movementDirection = new Vector3(
            horizontalInput,
            0f,
            verticalInput
        ).normalized;

        if (moveSpeed == 0f)
        {
            movementDirection = Vector3.zero;
        }

        UpdateAnimations();
    }

    void FixedUpdate()
    {
        Vector3 desiredMovement = movementDirection * moveSpeed;

        if (desiredMovement == Vector3.zero)
        {
            rb.velocity = Vector3.zero;
            return;
        }

        float distance = desiredMovement.magnitude * Time.fixedDeltaTime;

        bool blocked = Physics.SphereCast(
            rb.position,
            collisionRadius,
            movementDirection,
            out RaycastHit hit,
            distance + collisionOffset,
            borderLayer,
            QueryTriggerInteraction.Ignore
        );

        if (blocked)
        {
            // Stop immediately when approaching a border
            rb.velocity = Vector3.zero;
        }
        else
        {
            rb.velocity = desiredMovement;
        }
    }

    void UpdateAnimations()
    {
        foreach (Animator animator in childAnimators)
        {
            if (movementDirection != Vector3.zero)
            {
                if (movementDirection.x != 0)
                {
                    lastMovementDirection = movementDirection.x > 0
                        ? Vector3.right
                        : Vector3.left;

                    animator.Play(
                        movementDirection.x > 0
                            ? "WalkRight"
                            : "WalkLeft"
                    );
                }
                else
                {
                    animator.Play(
                        lastMovementDirection.x > 0
                            ? "WalkRight"
                            : "WalkLeft"
                    );
                }
            }
            else
            {
                animator.Play(
                    lastMovementDirection.x > 0
                        ? "IdleRight"
                        : "IdleLeft"
                );
            }
        }
    }

    public void FreezeMovement()
    {
        moveSpeed = 0f;
        movementDirection = Vector3.zero;

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
        }
    }

    public void UnfreezeMovement()
    {
        moveSpeed = initialMoveSpeed;
    }
}






