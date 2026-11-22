//Autorzy: Marcin Brzozowski
using UnityEngine;
namespace Game1A
{
    public class PlayerController : MonoBehaviour
    {
        const float rayLength = 1.2f;

        private Rigidbody2D rb2D;
        [SerializeField] private LayerMask groundLayer;

        [Header("Movement parameters")]
        [Range(0.1f, 17.0f)][SerializeField] private float moveSpeed = .6f;
        [SerializeField] private float jumpForce = 6.0f;
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("LevelFall"))
            {
                Debug.Log("Player fell out of the map");
            }
            if (col.CompareTag("LevelExit"))
            {
                Debug.Log("Game Over");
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
        }

        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                transform.Translate(Time.deltaTime * moveSpeed, .0f, .0f, Space.World);
            }
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                transform.Translate(-Time.deltaTime * moveSpeed, .0f, .0f, Space.World);
            }

            Debug.DrawRay(transform.position, rayLength * Vector2.down, Color.white, .33f, false);
        }
    }
}

