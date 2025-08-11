using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Animator animator; 

    private Rigidbody2D rb;
    private Vector2 targetPosition;
    private bool isMoving = false;

    private Vector2 previousPosition;
    private float stuckTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        targetPosition = rb.position;
        animator = GetComponent<Animator>(); 
    }

     void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            targetPosition = new Vector2(mouseWorldPos.x, mouseWorldPos.y);
            isMoving = true;
            stuckTimer = 0f; 
        }
    }

   void FixedUpdate()
    {
        if (isMoving)
        {
            Vector2 direction = targetPosition - rb.position;
            if (direction.x < -0.01f)
                transform.localScale = new Vector3(-0.47f, 0.47f, 0);
            else if (direction.x > 0.01f)
                transform.localScale = new Vector3(0.47f, 0.47f, 0);

            animator.SetBool("isMoving", true);
            Vector2 newPosition = Vector2.MoveTowards(rb.position, targetPosition, moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(newPosition);
            if (Vector2.Distance(rb.position, previousPosition) < 0.001f)
            {
                stuckTimer += Time.fixedDeltaTime;

                if (stuckTimer > 0.25f)
                {
                    isMoving = false;
                    animator.SetBool("isMoving", false);
                }
            }
            else
            {
                stuckTimer = 0f; 
            }

            previousPosition = rb.position;

            if (Vector2.Distance(rb.position, targetPosition) < 0.05f)
            {
                isMoving = false;
                animator.SetBool("isMoving", false);
            }
        }
        else
        {
            animator.SetBool("isMoving", false);
        }
    }
}
