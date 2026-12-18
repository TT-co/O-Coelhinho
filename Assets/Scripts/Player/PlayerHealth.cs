using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/*
Só lógica de vidas. A UI (HudVidas) ouve os eventos, e o CharacterSelector
limita-se a entregar a equipa de peluches. Nada aqui conhece a UI.
O estado da equipa vive na SessaoJogo entre cenas: ao arrancar um nível, o PlayerHealth restaura-o sozinho.
*/
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerHealth : MonoBehaviour, IDanificavel
{
    [Header("Vidas")]
    [SerializeField] private int maxCoracoes = 3;
    [SerializeField] private float tempoImunidade = 1f;
    [SerializeField] private float duracaoPiscar = 0.2f;

    //(coraçõesAtuais, coraçõesMáximos)
    public event Action<int, int> OnCoracoesMudaram;
    [SerializeField] private float margemQueda = 2f;

    [SerializeField] private Peluche[] equipaDeTeste;

    //(equipa em ordem de jogo, índice do peluche ativo)
    public event Action<Peluche[], int> OnEquipaMudou;

    private SpriteRenderer sr;
    private Camera cam;
    private Peluche[] equipa;
    private int idxAtivo;
    private int coracoesAtuais;
    private bool imune;
    
    private Animator animator;
    private RuntimeAnimatorController controladorBase; //o controller original do Animator

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip som;

    public int CoracoesAtuais => coracoesAtuais;
    public event Action OnPelucheMorreu;


    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (animator != null)
            controladorBase = animator.runtimeAnimatorController;
    }

    void Start()
    {
        cam = Camera.main;

        //se o jogador morrer antes do primeiro checkpoint, renasce no início do nível
        if (CheckpointManager.checkpoint != null)
            CheckpointManager.checkpoint.DefinirPontoInicial(transform.position);

        if (SessaoJogo.temEquipa) {
            RestaurarDaSessao();
            GuardarEntrada(); //SAVE
        }
        else if (equipaDeTeste != null && equipaDeTeste.Length > 0)
            IniciarEquipa(equipaDeTeste);
    }

    void Update()
    {
        if (equipa == null || cam == null) 
            return;

        //caiu para fora do ecrã por baixo (a câmara mostra sempre o cenário do nível)
        float limiteInferior = cam.transform.position.y - cam.orthographicSize - margemQueda;

        if (transform.position.y < limiteInferior)
            PelucheMorreu();
    }

    //recebe os peluches pela ordem em que vão ser usados
    public void IniciarEquipa(Peluche[] ordem)
    {
        equipa = ordem;
        idxAtivo = 0;
        coracoesAtuais = maxCoracoes;

        AplicarEstado();
        GuardarNaSessao();
        GuardarJogo.GuardarProgresso(idxAtivo, coracoesAtuais); //SAVE
        GuardarJogo.LimparUsados(); 
    }

    //novo nível (ou game over): volta ao estado com que se entrou no nível
    void RestaurarDaSessao()
    {
        equipa = SessaoJogo.equipa;
        idxAtivo = Mathf.Clamp(SessaoJogo.idxAtivo, 0, equipa.Length - 1);
        coracoesAtuais = Mathf.Clamp(SessaoJogo.coracoes, 1, maxCoracoes);

        AplicarEstado();
    }

    //chamado pelo GestorNiveis ao sair do nível
    public void GuardarNaSessao()
    {
        if (equipa != null)
            SessaoJogo.Guardar(equipa, idxAtivo, coracoesAtuais);
    }

    //para a UI se sincronizar se for ativada depois do estado já estar definido
    public void ReemitirEstado()
    {
        if (equipa == null) return;

        OnCoracoesMudaram?.Invoke(coracoesAtuais, maxCoracoes);
        OnEquipaMudou?.Invoke(equipa, idxAtivo);
    }

    void AplicarEstado()
    {
        AplicarPeluche();
        OnCoracoesMudaram?.Invoke(coracoesAtuais, maxCoracoes);
        OnEquipaMudou?.Invoke(equipa, idxAtivo);
    }

    public void ReceberDano(int dano)
    {
        if (equipa == null || imune)  
            return;

        coracoesAtuais-=dano;
        TocarSom(som);

        if (coracoesAtuais > 0)
        {
            OnCoracoesMudaram?.Invoke(coracoesAtuais, maxCoracoes);
            StartCoroutine(Imunidade());
            return;
        }

        StartCoroutine(MorrerRoutine());
    }

    void PelucheMorreu()
    {
        idxAtivo++;

        if (idxAtivo >= equipa.Length)
        {
            MorteTotal();
            return;
        }

        coracoesAtuais = maxCoracoes;
        AplicarEstado();

        //volta ao último checkpoint e os inimigos recomeçam
        CheckpointManager.checkpoint?.RespawnCheckpoint();

        StartCoroutine(Imunidade());
    }

    void MorteTotal()
    {
        GuardarJogo.LimparCheckpoint(); //SAVE

        SceneManager.LoadScene("Game Over");
    }

    void AplicarPeluche()
    {
        Peluche atual = equipa[idxAtivo];

        Sprite sprite = atual.sprite;
        if (sprite != null && animator != null)
        {
            sr.sprite = sprite;
            animator.runtimeAnimatorController = atual.animacoes;
        }
    }

    IEnumerator Imunidade()
    {
        imune = true;
        float fim = Time.time + tempoImunidade;

        while (Time.time < fim)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(duracaoPiscar);
        }

        sr.enabled = true;
        imune = false;
    }

    IEnumerator MorrerRoutine()
    {
        sr.enabled = true;

        if (animator != null)
        {
            animator.ResetTrigger("dead");
            animator.SetTrigger("dead");
        }

        yield return new WaitForSecondsRealtime(0.5f);

        PelucheMorreu();
    }

    public void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }


    //SAVE
    void GuardarEntrada()
    {
        //veio de um "Continuar" com checkpoint: volta ao checkpoint
        if (GuardarJogo.TomarCheckpointPendente(out Vector2 pos))
        {
            PlayerController.Instance.Teleportar(pos);

            if (CheckpointManager.checkpoint != null)
                CheckpointManager.checkpoint.DefinirPontoInicial(pos);

            if (CameraFollow.Instance != null)
                CameraFollow.Instance.SaltarParaAlvo();

            return;
        }

        //início normal do nível: guarda a entrada (e apaga o checkpoint antigo)
        GuardarJogo.GuardarProgresso(idxAtivo, coracoesAtuais);
        GuardarJogo.LimparUsados();
    }

    //SAVE: chamado pelo CheckpointManager quando o jogador toca numa máquina de ponto
    public void GuardarCheckpoint(Vector2 pos)
    {
        if (equipa == null) 
            return;

        string inventario = TryGetComponent(out Inventario inv) ? inv.Exportar() : "";
        GuardarJogo.GuardarCheckpoint(pos, idxAtivo, coracoesAtuais, inventario);

        InteracaoUI.Instance.MostrarDica("Progresso guardado", 2f);
    }
    
    public Peluche[] ObterPeluchesMortos()
    {
        Peluche[] lista = equipa != null && equipa.Length > 0 ? equipa : SessaoJogo.equipa;
        int ativo = equipa != null && equipa.Length > 0 ? idxAtivo : SessaoJogo.idxAtivo;

        if (lista == null || lista.Length == 0 || ativo <= 0)
            return System.Array.Empty<Peluche>();

        int qtd = Mathf.Min(ativo, lista.Length);
        Peluche[] mortos = new Peluche[qtd];
        for (int i = 0; i < qtd; i++)
            mortos[i] = lista[i];

        return mortos;
    }

    public bool RecuperarPeluche(Peluche alvo)
    {
        if (alvo == null || equipa == null || equipa.Length == 0 || idxAtivo <= 0)
            return false;

        int posAlvo = System.Array.IndexOf(equipa, alvo);
        if (posAlvo < 0 || posAlvo >= idxAtivo)
            return false;

        // Traz o peluche recuperado para o lugar do peluche ativo atual e recua idxAtivo
        Peluche temp = equipa[posAlvo];
        for (int i = posAlvo; i < idxAtivo - 1; i++)
            equipa[i] = equipa[i + 1];

        equipa[idxAtivo - 1] = temp;
        idxAtivo = Mathf.Max(0, idxAtivo - 1);
        coracoesAtuais = maxCoracoes;

        AplicarEstado();
        GuardarNaSessao();
        return true;
    }
}
