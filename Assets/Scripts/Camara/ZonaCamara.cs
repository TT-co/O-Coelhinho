using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/*
Define uma "divisão" para a câmara: enquanto o jogador está dentro desta zona, a câmara nunca mostra nada
fora dela. Serve para separar áreas (exterior / interior) e para níveis com movimento vertical.
A área da zona é o BoxCollider2D (trigger) deste objeto. O Unity desenha-a a azul-turquesa no editor.
*/
[RequireComponent(typeof(BoxCollider2D))]
public class ZonaCamara : MonoBehaviour
{
    private static readonly List<ZonaCamara> zonas = new List<ZonaCamara>();

    [Tooltip("Desligado: a câmara fica à altura do centro da zona (dimensiona a zona com a altura da câmara).\nLigado: a câmara também segue o jogador na vertical, dentro da zona.")]
    [SerializeField] private bool seguirVertical = false;
    [Tooltip("Ex.: mudar o som ambiente ao entrar (abafar o som do exterior...).")]
    [SerializeField] private UnityEvent aoEntrar;

    private BoxCollider2D colisor;

    public bool SeguirVertical => seguirVertical;

    //calculado a partir do transform (não depende do motor de física já ter arrancado)
    public Bounds Limites
    {
        get
        {
            if (colisor == null) colisor = GetComponent<BoxCollider2D>();

            Vector3 escala = transform.lossyScale;
            Vector3 centro = transform.TransformPoint(colisor.offset);
            Vector3 tamanho = new Vector3(colisor.size.x * Mathf.Abs(escala.x), colisor.size.y * Mathf.Abs(escala.y), 1f);
            return new Bounds(centro, tamanho);
        }
    }

    void Awake()
    {
        colisor = GetComponent<BoxCollider2D>();
        colisor.isTrigger = true;
        zonas.Add(this);
    }

    void OnDestroy()
    {
        zonas.Remove(this);
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (!outro.CompareTag("Player")) return;

        if (CameraFollow.Instance != null)
            CameraFollow.Instance.DefinirZona(this);

        aoEntrar?.Invoke();
    }

    public bool ContemPonto(Vector2 ponto)
    {
        Bounds b = Limites;
        return Mathf.Abs(ponto.x - b.center.x) <= b.extents.x && Mathf.Abs(ponto.y - b.center.y) <= b.extents.y;
    }

    //usado quando o jogador "salta" de sítio (checkpoint, passagens) para a câmara escolher a zona certa
    public static ZonaCamara ProcurarZona(Vector2 ponto)
    {
        ZonaCamara encontrada = null;

        foreach (ZonaCamara z in zonas)
            if (z.ContemPonto(ponto)) encontrada = z;

        return encontrada;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Limpar()
    {
        zonas.Clear();
    }

    void OnDrawGizmos()
    {
        Bounds b = Limites;
        Gizmos.color = new Color(0f, 1f, 1f, 0.9f);
        Gizmos.DrawWireCube(b.center, b.size);
    }
}
