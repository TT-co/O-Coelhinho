using System.Collections.Generic;
using UnityEngine;

public class SensorLaser : MonoBehaviour, IInteragivel
{
    [SerializeField] private EmissorLaser[] lasersAssociados;
  
    [SerializeField] private bool permitirColocarComE = true;
    [SerializeField] private GameObject objetoCaixa;
    [SerializeField] private Transform pontoColocacao;

    [SerializeField] private bool aceitarJogador = true;
    [SerializeField] private bool aceitarCaixa = true;
    [SerializeField] private bool aceitarEnemy = true;
    [SerializeField] private string tagJogador = "Player";

    private readonly HashSet<Collider2D> ativadoresAtivos = new HashSet<Collider2D>();
    private bool caixaColocadaManualmente;

    public bool PodeInteragir => permitirColocarComE && !caixaColocadaManualmente && objetoCaixa != null;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip som;


    public void Interagir(GameObject interagidor)
    {
        if (!PodeInteragir)
            return;

        Vector3 destino = pontoColocacao != null ? pontoColocacao.position : transform.position;
        objetoCaixa.transform.position = destino;
        objetoCaixa.SetActive(true);

        caixaColocadaManualmente = true;
        AtualizarLasers();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!PodeAtivar(other))
            return;

        ativadoresAtivos.Add(other);
        AtualizarLasers();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (ativadoresAtivos.Remove(other))
            AtualizarLasers();
    }

    private bool PodeAtivar(Collider2D other)
    {
        if (aceitarJogador && other.CompareTag(tagJogador))
            return true;

        if (aceitarCaixa && (other.GetComponent<Caixa>() != null || other.GetComponentInParent<Caixa>() != null))
            return true;

        return false;
    }

    private void AtualizarLasers()
    {
        bool deveDesligar = caixaColocadaManualmente || ativadoresAtivos.Count > 0;

        foreach (EmissorLaser laser in lasersAssociados)
        {
            if (laser != null)
                laser.DefinirLaserAtivo(!deveDesligar);
        }
    }

    public void TocarSom(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }
}