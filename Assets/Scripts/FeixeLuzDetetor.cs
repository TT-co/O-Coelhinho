using UnityEngine;

public class FeixeLuzDetector : MonoBehaviour
{
    [Header("Configuração de Rotação (Varimento)")]
    public float rotationSpeed = 2f;
    public float maxAngle = 25f;
    private float startAngle;

    [Header("Configuração de Inimigo (Alarme)")]
    public GameObject inimigoPrefab; // O prefab do inimigo
    private bool jaAtivouAlarme = false; // Para evitar criar vários inimigos de uma vez

    private SecurityCamera camaraPai;
    private Collider2D colisorFeixe;
    private SpriteRenderer spriteFeixe;

    void Start()
    {
        camaraPai = GetComponentInParent<SecurityCamera>();
        colisorFeixe = GetComponent<Collider2D>();
        spriteFeixe = GetComponent<SpriteRenderer>();

        startAngle = transform.localRotation.eulerAngles.z;
    }

    void Update()
    {
        if (camaraPai != null)
        {
            bool ligada = camaraPai.EstaCamaraLigada();

            if (colisorFeixe != null) colisorFeixe.enabled = ligada;
            if (spriteFeixe != null) spriteFeixe.enabled = ligada;

            if (ligada)
            {
                float angle = startAngle + Mathf.Sin(Time.time * rotationSpeed) * maxAngle;
                transform.localRotation = Quaternion.Euler(0, 0, angle);
            }
            else
            {
                jaAtivouAlarme = false; // Reseta o alarme quando a câmara desliga
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (camaraPai != null && camaraPai.EstaCamaraLigada() && !jaAtivouAlarme && collision.CompareTag("Player"))
        {
            jaAtivouAlarme = true;
            Debug.Log("ALERTA DA CÂMARA! A detetar jogador e a invocar inimigo fora do ecrã!");
            
            // 1. Tira vida ao jogador
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TomarDano();
            }

            // 2. Calcula dinamicamente o limite direito da Main Camera para o spawn
            if (inimigoPrefab != null)
            {
                Camera cam = Camera.main;
                if (cam != null)
                {
                    // Calcula a largura da câmara em Unity 2D (Orthographic)
                    float camHeight = 2f * cam.orthographicSize;
                    float camWidth = camHeight * cam.aspect;

                    // Posição X: Centro da câmara + metade da largura + 1.5 unidades (para nascer logo fora da vista)
                    float spawnX = cam.transform.position.x + (camWidth / 2f) + 1.5f;
                    
                    // Posição Y: A mesma altura em que o jogador está no momento
                    float spawnY = collision.transform.position.y;

                    Vector3 spawnPosition = new Vector3(spawnX, spawnY, 0f);

                    // Cria o inimigo exatamente no limite direito invisível
                    Instantiate(inimigoPrefab, spawnPosition, Quaternion.identity);
                }
            }
        }
    }
}