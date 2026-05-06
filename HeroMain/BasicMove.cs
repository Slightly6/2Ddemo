using UnityEngine;

public class BasicMove : MonoBehaviour
{
    [Header("移动速度")]
    public float moveSpeed = 4.0f;

    private Animator anim;
    private Rigidbody2D rb;
    private float delayToIdle = 0.05f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // 俯视角永远贴地面
        rb.gravityScale = 0;
    }

    void Update()
    {
        anim.SetBool("Grounded", true);

        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        Vector2 moveDir = new Vector2(inputX, inputY).normalized;
        rb.velocity = moveDir * moveSpeed;
        if (inputX > 0.1f)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
        else if (inputX < -0.1f)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }

        if (Mathf.Abs(inputX) > 0.01f || Mathf.Abs(inputY) > 0.01f)
        {
            delayToIdle = 0.05f;
            anim.SetInteger("AnimState", 1); 
        }
        else
        {
            delayToIdle -= Time.deltaTime;
            if (delayToIdle < 0)
            {
                anim.SetInteger("AnimState", 0); 
            }
        }
    }
}