//Autorzy: Marcin Brzozowski
using UnityEngine;
namespace Game1A
{
    public class PlayerController : MonoBehaviour
    {
        private int playerHeartsCount = 3;
        const float rayLength = 1.2f;
        private Vector2 startPosition;

        private bool isRunning = false;
        private Rigidbody2D rb2D;
        private Animator animator;
        private SpriteRenderer spriteRenderer;
        [SerializeField] private LayerMask groundLayer;

        [Header("Movement parameters")]
        [Range(0.1f, 17.0f)][SerializeField] private float moveSpeed = .6f;
        [SerializeField] private float jumpForce = 6.0f;
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("LevelFall"))
            {
                playerHeartsCount = playerHeartsCount>0?playerHeartsCount-1:0;
                Debug.Log("Player fell out of the map");
                Debug.LogFormat("Player has died! You still have {0} hearts.", playerHeartsCount);
                    this.transform.position = startPosition;
            }
            if (col.CompareTag("LevelExit"))
            {
                Debug.Log("Game Over");
            }
            if (col.CompareTag("Bonus"))
            {
                Debug.Log("Bonus");
                GameManager.instance.addPoints(1);
                col.gameObject.SetActive(false);
            }
            if (col.CompareTag("Enemy"))
            {
                if (this.transform.position.y > col.gameObject.transform.position.y)
                {
                    Debug.Log("Killed an enemy");
                }
                else
                {
                playerHeartsCount = playerHeartsCount>0?playerHeartsCount-1:0;
                    Debug.Log("Player has been killed! Raspawning!");
                Debug.LogFormat("Player has died! You still have {0} hearts.", playerHeartsCount);
                    this.transform.position = startPosition;
                }

            }
            if (col.CompareTag("Heart"))
            {
                playerHeartsCount++;
                col.gameObject.SetActive(false);
                Debug.LogFormat("Acquired extra heart! Now you have {0}", playerHeartsCount);
            }
        }

        bool IsGrounded()
        {
            return Physics2D.Raycast(this.transform.position, Vector2.down, rayLength, groundLayer.value);
        }

        void Jump()
        {
            if (IsGrounded())
            {
                rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                Debug.Log("jumping");
            }
        }

        void Awake()
        {
            rb2D = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            startPosition = this.transform.position;

        }

        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if(GameManager.instance.currentGameState!=GameState.GAME) return;
            isRunning = false;

            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                isRunning = true;
                transform.Translate(Time.deltaTime * moveSpeed, .0f, .0f, Space.World);
                spriteRenderer.flipX = false; 
            }
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                isRunning = true;
                transform.Translate(-Time.deltaTime * moveSpeed, .0f, .0f, Space.World);
                spriteRenderer.flipX = true; 
            }

            Debug.DrawRay(transform.position, rayLength * Vector2.down, Color.white, .33f, false);

            animator.SetBool("isGrounded", IsGrounded());
            animator.SetBool("isRunning", isRunning);
        }
    }
}

