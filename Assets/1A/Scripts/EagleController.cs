// Autor: Marcin Brzozowski
using System.Collections;
using UnityEngine;

public class EagleController : MonoBehaviour
{

    private bool isMovingRight = true;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float startPositionX;

    [Header("Movement parameters")]
    [Range(0.1f, 17.0f)][SerializeField] private float moveSpeed = .6f;
    [Range(1.0f, 17.0f)][SerializeField] private float moveRange = 1.0f;

    void MoveRight()
    {
        transform.Translate(Time.deltaTime * moveSpeed, .0f, .0f, Space.World);
        spriteRenderer.flipX = true; 
    }

    void MoveLeft()
    {
        transform.Translate(-Time.deltaTime * moveSpeed, .0f, .0f, Space.World);
        spriteRenderer.flipX = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    IEnumerator KillOnAnimationEnd()
    {
        yield return new WaitForSeconds(.5f);
        gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            if (this.transform.position.y < col.gameObject.transform.position.y)
            {
                animator.SetBool("isDead", true);
                StartCoroutine(KillOnAnimationEnd());
            }

        }
    }

    void Update()
    {
        if (isMovingRight)
        {
            if (this.transform.position.x <= startPositionX + moveRange)
            {
                MoveRight();
            }
            else
            {
                isMovingRight = false;
            }
        }
        else
        {
            if (this.transform.position.x > startPositionX)
            {
                MoveLeft();
            }
            else
            {
                isMovingRight = true;
            }
        }
    }


    void Awake()
    {
        // rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPositionX = this.transform.position.x;
    }


}
