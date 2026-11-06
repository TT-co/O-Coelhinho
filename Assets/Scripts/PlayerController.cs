using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 screenBounds;

    public float speed = 8f, jumpForce = 12f;
    private bool isGrounded = true;

    //variaveis jogador
    private Vector3 playerPos, scalePlayer;
    private float playerWidth;

    //limites camara
    private Camera cam;
    private float minX, maxX;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerWidth = GetComponent<SpriteRenderer>().bounds.size.x/2; 

        cam = Camera.main;

        //congelar rotação para o boneco não tombar ao andar ou bater nas paredes
        rb.freezeRotation = true;
    }

    void Update()
    { 
        //saltos
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Debug.Log("A tentar saltar!");
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
   
    }

    void FixedUpdate() 
    {
        //se o jogador tentar andar para fora do ecrã atual, impedimos o movimento de avançar naquela direção
        if (playerPos.x <= minX && Input.GetAxis("Horizontal") < 0) return;
        if (playerPos.x >= maxX && Input.GetAxis("Horizontal") > 0) return;

        //movimento horizontal limpo e fluido
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        //vira o boneco para a esquerda ou direita
        if (moveInput > 0) spriteRenderer.flipX = false;
        else if (moveInput < 0) spriteRenderer.flipX = true;
    }

    void LateUpdate()
    {
        if (cam == null) 
            return;

        //converte as bordas esquerda e direita da câmara (Viewport 0 e 1) para coordenadas do mundo
        minX = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane)).x + playerWidth;
        maxX = cam.ViewportToWorldPoint(new Vector3(1, 0, cam.nearClipPlane)).x - playerWidth;

        playerPos = transform.position;

        //prende o jogador estritamente dentro da vista atual da câmara
        playerPos.x = Mathf.Clamp(playerPos.x, minX, maxX);
        transform.position = playerPos;
    }

    //isto deteta automaticamente se está a tocar no chão
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}