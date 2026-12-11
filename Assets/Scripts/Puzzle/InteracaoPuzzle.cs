using UnityEngine;
using UnityEngine.Events;

/*
Base dos puzzles com painel de UI. É um IInteragivel: o PlayerInteractor chama Interagir() ao carregar em E.
*/
public abstract class InteracaoPuzzle : MonoBehaviour, IInteragivel
{
    [Header("Configuração")]
    public GameObject painelUI;
    public KeyCode teclaSair = KeyCode.Escape;

    public UnityEvent aoResolverPuzzle;

    private bool puzzleResolvido;
    private bool interfaceAberta;

    protected bool InterfaceAberta => interfaceAberta;
    public bool PodeInteragir => !puzzleResolvido;
    private bool restaurado; //SAVE: já estava resolvido no checkpoint guardado

    [SerializeField] protected AudioSource audioSource;
    [SerializeField] protected AudioClip somVitoria;
    [SerializeField] protected AudioClip somErro;


    //SAVE: as subclasses não devem definir Awake nem Start (usam AoAbrir / AtualizarPuzzle / AoFechar)
    void Awake()
    {
        if (GuardarJogo.FoiUsado(this))
        {
            puzzleResolvido = true;
            restaurado = true;
        }
    }

    void Start()
    {
        //volta a abrir a porta (ou o que o puzzle abria), como estava no checkpoint
        if (restaurado)
            aoResolverPuzzle?.Invoke();
    }



    public void Interagir(GameObject player)
    {
        AbrirInterfacePuzzle();
    }

    void Update()
    {
        if (!interfaceAberta) 
            return;

        if (Input.GetKeyDown(teclaSair))
            FecharInterfacePuzzle();
        else
            AtualizarPuzzle();
    }

    //public para poderem ser ligados a botões da UI (ex.: botão "Sair")
    public void AbrirInterfacePuzzle()
    {
        if (interfaceAberta || puzzleResolvido) 
            return;

        interfaceAberta = true;
        EstadoJogo.Bloquear();

        if (painelUI != null)
            painelUI.SetActive(true);

        AoAbrir();
    }

    public void FecharInterfacePuzzle()
    {
        if (!interfaceAberta) 
            return;

        interfaceAberta = false;
        AoFechar();

        if (painelUI != null)
            painelUI.SetActive(false);

        EstadoJogo.Libertar();
    }

    public void ConcluirPuzzle()
    {
        if (puzzleResolvido) 
            return;

        puzzleResolvido = true;
        GuardarJogo.MarcarUsado(this); //SAVE
        FecharInterfacePuzzle();

        Debug.Log("Puzzle resolvido com sucesso!");
        aoResolverPuzzle?.Invoke();
    }

    protected virtual void AoAbrir() { }
    protected virtual void AtualizarPuzzle() { }
    protected virtual void AoFechar() { }

    void OnDestroy()
    {
        //se o objeto for destruído com o painel aberto, não deixar o jogo preso em pausa
        if (interfaceAberta)
            EstadoJogo.Libertar();
    }

    public void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
