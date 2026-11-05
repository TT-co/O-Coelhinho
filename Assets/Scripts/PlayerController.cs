using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 screenBounds;

    public float speed = 8f;
    public float jumpForce = 12f;
    private bool isGrounded;

    //variaveis jogador
    /*private Vector3 playerPos, scalePlayer;
    private float playerWidth;*/

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        //playerWidth = GetComponent<SpriteRenderer>().bounds.size.x/2; 


        screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));

        // Congela a rotação para o boneco não tombar ao andar ou bater nas paredes
        rb.freezeRotation = true;
    }

    void Update()
    {
        //playerPos = transform.position;
        //scalePlayer = transform.localScale;
        
        //saltos
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)))
        {
            Debug.Log("A tentar saltar!");
            rb.linearVelocity = new Vector2(25f, rb.linearVelocity.x);
        }
            
        /*float movV = Input.GetAxis("Vertical");
        rb.linearVelocity = new Vector2(movV * jumpForce, rb.linearVelocity.x);*/
            
    }

    void FixedUpdate() 
    {
        //movimento horizontal limpo e fluido
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        /*float moveInput = Input.GetAxis("Horizontal");
        float movV = Input.GetAxis("Vertical");
        
        if(moveInput > 0 || moveInput < 0) 
            playerPos += new Vector3(moveInput * speed * Time.deltaTime, 0.0f, 0.0f);

        if(movV > 0 || movV < 0) 
            playerPos += new Vector3(0.0f, movV * speed * Time.deltaTime, 0.0f);*/

        //vira o boneco para a esquerda ou direita
        if (moveInput > 0) spriteRenderer.flipX = false;
        else if (moveInput < 0) spriteRenderer.flipX = true;

        /*transform.localScale = scalePlayer;
        transform.position = playerPos;*/
    }

    /*void LateUpdate()
    {
        //manter a posição do jogador restrita dentro dos limites da camara
        playerPos = transform.position;
        playerPos.x = Mathf.Clamp(playerPos.x, -screenBounds.x + playerWidth, screenBounds.x - playerWidth);
        //Debug.Log("Player Clamp (" + playerPos.x + ")");

        transform.position = playerPos;
    }*/

    // Isto deteta automaticamente se estás a tocar no chão (sem precisar de configurar nada no Inspector!)
    /*private void OnCollisionStay2D(Collision2D collision)
    {
        isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }*/
}