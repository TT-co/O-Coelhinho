using UnityEngine;

public class FeixeLuzDetector : MonoBehaviour, IResetavel
{

    [Header("Configuração de Inimigo (Alarme)")]
    [SerializeField] private GameObject inimigoPrefab;
    [SerializeField] private float margemSpawn = 1.5f; //unidades para lá do limite direito do ecrã

    private SecurityCamera camaraPai;
    private Collider2D colisorFeixe;
    private SpriteRenderer spriteFeixe;
    private float anguloInicial;
    private bool ligada;
    private bool ativouAlarme;

    void Awake()
    {
        camaraPai = GetComponentInParent<SecurityCamera>();
        colisorFeixe = GetComponent<Collider2D>();
        spriteFeixe = GetComponent<SpriteRenderer>();

        RegistoResetaveis.Registar(this);
    }

    void Start()
    {
        if (camaraPai == null)
        {
            Debug.LogError("FeixeLuzDetector precisa de estar dentro de uma SecurityCamera.", this);
            enabled = false;
            return;
        }

        AplicarEstado(camaraPai.estaLigada);
        camaraPai.OnLigadaMudou += AplicarEstado;
    }

    void OnDestroy()
    {
        if (camaraPai != null) 
            camaraPai.OnLigadaMudou -= AplicarEstado;
        RegistoResetaveis.Remover(this);
    }

    //só corre quando a câmara muda de estado, não em todos os frames
    void AplicarEstado(bool estaLigada)
    {
        ligada = estaLigada;

        if (colisorFeixe != null) 
            colisorFeixe.enabled = ligada;

        if (spriteFeixe != null) 
            spriteFeixe.enabled = ligada;

        if (!ligada)
            ativouAlarme = false; //reseta o alarme quando a câmara desliga
    }

    void Update()
    {
        if (!ligada) 
            return;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!ligada || ativouAlarme || !collision.CompareTag("Player")) 
            return;

        ativouAlarme = true;
        InvocarInimigo(collision.transform.position.y);
    }

    void InvocarInimigo(float alturaJogador)
    {
        Camera cam = Camera.main;
        if (inimigoPrefab == null || cam == null) 
            return;

        //nasce logo fora da vista, no limite direito da câmara
        float largura = 2f * cam.orthographicSize * cam.aspect;
        float spawnX = cam.transform.position.x + largura / 2f + margemSpawn;

        GameObject novo = Instantiate(inimigoPrefab, new Vector3(spawnX, alturaJogador, 0f), Quaternion.identity);

        //os invocados desaparecem quando o jogador volta a um checkpoint
        if (novo.TryGetComponent(out EnemyBase inimigo))
            inimigo.MarcarComoInvocado();
    }

    public void ResetarEstado()
    {
        ativouAlarme = false;
    }
}
