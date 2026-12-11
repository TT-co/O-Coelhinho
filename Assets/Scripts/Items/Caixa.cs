using UnityEngine;

/// <summary>
/// Caixa que o jogador agarra com E (premido) e empurra ou puxa com as setas.
/// A caixa precisa de 2 colliders: um sólido (a própria caixa) e um trigger um pouco maior (a zona onde aparece o [E]).
/// Parada, não desliza: tem o movimento horizontal bloqueado.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class Caixa : MonoBehaviour, IInteragivel
{
    [Tooltip("Velocidade do jogador enquanto a empurra ou puxa (1 = normal). Caixas mais pesadas: valores mais baixos.")]
    [Range(0.1f, 1f)]
    [SerializeField] private float fatorVelocidade = 0.5f;

    [Tooltip("Se o jogador ficar mais longe do que isto (distância entre os centros), a caixa é largada.")]
    [SerializeField] private float distanciaMaxima = 2.5f;

    private const RigidbodyConstraints2D Parada = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

    private Rigidbody2D rb;
    private bool agarrada;

    public float FatorVelocidade => fatorVelocidade;
    public float DistanciaMaxima => distanciaMaxima;
    public bool PodeInteragir => !agarrada;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip som;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = Parada;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        //sem atrito: acompanha o jogador sem travar no chão nem nas paredes
        PhysicsMaterial2D semAtrito = new PhysicsMaterial2D("CaixaSemAtrito") { friction = 0f, bounciness = 0f };

        foreach (Collider2D c in GetComponents<Collider2D>())
            if (!c.isTrigger)
                c.sharedMaterial = semAtrito;
    }

    public void Interagir(GameObject interagidor)
    {
        if (interagidor.TryGetComponent(out PlayerController jogador))
            jogador.AgarrarCaixa(this);
    }

    // ---------- chamados pelo PlayerController ----------

    //agarrada, a caixa pode andar na horizontal
    public void Agarrar()
    {
        agarrada = true;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    //largada, volta a ficar parada
    public void Largar()
    {
        agarrada = false;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        rb.constraints = Parada;
    }

    //a caixa anda com o jogador (empurrar ou puxar)
    public void Mover(float velocidade)
    {
        Debug.Log("teste");
        rb.linearVelocity = new Vector2(velocidade, rb.linearVelocity.y);
    }

    public void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}