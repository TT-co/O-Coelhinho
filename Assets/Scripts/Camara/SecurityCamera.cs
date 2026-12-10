using System;
using System.Collections;
using UnityEngine;

/// <summary>Ciclo ligada/desligada. Avisa por evento: ninguém precisa de ir perguntar o estado em cada frame.</summary>
public class SecurityCamera : MonoBehaviour, IResetavel
{
    [Header("Configuração de Tempo (Ciclo)")]
    [SerializeField] private float tempoLigada = 5f;
    [SerializeField] private float tempoDesligada = 3f;

    public bool estaLigada { get; private set; } = true;
    public event Action<bool> OnLigadaMudou;

    private Coroutine ciclo;
    private bool energiaEstabilizada = false;



    void Awake()
    {
        RegistoResetaveis.Registar(this);
    }

    void OnDestroy()
    {
        RegistoResetaveis.Remover(this);
    }

    void Start()
    {
        ciclo = StartCoroutine(CicloRoutine());
    }

    IEnumerator CicloRoutine()
    {
        while (!energiaEstabilizada)
        {
            Definir(true);
            yield return new WaitForSeconds(tempoLigada);

            if (energiaEstabilizada)
                break;

            Definir(false);
            yield return new WaitForSeconds(tempoDesligada);
        }
    }

    void Definir(bool ligada)
    {
        estaLigada = ligada;
        OnLigadaMudou?.Invoke(ligada);
    }

    //ao regressar a um checkpoint o ciclo recomeça com a câmara ligada
    public void ResetarEstado()
    {
        if (ciclo != null) 
            StopCoroutine(ciclo);
            
        ciclo = StartCoroutine(CicloRoutine());
    }

    public void energiaOn()
    {
        energiaEstabilizada = true;
    }
}
