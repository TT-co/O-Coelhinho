using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class Caixa : MonoBehaviour, IInteragivel
{
    [Header("Movimento")]
    [Range(0.1f, 1f)]
    [SerializeField] private float fatorVelocidade = 0.5f;
    [SerializeField] private float distanciaMaxima = 2.2f;

    [Header("Áudio (Opcional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somArrastar;

    private Rigidbody2D rb;
    private bool agarrada;

    public float FatorVelocidade => fatorVelocidade;
    public float DistanciaMaxima => distanciaMaxima;
    public bool PodeInteragir => !agarrada;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        PhysicsMaterial2D semAtrito = new PhysicsMaterial2D("CaixaSemAtrito")
        {
            friction = 0f,
            bounciness = 0f
        };

        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            if (!col.isTrigger)
                col.sharedMaterial = semAtrito;
        }
    }

    public void Interagir(GameObject interagidor)
    {
        if (interagidor.TryGetComponent(out PlayerController jogador))
            jogador.AgarrarCaixa(this);
    }

    public void Agarrar()
    {
        agarrada = true;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    public void Largar()
    {
        agarrada = false;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    public void MoverDeltaX(float deltaX)
    {
        if (!agarrada)
            return;

        Vector2 destino = new Vector2(rb.position.x + deltaX, rb.position.y);
        rb.MovePosition(destino);
    }

    public void TocarSom(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }
}