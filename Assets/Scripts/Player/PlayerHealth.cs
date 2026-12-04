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

        if (SessaoJogo.temEquipa)
            RestaurarDaSessao();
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
        Debug.Log("equipa: " + ordem);
        equipa = ordem;
        idxAtivo = 0;
        coracoesAtuais = maxCoracoes;

        AplicarEstado();
        GuardarNaSessao();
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

        if (coracoesAtuais > 0)
        {
            OnCoracoesMudaram?.Invoke(coracoesAtuais, maxCoracoes);
            StartCoroutine(Imunidade());
            return;
        }

        Debug.Log(coracoesAtuais);

        PelucheMorreu();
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
        Debug.Log("Game Over! Todos os peluches esgotados.");

        if (CheckpointManager.checkpoint != null)
            CheckpointManager.checkpoint.ReiniciarNivel();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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
}
