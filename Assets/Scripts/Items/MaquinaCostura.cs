using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MaquinaCostura : MonoBehaviour
{
    [Serializable]
    public class MembroCostura
    {
        public string nome;
        public Sprite guia;
        public GameObject parte;
    }

    [Header("Costura")]
    [SerializeField] private GameObject painel;
    [SerializeField] private Image imgPeluche;
    [SerializeField] private MinijogoCostura jogo;
    [SerializeField] private List<MembroCostura> partes = new List<MembroCostura>();
    [SerializeField] private UnityEvent aoConcluir;

    [Header("Interacao [E]")]
    [SerializeField] private float raio = 2.2f;
    [SerializeField] private Vector3 promptOffset = new Vector3(0f, 1.3f, 0f);
    [SerializeField] private string[] filtroNomes;

    private readonly List<Peluche> mortos = new List<Peluche>();
    private Transform jogador;
    private PlayerHealth vidaJogador;
    private Peluche escolhido;
    private int idxParte;
    private bool aDecorrer;
    private bool usada;

    void Start()
    {
        LocalizarJogador();
    }

    void OnEnable()
    {
        if (jogo != null)
        {
            jogo.AoCompletarMembro += ProximoPasso;
            jogo.AoCancelar += Cancelar;
        }
    }

    void OnDisable()
    {
        if (jogo != null)
        {
            jogo.AoCompletarMembro -= ProximoPasso;
            jogo.AoCancelar -= Cancelar;
        }
    }

    void Update()
    {
        if (aDecorrer)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                Cancelar();
            return;
        }

        if (usada || Time.timeScale <= 0f)
            return;

        if (jogador == null)
        {
            LocalizarJogador();
            if (jogador == null) return;
        }

        if (Vector2.Distance(jogador.position, transform.position) <= raio)
        {
            InteracaoUI.Instance.MostrarPrompt(transform.position + promptOffset);

            if (Input.GetKeyDown(KeyCode.E))
                SortearERecuperar();
        }
    }

    private void LocalizarJogador()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null) return;

        jogador = p.transform;
        vidaJogador = p.GetComponent<PlayerHealth>();
    }

    public void SortearERecuperar()
    {
        if (usada)
        {
            InteracaoUI.Instance.MostrarDica("Esta maquina de costura ja foi usada.", 2.5f);
            return;
        }

        if (vidaJogador == null)
            LocalizarJogador();

        RecolherMortos();
        if (mortos.Count == 0)
        {
            InteracaoUI.Instance.MostrarDica("Nao ha nenhum peluche morto para recuperar.", 2.5f);
            return;
        }

        escolhido = mortos[UnityEngine.Random.Range(0, mortos.Count)];
        AplicarImagemPeluche(escolhido);
        IniciarCostura();
    }

    private void AplicarImagemPeluche(Peluche p)
    {
        if (imgPeluche == null) return;

        bool temSprite = p != null && p.sprite != null;
        if (temSprite) imgPeluche.sprite = p.sprite;
        imgPeluche.gameObject.SetActive(temSprite);
    }

    public void IniciarCostura()
    {
        if (partes == null || partes.Count == 0 || jogo == null)
            return;

        for (int i = 0; i < partes.Count; i++)
        {
            if (partes[i] != null && partes[i].parte != null)
                partes[i].parte.SetActive(false);
        }

        idxParte = 0;
        aDecorrer = true;
        EstadoJogo.Bloquear();

        if (painel != null)
            painel.SetActive(true);

        CarregarParte();
    }

    public void IniciarComLista(List<MembroCostura> lista)
    {
        if (lista == null || lista.Count == 0)
            return;

        partes = lista;
        IniciarCostura();
    }

    private void Cancelar()
    {
        aDecorrer = false;
        escolhido = null;
        AplicarImagemPeluche(null);

        if (painel != null)
            painel.SetActive(false);

        EstadoJogo.Libertar();
    }

    private void CarregarParte()
    {
        if (!aDecorrer || idxParte >= partes.Count)
            return;

        MembroCostura atual = partes[idxParte];
        if (atual == null)
        {
            ProximoPasso();
            return;
        }

        jogo.ConfigurarMembro(atual.guia, atual.parte);
    }

    private void ProximoPasso()
    {
        if (!aDecorrer)
            return;

        idxParte++;
        if (idxParte >= partes.Count)
        {
            Concluir();
            return;
        }

        CarregarParte();
    }

    private void Concluir()
    {
        aDecorrer = false;
        usada = true;

        if (painel != null)
            painel.SetActive(false);

        string nome = escolhido != null && !string.IsNullOrEmpty(escolhido.nome) ? escolhido.nome : "Peluche";

        if (escolhido != null && vidaJogador != null)
            vidaJogador.RecuperarPeluche(escolhido);

        escolhido = null;
        AplicarImagemPeluche(null);

        EstadoJogo.Libertar();
        InteracaoUI.Instance.MostrarDica($"{nome} foi recuperado!", 3f);
        aoConcluir?.Invoke();
    }

    private void RecolherMortos()
    {
        mortos.Clear();

        Peluche[] listaMortos = vidaJogador != null ? vidaJogador.ObterPeluchesMortos() : null;
        if (listaMortos == null) return;

        for (int i = 0; i < listaMortos.Length; i++)
        {
            Peluche p = listaMortos[i];
            if (p == null) continue;
            if (filtroNomes != null && filtroNomes.Length > 0 && !NomeValido(p.nome)) continue;
            mortos.Add(p);
        }
    }

    private bool NomeValido(string nome)
    {
        if (string.IsNullOrEmpty(nome)) return false;
        for (int i = 0; i < filtroNomes.Length; i++)
        {
            if (!string.IsNullOrEmpty(filtroNomes[i]) &&
                string.Equals(filtroNomes[i], nome, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }
}